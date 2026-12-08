using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using MudBlazor;

namespace MS_WEB.Pages.MS020
{
    public partial class MS020 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS020;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMstInspectionsQueryService MstInspectionsQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS020> Logger { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;

        [Parameter]
        public int? PortScheduleId { get; set; }

        private int _transhipContainerCount = 0;
        private int _unarrivedContainerCount = 0;
        private string _inputBookingNo = "";
        private string _inputBookingNoBackColor = "";
        private string _inputVesselCdBackColor = "";
        private string _userName = "";
        private string _operatorCd;

        private bool _showsErrorMessageModal = false;
        private bool _showsBookingListModal = false;
        private bool _showsLoadingIcon = false;
        private bool _isSearchProcess = false;
        private string _errorTitle = "";

        private List<FGUnarrivedContainer> _unarrivedContainerList = new();
        private List<MsmVessel> _msmVessels = new();
        private List<MsmShippingLine> _msmShippingLines = new();
        private List<MsmTerminal> _msmTerminals = new();
        private List<MstPortschedule> _portSchedules = new();
        private List<MstContainer> _containers = new();
        private List<MstPermission> _permissions = new();
        private List<YotWorkResult> _workResultsVO = new();
        private List<YotWorkResult> _workResultsEI = new();
        private List<MstInspection> _inspections = new();
        private List<FGProgressShipping> _progressShippings = new();
        private List<FGProgressShipping> _selectedProgressShippings = new();
        private List<FGProgressBooking> _progressBookings = new();
        private List<FGProgressBooking> _selectedProgressBookings = new();
        private List<FGProgressContainer> _progressContainers = new();
        private List<FGProgressContainer> _selectedProgressContainers = new();
        private List<FGUnarrivedContainer> _selectedProgressUnarrivedContainers = new();
        private List<string> _errorMessages = new();

        private MsmVessel? _selectedVessel = new();
        private User _user = new();
        private List<MstBooking> _bookings = new();
        private MstPortschedule? _selectedPortSchedule = new();

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await InitializeAsync();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
        }

        private async ValueTask InitializeAsync()
        {
            _msmVessels = await MsmVesselQueryService.FetchAllAsync();
            _msmShippingLines = await MsmShippingLineQueryService.FetchAllAsync();
            _msmTerminals = await MsmTerminalQueryService.FetchAllAsync();
            _portSchedules = await CreatePortSchedulesAsync();

            if (PortScheduleId.HasValue && PortScheduleId.Value > 0)
            {
                //入港予定選択
                await selectPortSchedule(PortScheduleId.Value, _operatorCd);
            }
        }

