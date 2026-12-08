using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Data.Cts;
using MS_WEB.Data.Link;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using MudBlazor;

namespace MS_WEB.Pages.MS018
{
    public partial class MS018 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS018;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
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
        public IMsmRouteQueryService MsmRouteQueryService { get; set; } = null!;
        [Inject]
        public IToscsvYardmapQueryService ToscsvYardmapQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ICtstWorkResultQueryService CtstWorkResultQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS018> Logger { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;

        [Parameter]
        public int? PortScheduleId { get; set; }

        private string _inputVesselCdBackColor = "";
        private string _expVoyageBackColor = "";
        private string _userName = "";
        private string _operatorCd;
        private string _operatorNmJp = "";
        private string _errorTitle = "";
        private string _selectedImpVoyageNo = "";
        private string _selectedExpVoyageNo = "";
        private string _vesselCd;
        private string _vesselName = "";

        private bool _showsErrorMessageModal = false;
        private bool _showsLoadingIcon = false;
        private bool _isSearchProcess = false;
        private bool _isSearchBtnDisabled = false;

        private List<MsmVessel> _msmVessels = new();
        private List<MsmOperator> _msmOperators = new();
        private List<MstPortschedule> _portSchedules = new();
        private List<MstPortschedule> _iniMstPortSchedules = new();
        private List<MstPortschedule> _impVoyages = new();
        private List<MstPortschedule> _expVoyages = new();
        private List<MstContainer> _containers = new();
        private List<MstPermission> _permissions = new();
        private List<MstInspection> _inspections = new();
        private List<MsmRoute> _msmRoutes = new();
        private List<FGProgressShipping> _progressShippings = new();
        private List<FGProgressShipping> _selectedProgressShippings = new();
        private List<FGProgressBooking> _progressBookings = new();
        private List<FGProgressBooking> _selectedProgressBookings = new();
        private List<FGProgressContainer> _progressContainers = new();
        private List<FGProgressContainer> _selectedProgressContainers = new();
        private List<MstBooking> _bookings = new();
        private List<ToscsvYardmap> _containerLocationsList = new();
        private IEnumerable<MstPortschedule> _selectedMstPortSchedules = new List<MstPortschedule>();
        private List<string> _errorMessages = new();

        private User _user = new();
        private MstPortschedule? _selectedPortSchedule = new();
        private MsmRoute? _route = new();

        private const string PLACEHOLDER_COMBO = "選択してください";

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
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
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask InitializeAsync()
        {
            _msmVessels = await MsmVesselQueryService.FetchAllAsync();
            _msmOperators = await MsmOperatorQueryService.FetchAllAsync();
            _portSchedules = await CreatePortSchedulesAsync();
            _msmRoutes = await MsmRouteQueryService.FetchAllAsync();
            _iniMstPortSchedules = _portSchedules;
            _containerLocationsList = await ToscsvYardmapQueryService.FetchYardContainer();

            if (PortScheduleId.HasValue && PortScheduleId.Value > 0)
            {
                await CheckBookingData(Convert.ToInt32(PortScheduleId));
                if (_errorMessages.Any()) return;

                //入港予定選択
                await SelectPortScheduleAsync(PortScheduleId.Value);
                await loadFlexGridProgressShipping();
            }
        }

        private async ValueTask SetUserInfomationAsync()
        {
            Logger.WriteMethodStarted(_userName);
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
            Logger.WriteMethodFinished(_userName);
        }

        /// <summary>
        /// 本船選択
        /// </summary>
        private async Task VesselVoyageSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _impVoyages.Clear();
                _expVoyages.Clear();
                _route = new();
                _selectedImpVoyageNo = "";
                _selectedExpVoyageNo = "";

                if (string.IsNullOrWhiteSpace(e.Value.ToString())) return;

                _vesselCd = e.Value.ToString();

                var vessel = _msmVessels.Find(x => x.VesselCd == (_vesselCd ?? ""));
                if (vessel != null)
                    _vesselName = !string.IsNullOrWhiteSpace(vessel.VesselNmEng) ? vessel.VesselNmEng : vessel.VesselNmJpn;

                _impVoyages = _portSchedules.Where(x => x.VesselCd == _vesselCd).ToList();
                _expVoyages = _portSchedules.Where(x => x.VesselCd == _vesselCd).ToList();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SelectPortScheduleAsync(int portScheduleId)
        {
            _selectedPortSchedule = _portSchedules.Find(x => x.PortScheduleId == portScheduleId);

            if (_selectedPortSchedule == null)
            {
                _selectedPortSchedule = new();
                _bookings.Clear();
                _containers.Clear();
                return;
            }

            var vessel = _msmVessels.Find(x => x.VesselCd == (_selectedPortSchedule.VesselCd ?? ""));
            if (vessel != null)
            {
                _vesselCd = _selectedPortSchedule.VesselCd;
                _vesselName = !string.IsNullOrWhiteSpace(vessel.VesselNmEng) ? vessel.VesselNmEng : vessel.VesselNmJpn;
            }

            _selectedExpVoyageNo = _selectedPortSchedule.ExpVoyageNo;
            _selectedImpVoyageNo = _selectedPortSchedule.ImpVoyageNo;
            _route = _msmRoutes.FindMsmRouteByRouteCd(_selectedPortSchedule.RoutesCd);
            _operatorNmJp = _msmOperators.FindOperatorNmJpnByOperatorCd(_selectedPortSchedule.OperatorCd);

            var bookingId = 0;
            var containerList = await MstContainerQueryService.FetchExportAndTranshipVesselAsync(_selectedPortSchedule.PortScheduleId, _operatorCd, bookingId);

            _containers = containerList.FindExportContainerList();

            //手動で再描画
            await InvokeAsync(StateHasChanged);
        }

        /// <summary>
        /// 検索ボタン
        /// </summary>
        private async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (_isSearchProcess) return;
                ShowLoadingIcon();
                _isSearchProcess = true;
                _isSearchBtnDisabled = true;

                ResetInputErrors();

                if (string.IsNullOrEmpty(_vesselCd))
                {
                    _inputVesselCdBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._portScheduleSelectionRequired);
                }

