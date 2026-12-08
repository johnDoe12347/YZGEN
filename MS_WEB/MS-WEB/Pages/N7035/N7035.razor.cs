using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.N7035
{
    public partial class N7035 : ComponentBase
    {
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService VesselQueryService { get; set; } = null!;
        [Inject]
        public IOvsTransactionService OvsTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<N7035> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        [Parameter]
        public int PortScheduleId { get; set; }
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }

        private List<string> _errorMessages = new();

        private User _user = new();
        private OvsViewModal _ovsViewModal = new();
        private MstPortschedule _mstPortschedule = new();
        private MsmVessel _msmVessel = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _exportDateTime = "";
        private string _vesselBackColor = DefaultColor.BackgroundColor;
        private string _portBackColor = DefaultColor.BackgroundColor;
        private string _berthCdBackColor = DefaultColor.BackgroundColor;
        private string _commodityNmEngBackColor = DefaultColor.BackgroundColor;
        private string _measurementBackColor = DefaultColor.BackgroundColor;
        private string _measurementUnitBackColor = DefaultColor.BackgroundColor;
        private string _startDateBackColor = DefaultColor.BackgroundColor;
        private string _startDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _startTimeTextColor = DefaultColor.DateEmptyTextColor;
        private string _startTimeBackColor = DefaultColor.BackgroundColor;
        private string _endDateBackColor = DefaultColor.BackgroundColor;
        private string _endDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _endTimeTextColor = DefaultColor.DateEmptyTextColor;
        private string _endTimeBackColor = DefaultColor.BackgroundColor;

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isDisabledItem = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInformationAsync();
                await LoadDisplayDataAsync();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SetUserInformationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async ValueTask LoadDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _mstPortschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
                _msmVessel = await VesselQueryService.FetchByVesselCdAsync(_mstPortschedule?.VesselCd);

                _ovsViewModal = new OvsViewModal(_mstPortschedule, _msmVessel);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await CancelButtonCallBack.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task SendButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                Validate();

                if (_errorMessages.Any())
                    return;

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void Validate()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                ResetInputItemBackColor();

                if (string.IsNullOrWhiteSpace(_ovsViewModal.CallSign))
                {
                    _vesselBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[船舶＊]が入力されていません。");
                }

                if (string.IsNullOrWhiteSpace(_ovsViewModal.BerthCd))
                {
                    _berthCdBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[バース＊]が入力されていません。");
                }

                if (_ovsViewModal.StartDate?.Date == null)
                {
                    _startDateBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[開始日時＊]が入力されていません。");
                }

                if (_ovsViewModal.StartDate?.Date < DateTime.Now.Date)
                {
                    _startDateBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("日付項目[開始日時＊]が正しくありません。");
                }

                if (_ovsViewModal.Stm?.TimeOfDay == null)
                {
                    _startTimeBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[積卸開始時刻]が入力されていません。");
                }

                if (_ovsViewModal.Stm?.TimeOfDay != null && DateTime.Now.Date == _ovsViewModal.StartDate?.Date)
                {
                    if (DateTime.Now.TimeOfDay > _ovsViewModal.Stm?.TimeOfDay)
                    {
                        _startTimeBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add("日付項目[積卸開始時刻]が正しくありません");
                    }
                }

                if (_ovsViewModal.EndDate?.Date == null)
                {
                    _endDateBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[終了日時＊]が入力されていません。");
                }

                if (_ovsViewModal.StartDate?.Date > _ovsViewModal.EndDate?.Date)
                {
                    _endDateBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("日付項目[終了日時＊]が正しくありません。");
                }

                if (_ovsViewModal.Etm?.TimeOfDay == null)
                {
                    _endTimeBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[積卸終了時刻]が入力されていません。");
                }

                if (_ovsViewModal.Etm?.TimeOfDay != null && _ovsViewModal.StartDate?.Date == _ovsViewModal.EndDate?.Date)
                {
                    if (_ovsViewModal.Stm?.TimeOfDay >= _ovsViewModal.Etm?.TimeOfDay)
                    {
                        _endTimeBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add("日付項目[積卸終了時刻]が正しくありません");
                    }
                }

                if (string.IsNullOrWhiteSpace(_ovsViewModal.CommodityNmEng))
                {
                    _commodityNmEngBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[品名＊]が入力されていません。");
                }

                if (_ovsViewModal.Measurement == null)
                {
                    _measurementBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[数量＊]が入力されていません。");
                }

                if (!DecimalExtensions.MatchesGrossWeightAndMeasurementFormat(_ovsViewModal.Measurement))
                {
                    _measurementBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("[数量＊]は整数部6桁、小数部3桁で入力してください。");
                }

                if (string.IsNullOrWhiteSpace(_ovsViewModal.MeasurementUnit))
                {
                    _measurementUnitBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[数量単位コード]が入力されていません。");
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ResetInputItemBackColor()
        {
            _vesselBackColor = DefaultColor.BackgroundColor;
            _portBackColor = DefaultColor.BackgroundColor;
            _berthCdBackColor = DefaultColor.BackgroundColor;
            _commodityNmEngBackColor = DefaultColor.BackgroundColor;
            _measurementBackColor = DefaultColor.BackgroundColor;
            _measurementBackColor = DefaultColor.BackgroundColor;
            _startDateBackColor = DefaultColor.BackgroundColor;
            _startTimeBackColor = DefaultColor.BackgroundColor;
            _endDateBackColor = DefaultColor.BackgroundColor;
            _endTimeBackColor = DefaultColor.BackgroundColor;
            _measurementUnitBackColor = DefaultColor.BackgroundColor;
        }

        private async Task CloseConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
                    _exportDateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                    _ovsViewModal.IsDisabledVesselNmEng = true;
                    _isDisabledItem = true;
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _errorMessages.Clear();
                });
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var naccsOvs = _ovsViewModal.ConvertToMstNaccsOvs(_operatorCd);

                await OvsTransactionService.SaveOvsAsync(naccsOvs, _mstPortschedule);

                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task StartDate_OnChangeAsync(ChangeEventArgs e)
        {
            _startDateTextColor = DefaultColor.DateEmptyTextColor;
            _ovsViewModal.StartDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _ovsViewModal.StartDate = Convert.ToDateTime(e.Value);
            _startDateTextColor = DefaultColor.TextColor;
        }

        private async Task EndDate_OnChangeAsync(ChangeEventArgs e)
        {
            _endDateTextColor = DefaultColor.DateEmptyTextColor;
            _ovsViewModal.EndDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _ovsViewModal.EndDate = Convert.ToDateTime(e.Value);
            _endDateTextColor = DefaultColor.TextColor;
        }

        private async Task StartTime_OnChangeAsync(ChangeEventArgs e)
        {
            _startTimeTextColor = DefaultColor.DateEmptyTextColor;
            _ovsViewModal.Stm = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _ovsViewModal.Stm = Convert.ToDateTime(e.Value);
            _startTimeTextColor = DefaultColor.TextColor;
        }

        private async Task EndTime_OnChangeAsync(ChangeEventArgs e)
        {
            _endTimeTextColor = DefaultColor.DateEmptyTextColor;
            _ovsViewModal.Etm = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _ovsViewModal.Etm = Convert.ToDateTime(e.Value);
            _endTimeTextColor = DefaultColor.TextColor;
        }
    }
}