        private async ValueTask SetUserInfomationAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SetUserInfomationAsync));
            try
            {
                _userName = await AuthenticationStateTask.GetUserNameAsync();
                _user = await UsersQueryService.FetchByUserName(_userName);
                _operatorCd = _user.OperatorCode.Value;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SetUserInfomationAsync));
        }

        /// <summary>
        /// 本船選択
        /// </summary>
        private async Task VesselVoyageSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VesselVoyageSelectBox_OnChange));
            try
            {
                _inputBookingNo = "";
                _inputBookingNoBackColor = DefaultColor.BackColor;

                _unarrivedContainerCount = 0;
                _unarrivedContainerList.Clear();

                if (e == null || e.Value == null) return;
                int portScheduleId;
                if (!int.TryParse(e.Value.ToString(), out portScheduleId)) return;

                //入港予定選択
                await selectPortSchedule(portScheduleId, _operatorCd);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(VesselVoyageSelectBox_OnChange));
        }

        private async ValueTask selectPortSchedule(int portScheduleId, string operatorCd)
        {
            _selectedPortSchedule = _portSchedules.Find(x => x.PortScheduleId == portScheduleId);

            if (_selectedPortSchedule == null)
            {
                _selectedPortSchedule = new();
                _selectedVessel = new();
                _bookings.Clear();
                _containers.Clear();
                return;
            }

            _progressShippings.Clear();
            _progressBookings.Clear();
            _progressContainers.Clear();

            _selectedVessel = _msmVessels.FindByVesselCd(_selectedPortSchedule.VesselCd);
            _bookings = await MstBookingQueryService.FetchByPortScheduleIdAndBookingNoAndOperatorCdAsync(portScheduleId, _inputBookingNo, _operatorCd);

            var blIdList = await MstBlQueryService.FetchBlIdListBySecondVesselCdAndSecondVoyageNoAsync(_selectedPortSchedule.VesselCd, _selectedPortSchedule.ExpVoyageNo);

            var bookingId = 0;

            if (!string.IsNullOrWhiteSpace(_inputBookingNo))
                bookingId = await MstBookingQueryService.FetchByBookingIdDescAsync(_inputBookingNo);

            var containerList = await MstContainerQueryService.FetchExportAndTranshipVesselAsync(_selectedPortSchedule.PortScheduleId, _operatorCd, bookingId);

            _containers = containerList.FindExportContainerList();
            _transhipContainerCount = containerList.TotalTranshipContainer();

            await LoadUnarriveContainer(bookingId);

            //手動で再描画
            this.StateHasChanged();
        }

        private async Task BtnCloseUnarrivedContainerList_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnCloseUnarrivedContainerList_OnClickAsync));
            try
            {
                _showsBookingListModal = false;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnCloseUnarrivedContainerList_OnClickAsync));
        }

        /// <summary>
        /// 検索ボタン
        /// </summary>
        private async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SearchButton_OnClickAsync));
            try
            {
                if (_isSearchProcess) return;
                ShowLoadingIcon();
                _isSearchProcess = true;

                ResetInputErrors();

                if (!string.IsNullOrWhiteSpace(_inputBookingNo))
                    await LoadDataByBookingNoAsync();
                else
                    await selectPortSchedule(_selectedPortSchedule.PortScheduleId, _operatorCd);

                if (_errorMessages.Any())
                {
                    return;
                }

                if (string.IsNullOrEmpty(_selectedPortSchedule?.VesselCd))
                {
                    //エラーメッセージ表示
                    _inputVesselCdBackColor = DefaultColor.ErrorColor;
                    ShowErrorMessageBox(ErrorMessage._portScheduleSelectionRequired);
                    return;
                }

                await loadFlexGridProgressShipping();

                if (_errorMessages.Any())
                    return;

            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchProcess = false;
            }
            Logger.WriteMethodFinished(_userName, nameof(SearchButton_OnClickAsync));
        }

        private async ValueTask loadFlexGridProgressShipping()
        {
            if (_selectedPortSchedule == null) return;

            _progressShippings.Clear();
            _progressBookings.Clear();
            _progressContainers.Clear();

            _bookings = await MstBookingQueryService.FetchByPortScheduleIdAndBookingNoAndOperatorCdAsync(_selectedPortSchedule.PortScheduleId, _inputBookingNo, _operatorCd);
            if (_bookings == null || _bookings.Count == 0)
            {
                //エラーメッセージ表示
                ShowErrorMessageBox(ErrorMessage._searchBookingNotFound);
                return;
            }
            var shippingCdList = _bookings.FindShippingCdList();

            _permissions = await MstPermissionQueryService.FetchByPortScheduleIdAsync(_selectedPortSchedule.PortScheduleId);
            _inspections = await MstInspectionsQueryService.FetchByPortScheduleIdAsync(_selectedPortSchedule.PortScheduleId);
            _workResultsVO = await YotWorkResultQueryService.FetchByContainerInfoIdsAsync(_containers.ConvertAll(c => c.ContainerInfoId).ToList(), "VO", "3");
            _workResultsEI = await YotWorkResultQueryService.FetchByContainerInfoIdsAsync(_containers.ConvertAll(c => c.ContainerInfoId).ToList(), "EI", "3");

            foreach (var shippingCd in shippingCdList)
            {
                var fgProgressShipping = new FGProgressShipping(shippingCd, _bookings, _msmTerminals, _containers, _workResultsVO, _workResultsEI, _permissions, _msmShippingLines);
                _progressShippings.Add(fgProgressShipping);
            }
        }

        private void ProgressShippingGridView_RowClick(DataGridRowClickEventArgs<FGProgressShipping> selectedRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(ProgressShippingGridView_RowClick));
            try
            {
                _progressBookings.Clear();
                _progressContainers.Clear();

                FGProgressShipping previousItem = _selectedProgressShippings.FirstOrDefault();

                if (selectedRow.Item != null && selectedRow.Item.Equals(previousItem))
                {
                    _selectedProgressShippings.Clear();
                }
                else
                {
                    _selectedProgressShippings.Clear();
                    _selectedProgressShippings.Add(selectedRow.Item);

                    var bookingList = _bookings.FindBookingListByShippingCd(selectedRow.Item.ShippingCd);

                    foreach (var booking in bookingList)
                    {
                        var fgProgressBooking = new FGProgressBooking(booking, _containers, _workResultsVO, _workResultsEI, _permissions, _msmTerminals);
                        _progressBookings.Add(fgProgressBooking);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ProgressShippingGridView_RowClick));
        }

        private void ProgressBookingGridView_RowClick(DataGridRowClickEventArgs<FGProgressBooking> selectedRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(ProgressBookingGridView_RowClick));
            try
            {
                _progressContainers.Clear();

                FGProgressBooking previousItem = _selectedProgressBookings.FirstOrDefault();

                if (selectedRow.Item != null && selectedRow.Item.Equals(previousItem))
                {
                    _selectedProgressBookings.Clear();
                }
                else
                {
                    _selectedProgressBookings.Clear();
                    _selectedProgressBookings.Add(selectedRow.Item);

                    var containerList = _containers.FindBookingandShippingContainerList(selectedRow.Item.BookingId, selectedRow.Item.ShippingCd);
                    foreach (var container in containerList)
                    {
                        var permission = _permissions.FindAll(p => p.ContainerInfoId == container.ContainerInfoId).ToList();
                        var inspection = _inspections.FindAll(p => p.ContainerInfoId == container.ContainerInfoId).ToList();
                        var workResultsVO = _workResultsVO.FindByContainerInfoIdList(container.ContainerInfoId);
                        var workResultsEI = _workResultsEI.FindByContainerInfoIdList(container.ContainerInfoId);

                        var progressContainer = new FGProgressContainer(container, permission, inspection, workResultsVO, workResultsEI);
                        _progressContainers.Add(progressContainer);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ProgressBookingGridView_RowClick));
        }

        private void ProgressContainerGridView_RowClick(DataGridRowClickEventArgs<FGProgressContainer> selectedRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(ProgressContainerGridView_RowClick));
            try
            {
                FGProgressContainer previousItem = _selectedProgressContainers.FirstOrDefault();

                if (selectedRow.Item != null && selectedRow.Item.Equals(previousItem))
                {
                    _selectedProgressContainers.Clear();
                }
                else
                {
                    _selectedProgressContainers.Clear();
                    _selectedProgressContainers.Add(selectedRow.Item);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ProgressContainerGridView_RowClick));
        }

        private void ProgressUnarrivedContainerGridView_RowOnClick(DataGridRowClickEventArgs<FGUnarrivedContainer> selectedRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(ProgressUnarrivedContainerGridView_RowOnClick));
            try
            {
                FGUnarrivedContainer previousItem = _selectedProgressUnarrivedContainers.FirstOrDefault();

                if (selectedRow.Item != null && selectedRow.Item.Equals(previousItem))
                {
                    _selectedProgressUnarrivedContainers.Clear();
                }
                else
                {
                    _selectedProgressUnarrivedContainers.Clear();
                    _selectedProgressUnarrivedContainers.Add(selectedRow.Item);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ProgressUnarrivedContainerGridView_RowOnClick));
        }

        private int Full20 => _containers.TotalFull20SizeContainer();
        private int Empty20 => _containers.TotalEmpty20SizeContainer();
        private int Full40 => _containers.TotalFull40SizeContainer();
        private int Empty40 => _containers.TotalEmpty40SizeContainer();
        private int FullTTL => _containers.TotalFullContainer();
        private int EmptyTTL => _containers.TotalEmptyContainer();
        private int GTTL => _containers.Count();
        private int TSTTL => _transhipContainerCount;

        private void ShowErrorMessageBox(string message, string title = "エラー")
        {
            _errorMessages.Clear();
            _errorMessages.Add(message);
            _errorTitle = title;
            _showsErrorMessageModal = true;
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));

            try
            {
                _isSearchProcess = false;
                _showsErrorMessageModal = false;
                _isSearchProcess = false;
                _errorMessages.Clear();
            }
            catch (Exception ex)
            {
                _isSearchProcess = false;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async Task BtnShowUnarriveContainerListInfo_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnShowUnarriveContainerListInfo_OnClickAsync));
            try
            {
                _showsBookingListModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnShowUnarriveContainerListInfo_OnClickAsync));
        }

        private async Task EnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(EnterKey_OnKeyUpAsync));

            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                if (_isSearchProcess) return;

                _isSearchProcess = true;

                ShowLoadingIcon();

                ResetInputErrors();

                if (string.IsNullOrWhiteSpace(_inputBookingNo))
                {
                    _inputBookingNoBackColor = DefaultColor.ErrorColor;
                    ShowErrorMessageBox("Booking No.が入力されていません。");
                    Logger.WriteMethodFinished(_userName, nameof(EnterKey_OnKeyUpAsync));
                    return;
                }

                await LoadDataByBookingNoAsync();
                await loadFlexGridProgressShipping();

                if (_errorMessages.Any())
                    return;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchProcess = false;
            }
            Logger.WriteMethodFinished(_userName, nameof(EnterKey_OnKeyUpAsync));
        }

        private async ValueTask LoadDataByBookingNoAsync()
        {
            _unarrivedContainerCount = 0;
            _unarrivedContainerList.Clear();

            var mstBookingList = await MstBookingQueryService.FetchByBookingNoAndOperatorCdsync(_inputBookingNo, _operatorCd);

            if (!mstBookingList.Any())
            {
                _inputBookingNoBackColor = DefaultColor.ErrorColor;
                ShowErrorMessageBox(ErrorMessage._searchBookingNotFound);
                return;
            }

            var portScheduleIdList = mstBookingList.FindPortscheduleIdList();

            var mstPorstScheduleList = await MstPortScheduleQueryService.FetchByPortscheduleIdListAsync(portScheduleIdList);

            if (!mstPorstScheduleList.Any())
            {
                _inputBookingNoBackColor = DefaultColor.ErrorColor;
                ShowErrorMessageBox(ErrorMessage._searchBookingNotFound);
                return;
            }

            var currentDateTime = DateTime.Now;

            var mstPorstSchedule = mstPorstScheduleList.FindFuturePortScheduleByEta(currentDateTime);

            if (mstPorstSchedule == null)
                mstPorstSchedule = mstPorstScheduleList.FindPastPortScheduleByEta(currentDateTime);

            await selectPortSchedule(Convert.ToInt32(mstPorstSchedule.PortScheduleId), _operatorCd);
        }

        private async ValueTask LoadUnarriveContainer(int bookingId)
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadUnarriveContainer));

            try
            {
                var bookingList = await MstBookingQueryService.FetchByPortScheduleIdAndBookingIdAndOperatorCdAsync(_selectedPortSchedule.PortScheduleId, bookingId, _operatorCd);

                foreach (var booking in bookingList)
                {
                    var mstContainerList = await MstContainerQueryService.FetchByBookingIdAndShippingCdAndOperatorCdAsync(booking.BookingId, booking.ShippingCd, _operatorCd);
                    var containerInfoIdList = mstContainerList.CreateContainerInfoIdList();
                    var yotWorkResultList = await YotWorkResultQueryService.FetchByContainerInfoIdListAsync(containerInfoIdList);

                    if (mstContainerList.Count - yotWorkResultList.Count < 1)
                        continue;

                    var mstPermissionList = await MstPermissionQueryService.FetchByContainerInfoIdListAsync(containerInfoIdList);
                    var msmShipping = await MsmShippingLineQueryService.FetchByShippingCdAsync(booking.ShippingCd);

                    foreach (var mstContainer in mstContainerList)
                    {
                        if (yotWorkResultList.IsUsingSameContainer(mstContainer.ContainerInfoId))
                            continue;

                        var permission = mstPermissionList.FindByContainerInfoId(mstContainer.ContainerInfoId);

                        var unarriveContainer = new FGUnarrivedContainer();
                        unarriveContainer.BookingNo = booking.BookingNo;
                        unarriveContainer.ContainerNo = mstContainer.ContainerNo;
                        unarriveContainer.ContainerSize = mstContainer.ContainerSize;
                        unarriveContainer.ContainerType = mstContainer.ContainerType;
                        unarriveContainer.ShippingCd = booking.ShippingCd;
                        unarriveContainer.CarryOutDate = permission?.GateOutDate?.ToString("MM/dd");
                        unarriveContainer.BackColor = msmShipping.BackColor;
                        unarriveContainer.TextColor = msmShipping.TextColor;

                        _unarrivedContainerList.Add(unarriveContainer);
                    }
                }

                if (_unarrivedContainerList.Any())
                    _unarrivedContainerCount = _unarrivedContainerList.Count();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadUnarriveContainer));
        }

        private bool IsUnarriveContainerExist()
        {
            return _unarrivedContainerCount > 0 ? true : false;
        }

        private void ResetInputErrors()
        {
            _inputBookingNoBackColor = DefaultColor.BackColor;
            _inputVesselCdBackColor = DefaultColor.BackColor;
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private async ValueTask<List<MstPortschedule>> CreatePortSchedulesAsync()
        {
            var portSchedules = await MstPortScheduleQueryService.FetchIncompleteExportAsync(_operatorCd);
            portSchedules = portSchedules.FindByEtaFrontRear3MonthsBetween();

            portSchedules = portSchedules
                .OrderBy(p => p.VesselCd)
                .ThenBy(b => b.ExpVoyageNo)
                .ToList();

            return portSchedules;
        }

        private string GetSelectedShippingRowStyle(FGProgressShipping progressShipping, int rowIndex)
        {
            return _selectedProgressShippings.Contains(progressShipping) ? ListStyle.Row.Selected : "";
        }

        private string GetSelectedBookingRowStyle(FGProgressBooking progressBooking, int rowIndex)
        {
            return _selectedProgressBookings.Contains(progressBooking) ? ListStyle.Row.Selected : "";
        }

        private string GetSelectedContainerRowStyle(FGProgressContainer progressContainer, int rowIndex)
        {
            return _selectedProgressContainers.Contains(progressContainer) ? ListStyle.Row.Selected : "";
        }

        private string GetSelectedUnarrivedContainerRowStyle(FGUnarrivedContainer unarrivedContainer, int rowIndex)
        {
            return _selectedProgressUnarrivedContainers.Contains(unarrivedContainer) ? ListStyle.Row.Selected : "";
        }

        private Func<FGUnarrivedContainer, string> _shippingCdCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColor) ? DefaultColor.TextColor : x.TextColor;
            var backColor = string.IsNullOrWhiteSpace(x.BackColor) ? DefaultColor.BackColor : x.BackColor;

            return $"color: {textColor}; background-color: {backColor};";
        };

    }
}
