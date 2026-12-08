using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;

namespace MS_WEB.Pages.MS024
{
    public partial class MS024 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS024;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IBookingContainerChangeTransactionService BookingContainerChangeTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS024> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int RequestBookingId { get; set; }
        [Parameter]
        public string RequestContainerInfoId { get; set; }

        private List<MstContainer> _mstContainerInfoList = new();
        private List<MstPortschedule> _mstPortScheduleList = new();
        private List<MstBooking> _msBookingList = new();
        private List<MsmVessel> _msmVesselList = new();
        private List<string> _errorMessageList = new();

        private MstBooking _mstBooking = new();
        private MstPortschedule _mstPortSchedule = new();
        private MsmVessel _msmVesselForBefore = new();
        private MsmVessel _msmVesselForAfter = new();
        private BookingContainerForView _bookingContainerBefore = new();
        private BookingContainerForView _bookingContainerAfter = new();
        private User _user = new();

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private string _userName = "";
        private string _operatorCd;
        private int _createCyoAndCya;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadLatestBookingContainerDataAsync();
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

        private async Task LoadLatestBookingContainerDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadLatestBookingContainerDataAsync));
            try
            {
                await LoadRelatedDataAsync();
                CreateDisplayData();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadLatestBookingContainerDataAsync));
        }

        private async ValueTask LoadRelatedDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadRelatedDataAsync));
            try
            {
                var containerInfoIdList = RequestContainerInfoId?.Split(',') ?? Enumerable.Empty<string>();

                _mstBooking = await MstBookingQueryService.FetchByBookingIdAndOperatorCdAsync(RequestBookingId, _operatorCd);
                _msmVesselList = await MsmVesselQueryService.FetchAllAsync();
                var vesselCdList = _msmVesselList.CreateVesselCdList();
                _mstPortScheduleList = await MstPortscheduleQueryService.FetchByVesselCdListAndOperatorCdAsync(vesselCdList, _operatorCd);
                _mstPortSchedule = _mstPortScheduleList.FindByPortscheduleIdAndOperatorCd(Convert.ToInt32(_mstBooking.PortScheduleId), _operatorCd);
                _msmVesselForBefore = _msmVesselList.FindByVesselCd(_mstPortSchedule.VesselCd);
                _mstContainerInfoList = await MstContainerQueryService.FetchByContainerInfoIdListAndOperatorCdAsync(containerInfoIdList, _operatorCd);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadRelatedDataAsync));
        }

        private void CreateDisplayData()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayData));
            try
            {
                _bookingContainerBefore.ShippingCd = _mstBooking.ShippingCd;
                _bookingContainerBefore.PortScheduleId = _mstPortSchedule.PortScheduleId;
                _bookingContainerBefore.VesselCd = _mstPortSchedule.VesselCd;
                _bookingContainerBefore.VoyageNo = _mstPortSchedule.ExpVoyageNo;
                _bookingContainerBefore.TextColorExp = _mstPortSchedule.TextColorExp;
                _bookingContainerBefore.BackColorExp = _mstPortSchedule.BackColorExp;
                _bookingContainerBefore.VesselNmJpn = _mstContainerInfoList.FindVesselNmJpnByPortScheduleId(_mstPortSchedule.PortScheduleId);
                _bookingContainerBefore.BackColor = _msmVesselForBefore.BackColor;
                _bookingContainerBefore.TextColor = _msmVesselForBefore.TextColor;

                if (_mstPortSchedule.NaccsProcessFlg != 1 && _mstPortSchedule.NaccsProcessFlg != 2)
                    _createCyoAndCya = 1;
                else if (_mstPortSchedule.NaccsProcessFlg == 1)
                    _createCyoAndCya = 2;

                _bookingContainerBefore.BookingNo = _mstBooking.BookingNo;
                _bookingContainerBefore.BookingId = RequestBookingId;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
                _bookingContainerBefore = null;
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayData));
        }

        private async Task AfterVesselSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(AfterVesselSelectBox_OnChangeAsync));
            try
            {
                var portSchedule = new MstPortschedule();

                if (e == null)
                {
                    Logger.WriteMethodFinished(_userName, nameof(AfterVesselSelectBox_OnChangeAsync));
                    return;
                }

                _bookingContainerAfter.PortScheduleId = int.Parse(e.Value.ToString());

                _msBookingList = await MstBookingQueryService.FetchByPortScheduleIdAndOperatorCdAsync(_bookingContainerAfter.PortScheduleId, _operatorCd);

                if (_msBookingList == null || _msBookingList.Count == 0)
                {
                    _errorMessageList.Add("データを取得できませんでした。");
                    return;
                }

                portSchedule = _mstPortScheduleList.FindByPortscheduleId(_bookingContainerAfter.PortScheduleId);

                _bookingContainerAfter.BookingId = _msBookingList.FindBookingIdByPortscheduleAndOperatorCd(portSchedule, _operatorCd);

                _bookingContainerAfter.VesselCd = portSchedule.VesselCd;
                _bookingContainerAfter.VoyageNo = portSchedule.ExpVoyageNo;
                _bookingContainerAfter.TextColorExp = portSchedule.TextColorExp;
                _bookingContainerAfter.BackColorExp = portSchedule.BackColorExp;
                _bookingContainerAfter.ShippingCd = portSchedule.ShippingCd;
                _bookingContainerAfter.VesselNmJpn = _mstContainerInfoList.FindVesselNmJpnByPortScheduleId(portSchedule.PortScheduleId);

                _msmVesselForAfter = _msmVesselList.FindByVesselCd(portSchedule.VesselCd);

                _bookingContainerAfter.TextColor = _msmVesselForAfter.TextColor;
                _bookingContainerAfter.BackColor = _msmVesselForAfter.BackColor;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AfterVesselSelectBox_OnChangeAsync));
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                await ValidateAsync();

                if (_errorMessageList.Any())
                    return;

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveButton_OnClickAsync));
        }

        private async Task CloseDialogAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDialogAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseDialogAsync));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                await BookingContainerChangeTransactionService.UpdateBookingContainerChangeAsync(_mstContainerInfoList, _bookingContainerBefore,
                    _bookingContainerAfter, _operatorCd, _createCyoAndCya);

                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
            }
            catch (InvalidOperationException ex)
            {
                Logger.WriteExpectedExceptionOccured(ex);
                _errorMessageList.Add(ex.Message);
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;

                if (_errorMessageList.Any())
                {
                    _errorMessageList.Clear();
                    Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
                    return;
                }

                await CloseDialogAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async Task NoButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NoButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NoButton_OnClickAsync));
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateAsync));
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();
                    ResetInputErrors();

                    if (string.IsNullOrWhiteSpace(_bookingContainerAfter.VesselCd))
                    {
                        _errorMessageList.Add("「本船」が選択されていません。");
                        _bookingContainerAfter.BackColor = DefaultColor.ErrorColor;
                    }

                    if (string.IsNullOrWhiteSpace(_bookingContainerAfter.BookingNo))
                    {
                        _errorMessageList.Add("「Booking」が選択されていません。");
                        _bookingContainerAfter.BookingNoBackColor = DefaultColor.ErrorColor;
                    }
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateAsync));
        }

        private void ResetInputErrors()
        {
            _bookingContainerAfter.BackColor = DefaultColor.BackColor;
            _bookingContainerAfter.BookingNoBackColor = DefaultColor.BackColor;
        }
    }
}
