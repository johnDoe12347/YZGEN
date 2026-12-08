using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.N4906
{
    public partial class N4906 : ComponentBase
    {
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmNaccsTypeChangeQueryService MsmNaccsTypeChangeQueryService { get; set; } = null!;
        [Inject]
        public IDccTransactionService DccTransactionService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<N4906> Logger { get; set; } = null!;

        [Parameter]
        public int PortScheduleId { get; set; }
        [Parameter]
        public List<int> BookingList { get; set; }
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<ContainerInfoDataGridView> _containerInfoList = new();
        private List<ContainerInfoDataGridView> _displayContainerInfoList = new();
        private List<N4906DataGridView> _n4906DataGridViewList = new();
        private List<MstContainer> _mstContainerList = new();
        private List<MstBooking> _mstBookingList = new();
        private List<string> _errorMessages = new();

        private User _user = new();
        private MstPortschedule _selectedPortschedule = new();
        private MsmVessel _vessel = new();
        private N4906DataGridView _n4906DataGridView = new();
        private N4906DataGridView _displayN4906DataGridView = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _isDisplayName = "非表示 ▲";
        private string _governmentOfficeBackColor = DefaultColor.BackgroundColor;
        private string _companyNameBackColor = DefaultColor.BackgroundColor;
        private string _purposeOfTransportationBackColor = DefaultColor.BackgroundColor;
        private string _scheduledStartDateBackColor = DefaultColor.BackgroundColor;
        private string _scheduledEndDateBackColor = DefaultColor.BackColor;
        private string _shipmentBerthBackColor = DefaultColor.BackgroundColor;
        private string _productNameBaclColor = DefaultColor.BackgroundColor;
        private string _arrivalDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _scheduledStartDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _scheduledEndDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _arhBackColor = DefaultColor.BackgroundColor;

        private int _pageNumber = 1;
        private int _totalPageNumber = 0;

        private bool _isShow = false;
        private bool _showPrevious = false;
        private bool _showFirst = false;
        private bool _showNext = true;
        private bool _showLast = true;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isDisabled = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask CreateDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ClearDisplayData();

                if (PortScheduleId > 0)
                {
                    _selectedPortschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(PortScheduleId);
                    _vessel = await MsmVesselQueryService.FetchByVesselCdAsync(_selectedPortschedule?.VesselCd);
                    _n4906DataGridView = new N4906DataGridView(_selectedPortschedule, _vessel);
                    _scheduledStartDateTextColor = _n4906DataGridView.ScheduledStartDate != null ? DefaultColor.TextColor : DefaultColor.DateEmptyTextColor;
                    _arrivalDateTextColor = _n4906DataGridView.Eta != null ? DefaultColor.TextColor : DefaultColor.DateEmptyTextColor;

                    await DisplayContainerInfo(BookingList);
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DisplayContainerInfo(List<int> bookingList)
        {
            var reqGroupId = 1;

            _mstBookingList = await MstBookingQueryService.FetchByBookingIdListAsync(BookingList.Cast<int?>().ToList());

            foreach (var bookingId in bookingList)
            {
                var containerInfo = await MstContainerQueryService.FetchByBookingIdAndOperatorCdAsync(bookingId, _operatorCd);
                containerInfo = containerInfo.Where(c => !string.IsNullOrWhiteSpace(c.ContainerNo)).ToList();
                _mstContainerList.AddRange(containerInfo);

                var chunkedContainerInfoLists = containerInfo
                    .Select((item, index) => new { item, index })
                    .GroupBy(x => x.index / 200)
                    .Select(g => g.Select(x => x.item).ToList())
                    .ToList();

                foreach (var containerList in chunkedContainerInfoLists)
                {
                    await SetDisplayBookingInfo(bookingId, reqGroupId, containerList.Count());

                    foreach (var container in containerList)
                    {
                        var msmNaccsTypeChange = await MsmNaccsTypeChangeQueryService.FetchByContainerSizeContainerTypeAndContainerHeightAsync(container.ContainerSize, container.ContainerType, container.ContainerHeight);

                        _containerInfoList.Add(new ContainerInfoDataGridView(container, bookingId, msmNaccsTypeChange, reqGroupId));
                    }
                    reqGroupId++;
                }
            }

            _totalPageNumber = _n4906DataGridViewList.Count();
            _containerInfoList = _containerInfoList
                .OrderBy(x => x.ContainerNo)
                .ToList();

            await SetFirstPage();
        }

        private async Task SetDisplayBookingInfo(int bookingId, int reqGroupId, int cnrCount)
        {
            var booking = await MstBookingQueryService.FetchByBookingIdAsync(bookingId);

            if (string.IsNullOrEmpty(_n4906DataGridView.Arh))
                _n4906DataGridView.Arh = booking?.FinalDestinationCd;

            _n4906DataGridViewList.Add(new N4906DataGridView(_selectedPortschedule, _vessel, booking, reqGroupId, cnrCount));
        }

        private async ValueTask SetFirstPage()
        {
            if (_pageNumber == 1)
            {
                _displayContainerInfoList = await FindDisplayContainerInfoList(_pageNumber);
                _displayN4906DataGridView = await FindDisplayN4906DataGridViewInfo(_pageNumber - 1);
            }

            if (_totalPageNumber == 1)
            {
                _showNext = false;
                _showLast = false;
            }
        }

        private async Task<N4906DataGridView> FindDisplayN4906DataGridViewInfo(int index)
        {
            return _displayN4906DataGridView = _n4906DataGridViewList[index];
        }

        private void ClearDisplayData()
        {
            _errorMessages.Clear();
            _n4906DataGridView = new();
            _containerInfoList.Clear();
            _displayContainerInfoList.Clear();
            _mstContainerList.Clear();
            _mstBookingList.Clear();
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async Task ShowHideButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!_isShow)
                {
                    _isShow = true;
                    _isDisplayName = "表示 ▼";
                }
                else
                {
                    _isShow = false;
                    _isDisplayName = "非表示 ▲";
                }
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task NextBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _displayContainerInfoList.Clear();
                _pageNumber++;

                if (_pageNumber == _totalPageNumber)
                {
                    _showNext = false;
                    _showLast = false;
                }

                _showPrevious = true;
                _showFirst = true;
                _displayContainerInfoList = await FindDisplayContainerInfoList(_pageNumber);
                _displayN4906DataGridView = await FindDisplayN4906DataGridViewInfo(_pageNumber - 1);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task LastBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _displayContainerInfoList.Clear();
                _pageNumber = _totalPageNumber;

                _showPrevious = true;
                _showFirst = true;

                _showNext = false;
                _showLast = false;
                _displayContainerInfoList = await FindDisplayContainerInfoList(_pageNumber);
                _displayN4906DataGridView = await FindDisplayN4906DataGridViewInfo(_pageNumber - 1);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task PreviousBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _displayContainerInfoList.Clear();
                _pageNumber--;

                if (_pageNumber == 1)
                {
                    _showPrevious = false;
                    _showFirst = false;
                }

                _showNext = true;
                _showLast = true;

                _displayContainerInfoList = await FindDisplayContainerInfoList(_pageNumber);
                _displayN4906DataGridView = await FindDisplayN4906DataGridViewInfo(_pageNumber - 1);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task FirstBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _displayContainerInfoList.Clear();
                _pageNumber = 1;

                _showPrevious = false;
                _showFirst = false;

                _showNext = true;
                _showLast = true;
                _displayContainerInfoList = await FindDisplayContainerInfoList(_pageNumber);
                _displayN4906DataGridView = await FindDisplayN4906DataGridViewInfo(_pageNumber - 1);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ScheduledStartDate_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _scheduledStartDateTextColor = DefaultColor.DateEmptyTextColor;

                if (string.IsNullOrWhiteSpace(e.Value.ToString()))
                {
                    _n4906DataGridView.ScheduledStartDate = null;
                    return;
                }

                _n4906DataGridView.ScheduledStartDate = Convert.ToDateTime(e.Value);
                _scheduledStartDateTextColor = DefaultColor.TextColor;

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ScheduledEndDate_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _scheduledEndDateTextColor = DefaultColor.DateEmptyTextColor;

                if (string.IsNullOrWhiteSpace(e.Value.ToString()))
                {
                    _n4906DataGridView.ScheduledEndDate = null;
                    return;
                }

                _n4906DataGridView.ScheduledEndDate = Convert.ToDateTime(e.Value);
                _scheduledEndDateTextColor = DefaultColor.TextColor;

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task<List<ContainerInfoDataGridView>> FindDisplayContainerInfoList(int index)
        {
            return _containerInfoList.Where(x => x.ReqGroupId == index).ToList();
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
                await ValidateAsync();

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

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                ResetInputItemBackColor();

                if (string.IsNullOrWhiteSpace(_n4906DataGridView.GovernmentOffice))
                {
                    _governmentOfficeBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[書類提出先官署]が入力されていません。");
                }

                if (string.IsNullOrWhiteSpace(_n4906DataGridView.CompanyName))
                {
                    _companyNameBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[自社・他社　＊]が入力されていません。");
                }

                if (string.IsNullOrWhiteSpace(_n4906DataGridView.PurposeOfTransportation))
                {
                    _purposeOfTransportationBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[運送目的　＊]が入力されていません。");
                }

                if (_n4906DataGridView.ScheduledStartDate == null)
                {
                    _errorMessages.Add("必須項目[運送開始予定日　＊]が入力されていません。");
                    _scheduledStartDateBackColor = DefaultColor.ErrorColor;
                }

                if (_n4906DataGridView.ScheduledStartDate?.Date < DateTime.Now.Date)
                {
                    _errorMessages.Add("日付項目[運送開始予定日　＊]が正しくありません。");
                    _scheduledStartDateBackColor = DefaultColor.ErrorColor;
                }

                if (_n4906DataGridView.ScheduledEndDate?.Date < _n4906DataGridView.ScheduledStartDate?.Date)
                {
                    _errorMessages.Add("日付項目[運送終了予定日]が正しくありません。");
                    _scheduledEndDateBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_n4906DataGridView.ShipmentBerth))
                {
                    _errorMessages.Add("必須項目[発送地バース]が入力されていません。");
                    _shipmentBerthBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_n4906DataGridView.Arh))
                {
                    _errorMessages.Add("必須項目[到着地港　＊]が入力されていません。");
                    _arhBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_displayN4906DataGridView.CommodityNmEng))
                {
                    _errorMessages.Add("必須項目[品名　＊]が入力されていません。");
                    _productNameBaclColor = DefaultColor.ErrorColor;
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
            _governmentOfficeBackColor = DefaultColor.BackgroundColor;
            _companyNameBackColor = DefaultColor.BackgroundColor;
            _purposeOfTransportationBackColor = DefaultColor.BackgroundColor;
            _scheduledStartDateBackColor = DefaultColor.BackgroundColor;
            _scheduledEndDateBackColor = DefaultColor.BackColor;
            _shipmentBerthBackColor = DefaultColor.BackgroundColor;
            _productNameBaclColor = DefaultColor.BackgroundColor;
            _arhBackColor = DefaultColor.BackgroundColor;
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var mstNaccsDccList = _n4906DataGridViewList.Select(x => x.ConvertToMstNaccsDCC(_operatorCd)).ToList();

                await DccTransactionService.SaveDccAsync(mstNaccsDccList, _containerInfoList, _mstContainerList, _mstBookingList);

                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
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
                    _isDisabled = true;
                    _scheduledEndDateBackColor = DefaultColor.DisabledColor;
                    _showsConfirmationModal = false;
                    _errorMessages.Clear();
                    _showsSavedMessageModal = false;
                    _n4906DataGridView.SystemDateTime = DateTime.Now;
                });
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }
    }
}
