using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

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
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private List<MstContainer> _bookingContainerBeforeList = new();
        private List<MstContainer> _bookingContainerAfterList = new();
        private HashSet<MstContainer> _selectedContainers = new();
        private List<MstPortschedule> _portScheduleBeforeList = new();
        private List<MstPortschedule> _portScheduleAfterList = new();
        private List<MstBooking> _bookingList = new();
        private List<MstBooking> _msBookingList = new();
        private List<MsmVessel> _msmVesselList = new();
        private List<string> _errorMessageList = new();

        private MstBooking _targetBooking = new();
        private MstPortschedule _mstPortSchedule = new();
        private MsmVessel _msmVesselForBefore = new();
        private MsmVessel _msmVesselForAfter = new();
        private BookingContainerForView _beforeBooking = new();
        private BookingContainerForView _afterBooking = new();
        private User _user = new();

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private string _userName = "";
        private string _operatorCd;
        private int _createCyoAndCya = 1;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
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
            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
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
            Logger.WriteMethodFinished(_user.Name);
        }

        private async Task LoadLatestBookingContainerDataAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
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
            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask LoadRelatedDataAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                await LoadRequestBookingAsync();
                _bookingList = await MstBookingQueryService.FetchBookingContainerChangeListAsync(_targetBooking.ShippingCd, _user.OperatorCode.Value);
                _msmVesselList = await MsmVesselQueryService.FetchAllAsync();
                await LoadRelatedPortschedulesAsync();
                await LoadRequestedContainersAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask LoadRequestBookingAsync()
        {
            _targetBooking = await MstBookingQueryService.FetchByBookingIdAndOperatorCdAsync(RequestBookingId, _operatorCd);
            if (_targetBooking.OperatorCd is not string operatorCode)
                return;

            if (_user.IsMsAdministrator)
                _operatorCd = operatorCode;
        }

        private async Task LoadRelatedPortschedulesAsync()
        {
            var vesselCdList = _msmVesselList.CreateVesselCdList();
            _portScheduleAfterList = await MstPortscheduleQueryService.FetchByVesselCdListAndOperatorCdAsync(vesselCdList, _operatorCd);
            _portScheduleAfterList = _portScheduleAfterList
                .Where(x => _bookingList.Any(b => b.PortScheduleId == x.PortScheduleId))
                .ToList();

            _mstPortSchedule = _portScheduleAfterList.FindByPortscheduleIdAndOperatorCd(Convert.ToInt32(_targetBooking.PortScheduleId), _operatorCd) ?? new();
            _portScheduleBeforeList.Add(_mstPortSchedule);
        }

        private async ValueTask LoadRequestedContainersAsync()
        {
            var containerInfoIdList = RequestContainerInfoId?.Split(',') ?? Enumerable.Empty<string>();
            _bookingContainerBeforeList = await MstContainerQueryService.FetchByContainerInfoIdListAndOperatorCdAsync(containerInfoIdList, _operatorCd);
            _bookingContainerBeforeList = _bookingContainerBeforeList
                .OrderBy(b => b.ShippingCd)
                .ThenBy(b => b.ContainerNo)
                .ToList();
        }

        private void CreateDisplayData()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                SetBeforeBooking(_targetBooking, _mstPortSchedule);
                SetCyoCya();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void SetBeforeBooking(MstBooking booking, MstPortschedule portschedule)
        {
            var vessel = _msmVesselList.FindByVesselCd(booking.VesselCd);
            _beforeBooking = new(booking, vessel, portschedule);
        }

        private void SetCyoCya()
        {
            if (_mstPortSchedule?.NaccsProcessFlg != 1 && _mstPortSchedule?.NaccsProcessFlg != 2)
                _createCyoAndCya = 1;
            else if (_mstPortSchedule?.NaccsProcessFlg == 1)
                _createCyoAndCya = 2;
        }

        private async ValueTask AfterVesselSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                if (!int.TryParse(e.Value?.ToString(), out var portScheduleId))
                {
                    Logger.WriteMethodFinished(_user.Name);
                    return;
                }

                _afterBooking.PortScheduleId = portScheduleId;

                var portSchedule = _portScheduleAfterList.FindByPortscheduleId(_afterBooking.PortScheduleId);
                _afterBooking.VesselCd = portSchedule.VesselCd;
                _afterBooking.VoyageNo = portSchedule.ExpVoyageNo;
                _afterBooking.VoyageTextColor = portSchedule.TextColorExp ?? DefaultColor.TextColor;
                _afterBooking.VoyageBackColor = portSchedule.BackColorExp ?? DefaultColor.BackColor;

                _msmVesselForAfter = _msmVesselList.FindByVesselCd(portSchedule.VesselCd);
                _afterBooking.VesselNmJpn = _msmVesselForAfter.VesselNmJpn;
                _afterBooking.VesselTextColor = _msmVesselForAfter.TextColor ?? DefaultColor.TextColor;
                _afterBooking.VesselBackColor = _msmVesselForAfter.BackColor ?? DefaultColor.BackColor;

                _msBookingList = _bookingList
                    .Where(x => x.PortScheduleId == _afterBooking.PortScheduleId)
                    .ToList();

                _afterBooking.BookingId = _msBookingList.FindBookingIdByPortscheduleAndOperatorCd(portSchedule, _operatorCd);
                _afterBooking.BookingNo = _msBookingList.GetBookingNumber(_afterBooking.BookingId);
                _afterBooking.ShippingCd = portSchedule.ShippingCd;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask AfterBookingSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                if (!int.TryParse(e.Value?.ToString(), out var bookingId))
                    bookingId = 0;

                _afterBooking.BookingId = bookingId;
                _afterBooking.BookingNo = _msBookingList.GetBookingNumber(_afterBooking.BookingId);

                _bookingContainerAfterList = await MstContainerQueryService.FetchByBookingIdAsync(bookingId);
                _bookingContainerAfterList = _bookingContainerAfterList
                    .OrderBy(b => b.ShippingCd)
                    .ThenBy(b => b.ContainerNo)
                    .ToList();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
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
            Logger.WriteMethodFinished(_user.Name);
        }

        private string GetSelectedContainerRowStyle(MstContainer item, int rowIndex) => _selectedContainers.Contains(item) ? ListStyle.Row.Selected : "";

        private async Task CloseDialogAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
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
            Logger.WriteMethodFinished(_user.Name);
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                await BookingContainerChangeTransactionService.UpdateBookingContainerChangeAsync(_selectedContainers.ToList(), _beforeBooking,
                    _afterBooking, _operatorCd, _createCyoAndCya);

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
            Logger.WriteMethodFinished(_user.Name);
        }

        private async Task CloseSavedModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;

                await OnAfterSaved.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;

                if (_errorMessageList.Any())
                {
                    _errorMessageList.Clear();
                    Logger.WriteMethodFinished(_user.Name);
                    return;
                }

                await CloseDialogAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async Task NoButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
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
            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();
                    ResetInputErrors();

                    if (!_selectedContainers.Any())
                    {
                        _errorMessageList.Add("「コンテナ」を選択してください。");
                    }

                    if (string.IsNullOrWhiteSpace(_afterBooking.VesselCd))
                    {
                        _errorMessageList.Add("「本船」を選択してください。");
                        _afterBooking.VesselBackColor = DefaultColor.ErrorColor;
                    }

                    if (_afterBooking.BookingId <= 0 || string.IsNullOrWhiteSpace(_afterBooking.BookingNo) || _afterBooking.BookingId == _beforeBooking.BookingId)
                    {
                        _errorMessageList.Add("「Booking」を選択してください。");
                        _afterBooking.BookingNoBackColor = DefaultColor.ErrorColor;
                    }
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private void ResetInputErrors()
        {
            _afterBooking.VesselBackColor = DefaultColor.BackColor;
            _afterBooking.BookingNoBackColor = DefaultColor.BackColor;
        }
    }
}
