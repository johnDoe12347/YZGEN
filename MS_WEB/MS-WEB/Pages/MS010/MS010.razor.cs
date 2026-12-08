using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS010
{
    public partial class MS010 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS010;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null;
        [Inject]
        public IMstPermissionCommandService MstPermissionCommandService { get; set; } = null;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS010> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int RequestBlId { get; set; }
        [Parameter]
        public EventCallback<int> OnSaved { get; set; }

        private List<MstPortschedule> _mstPortScheduleList;
        private List<YotWorkResult> _yotWorkResultList;
        private List<string> _errorMessageList = new();

        private MstBl _mstBl = new();
        private User _user = new();
        private MsmShippingLine _msmShippingLine = new();
        private MstPortschedule _mstportSchedule = new();

        private string _userName = "";
        private string _operatorCd;
        private string _reckoningDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _endDateTextColor = DefaultColor.DateEmptyTextColor;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private int _specifiedBlOrPortSchedule = 1;
        private int _freetimePeriod;
        private DateTime? _reckoningDate;
        private DateTime? _endDate;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadFreeTimeSettingAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
        }

        private async ValueTask SetUserInfomationAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SetUserInfomationAsync));
            try
            {
                _userName = await authenticationStateTask.GetUserNameAsync();
                _user = await UsersQueryService.FetchByUserName(_userName);
                _operatorCd = _user.OperatorCode.Value;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SetUserInfomationAsync));
        }

        private async ValueTask LoadFreeTimeSettingAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadFreeTimeSettingAsync));
            try
            {
                _mstBl = await MstBlQueryService.FetchByBlIdAndOperatorAsync(RequestBlId, _operatorCd);
                _msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(_mstBl.ShippingCd);
                _mstportSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(Convert.ToInt32(_mstBl.PortScheduleId), _operatorCd);

                _yotWorkResultList = await YotWorkResultQueryService.FetchByOperationCdAsync(_operatorCd);

                _mstPortScheduleList = await MstPortscheduleQueryService.FetchByOperatorCdAsync(_operatorCd);

                if (_msmShippingLine != null && _mstportSchedule != null)
                {
                    MswDayOfWeek excludeDayOfWeek = new MswDayOfWeek();
                    excludeDayOfWeek = _msmShippingLine.DmNotSaturdayFlgF == 1 ? MswDayOfWeek.Saturday : excludeDayOfWeek;
                    excludeDayOfWeek = _msmShippingLine.DmNotSundayFlgF == 1 ? excludeDayOfWeek | MswDayOfWeek.Sunday : excludeDayOfWeek;
                    excludeDayOfWeek = _msmShippingLine.DmNotHolidayFlgF == 1 ? excludeDayOfWeek | MswDayOfWeek.Holiday : excludeDayOfWeek;

                    if (_msmShippingLine.DmFreetimeReckoningDateDivF != null)
                    {
                        switch (_msmShippingLine.DmFreetimeReckoningDateDivF)
                        {
                            case 3:
                                if (_mstportSchedule.Etd != null) _reckoningDate = _mstportSchedule.Etd;
                                break;
                            case 4:
                                _reckoningDate = GetReckoningDate(_mstportSchedule.PortScheduleId);
                                break;
                            case 5:
                                if (_mstportSchedule.Eta != null) _reckoningDate = _mstportSchedule.Eta;
                                break;
                        }

                        if (_reckoningDate == null)
                        {
                            _reckoningDate = _mstportSchedule.Etd != null ? _mstportSchedule.Etd :
                                GetReckoningDate(_mstportSchedule.PortScheduleId) != null ? GetReckoningDate(_mstportSchedule.PortScheduleId) :
                                _mstportSchedule.Eta != null ? _mstportSchedule.Eta : new Nullable<DateTime>();
                        }

                        if (_msmShippingLine.DmFreetimeNumberOfDaysF != null)
                            _freetimePeriod = Convert.ToInt32(_msmShippingLine.DmFreetimeNumberOfDaysF);
                        else
                            _freetimePeriod = MswExtensions.GetDefaultFreeTime();

                        if (_reckoningDate != null)
                        {
                            _endDate = _reckoningDate?.AddDays(_freetimePeriod, excludeDayOfWeek);
                            _reckoningDateTextColor = DefaultColor.TextColor;
                            _endDateTextColor = DefaultColor.TextColor;
                        }
                    }

                    //外部インベントリではデマレージ管理を行わない
                    //別システムでは使う可能性があるためコメントアウトで残す
                    //if (_msmShippingLine.DmFreetimeReckoningDateDivF == null)
                    //    _errorMessageList.Add("船社マスタに設定がないため、「計算」処理ができませんでした。");
                    //else if (_reckoningDate == null)
                    //    _errorMessageList.Add("起算日が取得できないため、「計算」処理ができませんでした。");
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadFreeTimeSettingAsync));
        }

        private DateTime? GetReckoningDate(int portScheduleId)
        {
            Logger.WriteMethodStarted(_userName, nameof(GetReckoningDate));
            try
            {
                var _mstPortSchedule = _mstPortScheduleList.FindByYotWorkResultDataAndPortScheduleIdAndOperatorCd(_yotWorkResultList, portScheduleId);
                Logger.WriteMethodFinished(_userName, nameof(GetReckoningDate));
                return _mstPortSchedule?.WorkFinishDate ?? null;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
                return null;
            }
        }

        private async Task ReckoningDate_OnChangeAsync(ChangeEventArgs e)
        {
            _reckoningDateTextColor = DefaultColor.DateEmptyTextColor;
            _reckoningDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _reckoningDate = Convert.ToDateTime(e.Value);
            _reckoningDateTextColor = DefaultColor.TextColor;
        }

        private async Task EndDate_OnChangeAsync(ChangeEventArgs e)
        {
            _endDateTextColor = DefaultColor.DateEmptyTextColor;
            _endDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _endDate = Convert.ToDateTime(e.Value);
            _endDateTextColor = DefaultColor.TextColor;
        }

        public async Task ResetFreeTimeSettingButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ResetFreeTimeSettingButton_OnClickAsync));
            try
            {
                await LoadFreeTimeSettingAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ResetFreeTimeSettingButton_OnClickAsync));
        }

        public async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveButton_OnClickAsync));
        }

        public async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                var _mstBlList = new List<MstBl>();

                int blId;
                int portScheduleId;

                if (_specifiedBlOrPortSchedule == 1)
                {
                    blId = _mstBl.BlId;
                    portScheduleId = 0;
                }
                else
                {
                    blId = 0;
                    portScheduleId = Convert.ToInt32(_mstBl.PortScheduleId);
                }

                _mstBlList = await MstBlQueryService.FetchByBlIdOrPortScheduleAsync(blId, portScheduleId, _operatorCd);

                await MstPermissionCommandService.MS010SaveAsync(_mstBlList, _reckoningDate, _endDate, _freetimePeriod);

                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private async Task CloseDialogAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDialogAsync));
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();
                    _showsSavedMessageModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseDialogAsync));
        }

        private async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseSavedMessageModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();
                    _showsSavedMessageModal = false;
                });
                await OnSaved!.InvokeAsync(RequestBlId);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseSavedMessageModalButton_OnClickAsync));
        }
    }
}

