using DocumentFormat.OpenXml.Drawing.Diagrams;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Components.Web;
using MS_WEB.Data;
using MS_WEB.Data.Link;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;
using MudBlazor;
using System.Text;

namespace MS_WEB.Pages.MS001
{
    public partial class MS001 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS001;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstBlCommandService MstBlCommandService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmStorageUsageFreeTimeQueryService MsmStorageUsageFreeTimeQueryService { get; set; } = null!;
        [Inject]
        public IMsmHolidayQueryService MsmHolidayQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionCommandService MstPermissionCommandService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerCommandService MstContainerCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMsmRouteQueryService MsmRouteQueryService { get; set; } = null!;
        [Inject]
        public IToscsvYardmapQueryService ToscsvYardmapQueryService { get; set; } = null!;
        [Inject]
        public ICtstWorkResultQueryService CtstWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        [Inject]
        public IMstInspectionQueryService MstInspectionQueryService { get; set; } = null!;
        [Inject]
        public IMstNaccsQueryService MstNaccsQueryService { get; set; } = null!;
        [Inject]
        public ScrollPositioner ScrollPositioner { get; set; } = null!;
        [Inject]
        public ILogger<MS001> Logger { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;

        [Parameter]
        public int PortScheduleId { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Inject]
        ProtectedSessionStorage sessionStorage { get; set; }

        private IMs001ExcelReader _excelReader = new Ms001ExcelReader();

        private List<MstPortschedule> _mstPortSchedules = new();
        private List<MstPortschedule> _iniMstPortSchedules = new();
        private List<MstPortschedule> _impVoyages = new();
        private List<MstPortschedule> _expVoyages = new();
        private List<MstContainer> _importMstContainers = new();
        private List<BlDataForGridView> _blDataList = new();
        private List<MsmVessel> _msmVessels = new();
        private List<MsmShippingLine> _msmShippingLines = new();
        private List<MstBl> _bls = new();
        private List<ContainerDataForGridView> _selectedBlcontainers = new();
        private List<ContainerDataForGridView> _allblContainers = new();
        private List<BlDataForGridView> _blDataForPopUpList = new();
        private List<BlDataForGridView> _selectBlDataForPopUpList = new();
        private List<FreeTimeBl> _freeTimeBlDataList = new();
        private List<FreeTimeContainer> _freeTimeContainerDataList = new();
        private List<BlListForCsv> _csvDataList = new();
        private HashSet<BlDataForGridView> _selectedBlList = new();
        private HashSet<ContainerDataForGridView> _selectedRowsOfSelectedBlContainers = new();
        private HashSet<ContainerDataForGridView> _selectedRowsOfAllBlContainers = new();
        private List<MstContainer> _containers = new();
        private List<MstPermission> _permissions = new();
        private List<MstInspection> _inspections = new();
        private List<FtrParamClass> _ftrParamDataList = new();
        private List<PkiParamClass> _pkiParamDataList = new();
        private List<ContainerInfoIdListData> _containerInfoIdListData = new();
        private List<int> _containerInfoIdList = new();
        private List<MsmRoute> _msmRoutes = new();
        private List<MsmOperator> _msmOperators = new();
        private List<MstPortschedule> _selectedMstPortSchedules = new();
        private List<string> _errorMessages = new();
        private List<BlContainerInfo> BlContainerInfoList = new();
        private List<ContainerInfoData> _containerInfoDataList = new();
        private List<ContainerDataForGridView> _blContainerList = new();
        private List<BLCountReport> _bLCountReportList = new();
        private List<BlCountReportForShippingCd> _bLCountReportForShippingCdList = new();
        private List<BLCountReportForSpecialContainer> _bLCountReportForSpecialContainerList = new();
        private List<ToscsvYardmap> _containerLocationsList = new();
        private List<string> _specialContainerListItem = new List<string> { "DG", "REF", "OOG", "TK" };
        private List<ContainerListForCsv> _csvContainerDataList = new();
        private List<MstBlListForCsv> _csvMstBlList = new();
        private List<MsmTerminal> _msmTerminalList = new();
        private List<int> _blIdList = new();
        private List<MstNacc> _naccList = new();
        private List<BlDataForGridView> _isPlanedInspectionList = new();
        private List<MstContainer> _ftrParamMstContainerList = new();
        private List<MstBl> _ftrParamMstBlList = new();
        private List<MstContainer> _pkkParamMstContainerList = new();
        private List<MstBl> _pkkParamMstBlList = new();

        private IMs001ExcelWriter _excelWriter = new Ms001ExcelWriter();
        private List<ContainerInformation> _containerInformationList = new();
        private List<ContainerInformation> _SelectedContainerInformationList = new();
        private List<VesselListItems> _vesselListItems = new();
        private List<VesselListItems> _selectedVesselListItems = new();
        private List<TotalBondedLedgerReport> _totalBondedLedgerReportList = new();
        private List<string> _shippingCdCount = new();
        private List<InspectionPlan> _inspectionPlanList = new();
        private List<FullContainerStorage> _fullContainerStorageList = new();
        private List<FullContainerInfo> _fullContainerInfoList = new();
        private List<BlContainer> _emptyBlContainerList = new();

        private enum SelectedListType { BL_List, Container_List }
        private SelectedListType _selectedListType = SelectedListType.BL_List;

        private MstPortschedule _portSchedule = new();
        private MsmRoute _route = new();
        private ContainerTotalNumbers? _containerTotalNumber = new();
        private User _user = new();
        private BlListForCsv _csvHeader = new();
        private BlDataForGridView _selectedBlListItem = new();
        private BLCountReportForSpecialContainer? _bLCountReportForSpecialContainer = new();
        private CybContainerData _selectedDataForCyb = new();
        private BondedLedgerReportHeader _bondedLedgerHeader = new();
        private FullContainerStorageReportHeader _fullContainerHeader = new();
        private FullContainerInfo _fullContainerInfoCsvHeader = new();
        private InspectionPlanHeader _inspectionPlanHeader = new();
        private FreeTimeSetting _selectedBlContainerData = new();
        private string? _billingOperatorCode;

        private MudDataGrid<BlDataForGridView> _blsDataForReordering;
        private MudDataGrid<ContainerDataForGridView> _blContinersDataForReordering;
        private MudDataGrid<ContainerDataForGridView> _containersDataForReordering;

        private string _userName = "";
        private string _blNoBackColor = "";
        private string _containerNoBackColor = "";
        private string _vesselCdBackColor = "";
        private string _impVoyageBackColor = "";
        private string _operatorCd;
        private string _operatorNmJpn = "";
        private string _blNo;
        private string _vesselCd;
        private string _inputBlNo;
        private string _inputContainerNo;
        private string _inputListNo;
        private string _blListFontColor = "#fff";
        private string _blListBackColor = "#1b6ec2";
        private string _containerListFontColor = "#495057";
        private string _containerListBackColor = "";
        private string _listNoBackColor = "";
        private string _naccsCodeValue = "";
        private string _vesselName = "";
        private const string PLACEHOLDER_COMBO = "選択してください";
        private string _processType = "";
        private string _selectedListNoItem = "";
        private string _selectedImpVoyageNo = "";
        private string _selectedExpVoyageNo = "";
        private string _fileName = "";
        private string _freetimeFileName = "";
        private string _blContainerFileName = "";
        private string _containerNo = "";
        private string _MFRReadingFileName = "";
        private string _returnPreplace = "";
        private string _retrunPlaceCd = "";
        private string? _shippingCd;

        private string _terminalEntryDateTextColor = DefaultColor.TextColor;
        private string _terminalEntryDateBackColor = DefaultColor.BackColor;
        private string _inspectionDateBackColor = DefaultColor.BackColor;
        private string _billingOperatorCodeBackColor = DefaultColor.BackColor;
        private string _shippingCdBackColor = DefaultColor.BackColor;
        private string _gateOutReceptDateBackColor = DefaultColor.BackColor;
        private string _gateInPlanDateBackColor = DefaultColor.BackColor;
        private DateTime? _inspectionDate;
        private DateTime? _billingFrom;
        private DateTime? _billingTo;
        private DateTime? _terminalEntryDate;

        private bool _showsDeleteConfirmationMessageModal = false;
        private bool _showsConfirmationSaveMessageModal = false;
        private bool _showsBlSplitModal = false;
        private bool _showsBlRegistrationModal = false;
        private bool _showsBlEditModal = false;
        private bool _showsImportPermissionModal = false;
        private bool _claimsBlReload = false;
        private bool _showsErrorMessageModal = false;
        private bool _showsFreetimeSettingsModal = false;
        private bool _showsContainerInfoAttrModal = false;
        private bool _showsContainerInfoHistModal = false;
        private bool _isSearchProcess = false;
        private bool _showsBlFreeTimeListModel = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsLoadingIcon = false;
        private bool _showsEmptyVanBlSplitModal = false;
        private bool _showsBlNoLoadingIcon = false;
        private bool _showsContainerNoLoadingIcon = false;
        private bool _isSearchBtnDisabled = false;
        private bool _showsImiScreenModal = false;
        private bool _showsCyaScreenModal = false;
        private bool _showsCybScreenModal = false;
        private bool _showsCydScreenModal = false;
        private bool _showsCyoScreenModal = false;
        private bool _showsFtrScreenModal = false;
        private bool _containerListActive = false;
        private bool _showsPkkScreenModal = false;
        private bool _showsDcaScreenModel = false;
        private bool _showsPkiScreenModal = false;
        private bool _showsDcl01ScreenModel = false;
        private bool _showsDcl02ScreenModal = false;
        private bool _showsCcxScreenModal = false;
        private bool _isBlScreen = false;
        private bool _showsRemovedListNoMessageModal = false;
        private bool _showsSaiScreenModal = false;
        private bool _showsBlCombineModal = false;
        private bool _showsRemarkReadingModal = false;
        private bool _showsNavigateInspectionRegisterModal = false;
        private bool _showsMFRReadingModel = false;
        private bool _isMfrReadingBtnDisabled = false;
        private bool _showsReturnAddressModal = false;
        private bool _showsVesselCdLoadingIcon = false;
        private bool _showsVesselCdSelectionModal = false;
        private bool _showsInspectionPlanModal = false;
        private bool _showsStorageBillingSummaryModal = false;
        private bool _runsStorageBillingSummary = false;
        private bool _fr, _gp, _hc, _hg, _ot, _tk, _xx = false;
        private bool _isDisabled = true;
        private bool _hasPlanedInspection = false;
        private bool _showsConfirmClearAllPlanedInspectionModal = false;
        private bool _clearsAllPlanedInspection = false;
        private bool _showsLoadReturnAddressListModel = false;
        private bool _showsReturnPlaceCdConfirmationSaveMessageModal = false;
        private bool _showsTerminalEntryDateSettingsModal = false;
        private bool _showsSaveConfirmationModal = false;

        private int _containerInfoId = 0;
        private int? _blId = 0;
        private int? _updateBlId = 0;
        private int BlId = 0;

        private int _selectedOption = 0;
        private int _type;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                _isMfrReadingBtnDisabled = true;
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadInitialDataAsync();
                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
        }