                if (string.IsNullOrEmpty(_selectedExpVoyageNo))
                {
                    _expVoyageBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("[輸出VOY]を選択してください。");
                }

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await loadFlexGridProgressShipping();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchProcess = false;
                _isSearchBtnDisabled = false;
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask loadFlexGridProgressShipping()
        {
            var shippingCdList = _bookings.FindShippingCdList();
            var voyageNo = _bookings.FindVoyageNo();

            var ctstWorkResultList = await CtstWorkResultQueryService.FetchExportWorkResultListByVesselCdAndLdVoyageNoAsync(_vesselCd, voyageNo);
            ctstWorkResultList = ctstWorkResultList.DistinctBy(x => x.ContainerNo.Trim()).ToList();

            _permissions = await MstPermissionQueryService.FetchByPortScheduleIdAsync(_selectedPortSchedule.PortScheduleId);
            _inspections = await MstInspectionsQueryService.FetchByPortScheduleIdAsync(_selectedPortSchedule.PortScheduleId);

            foreach (var shippingCd in shippingCdList)
            {
                var fgProgressShipping = new FGProgressShipping(shippingCd, _bookings, _containers, _permissions, ctstWorkResultList);
                _progressShippings.Add(fgProgressShipping);
            }

            if (_progressShippings.Any())
            {
                _selectedProgressShippings.Add(_progressShippings?.FirstOrDefault());
                await CreateBookingListAsync();
            }
        }

        private async Task ProgressShippingGridView_RowClick(DataGridRowClickEventArgs<FGProgressShipping> selectedRow)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                FGProgressShipping previousItem = _selectedProgressShippings.FirstOrDefault();

                if (selectedRow.Item != null && selectedRow.Item.Equals(previousItem))
                {
                    _selectedProgressShippings.Clear();
                }
                else
                {
                    _selectedProgressShippings.Clear();
                    _selectedProgressShippings.Add(selectedRow.Item);
                }

                await CreateBookingListAsync();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask CreateBookingListAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _progressBookings.Clear();
                _selectedProgressBookings.Clear();

