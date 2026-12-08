using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS020
{
    public enum SelectRange
    {
        All,
        SameShippingCode,
        OneBooking,
    }

    public partial class MS020 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS020;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IBookingChangeTransactionService BookingChangeTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<MS020> Logger { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;
        [Parameter]
        public int PortScheduleId { get; set; }
        [Parameter]
        public int BookingId { get; set; }
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }

        private string _userName;
        private string _operatorCd;
        private string _inputBookingNo;
        private string _bookingNo;
        private string _inputVesselCd;
        private string _inputExpVoyageNo;
        private string _inputShippingCd;

        private SelectRange _selectRange = SelectRange.All;

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _inputBookingCheck = false;

        private List<MstPortschedule> _mstPortScheduleList = new();
        private List<MstPortschedule> _expVoyageList = new();
        private List<MsmVessel> _msmVesselList = new();
        private List<MstBooking> _shippingCdList = new();
        private List<MstBooking> _mstBookingList = new();
        private List<MstBooking> _changingBookings = new();
        private List<string> _errorMessageList = new();

        private User _user = new();
        private MstPortschedule? _mstPortSchedule = new();
        private MsmVessel _msmVessel = new();
        private MstBooking _mstBooking = new();
        private MstPortschedule _selectPortSchedule = new();
        private MsmVessel _selectVessel = new();

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await AuthenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async ValueTask LoadDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (PortScheduleId <= 0)
                    throw new InvalidOperationException();

                _mstPortSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);

                if (_mstPortSchedule is null)
                    throw new DataNotFoundException();

                _msmVesselList = await MsmVesselQueryService.FetchAllAsync();
                _mstPortScheduleList = await CreatePortSchedulesAsync();

                _mstBookingList = await MstBookingQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
                _shippingCdList = _mstBookingList
                    .Where(x => !string.IsNullOrWhiteSpace(x.ShippingCd))
                    .DistinctBy(x => x.ShippingCd)
                    .OrderBy(x => x.ShippingCd)
                    .ToList();

                _mstBooking = _mstBookingList.Find(b => b.BookingId == BookingId);

                if (_mstBooking is not null)
                {
                    _bookingNo = _mstBooking.BookingNo ?? "";
                    _inputShippingCd = _mstBooking.ShippingCd ?? "";
                }

                _msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(_mstPortSchedule.VesselCd);
            }
            catch (InvalidOperationException ex)
            {
                _errorMessageList.Add("「本船」が選択されていません。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            catch (DataNotFoundException ex)
            {
                _errorMessageList.Add("検索条件と一致する本船がありませんでした。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask<List<MstPortschedule>> CreatePortSchedulesAsync()
        {
            var portSchedules = new List<MstPortschedule>();
            Logger.WriteMethodStarted(_userName);
            try
            {
                portSchedules = await MstPortscheduleQueryService.FetchExportPortscheduleAsync(_operatorCd);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
            return portSchedules;
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                SetChangingBookings();
                await ValidateForSaveAsync();
                if (_errorMessageList.Any())
                    throw new InvalidOperationException();

                _showsConfirmationModal = true;
            }
            catch (InvalidOperationException ex)
            {
                Logger.WriteExpectedExceptionOccured(ex);
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void SetChangingBookings()
        {
            if (_selectRange == SelectRange.All)
            {
                _changingBookings = _mstBookingList;
            }
            else if (_selectRange == SelectRange.SameShippingCode)
            {
                _changingBookings = _mstBookingList
                    .Where(b => b.ShippingCd == _inputShippingCd)
                    .ToList();
            }
            else if (_selectRange == SelectRange.OneBooking)
            {
                var booking = _mstBookingList.First(b => b.BookingId == _mstBooking.BookingId);

                if (_inputBookingCheck)
                    booking.BookingNo = _inputBookingNo;

                _changingBookings = new List<MstBooking> { booking, };
            }
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await BookingChangeTransactionService.ExecuteAsync(_changingBookings, _selectPortSchedule, _userName);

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
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();

                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseSaveModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();

                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                });

                await OnAfterSaved.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CancelModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await CancelButtonCallBack.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void RadioBtnClick(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!int.TryParse(e.Value?.ToString(), out var value))
                    return;

                _selectRange = (SelectRange)value;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BookingNoSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e.Value == null)
                    return;

                BookingId = Convert.ToInt32(e.Value.ToString());

                _mstBooking = _mstBookingList.Find(b => b.BookingId == BookingId);

                if (_mstBooking is not null)
                    _bookingNo = _mstBooking.BookingNo;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task VesselVoyageSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _expVoyageList.Clear();

                if (e.Value == null)
                    return;

                _inputVesselCd = e.Value.ToString();

                _expVoyageList = _mstPortScheduleList.Where(x => x.VesselCd == _inputVesselCd).ToList();

                _selectVessel = _msmVesselList.FindByVesselCd(_inputVesselCd);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ExpVoyageSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e.Value == null)
                    return;

                _inputExpVoyageNo = e.Value.ToString();

                _selectPortSchedule = _mstPortScheduleList
                    .Where(x =>
                        x.VesselCd == _inputVesselCd
                        && x.ExpVoyageNo == _inputExpVoyageNo)
                    .FirstOrDefault();

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask ValidateForSaveAsync()
        {
            if (!_mstPortScheduleList.Any(x
                    => x.VesselCd == _inputVesselCd
                    && x.ExpVoyageNo == _inputExpVoyageNo))
            {
                var message = "「本船」と「輸出VOY」を選択してください。";
                _errorMessageList.Add(message);
            }

            if (_selectRange == SelectRange.SameShippingCode)
                ValidateShippingCode();
            else if (_selectRange == SelectRange.OneBooking && _inputBookingCheck)
                ValidateNewBookingNumber();
            await ValidateSameBookingExistance();
        }

        private void ValidateShippingCode()
        {
            if (!string.IsNullOrWhiteSpace(_inputShippingCd))
                return;

            var message = "「船社」を選択してください。";
            _errorMessageList.Add(message);
        }

        private void ValidateNewBookingNumber()
        {
            if (!string.IsNullOrWhiteSpace(_inputBookingNo))
                return;

            var message = "「新規Booking番号」を入力してください。";
            _errorMessageList.Add(message);
        }

        private async Task ValidateSameBookingExistance()
        {
            var hasSameBookings = await MstBookingQueryService.HasSameBookingNumberAsync(_selectPortSchedule, _changingBookings);
            if (!hasSameBookings)
                return;

            var message = "変更先の本船に同一のBooking NOが存在します。";
            _errorMessageList.Add(message);
        }
    }
}
