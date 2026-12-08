using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Data.Link;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using MudBlazor;

namespace MS_WEB.Pages.MS005
{
    public partial class MS005 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS005;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionsQueryService MstPermissionsQueryService { get; set; } = null!;
        [Inject]
        public IMstInspectionQueryService MstInspectionQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMsmRouteQueryService MsmRouteQueryService { get; set; } = null!;
        [Inject]
        public ICtstWorkResultQueryService CtstWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IToscsvYardmapQueryService ToscsvYardmapQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS005> Logger { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        [Parameter]
        public int PortScheduleId { get; set; }

        private List<string> _errorMessages = new();
        private List<MsmVessel> _msmVessels = new();
        private List<MstContainer> _containers = new();
        private List<MstBl> _bls = new();
        private List<MstPermission> _permissions = new();
        private List<MstInspection> _inspections = new();
        private List<MstPortschedule> _mstPortSchedules = new();
        private List<MstPortschedule> _iniMstPortSchedules = new();
        private List<MsmOperator> _msmOperators = new();
        private List<MstPortschedule> _expVoyages = new();
        private List<MsmRoute> _msmRoutes = new();
        private List<MstContainer> _importMstContainers = new();
        private List<ToscsvYardmap> _containerLocationsList = new();
        private List<FGProgressShipping> _progressShippings = new();
        private List<FGProgressShipping> _selectedProgressShippings = new();
        private List<BlDataForGridView> _progressBls = new();
        private List<BlDataForGridView> _selectedProgressBls = new();
        private List<FGProgressContainer> _progressContainers = new();
        private List<FGProgressContainer> _selectedProgressContainers = new();
        private List<MstPortschedule> _selectedMstPortSchedules = new();
        private List<MstPortschedule> _impVoyages = new();
        private List<VesselListItems> _vesselListItems = new();
        private List<VesselListItems> _selectedVesselListItems = new();
        private MudDataGrid<BlDataForGridView> _blsDataForReordering;

        private User _user = new();
        private MsmOperator _msmOperator = new();
        private MstPortschedule _portSchedule = new();
        private MsmVessel? _selectedVessel = new();
        private MsmRoute _route = new();
        private ContainerTotalNumbers? _containerTotalNumber = new();

        private string _userName = "";
        private string _operatorCd;
        private string _impVoyageBackColor = "";
        private string _vesselCdBackColor = "";
        private string _vesselName = "";
        private string _operatorNmJpn = "";
        private string _selectedImpVoyageNo = "";
        private string _selectedExpVoyageNo = "";
        private string _vesselCd;

        private bool _isSearchBtnDisabled = false;
        private bool _showsVesselCdLoadingIcon = false;
        private bool _showsVesselCdSelectionModal = false;
        private bool _isSearchProcess = false;
        private bool _showsLoadingIcon = false;
        private bool _showsErrorMessageModal = false;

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
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async ValueTask InitializeAsync()
        {
            _msmVessels = await MsmVesselQueryService.FetchAllAsync();
            _mstPortSchedules = await CreatePortSchedulesAsync();
            _msmOperators = await MsmOperatorQueryService.FetchAllAsync();
            _msmRoutes = await MsmRouteQueryService.FetchAllAsync();
            _iniMstPortSchedules = _mstPortSchedules;
            _containerLocationsList = await ToscsvYardmapQueryService.FetchYardContainer();

            if (PortScheduleId > 0)
            {
                await CheckBlData(PortScheduleId);
                if (_errorMessages.Any()) return;

                await FindPortscheduleAndContainerData();
                await loadFlexGridProgressShipping();
            }
        }

        /// <summary>
        /// 更新ボタン
        /// </summary>
        public async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SearchButton_OnClickAsync));
            try
            {
                _isSearchBtnDisabled = true;

                if (_isSearchProcess) return;
                _isSearchProcess = true;

                ShowLoadingIcon();

                ResetInputItem();
                ValidateSearchSettings();

                if (_errorMessages.Any())
                {
                    OpenErrorMessageModal();
                    return;
                }

                await loadFlexGridProgressShipping();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchProcess = false;
                _isSearchBtnDisabled = false;
            }

            Logger.WriteMethodFinished(_userName, nameof(SearchButton_OnClickAsync));
        }

        private bool ValidateSearchSettings()
        {
            _errorMessages.Clear();

            if (_portSchedule.VesselCd == null)
            {
                _vesselCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("[本船]を選択してください。");
            }

            if (string.IsNullOrWhiteSpace(_selectedImpVoyageNo))
            {
                _impVoyageBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("[輸入VOY]を選択してください。");
            }

            if (_errorMessages.Any())
            {
                OpenErrorMessageModal();
                return false;
            }
            else
                return true;
        }

        private void OpenErrorMessageModal()
        {
            _showsErrorMessageModal = true;
        }

        private void ResetInputItem()
        {
            _vesselCdBackColor = DefaultColor.BackColor;
            _impVoyageBackColor = DefaultColor.BackColor;
        }

        private string? FindLocation(string containerSize, string location)
        {
            var containerLocation = "";

            if (!string.IsNullOrWhiteSpace(location))
            {
                if (containerSize.Equals("20"))
                {
                    containerLocation = location.Substring(0, 2) + " " + location.Substring(2, 2) + "-" + location.Substring(4, 2) + "/\u00A0\u00A0-" +
                        location.Substring(6, 1);
                }
                else if (containerSize.Equals("40"))
                {
                    containerLocation = location.Substring(0, 2) + " " + location.Substring(2, 2) + "-" + location.Substring(4, 2) + "/" +
                        (Convert.ToInt32(location.Substring(4, 2)) + 1).ToString("00") + "-" + location.Substring(6, 1);
                }
            }

            return containerLocation;
        }

        private async ValueTask CreateBlListAsync()
        {
            _progressBls.Clear();
            _selectedProgressBls.Clear();

            foreach (var selectedshipping in _selectedProgressShippings)
            {
                var targetShipping = selectedshipping.ShippingCd;
                if (string.IsNullOrWhiteSpace(targetShipping)) continue;

                var matchedBls = _bls.Where(x => x.ShippingCd == targetShipping).OrderBy(x => x.ShippingCd).ThenBy(x => x.BlNo);

                foreach (var mstBl in matchedBls)
                {
                    var blContainers = mstBl.Containers;
                    var bl = new BlDataForGridView(mstBl.ShippingCd, mstBl, _bls, blContainers, _permissions);
                    _progressBls.Add(bl);
                }
            }

            if (_progressBls.Any())
            {
                _selectedProgressBls.Add(_progressBls?.FirstOrDefault());
                await CreateContainerListAsyn();
            }
        }

        private async ValueTask loadFlexGridProgressShipping()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ClearDataList();
                await CheckBlData(PortScheduleId);

                if (_errorMessages.Any())
                {
                    OpenErrorMessageModal();
                    return;
                }

                foreach (var shippingCd in _bls.FindShippingCdList())
                {
                    var fgProgressShipping = new FGProgressShipping(shippingCd, _bls, _importMstContainers, _permissions);
                    _progressShippings.Add(fgProgressShipping);
                }

                if (_progressShippings.Any())
                {
                    _selectedProgressShippings.Add(_progressShippings?.FirstOrDefault());
                    await CreateBlListAsync();
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task FGProgressShipping_RowClick(DataGridRowClickEventArgs<FGProgressShipping> sh)
        {
            Logger.WriteMethodStarted(_userName, nameof(FGProgressShipping_RowClick));
            try
            {
                _selectedProgressShippings.Clear();
                _progressContainers.Clear();
                _selectedProgressShippings.Add(sh.Item);

                await CreateBlListAsync();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FGProgressShipping_RowClick));
        }

        private async Task FGProgressBL_RowClick(DataGridRowClickEventArgs<BlDataForGridView> bl)
        {
            Logger.WriteMethodStarted(_userName, nameof(FGProgressBL_RowClick));
            try
            {
                _selectedProgressBls.Clear();
                _selectedProgressBls.Add(bl.Item);

                await CreateContainerListAsyn();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FGProgressBL_RowClick));
        }

        private void FGProgressContainer_RowClick(DataGridRowClickEventArgs<FGProgressContainer> selectedRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(FGProgressContainer_RowClick));
            try
            {
                FGProgressContainer previousItem = _selectedProgressContainers.FirstOrDefault();
                if (previousItem is not null && selectedRow.Item.Equals(previousItem))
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
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FGProgressContainer_RowClick));
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add(ErrorMessage._unexpectedException);
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages = new();
            _showsErrorMessageModal = false;
        }

        private string GetSelectedShippingRowStyle(FGProgressShipping shippingData, int rowIndex)
        {
            return _selectedProgressShippings.Contains(shippingData) ? ListStyle.Row.Selected : "";
        }

        private string GetSelectedBlRowStyle(BlDataForGridView blData, int rowIndex)
        {
            return _selectedProgressBls.Contains(blData) ? ListStyle.Row.Selected : "";
        }

        private string GetSelectedContainerRowStyle(FGProgressContainer containerData, int rowIndex)
        {
            return _selectedProgressContainers.Contains(containerData) ? ListStyle.Row.Selected : "";
        }

        private async ValueTask<List<MstPortschedule>> CreatePortSchedulesAsync()
        {
            var portSchedules = await MstPortScheduleQueryService.FetchImportPortscheduleAsync(_operatorCd);
            return portSchedules.FindByEtaFrontRear3MonthsBetween();
        }

        private string SetVesselCodeColor()
        {
            if (String.IsNullOrWhiteSpace(_portSchedule.VesselCd))
                return $"background-color:{_vesselCdBackColor};";

            var vesselColor = _msmVessels.GetSelectedVesselColor(_portSchedule.VesselCd);
            return vesselColor;
        }

        private async Task VesselSelectBox_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e == null) return;

                var inputValue = e?.Value?.ToString()?.ToUpper();
                _portSchedule.VesselCd = inputValue;

                if (!string.IsNullOrWhiteSpace(inputValue))
                {
                    _mstPortSchedules = _iniMstPortSchedules
                        .Where(x => x.VesselCd.StartsWith(inputValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                else
                {
                    _mstPortSchedules = _iniMstPortSchedules;
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BtnVesselCdSearch_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _vesselListItems.Clear();
                _selectedVesselListItems.Clear();
                ShowVesselCdLoadingIcon();

                if (string.IsNullOrWhiteSpace(_portSchedule.VesselCd))
                {
                    _errorMessages.Add(ErrorMessage._portScheduleSelectionRequired);
                    _vesselCdBackColor = DefaultColor.ErrorColor;
                    _showsErrorMessageModal = true;
                    return;
                }

                var portscheduleList = _mstPortSchedules.Where(x => x.VesselCd == _portSchedule.VesselCd).ToList();

                foreach (var item in portscheduleList.OrderByDescending(x => x.Eta))
                    _vesselListItems.Add(new VesselListItems(item));

                if (!string.IsNullOrWhiteSpace(_portSchedule.VesselCd) && !string.IsNullOrWhiteSpace(_portSchedule.ImpVoyageNo))
                    _selectedVesselListItems.Add(_vesselListItems.Where(x => x.VesselCd == _portSchedule.VesselCd && x.ImpVoyage == _portSchedule.ImpVoyageNo).FirstOrDefault());

                _showsVesselCdSelectionModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                _isSearchBtnDisabled = false;
                HideVesselCdLoadingIcon();
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private void ShowVesselCdLoadingIcon() => _showsVesselCdLoadingIcon = true;

        private void HideVesselCdLoadingIcon() => _showsVesselCdLoadingIcon = false;

        private async Task VesselSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VesselSelectBox_OnChangeAsync));

            try
            {
                _impVoyages.Clear();
                _expVoyages.Clear();
                _vesselCdBackColor = DefaultColor.BackColor;
                _vesselName = "";

                if (string.IsNullOrWhiteSpace(e.Value.ToString())) return;

                _portSchedule.VesselCd = e.Value.ToString();

                var vessel = _msmVessels.Find(x => x.VesselCd == (_portSchedule.VesselCd ?? ""));
                if (vessel != null)
                    _vesselName = !string.IsNullOrWhiteSpace(vessel.VesselNmEng) ? vessel.VesselNmEng : vessel.VesselNmJpn;

                _expVoyages = _mstPortSchedules.Where(x => x.VesselCd == _portSchedule.VesselCd).ToList();
                _impVoyages = _mstPortSchedules.Where(x => x.VesselCd == _portSchedule.VesselCd).ToList();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(VesselSelectBox_OnChangeAsync));
        }

        private string SetImpVoyageNoColor()
        {
            if (String.IsNullOrWhiteSpace(_portSchedule.ExpVoyageNo))
                return $"background-color:{_impVoyageBackColor};";

            var impVoyageColor = _impVoyages.CreateBackColorAndTextColorForImportVoyHtmlStyle(_portSchedule.ImpVoyageNo);
            return impVoyageColor;
        }

        private async Task ImpVoyageSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                PortScheduleId = 0;
                _selectedImpVoyageNo = "";

                if (!string.IsNullOrWhiteSpace(e.Value.ToString()))
                {
                    _isSearchBtnDisabled = true;
                    _impVoyageBackColor = DefaultColor.BackColor;
                    _selectedImpVoyageNo = e.Value.ToString();

                    _selectedMstPortSchedules = _impVoyages
                       .Where(x => x.ImpVoyageNo == _selectedImpVoyageNo)
                       .ToList();

                    PortScheduleId = _selectedMstPortSchedules.Select(x => x.PortScheduleId).FirstOrDefault();
                }

                await CheckBlData(PortScheduleId);
                if (_errorMessages.Any()) return;

                await FindPortscheduleAndContainerData();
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

        private async ValueTask FindPortscheduleAndContainerData()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _portSchedule = _mstPortSchedules.FindByPortScheduleId(PortScheduleId);
                _selectedExpVoyageNo = _portSchedule.ExpVoyageNo;
                _selectedImpVoyageNo = _portSchedule.ImpVoyageNo;
                _operatorNmJpn = _msmOperators.FindOperatorNmJpnByOperatorCd(_portSchedule.OperatorCd);
                _route = _msmRoutes.FindMsmRouteByRouteCd(_portSchedule.RoutesCd);
                _permissions = await MstPermissionsQueryService.FetchByPortScheduleIdAsync(_portSchedule.PortScheduleId);
                _inspections = await MstInspectionQueryService.FetchByImportPortScheduleIdAsync(_portSchedule.PortScheduleId);
                await CreateContainerTotalNumberAsync();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask CreateContainerTotalNumberAsync()
        {
            if (PortScheduleId == 0)
                return;

            _importMstContainers = await MstContainerQueryService.FetchByPortscheduleIdAndBlIdAndOperatorCdAsync(PortScheduleId, _operatorCd);

            _containerTotalNumber.Full20 = _importMstContainers.TotalFull20SizeContainer();
            _containerTotalNumber.Empty20 = _importMstContainers.TotalEmpty20SizeContainer();
            _containerTotalNumber.Full40Height96 = _importMstContainers.TotalFull40Size96HeightContainer();
            _containerTotalNumber.Empty40Height96 = _importMstContainers.TotalEmpty40Size96HeightContainer();
            _containerTotalNumber.Full40Height86 = _importMstContainers.TotalFull40Size86HeightContainer();
            _containerTotalNumber.Empty40Height86 = _importMstContainers.TotalEmpty40Size86HeightContainer();
            _containerTotalNumber.FullTTL = _importMstContainers.TotalFullContainer();
            _containerTotalNumber.EmptyTTL = _importMstContainers.TotalEmptyContainer();
            _containerTotalNumber.GTTL = _importMstContainers.Count();

            _containerTotalNumber.PortSchedule = _portSchedule;
        }

        private string SetExpVoyageNoColor()
        {
            var expVoyageColor = _expVoyages.CreateBackColorAndTextColorForExportVoyHtmlStyle(_portSchedule.ExpVoyageNo);
            return expVoyageColor;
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
                    _selectedExpVoyageNo = e.Value.ToString();

                    _selectedMstPortSchedules = _expVoyages
                       .Where(x => x.ExpVoyageNo == _selectedExpVoyageNo)
                       .ToList();

                    PortScheduleId = _selectedMstPortSchedules.Select(x => x.PortScheduleId).FirstOrDefault();
                }

                await CheckBlData(PortScheduleId);
                if (_errorMessages.Any()) return;

                await FindPortscheduleAndContainerData();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));

            try
            {
                await Task.Run(() =>
                {
                    _showsErrorMessageModal = false;
                    _showsVesselCdSelectionModal = false;
                });
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private string GetSelectedVesselCdListRowStyle(VesselListItems vesselListItems, int rowIndex)
        {
            return _selectedVesselListItems.Contains(vesselListItems) ? ListStyle.Row.Selected : "";
        }

        private async Task VesselListItem_RowClickAsync(DataGridRowClickEventArgs<VesselListItems> selectedRow)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                VesselListItems previousItem = _selectedVesselListItems.FirstOrDefault();
                if (previousItem is not null && selectedRow.Item.Equals(previousItem))
                {
                    _selectedVesselListItems = new();
                }
                else
                {
                    _selectedVesselListItems.Clear();
                    _selectedVesselListItems.Add(selectedRow.Item);
                }
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task SelectButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var vesselCd = "";
                _selectedImpVoyageNo = "";

                if (!_selectedVesselListItems.Any())
                {
                    _errorMessages.Add(ErrorMessage._portScheduleSelectionRequired);
                    _showsErrorMessageModal = true;
                    return;
                }

                vesselCd = _selectedVesselListItems.FirstOrDefault().VesselCd;
                _selectedImpVoyageNo = _selectedVesselListItems.FirstOrDefault().ImpVoyage;

                PortScheduleId = _impVoyages.FirstOrDefault(x => x.VesselCd == vesselCd && x.ImpVoyageNo == _selectedImpVoyageNo).PortScheduleId;

                await CheckBlData(PortScheduleId);
                if (_errorMessages.Any()) return;

                await FindPortscheduleAndContainerData();

                _showsVesselCdSelectionModal = false;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask CreateContainerListAsyn()
        {
            _progressContainers.Clear();
            _selectedProgressContainers.Clear();

            foreach (var selectedBl in _selectedProgressBls)
            {
                var targetContainers = selectedBl.Containers;
                if (!targetContainers.Any()) continue;

                foreach (var targetContainer in targetContainers.OrderBy(x => x.ContainerNo))
                {
                    var containerLocation = _containerLocationsList.FindByContainerNo(targetContainer.ContainerNo.Trim());
                    var yardLocation = FindLocation(targetContainer.ContainerSize, containerLocation?.Location.Trim());
                    var permission = _permissions.FetchImportPermissionList(selectedBl.Bl, targetContainer);
                    var inspection = _inspections.FetchImportInspectionList(targetContainer);
                    var workResult = await CtstWorkResultQueryService.FetchImportContainerByContainerNoVesselCdAndImpVoyageNoAndOperationkindCdAsync(targetContainer?.ContainerNo.Trim(), targetContainer?.VesselCd, targetContainer?.VoyageNo);
                    var container = new FGProgressContainer(targetContainer, permission, yardLocation, workResult, inspection);
                    _progressContainers.Add(container);
                }
            }

            if (_progressContainers.Count > 0)
                _selectedProgressContainers.Add(_progressContainers.FirstOrDefault());
        }

        private void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                CloseErrorMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task CheckBlData(int portScheduleId)
        {
            ClearDataList();

            if (portScheduleId == 0)
            {
                var vesselCdAndImpVoyAndExpVoy = string.Format(" [{0} {1}/{2}] ", _portSchedule?.VesselCd, _selectedImpVoyageNo, _selectedExpVoyageNo);
                _errorMessages.Add(string.Format("過去3ヶ月の本船スケジュールを対象に検索した結果、{1}入力された本船 {0} は見つかりませんでした。更に遡って検索する場合は 本船管理画面 から指定してください。", vesselCdAndImpVoyAndExpVoy, "<br />"));
                _operatorNmJpn = "";
                _route = new();
                _containerTotalNumber = new();
                _showsErrorMessageModal = true;
                return;
            }

            _bls = await MstBlQueryService.FetchByOperatorCdAndPortScheduleIdAsync(_operatorCd, portScheduleId);

            if (!_bls.Any())
            {
                _errorMessages.Add(string.Format("BL情報が登録されていません。"));
                _showsErrorMessageModal = true;
                return;
            }
        }

        private void ClearDataList()
        {
            _progressShippings.Clear();
            _progressBls.Clear();
            _progressContainers.Clear();
            _selectedProgressBls.Clear();
            _selectedProgressShippings.Clear();
            _selectedProgressContainers.Clear();
            _errorMessages.Clear();
            _bls.Clear();
        }
    }
}