                var bookingList = _bookings.FindBookingListByShippingCd(_selectedProgressShippings?.FirstOrDefault()?.ShippingCd);
                var voyageNo = _bookings.FindVoyageNo();

                var ctstWorkResultList = await CtstWorkResultQueryService.FetchExportWorkResultListByVesselCdAndLdVoyageNoAsync(_vesselCd, voyageNo);
                ctstWorkResultList = ctstWorkResultList.DistinctBy(x => x.ContainerNo.Trim()).ToList();

                foreach (var booking in bookingList)
                {
                    var fgProgressBooking = new FGProgressBooking(booking, _containers, _permissions, ctstWorkResultList);
                    _progressBookings.Add(fgProgressBooking);
                }

                if (_progressBookings.Any())
                {
                    _selectedProgressBookings.Add(_progressBookings.FirstOrDefault());
                    await CreateContainerListAsync();
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ProgressBookingGridView_RowClick(DataGridRowClickEventArgs<FGProgressBooking> selectedRow)
        {
            Logger.WriteMethodStarted(_userName);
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
                }

                await CreateContainerListAsync();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask CreateContainerListAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _progressContainers.Clear();
                _selectedProgressContainers.Clear();

                var containerList = _containers.FindBookingandShippingContainerList(_selectedProgressBookings?.FirstOrDefault()?.BookingId , _selectedProgressBookings?.FirstOrDefault()?.ShippingCd);

                foreach (var container in containerList)
                {
                    var permission = _permissions.FindAll(p => p.ContainerInfoId == container.ContainerInfoId).ToList();
                    var inspection = _inspections.FindAll(p => p.ContainerInfoId == container.ContainerInfoId).ToList();
                    var containerLocation = _containerLocationsList.FindByContainerNo(container.ContainerNo?.Trim());

                    var progressContainer = new FGProgressContainer(container, permission, inspection, containerLocation);
                    _progressContainers.Add(progressContainer);
                }

                if (_progressContainers.Any())
                    _selectedProgressContainers.Add(_progressContainers.FirstOrDefault());
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ProgressContainerGridView_RowClick(DataGridRowClickEventArgs<FGProgressContainer> selectedRow)
        {
            Logger.WriteMethodStarted(_userName);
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
            Logger.WriteMethodFinished(_userName);
        }

        private int Full20 => _containers.TotalFull20SizeContainer();
        private int Empty20 => _containers.TotalEmpty20SizeContainer();
        private int Full40Height86 => _containers.TotalFull40Size86HeightContainer();
        private int Full40Height96 => _containers.TotalFull40Size96HeightContainer();
        private int Empty40Height86 => _containers.TotalEmpty40Size86HeightContainer();
        private int Empty40Height96 => _containers.TotalEmpty40Size96HeightContainer();
        private int FullTTL => _containers.TotalFullContainer();
        private int EmptyTTL => _containers.TotalEmptyContainer();
        private int GTTL => _containers.Count();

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

        private void ResetInputErrors()
        {
            _inputVesselCdBackColor = DefaultColor.BackColor;
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private async ValueTask<List<MstPortschedule>> CreatePortSchedulesAsync()
        {
            var portSchedules = await MstPortScheduleQueryService.FetchExportPortscheduleAsync(_operatorCd);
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

        private async Task VesselSelectBox_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _vesselCd = inputValue.ToUpperInvariant();

                if (!string.IsNullOrWhiteSpace(inputValue))
                {
                    _portSchedules = _iniMstPortSchedules
                        .Where(x => x.VesselCd.StartsWith(inputValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                else
                {
                    _portSchedules = _iniMstPortSchedules;
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add(ErrorMessage._unexpectedException);
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private string SetVesselCodeColor()
        {
            if (String.IsNullOrWhiteSpace(_vesselCd))
                return $"background-color:{_inputVesselCdBackColor};";

            var vesselColor = _msmVessels.GetSelectedVesselColor(_vesselCd);
            return vesselColor;
        }

        private string SetImpVoyageNoColor()
        {
            var impVoyageColor = _impVoyages.CreateBackColorAndTextColorForImportVoyHtmlStyle(_selectedPortSchedule.ImpVoyageNo);
            return impVoyageColor;
        }

        private string SetExpVoyageNoColor()
        {
            if (String.IsNullOrWhiteSpace(_selectedPortSchedule.ExpVoyageNo))
                return $"background-color:{_expVoyageBackColor};";

            var expVoyageColor = _expVoyages.CreateBackColorAndTextColorForExportVoyHtmlStyle(_selectedPortSchedule.ExpVoyageNo);
            return expVoyageColor;
        }

        private static string ShowVesselVoyage(MstPortschedule? portSchedule)
            => (portSchedule?.VesselCd is null) ? PLACEHOLDER_COMBO : portSchedule.VesselCd;

        private static string ShowExportVoyage(MstPortschedule? item)
            => (item?.ExpVoyageNo is null) ? PLACEHOLDER_COMBO : item.ExpVoyageNo;

        private async Task ImpVoyageSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                PortScheduleId = 0;
                _selectedImpVoyageNo = "";

                if (!string.IsNullOrWhiteSpace(e.Value.ToString()))
                {
                    _selectedImpVoyageNo = e.Value.ToString();

                    _selectedMstPortSchedules = _impVoyages
                        .Where(x => x.ImpVoyageNo == _selectedImpVoyageNo).ToList();

                    PortScheduleId = _selectedMstPortSchedules.Select(x => x.PortScheduleId).FirstOrDefault();
                }

                await CheckBookingData(Convert.ToInt32(PortScheduleId));
                if (_errorMessages.Any()) return;

                await SelectPortScheduleAsync(Convert.ToInt32(PortScheduleId));
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task ExpVoyageSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                PortScheduleId = 0;
                _selectedExpVoyageNo = "";

                if (!string.IsNullOrWhiteSpace(e.Value.ToString()))
                {
                    _isSearchBtnDisabled = true;
                    _expVoyageBackColor = DefaultColor.BackColor;
                    _selectedExpVoyageNo = e.Value.ToString();

                    _selectedMstPortSchedules = _expVoyages
                        .Where(x => x.ExpVoyageNo == _selectedExpVoyageNo).ToList();

                    PortScheduleId = _selectedMstPortSchedules.Select(x => x.PortScheduleId).FirstOrDefault();
                }

                await CheckBookingData(Convert.ToInt32(PortScheduleId));
                if (_errorMessages.Any()) return;

                await SelectPortScheduleAsync(Convert.ToInt32(PortScheduleId));
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                _isSearchBtnDisabled = false;
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task CheckBookingData(int portScheduleId)
        {
            ClearDataList();

            if (PortScheduleId == 0)
            {
                var vesselCdAndImpVoyAndExpVoy = string.Format(" [{0} {1}/{2}] ", _vesselCd, _selectedImpVoyageNo, _selectedExpVoyageNo);
                _errorMessages.Add(string.Format("過去3ヶ月の本船スケジュールを対象に検索した結果、{1}入力された本船 {0} は見つかりませんでした。更に遡って検索する場合は 本船管理画面 から指定してください。", vesselCdAndImpVoyAndExpVoy, "<br />"));
                _selectedPortSchedule = new();
                _route = new();
                _showsErrorMessageModal = true;
                return;
            }

            _bookings = await MstBookingQueryService.FetchByPortScheduleIdAndOperatorCdAsync(Convert.ToInt32(PortScheduleId), _operatorCd);

            if (!_bookings.Any())
            {
                _selectedPortSchedule = new();
                _errorMessages.Add(string.Format("Booking情報が登録されていません。"));
                _showsErrorMessageModal = true;
                return;
            }
        }

        private void ClearDataList()
        {
            _progressShippings.Clear();
            _progressBookings.Clear();
            _progressContainers.Clear();
            _containers.Clear();
            _selectedProgressShippings.Clear();
            _selectedProgressBookings.Clear();
            _selectedProgressContainers.Clear();
            _errorMessages.Clear();
            _bookings.Clear();
            _operatorNmJp = "";
        }
    }
}