        private async Task BlInfoRegistScreenButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(BlInfoRegistScreenButton_OnClick));

            try
            {
                if (!ValidateSelectedPortSchedule())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _showsBlRegistrationModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(BlInfoRegistScreenButton_OnClick));
        }

        private async Task BlInfoUpdateScreenButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(BlInfoUpdateScreenButton_OnClick));

            try
            {
                if (!ValidateSelectedSingleBl())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _updateBlId = _selectedBlList.FirstOrDefault().BlId;
                _showsBlEditModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(BlInfoUpdateScreenButton_OnClick));
        }

        private async Task NavigateBlSplitScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (!ValidateSelectedSingleBlForBlSplit())
                {
                    _showsErrorMessageModal = true;
                    return;
                }
                _selectedBlListItem = _selectedBlList.First();
                _showsBlSplitModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task BlCombineScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (!ValidateSelectedPortSchedule())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _showsBlCombineModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task ImportPermitSettingsScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!ValidateSelectedSingleBl())
                {
                    OpenErrorMessageModal();
                    return;
                }

                if (_selectedListType == SelectedListType.Container_List)
                {
                    var firstContainer = _selectedRowsOfAllBlContainers.FirstOrDefault();
                    ValidateSelectedMultipleContainer(firstContainer);

                    if (_errorMessages.Any())
                    {
                        OpenErrorMessageModal();
                        return;
                    }

                    BlId = firstContainer.BlId;
                    _containerInfoId = firstContainer.ContainerInfoId;
                }
                else
                {
                    BlId = _selectedBlList.FirstOrDefault().BlId;
                    _containerInfoId = _selectedRowsOfSelectedBlContainers.FirstOrDefault()?.ContainerInfoId
                        ?? 0;
                }

                _showsImportPermissionModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ValidateSelectedMultipleContainer(ContainerDataForGridView? firstContainer)
        {
            if (firstContainer == null)
            {
                _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                return;
            }

            if (_selectedRowsOfAllBlContainers
                .GroupBy(item => item.ContainerInfoId)
                .Any(g => !g.Any(item => item.BlId == firstContainer.BlId)))
            {
                _errorMessages.Add(ErrorMessage._singleBlSelectionRequired);
                return;
            }
        }

        private async Task NavigateContainerInfoAttrRegistScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateContainerInfoAttrRegistScreenButton_OnClickAsync));

            try
            {
                _errorMessages.Clear();
                _containerInfoId = 0;

                if (_selectedListType == SelectedListType.BL_List)
                {
                    if (!_selectedRowsOfSelectedBlContainers.Any())
                    {
                        _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    }
                    else
                    {
                        _containerInfoId = _selectedRowsOfSelectedBlContainers.FirstOrDefault().ContainerInfoId;
                        _blId = _selectedBlList.FirstOrDefault().BlId;
                    }
                }
                else
                {
                    if (!_selectedRowsOfAllBlContainers.Any())
                    {
                        _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    }
                    else if (_selectedRowsOfAllBlContainers.Count > 1)
                    {
                        _errorMessages.Add(ErrorMessage._singleContainerSelectionRequired);
                    }
                    else
                    {
                        _containerInfoId = _selectedRowsOfAllBlContainers.FirstOrDefault().ContainerInfoId;
                        _blId = _selectedRowsOfAllBlContainers.FirstOrDefault().BlId;
                    }
                }

                if (_errorMessages.Any())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _isBlScreen = true;
                _showsContainerInfoAttrModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(NavigateContainerInfoAttrRegistScreenButton_OnClickAsync));
        }

        private async Task NavigateContainerInfoHistScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateContainerInfoHistScreenButton_OnClickAsync));

            try
            {
                _errorMessages.Clear();
                _containerNo = "";

                if (_selectedListType == SelectedListType.BL_List)
                {
                    if (!_selectedRowsOfSelectedBlContainers.Any())
                        _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    else
                        _containerNo = _selectedRowsOfSelectedBlContainers.FirstOrDefault().ContainerNo;
                }
                else
                {
                    if (!_selectedRowsOfAllBlContainers.Any())
                        _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    else if (_selectedRowsOfAllBlContainers.Count > 1)
                        _errorMessages.Add(ErrorMessage._singleContainerSelectionRequired);
                    else
                        _containerNo = _selectedRowsOfAllBlContainers.FirstOrDefault().ContainerNo;
                }

                if (_errorMessages.Any())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _showsContainerInfoHistModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(NavigateContainerInfoHistScreenButton_OnClickAsync));
        }

        private async Task NavigateFreetimeSettingsScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateFreetimeSettingsScreenButton_OnClickAsync));

            try
            {
                if (!ValidateSelectedSingleBl())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _selectedOption = _selectedListType == SelectedListType.BL_List ? 1 : 0;

                var blIds = _selectedOption == 1
                    ? _selectedBlList.Select(x => x.BlId).ToList()
                    : _selectedRowsOfAllBlContainers.DistinctBy(x => x.BlId).Select(x => x.BlId).ToList();

                var containerIds = _selectedOption == 1
                    ? _selectedRowsOfSelectedBlContainers.Select(x => x.ContainerInfoId).ToList()
                    : _selectedRowsOfAllBlContainers.Select(x => x.ContainerInfoId).ToList();

                var shippingCd = _selectedOption == 1
                    ? _selectedBlList.Select(x => x.ShippingCd).FirstOrDefault()
                    : _selectedRowsOfAllBlContainers.Select(x => x.ShippingCd).FirstOrDefault();

                _selectedBlContainerData = new()
                {
                    BlIds = blIds,
                    ContainerIds = containerIds,
                    PortScheduleId = PortScheduleId,
                    ShippingCd = shippingCd,
                    ContainerTotal = containerIds.Count()
                };

                _showsFreetimeSettingsModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(NavigateFreetimeSettingsScreenButton_OnClickAsync));
        }

        private async Task FreeTimeListScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(FreeTimeListScreenButton_OnClickAsync));

            try
            {
                if (!IsExistingBl())
                {
                    _errorMessages.Add(ErrorMessage._blSelectionRequired);
                    OpenErrorMessageModal();
                    return;
                }

                _freeTimeBlDataList.Clear();
                _freeTimeContainerDataList.Clear();
                _freetimeFileName = "";
                _showsBlFreeTimeListModel = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(FreeTimeListScreenButton_OnClickAsync));
        }

        private async Task NavigateDownloadBlListButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateDownloadBlListButton_OnClickAsync));

            try
            {
                if (!ValidateSelectedPortSchedule())
                {
                    OpenErrorMessageModal();
                    return;
                }

                await DownloadBlListAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(NavigateDownloadBlListButton_OnClickAsync));
        }

        private async Task NavigateInspectionRegisterScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                _containerInfoId = 0;

                if (!ValidateSelectedPortSchedule())
                {
                    OpenErrorMessageModal();
                    return;
                }

                if (_selectedListType == SelectedListType.BL_List)
                {
                    if (!_selectedRowsOfSelectedBlContainers.Any())
                    {
                        _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    }
                    else
                    {
                        _containerInfoId = _selectedRowsOfSelectedBlContainers.FirstOrDefault().ContainerInfoId;
                        _blId = _selectedBlList.FirstOrDefault().BlId;
                    }
                }
                else
                {
                    if (!_selectedRowsOfAllBlContainers.Any())
                    {
                        _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    }
                    else if (_selectedRowsOfAllBlContainers.Count > 1)
                    {
                        _errorMessages.Add(ErrorMessage._singleContainerSelectionRequired);
                    }
                    else
                    {
                        _containerInfoId = _selectedRowsOfAllBlContainers.FirstOrDefault().ContainerInfoId;
                        _blId = _selectedRowsOfAllBlContainers.FirstOrDefault().BlId;
                    }
                }

                if (_errorMessages.Any())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _showsNavigateInspectionRegisterModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task VesselSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VesselSelectBox_OnChangeAsync));

            try
            {
                ClearDataForDisplay();
                _impVoyages.Clear();
                _expVoyages.Clear();
                _route = new();
                _containerTotalNumber = new();
                _portSchedule = new();
                _vesselCdBackColor = DefaultColor.BackColor;
                _operatorNmJpn = "";
                _vesselCd = "";
                _vesselName = "";
                _selectedImpVoyageNo = "";
                _selectedExpVoyageNo = "";

                if (string.IsNullOrWhiteSpace(e.Value.ToString())) return;

                _portSchedule.VesselCd = e.Value.ToString();

                var vessel = _msmVessels.Find(x => x.VesselCd == (_portSchedule.VesselCd ?? ""));
                if (vessel != null)
                {
                    _vesselCd = _portSchedule.VesselCd;
                    _vesselName = !string.IsNullOrWhiteSpace(vessel.VesselNmEng) ? vessel.VesselNmEng : vessel.VesselNmJpn;
                }

                _expVoyages = _mstPortSchedules.Where(x => x.VesselCd == _portSchedule.VesselCd).ToList();
                _impVoyages = _mstPortSchedules.Where(x => x.VesselCd == _portSchedule.VesselCd).ToList();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(VesselSelectBox_OnChangeAsync));
        }

        private async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SearchButton_OnClickAsync));

            try
            {
                if (_isSearchProcess) return;
                _isSearchProcess = true;
                _isSearchBtnDisabled = true;
                _inputBlNo = "";
                _blNo = "";
                _inputContainerNo = "";

                ShowLoadingIcon();

                _inputListNo = "";
                _selectedListNoItem = "";

                ResetInputItem();
                ClearDataForDisplay();
                ValidateSearchSettings();

                if (_errorMessages.Any())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _containerLocationsList = await ToscsvYardmapQueryService.FetchYardContainer();
                await CreateContainerTotalNumberAsync();

                await LoadTableDataAsync();
                await SelectedContainer();
                await ScrollToPosition();
            }
            catch (DataNotFoundException ex)
            {
                ClearDataForDisplay();
                _errorMessages.Add(ErrorMessage._searchBlNotFound);
                _showsErrorMessageModal = true;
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

        private void ResetInputItem()
        {
            _blNoBackColor = DefaultColor.BackColor;
            _containerNoBackColor = DefaultColor.BackColor;
            _vesselCdBackColor = DefaultColor.BackColor;
            _impVoyageBackColor = DefaultColor.BackColor;
            _listNoBackColor = DefaultColor.BackColor;
            _inspectionDateBackColor = DefaultColor.BackColor;
            _billingOperatorCodeBackColor = DefaultColor.BackColor;
            _shippingCdBackColor = DefaultColor.BackColor;
            _gateOutReceptDateBackColor = DefaultColor.BackColor;
            _gateInPlanDateBackColor = DefaultColor.BackColor;
            _terminalEntryDateBackColor = DefaultColor.BackColor;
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
                _isMfrReadingBtnDisabled = true;
                OpenErrorMessageModal();
                return false;
            }
            else
                return true;
        }

        private async Task BlListLine_OnChangedAsync(DataGridRowClickEventArgs<BlDataForGridView> bl)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _selectedBlList.Clear();
                _selectedRowsOfSelectedBlContainers.Clear();
                _selectedBlList.Add(bl.Item);

                var blNo = bl.Item.BlNo;
                await sessionStorage.SetAsync("BlNo", blNo);
                await CreateContainerListAsync();
                await InvokeAsync(StateHasChanged);
                await ScrollToPosition();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task ContainerListLine_OnChangedAsync(DataGridRowClickEventArgs<ContainerDataForGridView> container)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _selectedRowsOfSelectedBlContainers.Clear();
                _selectedRowsOfSelectedBlContainers.Add(container.Item);

                var containerNo = container.Item.ContainerNo;
                await sessionStorage.SetAsync("ContainerNo", containerNo);
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task BlContainerListLine_OnChangedAsync(DataGridRowClickEventArgs<ContainerDataForGridView> container)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _selectedRowsOfAllBlContainers.Clear();
                _selectedRowsOfAllBlContainers.Add(container.Item);
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task BLTab_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _selectedListType = SelectedListType.BL_List;
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task ContainerTab_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _selectedListType = SelectedListType.Container_List;
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task DeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DeleteButton_OnClickAsync));

            try
            {
                if (!IsSelectingBl())
                {
                    _errorMessages.Add(ErrorMessage._blSelectionRequired);
                    OpenErrorMessageModal();
                    return;
                }

                //コンテナが存在する場合はBl削除不可
                foreach (var bl in _selectedBlList)
                {
                    if (bl.ContainerTotal > 0)
                    {
                        _errorMessages.Add("コンテナ情報が存在するため、削除できません。");
                        OpenErrorMessageModal();
                        return;
                    }
                }

                OpenDeleteConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(DeleteButton_OnClickAsync));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));

            try
            {
                await DeleteBlAsync();
                CloseDeleteConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));

            try
            {
                await Task.Run(() =>
                {
                    _showsRemarkReadingModal = false;
                    _showsConfirmationSaveMessageModal = false;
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

        private void CloseDeleteConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                CloseDeleteConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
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

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async Task LoadInitialDataAsync()
        {
            await LoadMasterItemsAsync();
            await LoadDefaultItemsAsync();
        }

        private async Task LoadMasterItemsAsync()
        {
            _msmVessels = await MsmVesselQueryService.FetchAllAsync();
            _msmShippingLines = await MsmShippingLineQueryService.FetchAllAsync();
            _msmOperators = await MsmOperatorQueryService.FetchAllAsync();
            _msmRoutes = await MsmRouteQueryService.FetchAllAsync();
            var terminalList = await MsmTerminalQueryService.FetchForPermissionContainerAsync(_operatorCd);
            _msmTerminalList = terminalList
                .Where(x => x.IsReturnPlace == true)
                .DistinctBy(x => x.TerminalCd)
                .OrderBy(x => x.TerminalCd)
                .ToList();
        }

        private async Task LoadDefaultItemsAsync()
        {
            _iniMstPortSchedules = await CreatePortSchedulesAsync();
            _mstPortSchedules = _iniMstPortSchedules;
        }

        private async ValueTask CreateDisplayDataAsync()
        {
            if (PortScheduleId <= 0)
                return;

            try
            {
                _isSearchBtnDisabled = true;
                _isMfrReadingBtnDisabled = false;


                ClearDataForDisplay();

                await CreateDisplayVesselData();
                await CheckBlData(PortScheduleId);
                if (_errorMessages.Any())
                    return;

                _containerLocationsList = await ToscsvYardmapQueryService.FetchYardContainer();
                await CreateContainerTotalNumberAsync();
                await LoadTableDataAsync();
                await SelectedContainer();
                await ScrollToPosition();
            }
            catch (DataNotFoundException ex)
            {
                ClearDataForDisplay();
                _errorMessages.Add(ex.Message);
                _showsErrorMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                _isSearchBtnDisabled = false;
            }
        }


        /// <summary>
        /// 本船情報の検索/表示情報の設定を行う
        /// </summary>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        private async Task CreateDisplayVesselData()
        {
            _portSchedule = await MstPortScheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
            if (_portSchedule is null)
            {
                _portSchedule = new();
                throw new DataNotFoundException(ErrorMessage._searchPortScheduleNotFound);
            }

            _operatorNmJpn = _msmOperators.FindOperatorNmJpnByOperatorCd(_portSchedule.OperatorCd);
            _route = _msmRoutes.FindMsmRouteByRouteCd(_portSchedule.RoutesCd);
            _selectedExpVoyageNo = _portSchedule.ExpVoyageNo;
            _selectedImpVoyageNo = _portSchedule.ImpVoyageNo;
            var vessel = _msmVessels.Find(x => x.VesselCd == (_portSchedule.VesselCd ?? ""));
            if (vessel != null)
            {
                _vesselCd = _portSchedule.VesselCd;
                _vesselName = !string.IsNullOrWhiteSpace(vessel.VesselNmEng) ? vessel.VesselNmEng : vessel.VesselNmJpn;
            }

            await InvokeAsync(StateHasChanged);
        }

        private async ValueTask<List<MstPortschedule>> CreatePortSchedulesAsync()
        {
            var portSchedules = await MstPortScheduleQueryService.FetchImportPortscheduleAsync(_operatorCd);
            return portSchedules.FindByEtaFrontRear3MonthsBetween();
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
        }

        private async Task CreateBlListAsync()
        {
            _blDataList.Clear();
            _hasPlanedInspection = false;

            foreach (var mstBl in _bls.OrderBy(x => x.ShippingCd).ThenBy(x => x.BlNo))
            {
                var blShippingLine = _msmShippingLines.FindByShippingCd(mstBl.ShippingCd);
                var blContainers = mstBl.Containers;
                var blPermissions = _permissions.Where(x => x.BlId == mstBl.BlId).ToList();
                var bl = new BlDataForGridView(mstBl, blContainers, blPermissions, blShippingLine);
                _blDataList.Add(bl);

                if (bl.IsPlanedInspectionFlg == true)
                    _hasPlanedInspection = true;
            }
        }

        private async ValueTask CreateContainerListAsync()
        {
            _selectedBlcontainers.Clear();

            foreach (var selectedBl in _selectedBlList)
            {
                if (selectedBl?.Containers == null || !selectedBl.Containers.Any())
                    continue;

                var containerNoList = selectedBl.Containers.Select(x => x.ContainerNo).ToList();
                var gateOutResults = await CtstWorkResultQueryService.FetchImportContainerGateOutResultsAsync(containerNoList, _portSchedule.VesselCd, _portSchedule.ImpVoyageNo);
                foreach (var targetContainer in selectedBl.Containers.OrderBy(x => x.ContainerNo))
                {
                    var containerLocation = _containerLocationsList.FindByContainerNo(targetContainer.ContainerNo.Trim());
                    var yardLocation = FormatLocationForDisplay(targetContainer.ContainerSize, containerLocation?.Location.Trim());
                    var containerShippingLine = _msmShippingLines.FindByShippingCd(targetContainer.ShippingCd);
                    var permission = _permissions.FetchImportPermissionAsync(selectedBl.Bl, targetContainer);
                    var inspection = _inspections.FindInspectionCd(targetContainer.ContainerInfoId);
                    var workResult = gateOutResults.FirstOrDefault(x => x.ContainerNo?.Trim() == targetContainer.ContainerNo);
                    var nacc = _naccList.FindMstNaccs(targetContainer.ContainerInfoId);
                    var container = new ContainerDataForGridView(targetContainer, permission, selectedBl.Bl, containerShippingLine, yardLocation, workResult, inspection, nacc, _user);
                    _selectedBlcontainers.Add(container);
                }
            }

            if (!string.IsNullOrWhiteSpace(_inputContainerNo))
            {
                var targetContainer = _selectedBlcontainers.Where(c => c.ContainerNo.EndsWith(_inputContainerNo)).ToList();
                if (targetContainer is null) return;
                _selectedRowsOfSelectedBlContainers = targetContainer.ToHashSet();
            }
            else if (_selectedBlcontainers.Any())
            {
                var storageData = await sessionStorage.GetAsync<string>("ContainerNo");
                var containerNo = storageData.Value ?? "";

                var containerToAdd = _selectedBlcontainers.FirstOrDefault(x => x.ContainerNo == containerNo)
                                  ?? _selectedBlcontainers.FirstOrDefault();

                if (containerToAdd != null)
                    _selectedRowsOfSelectedBlContainers.Add(containerToAdd);
            }
        }

        private async ValueTask DeleteBlAsync()
        {
            List<MstBl> targetBls = new();

            foreach (var bl in _selectedBlList)
            {
                targetBls.Add(_bls.SingleOrDefault(mstBl => mstBl.BlId == bl.BlId));
            }

            await MstBlCommandService.DeleteAsync(targetBls);

            await ReloadForChangedBl(0);
        }

        private bool IsSelectingSingleBl()
        {
            return _selectedBlList?.Count(x => x is not null) == 1;
        }

        private bool IsSelectingSingleContainer()
        {
            return _selectedBlcontainers.Count > 1;
        }

        private bool IsSelectingBl()
        {
            return _selectedBlList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingContainer()
        {
            return _selectedRowsOfSelectedBlContainers?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingMultipleContainer()
        {
            return _selectedRowsOfSelectedBlContainers.Count > 1;
        }

        private bool ValidateSelectedSingleBl()
        {
            if (!IsSelectingBl())
            {
                _errorMessages.Add(ErrorMessage._blSelectionRequired);
                return false;
            }

            return true;
        }

        private bool ValidateSelectedSingleBlForBlSplit()
        {
            if (!IsSelectingBl())
            {
                _errorMessages.Add(ErrorMessage._blSelectionRequired);
                return false;
            }

            return true;
        }

        private bool ValidateSelectedPortSchedule()
        {
            if (_portSchedule.PortScheduleId != PortScheduleId || _portSchedule.PortScheduleId == 0)
            {
                _vesselCdBackColor = DefaultColor.ErrorColor;
                _impVoyageBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add(ErrorMessage._vesselCdAndImpVoyageNoSelectionRequired);
                return false;
            }

            return true;
        }

        private bool ValidateSelectedSingleContainer()
        {
            if (!IsSelectingContainer())
            {
                _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                return false;
            }

            if (IsSelectingMultipleContainer())
            {
                _errorMessages.Add(ErrorMessage._notEditableMultipleData);
                return false;
            }

            return true;
        }

        private void ClearDataForDisplay()
        {
            _selectedBlList.Clear();
            _allblContainers.Clear();
            _selectedRowsOfAllBlContainers.Clear();
            _blDataList.Clear();
            _selectedBlcontainers.Clear();
            _selectedRowsOfSelectedBlContainers = new();
        }

        private async Task BlNoEnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                ShowBlNoLoadingIcon();
                _isSearchBtnDisabled = true;
                _inputContainerNo = "";
                _inputListNo = "";
                _selectedListNoItem = "";

                ResetInputItem();

                if (string.IsNullOrWhiteSpace(_inputBlNo))
                {
                    _blNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._blNoInputRequired);
                    OpenErrorMessageModal();
                    return;
                }

                await DataPrepareForBlNoSearch();
                await ScrollToPosition();
            }
            catch (DataNotFoundException ex)
            {
                ClearDataForDisplay();
                _errorMessages.Add(ErrorMessage._searchBlNotFound);
                _showsErrorMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                _isSearchBtnDisabled = false;
                HideBlNoLoadingIcon();
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask DataPrepareForBlNoSearch()
        {
            if (string.IsNullOrWhiteSpace(_inputBlNo))
                return;

            _inputBlNo = _inputBlNo?.Trim().ToString();
            if (_selectedListType == SelectedListType.BL_List)
                await HandleBlListTypeAsync();
            else
                await HandleBlContainerListTypeAsync();
        }

        private async Task HandleBlListTypeAsync()
        {
            if (!_blDataList.Any())
            {
                await FindDataAsync();
                return;
            }

            _selectedBlList.Clear();
            _selectedRowsOfSelectedBlContainers.Clear();

            var targetBl = _blDataList.SingleOrDefault(b => b.BlNo == _inputBlNo);
            if (targetBl is null)
            {
                await FindDataAsync();
                return;
            }

            var targetContainer = _selectedBlcontainers
                .SingleOrDefault(c => c.ContainerNo == targetBl.ContainerNo);

            if (targetContainer is null)
            {
                await FindDataAsync();
                return;
            }

            _selectedBlList.Add(targetBl);
            _selectedRowsOfSelectedBlContainers.Add(targetContainer);
            await ScrollToPosition();
        }

        private async Task HandleBlContainerListTypeAsync()
        {
            if (!_allblContainers.Any())
            {
                await FindDataAsync();
                return;
            }

            _selectedRowsOfAllBlContainers.Clear();

            var targetBl = _allblContainers.FirstOrDefault(b => b.BlNo == _inputBlNo);
            if (targetBl is null)
            {
                await FindDataAsync();
                return;
            }

            _selectedRowsOfAllBlContainers.Add(targetBl);
            await ScrollToPosition();
        }

        private async ValueTask LoadDataByBlNoAsync()
        {
            List<MstContainer> mstContainerList = new();

            var blNo = "";
            var mstContainer = new MstContainer();
            var containerNoOrBlNo = "";

            var portSchedules = await MstPortScheduleQueryService.FindByEtaDateUsualRangeAsync();

            if (!string.IsNullOrWhiteSpace(_inputContainerNo))
            {
                mstContainer = _containers.FindMstContainerByContainerNo(_inputContainerNo);

                if (mstContainer == null)
                {
                    mstContainerList = await MstContainerQueryService.FetchImportContainerByContainerNoAndOperatorCdAsync(portSchedules, _inputContainerNo, _operatorCd);

                    var targetPortSchedule = portSchedules.FindPastPortScheduleByLatestEta(mstContainerList);

                    if (targetPortSchedule is null)
                    {
                        ClearDisplayData();

                        var value = string.Format("コンテナNO.&nbsp;[{0}]&nbsp;", _inputContainerNo);
                        _errorMessages.Add(AddErrorMessage(value));
                        return;
                    }

                    mstContainer = await MstContainerQueryService.FetchMstContainerByPortscheduleIdAndOperatorCdAsync(targetPortSchedule.PortScheduleId, _inputContainerNo, _operatorCd);
                    containerNoOrBlNo = string.Format("コンテナNO.&nbsp;[{0}]&nbsp;", _inputContainerNo);
                }
            }

            if (mstContainer != null)
                blNo = mstContainer.Bls.Count() != 0 ? mstContainer.Bls?.First().BlNo : "";

            if (!string.IsNullOrWhiteSpace(_inputBlNo))
            {
                _blNo = _inputBlNo;
                containerNoOrBlNo = string.Format("B/L NO.&nbsp;[{0}]&nbsp;", _inputBlNo);
            }
            else
            {
                _blNo = blNo;
            }

            var mstBlList = _bls.FindByBlNo(_blNo);

            if (!mstBlList.Any())
            {
                mstBlList = await MstBlQueryService.FetchMstBlListByBlNoAndOperatorCdAsync(_blNo, _operatorCd);

                if (!mstBlList.Any())
                {
                    ClearDisplayData();

                    var value = string.Format("B/L NO.&nbsp;[{0}]&nbsp;", _blNo);
                    _errorMessages.Add(AddErrorMessage(value));
                    return;
                }
            }

            var portScheduleIdList = mstBlList.FindPortscheduleIdList();

            var mstPorstScheduleList = await MstPortScheduleQueryService.FetchByPortscheduleIdListAsync(portScheduleIdList);

            if (!mstPorstScheduleList.Any())
            {
                _blNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add(ErrorMessage._searchBlNotFound);
                return;
            }

            var currentDateTime = DateTime.Now;

            var mstPorstSchedule = mstPorstScheduleList.FindFuturePortScheduleByEta(currentDateTime);

            if (mstPorstSchedule == null)
                mstPorstSchedule = mstPorstScheduleList.FindPastPortScheduleByEta(currentDateTime);

            var portScheduleId = mstPorstSchedule.PortScheduleId;
            _portSchedule = portSchedules.FindByPortScheduleId(portScheduleId);

            if (_portSchedule == null)
            {
                if (PortScheduleId != portScheduleId)
                {
                    ClearDisplayData();

                    _errorMessages.Add(AddErrorMessage(containerNoOrBlNo));
                    return;
                }
                _portSchedule = mstPorstSchedule;
            }

            PortScheduleId = portScheduleId;
            _selectedImpVoyageNo = _portSchedule.ImpVoyageNo;
            _selectedExpVoyageNo = _portSchedule.ExpVoyageNo;
            var vessel = _msmVessels.Find(x => x.VesselCd == (_portSchedule.VesselCd ?? ""));
            if (vessel != null)
                _vesselName = !string.IsNullOrWhiteSpace(vessel.VesselNmEng) ? vessel.VesselNmEng : vessel.VesselNmJpn;
            _operatorNmJpn = _msmOperators.FindOperatorNmJpnByOperatorCd(_portSchedule?.OperatorCd);
            _route = _msmRoutes.FindMsmRouteByRouteCd(_portSchedule?.RoutesCd);

            await CreateContainerTotalNumberAsync();
        }

        private void ClearDisplayData()
        {
            _containerTotalNumber = new();
        }

        private async ValueTask LoadTableDataAsync()
        {
            await CheckBlData(PortScheduleId);
            if (_errorMessages.Any()) return;

            _containers = await MstContainerQueryService.FetchByOperatorCdAndPortScheduleIdAsync(_operatorCd, PortScheduleId);

            await SearchRequiredData();
            await CreateBlListAsync();
            await CreateBlContainerListAsync();

            //[B/LNo.]で検索した場合は、コンテナリストも表示する
            if (!string.IsNullOrWhiteSpace(_inputBlNo) || !string.IsNullOrWhiteSpace(_blNo) || _updateBlId > 0)
            {
                var blNo = !string.IsNullOrWhiteSpace(_inputBlNo) ? _inputBlNo : _blNo;

                var targetBl = _blDataList.SingleOrDefault(b => b.BlNo == blNo);

                if (_updateBlId > 0)
                    targetBl = _blDataList.SingleOrDefault(b => b.BlId == _updateBlId);

                if (targetBl is null) return;
                _selectedBlList.Add(targetBl);
            }
            else if (_blDataList.Any())
            {
                var storageData = await sessionStorage.GetAsync<string>("BlNo");
                var blNo = storageData.Value ?? "";

                var blToAdd = _blDataList.FirstOrDefault(x => x.BlNo == blNo)
                                 ?? _blDataList.FirstOrDefault();

                if (blToAdd != null)
                    _selectedBlList.Add(blToAdd);
            }

            await CreateContainerListAsync();
        }

        private async ValueTask ScrollToPosition()
        {
            if (_selectedListType == SelectedListType.BL_List)
            {
                await InvokeAsync(StateHasChanged);
                await ScrollToBlAndContainerNo(_selectedBlList?.FirstOrDefault()?.BlNo, _selectedRowsOfSelectedBlContainers?.FirstOrDefault()?.ContainerNo);
                return;
            }

            if (!string.IsNullOrWhiteSpace(_inputBlNo))
            {
                var targetBlList = _allblContainers
                    .Where(b => b.BlNo == _inputBlNo)
                    .OrderBy(x => x.BlNo)
                    .ToList();

                if (!targetBlList.Any())
                {
                    ShowErrorMessage($"B/L NO.&nbsp;[{_inputBlNo}]&nbsp;", _inputBlNo);
                    return;
                }

                _selectedRowsOfAllBlContainers = targetBlList.ToHashSet();

                await InvokeAsync(StateHasChanged);
                await ScrollToDefaultSelected();
            }
            else if (!string.IsNullOrWhiteSpace(_inputContainerNo))
            {
                _allblContainers = _allblContainers.OrderBy(x => x.ContainerNo).ToList();
                var targetBlList = _allblContainers
                    .Where(b => b.ContainerNo.EndsWith(_inputContainerNo))
                    .ToList();

                if (!targetBlList.Any())
                {
                    ShowErrorMessage($"コンテナNO.&nbsp;[{_inputContainerNo}]&nbsp;", _inputContainerNo);
                    return;
                }

                _selectedRowsOfAllBlContainers = targetBlList.ToHashSet();

                await InvokeAsync(StateHasChanged);
                await ScrollToDefaultSelected();
            }
            else if (_selectedRowsOfAllBlContainers?.Any() == true)
            {
                await InvokeAsync(StateHasChanged);
                await ScrollToDefaultSelected();
            }
        }

        private async ValueTask ScrollToBlAndContainerNo(string blNo, string containerNo)
        {
            if (!string.IsNullOrWhiteSpace(blNo))
                await ScrollPositioner.ScrollToBlRow(blNo);

            if (!string.IsNullOrWhiteSpace(containerNo))
                await ScrollPositioner.ScrollToContainerRow(containerNo);
        }

        private async ValueTask ScrollToDefaultSelected()
        {
            var blContainer = _selectedRowsOfAllBlContainers?.FirstOrDefault();
            if (blContainer != null)
                await ScrollToBlAndContainerNo(blContainer.BlNo, blContainer.ContainerNo);
        }

        private void ShowErrorMessage(string formattedMessage, string rawInput)
        {
            _errorMessages.Add(AddErrorMessage(rawInput));
            _showsErrorMessageModal = true;
        }

        private async ValueTask SearchRequiredData()
        {
            var containerInfoIds = _containers.CreateContainerInfoIdList();
            var portscheduleIds = _containers.DistinctByPortScheduleId();
            var blIds = _bls.CreateBlIdList();

            _permissions = await MstPermissionQueryService.FetchImportPermissionListAsync(containerInfoIds, portscheduleIds, blIds);
            _inspections = await MstInspectionQueryService.FetchByPortScheduleIdAsync(PortScheduleId);
            _naccList = await MstNaccsQueryService.FetchImportNaccsListAsync(containerInfoIds, portscheduleIds, blIds);
        }

        private async ValueTask CreateBlContainerListAsync()
        {
            _allblContainers.Clear();

            var gateOutResults = await CtstWorkResultQueryService.FetchImportContainerGateOutResultsAsync(_portSchedule.VesselCd, _portSchedule.ImpVoyageNo);
            foreach (var container in _containers)
            {
                var targetBls = container.Bls;
                var containerLocation = _containerLocationsList.FindByContainerNo(container?.ContainerNo.Trim());
                var workResult = gateOutResults.FirstOrDefault(x => x.ContainerNo?.Trim() == container?.ContainerNo);
                var inspection = _inspections.FindInspectionCd(container.ContainerInfoId);
                var nacc = _naccList.FindMstNaccs(container.ContainerInfoId);

                if (!targetBls.Any()) continue;

                foreach (var targetBl in targetBls.OrderBy(x => x.BlNo))
                {
                    var yardLocation = FormatLocationForDisplay(container.ContainerSize, containerLocation?.Location.Trim());
                    var blShippingLine = _msmShippingLines.FindByShippingCd(targetBl.ShippingCd);
                    var permission = _permissions.FetchImportPermissionAsync(targetBl, container);
                    var containerData = new ContainerDataForGridView(container, permission, targetBl, blShippingLine, yardLocation, workResult, inspection, nacc, _user);
                    _allblContainers.Add(containerData);
                }
            }

            _allblContainers = _allblContainers.OrderBy(x => x.ContainerNo).ToList();
        }

        private async Task ReadExcel_OnChangeAsync(InputFileChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ReadExcel_OnChangeAsync));
            try
            {
                _freeTimeBlDataList.Clear();
                _freeTimeContainerDataList.Clear();

                await ReadExcelAsync(e.File);

                if (e.File != null)
                    _freetimeFileName = e.File.Name;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ReadExcel_OnChangeAsync));
        }

        private async ValueTask ReadExcelAsync(IBrowserFile file)
        {
            Logger.WriteMethodStarted(_userName, nameof(ReadExcelAsync));
            try
            {
                if (_selectedOption == 0)
                {
                    _freeTimeBlDataList = await _excelReader.ReadAllBl(file);

                    if (!_freeTimeBlDataList.Any())
                    {
                        _errorMessages.Add("ファイル内にフリータイム情報が存在しませんでした。");
                        OpenErrorMessageModal();
                        return;
                    }
                }
                else
                {
                    _freeTimeContainerDataList = await _excelReader.ReadAllContainer(file);

                    if (!_freeTimeContainerDataList.Any())
                    {
                        _errorMessages.Add("ファイル内にフリータイム情報が存在しませんでした。");
                        _showsErrorMessageModal = true;
                        return;
                    }
                }
            }
            catch (FileFormatException ex)
            {
                _errorMessages.Add(ex.Message);
                ShowExpectedErrorMessageModal(ex);
            }
            catch (InvalidDataException ex)
            {
                _errorMessages.Add(ex.Message);
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ReadExcelAsync));
        }

        private async Task ShowRegisterModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowRegisterModalButton_OnClickAsync));
            try
            {
                if (_selectedOption == 0)
                    ValidationBlDataFromFile();
                else
                    ValidationContainerDataFromFile();

                if (_errorMessages.Any())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _showsConfirmationSaveMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowRegisterModalButton_OnClickAsync));
        }

        private void ValidationBlDataFromFile()
        {
            var blNos = _blDataList.Select(b => b.BlNo).ToList();
            List<string> wrongBlNoList = new List<string>();

            foreach (var bl in _freeTimeBlDataList)
            {
                if (!(blNos.Contains(bl.BlNo)))
                    wrongBlNoList.Add(bl.BlNo);
            }

            if (wrongBlNoList.Any())
                _errorMessages.Add($"対象外のB/L NO［{string.Join("、", wrongBlNoList)}］が一致しません。");
        }

        private void ValidationContainerDataFromFile()
        {
            var blContainerNos = _allblContainers.Select(b => b.ContainerNo).ToList();
            List<string> wrongContainerNoList = new List<string>();

            foreach (var container in _freeTimeContainerDataList)
            {
                if (!(blContainerNos.Contains(container.ContainerNo)))
                    wrongContainerNoList.Add(container.ContainerNo);
            }

            if (wrongContainerNoList.Any())
                _errorMessages.Add($"対象外のコンテナ番号［{string.Join("、", wrongContainerNoList)}］が一致しません。");
        }

        private bool IsExistingBlInformation()
        {
            return _selectedOption == 0 ? _freeTimeBlDataList?.Any(x => x is not null) ?? false : _freeTimeContainerDataList?.Any(x => x is not null) ?? false;
        }

        private async Task SaveConfirmButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveConfirmButton_OnClickAsync));

            try
            {
                var mstPermissionList = new List<MstPermission>();

                if (_selectedOption == 0)
                {
                    foreach (var inputBl in _freeTimeBlDataList)
                    {
                        foreach (var blData in _blDataList.Where(w => w.BlNo == inputBl.BlNo))
                        {
                            var mstPermission = new MstPermission();
                            mstPermission.BlId = blData.BlId;
                            mstPermission.FreetimePeriod = inputBl.SpecialDemurrageFreeTimeDays.ToString();
                            mstPermission.FreetimeFrom = DateTime.Parse(inputBl.FreeTimeFrom);
                            mstPermission.FreetimeTo = DateTime.Parse(inputBl.FreeTimeTo);
                            mstPermission.LastUpdatedByCd = _userName;

                            mstPermissionList.Add(mstPermission);
                        }
                    }

                    await MstPermissionCommandService.UpdateFreeTimeBlAsync(mstPermissionList);
                }
                else
                {
                    foreach (var inputContainer in _freeTimeContainerDataList)
                    {
                        foreach (var containerData in _allblContainers.Where(w => w.ContainerNo == inputContainer.ContainerNo))
                        {
                            var mstPermission = new MstPermission();
                            mstPermission.ContainerInfoId = containerData.ContainerInfoId;
                            mstPermission.FreetimePeriod = inputContainer.SpecialDemurrageFreeTimeDays.ToString();
                            mstPermission.FreetimeFrom = DateTime.Parse(inputContainer.FreeTimeFrom);
                            mstPermission.FreetimeTo = DateTime.Parse(inputContainer.FreeTimeTo); ;
                            mstPermission.LastUpdatedByCd = _userName;

                            mstPermissionList.Add(mstPermission);
                        }
                    }

                    await MstPermissionCommandService.UpdateFreeTimeContainerAsync(mstPermissionList);
                }

                _showsConfirmationSaveMessageModal = false;
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(SaveConfirmButton_OnClickAsync));
        }

        private bool IsExistingBl()
        {
            return _blDataList?.Any(x => x is not null) ?? false;
        }

        private async Task CloseSavedMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                CloseSavedMessageModal();
                CloseTerminalEntryDateSettingModal();
                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseFreeTimeModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await Task.Run(() =>
                {
                    _showsBlFreeTimeListModel = false;
                    _showsConfirmationSaveMessageModal = false;
                    _showsSavedMessageModal = false;
                });
            }
            catch (Exception ex)
            {
                _isSearchProcess = false;
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseFreeTimeModalButton_OnClickAsync));
        }

        private async ValueTask DownloadBlListAsync()
        {
            _csvDataList.Clear();

            await CreateBlListForCsvAsync();
            CreateHeaderForCsv();
            await DownloadCsvFileAsync();
        }

        private async ValueTask CreateBlListForCsvAsync()
        {
            var targetContainers = await MstContainerQueryService.FetchImportContainerAsync((int)PortScheduleId, _operatorCd);
            targetContainers.OrderBy(container => container.ShippingCd)
                            .ThenBy(container => container.ContainerNo);

            foreach (var container in targetContainers)
            {
                var targetBl = container.Bls.FirstOrDefault();
                var yotWorkResult = await YotWorkResultQueryService.FetchByContainerInfoIdAsync(container.ContainerInfoId);

                var emplacementEntryDate = "";
                var gateOutDate = "";
                if (yotWorkResult != null)
                {
                    if (yotWorkResult.OperationCd == "DS")
                        emplacementEntryDate = yotWorkResult.WorkEndDt.Value.ToString("yyyy/MM/dd");

                    if (yotWorkResult.OperationCd == "IO")
                        gateOutDate = yotWorkResult.WorkEndDt.Value.ToString("yyyy/MM/dd");
                }

                BlListForCsv blData = new();

                blData.Now = DateTime.Now.ToString("yyyy/MM/dd");
                blData.VesselNm = targetBl.VesselNmJpn ?? "";
                blData.VoyageNo = targetBl.VoyageNo ?? "";
                blData.ShippingCd = targetBl.ShippingCd ?? "";
                blData.BlNo = targetBl.BlNo ?? "";
                blData.ConsigneeNm = targetBl.ConsigneeNm ?? "";
                blData.CommodityNmJpn = targetBl.CommodityNmJpn ?? "";
                blData.ForwarderNm = targetBl.ForwarderNm ?? "";
                blData.Pol = targetBl.Pol ?? "";
                blData.Remarks = targetBl.Remarks ?? "";
                blData.ContainerNo = container.ContainerNo ?? "";
                blData.ContainerSize = container.ContainerSize ?? "";
                blData.ContainerType = container.ContainerType ?? "";
                blData.ContainerHeight = container.ContainerHeight ?? "";
                blData.GrossWeight = !container.GrossWeight.HasValue ? "" : container.GrossWeight.ToString();
                blData.YardLocation = container.YardLocation ?? "";
                blData.EmplacementEntryDate = emplacementEntryDate;
                blData.GateOutDate = gateOutDate;
                blData.Seal1 = container.Seal1 ?? "";
                blData.Seal2 = container.Seal2 ?? "";
                blData.Seal3 = container.Seal3 ?? "";
                blData.Reseal1 = container.Reseal1 ?? "";
                blData.Reseal2 = container.Reseal2 ?? "";
                blData.Reseal3 = container.Reseal3 ?? "";
                blData.DangerImdg1 = container.DangerImdg1 ?? "";
                blData.DangerUn1 = container.DangerUn1 ?? "";
                blData.DangerImdg2 = container.DangerImdg2 ?? "";
                blData.DangerUn2 = container.DangerUn2 ?? "";
                blData.DangerImdg3 = container.DangerImdg3 ?? "";
                blData.DangerUn3 = container.DangerUn3 ?? "";
                blData.DangerImdg4 = container.DangerImdg4 ?? "";
                blData.DangerUn4 = container.DangerUn4 ?? "";
                blData.DangerImdg5 = container.DangerImdg5 ?? "";
                blData.DangerUn5 = container.DangerUn5 ?? "";

                _csvDataList.Add(blData);
            }
        }

        private void CreateHeaderForCsv()
        {
            _csvHeader.Now = "出力日";
            _csvHeader.VesselNm = "本船名";
            _csvHeader.VoyageNo = "VOY";
            _csvHeader.ShippingCd = "船社";
            _csvHeader.BlNo = "B/L No.";
            _csvHeader.ConsigneeNm = "荷主名";
            _csvHeader.CommodityNmJpn = "品名";
            _csvHeader.ForwarderNm = "海貨業者";
            _csvHeader.Pol = "POL";
            _csvHeader.Remarks = "Remarks";
            _csvHeader.ContainerNo = "コンテナNo.";
            _csvHeader.ContainerSize = "SZ";
            _csvHeader.ContainerType = "TP";
            _csvHeader.ContainerHeight = "高さ";
            _csvHeader.GrossWeight = "重量";
            _csvHeader.YardLocation = "LOC";
            _csvHeader.EmplacementEntryDate = "搬入登録日";
            _csvHeader.GateOutDate = "搬出日";
            _csvHeader.Seal1 = "Seal NO1";
            _csvHeader.Seal2 = "Seal NO2";
            _csvHeader.Seal3 = "Seal NO3";
            _csvHeader.Reseal1 = "Reseal NO1";
            _csvHeader.Reseal2 = "Reseal NO2";
            _csvHeader.Reseal3 = "Reseal NO3";
            _csvHeader.DangerImdg1 = "IMDG1";
            _csvHeader.DangerUn1 = "UN1";
            _csvHeader.DangerImdg2 = "IMDG2";
            _csvHeader.DangerUn2 = "UN2";
            _csvHeader.DangerImdg3 = "IMDG3";
            _csvHeader.DangerUn3 = "UN3";
            _csvHeader.DangerImdg4 = "IMDG4";
            _csvHeader.DangerUn4 = "UN4";
            _csvHeader.DangerImdg5 = "IMDG5";
            _csvHeader.DangerUn5 = "UN5";

            _csvDataList.Insert(0, _csvHeader);
        }

        private async ValueTask DownloadCsvFileAsync()
        {
            using (MemoryStream memoryStream = new())
            {
                using (StreamWriter fileStream = new(memoryStream, Encoding.UTF8))
                {
                    foreach (var csvData in _csvDataList)
                    {
                        IEnumerable<string> values = csvData.GetType().GetProperties()
                            .Select(p => "\"" + p.GetValue(csvData)?.ToString() + "\"" ?? "");
                        fileStream.WriteLine(string.Join(',', values));
                    }

                    fileStream.Flush();
                    memoryStream.Position = 0;
                    var fileName = "BLList.csv";
                    await FileDownloader.DownloadAsync(memoryStream, fileName);
                }
            }
        }

        private void ClaimBlReload() => _claimsBlReload = true;

        private void HandleToClaimBlReload() => _claimsBlReload = false;

        private async ValueTask ImportPermissionModal_OnCloseAsync()
        {
            if (!_claimsBlReload)
                return;

            HandleToClaimBlReload();
            await ReloadForChangedBl(0);
        }

        private async Task ReloadForChangedBl(int blId)
        {
            Logger.WriteMethodStarted(_user.Name, nameof(ReloadForChangedBl));
            try
            {
                await Task.Run(() =>
                {
                    _showsBlRegistrationModal = false;
                    _showsBlEditModal = false;
                    _showsFreetimeSettingsModal = false;
                    _showsEmptyVanBlSplitModal = false;
                });

                //コンテナ数の増減を画面に反映
                await CreateDisplayDataAsync();

                _updateBlId = 0;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(ReloadForChangedBl));
        }

        private async Task ReloadForChangedContainer()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(ReloadForChangedContainer));
            try
            {
                await Task.Run(() =>
                {
                    _showsContainerInfoAttrModal = false;
                });

                //コンテナ数の増減を画面に反映
                await CreateDisplayDataAsync();

                if (_selectedListType == SelectedListType.BL_List)
                {
                    if (_blId != 0)
                        _selectedBlList = _blDataList.Where(x => x.BlId == _blId).ToHashSet();

                    await CreateContainerListAsync();

                    if (_containerInfoId != 0)
                        _selectedRowsOfSelectedBlContainers = _selectedBlcontainers.Where(x => x.ContainerInfoId == _containerInfoId).ToHashSet();

                    await InvokeAsync(StateHasChanged);
                    await Task.Run(async () =>
                    {
                        await ScrollPositioner.ScrollToBlRow(_selectedBlList?.FirstOrDefault()?.BlNo);
                        await ScrollPositioner.ScrollToContainerRow(_selectedRowsOfSelectedBlContainers?.FirstOrDefault()?.ContainerNo);
                    });
                }
                else
                {
                    if (_containerInfoId != 0 && _blId != 0)
                        _selectedRowsOfAllBlContainers = _allblContainers.Where(x => x.ContainerInfoId == _containerInfoId && x.BlId == _blId).ToHashSet();

                    await InvokeAsync(StateHasChanged);
                    await Task.Run(async () =>
                    {
                        await ScrollPositioner.ScrollToBlRow(_selectedRowsOfAllBlContainers?.FirstOrDefault().BlNo);
                    });
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(ReloadForChangedContainer));
        }

        private void OpenDeleteConfirmationModal()
        {
            _showsDeleteConfirmationMessageModal = true;
        }

        private void CloseDeleteConfirmationModal()
        {
            _showsDeleteConfirmationMessageModal = false;
        }

        private void CloseSavedMessageModal()
        {
            _showsSavedMessageModal = false;
        }

        private void OpenErrorMessageModal()
        {
            _showsErrorMessageModal = true;
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages = new();
            _showsErrorMessageModal = false;
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            OpenErrorMessageModal();
            Logger.WriteExpectedExceptionOccured(ex);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add(ErrorMessage._unexpectedException);
            OpenErrorMessageModal();
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private void ShowBlNoLoadingIcon() => _showsBlNoLoadingIcon = true;

        private void HideBlNoLoadingIcon() => _showsBlNoLoadingIcon = false;

        private void ShowContainerNoLoadingIcon() => _showsContainerNoLoadingIcon = true;

        private void HideContainerNoLoadingIcon() => _showsContainerNoLoadingIcon = false;

        private void ShowVesselCdLoadingIcon() => _showsVesselCdLoadingIcon = true;

        private void HideVesselCdLoadingIcon() => _showsVesselCdLoadingIcon = false;

        private string CurrentSelectedContainerCountLabel
           => $"選択中：{_selectedRowsOfAllBlContainers.Where(c => c is not null).DistinctBy(c => c.ContainerNo).Count()}/{_allblContainers.DistinctBy(c => c.ContainerNo).Count()}";
        // UNDONE _selectedBlContainerList.Add(null)を修正

        private string CurrentSelectedBlCountLabel
           => $"選択中：{_selectedBlList.Count}/{_blDataList.Count}";

        private string GetSelectedBlRowStyle(BlDataForGridView blData, int rowIndex)
        {
            if (_selectedBlList.Contains(blData))
            {
                blData.BackColorShip = ListStyle.Row.Selected;
                return ListStyle.Row.Selected;
            }
            else
            {
                var shippingLine = _msmShippingLines.SingleOrDefault(item => item.ShippingCd == blData.ShippingCd);
                blData.BackColorShip = shippingLine?.BackColor ?? "";
                return "";
            }
        }

        private string GetSelectedContainerRowStyle(ContainerDataForGridView containerData, int rowIndex)
        {
            if (_selectedRowsOfSelectedBlContainers.Contains(containerData))
            {
                containerData.BackColorShip = ListStyle.Row.Selected;
                return ListStyle.Row.Selected;
            }
            else
            {
                var shippingLine = _msmShippingLines.SingleOrDefault(item => item.ShippingCd == containerData.ShippingCd);
                containerData.BackColorShip = shippingLine?.BackColor ?? "";
                return "";
            }
        }

        private string GetSelectedBlContainerRowStyle(ContainerDataForGridView containerData, int rowIndex)
        {
            if (_selectedRowsOfAllBlContainers.Contains(containerData))
            {
                containerData.BackColorShip = ListStyle.Row.Selected;
                return ListStyle.Row.Selected;
            }
            else
            {
                var shippingLine = _msmShippingLines.SingleOrDefault(item => item.ShippingCd == containerData.ShippingCd);
                containerData.BackColorShip = shippingLine?.BackColor ?? "";
                return "";
            }
        }

        private Func<BlDataForGridView, string> _shippingCdCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColorShip) ? DefaultColor.TextColor : x.TextColorShip;
            var backColor = string.IsNullOrWhiteSpace(x.BackColorShip) ? DefaultColor.BackColor : x.BackColorShip;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private Func<ContainerDataForGridView, string> _shippingCdCellStyleFuncForContainer => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColorShip) ? DefaultColor.TextColor : x.TextColorShip;
            var backColor = string.IsNullOrWhiteSpace(x.BackColorShip) ? DefaultColor.BackColor : x.BackColorShip;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private async Task BtnBlNoSearch_OnClickAsync(MouseEventArgs e)
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                ShowBlNoLoadingIcon();
                _isSearchBtnDisabled = true;
                _inputContainerNo = "";
                _inputListNo = "";
                _selectedListNoItem = "";

                ResetInputItem();

                if (string.IsNullOrWhiteSpace(_inputBlNo))
                {
                    _blNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._blNoInputRequired);
                    OpenErrorMessageModal();
                    return;
                }

                await DataPrepareForBlNoSearch();
                await ScrollToPosition();
            }
            catch (DataNotFoundException ex)
            {
                ClearDataForDisplay();
                _errorMessages.Add(ErrorMessage._searchBlNotFound);
                _showsErrorMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                _isSearchBtnDisabled = false;
                HideBlNoLoadingIcon();
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask FindDataAsync()
        {
            await LoadDataByBlNoAsync();

            ClearDataForDisplay();

            if (_errorMessages.Any())
            {
                OpenErrorMessageModal();
                return;
            }

            await LoadTableDataAsync();
        }

        private async Task BtnContainerNoSearch_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                ShowContainerNoLoadingIcon();
                _isSearchBtnDisabled = true;

                _inputBlNo = "";
                _inputListNo = "";
                _selectedListNoItem = "";

                ResetInputItem();

                if (string.IsNullOrWhiteSpace(_inputContainerNo))
                {
                    _containerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._containerNoInputRequired);
                    OpenErrorMessageModal();
                    return;
                }

                await DataPrepareForContainerNoSearch();
                await ScrollToPosition();
            }
            catch (DataNotFoundException ex)
            {
                ClearDataForDisplay();
                _errorMessages.Add(ErrorMessage._searchContainerNotFound);
                _showsErrorMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                _isSearchBtnDisabled = false;
                HideContainerNoLoadingIcon();
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async Task BtnListNoSearch_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                _isSearchBtnDisabled = true;

                _inputBlNo = "";
                _inputContainerNo = "";

                Validate();

                if (_errorMessages.Any())
                {
                    OpenErrorMessageModal();
                    return;
                }

                await LoadDataByListNoAsync();
            }
            catch (DataNotFoundException ex)
            {
                ClearDataForDisplay();
                _errorMessages.Add(ErrorMessage._searchContainerNotFound);
                _showsErrorMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                _isSearchBtnDisabled = false;
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private void Validate()
        {
            _errorMessages.Clear();
            ResetInputItem();

            if (string.IsNullOrWhiteSpace(_inputListNo) && string.IsNullOrWhiteSpace(_selectedListNoItem))
            {
                _listNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add(ErrorMessage._listNoInputRequired);
                return;
            }

            if (!string.IsNullOrWhiteSpace(_inputListNo))
            {
                if (string.IsNullOrWhiteSpace(_selectedListNoItem))
                {
                    _errorMessages.Add(ErrorMessage._listNoProcessModeRequired);
                    return;
                }
            }

            if (!_allblContainers.Any() && _selectedListNoItem == "1")
            {
                _errorMessages.Add(ErrorMessage._searchContainerNotFound);
                return;
            }

            if (!string.IsNullOrWhiteSpace(_selectedListNoItem) && _selectedListNoItem != "3")
            {
                if (string.IsNullOrWhiteSpace(_inputListNo))
                {
                    _listNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._listNoInputRequired);
                    return;
                }
            }

            if (!string.IsNullOrWhiteSpace(_selectedListNoItem) && _selectedListNoItem != "1")
            {
                if (!_selectedRowsOfAllBlContainers.Any())
                {
                    _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    return;
                }
            }
        }

        private async ValueTask LoadDataByListNoAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await LoadTableDataAsync();

                switch (_selectedListNoItem)
                {
                    case "1":
                        await SearchByListNo();
                        break;
                    case "2":
                        await RegisterListNo();
                        break;
                    case "3":
                        await RemoveListNo();
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SearchByListNo()
        {
            _selectedRowsOfAllBlContainers = _allblContainers
                .Where(x => x.ListNo == _inputListNo)
                .ToHashSet();

            if (!_selectedRowsOfAllBlContainers.Any())
            {
                _errorMessages.Add($"入力されたLIST_NO.[{_inputListNo}]は存在しません。");
                _showsErrorMessageModal = true;
                return;
            }

            await OrderAndScrollPostion();
        }

        private async Task OrderAndScrollPostion()
        {
            await Task.Run(() =>
            {
                _allblContainers = _allblContainers
                    .OrderBy(x => x.ListNo)
                    .ThenBy(x => x.ContainerNo)
                    .ToList();
            });

            await InvokeAsync(StateHasChanged);

            await Task.Run(async () =>
            {
                await ScrollPositioner.ScrollToListNoRow(_selectedRowsOfAllBlContainers?.FirstOrDefault()?.ListNo);
            });
        }

        private async ValueTask RegisterListNo()
        {
            var container = new MstContainer();
            container.ListNo = _inputListNo;

            foreach (var selectedContainer in _selectedRowsOfAllBlContainers)
            {
                container.ContainerInfoId = selectedContainer.ContainerInfoId;
                await MstContainerCommandService.SaveContainerGroupListNoAsync(container);
            }

            await LoadTableDataAsync();
            _selectedRowsOfAllBlContainers = _allblContainers.Where(x => x.ListNo == _inputListNo).ToHashSet();

            await OrderAndScrollPostion();
            _showsSavedMessageModal = true;
        }

        private async ValueTask RemoveListNo()
        {
            var container = new MstContainer();
            container.ListNo = "";
            List<int> containerInfoIdList = new List<int>();

            foreach (var selectedContainer in _selectedRowsOfAllBlContainers)
            {
                container.ContainerInfoId = selectedContainer.ContainerInfoId;
                containerInfoIdList.Add(selectedContainer.ContainerInfoId);
                await MstContainerCommandService.SaveContainerGroupListNoAsync(container);
            }

            await CreateDisplayDataAsync();
            _inputListNo = "";
            _selectedListNoItem = "";
            _showsRemovedListNoMessageModal = true;
        }

        private void CloseRemovedListNoMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _showsRemovedListNoMessageModal = false;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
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
                    _blNo = "";
                    _inputContainerNo = "";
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

        private async Task NaccsCodeSelectBox_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await OpenNaccsModal();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task OpenNaccsModal()
        {
            _errorMessages.Clear();
            if (string.IsNullOrWhiteSpace(_naccsCodeValue))
            {
                _errorMessages.Add("「NACCS」が選択されていません。");
                _showsErrorMessageModal = true;
                return;
            }

            switch (_naccsCodeValue)
            {
                case "CCX":
                    OpenCcxModal();
                    break;

                case "CYA":
                    OpenCyaModal();
                    break;

                case "CYB":
                    await OpenCybModal();
                    break;

                case "CYD":
                    OpenCydModal();
                    break;

                case "CYO":
                    OpenCyoModal();
                    break;

                case "FTR":
                    await OpenFtrModal();
                    break;

                case "DCA":
                    OpenDcaModal();
                    break;

                case "DCL01":
                    OpenDcl01Modal();
                    break;

                case "DCL02":
                    OpenDcl02Modal();
                    break;

                case "IMI":
                    OpenImiModal();
                    break;

                case "PKK":
                    await OpenPkkModal();
                    break;

                case "PKI":
                    OpenPkiModal();
                    break;

                case "SAI":
                    OpenSaiModal();
                    break;

            }
        }

        private void OpenSaiModal()
        {
            ValidateBlContainerForSai();

            if (_errorMessages.Any())
            {
                _showsErrorMessageModal = true;
                return;
            }

            _containerInfoIdListData.Clear();
            _errorMessages.Clear();
            _containerInfoIdList = _selectedBlcontainers.Select(x => x.ContainerInfoId).ToList();
            _containerInfoIdListData.Add(new ContainerInfoIdListData(_selectedBlList.First().BlId, _containerInfoIdList));

            _showsSaiScreenModal = true;
        }

        private void ValidateBlContainerForSai()
        {
            _errorMessages.Clear();

            if (_selectedBlList.Count < 1)
            {
                _errorMessages.Add(ErrorMessage._blSelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }
            else if (_selectedBlList.Count > 1)
            {
                _errorMessages.Add("選択できる[B/L]は 1 件です。");
                _showsErrorMessageModal = true;
                return;
            }

            if (_selectedBlcontainers.Count > 200)
            {
                _errorMessages.Add("対象コンテナ数が「200件」を超えています。");
                _showsErrorMessageModal = true;
                return;
            }
        }

        private void OpenDcaModal()
        {
            if (PortScheduleId == 0)
            {
                _errorMessages.Add(ErrorMessage._portScheduleSelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }

            _isBlScreen = true;
            _showsDcaScreenModel = true;
        }

        private void OpenCcxModal()
        {
            if (!_selectedRowsOfAllBlContainers.Any())
            {
                _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }

            if (_selectedRowsOfAllBlContainers.Count > 1)
            {
                _errorMessages.Add(ErrorMessage._singleContainerSelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }

            _showsCcxScreenModal = true;
        }

        private async Task OpenPkkModal()
        {
            _errorMessages.Clear();
            BlContainerInfoList.Clear();

            List<ContainerDataForGridView> _containerList = new List<ContainerDataForGridView>();

            if (_selectedListType == SelectedListType.BL_List)
            {
                ValidateBlForPkk();

                _containerList = _selectedBlcontainers;
                foreach (var containerInfo in _selectedBlcontainers)
                {
                    BlContainerInfoList.Add(new BlContainerInfo(containerInfo));
                }
            }
            else
            {
                ValidateContainerForPkk();

                _containerList = _selectedRowsOfAllBlContainers.ToList();
                foreach (var blContainerInfo in _selectedRowsOfAllBlContainers)
                {
                    BlContainerInfoList.Add(new BlContainerInfo(blContainerInfo));
                }
            }

            if (_errorMessages.Any())
            {
                _showsErrorMessageModal = true;
                return;
            }

            //コンテナ情報テーブルに送受信状況を更新するリスト。
            List<int> containerInfoIdList = _containerList.Select(c => c.ContainerInfoId).ToList();
            _pkkParamMstContainerList = await MstContainerQueryService.FetchByContainerInfoIdListAndOperatorCdAsync(containerInfoIdList, _operatorCd);

            _showsPkkScreenModal = true;
        }

        private void ValidateContainerForPkk()
        {
            if (!_selectedRowsOfAllBlContainers.Any())
            {
                _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }

            if (_selectedRowsOfAllBlContainers.Count() > 100)
            {
                _errorMessages.Add(ErrorMessage._containerSelection100MaximunRequiredCount);
                _showsErrorMessageModal = true;
                return;
            }
        }

        private void ValidateBlForPkk()
        {
            _errorMessages.Clear();

            if (_selectedBlList.Count > 1)
            {
                _errorMessages.Add("1BLを超えています。");
                return;
            }
        }

        private void OpenDcl01Modal()
        {
            _errorMessages.Clear();

            ValidateBlContainerForDcl01();

            if (_errorMessages.Any())
            {
                _showsErrorMessageModal = true;
                return;
            }

            _showsDcl01ScreenModel = true;
        }

        private void ValidateBlContainerForDcl01()
        {
            _errorMessages.Clear();
            _containerInfoDataList.Clear();

            if (!_selectedRowsOfAllBlContainers.Any())
            {
                _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                return;
            }

            if (_selectedRowsOfAllBlContainers.Count > 1500)
            {
                _errorMessages.Add(ErrorMessage._multipleContainerSelectionRequired);
                return;
            }

            foreach (var blContainer in _selectedRowsOfAllBlContainers)
            {
                _containerInfoDataList.Add(new ContainerInfoData(blContainer));
            }
        }

        private void OpenDcl02Modal()
        {
            ValidateBlContainerForDcl02();

            if (_errorMessages.Any())
            {
                _showsErrorMessageModal = true;
                return;
            }

            _showsDcl02ScreenModal = true;
        }

        private void ValidateBlContainerForDcl02()
        {
            _errorMessages.Clear();

            if (!_selectedRowsOfAllBlContainers.Any())
            {
                _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                return;
            }

            if (_selectedRowsOfAllBlContainers.Count > 1)
            {
                _errorMessages.Add(ErrorMessage._singleContainerSelectionRequired);
                return;
            }
        }

        private void OpenCydModal()
        {
            ValidateBlContainerForCyd();

            if (_errorMessages.Any())
            {
                _showsErrorMessageModal = true;
                return;
            }
            _containerInfoIdListData.Clear();
            _errorMessages.Clear();
            _containerInfoIdList = _selectedBlcontainers.Select(x => x.ContainerInfoId).ToList();
            _containerInfoIdListData.Add(new ContainerInfoIdListData(_selectedBlList.First().BlId, _containerInfoIdList));

            _showsCydScreenModal = true;
        }

        private void OpenCyaModal()
        {
            ValidateBlContainer();

            if (_errorMessages.Any())
            {
                _showsErrorMessageModal = true;
                return;
            }

            _showsCyaScreenModal = true;
        }

        private async ValueTask OpenCybModal()
        {
            ValidateBlContainerForCyb();

            if (_errorMessages.Any())
            {
                _showsErrorMessageModal = true;
                return;
            }

            _selectedDataForCyb = new CybContainerData();
            var containerInfo = new ContainerDataForGridView();

            if (_selectedListType == SelectedListType.Container_List)
                containerInfo = _selectedRowsOfAllBlContainers.FirstOrDefault();
            else
                containerInfo = _selectedRowsOfSelectedBlContainers.FirstOrDefault();

            _blIdList.Clear();
            var blListForContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(containerInfo.ContainerInfoId);
            _blIdList.AddRange(blListForContainer.Bls.Select(bl => bl.BlId));

            _selectedDataForCyb.ContainerInfoId = containerInfo.ContainerInfoId;
            _selectedDataForCyb.ContainerNo = containerInfo.ContainerNo;
            _selectedDataForCyb.ContainerSize = containerInfo.ContainerSize;
            _selectedDataForCyb.ContainerType = containerInfo.ContainerType;
            _selectedDataForCyb.ContainerHeight = containerInfo.ContainerHeight;
            _selectedDataForCyb.Seal1 = containerInfo.Seal1;
            _selectedDataForCyb.Seal2 = containerInfo.Seal2;
            _selectedDataForCyb.Seal3 = containerInfo.Seal3;
            _selectedDataForCyb.Seal4 = containerInfo.Seal4;
            _selectedDataForCyb.Seal5 = containerInfo.Seal5;
            _selectedDataForCyb.Seal6 = containerInfo.Seal6;
            _selectedDataForCyb.bls = _blIdList;

            _showsCybScreenModal = true;
        }

        private void OpenCyoModal()
        {
            ValidateBlContainer();

            if (_errorMessages.Any())
            {
                _showsErrorMessageModal = true;
                return;
            }

            _showsCyoScreenModal = true;
        }

        private void ValidateBlContainer()
        {
            _errorMessages.Clear();

            if (!_selectedRowsOfAllBlContainers.Any())
            {
                _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                return;
            }

            if (_selectedRowsOfAllBlContainers.Count > 1)
            {
                _errorMessages.Add(ErrorMessage._singleContainerSelectionRequired);
                return;
            }
        }

        private void ValidateBlContainerForCyd()
        {
            _errorMessages.Clear();

            if (_selectedBlList.Count < 1)
            {
                _errorMessages.Add(ErrorMessage._blSelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }
            else if (_selectedBlList.Count > 1)
            {
                _errorMessages.Add("選択できる[B/L]は 1 件です。");
                _showsErrorMessageModal = true;
                return;
            }

            if (_selectedBlcontainers.Count > 200)
            {
                _errorMessages.Add("対象コンテナ数が「200件」を超えています。");
                _showsErrorMessageModal = true;
                return;
            }
        }

        private void ValidateBlContainerForCyb()
        {
            _errorMessages.Clear();

            if (_selectedListType == SelectedListType.Container_List)
            {
                if (!_selectedRowsOfAllBlContainers.Any())
                {
                    _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    return;
                }

                if (_selectedRowsOfAllBlContainers.DistinctBy(x => x.ContainerInfoId).Count() > 1)
                {
                    _errorMessages.Add(ErrorMessage._singleContainerSelectionRequired);
                    return;
                }
            }
        }

        private async Task OpenFtrModal()
        {
            _ftrParamDataList.Clear();

            //業務コードのプルダウンリストから”FTR”選択にて起動する。
            _ftrParamDataList = new List<FtrParamClass>();
            List<ContainerDataForGridView> _containerList = new List<ContainerDataForGridView>();

            var errorMsg = "";

            if (_selectedListType == SelectedListType.BL_List)
            {
                //■B / Lリスト画面－BLリストから起動の場合
                _processType = "C";//Ｂ／Ｌ番号単位 ※本コードは今後利用することになるため、、一旦「B」⇒「C」に変更
                _containerList = _selectedBlcontainers;
                errorMsg = "選択されたB/Lにコンテナがありません。";
            }
            else
            {
                //■B / Lリスト画面－コンテナリストから起動の場合
                _processType = "C";//コンテナ番号単位
                _containerList = _selectedRowsOfAllBlContainers.ToList();
                errorMsg = "コンテナリストにコンテナが選択されていません。";
            }

            //対象コンテナがない場合、エラー表示
            if (!_containerList.Any())
            {
                _errorMessages.Add(errorMsg);
                _showsErrorMessageModal = true;
                return;
            }

            //対象コンテナ数が最大200本を超えた場合、エラー表示
            if (_containerList.Count > 200)
            {
                _errorMessages.Add("対象コンテナ数が「200件」を超えています。");
                _showsErrorMessageModal = true;
                return;
            }

            //コンテナ情報テーブルに送受信状況を更新するリスト。
            List<int> containerInfoIdList = _containerList.Select(c => c.ContainerInfoId).ToList();
            _ftrParamMstContainerList = await MstContainerQueryService.FetchByContainerInfoIdListAndOperatorCdAsync(containerInfoIdList, _operatorCd);

            //Ｂ／Ｌ情報テーブル送受信状況を更新するＢ／Ｌリスト。
            List<int> blIdList = _containerList.Distinct().Select(c => c.BlId).ToList();
            _ftrParamMstBlList = await MstBlQueryService.FetchByBlIdListAndOperatorCdAsync(blIdList, _operatorCd);

            //コンテナ番号 と フリータイム日付のデータ取得
            _ftrParamDataList = _containerList.ConvertAll(x =>
                new FtrParamClass { ContainerNo = x.ContainerNo.Length > 12 ? x.ContainerNo.Substring(0, 12) : x.ContainerNo, FreetimeTo = x.FreetimeTo });

            //「FTR フリータイム情報登録」ダイアログを開く。
            _showsFtrScreenModal = true;
        }

        private void OpenImiModal()
        {
            if (PortScheduleId == 0)
            {
                _errorMessages.Add(ErrorMessage._portScheduleSelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }

            if (_selectedBlList.Any())
                _blId = _selectedBlList.FirstOrDefault().BlId;

            _showsImiScreenModal = true;
        }

        private void OpenPkiModal()
        {
            _pkiParamDataList.Clear();

            _pkiParamDataList = new List<PkiParamClass>();

            BlContainerInfoList.Clear();

            if (_selectedListType == SelectedListType.BL_List)
            {
                ValidateBlForPki();

                foreach (var bl in _selectedBlcontainers)
                {
                    _pkiParamDataList.Add(new PkiParamClass(bl));
                }

                BlContainerInfoList.AddRange(_selectedBlcontainers.Select(c => new BlContainerInfo(c)));
            }
            else
            {
                ValidateContainerForPki();

                foreach (var blContainer in _selectedRowsOfAllBlContainers)
                {
                    _pkiParamDataList.Add(new PkiParamClass(blContainer));
                }

                BlContainerInfoList.AddRange(_selectedRowsOfAllBlContainers.Select(c => new BlContainerInfo(c)));
            }

            if (_errorMessages.Any())
            {
                _showsErrorMessageModal = true;
                return;
            }
            _showsPkiScreenModal = true;
        }

        private void ValidateBlForPki()
        {
            if (!_selectedBlList.Any())
            {
                _errorMessages.Add(ErrorMessage._shippingCompanySelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }
        }

        private void ValidateContainerForPki()
        {
            if (!_selectedRowsOfAllBlContainers.Any())
            {
                _errorMessages.Add(ErrorMessage._shippingCompanySelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }

            _blContainerList = _selectedRowsOfAllBlContainers.DistinctBy(x => x.ShippingCd).ToList();

            if (_blContainerList.Count > 20)
            {
                _errorMessages.Add(ErrorMessage._blSelectionOverMaximunRequiredCount);
                _showsErrorMessageModal = true;
                return;
            }

            foreach (var blContainer in _blContainerList)
            {
                _pkiParamDataList.Add(new PkiParamClass(blContainer));
            }

            _showsPkiScreenModal = true;
        }

        private void CancelButtonCallBack()
        {
            _showsCcxScreenModal = false;
            _showsCyaScreenModal = false;
            _showsCydScreenModal = false;
            _showsCyoScreenModal = false;
            _showsFtrScreenModal = false;
            _showsDcaScreenModel = false;
            _showsImiScreenModal = false;
            _showsDcl01ScreenModel = false;
            _showsDcl02ScreenModal = false;
            _showsPkkScreenModal = false;
            _showsPkiScreenModal = false;
            _showsSaiScreenModal = false;
            _showsCybScreenModal = false;
        }

        private async Task CloseInspectionRegisterModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseInspectionRegisterModalButton_OnClickAsync));
            try
            {
                _showsNavigateInspectionRegisterModal = false;
                await CreateDisplayDataAsync();

                if (_selectedListType == SelectedListType.BL_List)
                {
                    if (_blId != 0)
                        _selectedBlList = _blDataList.Where(x => x.BlId == _blId).ToHashSet();

                    await CreateContainerListAsync();

                    if (_containerInfoId != 0)
                        _selectedRowsOfSelectedBlContainers = _selectedBlcontainers.Where(x => x.ContainerInfoId == _containerInfoId).ToHashSet();

                    await InvokeAsync(StateHasChanged);
                    await Task.Run(async () =>
                    {
                        await ScrollPositioner.ScrollToBlRow(_selectedBlList?.FirstOrDefault()?.BlNo);
                        await ScrollPositioner.ScrollToContainerRow(_selectedRowsOfSelectedBlContainers?.FirstOrDefault()?.ContainerNo);
                    });
                }
                else
                {
                    if (_containerInfoId != 0 && _blId != 0)
                        _selectedRowsOfAllBlContainers = _allblContainers.Where(x => x.ContainerInfoId == _containerInfoId && x.BlId == _blId).ToHashSet();

                    await InvokeAsync(StateHasChanged);
                    await Task.Run(async () =>
                    {
                        await ScrollPositioner.ScrollToBlRow(_selectedRowsOfAllBlContainers?.FirstOrDefault().BlNo);
                    });
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseInspectionRegisterModalButton_OnClickAsync));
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

        private async ValueTask SelectedContainer()
        {
            var storageDataList = await sessionStorage.GetAsync<List<string>>("SelectedContainerList");
            var selectedContainerList = storageDataList.Value != null ? storageDataList.Value : new();

            if (!selectedContainerList.Any())
                _selectedRowsOfAllBlContainers.Add(_allblContainers?.FirstOrDefault());
            else
                _selectedRowsOfAllBlContainers = _allblContainers.Where(x => selectedContainerList.Contains(x.ContainerNo)).ToHashSet();

            await InvokeAsync(StateHasChanged);
        }

        private string SetVesselCodeColor()
        {
            if (String.IsNullOrWhiteSpace(_portSchedule.VesselCd))
                return $"background-color:{_vesselCdBackColor};";

            var vesselColor = _msmVessels.GetSelectedVesselColor(_portSchedule.VesselCd);
            return vesselColor;
        }

        private string SetImpVoyageNoColor()
        {
            if (String.IsNullOrWhiteSpace(_portSchedule.ExpVoyageNo))
                return $"background-color:{_impVoyageBackColor};";

            var impVoyageColor = _impVoyages.CreateBackColorAndTextColorForImportVoyHtmlStyle(_portSchedule.ImpVoyageNo);
            return impVoyageColor;
        }

        private string SetExpVoyageNoColor()
        {
            var expVoyageColor = _expVoyages.CreateBackColorAndTextColorForExportVoyHtmlStyle(_portSchedule.ExpVoyageNo);
            return expVoyageColor;
        }

        private async Task ContainerNoEnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                ShowContainerNoLoadingIcon();
                _isSearchBtnDisabled = true;

                _inputBlNo = "";
                _inputListNo = "";
                _selectedListNoItem = "";

                ResetInputItem();

                if (string.IsNullOrWhiteSpace(_inputContainerNo))
                {
                    _containerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._containerNoInputRequired);
                    OpenErrorMessageModal();
                    return;
                }

                await DataPrepareForContainerNoSearch();
                await ScrollToPosition();
            }
            catch (DataNotFoundException ex)
            {
                ClearDataForDisplay();
                _errorMessages.Add(ErrorMessage._searchContainerNotFound);
                _showsErrorMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                _isSearchBtnDisabled = false;
                HideContainerNoLoadingIcon();
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask DataPrepareForContainerNoSearch()
        {
            _inputContainerNo = _inputContainerNo?.Trim().ToString();

            if (_selectedListType == SelectedListType.BL_List)
            {
                if (_blDataList.Any())
                {
                    _selectedRowsOfSelectedBlContainers.Clear();
                    _selectedBlList.Clear();

                    var blContianer = _selectedBlcontainers.Where(b => b.ContainerNo.EndsWith(_inputContainerNo)).FirstOrDefault();
                    var targetBl = _blDataList.Where(b => b.BlNo == blContianer?.BlNo).FirstOrDefault();

                    if (blContianer is null || targetBl is null)
                    {
                        await FindDataAsync();
                    }
                    else
                    {
                        _selectedRowsOfSelectedBlContainers.Add(blContianer);
                        _selectedBlList.Add(targetBl);


                    }
                }
                else
                {
                    await FindDataAsync();
                }
            }
            else
            {
                if (_allblContainers.Any())
                {
                    _selectedRowsOfAllBlContainers.Clear();

                    var contianerList = _allblContainers.Where(b => b.ContainerNo.EndsWith(_inputContainerNo)).ToHashSet();

                    if (!contianerList.Any())
                    {
                        await FindDataAsync();
                    }
                    else
                    {
                        _selectedRowsOfAllBlContainers = contianerList;

                        await ScrollToPosition();
                    }
                }
                else
                {
                    await FindDataAsync();
                }
            }
        }

        private async Task ListNoEnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                _isSearchBtnDisabled = true;

                _inputBlNo = "";
                _inputContainerNo = "";

                Validate();

                if (_errorMessages.Any())
                {
                    OpenErrorMessageModal();
                    return;
                }

                await LoadDataByListNoAsync();
            }
            catch (DataNotFoundException ex)
            {
                ClearDataForDisplay();
                _errorMessages.Add(ErrorMessage._searchContainerNotFound);
                _showsErrorMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                _isSearchBtnDisabled = false;
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private string AddErrorMessage(string value)
        {
            return string.Format("過去3ヶ月の本船スケジュールを対象に検索した結果、{1}入力された {0}は見つかりませんでした。{1}更に遡って検索する場合は、 本船管理画面 から指定してください。", value, "<br />");
        }

        private async Task BtnRemarkReading_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _containerInformationList.Clear();
                _fileName = "";
                _showsRemarkReadingModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ReadExcel_Remark_OnChangeAsync(InputFileChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _containerInformationList = new();
                _SelectedContainerInformationList = new();
                _errorMessages.Clear();

                await ReadExcelForRemarkAsync(e.File);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask ReadExcelForRemarkAsync(IBrowserFile file)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var containerInformationList = await _excelReader.ReadAllRemark(file);

                var fileName = file.Name;
                _fileName = fileName;

                var blContainerNos = _allblContainers.Select(b => b.ContainerNo).ToList();

                if (!containerInformationList.Any())
                {
                    _errorMessages.Add("コンテナ情報が設定されていません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                foreach (var container in containerInformationList)
                {
                    if (!(blContainerNos.Contains(container.ContainerNo)))
                    {
                        _errorMessages.Add("コンテナ番号が一致しません。");
                        _showsErrorMessageModal = true;
                        return;
                    }
                }

                foreach (var item in containerInformationList)
                {
                    await ProcessContainerItemAsync(item);
                }
            }
            catch (FileFormatException ex)
            {
                _errorMessages.Add(ex.Message);
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            catch (InvalidDataException ex)
            {
                _errorMessages.Add(ex.Message);
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ProcessContainerItemAsync(ContainerInformation item)
        {
            var containerInformation = new ContainerInformation();
            var remarks = item.Remarks;

            if (!string.IsNullOrWhiteSpace(remarks))
            {
                var mstContainer = await MstContainerQueryService.FetchImportContainerByContainerNoAndOperatorCdAsync(item.ContainerNo, _operatorCd);

                var existingContainer = _containerInformationList.FirstOrDefault(ci => ci.ContainerNo == item.ContainerNo);

                if (existingContainer != null)
                {
                    existingContainer.Remarks = remarks;
                    return;
                }
            }

            containerInformation.ContainerNo = item.ContainerNo;
            containerInformation.Remarks = remarks;

            _containerInformationList.Add(containerInformation);
        }

        private async void ContainerListItem_RowClickAsync(DataGridRowClickEventArgs<ContainerInformation> selectedRow)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ContainerInformation previousItem = _SelectedContainerInformationList.FirstOrDefault();
                if (previousItem is not null && selectedRow.Item.Equals(previousItem))
                {
                    _SelectedContainerInformationList = new();
                }
                else
                {
                    _SelectedContainerInformationList.Clear();
                    _SelectedContainerInformationList.Add(selectedRow.Item);
                }
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        public async Task BtnSaveRemarks_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SaveRemarksAsync();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    Logger.WriteMethodFinished(_userName);
                    return;
                }

                _showsRemarkReadingModal = false;
                _showsSavedMessageModal = true;
                await ReloadForChangedBl(_selectedBlList.First().BlId);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SaveRemarksAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                foreach (var containerInfo in _containerInformationList)
                {
                    var containerNo = containerInfo.ContainerNo;
                    var container = await MstContainerQueryService.FetchImportContainerByContainerNoAndOperatorCdAsync(containerNo, _operatorCd);

                    var updatedContainer = new MstContainer
                    {
                        ContainerInfoId = container?.ContainerInfoId ?? 0,
                        Remarks = containerInfo.Remarks,
                        LastUpdatedByCd = _userName
                    };

                    await MstContainerCommandService.RemarksSaveAsync(updatedContainer);
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private string GetSelectedContainerInfoListRowStyle(ContainerInformation containerInformation, int rowIndex)
        {
            return _SelectedContainerInformationList.Contains(containerInformation) ? ListStyle.Row.Selected : "";
        }

        private async Task BtnBLCountReport_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                _isSearchBtnDisabled = true;

                if (!ValidateSelectedPortSchedule())
                {
                    OpenErrorMessageModal();
                    return;
                }

                if (!_allblContainers.Any())
                {
                    _errorMessages.Add(ErrorMessage._vesselCdAndImpVoyageNoSelectionRequired);
                    OpenErrorMessageModal();
                    return;
                }

                await DownloadBlCountReportAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                _isSearchBtnDisabled = false;
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask DownloadBlCountReportAsync()
        {
            _bLCountReportList.Clear();
            _bLCountReportForSpecialContainerList.Clear();

            await CreateBlCountReportAsync();
            await DownloadBlCountReportFileAsync();
        }

        private async ValueTask CreateBlCountReportAsync()
        {
            await DataPrepareForPage1();
            await DataPrepareForPage2();
        }

        private async ValueTask DataPrepareForPage1()
        {
            var list1 = new List<ContainerDataForGridView>();
            var targetContainerList = _allblContainers
                .OrderBy(x => x.Pol)
                .DistinctBy(x => x.Pol).ToList();

            foreach (var pol in targetContainerList)
            {
                _bLCountReportForShippingCdList = new List<BlCountReportForShippingCd>();

                var polData = pol.Pol;

                var targetShippingCdList = _allblContainers
                    .Where(x => x.Pol == polData)
                    .OrderBy(x => x.ShippingCd)
                    .DistinctBy(x => x.ShippingCd)
                    .ToList();

                foreach (var shippingLine in targetShippingCdList)
                {
                    var blCountReportForFull = new List<BlCountReportForContainer>();
                    var blCountReportForEmpty = new List<BlCountReportForContainer>();
                    var shippingCd = shippingLine.ShippingCd;
                    var containerDataListForFull = new List<ContainerDataForGridView>();
                    var containerDataListForEmpty = new List<ContainerDataForGridView>();

                    if (string.IsNullOrWhiteSpace(polData))
                    {
                        containerDataListForFull = _allblContainers
                            .Where(x =>
                                x.Pol == null
                                && x.FreightformCd == "F"
                                && x.ShippingCd == shippingCd)
                            .DistinctBy(x => x.ContainerNo)
                            .ToList();

                        containerDataListForEmpty = _allblContainers
                            .Where(x =>
                                x.Pol == null
                                && x.FreightformCd == "E"
                                && x.ShippingCd == shippingCd)
                            .DistinctBy(x => x.ContainerNo)
                            .ToList();
                    }
                    else
                    {
                        containerDataListForFull = _allblContainers
                            .Where(x =>
                                x.Pol == pol.Pol
                                && x.FreightformCd == "F"
                                && x.ShippingCd == shippingCd)
                            .DistinctBy(x => x.ContainerNo)
                            .ToList();

                        containerDataListForEmpty = _allblContainers
                            .Where(x =>
                                x.Pol == pol.Pol
                                && x.FreightformCd == "E"
                                && x.ShippingCd == shippingCd)
                            .DistinctBy(x => x.ContainerNo)
                            .ToList();
                    }

                    var grossWeightForFull = containerDataListForFull.Sum(x => x.GrossWeight);
                    blCountReportForFull.Add(new BlCountReportForContainer(containerDataListForFull, "F", grossWeightForFull));

                    var grossWeightForEmpty = containerDataListForEmpty.Sum(x => x.GrossWeight);
                    blCountReportForEmpty.Add(new BlCountReportForContainer(containerDataListForEmpty, "E", grossWeightForEmpty));

                    if (string.IsNullOrEmpty(polData)) polData = " ";
                    _bLCountReportForShippingCdList.Add(new BlCountReportForShippingCd(polData, shippingCd, blCountReportForFull, blCountReportForEmpty));
                }

                var containerDataListForFullTotal = new List<ContainerDataForGridView>();
                var containerDataListForEmptyTotal = new List<ContainerDataForGridView>();

                if (string.IsNullOrWhiteSpace(polData))
                {
                    containerDataListForFullTotal = _allblContainers
                        .Where(x =>
                            x.Pol == null
                            && x.FreightformCd == "F")
                        .DistinctBy(x => x.ContainerNo)
                        .ToList();

                    containerDataListForEmptyTotal = _allblContainers
                        .Where(x =>
                            x.Pol == null
                            && x.FreightformCd == "E")
                        .DistinctBy(x => x.ContainerNo)
                        .ToList();
                }
                else
                {
                    containerDataListForFullTotal = _allblContainers
                        .Where(x =>
                            x.Pol == polData
                            && x.FreightformCd == "F")
                        .DistinctBy(x => x.ContainerNo)
                        .ToList();

                    containerDataListForEmptyTotal = _allblContainers
                        .Where(x =>
                            x.Pol == polData
                            && x.FreightformCd == "E")
                        .DistinctBy(x => x.ContainerNo)
                        .ToList();
                }

                var grossWeightForFullTotal = containerDataListForFullTotal.Sum(x => x.GrossWeight);
                var grossWeightForEmptyTotal = containerDataListForEmptyTotal.Sum(x => x.GrossWeight);
                var blCountReportForFullTotal = new List<BlCountReportForContainer>();
                var blCountReportForEmptyTotal = new List<BlCountReportForContainer>();
                blCountReportForFullTotal.Add(new BlCountReportForContainer(containerDataListForFullTotal, "F", grossWeightForFullTotal));
                blCountReportForEmptyTotal.Add(new BlCountReportForContainer(containerDataListForEmptyTotal, "E", grossWeightForEmptyTotal));

                _bLCountReportForShippingCdList.Add(new BlCountReportForShippingCd(polData, "合計", blCountReportForFullTotal, blCountReportForEmptyTotal));
                _bLCountReportList.Add(new BLCountReport(polData, _bLCountReportForShippingCdList));
            }

            var targetAllShippingCdList = _allblContainers
                 .OrderBy(x => x.ShippingCd)
                 .DistinctBy(x => x.ShippingCd).ToList();

            var bookingCountReportForAllShippingCdList = new List<BlCountReportForShippingCd>();

            foreach (var shippingLine in targetAllShippingCdList)
            {
                var blCountReportForFull = new List<BlCountReportForContainer>();
                var blCountReportForEmpty = new List<BlCountReportForContainer>();
                var shippingCd = shippingLine.ShippingCd;
                var containerDataListForFull = new List<ContainerDataForGridView>();
                var containerDataListForEmpty = new List<ContainerDataForGridView>();

                containerDataListForFull = _allblContainers
                    .Where(x =>
                        x.FreightformCd == "F"
                        && x.ShippingCd == shippingCd)
                    .DistinctBy(x => x.ContainerNo).ToList();

                containerDataListForEmpty = _allblContainers
                    .Where(x =>
                        x.FreightformCd == "E"
                        && x.ShippingCd == shippingCd)
                    .DistinctBy(x => x.ContainerNo).ToList();

                var grossWeightForFull = containerDataListForFull.Sum(x => x.GrossWeight);
                blCountReportForFull.Add(new BlCountReportForContainer(containerDataListForFull, "F", grossWeightForFull));

                var grossWeightForEmpty = containerDataListForEmpty.Sum(x => x.GrossWeight);
                blCountReportForEmpty.Add(new BlCountReportForContainer(containerDataListForEmpty, "E", grossWeightForEmpty));

                bookingCountReportForAllShippingCdList.Add(new BlCountReportForShippingCd("合計", shippingCd, blCountReportForFull, blCountReportForEmpty));
            }

            var containerDataListForAllFullTotal = new List<ContainerDataForGridView>();
            var containerDataListForAllEmptyTotal = new List<ContainerDataForGridView>();
            decimal? grossWeightForAllFullTotal;
            decimal? grossWeightForAllEmptyTotal;

            containerDataListForAllFullTotal = _allblContainers
                .Where(x => x.FreightformCd == "F")
                .DistinctBy(x => x.ContainerNo).ToList();
            grossWeightForAllFullTotal = containerDataListForAllFullTotal.Sum(x => x.GrossWeight);

            containerDataListForAllEmptyTotal = _allblContainers
                .Where(x => x.FreightformCd == "E")
                .DistinctBy(x => x.ContainerNo).ToList();
            grossWeightForAllEmptyTotal = containerDataListForAllEmptyTotal.Sum(x => x.GrossWeight);


            var bookingCountReportForAllFullTotal = new List<BlCountReportForContainer>();
            var bookingCountReportForAllEmptyTotal = new List<BlCountReportForContainer>();
            bookingCountReportForAllFullTotal.Add(new BlCountReportForContainer(containerDataListForAllFullTotal, "F", grossWeightForAllFullTotal));
            bookingCountReportForAllEmptyTotal.Add(new BlCountReportForContainer(containerDataListForAllEmptyTotal, "E", grossWeightForAllEmptyTotal));

            bookingCountReportForAllShippingCdList.Add(new BlCountReportForShippingCd("合計", "合計", bookingCountReportForAllFullTotal, bookingCountReportForAllEmptyTotal));
            _bLCountReportList.Add(new BLCountReport("合計", bookingCountReportForAllShippingCdList));

        }

        private async ValueTask DataPrepareForPage2()
        {
            var specialContainerList = new List<BLCountReportForSpecialContainer>();

            var targetContainerList = _allblContainers
                .Where(x => x.DangerFlg.GetValueOrDefault()
                    || ((x.ContainerType == "RF" || x.ContainerType == "RQ") && x.AsDryFlg.GetValueOrDefault() == 0)
                    || (x.OverSizeFlg.GetValueOrDefault() == 1)
                    || (x.ContainerType == "TK" || x.ContainerType == "TH"))
                .ToList();

            foreach (var container in targetContainerList)
            {
                _bLCountReportForSpecialContainer = new BLCountReportForSpecialContainer(container);

                specialContainerList.Add(_bLCountReportForSpecialContainer);
            }

            foreach (var item in _specialContainerListItem)
            {
                _bLCountReportForSpecialContainerList.AddRange(specialContainerList.Where(x => x.SPL == item));
            }
        }

        private async ValueTask DownloadBlCountReportFileAsync()
        {
            var exportStream = await _excelWriter.ExcelWriter(_bLCountReportList, _bLCountReportForSpecialContainerList, _vesselCd, _vesselName, _selectedImpVoyageNo);
            using var fileStream = new StreamWriter(exportStream, Encoding.UTF8);

            fileStream.Flush();
            exportStream.Position = 0;
            var fileName = $"陸揚サマリー({_vesselCd}_{_selectedImpVoyageNo}).xlsx";
            await FileDownloader.DownloadAsync(exportStream, fileName);
        }

        private async Task TriggerBlColoumnsPanelBtn_OnClickAsync()
        {
            if (_blsDataForReordering != null)
                _blsDataForReordering.ShowColumnsPanel();
        }

        private async Task TriggerBlContainerColoumnsPanelBtn_OnClickAsync()
        {
            if (_blContinersDataForReordering != null)
                _blContinersDataForReordering.ShowColumnsPanel();
        }

        private async Task TriggerContainerColoumnsPanelBtn_OnClickAsync()
        {
            if (_containersDataForReordering != null)
                _containersDataForReordering.ShowColumnsPanel();
        }

        private string? FormatLocationForDisplay(string containerSize, string location)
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

        private async Task NavigateDownloadMstBlListButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (!ValidateSelectedPortSchedule())
                {
                    OpenErrorMessageModal();
                    return;
                }
                if (_blsDataForReordering == null)
                    return;

                await DownloadBlListCsvAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DownloadBlListCsvAsync()
        {
            var sortedFilteredData = _blsDataForReordering.FilteredItems.ToList();

            string fileName = $"BLリスト_{DateTime.Now:yyyyMMddHHmmss}.csv";

            await using var memoryStream = new MemoryStream();
            await using var fileStream = new StreamWriter(memoryStream, Encoding.UTF8);

            string columnHeaders = GetCsvHeaders(_blsDataForReordering);

            fileStream.WriteLine(columnHeaders);

            foreach (var row in sortedFilteredData.Select(GetCsvRow))
            {
                fileStream.WriteLine(row);
            }

            await fileStream.FlushAsync();
            memoryStream.Position = 0;

            await FileDownloader.DownloadAsync(memoryStream, fileName);
        }

        private string GetCsvHeaders<T>(MudDataGrid<T> dataGrid)
        {
            return string.Join(",", dataGrid.RenderedColumns
                .Where(col => !string.IsNullOrWhiteSpace(col.Title))
                .Select(col => col.Title));
        }

        private string GetCsvRow(BlDataForGridView bl)
        {
            var rowValues = _blsDataForReordering.RenderedColumns.Select(col =>
            {
                var fieldName = col.PropertyName;
                if (string.IsNullOrEmpty(fieldName)) return "";

                var propertyInfo = typeof(BlDataForGridView).GetProperty(fieldName);
                if (propertyInfo == null) return "";

                var value = propertyInfo.GetValue(bl)?.ToString() ?? "";

                return EscapeCsvValue(value);
            });

            return string.Join(",", rowValues);
        }

        private string EscapeCsvValue(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";

            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            {
                value = value.Replace("\"", "\"\"");
                return $"\"{value}\"";
            }

            return value;
        }

        private async Task NavigateDownloadContainerListButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (!ValidateSelectedPortSchedule())
                {
                    OpenErrorMessageModal();
                    return;
                }

                await DownloadContainersListAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DownloadContainersListAsync()
        {
            _csvContainerDataList.Clear();
            await CreateContainerDataListForCsvAsync();

            var sortedFilteredData = _containersDataForReordering.FilteredItems.ToList();

            string fileName = string.Format("BL_コンテナリスト_{0}.csv", DateTime.Now.ToString("yyyyMMddHHmmss"));

            await using var memoryStream = new MemoryStream();
            await using var fileStream = new StreamWriter(memoryStream, Encoding.UTF8);

            var columnHeaders = GetCsvHeaders(_containersDataForReordering);
            var vesselNmJpn = _bls?.FirstOrDefault()?.VesselNmJpn;
            var voyNm = _bls?.FirstOrDefault()?.VoyageNo;
            var eta = _portSchedule.Eta.ToString("yyyy/MM/dd HH:mm:ss");
            var operatorNm = _msmOperators.FindOperatorNmJpnByOperatorCd(_operatorCd);

            fileStream.WriteLine("輸入保税台帳");
            fileStream.WriteLine($"Vessel Name :{vesselNmJpn},Voy No. :{voyNm},Eta :{eta}, {operatorNm}");
            fileStream.WriteLine(columnHeaders);

            foreach (var row in sortedFilteredData.Select(GetCsvRowForContainerList))
            {
                fileStream.WriteLine(row);
            }

            await fileStream.FlushAsync();
            memoryStream.Position = 0;

            await FileDownloader.DownloadAsync(memoryStream, fileName);
        }

        private string GetCsvRowForContainerList(ContainerDataForGridView container)
        {
            var rowValues = _containersDataForReordering.RenderedColumns
                            .Skip(1)
                            .Select(col =>
                            {
                                var fieldName = col.PropertyName;
                                if (string.IsNullOrEmpty(fieldName)) return "";

                                var propertyInfo = typeof(ContainerDataForGridView).GetProperty(fieldName);
                                if (propertyInfo == null) return "";

                                var value = propertyInfo.GetValue(container)?.ToString() ?? "";

                                return EscapeCsvValue(value);
                            });

            return string.Join(",", rowValues);
        }

        private async ValueTask CreateContainerDataListForCsvAsync()
        {
            foreach (var containerDataForGridView in _allblContainers)
            {
                ContainerListForCsv containerData = new();

                containerData.ShippingCd = containerDataForGridView.ShippingCd ?? "";
                containerData.BlNo = containerDataForGridView.BlNo ?? "";
                containerData.ContainerNo = containerDataForGridView.ContainerNo ?? "";
                containerData.ContainerSize = containerDataForGridView.ContainerSize ?? "";
                containerData.ContainerType = containerDataForGridView.ContainerType ?? "";
                containerData.FreightformCd = containerDataForGridView.FreightformCd ?? "";
                containerData.ListNo = containerDataForGridView.ListNo ?? "";
                containerData.GrossWeight = containerDataForGridView.GrossWeight;
                containerData.Seal1 = containerDataForGridView.Seal1 ?? "";
                containerData.YardLocation = containerDataForGridView.YardLocation ?? "";
                containerData.EmplacementEntryDate = containerDataForGridView.EmplacementEntryDate ?? "";
                containerData.GateOutPlanDate = containerDataForGridView.GateOutPlanDate ?? "";
                containerData.DeliveryNo = containerDataForGridView.DeliveryNo ?? "";
                containerData.GateOutDate = containerDataForGridView.GateOutDate ?? "";
                containerData.PlaceOfArrivalNM = containerDataForGridView.PlaceOfArrivalNM ?? "";
                containerData.ReturnPreplace = containerDataForGridView.ReturnPreplace ?? "";
                containerData.ManagementFlg = containerDataForGridView.ManagementFlg?.ToString() ?? "";
                containerData.DangerFlg = containerDataForGridView.DangerFlg?.ToString() ?? "";
                containerData.RefFlg = containerDataForGridView.RefFlg?.ToString() ?? "";
                containerData.SetReeferTemp = containerDataForGridView.SetReeferTemp ?? "";
                containerData.CurrentReeferTemp = containerDataForGridView.CurrentReeferTemp ?? "";
                containerData.Ventilation = containerDataForGridView.Ventilation ?? "";

                _csvContainerDataList.Add(containerData);
            }
        }

        private async Task BtnMFRReading_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnMFRReading_OnClickAsync));

            try
            {
                _MFRReadingFileName = "";
                if (ValidateSearchSettings())
                {
                    _showsMFRReadingModel = true;
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(BtnMFRReading_OnClickAsync));
        }

        private async Task CancelButtonCallBackForEdiMfrMdeol()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                await Task.Run(() =>
                {
                    _showsMFRReadingModel = false;
                });

                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async Task NavigateReturnAddressButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _retrunPlaceCd = "";
                _returnPreplace = "";

                if (!_selectedRowsOfAllBlContainers.Any())
                {
                    _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    _showsErrorMessageModal = true;
                    return;
                }

                _selectedOption = _selectedListType == SelectedListType.BL_List ? 1 : 0;

                _showsReturnAddressModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ReturnPlaceCdSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _retrunPlaceCd = "";
                _returnPreplace = "";

                if (e?.Value?.ToString() is not string value) return;

                _retrunPlaceCd = value.ToUpperInvariant();
                _returnPreplace = _msmTerminalList.FindTerminalNmJpnByTerminalCd(_retrunPlaceCd);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private string GetReturnPlaceCdStyle()
        {
            var style = "width: 120px;";
            style += "margin-left: 20px;";
            return style;
        }

        private async Task RegisterButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                List<MstContainer> containerList = await GetContainerInfoIdList();

                if (containerList?.Any() == true)
                {
                    foreach (var container in containerList)
                    {
                        container.ReturnPlaceCd = _retrunPlaceCd;
                        container.ReturnPreplace = _returnPreplace;
                    }

                    await MstContainerCommandService.UpdateContainerAsync(containerList);

                    _showsReturnAddressModal = false;
                    _showsSavedMessageModal = true;
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask<List<MstContainer>> GetContainerInfoIdList()
        {
            var isBlList = _selectedListType == SelectedListType.BL_List;

            if (!isBlList)
            {
                var trimmedContainers = _selectedRowsOfAllBlContainers
                    .Select(x => x.ContainerNo.Trim())
                    .ToList();

                await sessionStorage.SetAsync("SelectedContainerList", trimmedContainers);
            }

            // Case for other options
            if (_selectedOption is not (0 or 1))
                return _importMstContainers.ToList();

            var sourceList = isBlList
                ? (_selectedOption is 0
                    ? _selectedRowsOfSelectedBlContainers.ToList()
                    : _selectedBlcontainers.ToList())
                : (_selectedOption is 0
                    ? _selectedRowsOfAllBlContainers.ToList()
                    : _selectedRowsOfAllBlContainers
                        .SelectMany(item => _allblContainers.Where(x => x.BlId == item.BlId))
                        .ToList());

            var containerInfoIdList = sourceList
                .Select(x => x.ContainerInfoId)
                .ToList();

            return await MstContainerQueryService.FetchByContainerInfoIdAsync(containerInfoIdList);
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

        private async ValueTask FindPortscheduleAndContainerData()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _isMfrReadingBtnDisabled = false;
                _portSchedule = _mstPortSchedules.FindByPortScheduleId(PortScheduleId);
                _selectedExpVoyageNo = _portSchedule.ExpVoyageNo;
                _selectedImpVoyageNo = _portSchedule.ImpVoyageNo;
                _operatorNmJpn = _msmOperators.FindOperatorNmJpnByOperatorCd(_portSchedule.OperatorCd);
                _route = _msmRoutes.FindMsmRouteByRouteCd(_portSchedule.RoutesCd);
                await CreateContainerTotalNumberAsync();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CheckBlData(int portScheduleId)
        {
            ClearDataForDisplay();
            _errorMessages.Clear();
            _bls.Clear();

            if (portScheduleId == 0)
            {
                var vesselCdAndImpVoyAndExpVoy = string.Format(" [{0} {1}/{2}] ", _portSchedule?.VesselCd, _selectedImpVoyageNo, _selectedExpVoyageNo);
                _errorMessages.Add(string.Format("過去3ヶ月の本船スケジュールを対象に検索した結果、{1}入力された本船 {0} は見つかりませんでした。更に遡って検索する場合は 本船管理画面 から指定してください。", vesselCdAndImpVoyAndExpVoy, "<br />"));
                ClearDisplayData();
                _showsErrorMessageModal = true;
                _isMfrReadingBtnDisabled = true;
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

        private async Task NavigateBondedLedgerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!IsValidForDownload())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await DownloadBondedLedgerReportAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task NavigateInspectionPlanButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ResetInputItem();

                if (!IsValidForInspectionDownload())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await UpdateIsPlanedInspectionList();
                if (_clearsAllPlanedInspection)
                {
                    _showsConfirmClearAllPlanedInspectionModal = true;
                }
                else
                {
                    _inspectionDate = _portSchedule?.Eta;
                    _showsInspectionPlanModal = true;
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private bool IsValidForDownload()
        {
            _errorMessages.Clear();

            if (!ValidateSelectedPortSchedule())
                return false;

            if (!_blDataList.Any())
            {
                _errorMessages.Add("実行したい処理  [ 検索  ] を選択してください。");
                return false;
            }

            return true;
        }

        private bool IsValidForInspectionDownload()
        {
            _errorMessages.Clear();

            if (!ValidateSelectedPortSchedule())
                return false;

            _isPlanedInspectionList = _blDataList.Where(x => x.IsPlanedInspectionFlg == true).ToList();

            if (!_isPlanedInspectionList.Any())
            {
                if (_hasPlanedInspection)
                {
                    _clearsAllPlanedInspection = true;
                    _hasPlanedInspection = false;
                    return true;
                }
                else
                {
                    _errorMessages.Add("出力するには、B/Lの「植検」にチェックをつけてください。");
                    return false;
                }
            }

            _hasPlanedInspection = true;
            return true;
        }

        private void ConfirmClearAllPlanedInspectionButton_onclick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _clearsAllPlanedInspection = false;
                _showsConfirmClearAllPlanedInspectionModal = false;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DownloadBondedLedgerReportAsync()
        {
            await DataPrepareForBondedLedgerReportAsync();
            await DownloadBondedLedgerReportFileAsync();
        }

        private async ValueTask DataPrepareForBondedLedgerReportAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _totalBondedLedgerReportList.Clear();

                _bondedLedgerHeader = new BondedLedgerReportHeader()
                {
                    ShippingName = _vesselCd + " " + _vesselName,
                    VoyageNo = _selectedImpVoyageNo,
                    Eta = _portSchedule?.Eta.Value.ToString("yyyy/MM/dd"),
                    OperatorName = _msmOperators.FindBondedAreaNameByOperatorCd(_operatorCd),
                    ShippingNmJpn = _bls?.FirstOrDefault()?.ShippingNmJpn ?? ""
                };

                _shippingCdCount = _blDataList.DistinctBy(x => x.ShippingCd).Select(x => x.ShippingCd).ToList();

                foreach (var shippingCd in _shippingCdCount)
                {
                    var reportList = _blDataList
                        .Where(x => x.ShippingCd == shippingCd)
                        .Select(item => new BondedLedgerReport(item, _inspections, _permissions))
                        .ToList();

                    _totalBondedLedgerReportList.Add(new TotalBondedLedgerReport(reportList, shippingCd));
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DownloadBondedLedgerReportFileAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var exportStream = await _excelWriter.BondedLedgerExcelWriter(_totalBondedLedgerReportList, _shippingCdCount, _bondedLedgerHeader);

                using var fileStream = new StreamWriter(exportStream, Encoding.UTF8);
                fileStream.Flush();
                exportStream.Position = 0;
                var fileName = $"輸入保税台帳.xlsx";
                await FileDownloader.DownloadAsync(exportStream, fileName);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task InspectionDate_OnChangeAsync(ChangeEventArgs e)
        {
            _inspectionDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _inspectionDate = Convert.ToDateTime(e.Value?.ToString());
        }

        private async Task TotalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ResetInputItem();

                if (_inspectionDate == null)
                {
                    _errorMessages.Add("[検査予定日]を入力してください。");
                    _inspectionDateBackColor = DefaultColor.ErrorColor;
                    _showsErrorMessageModal = true;
                    return;
                }

                await DownlaodPlanInspectionListAysnc();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DownlaodPlanInspectionListAysnc()
        {
            await DataPrepareForPlanInspectionReportAsync();
            await DownloadPlanInspectionReportFileAsync();
        }

        private async ValueTask UpdateIsPlanedInspectionList()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var targetBls = _blDataList.Select(item =>
                {
                    var bl = item.Bl;
                    bl.IsPlanedInspection = _isPlanedInspectionList.Contains(item)
                        ? item.IsPlanedInspectionFlg
                        : false;
                    return bl;
                }).ToList();

                await MstBlCommandService.UpdateIsPlanedInspectionList(targetBls);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DataPrepareForPlanInspectionReportAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _inspectionPlanList.Clear();

                _inspectionPlanHeader = new InspectionPlanHeader()
                {
                    VesselNmJpn = _msmVessels.FindVesselNmJpnByVesselCd(_vesselCd) ?? string.Empty,
                    VoyageNo = _selectedImpVoyageNo ?? string.Empty,
                    Eta = _portSchedule.Eta?.ToString("yyyy/MM/dd HH:mm") ?? string.Empty,
                    OperatorNmJpn = _msmOperators.FindOperatorNmJpnByOperatorCd(_operatorCd) ?? string.Empty,
                    InspectionDate = _inspectionDate?.ToString("yyyy/MM/dd") ?? string.Empty,
                };

                foreach (var item in _isPlanedInspectionList)
                {
                    _inspectionPlanList.Add(new InspectionPlan(item, _containerLocationsList));
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DownloadPlanInspectionReportFileAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var exportStream = await _excelWriter.InspectionPlanListExcelWriter(_inspectionPlanList, _inspectionPlanHeader);

                using var fileStream = new StreamWriter(exportStream, Encoding.UTF8);
                fileStream.Flush();
                exportStream.Position = 0;
                var fileName = $"植物検査品一覧表.xlsx";
                await FileDownloader.DownloadAsync(exportStream, fileName);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task NavigateStorageBillingSummaryButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _type = 3;
                _billingOperatorCode = string.IsNullOrWhiteSpace(_portSchedule?.OperatorCd ?? "NT")//todo fix operator Code
                    ? null : _portSchedule?.OperatorCd ?? _user.OperatorCode.Value;
                _showsStorageBillingSummaryModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task StandardExcelOutputButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                StartStorageBillingSummary();
                await ShippingSummaryValidateAsync();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await DownloadShippingSummaryAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                FinishStorageBillingSummary();
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DownloadShippingSummaryAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await DataPrepareForShippingSummaryAsync();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await DownloadShippingSummaryReportAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DownloadShippingSummaryReportAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var exportStream = await _excelWriter.FullContainerStorageExcelWriter(_fullContainerStorageList, _fullContainerHeader);

                using var fileStream = new StreamWriter(exportStream, Encoding.UTF8);
                fileStream.Flush();
                exportStream.Position = 0;
                var fileName = $"Storage請求集計.xlsx";
                await FileDownloader.DownloadAsync(exportStream, fileName);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DataPrepareForShippingSummaryAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _fullContainerStorageList.Clear();
                if (string.IsNullOrWhiteSpace(_billingOperatorCode))
                    return;

                if (string.IsNullOrWhiteSpace(_shippingCd))
                    return;

                DataPrepareForHeader();

                var containers = await MstContainerQueryService.FetchBilledContainersAsync(_shippingCd, _billingOperatorCode);
                var portSchedules = await MstPortScheduleQueryService.FetchBilledContainersSchedulesAsync(containers, _billingOperatorCode);
                var permissions = await MstPermissionQueryService.FetchBilledContainerPermissionsAsync(portSchedules);
                var onceLands = await CtstWorkResultQueryService.FetchOncelandShiftContainerByOperatorAsync(_billingOperatorCode);
                var containerGroups = containers
                    .GroupBy(c => c.PortScheduleId);
                var permissionGroups = permissions
                    .GroupBy(p => p.PortScheduleId);
                var onceLandGroups = onceLands
                    .GroupBy(w => (w.VesselId?.Trim(), w.DsVoyageNo?.Trim()));

                List<ContainerPermission> containerPermissions = new(containers.Count);
                foreach (var containerGroup in containerGroups)
                {
                    var permissionGroup = permissionGroups.FirstOrDefault(pg => pg.Key == containerGroup.Key);
                    if (permissionGroup == null)
                        continue;

                    foreach (var container in containerGroup)
                    {
                        var onceLandGroup = onceLandGroups.FirstOrDefault(wg => wg.Key.Item1 == container.VesselCd && wg.Key.Item2 == container.VoyageNo);
                        if (onceLandGroup is not null && onceLandGroup.Any(w => w.ContainerNo?.Trim() == container.ContainerNo))
                            continue;

                        var permission = permissionGroup.FirstOrDefault(p => p.ContainerInfoId == container.ContainerInfoId);
                        if (permission == null)
                            continue;

                        if (permission.GateOutDate < _billingFrom && container.TerminalEntryDate < _billingFrom)
                            continue;

                        if (_billingTo < container.TerminalEntryDate && (permission.GateOutDate == null || _billingTo < permission.GateOutDate))
                            continue;

                        if (_type == 1)
                        {
                            if (container.IsReeferAsDry() || container.IsReeferHighAsDry())
                                containerPermissions.Add(new ContainerPermission(container, permission));
                        }
                        else if (_type == 2)
                        {
                            if (_fr && container.IsInCageFlatRack())
                                containerPermissions.Add(new ContainerPermission(container, permission));
                            else if (_gp && container.IsDry())
                                containerPermissions.Add(new ContainerPermission(container, permission));
                            else if (_hc && container.IsDryHigh())
                                containerPermissions.Add(new ContainerPermission(container, permission));
                            else if (_hg && container.IsHanger())
                                containerPermissions.Add(new ContainerPermission(container, permission));
                            else if (_ot && (container.IsInCageOpenTop() || container.IsInCageOpenTopHigh()))
                                containerPermissions.Add(new ContainerPermission(container, permission));
                            else if (_tk && (container.IsTank() || container.IsTankHigh()))
                                containerPermissions.Add(new ContainerPermission(container, permission));
                            else if (_xx && container.IsOther())
                                containerPermissions.Add(new ContainerPermission(container, permission));
                        }
                        else if (_type == 3)
                        {
                            if (container.IsDry() || container.IsDryHigh())
                                containerPermissions.Add(new ContainerPermission(container, permission));
                        }
                    }
                }

                containerPermissions.Sort((cp1, cp2) => cp1.Container.TerminalEntryDate.GetValueOrDefault().CompareTo(cp2.Container.TerminalEntryDate.GetValueOrDefault()));
                containers = containerPermissions
                    .Select(cp => cp.Container)
                    .ToList();
                permissions = containerPermissions
                    .Select(cp => cp.Permission)
                    .ToList();

                var billingList = await MsmStorageUsageFreeTimeQueryService.FetchStorageBillingListAsync(_shippingCd, _user);
                var holidays = await MsmHolidayQueryService.FetchAllAsync();

                var containerPermissionGroups = containerPermissions.GroupBy(cp => cp.Container.PortScheduleId);
                foreach (var containerPermissionGroup in containerPermissionGroups)
                {
                    var portSchedule = portSchedules.FirstOrDefault(p => p.PortScheduleId == containerPermissionGroup.Key);
                    if (portSchedule is null)
                        continue;

                    var containerInfoList = BuildContainerInfoList(containerPermissionGroup, billingList, holidays);
                    if (!containerInfoList.Any())
                        continue;

                    var vessel = _msmVessels.FindByVesselCd(portSchedule?.VesselCd ?? "");
                    _fullContainerStorageList.Add(new FullContainerStorage(vessel, portSchedule, containerInfoList));
                }

                if (!_fullContainerStorageList.Any())
                {
                    _errorMessages.Add(ErrorMessage._searchContainerNotFound);
                    return;
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void DataPrepareForHeader()
        {
            string type = _type switch
            {
                1 => "REEFER",
                2 => "Other",
                3 => "Dry",
                _ => string.Empty
            };

            _fullContainerHeader = new FullContainerStorageReportHeader()
            {
                ShippingName = $"Carrier : {_shippingCd}",
                Type = $"Type    : {type}",
                OutputDate = $"From    : {_billingFrom:yyyy/MM/dd}  to  {_billingTo:yyyy/MM/dd}"
            };
        }

        private List<FullContainerInfo> BuildContainerInfoList(IEnumerable<ContainerPermission> containerPermissions
            , List<MsmStorageUsageFreeTime> usageFreeTimes, List<MsmHoliday> holidays)
        {
            List<FullContainerInfo> result = new();
            foreach (var containerPermission in containerPermissions)
            {
                DateTime? freeTime = null;
                if (usageFreeTimes.FirstOrDefault(ft => ft.ContainerType == containerPermission.Container.ContainerType) is MsmStorageUsageFreeTime usageFreeTime)
                {
                    DateTime? startDate = containerPermission.Container.TerminalEntryDate;
                    freeTime = SetFreeTime(startDate, usageFreeTime.Days, usageFreeTime, holidays);
                }

                result.Add(new FullContainerInfo(containerPermission.Container, containerPermission.Permission, freeTime, _billingFrom.Value, _billingTo.Value));
            }

            return result;
        }

        private DateTime? SetFreeTime(DateTime? startDate, int freeTimeDays, MsmStorageUsageFreeTime usageFreeTime, IEnumerable<MsmHoliday> holidays)
        {
            if (startDate == null)
                return null;

            holidays = holidays.Where(holiday => startDate < holiday.Date);
            var endDate = startDate + TimeSpan.FromDays(freeTimeDays);
            var skipDayCount = 0;
            for (DateTime d = startDate.Value.AddDays(1); d <= endDate; d = d.AddDays(1))
            {
                if (usageFreeTime.CountsSaturday && d.DayOfWeek == DayOfWeek.Saturday)
                    skipDayCount++;
                else if (usageFreeTime.CountsSunday && d.DayOfWeek == DayOfWeek.Sunday)
                    skipDayCount++;
                else if (usageFreeTime.CountsHoliday && holidays.Any(holiday => d.Date == holiday.Date))
                    skipDayCount++;
            }

            if (skipDayCount == 0)
                return endDate;
            else
                return SetFreeTime(endDate, skipDayCount, usageFreeTime, holidays);
        }

        private async ValueTask ValidateAsync()
        {
            if (string.IsNullOrWhiteSpace(_billingOperatorCode))
            {
                _billingOperatorCodeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「港運」を入力してください。");
            }

            if (string.IsNullOrWhiteSpace(_shippingCd))
            {
                _shippingCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「船社」を入力してください。");
            }

            if (_billingFrom == null)
            {
                _gateOutReceptDateBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「搬出日」を入力してください。");
            }

            if (_billingTo == null)
            {
                _gateInPlanDateBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「搬入日」を入力してください。");
            }

            if (_billingFrom > _billingTo)
            {
                _errorMessages.Add("[搬出日]は[搬入日]以上でなければなりません。");
                _gateInPlanDateBackColor = DefaultColor.ErrorColor;
            }
        }

        private async Task GateOutReceptDate_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _billingFrom = null;
                _gateOutReceptDateBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

                _billingFrom = Convert.ToDateTime(e.Value);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task GateInPlanDate_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _billingTo = null;
                _gateInPlanDateBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

                _errorMessages.Clear();

                _billingTo = Convert.ToDateTime(e.Value);

                if (_billingFrom > _billingTo)
                {
                    _errorMessages.Add("[搬出日]は[搬入日]以上でなければなりません。");
                    _gateInPlanDateBackColor = DefaultColor.ErrorColor;
                }

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseStorageBillingSummaryModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
                    _shippingCd = null;
                    _billingFrom = null;
                    _billingTo = null;
                    _showsStorageBillingSummaryModal = false;
                    _showsConfirmationSaveMessageModal = false;
                    _showsErrorMessageModal = false;
                });
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private Task OnSelectedOptionChanged(int newValue)
        {
            _type = newValue;

            switch (newValue)
            {
                case 1:
                case 3:
                    _isDisabled = true;
                    break;
                case 2:
                    _isDisabled = false;
                    break;
                default:
                    _isDisabled = false;
                    break;
            }

            return Task.CompletedTask;
        }

        private async Task StandardCsvOutputButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                StartStorageBillingSummary();
                await ShippingSummaryValidateAsync();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await DownloadShippingSummaryCsvOutputAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                FinishStorageBillingSummary();
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask ShippingSummaryValidateAsync()
        {
            ResetInputItem();
            await ValidateAsync();
        }

        private async ValueTask DownloadShippingSummaryCsvOutputAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await DataPrepareForShippingSummaryAsync();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                CreateHeaderForShippingSummaryCsv();
                await DownloadShippingSummaryCsvFileAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void CreateHeaderForShippingSummaryCsv()
        {
            _fullContainerInfoCsvHeader.ContainerNo = "コンテナ番号";
            _fullContainerInfoCsvHeader.SizeTypeHeight = "Sz/Tp/Ht";
            _fullContainerInfoCsvHeader.TerminalEntryDate = "搬入日";
            _fullContainerInfoCsvHeader.FreeTime = "Free_Time";
            _fullContainerInfoCsvHeader.OutDate = "Out Date";
            _fullContainerInfoCsvHeader.OverDays = "Over Days";
        }

        private async ValueTask DownloadShippingSummaryCsvFileAsync()
        {
            await using var memoryStream = new MemoryStream();
            await using var writer = new StreamWriter(memoryStream, Encoding.UTF8);

            // Write header
            await writer.WriteLineAsync(_fullContainerHeader.HeaderName);
            await writer.WriteLineAsync(_fullContainerHeader.ShippingName);
            await writer.WriteLineAsync(_fullContainerHeader.Type);
            await writer.WriteLineAsync(_fullContainerHeader.OutputDate);
            await writer.WriteLineAsync(""); // Blank line

            int total20 = 0;
            int total40 = 0;
            for (int i = 0; i < _fullContainerStorageList.Count; i++)
            {
                FullContainerStorage? row = _fullContainerStorageList[i];
                await writer.WriteLineAsync(row.VesselName);

                // Write CSV header once per section
                row.FullContainerInfoList.Insert(0, _fullContainerInfoCsvHeader);

                foreach (var csvData in row.FullContainerInfoList)
                {
                    var values = csvData.GetType().GetProperties()
                        .Select(p => EscapeCsvValue(p.GetValue(csvData)?.ToString()))
                        .ToList();
                    if (!csvData.IsDirectedFreeTime())
                        values.Add("STORAGE設定がありません");

                    await writer.WriteLineAsync(string.Join(",", values));
                }

                // Write total row
                await writer.WriteLineAsync(row.TotalOverDays);
                total20 += row.TotalOverDaysOf20Ft;
                total40 += row.TotalOverDaysOf40Ft;
                if (i < _fullContainerStorageList.Count - 1)
                {
                    await writer.WriteLineAsync(""); // Blank line between vessels
                }
                else
                {
                    await writer.WriteLineAsync($"合計:    20FT:    {total20}        40FT:    {total40}");
                }
            }

            await writer.FlushAsync();
            memoryStream.Position = 0;
            const string fileName = "Storage請求集計.csv";
            await FileDownloader.DownloadAsync(memoryStream, fileName);
        }

        private void StartStorageBillingSummary()
            => _runsStorageBillingSummary = true;
        private void FinishStorageBillingSummary()
            => _runsStorageBillingSummary = false;

        private Func<BlDataForGridView, string> _naccsCdCellStyleFuncForBl => x =>
        {
            var textColor = "";
            var backColor = "";

            switch (x.NaccsProcessFlg)
            {
                case 0:
                case 5:
                    backColor = "#AFDFE4";
                    textColor = "#000000";
                    break;
                case 1:
                case 3:
                    backColor = "#008000";
                    textColor = "#FFFFFF";
                    break;
                case 2:
                case 4:
                    backColor = "#FF0000";
                    textColor = "#FFFFFF";
                    break;
                default:
                    textColor = "";
                    backColor = "";
                    break;
            }

            return $"color: {textColor}; background-color: {backColor};";
        };

        private Func<ContainerDataForGridView, string> _naccsCdCellStyleFuncForContainer => x =>
        {
            var textColor = "";
            var backColor = "";

            switch (x.NaccsProcessFlg)
            {
                case 0:
                case 5:
                    backColor = "#AFDFE4";
                    textColor = "#000000";
                    break;
                case 1:
                case 3:
                    backColor = "#008000";
                    textColor = "#FFFFFF";
                    break;
                case 2:
                case 4:
                    backColor = "#FF0000";
                    textColor = "#FFFFFF";
                    break;
                default:
                    textColor = "";
                    backColor = "";
                    break;
            }

            return $"color: {textColor}; background-color: {backColor};";
        };

        private async Task NavigateLoadReturnAddressButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!IsExistingBl())
                {
                    _errorMessages.Add(ErrorMessage._blSelectionRequired);
                    OpenErrorMessageModal();
                    return;
                }

                _blContainerFileName = "";
                _emptyBlContainerList.Clear();
                _showsLoadReturnAddressListModel = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ReadBlContainerExcel_OnChangeAsync(InputFileChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ReadExcel_OnChangeAsync));
            try
            {
                _emptyBlContainerList.Clear();

                await ReadBlContainerExcelAsync(e.File);

                if (e.File != null)
                    _blContainerFileName = e.File.Name;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ReadExcel_OnChangeAsync));
        }

        private async Task ShowBlContainerRegisterModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ValidationBlContainerDataFromFile();

                if (_errorMessages.Any())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _showsReturnPlaceCdConfirmationSaveMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ValidationBlContainerDataFromFile()
        {
            if (_selectedListType == SelectedListType.BL_List)
            {
                var blNos = _blDataList.Select(b => b.BlNo).ToList();
                List<string> wrongBlNoList = new List<string>();

                foreach (var bl in _emptyBlContainerList.DistinctBy(x => x.BlNo))
                {
                    if (!(blNos.Contains(bl.BlNo)))
                        wrongBlNoList.Add(bl.BlNo);
                }

                if (wrongBlNoList.Any())
                    _errorMessages.Add($"対象外のB/L NO［{string.Join("、", wrongBlNoList)}］が一致しません。");
            }
            else
            {
                var blContainerNos = _allblContainers.Select(b => b.ContainerNo).ToList();
                List<string> wrongContainerNoList = new List<string>();

                foreach (var container in _emptyBlContainerList)
                {
                    if (!(blContainerNos.Contains(container.ContainerNo)))
                        wrongContainerNoList.Add(container.ContainerNo);
                }

                if (wrongContainerNoList.Any())
                    _errorMessages.Add($"対象外のコンテナ番号［{string.Join("、", wrongContainerNoList)}］が一致しません。");
            }
        }

        private async ValueTask ReadBlContainerExcelAsync(IBrowserFile file)
        {
            Logger.WriteMethodStarted(_userName, nameof(ReadExcelAsync));
            try
            {
                _emptyBlContainerList = await _excelReader.ReadBlContainer(file);

                if (!_emptyBlContainerList.Any())
                {
                    _errorMessages.Add("ファイル内にBlコンテナ情報が存在しませんでした。");
                    OpenErrorMessageModal();
                    return;
                }

            }
            catch (FileFormatException ex)
            {
                _errorMessages.Add(ex.Message);
                ShowExpectedErrorMessageModal(ex);
            }
            catch (InvalidDataException ex)
            {
                _errorMessages.Add(ex.Message);
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ReadExcelAsync));
        }

        private bool IsExistingBlContainerInformation()
        {
            return _emptyBlContainerList?.Any(x => x is not null) ?? false;
        }

        private async Task SaveReturnPlaceCdConfirmButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var mstContainerList = _emptyBlContainerList
                  .SelectMany(inputBl => _importMstContainers.Where(w => w.ContainerNo == inputBl.ContainerNo)
                      .Select(blData => new MstContainer
                      {
                          ContainerInfoId = Convert.ToInt32(blData.ContainerInfoId),
                          ContainerNo = inputBl.ContainerNo,
                          ReturnPlaceCd = inputBl.ReturnPlaceCd,
                          ReturnPreplace = _msmTerminalList.FindTerminalNmJpnByTerminalCd(inputBl.ReturnPlaceCd.ToUpperInvariant()),
                          LastUpdatedByCd = _userName
                      }))
                  .ToList();

                await MstContainerCommandService.UpdateContainerAsync(mstContainerList);

                _showsReturnPlaceCdConfirmationSaveMessageModal = false;
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task NavigateTerminalEntryDateSettingsScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!ValidateSelectedSingleBl())
                {
                    OpenErrorMessageModal();
                    return;
                }

                if (!_selectedRowsOfAllBlContainers.Any())
                {
                    _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    OpenErrorMessageModal();
                    return;
                }

                _terminalEntryDate = null;
                _selectedOption = _selectedListType == SelectedListType.BL_List ? 1 : 0;
                _showsTerminalEntryDateSettingsModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task TerminalEntryDate_OnChangeAsync(ChangeEventArgs e)
        {
            _terminalEntryDateTextColor = DefaultColor.DateEmptyTextColor;
            _terminalEntryDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _terminalEntryDate = Convert.ToDateTime(e.Value);
            _terminalEntryDateTextColor = DefaultColor.TextColor;
        }

        private void SaveTerminalEntryDateButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                ResetInputItem();

                if (_terminalEntryDate == null)
                {
                    _terminalEntryDateBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「搬入日」を入力してください。");
                }

                if (_errorMessages.Any())
                    throw new InvalidOperationException();

                _showsSaveConfirmationModal = true;
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private void CloseSaveConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                CloseSaveConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task UpdateTerminalEntryDateButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                List<MstContainer> containerList = await GetContainerInfoIdList();

                if (containerList?.Any() == true)
                {
                    foreach (var container in containerList)
                    {
                        container.TerminalEntryDate = _terminalEntryDate;
                    }

                    await MstContainerCommandService.UpdateTerminalEntryDateAsync(containerList);

                    CloseSaveConfirmationModal();
                    _showsSavedMessageModal = true;
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private void CloseSaveConfirmationModal()
        {
            _showsSaveConfirmationModal = false;
        }

        private void CloseTerminalEntryDateSettingModal()
        {
            _terminalEntryDate = null;
            _terminalEntryDateTextColor = DefaultColor.TextColor;
            _terminalEntryDateBackColor = DefaultColor.BackColor;
            _showsTerminalEntryDateSettingsModal = false;
        }
    }

    public class ContainerPermission
    {
        public MstContainer Container { get; set; }
        public MstPermission Permission { get; set; }

        public ContainerPermission(MstContainer container, MstPermission permission)
        {
            Container = container;
            Permission = permission;
        }
    }
}
