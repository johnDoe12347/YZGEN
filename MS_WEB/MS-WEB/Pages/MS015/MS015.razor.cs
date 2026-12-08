using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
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

namespace MS_WEB.Pages.MS015
{
    public partial class MS015 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS015;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingCommandService BookingCommandService { get; set; } = null!;
        [Inject]
        public IMstContainerCommandService ContainerCommandService { get; set; } = null!;
        [Inject]
        public ICtstWorkResultQueryService CtstWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IBookingDeleteTransaction BookingDeleteTransaction { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMsmRouteQueryService MsmRouteQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerCommandService MstContainerCommandService { get; set; } = null!;
        [Inject]
        public IToscsvYardmapQueryService ToscsvYardmapQueryService { get; set; } = null!;
        [Inject]
        public IMstInspectionQueryService MstInspectionQueryService { get; set; } = null!;
        [Inject]
        public IMstNaccsQueryService MstNaccsQueryService { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [Inject]
        public ILogger<MS015> Logger { get; set; } = null!;
        [Inject]
        public ScrollPositioner ScrollPositioner { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;
        [Parameter]
        public int PortScheduleId { get; set; } = 0;
        private IMS015ExcelReader _excelReader = new MS015ExcelReader();
        private IMs015ExcelWriter _excelWriter = new Ms015ExcelWriter();

        private User _user;
        private MsmOperator _operator = new();
        private VGMOutputList _csvHeader = new();
        private SpecialContainerListOutput _csvSpecialContainerHeader = new();
        private BookingListForCsv _csvBookingHeader = new();
        private ContainerListForCsv _csvContainerHeader = new();
        private List<MsmVessel> _vessels = new();
        private List<MstPortschedule> _mstPortSchedules = new();
        private List<MstPortschedule> _iniMstPortSchedules = new();
        private List<MstPortschedule> _impVoyages = new();
        private List<MstPortschedule> _expVoyages = new();
        private MstPortschedule _selectPortSchedule = new();
        private VesselVoyageListItem _selectVesselVoyageListItem = new();
        private List<MsmTerminal> _terminals = null!;
        private List<BookingListItem> _bookingListItems = new();
        private List<BookingListItem> _selectBookingListItem = new();
        private HashSet<BookingContainerListItem> _selectBookingContainerListItem = new();
        private List<BookingContainerListItem> _bookingContainerListItems = new();
        private HashSet<BookingContainerListItem> _selectContainerListItem = new();
        private List<BookingContainerListItem> _containerList = new();
        private List<VGMOutputList> _csvDataList = new();
        private List<SpecialContainerListOutput> _csvSpecialContainerList = new();
        private List<MstContainer> _specialContainerList = new();
        private List<ContainerInformation> _containerInformationList = new();
        private List<ContainerInformation> _SelectedContainerInformationList = new();
        private List<string> _errorMessages = new();
        private List<MstContainer> _containers = new();
        private List<MstPermission> _permissions = new();
        private List<MstBooking> _bookings = new();
        private List<MsmShippingLine> _msmShippingLines = new();
        private List<MsmRoute> _msmRoutes = new();
        private List<MsmOperator> _msmOperators = new();
        private BookingContainerListItem _bookingContiner = new();
        private List<int> _containerInfoIdList = new();
        private IEnumerable<MstPortschedule> _selectedMstPortSchedules = new List<MstPortschedule>();
        private List<int> _bookingIdList = new();
        private List<BookingCountReport> _bookingCountReportList = new();
        private List<BookingCountReportForShippingCd> _bookingCountReportForShippingCdList = new();
        private List<BookingCountReportForSpecialContainer> _bookingCountReportForSpecialContainerList = new();
        private List<string> _specialContainerListItem = new List<string> { "DG", "REF", "OOG", "TK" };
        private List<BookingCountReportForSpecialContainer> _specialBookingCountReportContainerList = new();
        private List<ToscsvYardmap> _containerLocationsList = new();
        private List<BookingListForCsv> _csvBookingDataList = new();
        private List<ContainerListForCsv> _csvContainerDataList = new();
        private List<MstBooking> _bookingList = new();
        private List<TotalBondedLedgerReport> _totalBondedLedgerReportList = new();
        private List<string> _shippingCdCount = new();
        private List<MstInspection> _inspections = new();
        private List<BookingContainerReport> _bookingContainerList = new();
        private List<MstNacc> _naccs = new();

        private BookingContainerReportHeader _bookingContainerHeader = new();
        private BondedLedgerReportHeader _bondedLedgerHeader = new();

        private enum SelectedListType { Booking_List, Container_List }
        private SelectedListType _selectedListType = SelectedListType.Booking_List;

        private MsmRoute? _route = new();
        private MudDataGrid<BookingListItem> _bookingListItemForReordering;
        private MudDataGrid<BookingContainerListItem> _bookingContinersListItemForReordering;
        private MudDataGrid<BookingContainerListItem> _containersListItemForReordering;

        private string _userName = "";
        private string _operatorCd;
        private string _vesselCd;
        private string _containerInfos;
        private string? _inputBookingNo = "";
        private string? _bookingNo = "";
        private string? _inputContainerNo = "";
        private string _inputVesselCdBackColor = "";
        private string _expVoyageBackColor = "";
        private string _fileName = "";
        private string _naccsCodeValue = "";
        private string _operatorNmJpn = "";
        private string _inputListNo = "";
        private string _selectedListNoItem = "";
        private string _listNoBackColor = "";
        private string _vesselName = "";
        private string _selectedImpVoyageNo = "";
        private string _selectedExpVoyageNo = "";
        private string _inputBookingNoBackColor = DefaultColor.BackColor;
        private string _inputContainerNoBackColor = DefaultColor.BackColor;
        private string _inputCyOpenDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _containerNo = "";
        private const string NACCS_PROCESS_FLG_0_AND_5_BACK_COLOR = "#CCFFFF";
        private const string NACCS_PROCESS_FLG_1_AND_3_BACK_COLOR = "#CCFFCC";
        private const string NACCS_PROCESS_FLG_2_AND_4_BACK_COLOR = "#FCE4D6";
        private const string PLACEHOLDER_COMBO = "選択してください";
        private string _shippingCd = "";

        private int _containerInfoId = 0;
        private int? _bookingId = 0;
        private int? _updateBookingId = 0;
        private int activeTab = 1;
        private const int PageSizeSpecialContainer = 85;
        private int _selectedOption = 0;

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsDeletedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _showsCyOpenSettingModal = false;
        private bool _showsRemarkReadingModal = false;
        private bool _standsByLoading = false;
        private bool _showsExportPermitSettingModal = false;
        private bool _showsBookingVesselChangeModal = false;
        private bool _showsBookingContainerChangeModal = false;
        private bool _showsContainerInfoUpdateModal = false;
        private bool _showsContainerHistoryUpdateModal = false;
        private bool _showsLoadingListRegistrationModal = false;
        private bool _showsLoadingIcon = false;
        private bool _showsBookingNoLoadingIcon = false;
        private bool _showsContainerNoLoadingIcon = false;
        private bool _showsCreateModal = false;
        private bool _showsEditModal = false;
        private bool _showsDeleteConfirmationModal = false;
        private bool _isSearchProcess = false;
        private bool _isBookingSelect = false;
        private bool _isSearchBtnDisabled = false;
        private bool _isShowContainerList = false;
        private bool _showsExportGateOutPermitSettingModal = false;
        private bool _showsCyaScreenModal = false;
        private bool _showsCycModel = false;
        private bool _showsCyoScreenModal = false;
        private bool _showsDccScreenModal = false;
        private bool _showsClrScreenModal = false;
        private bool _showsCclScreenModal = false;
        private bool _showsRemovedListNoMessageModal = false;
        private bool _showsNavigateInspectionRegisterModal = false;
        private bool _showsPreviewModal = false;
        private bool _showsBookingContainerModal = false;
        private DateTime? _inputCyOpenDate;

        private readonly string[] ContainerTypes20FT = { "F/E", "FR", "GP", "HG", "OQ", "OT", "REF", "TK", "XX", "DG", "OOG", "合計" };
        private readonly string[] ContainerTypes40FT = { "FR", "GP", "HC", "HG", "OQ", "OT", "REF", "RQ", "TK", "XX", "DG", "OOG", "合計" };

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadInitialDataAsync();
                await LoadDisplayDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private string GetSelectedBookingListItemRowStyle(BookingListItem bookingListItem, int rowIndex)
        {
            if (_selectBookingListItem.Contains(bookingListItem))
            {
                bookingListItem.BackColorShip = ListStyle.Row.Selected;
                return ListStyle.Row.Selected;
            }
            else
            {
                var shippingLine = _msmShippingLines.SingleOrDefault(item => item.ShippingCd == bookingListItem.ShippingCd);
                bookingListItem.BackColorShip = shippingLine?.BackColor;
                return "";
            }
        }

        private string GetSelectedContainerListRowStyle(BookingContainerListItem bookingContainer, int rowIndex)
        {
            if (_selectContainerListItem.Contains(bookingContainer))
            {
                bookingContainer.BackColorShip = ListStyle.Row.Selected;
                bookingContainer.NaccsProcessFlgBackColor = ListStyle.Row.Selected;
                return ListStyle.Row.Selected;
            }
            else
            {
                var shippingLine = _msmShippingLines.SingleOrDefault(item => item.ShippingCd == bookingContainer.ShippingCd);
                bookingContainer.BackColorShip = shippingLine?.BackColor;
                bookingContainer.NaccsProcessFlgBackColor = GetNaccsProcessFlgBackColor(bookingContainer.NaccsProcessFlg);
                return "";
            }
        }

        private string GetSelectedBookingContainerListRowStyle(BookingContainerListItem bookingContainer, int rowIndex)
        {
            if (_selectBookingContainerListItem.Contains(bookingContainer))
            {
                bookingContainer.BackColorShip = ListStyle.Row.Selected;
                bookingContainer.NaccsProcessFlgBackColor = ListStyle.Row.Selected;
                return ListStyle.Row.Selected;
            }
            else
            {
                var shippingLine = _msmShippingLines.SingleOrDefault(item => item.ShippingCd == bookingContainer.ShippingCd);
                bookingContainer.BackColorShip = shippingLine?.BackColor;
                bookingContainer.NaccsProcessFlgBackColor = GetNaccsProcessFlgBackColor(bookingContainer.NaccsProcessFlg);
                return "";
            }
        }

        private string GetSelectedContainerInfoListRowStyle(ContainerInformation containerInformation, int rowIndex)
        {
            return _SelectedContainerInformationList.Contains(containerInformation) ? ListStyle.Row.Selected : "";
        }

        private Func<BookingListItem, string> _shippingCdCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColorShip) ? DefaultColor.TextColor : x.TextColorShip;
            var backColor = string.IsNullOrWhiteSpace(x.BackColorShip) ? DefaultColor.BackColor : x.BackColorShip;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private Func<BookingContainerListItem, string> _shippingCdCellStyleFuncForContainer => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColorShip) ? DefaultColor.TextColor : x.TextColorShip;
            var backColor = string.IsNullOrWhiteSpace(x.BackColorShip) ? DefaultColor.BackColor : x.BackColorShip;

            return $"color: {textColor}; background-color: {backColor};";
        };

        #region event
        private async Task BtnShowExportPermitSettingScreen_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!VesselVoyage_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }
                _showsExportPermitSettingModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BtnShowExportGateOutPermitSettingScreen(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsExportGateOutPermitSettingModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BtnShowBookingVesselChangeScreen_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!VesselVoyage_IsSelected() || !BookingList_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }
                _showsBookingVesselChangeModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BtnShowBookingContainerChangeScreen_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!BookingContainerList_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                _showsBookingContainerChangeModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BtnShowContainerInfoAttrRegistScreen_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                _containerInfoId = 0;

                if (_selectedListType == SelectedListType.Booking_List)
                {
                    if (!_selectBookingContainerListItem.Any())
                    {
                        _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    }
                    else
                    {
                        _containerInfoId = _selectBookingContainerListItem.FirstOrDefault().ContainerInfoId;
                        _bookingId = _selectBookingListItem.FirstOrDefault().BookingId;
                    }
                }
                else
                {
                    if (!_selectContainerListItem.Any())
                    {
                        _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    }
                    else if (_selectContainerListItem.Count > 1)
                    {
                        _errorMessages.Add(ErrorMessage._singleContainerSelectionRequired);
                    }
                    else
                    {
                        _containerInfoId = _selectContainerListItem.FirstOrDefault().ContainerInfoId;
                        _bookingId = _selectContainerListItem.FirstOrDefault().BookingId;
                    }
                }

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                _showsContainerInfoUpdateModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BtnShowContainerInfoHistoryScreen_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                _containerNo = "";

                if (_selectedListType == SelectedListType.Booking_List)
                {
                    if (!_selectBookingContainerListItem.Any())
                        _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    else
                        _containerNo = _selectBookingContainerListItem.FirstOrDefault().ContainerNo;
                }
                else
                {
                    if (!_selectContainerListItem.Any())
                        _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    else if (_selectContainerListItem.Count > 1)
                        _errorMessages.Add(ErrorMessage._singleContainerSelectionRequired);
                    else
                        _containerNo = _selectContainerListItem.FirstOrDefault().ContainerNo;
                }

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                _showsContainerHistoryUpdateModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BtnDownloadBookingList_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!VesselVoyage_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await DownloadBookingListAsync();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BtnSpecialContainerList_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();

                if (!VesselVoyage_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await CreateSpecialContainerListAsync();
                if (!_specialContainerList.Any())
                {
                    _showsErrorMessageModal = true;
                    _errorMessages.Add("スペシャルコンテナの情報が存在しません。");
                    return;
                }

                await CreateSpecialContainerListForCsvAsync();
                CreateSpecialContainerListHeader();
                await DownloadSpecialContainerListAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task NavigateInspectionRegisterScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                _containerInfoId = 0;

                if (!VesselVoyage_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                if (_selectedListType == SelectedListType.Booking_List)
                {
                    if (!_selectBookingContainerListItem.Any())
                    {
                        _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    }
                    else
                    {
                        _containerInfoId = _selectBookingContainerListItem.FirstOrDefault().ContainerInfoId;
                        _bookingId = _selectBookingListItem.FirstOrDefault().BookingId;
                    }
                }
                else
                {
                    if (!_selectContainerListItem.Any())
                    {
                        _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    }
                    else if (_selectContainerListItem.Count > 1)
                    {
                        _errorMessages.Add(ErrorMessage._singleContainerSelectionRequired);
                    }
                    else
                    {
                        _containerInfoId = _selectContainerListItem.FirstOrDefault().ContainerInfoId;
                        _bookingId = _selectContainerListItem.FirstOrDefault().BookingId;
                    }
                }

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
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

        private async ValueTask CreateSpecialContainerListAsync()
        {
            _specialContainerList.Clear();
            _specialContainerList = await MstContainerQueryService.FetchExportSpecialContainerAsync(PortScheduleId, _operatorCd);
        }

        private async ValueTask CreateSpecialContainerListForCsvAsync()
        {
            var mstPortSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
            var msmVessel = _vessels.Find(x => x.VesselCd == mstPortSchedule.VesselCd);

            if (msmVessel == null)
                msmVessel = new MsmVessel();

            foreach (var mstContainer in _specialContainerList)
            {
                var yotWorkResult = await YotWorkResultQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                var mstBooking = await MstBookingQueryService.FetchByBookingIdAsync(Convert.ToInt32(mstContainer.BookingId));
                var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstContainer.ShippingCd ?? "");

                if (yotWorkResult == null)
                    yotWorkResult = new YotWorkResult();

                if (mstBooking == null)
                    mstBooking = new MstBooking();

                if (mstPermission == null)
                    mstPermission = new MstPermission();

                var baseStatus = "E";
                var actualTimeofDepartureDate = "";
                var actualTimeofDepartureTime = "";
                var externalStowagePosition = "";
                var duplicateStowagePositionSequence = "";
                var externalYardLocation = "";
                var yardOutDate = "";
                var yardOutTime = "";
                var yardInDate = "";
                var yardInTime = "";
                var reDeliveryFlag = "";
                var yardOutXDate = "";
                var yardOutXTime = "";
                var inStackingYardCode = "";

                if (mstContainer.ImpOrExp == 1)
                    baseStatus = "I";

                if (mstContainer.ImpOrExp == 2)
                    baseStatus = "X";

                if (yotWorkResult.OperationCd == "DS")
                {
                    externalYardLocation = yotWorkResult.LocationTo;
                    yardInDate = yotWorkResult?.WorkEndDt?.ToString("yyyy/MM/dd") ?? "";
                    yardInTime = yotWorkResult?.WorkEndDt?.ToString("HH:m:ss") ?? "";
                }

                if (yotWorkResult.OperationCd == "LD")
                {
                    externalYardLocation = yotWorkResult.LocationFrom;
                    yardOutDate = yotWorkResult?.WorkEndDt?.ToString("yyyy/MM/dd") ?? "";
                    yardOutTime = yotWorkResult?.WorkEndDt?.ToString("HH:m:ss") ?? "";
                }

                if (!string.IsNullOrWhiteSpace(externalYardLocation))
                    inStackingYardCode = "RC2";

                var specialContainerListOutput = new SpecialContainerListOutput
                {
                    BaseStatus = baseStatus,
                    OutCycleVesselCode = msmVessel.VesselCd,
                    Callsign = msmVessel.CallSign ?? "",
                    TerminalVesselName = msmVessel.VesselNmJpn ?? "",
                    OutCycleVoyageNo = mstContainer.VoyageNo ?? "",
                    OutCycleCallingSequence = "0",
                    ActualTimeofDepartureDate = actualTimeofDepartureDate,
                    ActualTimeofDepartureTime = actualTimeofDepartureTime,
                    ContainerOperator = mstContainer.ShippingCd ?? "",
                    OperatorName = msmShippingLine?.ShippingNmEng ?? "",
                    StackingYardCode = mstContainer.YardLocation ?? "",
                    PlaceofReceipt = mstContainer.ReturnPlaceCd ?? "",
                    VesselDischargingPort1 = mstPortSchedule.PriorPortCd ?? "",
                    PlaceofDelivery = mstContainer.PickupPlaceCd ?? "",
                    ContainerNo = mstContainer.ContainerNo ?? "",
                    ContainerSize = mstContainer.ContainerSize ?? "",
                    ContainerType = mstContainer.ContainerType ?? "",
                    ContainerHeight = mstContainer.ContainerHeight ?? "",
                    FullEmpty = mstContainer.FreightformCd ?? "",
                    ContainerGrossWeight = mstContainer.GrossWeight.ToString() ?? "",
                    ContainerSealNo = mstContainer.Seal1 ?? "",
                    ExternalStowagePosition = externalStowagePosition ?? "",
                    DuplicateStowagePositionSequence = duplicateStowagePositionSequence,
                    ExternalYardLocation = externalYardLocation ?? "",
                    YardOutDate = yardOutDate,
                    YardOutTime = yardOutTime,
                    YardInDate = yardInDate,
                    YardInTime = yardInTime,
                    SetTemperature = GetSpecialContainerSetReeferTemp(mstContainer),
                    VentilationFlag = mstContainer.VentilatorOpeningDiv?.ToString() ?? "",
                    Imdg1 = mstContainer.DangerImdg1 ?? "",
                    Imdg2 = mstContainer.DangerImdg2 ?? "",
                    Imdg3 = mstContainer.DangerImdg3 ?? "",
                    UnNo1 = mstContainer.DangerUn1 ?? "",
                    UnNo2 = mstContainer.DangerUn2 ?? "",
                    UnNo3 = mstContainer.DangerUn3 ?? "",
                    OutofGaugeForward = mstContainer.OverLengthFront.ToString() ?? "",
                    OutofGaugeAfter = mstContainer.OverLengthAfter.ToString() ?? "",
                    OutofGaugeLeft = mstContainer.OverWideLeft.ToString() ?? "",
                    OutofGaugeRight = mstContainer.OverWideRight.ToString() ?? "",
                    OutofGaugeHeight = mstContainer.OverTop.ToString() ?? "",
                    ContainerRemarks = mstContainer.Remarks ?? "",
                    ReDeliveryFlag = reDeliveryFlag,
                    YardOutXDate = yardOutXDate,
                    YardOutXTime = yardOutXTime,
                    BookingNoMemo = mstBooking.BookingNo ?? "",
                    TsumiPermissionDate = mstPermission?.PermitDate?.ToString("yyyy/MM/dd") ?? "",
                    TsumiPermissionNo = mstPermission?.PermitNo ?? "",
                    LoadedDate = yotWorkResult?.WorkEndDt?.ToString("yyyy/MM/dd") ?? "",
                    LoadedDateTime = yotWorkResult?.WorkEndDt?.ToString("HH:m:ss") ?? "",
                    ShipperMemo = mstContainer.ShippingCd,
                    BookingRemark = mstBooking.Remarks ?? "",
                    InStackingYardCode = inStackingYardCode,
                    InStackingYardLocation = externalYardLocation ?? "",
                    SocFlg = mstContainer.IsSoc == true ? "Y" : "",
                    EmptyYardInDate = yotWorkResult?.WorkEndDt?.ToString("yyyy/MM/dd") ?? "",
                    EmptyYardInTime = yotWorkResult?.WorkEndDt?.ToString("HH:m:ss") ?? "",
                    Sd = !string.IsNullOrEmpty(mstContainer.RankCd) ? mstContainer.RankCd.Substring(0, 1) : "",
                };
                _csvSpecialContainerList.Add(specialContainerListOutput);
            }
        }

        private string GetSpecialContainerSetReeferTemp(MstContainer mstContainer)
        {
            //スペシャルコンテナリストの「Set Temperature」は、実入RFコンテナ(MstContainer.SetReeferTemp 値あり)のみ出力する
            if (mstContainer.IsFull() && !string.IsNullOrWhiteSpace(mstContainer.SetReeferTemp))
                return mstContainer.SetReeferTemp;

            return "";
        }

        private void CreateSpecialContainerListHeader()
        {
            _csvSpecialContainerHeader.BaseStatus = "Base Status";
            _csvSpecialContainerHeader.OutCycleVesselCode = "Out-Cycle Vessel Code";
            _csvSpecialContainerHeader.Callsign = "Callsign";
            _csvSpecialContainerHeader.TerminalVesselName = "Terminal Vessel Name";
            _csvSpecialContainerHeader.OutCycleVoyageNo = "Out-Cycle Voyage No";
            _csvSpecialContainerHeader.OutCycleCallingSequence = "Out-Cycle Calling Sequence";
            _csvSpecialContainerHeader.ActualTimeofDepartureDate = "Actual Time of Departure";
            _csvSpecialContainerHeader.ActualTimeofDepartureTime = "Actual Time of Departure(Time)";
            _csvSpecialContainerHeader.ContainerOperator = "Container Operator";
            _csvSpecialContainerHeader.OperatorName = "Operator Name";
            _csvSpecialContainerHeader.StackingYardCode = "Stacking Yard Code";
            _csvSpecialContainerHeader.PlaceofReceipt = "Place of Receipt";
            _csvSpecialContainerHeader.VesselDischargingPort1 = "Vessel Discharging Port-1";
            _csvSpecialContainerHeader.PlaceofDelivery = "Place of Delivery";
            _csvSpecialContainerHeader.ContainerNo = "Container No";
            _csvSpecialContainerHeader.ContainerSize = "Container Size";
            _csvSpecialContainerHeader.ContainerType = "Container Type";
            _csvSpecialContainerHeader.ContainerHeight = "Container Height";
            _csvSpecialContainerHeader.FullEmpty = "Full/Empty";
            _csvSpecialContainerHeader.ContainerGrossWeight = "Container Gross Weight";
            _csvSpecialContainerHeader.ContainerSealNo = "Container Seal No";
            _csvSpecialContainerHeader.ExternalStowagePosition = "External Stowage Position";
            _csvSpecialContainerHeader.DuplicateStowagePositionSequence = "Duplicate Stowage Position Sequence";
            _csvSpecialContainerHeader.ExternalYardLocation = "External Yard Location";
            _csvSpecialContainerHeader.YardOutDate = "Yard Out";
            _csvSpecialContainerHeader.YardOutTime = "Yard Out(Time)";
            _csvSpecialContainerHeader.YardInDate = "Yard-In";
            _csvSpecialContainerHeader.YardInTime = "Yard-In(Time)";
            _csvSpecialContainerHeader.SetTemperature = "Set Temperature";
            _csvSpecialContainerHeader.VentilationFlag = "Ventilation Flag";
            _csvSpecialContainerHeader.Imdg1 = "IMDG Class-1";
            _csvSpecialContainerHeader.Imdg2 = "IMDG Class-2";
            _csvSpecialContainerHeader.Imdg3 = "IMDG Class-3";
            _csvSpecialContainerHeader.UnNo1 = "UN No-1";
            _csvSpecialContainerHeader.UnNo2 = "UN No-2";
            _csvSpecialContainerHeader.UnNo3 = "UN No-3";
            _csvSpecialContainerHeader.OutofGaugeForward = "Out of Gauge(Forward)";
            _csvSpecialContainerHeader.OutofGaugeAfter = "Out of Gauge(After)";
            _csvSpecialContainerHeader.OutofGaugeLeft = "Out of Gauge(Left)";
            _csvSpecialContainerHeader.OutofGaugeRight = "Out of Gauge(Right)";
            _csvSpecialContainerHeader.OutofGaugeHeight = "Out of Gauge(Height)";
            _csvSpecialContainerHeader.ContainerRemarks = "Container Remarks";
            _csvSpecialContainerHeader.ReDeliveryFlag = "ReDelivery Flag";
            _csvSpecialContainerHeader.YardOutXDate = "Yard-Out(X)";
            _csvSpecialContainerHeader.YardOutXTime = "Yard-Out(X) Time";
            _csvSpecialContainerHeader.BookingNoMemo = "Booking No Memo";
            _csvSpecialContainerHeader.TsumiPermissionDate = "Tsumi Permission Date";
            _csvSpecialContainerHeader.TsumiPermissionNo = "Tsumi Permission No";
            _csvSpecialContainerHeader.LoadedDate = "Loaded Date";
            _csvSpecialContainerHeader.LoadedDateTime = "Loaded Date(Time)";
            _csvSpecialContainerHeader.ShipperMemo = "Shipper Memo";
            _csvSpecialContainerHeader.BookingRemark = "Booking Remark";
            _csvSpecialContainerHeader.InStackingYardCode = "In Stacking Yard Code";
            _csvSpecialContainerHeader.InStackingYardLocation = "In Stacking Yard Location";
            _csvSpecialContainerHeader.SocFlg = "SOC Flag";
            _csvSpecialContainerHeader.EmptyYardInDate = "Empty Yard In Date";
            _csvSpecialContainerHeader.EmptyYardInTime = "Empty Yard In Time";
            _csvSpecialContainerHeader.Sd = "SD";

            _csvSpecialContainerList.Insert(0, _csvSpecialContainerHeader);
        }

        private async ValueTask DownloadSpecialContainerListAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                using var memoryStream = new MemoryStream();
                using var fileStream = new StreamWriter(memoryStream, Encoding.UTF8);

                foreach (var csvData in _csvSpecialContainerList)
                {
                    IEnumerable<string> values = csvData.GetType().GetProperties()
                        .Select(p => "\"" + p.GetValue(csvData)?.ToString() + "\"" ?? "");
                    fileStream.WriteLine(string.Join(',', values));
                }

                fileStream.Flush();
                memoryStream.Position = 0;

                var fileName = "スペシャルコンテナリスト.csv";
                await FileDownloader.DownloadAsync(memoryStream, fileName);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BtnVgmOutput_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _csvDataList.Clear();

                if (!VesselVoyage_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                if (!_bookingListItems.Any())
                {
                    _errorMessages.Add("Booking情報が存在しません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                await CreateContainerListForCsvAsync();
                CreateHeaderForCsv();
                await DownloadCsvFileAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DownloadCsvFileAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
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

                        var fileName = "VGMList.csv";
                        await FileDownloader.DownloadAsync(memoryStream, fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void CreateHeaderForCsv()
        {
            _csvHeader.ContainerNo = "コンテナNo.";
            _csvHeader.BookingNo = "Booking No.";
            _csvHeader.VGM_GrossWeight = "Verified Gross Mass";
            _csvHeader.KGS = "VGM Unit";

            _csvDataList.Insert(0, _csvHeader);
        }

        private async ValueTask CreateContainerListForCsvAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                foreach (var booking in _bookingListItems)
                {
                    var mstContainers = await MstContainerQueryService.FetchInManagementByBookingIdAsync(booking.BookingId);

                    foreach (var container in mstContainers)
                    {
                        VGMOutputList vgmData = new();
                        vgmData.ContainerNo = Convert.ToString(container.ContainerNo);
                        vgmData.BookingNo = Convert.ToString(booking.BookingNo);
                        vgmData.VGM_GrossWeight = !container.GrossWeight.HasValue ? "" : $"{container.GrossWeight}";
                        vgmData.KGS = "KGS";

                        _csvDataList.Add(vgmData);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task VesselSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VesselSelectBox_OnChangeAsync));

            try
            {
                ClearDisplayList();
                _impVoyages.Clear();
                _expVoyages.Clear();
                _route = new();
                _selectVesselVoyageListItem = new();
                _selectPortSchedule = new();
                _inputVesselCdBackColor = DefaultColor.BackColor;
                _operatorNmJpn = "";
                _vesselCd = "";
                _vesselName = "";
                _selectedImpVoyageNo = "";
                _selectedExpVoyageNo = "";

                if (string.IsNullOrWhiteSpace(e.Value.ToString())) return;

                _selectPortSchedule.VesselCd = e.Value.ToString();

                var vessel = _vessels.Find(x => x.VesselCd == (_selectPortSchedule.VesselCd ?? ""));
                if (vessel != null)
                {
                    _vesselCd = _selectPortSchedule.VesselCd;
                    _vesselName = !string.IsNullOrWhiteSpace(vessel.VesselNmEng) ? vessel.VesselNmEng : vessel.VesselNmJpn;
                }

                _impVoyages = _mstPortSchedules.Where(x => x.VesselCd == _selectPortSchedule.VesselCd).ToList();
                _expVoyages = _mstPortSchedules.Where(x => x.VesselCd == _selectPortSchedule.VesselCd).ToList();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(VesselSelectBox_OnChangeAsync));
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
                    _selectedImpVoyageNo = e.Value.ToString();

                    _selectedMstPortSchedules = _impVoyages
                        .Where(x => x.ImpVoyageNo == _selectedImpVoyageNo).ToList();

                    PortScheduleId = _selectedMstPortSchedules.Select(x => x.PortScheduleId).FirstOrDefault();
                    _selectPortSchedule.PortScheduleId = PortScheduleId;
                }

                await CheckBookingData(PortScheduleId);
                if (_errorMessages.Any()) return;

                await SelectPortScheduleAsync(PortScheduleId);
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
                    _inputContainerNo = "";
                    _expVoyageBackColor = DefaultColor.BackColor;
                    _selectedExpVoyageNo = e.Value.ToString();

                    _selectedMstPortSchedules = _expVoyages
                        .Where(x => x.ExpVoyageNo == _selectedExpVoyageNo).ToList();

                    PortScheduleId = _selectedMstPortSchedules.Select(x => x.PortScheduleId).FirstOrDefault();
                    _selectPortSchedule.PortScheduleId = PortScheduleId;
                }

                await CheckBookingData(PortScheduleId);
                if (_errorMessages.Any()) return;

                await SelectPortScheduleAsync(PortScheduleId);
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

        private async Task VesselVoyageSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!int.TryParse(e?.Value?.ToString(), out int value))
                    return;

                PortScheduleId = value;
                await SelectPortScheduleAsync(PortScheduleId);
                ClearDisplayList();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BtnSearch_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (_isSearchProcess) return;
                _isSearchProcess = true;
                _isSearchBtnDisabled = true;
                _inputBookingNo = "";
                _bookingNo = "";
                _inputContainerNo = "";

                ShowLoadingIcon();

                _bookingNo = "";
                _inputListNo = "";
                _selectedListNoItem = "";

                ResetInputItem();
                ValidateSearchSettings();
                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                ClearDisplayList();
                await SearchBookingListAsync();
                SelectedContainer();
            }
            catch (DataNotFoundException ex)
            {
                ClearDisplayList();
                _errorMessages.Add(ErrorMessage._searchBookingNotFound);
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

            Logger.WriteMethodFinished(_userName);
        }

        private async void BookingListItem_RowClickAsync(DataGridRowClickEventArgs<BookingListItem> selectedRow)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                BookingListItem previousItem = _selectBookingListItem.FirstOrDefault();
                if (previousItem is not null && selectedRow.Item.Equals(previousItem))
                {
                    _selectBookingListItem = new();
                    _selectBookingContainerListItem = new();
                    _bookingContainerListItems = new();
                }
                else
                {
                    _selectBookingListItem.Clear();
                    _selectBookingListItem.Add(selectedRow.Item);
                    await SetContainerListAsync();
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async void BookingContainerListItem_RowClickAsync(DataGridRowClickEventArgs<BookingContainerListItem> selectedRow)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                BookingContainerListItem previousItem = _selectBookingContainerListItem.FirstOrDefault();
                if (previousItem is not null && selectedRow.Item.Equals(previousItem))
                {
                    _selectBookingContainerListItem = new();
                }
                else
                {
                    _bookingContiner = selectedRow.Item;
                    _selectBookingContainerListItem.Clear();
                    _selectBookingContainerListItem.Add(selectedRow.Item);
                }
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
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

        private async Task BtnRemove_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!BookingList_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                if (await YotWorkResultQueryService.ContainsBookingContainerWorkResults(_bookingContainerListItems, _operatorCd))
                {
                    _errorMessages.Add("既に作業実績があるため、削除できません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BtnCYOpenSetting_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (IsBookingSelectAsync())
                {
                    _isBookingSelect = true;
                    _inputCyOpenDate = _selectBookingListItem.FirstOrDefault().CyOpenDate;

                    if (_inputCyOpenDate != null)
                        _inputCyOpenDateTextColor = DefaultColor.TextColor;
                }

                _showsCyOpenSettingModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        public async Task BtnSaveCyOpenDate_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    Logger.WriteMethodFinished(_userName);
                    return;
                }

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        public async Task BtnSaveRemarks_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!BookingList_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await SaveRemarksAsync();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    Logger.WriteMethodFinished(_userName);
                    return;
                }

                _showsRemarkReadingModal = false;
                _showsSavedMessageModal = true;
                await ReloadDisplayDataAsync();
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
                    var container = await MstContainerQueryService.FetchExportContainerByContainerNoAsync(containerNo);

                    var updatedContainer = new MstContainer
                    {
                        ContainerInfoId = container?.ContainerInfoId ?? 0,
                        Remarks = containerInfo.Remarks,
                        LastUpdatedByCd = _userName
                    };

                    await ContainerCommandService.RemarksSaveAsync(updatedContainer);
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

        private async ValueTask SaveBookingChangesAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                var mstBooking = new MstBooking
                {
                    BookingId = _selectBookingListItem.First().BookingId,
                    CyOpenDate = _inputCyOpenDate
                };

                await BookingCommandService.BookingInformationAsync(mstBooking, _userName);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task SaveAllBookingsAsync(int portScheduleId)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                var bookings = await MstBookingQueryService.FetchByPortScheduleIdAsync(portScheduleId);

                foreach (var booking in bookings)
                {
                    var mstBooking = new MstBooking
                    {
                        BookingId = booking.BookingId,
                        CyOpenDate = _inputCyOpenDate
                    };

                    await BookingCommandService.BookingInformationAsync(mstBooking, _userName);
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

        private bool IsBookingSelectAsync()
        {
            return _selectBookingListItem.Any();
        }

        private async Task NaccsCodeSelectBox_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                OpenNaccsModal();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void OpenNaccsModal()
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
                case "CLR":
                    OpenClrModal();
                    break;

                case "CYA":
                    OpenCyaModal();
                    break;

                case "CYC":
                    OpenCycModal();
                    break;

                case "CYO":
                    OpenCyoModal();
                    break;

                case "DCC":
                    OpenDccModal();
                    break;

                case "CCL":
                    OpenCclModal();
                    break;
            }
        }

        private void OpenClrModal()
        {
            if (!VesselVoyage_IsSelected())
            {
                _showsErrorMessageModal = true;
                return;
            }

            ValidateContainerForClr();

            if (_errorMessages.Any())
            {
                _showsErrorMessageModal = true;
                return;
            }

            _showsClrScreenModal = true;
        }

        private void ValidateContainerForClr()
        {
            var maxContainerCount = 1200;

            if (_selectedListType == SelectedListType.Booking_List)
            {
                if (_bookingContainerListItems?.Count > maxContainerCount)
                {
                    _errorMessages.Add("選択できるコンテナ数（最大1200本）を超えています。");
                    _showsErrorMessageModal = true;
                    return;
                }

                _containerInfoIdList = _bookingContainerListItems?.Select(c => Convert.ToInt32(c.ContainerInfoId)).ToList();
            }
            else
            {
                if (_selectContainerListItem?.Count > maxContainerCount)
                {
                    _errorMessages.Add("選択できるコンテナ数（最大1200本）を超えています。");
                    _showsErrorMessageModal = true;
                    return;
                }

                _containerInfoIdList = _selectContainerListItem.Select(c => Convert.ToInt32(c.ContainerInfoId)).ToList();
            }
        }

        private void OpenCyaModal()
        {
            ValidateBookingContainer();

            if (_errorMessages.Any())
            {
                _showsErrorMessageModal = true;
                return;
            }

            _showsCyaScreenModal = true;
        }

        private void OpenCycModal()
        {
            var maxContainerCount = 30;

            if (_selectedListType == SelectedListType.Booking_List)
            {
                if (!_bookingContainerListItems.Any())
                {
                    _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    _showsErrorMessageModal = true;
                    return;
                }

                if (_bookingContainerListItems.Count > maxContainerCount)
                {
                    _errorMessages.Add(ErrorMessage._containerSelection30MaximunRequiredCount);
                    _showsErrorMessageModal = true;
                    return;
                }

                _containerInfoIdList = _bookingContainerListItems.Select(c => Convert.ToInt32(c.ContainerInfoId)).ToList();
            }
            else
            {
                if (!_selectContainerListItem.Any())
                {
                    _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    _showsErrorMessageModal = true;
                    return;
                }

                if (_selectContainerListItem.Count > maxContainerCount)
                {
                    _errorMessages.Add(ErrorMessage._containerSelection30MaximunRequiredCount);
                    _showsErrorMessageModal = true;
                    return;
                }

                _containerInfoIdList = _selectContainerListItem.Select(c => Convert.ToInt32(c.ContainerInfoId)).ToList();
            }

            _showsCycModel = true;
        }

        private void OpenCyoModal()
        {
            ValidateBookingContainer();

            if (_errorMessages.Any())
            {
                _showsErrorMessageModal = true;
                return;
            }

            _showsCyoScreenModal = true;
        }

        private void ValidateBookingContainer()
        {
            _errorMessages.Clear();

            if (!_selectContainerListItem.Any())
            {
                _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                return;
            }
            else if (_selectContainerListItem.Count > 1)
            {
                _errorMessages.Add(ErrorMessage._singleContainerSelectionRequired);
                return;
            }
        }

        private void OpenDccModal()
        {
            _bookingIdList.Clear();

            if (_selectedListType == SelectedListType.Booking_List)
            {
                ValidateBooking();

                _bookingIdList = _selectBookingListItem.Select(x => x.BookingId).ToList();
            }
            else
            {
                ValidateContainer();

                _bookingIdList = _selectContainerListItem
                    .DistinctBy(x => x.BookingId)
                    .Select(x => x.BookingId.GetValueOrDefault())
                    .ToList();
            }

            if (_errorMessages.Any())
            {
                _showsErrorMessageModal = true;
                return;
            }

            _showsDccScreenModal = true;
        }

        private void ValidateContainer()
        {
            _errorMessages.Clear();

            if (!_selectContainerListItem.Any())
            {
                _errorMessages.Add("「コンテナ」を選択してください。");
                return;
            }

            _bookingIdList = _selectContainerListItem
                    .DistinctBy(x => x.BookingId)
                    .Select(x => x.BookingId.GetValueOrDefault())
                    .ToList();

            if (_bookingIdList.Count() > 5)
            {
                _errorMessages.Add("5Bookingまで選択可能です。");
                return;
            }

            var currentFrame = 0;

            foreach (var bookingId in _bookingIdList)
            {
                var containerInfo = _containers.FindByBookingId(bookingId).Where(c => !string.IsNullOrWhiteSpace(c.ContainerNo)).ToList();

                currentFrame += (int)Math.Ceiling(containerInfo.Count() / 200.0);

                if (currentFrame > 5)
                {
                    _errorMessages.Add("5Booking枠を超えています。");
                    return;
                }
            }
        }

        private void ValidateBooking()
        {
            _errorMessages.Clear();

            if (!_selectBookingListItem.Any())
            {
                _errorMessages.Add("「Booking」を選択してください。");
                return;
            }

            var currentFrame = (int)Math.Ceiling(_bookingContainerListItems.Count() / 200.0);

            if (currentFrame > 5)
            {
                _errorMessages.Add("5Booking枠を超えています。");
                return;
            }
        }

        private void OpenCclModal()
        {
            if (PortScheduleId == 0)
            {
                _errorMessages.Add(ErrorMessage._portScheduleSelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }

            _showsCclScreenModal = true;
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

        public async Task YesButton_OnClickAsync()
        {
            int portScheduleId = 0;
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (_isBookingSelect)
                {
                    await SaveBookingChangesAsync();
                }
                else
                {
                    portScheduleId = _selectVesselVoyageListItem.PortScheduleId;
                    await SaveAllBookingsAsync(portScheduleId);
                }

                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
                await ReloadDisplayDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        public async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (_standsByLoading)
                {
                    await ReloadDisplayDataAsync();
                }
                await Task.Run(() =>
                {
                    _naccsCodeValue = "";
                    _showsConfirmationModal = false;
                    _showsErrorMessageModal = false;
                    _showsSavedMessageModal = false;
                    _showsCyOpenSettingModal = false;
                    _showsClrScreenModal = false;
                    _showsDeleteConfirmationModal = false;
                    _showsDeletedMessageModal = false;
                    _standsByLoading = false;
                    _showsRemarkReadingModal = false;
                });
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        #endregion
        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await AuthenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private bool VesselVoyage_IsSelected()
        {
            _errorMessages.Clear();

            if (_selectPortSchedule.PortScheduleId == 0)
            {
                _inputVesselCdBackColor = DefaultColor.ErrorColor;
                _expVoyageBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「本船」と「輸出VOY」が選択されていません。");
                return false;
            }

            return true;
        }

        private bool BookingList_IsSelected()
        {
            _errorMessages.Clear();
            if (_selectBookingListItem.Any()) return true;

            _errorMessages.Add("「Booking」が選択されていません。");
            return false;
        }

        private bool BookingContainerList_IsSelected()
        {
            _errorMessages.Clear();
            if (_selectBookingContainerListItem.Any()) return true;

            _errorMessages.Add("「コンテナ」が選択されていません。");
            return false;
        }

        private async ValueTask SetBookingListAsync()
        {
            _selectBookingListItem = new List<BookingListItem>();
            _bookingListItems = new List<BookingListItem>();

            foreach (var mstBooking in _bookings)
            {
                var mstContainers = _selectVesselVoyageListItem.Containers.FindByBookingId(mstBooking.BookingId);
                var msmShippingLine = _msmShippingLines.FindByShippingCd(mstBooking.ShippingCd ?? "");

                var displayCount = mstContainers?.Count() ?? 0;
                var containerNoList = mstContainers?.FindContainerNoList();
                var deliveredCount = await CtstWorkResultQueryService.FetchByContainerNoAsync(containerNoList, _selectPortSchedule.VesselCd, _selectPortSchedule.ExpVoyageNo);

                var item = new BookingListItem
                {
                    PortScheduleId = mstBooking.PortScheduleId,
                    BookingId = mstBooking.BookingId,
                    BookingNo = mstBooking.BookingNo,
                    ShipperNm = mstBooking.ShipperNm,
                    Pot = mstBooking.Pot,
                    Pod = mstBooking.Pod,
                    Por = mstBooking.Por,
                    Pol = mstBooking.Pol,
                    FinalDestinationCd = mstBooking.FinalDestinationCd,
                    ForwarderNm = mstBooking.ForwarderNm,
                    CommodityNmJpn = mstBooking.CommodityNmJpn,
                    LdServiceCd = mstBooking.LdServiceCd,
                    DsServiceCd = mstBooking.DsServiceCd,
                    Remarks = mstBooking.Remarks,
                    ShippingCd = mstBooking.ShippingCd,
                    VesselCd = mstBooking.VesselCd,
                    VoyageNo = mstBooking.VoyageNo,
                    FreightformCd = mstBooking.FreightformCd,
                    UpdateDt = mstBooking.UpdateDt,
                    DisplayQuantity = displayCount,
                    DeliveredQuantity = deliveredCount,
                    NotYetDeliveredQuantity = displayCount - deliveredCount,
                    UnassignedQuantity = mstContainers?.FindUnassignedContainerNo() ?? 0,
                    ContainerInfoId = mstContainers?.FindContainerInfoId(),
                    ContainerNo = mstContainers?.FindContainerNo(),
                    BackColorShip = msmShippingLine?.BackColor,
                    TextColorShip = msmShippingLine?.TextColor,
                    CyOpenDate = mstBooking.CyOpenDate,
                    PermissionNo = mstBooking.PermissionNo,
                    PermissionDate = mstBooking.PermissionDate,
                    ForwarderCd = mstBooking.ForwarderCd,
                    OperatorNmJpn = mstBooking.OperatorNmJpn,
                    ConsigneeNm = mstBooking.ConsigneeNm,
                    VesselNmJpn = mstBooking.VesselNmJpn
                };
                _bookingListItems.Add(item);
            }

            _bookingListItems = _bookingListItems
                .OrderBy(b => b.ShippingCd)
                .ThenBy(b => b.BookingNo)
                .ToList();

            if (!string.IsNullOrWhiteSpace(_inputBookingNo) || !string.IsNullOrWhiteSpace(_bookingNo) || _updateBookingId > 0)
            {
                var bookingNo = !string.IsNullOrWhiteSpace(_inputBookingNo) ? _inputBookingNo : _bookingNo;

                var selectedBooking = _bookingListItems.SingleOrDefault(b => b.BookingNo == bookingNo);

                if (_updateBookingId > 0)
                    selectedBooking = _bookingListItems.SingleOrDefault(b => b.BookingId == _updateBookingId);

                if (selectedBooking is null) throw new DataNotFoundException();
                _selectBookingListItem.Add(selectedBooking);
            }
            else if (_bookingListItems.Any())
            {
                _selectBookingListItem.Add(_bookingListItems.FirstOrDefault());
            }
        }

        private async ValueTask SetContainerListAsync()
        {
            _bookingContainerListItems = new();
            _selectBookingContainerListItem = new();

            foreach (var bookingItem in _selectBookingListItem)
            {
                var mstContainers = _selectVesselVoyageListItem.Containers.FindByBookingId(bookingItem.BookingId);

                foreach (var mstContainer in mstContainers)
                {
                    var permission = _permissions.FetchExportPermissionAsync(mstContainer);
                    var naccsProcressFlgBackColor = GetNaccsProcessFlgBackColor(mstContainer.NaccsProcessFlg);
                    var containerShippingLine = _msmShippingLines.FindByShippingCd(mstContainer.ShippingCd);
                    var containerLocation = _containerLocationsList.FindByContainerNo(mstContainer.ContainerNo?.Trim());
                    var yardLocation = "";

                    if (!string.IsNullOrWhiteSpace(mstContainer.ContainerNo) && containerLocation != null && !string.IsNullOrWhiteSpace(containerLocation?.ContainerNo))
                        yardLocation = FindLocation(mstContainer.ContainerSize, containerLocation.Location?.Trim());

                    var item = new BookingContainerListItem
                    {
                        ContainerInfoId = mstContainer.ContainerInfoId,
                        ShippingCd = mstContainer.ShippingCd,
                        ContainerNo = mstContainer.ContainerNo,
                        ContainerSize = mstContainer.ContainerSize,
                        ContainerType = mstContainer.ContainerType,
                        FreightformCd = mstContainer.FreightformCd,
                        IsVan = mstContainer.VanFlg.GetValueOrDefault() == 1,
                        YardLocation = yardLocation,
                        CarrierJp = mstContainer.CarrierJp,
                        Movement = mstContainer.Movement,
                        Seal1 = mstContainer.Seal1,
                        BookingId = mstContainer.BookingId,
                        ForwarderCd = bookingItem.ForwarderCd,
                        HasManagementRights = mstContainer.ManagementFlg.GetValueOrDefault() == 1,
                        ConsigneeNm = bookingItem.ConsigneeNm,
                        ReexportPermissionNo = mstContainer.ReexportPermissionNo,
                        ReexportPermissionDate = mstContainer.ReexportPermissionDate,
                        DangerImdgFlg = !string.IsNullOrWhiteSpace(mstContainer.DangerImdg1 + mstContainer.DangerImdg2),
                        CurrentReeferTempFlg = !string.IsNullOrWhiteSpace(mstContainer.CurrentReeferTemp),
                        DisplayGrossWeight = mstContainer.GrossWeight,
                        PickDt = permission?.PickDt?.ToString("yyyy/MM/dd") ?? "",
                        NaccsCd = mstContainer.NaccsCd,
                        NaccsProcessFlgBackColor = naccsProcressFlgBackColor,
                        GateOutPlanDate = permission?.GateOutDate?.ToString("yyyy/MM/dd") ?? "",
                        GateInDate = permission?.GateInDate?.ToString("yyyy/MM/dd") ?? "",
                        PickupPlaceCdName = _terminals.FindByTerminalCdAndOperatorCd(mstContainer?.PickupPlaceCd, _operatorCd),
                        ReturnPlaceCdName = _terminals.FindByTerminalCdAndOperatorCd(mstContainer?.ReturnPlaceCd, _operatorCd),
                        BackColorShip = containerShippingLine?.BackColor ?? "",
                        TextColorShip = containerShippingLine?.TextColor ?? "",
                        NaccsProcessFlg = mstContainer.NaccsProcessFlg
                    };
                    _bookingContainerListItems.Add(item);
                }
            }

            _bookingContainerListItems = _bookingContainerListItems
                .OrderBy(b => b.ShippingCd)
                .ThenBy(b => b.ContainerNo)
                .ToList();

            if (!string.IsNullOrWhiteSpace(_inputContainerNo))
            {
                var selectedContainer = _bookingContainerListItems.Where(b => b?.ContainerNo != null && b.ContainerNo.Trim().EndsWith(_inputContainerNo.Trim())).ToList();
                if (selectedContainer is null) throw new DataNotFoundException();
                _selectBookingContainerListItem = selectedContainer.ToHashSet();
            }
            else if (_bookingContainerListItems.Any())
            {
                _selectBookingContainerListItem.Add(_bookingContainerListItems.FirstOrDefault());
            }
        }

        private async Task LoadInitialDataAsync()
        {
            await LoadMasterItemsAsync();
            await LoadDefaultItemsAsync();
        }

        private async Task LoadMasterItemsAsync()
        {
            _vessels = await MsmVesselQueryService.FetchAllAsync();
            _terminals = await MsmTerminalQueryService.FetchAllAsync();
            _msmRoutes = await MsmRouteQueryService.FetchAllAsync();
            _msmOperators = await MsmOperatorQueryService.FetchAllAsync();
        }

        private async Task LoadDefaultItemsAsync()
        {
            _iniMstPortSchedules = await CreatePortSchedulesAsync();
            _mstPortSchedules = _iniMstPortSchedules;

        }


        private async ValueTask LoadDisplayDataAsync()
        {
            if (PortScheduleId <= 0)
                return;

            try
            {
                _isSearchBtnDisabled = true;

                _selectPortSchedule = await MstPortScheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
                await CreateDisplayData(_selectPortSchedule);

                await CheckBookingData(PortScheduleId);
                if (_errorMessages.Any()) return;

                _containerLocationsList = await ToscsvYardmapQueryService.FetchYardContainer();
                ClearDisplayList();
                await SearchBookingListAsync();
                SelectedContainer();
            }
            catch (DataNotFoundException ex)
            {
                ClearDisplayList();
                _errorMessages.Add(ErrorMessage._searchBookingNotFound);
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

        private async ValueTask SelectPortScheduleAsync(int portScheduleId)
        {
            _selectVesselVoyageListItem = new();

            _selectPortSchedule = _mstPortSchedules.Find(v => v.PortScheduleId == portScheduleId) ?? new();

            if (_selectPortSchedule != null)
                await CreateDisplayData(_selectPortSchedule);
        }

        private async Task CreateDisplayData(MstPortschedule selectPortSchedule)
        {
            var vessel = _vessels.Find(x => x.VesselCd == (_selectPortSchedule.VesselCd ?? ""));
            if (vessel != null)
            {
                _vesselCd = _selectPortSchedule.VesselCd;
                _vesselName = !string.IsNullOrWhiteSpace(vessel.VesselNmEng) ? vessel.VesselNmEng : vessel.VesselNmJpn;
            }

            var bookingId = 0;

            _selectedExpVoyageNo = selectPortSchedule.ExpVoyageNo;
            _selectedImpVoyageNo = selectPortSchedule.ImpVoyageNo;
            _containers = await MstContainerQueryService.FetchExportAndTranshipVesselAsync(selectPortSchedule.PortScheduleId, _operatorCd, bookingId);
            _operator = await MsmOperatorQueryService.FetchByOperatorCdAsync(selectPortSchedule.OperatorCd);
            _operatorNmJpn = _msmOperators.FindOperatorNmJpnByOperatorCd(selectPortSchedule.OperatorCd);
            _selectVesselVoyageListItem = new VesselVoyageListItem(selectPortSchedule, vessel, _operator, _containers);
            _route = _msmRoutes.FindMsmRouteByRouteCd(selectPortSchedule.RoutesCd);

            await InvokeAsync(StateHasChanged);
        }

        private async ValueTask<List<MstPortschedule>> CreatePortSchedulesAsync()
        {
            var portSchedules = await MstPortscheduleQueryService.FetchExportPortscheduleAsync(_operatorCd);
            return portSchedules.FindByEtaFrontRear3MonthsBetween();
        }

        private async ValueTask SearchBookingListAsync()
        {
            await CreateDisplayData(_selectPortSchedule);
            await SearchRequiredDataList();
            await SetBookingListAsync();

            if (!_bookingListItems.Any())
            {
                _errorMessages.Add(string.Format("Booking情報が登録されていません。"));
                _showsErrorMessageModal = true;
                return;
            }

            await SetBookingContainerListAsync();

            if (_selectBookingListItem.Any())
                await SetContainerListAsync();

            await ScrollToPosition();
        }

        private async ValueTask ScrollToPosition()
        {
            if (_selectedListType == SelectedListType.Booking_List)
            {
                await InvokeAsync(StateHasChanged);
                await ScrollToBookingAndContainerNo(_selectBookingListItem?.FirstOrDefault()?.BookingNo, _selectBookingContainerListItem?.FirstOrDefault()?.ContainerNo);
                return;
            }

            if (!string.IsNullOrWhiteSpace(_inputBookingNo))
            {
                var matchingItems = _containerList
                    .Where(b => b.BookingNo == _inputBookingNo)
                    .OrderBy(x => x.BookingNo)
                    .ToList();

                if (!matchingItems.Any())
                {
                    ShowErrorMessage($"Booking NO.&nbsp;[{_inputBookingNo}]&nbsp;");
                    return;
                }

                _selectContainerListItem = matchingItems.ToHashSet();

                await InvokeAsync(StateHasChanged);
                await ScrollToBookingNo(_selectContainerListItem?.FirstOrDefault()?.BookingNo);
            }
            else if (!string.IsNullOrWhiteSpace(_inputContainerNo))
            {
                var matchingItems = _containerList
                    .Where(b => b?.ContainerNo != null && b.ContainerNo.Trim().EndsWith(_inputContainerNo.Trim()))
                    .OrderBy(x => x.ContainerNo)
                    .ToList();

                if (!matchingItems.Any())
                {
                    ShowErrorMessage($"コンテナNO.&nbsp;[{_inputContainerNo}]&nbsp;");
                    return;
                }

                _selectContainerListItem = matchingItems.ToHashSet();

                await InvokeAsync(StateHasChanged);
                await ScrollToContainerNo(_selectContainerListItem?.FirstOrDefault()?.ContainerNo);
            }
        }

        private async ValueTask ScrollToBookingAndContainerNo(string bookingNo, string containerNo)
        {
            if (!string.IsNullOrWhiteSpace(bookingNo))
                await ScrollToBookingNo(bookingNo);

            if (!string.IsNullOrWhiteSpace(containerNo))
                await ScrollToContainerNo(containerNo);
        }

        private async ValueTask ScrollToBookingNo(string? bookingNo)
        {
            if (!string.IsNullOrWhiteSpace(bookingNo))
                await ScrollPositioner.ScrollToBookingRow(bookingNo);
        }

        private async ValueTask ScrollToContainerNo(string? containerNo)
        {
            if (!string.IsNullOrWhiteSpace(containerNo))
                await ScrollPositioner.ScrollToContainerRow(containerNo);
        }

        private void ShowErrorMessage(string message)
        {
            _errorMessages.Add(AddErrorMessage(message));
            _showsErrorMessageModal = true;
        }

        private async ValueTask SearchRequiredDataList()
        {
            var containerInfoIds = _containers.CreateContainerInfoIdList();
            var portscheduleIds = _containers.DistinctByPortScheduleId();

            _bookings = await MstBookingQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
            var bookingIds = _bookings?.Select(x => (int?)x.BookingId)?.ToList() ?? new();

            _permissions = await MstPermissionQueryService.FetchExportPermissionListAsync(containerInfoIds, bookingIds, portscheduleIds);
            _msmShippingLines = await MsmShippingLineQueryService.FetchAllAsync();
            _inspections = await MstInspectionQueryService.FetchExportInspectionListAsync(PortScheduleId);
            _naccs = await MstNaccsQueryService.FetchExportNaccsListAsync(containerInfoIds, bookingIds, portscheduleIds);
        }

        private async ValueTask SetBookingContainerListAsync()
        {
            _containerList = new();

            foreach (var mstContainer in _containers)
            {
                var permission = _permissions.FetchExportPermissionAsync(mstContainer);
                var booking = _bookings.FindByBookingId(mstContainer.BookingId ?? 0);
                var naccsProcressFlgBackColor = GetNaccsProcessFlgBackColor(mstContainer.NaccsProcessFlg);
                var containerShippingLine = _msmShippingLines.FindByShippingCd(mstContainer.ShippingCd);
                var containerLocation = _containerLocationsList.FindByContainerNo(mstContainer.ContainerNo?.Trim());
                var naccs = _naccs.FetchNaccsErrorCdAsync(mstContainer);
                var inspection = _inspections.FetchInspectionNmAsync(mstContainer.ContainerInfoId);

                var yardLocation = "";

                if (!string.IsNullOrWhiteSpace(mstContainer.ContainerNo) && containerLocation != null && !string.IsNullOrWhiteSpace(containerLocation?.ContainerNo))
                    yardLocation = FindLocation(mstContainer.ContainerSize, containerLocation.Location?.Trim());

                if (booking == null) continue;

                var item = new BookingContainerListItem
                {
                    ReexportPermissionNo = mstContainer.ReexportPermissionNo,
                    ReexportPermissionDate = mstContainer.ReexportPermissionDate,
                    ContainerInfoId = mstContainer.ContainerInfoId,
                    ShippingCd = mstContainer.ShippingCd,
                    BookingNo = booking.BookingNo,
                    ContainerNo = mstContainer.ContainerNo,
                    ContainerSize = mstContainer.ContainerSize,
                    ContainerType = mstContainer.ContainerType,
                    ContainerHeight = mstContainer.ContainerHeight,
                    ListNo = mstContainer.ListNo?.Length > 3 ? mstContainer.ListNo?.Substring(0, 3) : mstContainer.ListNo,
                    IsVan = mstContainer.VanFlg.GetValueOrDefault() == 1,
                    YardLocation = yardLocation,
                    CarrierJp = mstContainer.CarrierJp,
                    Movement = mstContainer.Movement,
                    Seal1 = mstContainer.Seal1,
                    ConsigneeNm = booking.ConsigneeNm,
                    BookingId = mstContainer.BookingId,
                    DangerImdgFlg = !string.IsNullOrWhiteSpace(mstContainer.DangerImdg1 + mstContainer.DangerImdg2),
                    CurrentReeferTempFlg = !string.IsNullOrWhiteSpace(mstContainer.CurrentReeferTemp),
                    DisplayGrossWeight = mstContainer.GrossWeight,
                    PickDt = permission?.PickDt?.ToString("yyyy/MM/dd") ?? "",
                    NaccsCd = mstContainer.NaccsCd,
                    NaccsProcessFlgBackColor = naccsProcressFlgBackColor,
                    GateOutPlanDate = permission?.GateOutDate?.ToString("yyyy/MM/dd") ?? "",
                    GateInDate = permission?.GateInDate?.ToString("yyyy/MM/dd") ?? "",
                    PickupPlaceCdName = _terminals.FindTerminalNmJpnByTerminalTypeAndCd(2, mstContainer.PickupPlaceCd),
                    ReturnPlaceCdName = _terminals.FindTerminalNmJpnByTerminalTypeAndCd(1, mstContainer.ReturnPlaceCd),
                    HasManagementRights = mstContainer.ManagementFlg.GetValueOrDefault() == 1,
                    ForwarderCd = booking.ForwarderCd,
                    BackColorShip = containerShippingLine?.BackColor ?? "",
                    TextColorShip = containerShippingLine?.TextColor ?? "",
                    Pol = booking.Pol,
                    Pod = booking.Pod,
                    FreightformCd = mstContainer.FreightformCd,
                    IsDangerous = mstContainer.DangerFlg.GetValueOrDefault() == 1,
                    DangerImdg1 = mstContainer.DangerImdg1 ?? "",
                    DangerImdg2 = mstContainer.DangerImdg2 ?? "",
                    DangerImdg3 = mstContainer.DangerImdg3 ?? "",
                    DangerImdg4 = mstContainer.DangerImdg4 ?? "",
                    DangerImdg5 = mstContainer.DangerImdg5 ?? "",
                    DangerUn1 = mstContainer.DangerUn1 ?? "",
                    DangerUn2 = mstContainer.DangerUn2 ?? "",
                    DangerUn3 = mstContainer.DangerUn3 ?? "",
                    DangerUn4 = mstContainer.DangerUn4 ?? "",
                    DangerUn5 = mstContainer.DangerUn5 ?? "",
                    DeleteFlg = mstContainer.DeleteFlg,
                    GrossWeight = mstContainer.GrossWeight,
                    AsDryFlg = mstContainer.AsDryFlg,
                    OverSizeFlg = mstContainer.OverSizeFlg,
                    SetReeferTempUnit = FindSetReeferTempUnit(mstContainer),
                    NaccsProcessFlg = mstContainer.NaccsProcessFlg,
                    CommodityNmJpn = booking.CommodityNmJpn,
                    FinalDestinationCd = booking.FinalDestinationCd,
                    GateOutReceptDate = permission?.GateOutReceptDate?.ToString("yyyy/MM/dd") ?? "",
                    EpPermitFlg = permission?.EpPermitFlg.GetValueOrDefault() == 1,
                    GateInReceptDate = permission?.GateInReceptDate?.ToString("yyyy/MM/dd") ?? "",
                    LdListDate = permission?.LdListDate?.ToString("yyyy/MM/dd") ?? "",
                    LdListNo = permission?.LdListNo,
                    NaccsErrorCd = naccs?.NaccsErrorCd,
                    InspectionNm = $"{inspection?.InspectionNm} {inspection?.InspectionDate.ToString("yyyy/MM/dd")}",
                    Quantity = booking?.Quantity,
                    PackageCd = booking?.PackageCd,
                    ImpVoyageNo = _selectedImpVoyageNo,
                    Remarks = mstContainer.Remarks
                };

                _containerList.Add(item);
            }

            _containerList = _containerList.OrderBy(b => b.ContainerNo).ToList();
        }

        private string? FindSetReeferTempUnit(MstContainer container)
        {
            var setReeferTempUnit = "";

            var setReeferUnit = container.SetReeferUnit == 0 ? "C" : "F";

            if (!string.IsNullOrWhiteSpace(container.SetReeferTemp))
                setReeferTempUnit = string.Concat(container.SetReeferTemp, " ", setReeferUnit);

            return setReeferTempUnit;
        }

        private async ValueTask<int> FindPortScheduleIdByBookingNoAsync()
        {
            string bookingNo = "";
            string containerNoOrBookingNo = "";
            var bookings = new List<MstBooking>();

            var portSchedules = await MstPortScheduleQueryService.FindByEtaDateUsualRangeAsync();

            if (!string.IsNullOrWhiteSpace(_inputContainerNo))
            {
                bookingNo = await FindBookingListByContainerNoAsync();
                containerNoOrBookingNo = string.Format("コンテナNO.&nbsp;[{0}]&nbsp;", _inputContainerNo);
            }

            if (!string.IsNullOrWhiteSpace(bookingNo))
            {
                _bookingNo = bookingNo;
            }
            else
            {
                _bookingNo = _inputBookingNo;
                containerNoOrBookingNo = string.Format("BOOKING NO.&nbsp;[{0}]&nbsp;", _inputBookingNo);
            }

            if (string.IsNullOrWhiteSpace(_bookingNo))
            {
                return 0;
            }
            else
            {
                bookings = _bookings.FindBookingListByBookingNo(_bookingNo);

                if (!bookings.Any())
                {
                    bookings = await MstBookingQueryService.FetchByBookingNoAndOperatorCdsync(_bookingNo, _operatorCd);

                    if (!bookings.Any())
                    {
                        var value = string.Format("BOOKING NO.&nbsp;[{0}]&nbsp;", _bookingNo);
                        _errorMessages.Add(AddErrorMessage(value));
                        return 0;
                    }
                }
            }

            var portScheduleIdList = bookings.FindPortscheduleIdList();
            var porstScheduleList = await MstPortscheduleQueryService.FetchByPortscheduleIdListAsync(portScheduleIdList);

            var currentDateTime = DateTime.Now;
            var mstPorstSchedule = porstScheduleList.FindFuturePortScheduleByEta(currentDateTime);

            if (mstPorstSchedule == null)
                mstPorstSchedule = porstScheduleList.FindPastPortScheduleByEta(currentDateTime);

            var portScheduleId = mstPorstSchedule.PortScheduleId;
            var selectPortSchedule = portSchedules.Find(v => v.PortScheduleId == portScheduleId);

            if (selectPortSchedule == null)
            {
                if (PortScheduleId != portScheduleId)
                {
                    _selectPortSchedule = new();
                    ClearDisplayData();

                    ClearDisplayList();
                    _errorMessages.Add(AddErrorMessage(containerNoOrBookingNo));
                    return 0;
                }

                _selectPortSchedule = mstPorstSchedule;
            }
            else
            {
                _selectPortSchedule = selectPortSchedule;
            }

            return mstPorstSchedule.PortScheduleId;
        }

        private void ClearDisplayData()
        {
            _selectVesselVoyageListItem.Containers.Clear();
        }

        private async ValueTask<string> FindBookingListByContainerNoAsync()
        {
            List<MstContainer> mstContainerList = new();
            var bookingNo = "";

            var portSchedules = await MstPortScheduleQueryService.FindByEtaDateUsualRangeAsync();

            if (!string.IsNullOrWhiteSpace(_inputContainerNo))
            {
                var container = _containers.FindMstContainerByContainerNo(_inputContainerNo);

                if (container is null)
                {
                    mstContainerList = await MstContainerQueryService.FetchExportContainerByContainerNoAndOperatorCdAsync(portSchedules, _inputContainerNo, _operatorCd);

                    var targetPortSchedule = portSchedules.FindPastPortScheduleByLatestEta(mstContainerList);

                    if (targetPortSchedule is null)
                    {
                        var value = string.Format("コンテナNO.&nbsp;[{0}]&nbsp;", _inputContainerNo);
                        _errorMessages.Add(AddErrorMessage(value));
                        return "";
                    }

                    container = await MstContainerQueryService.FetchExportContainerByPortscheduleIdAndOperatorCdAsync(targetPortSchedule.PortScheduleId, _inputContainerNo, _operatorCd);
                }

                if (container != null && container.BookingId.HasValue)
                {
                    var booking = await MstBookingQueryService.FetchByBookingIdAsync(container.BookingId.Value);
                    bookingNo = booking?.BookingNo ?? "";
                }
            }

            return bookingNo;
        }

        private async ValueTask DownloadBookingListAsync()
        {
            var csvDataList = new List<CSVBookingList> { CSVBookingList.GenerateHeader, };
            var now = DateTime.Now.ToString("yyyy/MM/dd");
            var containers = _selectVesselVoyageListItem.Containers;

            foreach (var container in containers)
            {
                var booking = await MstBookingQueryService.FetchByBookingIdAsync(container.BookingId ?? 0);

                csvDataList.Add(new(
                    DownloadDate: now,
                    // TODO VesselNmJpnだと空欄が多いが、VesselCdでなくて良いか？
                    VesselNm: booking?.VesselNmJpn ?? "",
                    VoyageNo: booking?.VoyageNo ?? "",
                    Eta: _selectVesselVoyageListItem?.Eta == null ? "" : $"{_selectVesselVoyageListItem.Eta:yyyy/MM/dd}",
                    Etd: _selectVesselVoyageListItem?.Etd == null ? "" : $"{_selectVesselVoyageListItem.Etd:yyyy/MM/dd}",
                    CyCutDate: _selectVesselVoyageListItem?.CyCutDate == null ? "" : $"{_selectVesselVoyageListItem.CyCutDate:yyyy/MM/dd}",
                    ShippingCd: booking?.ShippingCd ?? "",
                    BookingNo: booking?.BookingNo ?? "",
                    FreightformCd: booking?.FreightformCd ?? "",
                    ConsigneeNm: booking?.ConsigneeNm ?? "",
                    CommodityNmJpn: booking?.CommodityNmJpn ?? "",
                    LdServiceCd: booking?.LdServiceCd ?? "",
                    ForwarderNm: booking?.ForwarderNm ?? "",
                    Por: booking?.Por ?? "",
                    Pol: booking?.Pol ?? "",
                    Pot: booking?.Pot ?? "",
                    Pod: booking?.Pod ?? "",
                    FinalDestinationCd: booking?.FinalDestinationCd ?? "",
                    Remarks: booking?.Remarks ?? "",
                    ContainerNo: container.ContainerNo ?? "",
                    ContainerSize: container.ContainerSize ?? "",
                    ContainerType: container.ContainerType ?? "",
                    ContainerHeight: container.ContainerHeight ?? ""
                ));
            }
            await DownloadCsvFileAsync(csvDataList, "BookingList.csv");
        }

        private async ValueTask DownloadCsvFileAsync(IEnumerable<CSVBookingList> csvDataList, string fileName)
        {
            using var memoryStream = new MemoryStream();
            using var fileStream = new StreamWriter(memoryStream, Encoding.UTF8);

            foreach (var csvData in csvDataList)
            {
                IEnumerable<string> values = csvData.GetType().GetProperties()
                    .Select(p => "\"" + p.GetValue(csvData)?.ToString() + "\"" ?? "");
                fileStream.WriteLine(string.Join(',', values));
            }

            fileStream.Flush();
            memoryStream.Position = 0;
            await FileDownloader.DownloadAsync(memoryStream, fileName);
        }

        private static string ShowVesselVoyage(MstPortschedule? item)
            => (item?.VesselCd is null) ? PLACEHOLDER_COMBO : item.VesselCd;

        private static string ShowExportVoyage(MstPortschedule? item)
            => (item?.ExpVoyageNo is null) ? PLACEHOLDER_COMBO : item.ExpVoyageNo;

        private async ValueTask ReloadDisplayDataAsync()
        {
            await Task.Run(() =>
            {
                _showsEditModal = false;
                _showsCreateModal = false;
                _showsBookingContainerChangeModal = false;
            });

            await LoadDisplayDataAsync();
            await SetContainerListAsync();

            _updateBookingId = 0;
            await InvokeAsync(StateHasChanged);
        }

        private void ClearDisplayList()
        {
            _bookingListItems = new();
            _selectBookingListItem = new();
            _bookingContainerListItems = new();
            _containerList = new();
            _selectBookingContainerListItem = new();
            _selectContainerListItem = new();
            _showsBookingVesselChangeModal = false;
        }

        private void ValidateSearchSettings()
        {
            _errorMessages.Clear();

            if (_selectPortSchedule.VesselCd == null)
            {
                _inputVesselCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("[本船]を選択してください。");
            }

            if (string.IsNullOrWhiteSpace(_selectedExpVoyageNo))
            {
                _expVoyageBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("[輸出VOY]を選択してください。");
            }

            /*if (_selectPortSchedule.PortScheduleId == 0)
            {
                _inputVesselCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("[本船]を選択してください。");
            }*/
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private void ShowBookingNoLoadingIcon() => _showsBookingNoLoadingIcon = true;

        private void HideBookingNoLoadingIcon() => _showsBookingNoLoadingIcon = false;

        private void ShowContainerNoLoadingIcon() => _showsContainerNoLoadingIcon = true;

        private void HideContainerNoLoadingIcon() => _showsContainerNoLoadingIcon = false;

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add(ErrorMessage._unexpectedException);
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private async Task EnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                if (_isSearchProcess) return;
                _isSearchProcess = true;

                ShowLoadingIcon();

                ValidateSearchSettings();
                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                ClearDisplayList();
                await SearchBookingListAsync();

                if (_errorMessages.Any())
                    return;
            }
            catch (DataNotFoundException ex)
            {
                ClearDisplayList();
                _errorMessages.Add(ErrorMessage._searchBookingNotFound);
                _showsErrorMessageModal = true;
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
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BtnBookingNoSearch_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ShowBookingNoLoadingIcon();
                _isSearchBtnDisabled = true;

                _inputContainerNo = "";
                _inputListNo = "";
                _selectedListNoItem = "";

                ResetInputItem();

                if (string.IsNullOrWhiteSpace(_inputBookingNo))
                {
                    _inputBookingNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._bookingNoInputRequired);
                    _showsErrorMessageModal = true;
                    return;
                }

                await DataPrepareForBookingNo();
            }
            catch (DataNotFoundException ex)
            {
                ClearDisplayList();
                _errorMessages.Add(ErrorMessage._searchBookingNotFound);
                _showsErrorMessageModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideBookingNoLoadingIcon();
                _isSearchBtnDisabled = false;
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DataPrepareForBookingNo()
        {
            if (string.IsNullOrWhiteSpace(_inputBookingNo))
                return;

            _inputBookingNo = _inputBookingNo?.Trim().ToString();
            if (_selectedListType == SelectedListType.Booking_List)
                await HandleBookingListTypeAsync();
            else
                await HandleContainerListTypeAsync();
        }

        private async ValueTask HandleBookingListTypeAsync()
        {
            if (!_bookingListItems.Any())
            {
                await FindDataAsync();
                return;
            }

            _selectBookingListItem.Clear();
            _selectContainerListItem.Clear();

            var target = _bookingListItems.FirstOrDefault(x => x.BookingNo == _inputBookingNo);

            if (target is null)
            {
                await FindDataAsync();
                return;
            }

            _selectBookingListItem.Add(target);
            await SetContainerListAsync();
            await ScrollToPosition();
        }

        private async ValueTask HandleContainerListTypeAsync()
        {
            if (!_containerList.Any())
            {
                await FindDataAsync();
                return;
            }

            _selectContainerListItem.Clear();

            var matchingItems = _containerList
                .Where(x => x.BookingNo == _inputBookingNo)
                .ToHashSet();

            if (!matchingItems.Any())
            {
                await FindDataAsync();
                return;
            }

            _selectContainerListItem = matchingItems;
            await ScrollToPosition();
        }

        private async ValueTask FindDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                PortScheduleId = await FindPortScheduleIdByBookingNoAsync();

                if (PortScheduleId == 0)
                {
                    ClearDisplayList();
                    ClearDisplayData();
                    _showsErrorMessageModal = true;
                    return;
                }

                await CreateDisplayData(_selectPortSchedule);
                await SearchBookingListAsync();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ResetInputItem()
        {
            _errorMessages.Clear();
            _inputBookingNoBackColor = DefaultColor.BackColor;
            _inputContainerNoBackColor = DefaultColor.BackColor;
            _inputVesselCdBackColor = DefaultColor.BackColor;
            _listNoBackColor = DefaultColor.BackColor;
        }

        private async Task BtnContainerNoSearch_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ShowContainerNoLoadingIcon();
                _isSearchBtnDisabled = true;

                _inputBookingNo = "";
                _inputListNo = "";
                _selectedListNoItem = "";

                ResetInputItem();

                if (string.IsNullOrWhiteSpace(_inputContainerNo))
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._containerNoInputRequired);
                    _showsErrorMessageModal = true;
                    return;
                }

                await DataPrepareForContainerNo();
            }
            catch (DataNotFoundException ex)
            {
                ClearDisplayList();
                _errorMessages.Add(ErrorMessage._searchContainerNotFound);
                _showsErrorMessageModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideContainerNoLoadingIcon();
                _isSearchBtnDisabled = false;
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DataPrepareForContainerNo()
        {
            _inputContainerNo = _inputContainerNo?.Trim().ToString();

            if (_selectedListType == SelectedListType.Booking_List)
            {
                if (_bookingListItems.Any())
                {
                    _selectBookingContainerListItem.Clear();
                    _selectBookingListItem.Clear();
                    _selectContainerListItem.Clear();

                    var targetContainerItem = _bookingContainerListItems.Where(x => x?.ContainerNo != null && x.ContainerNo.Trim().EndsWith(_inputContainerNo.Trim())).FirstOrDefault();
                    var targetBookingItem = _bookingListItems.Where(x => x.BookingNo == targetContainerItem?.BookingNo).FirstOrDefault();

                    if (targetContainerItem is null || targetBookingItem is null)
                    {
                        await FindDataAsync();
                    }
                    else
                    {
                        _selectBookingContainerListItem.Add(targetContainerItem);
                        _selectBookingListItem.Add(targetBookingItem);
                        await ScrollToPosition();
                    }
                }
                else
                {
                    await FindDataAsync();
                }
            }
            else
            {
                if (_containerList.Any())
                {
                    _selectContainerListItem.Clear();

                    var targetContainerItem = _containerList.Where(x => x?.ContainerNo != null && x.ContainerNo.Trim().EndsWith(_inputContainerNo.Trim())).ToHashSet();

                    if (!targetContainerItem.Any())
                    {
                        await FindDataAsync();
                    }
                    else
                    {
                        _selectContainerListItem = targetContainerItem;
                        await ScrollToPosition();
                    }
                }
                else
                {
                    await FindDataAsync();
                }
            }
        }

        private async Task CyOpenDate_OnChangeAsync(ChangeEventArgs e)
        {
            _inputCyOpenDateTextColor = DefaultColor.DateEmptyTextColor;
            _inputCyOpenDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _inputCyOpenDate = Convert.ToDateTime(e.Value);
            _inputCyOpenDateTextColor = DefaultColor.TextColor;
        }

        private async Task ReadExcel_OnChangeAsync(InputFileChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _containerInformationList = new();
                _SelectedContainerInformationList = new();
                _errorMessages.Clear();

                await ReadExcelAsync(e.File);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask ReadExcelAsync(IBrowserFile file)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                var containerInformationList = await _excelReader.ReadAll(file);

                var fileName = file.Name;
                _fileName = fileName;

                var bookingContainerNos = _containerList.Select(b => b.ContainerNo).ToList();

                if (!containerInformationList.Any())
                {
                    _errorMessages.Add("コンテナ情報が設定されていません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                foreach (var container in containerInformationList)
                {
                    if (!(bookingContainerNos.Contains(container.ContainerNo)))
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
                var mstContainer = await MstContainerQueryService.FetchExportContainerByContainerNoAsync(item.ContainerNo);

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

        public async Task BookingPlusButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (!VesselVoyage_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                _showsCreateModal = true;

            }
            catch (ArgumentException ex)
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

        public async Task BookingMinusButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (!BookingList_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                //コンテナが存在する場合はBooking削除不可
                foreach (var booking in _selectBookingListItem)
                {
                    if (booking.DisplayQuantity > 0)
                    {
                        _errorMessages.Add("コンテナ情報が存在するため、削除できません。");
                        _showsErrorMessageModal = true;
                        return;
                    }
                }

                if (await YotWorkResultQueryService.ContainsBookingContainerWorkResults(_bookingContainerListItems, _operatorCd))
                {
                    _errorMessages.Add("既に作業実績があるため、削除できません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                await Task.Run(() =>
                {
                    _showsDeleteConfirmationModal = true;
                });
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        public async Task BookingTrigleButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (!BookingList_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                _updateBookingId = _selectBookingListItem.FirstOrDefault().BookingId;
                _showsEditModal = true;

            }
            catch (ArgumentException ex)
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

        private async Task YesForDeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await BookingDeleteTransaction.ExecuteAsync(_selectBookingListItem.First(), _userName);
                _showsConfirmationModal = false;
                _showsDeleteConfirmationModal = false;
                _showsDeletedMessageModal = true;
                _standsByLoading = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void CancelButtonCallBack()
        {
            _showsBookingVesselChangeModal = false;
            _showsCyaScreenModal = false;
            _showsCycModel = false;
            _showsCyoScreenModal = false;
            _showsDccScreenModal = false;
            _showsCclScreenModal = false;
            _showsClrScreenModal = false;
        }

        private async Task CloseInspectionRegisterModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                _showsNavigateInspectionRegisterModal = false;
                await LoadDisplayDataAsync();

                if (_selectedListType == SelectedListType.Booking_List)
                {
                    if (_bookingId != 0)
                        _selectBookingListItem = _bookingListItems.Where(x => x.BookingId == _bookingId).ToList();

                    await SetContainerListAsync();

                    if (_containerInfoId != 0)
                        _selectBookingContainerListItem = _bookingContainerListItems.Where(x => x.ContainerInfoId == _containerInfoId).ToHashSet();

                    await InvokeAsync(StateHasChanged);
                    await Task.Run(async () =>
                    {
                        await ScrollPositioner.ScrollToBookingRow(_selectBookingListItem?.FirstOrDefault()?.BookingNo);
                        await ScrollPositioner.ScrollToContainerRow(_selectBookingContainerListItem?.FirstOrDefault()?.ContainerNo);
                    });
                }
                else
                {
                    if (_containerInfoId != 0 && _bookingId != 0)
                        _selectContainerListItem = _containerList.Where(x => x.ContainerInfoId == _containerInfoId && x.BookingId == _bookingId).ToHashSet();

                    await InvokeAsync(StateHasChanged);
                    await Task.Run(async () =>
                    {
                        await ScrollPositioner.ScrollToContainerRow(_selectContainerListItem?.FirstOrDefault().ContainerNo);
                    });
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async Task ReloadForChangedContainerAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ReloadForChangedContainerAsync));
            try
            {
                _showsContainerInfoUpdateModal = false;
                await LoadDisplayDataAsync();

                if (_selectedListType == SelectedListType.Booking_List)
                {
                    if (_bookingId != 0)
                        _selectBookingListItem = _bookingListItems.Where(x => x.BookingId == _bookingId).ToList();

                    await SetContainerListAsync();

                    if (_containerInfoId != 0)
                        _selectBookingContainerListItem = _bookingContainerListItems.Where(x => x.ContainerInfoId == _containerInfoId).ToHashSet();

                    await InvokeAsync(StateHasChanged);
                    await Task.Run(async () =>
                    {
                        await ScrollPositioner.ScrollToBookingRow(_selectBookingListItem?.FirstOrDefault()?.BookingNo);
                        await ScrollPositioner.ScrollToContainerRow(_selectBookingContainerListItem?.FirstOrDefault()?.ContainerNo);
                    });
                }
                else
                {
                    if (_containerInfoId != 0 && _bookingId != 0)
                        _selectContainerListItem = _containerList.Where(x => x.ContainerInfoId == _containerInfoId && x.BookingId == _bookingId).ToHashSet();

                    await InvokeAsync(StateHasChanged);
                    await Task.Run(async () =>
                    {
                        await ScrollPositioner.ScrollToContainerRow(_selectContainerListItem?.FirstOrDefault().ContainerNo);
                    });
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ReloadForChangedContainerAsync));
        }

        private string CurrentSelectedContainerDataCountLabel
            => $"選択中：{_selectContainerListItem.Count}/{_containerList.Count}";

        private string CurrentSelectedBookingCountLabel
            => $"選択中：{_selectBookingListItem.Count}/{_bookingListItems.Count}";

        private async Task BookingTab_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _selectedListType = SelectedListType.Booking_List;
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

        private string GetNaccsProcessFlgBackColor(int? naccsProcessFlg)
        {
            var naccsProcressFlgBackColor = "";
            switch (naccsProcessFlg)
            {
                case 0:
                case 5:
                    naccsProcressFlgBackColor = NACCS_PROCESS_FLG_0_AND_5_BACK_COLOR;
                    break;
                case 1:
                case 3:
                    naccsProcressFlgBackColor = NACCS_PROCESS_FLG_1_AND_3_BACK_COLOR;
                    break;
                case 2:
                case 4:
                    naccsProcressFlgBackColor = NACCS_PROCESS_FLG_2_AND_4_BACK_COLOR;
                    break;
                default:
                    naccsProcressFlgBackColor = DefaultColor.BackColor;
                    break;
            }
            return naccsProcressFlgBackColor;
        }

        private Func<BookingContainerListItem, string> _naccsCdCellStyleFunc => x =>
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

        private async Task VesselSelectBox_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e == null) return;

                var inputValue = e.Value.ToString();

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

        private void SelectedContainer()
        {
            _selectContainerListItem.Add(_containerList?.FirstOrDefault());
        }

        private async Task BtnListNoSearch_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                _isSearchBtnDisabled = true;

                _inputBookingNo = "";
                _inputContainerNo = "";

                Validate();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await LoadDataByListNoAsync();
            }
            catch (DataNotFoundException ex)
            {
                ClearDisplayList();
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

            if (!_containerList.Any() && _selectedListNoItem == "1")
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
                if (!_selectContainerListItem.Any())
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
                await CreateDisplayData(_selectPortSchedule);
                await SearchBookingListAsync();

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
            _selectContainerListItem = _containerList
                .Where(x => x.ListNo == _inputListNo)
                .ToHashSet();

            if (!_selectContainerListItem.Any())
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
                _containerList = _containerList
                    .OrderBy(x => x.ListNo)
                    .ThenBy(x => x.ContainerNo)
                    .ToList();
            });

            await InvokeAsync(StateHasChanged);

            await Task.Run(async () =>
            {
                await ScrollPositioner.ScrollToListNoRow(_selectContainerListItem?.FirstOrDefault()?.ListNo);
            });
        }

        private async ValueTask RegisterListNo()
        {
            var container = new MstContainer();
            container.ListNo = _inputListNo;

            foreach (var selectedContainer in _selectContainerListItem)
            {
                container.ContainerInfoId = selectedContainer.ContainerInfoId;
                await MstContainerCommandService.SaveContainerGroupListNoAsync(container);
            }

            await LoadDisplayDataAsync();
            _selectContainerListItem = _containerList.Where(x => x.ListNo == _inputListNo).ToHashSet();

            await OrderAndScrollPostion();
            _showsSavedMessageModal = true;
        }

        private async ValueTask RemoveListNo()
        {
            var container = new MstContainer();
            container.ListNo = "";
            List<int> containerInfoIdList = new List<int>();

            foreach (var selectedContainer in _selectContainerListItem)
            {
                container.ContainerInfoId = selectedContainer.ContainerInfoId;
                containerInfoIdList.Add(selectedContainer.ContainerInfoId);
                await MstContainerCommandService.SaveContainerGroupListNoAsync(container);
            }

            await LoadDisplayDataAsync();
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

        private string SetVesselCodeColor()
        {
            if (String.IsNullOrWhiteSpace(_selectPortSchedule.VesselCd))
                return $"background-color:{_inputVesselCdBackColor};";

            var vesselColor = _vessels.GetSelectedVesselColor(_selectPortSchedule.VesselCd);
            return vesselColor;
        }

        private string SetImpVoyageNoColor()
        {
            var impVoyageColor = _impVoyages.CreateBackColorAndTextColorForImportVoyHtmlStyle(_selectPortSchedule.ImpVoyageNo);
            return impVoyageColor;
        }

        private string SetExpVoyageNoColor()
        {
            if (String.IsNullOrWhiteSpace(_selectPortSchedule.ExpVoyageNo))
                return $"background-color:{_expVoyageBackColor};";

            var expVoyageColor = _expVoyages.CreateBackColorAndTextColorForExportVoyHtmlStyle(_selectPortSchedule.ExpVoyageNo);
            return expVoyageColor;
        }

        private async Task BookingNoEnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                ShowBookingNoLoadingIcon();
                _isSearchBtnDisabled = true;

                _inputContainerNo = "";
                _inputListNo = "";
                _selectedListNoItem = "";

                ResetInputItem();

                if (string.IsNullOrWhiteSpace(_inputBookingNo))
                {
                    _inputBookingNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._bookingNoInputRequired);
                    _showsErrorMessageModal = true;
                    return;
                }

                await DataPrepareForBookingNo();
            }
            catch (DataNotFoundException ex)
            {
                ClearDisplayList();
                _errorMessages.Add(ErrorMessage._searchBookingNotFound);
                _showsErrorMessageModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideBookingNoLoadingIcon();
                _isSearchBtnDisabled = false;
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ContainerNoEnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                ShowContainerNoLoadingIcon();
                _isSearchBtnDisabled = true;

                _inputBookingNo = "";
                _inputListNo = "";
                _selectedListNoItem = "";

                ResetInputItem();

                if (string.IsNullOrWhiteSpace(_inputContainerNo))
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._containerNoInputRequired);
                    _showsErrorMessageModal = true;
                    return;
                }

                await DataPrepareForContainerNo();
            }
            catch (DataNotFoundException ex)
            {
                ClearDisplayList();
                _errorMessages.Add(ErrorMessage._searchContainerNotFound);
                _showsErrorMessageModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideContainerNoLoadingIcon();
                _isSearchBtnDisabled = false;
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ListNoEnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                _isSearchBtnDisabled = true;

                _inputBookingNo = "";
                _inputContainerNo = "";

                Validate();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await LoadDataByListNoAsync();
            }
            catch (DataNotFoundException ex)
            {
                ClearDisplayList();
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

        private string AddErrorMessageForVessel(string value)
        {
            return string.Format("過去3ヶ月の本船スケジュールを対象に検索した結果、{1}入力された本船 {0}は見つかりませんでした。更に遡って検索する場合は 本船管理画面 から指定してください。", value, "<br />");
        }

        private async Task BtnBookingCountReport_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ValidateBookingTotal();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await DownloadBookingCountReportAsync();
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

        private async ValueTask DownloadBookingCountReportAsync()
        {
            _bookingCountReportList.Clear();
            _bookingCountReportForSpecialContainerList.Clear();

            await CreateBookingCountReportAsync();
            await DownloadBookingCountReportFileAsync();
        }

        private async ValueTask CreateBookingCountReportAsync()
        {
            await DataPrepareForPage1();
            await DataPrepareForPage2();
        }

        private async ValueTask DataPrepareForPage1()
        {
            var targetContainerList = _containerList
                .OrderBy(x => x.Pod)
                .DistinctBy(x => x.Pod).ToList();

            foreach (var pod in targetContainerList)
            {
                _bookingCountReportForShippingCdList = new List<BookingCountReportForShippingCd>();

                var podData = pod.Pod;

                var targetShippingCdList = _containerList
                    .Where(x => x.Pod == podData)
                    .OrderBy(x => x.ShippingCd)
                    .DistinctBy(x => x.ShippingCd).ToList();

                foreach (var shippingLine in targetShippingCdList)
                {
                    var bookingCountReportForFull = new List<BookingCountReportForContainer>();
                    var bookingCountReportForEmpty = new List<BookingCountReportForContainer>();
                    var shippingCd = shippingLine.ShippingCd;
                    var containerDataListForFull = new List<BookingContainerListItem>();
                    var containerDataListForEmpty = new List<BookingContainerListItem>();

                    if (string.IsNullOrWhiteSpace(podData))
                    {
                        containerDataListForFull = _containerList
                            .Where(x =>
                                x.Pod == null
                                && x.FreightformCd == "F"
                                && x.ShippingCd == shippingCd).ToList();

                        containerDataListForEmpty = _containerList
                            .Where(x =>
                                x.Pod == null
                                && x.FreightformCd == "E"
                                && x.ShippingCd == shippingCd).ToList();
                    }
                    else
                    {
                        containerDataListForFull = _containerList
                            .Where(x =>
                                x.Pod == pod.Pod
                                && x.FreightformCd == "F"
                                && x.ShippingCd == shippingCd).ToList();

                        containerDataListForEmpty = _containerList
                            .Where(x =>
                                x.Pod == pod.Pod
                                && x.FreightformCd == "E"
                                && x.ShippingCd == shippingCd).ToList();
                    }

                    var grossWeightForFull = containerDataListForFull.Sum(x => x.GrossWeight).ToString();
                    bookingCountReportForFull.Add(new BookingCountReportForContainer(containerDataListForFull, "F", grossWeightForFull));

                    var grossWeightForEmpty = containerDataListForEmpty.Sum(x => x.GrossWeight).ToString();
                    bookingCountReportForEmpty.Add(new BookingCountReportForContainer(containerDataListForEmpty, "E", grossWeightForEmpty));

                    if (string.IsNullOrEmpty(podData)) podData = " ";
                    _bookingCountReportForShippingCdList.Add(new BookingCountReportForShippingCd(podData, shippingCd, bookingCountReportForFull, bookingCountReportForEmpty));
                }

                var containerDataListForFullTotal = new List<BookingContainerListItem>();
                var containerDataListForEmptyTotal = new List<BookingContainerListItem>();
                var grossWeightForFullTotal = "0";
                var grossWeightForEmptyTotal = "0";

                if (string.IsNullOrWhiteSpace(podData))
                {
                    containerDataListForFullTotal = _containerList
                        .Where(x =>
                            x.Pod == null
                            && x.FreightformCd == "F").ToList();
                    grossWeightForFullTotal = containerDataListForFullTotal.Sum(x => x.GrossWeight).ToString();

                    containerDataListForEmptyTotal = _containerList
                        .Where(x =>
                            x.Pod == null
                            && x.FreightformCd == "E").ToList();
                    grossWeightForEmptyTotal = containerDataListForEmptyTotal.Sum(x => x.GrossWeight).ToString();
                }
                else
                {
                    containerDataListForFullTotal = _containerList
                        .Where(x =>
                            x.Pod == podData
                            && x.FreightformCd == "F").ToList();
                    grossWeightForFullTotal = containerDataListForFullTotal.Sum(x => x.GrossWeight).ToString();

                    containerDataListForEmptyTotal = _containerList
                        .Where(x =>
                            x.Pod == podData
                            && x.FreightformCd == "E").ToList();
                    grossWeightForEmptyTotal = containerDataListForEmptyTotal.Sum(x => x.GrossWeight).ToString();
                }

                var bookingCountReportForFullTotal = new List<BookingCountReportForContainer>();
                var bookingCountReportForEmptyTotal = new List<BookingCountReportForContainer>();
                bookingCountReportForFullTotal.Add(new BookingCountReportForContainer(containerDataListForFullTotal, "F", grossWeightForFullTotal));
                bookingCountReportForEmptyTotal.Add(new BookingCountReportForContainer(containerDataListForEmptyTotal, "E", grossWeightForEmptyTotal));

                _bookingCountReportForShippingCdList.Add(new BookingCountReportForShippingCd(podData, "合計", bookingCountReportForFullTotal, bookingCountReportForEmptyTotal));

                _bookingCountReportList.Add(new BookingCountReport(podData, _bookingCountReportForShippingCdList));
            }

            var targetAllShippingCdList = _containerList
                 .OrderBy(x => x.ShippingCd)
                 .DistinctBy(x => x.ShippingCd).ToList();

            var bookingCountReportForAllShippingCdList = new List<BookingCountReportForShippingCd>();

            foreach (var shippingLine in targetAllShippingCdList)
            {
                var bookingCountReportForFull = new List<BookingCountReportForContainer>();
                var bookingCountReportForEmpty = new List<BookingCountReportForContainer>();
                var shippingCd = shippingLine.ShippingCd;
                var containerDataListForFull = new List<BookingContainerListItem>();
                var containerDataListForEmpty = new List<BookingContainerListItem>();

                containerDataListForFull = _containerList
                    .Where(x =>
                        x.FreightformCd == "F"
                        && x.ShippingCd == shippingCd)
                    .ToList();

                containerDataListForEmpty = _containerList
                    .Where(x =>
                        x.FreightformCd == "E"
                        && x.ShippingCd == shippingCd)
                    .ToList();


                var grossWeightForFull = containerDataListForFull.Sum(x => x.GrossWeight).ToString();
                bookingCountReportForFull.Add(new BookingCountReportForContainer(containerDataListForFull, "F", grossWeightForFull));

                var grossWeightForEmpty = containerDataListForEmpty.Sum(x => x.GrossWeight).ToString();
                bookingCountReportForEmpty.Add(new BookingCountReportForContainer(containerDataListForEmpty, "E", grossWeightForEmpty));

                bookingCountReportForAllShippingCdList.Add(new BookingCountReportForShippingCd("合計", shippingCd, bookingCountReportForFull, bookingCountReportForEmpty));
            }

            var containerDataListForAllFullTotal = new List<BookingContainerListItem>();
            var containerDataListForAllEmptyTotal = new List<BookingContainerListItem>();
            var grossWeightForAllFullTotal = "0";
            var grossWeightForAllEmptyTotal = "0";

            containerDataListForAllFullTotal = _containerList
                .Where(x => x.FreightformCd == "F")
                .ToList();
            grossWeightForAllFullTotal = containerDataListForAllFullTotal.Sum(x => x.GrossWeight).ToString();

            containerDataListForAllEmptyTotal = _containerList
                .Where(x => x.FreightformCd == "E")
                .ToList();
            grossWeightForAllEmptyTotal = containerDataListForAllEmptyTotal.Sum(x => x.GrossWeight).ToString();

            var bookingCountReportForAllFullTotal = new List<BookingCountReportForContainer>();
            var bookingCountReportForAllEmptyTotal = new List<BookingCountReportForContainer>();
            bookingCountReportForAllFullTotal.Add(new BookingCountReportForContainer(containerDataListForAllFullTotal, "F", grossWeightForAllFullTotal));
            bookingCountReportForAllEmptyTotal.Add(new BookingCountReportForContainer(containerDataListForAllEmptyTotal, "E", grossWeightForAllEmptyTotal));

            bookingCountReportForAllShippingCdList.Add(new BookingCountReportForShippingCd("合計", "合計", bookingCountReportForAllFullTotal, bookingCountReportForAllEmptyTotal));
            _bookingCountReportList.Add(new BookingCountReport("合計", bookingCountReportForAllShippingCdList));

        }

        private async ValueTask DataPrepareForPage2()
        {
            var specialContainerList = new List<BookingCountReportForSpecialContainer>();

            var targetContainerList = _containerList
                .Where(x =>
                    x.IsDangerous.GetValueOrDefault()
                    || ((x.ContainerType == "RF" || x.ContainerType == "RQ") && x.AsDryFlg.GetValueOrDefault() == 0)
                    || (x.OverSizeFlg.GetValueOrDefault() == 1)
                    || (x.ContainerType == "TK" || x.ContainerType == "TH"))
                .ToList();

            foreach (var container in targetContainerList)
            {
                var bookingCountReportForSpecialContainer = new BookingCountReportForSpecialContainer(container);

                specialContainerList.Add(bookingCountReportForSpecialContainer);
            }

            foreach (var item in _specialContainerListItem)
            {
                _bookingCountReportForSpecialContainerList.AddRange(specialContainerList.Where(x => x.SPL == item));
            }
        }

        private async ValueTask DownloadBookingCountReportFileAsync()
        {
            var exportStream = await _excelWriter.ExcelWriter(_bookingCountReportList, _bookingCountReportForSpecialContainerList, _vesselCd, _vesselName, _selectedExpVoyageNo);
            using var fileStream = new StreamWriter(exportStream, Encoding.UTF8);

            fileStream.Flush();
            exportStream.Position = 0;
            var fileName = $"船積サマリー({_vesselCd}_{_selectedExpVoyageNo}).xlsx";
            await FileDownloader.DownloadAsync(exportStream, fileName);
        }

        private async Task TriggerBookingColoumnsPanelBtn_OnClickAsync()
        {
            if (_bookingListItemForReordering != null)
                _bookingListItemForReordering.ShowColumnsPanel();
        }

        private async Task TriggerBookingContainerColoumnsPanelBtn_OnClickAsync()
        {
            if (_bookingContinersListItemForReordering != null)
                _bookingContinersListItemForReordering.ShowColumnsPanel();
        }

        private async Task TriggerContainerColoumnsPanelBtn_OnClickAsync()
        {
            if (_containersListItemForReordering != null)
                _containersListItemForReordering.ShowColumnsPanel();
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

        private async Task NavigateDownloadBookingListButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (!VesselVoyage_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await DownloadCsvBookingListAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task NavigateDownloadContainerListButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (!VesselVoyage_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }
                if (_bookingListItemForReordering == null)
                    return;

                await DownloadContainersListAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DownloadCsvBookingListAsync()
        {
            _csvBookingDataList.Clear();
            await CreateBookingListForCsvAsync();

            var sortedFilteredData = _bookingListItemForReordering.FilteredItems.ToList();

            string fileName = string.Format("Bookingリスト_{0}.csv", DateTime.Now.ToString("yyyyMMddHHmmss"));

            await using var memoryStream = new MemoryStream();
            await using var fileStream = new StreamWriter(memoryStream, Encoding.UTF8);

            var columnHeaders = GetCsvHeaders(_bookingListItemForReordering);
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

        private string GetCsvRow(BookingListItem booking)
        {
            var rowValues = _bookingListItemForReordering.RenderedColumns.Select(col =>
            {
                var fieldName = col.PropertyName;
                if (string.IsNullOrEmpty(fieldName)) return "";

                var propertyInfo = typeof(BookingListItem).GetProperty(fieldName);
                if (propertyInfo == null) return "";

                var value = propertyInfo.GetValue(booking)?.ToString() ?? "";

                return EscapeCsvValue(value);
            });

            return string.Join(",", rowValues);
        }

        private string GetCsvRowForBookingContainer(BookingContainerListItem container)
        {
            var rowValues = _containersListItemForReordering.RenderedColumns
                            .Skip(1)
                            .Select(col =>
                            {
                                var fieldName = col.PropertyName;
                                if (string.IsNullOrEmpty(fieldName)) return "";

                                var propertyInfo = typeof(BookingContainerListItem).GetProperty(fieldName);
                                if (propertyInfo == null) return "";

                                var value = propertyInfo.GetValue(container)?.ToString() ?? "";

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

        private async ValueTask CreateBookingListForCsvAsync()
        {
            foreach (var bookingDataForGridView in _bookingListItems)
            {
                BookingListForCsv bookingData = new();

                bookingData.ShippingCd = bookingDataForGridView.ShippingCd ?? "";
                bookingData.BookingNo = bookingDataForGridView.BookingNo ?? "";
                bookingData.ShipperNm = bookingDataForGridView.ShipperNm ?? "";
                bookingData.CommodityNmJpn = bookingDataForGridView.CommodityNmJpn ?? "";
                bookingData.LdServiceCd = bookingDataForGridView.LdServiceCd ?? "";
                bookingData.DsServiceCd = bookingDataForGridView.DsServiceCd ?? "";
                bookingData.ForwarderNm = bookingDataForGridView.ForwarderNm ?? "";
                bookingData.Por = bookingDataForGridView.Por ?? "";
                bookingData.Pol = bookingDataForGridView.Pol ?? "";
                bookingData.Pot = bookingDataForGridView.Pot ?? "";
                bookingData.Pod = bookingDataForGridView.Pod ?? "";
                bookingData.FinalDestinationCd = bookingDataForGridView.FinalDestinationCd ?? "";
                bookingData.DisplayQuantity = bookingDataForGridView.DisplayQuantity;
                bookingData.DeliveredQuantity = bookingDataForGridView.DeliveredQuantity;
                bookingData.NotYetDeliveredQuantity = bookingDataForGridView.NotYetDeliveredQuantity;
                bookingData.UnassignedQuantity = bookingDataForGridView.UnassignedQuantity;
                bookingData.FreightformCd = bookingDataForGridView.FreightformCd ?? "";
                bookingData.CyOpenDate = bookingDataForGridView.CyOpenDate;
                bookingData.Remarks = bookingDataForGridView.Remarks ?? "";
                bookingData.PermissionNo = bookingDataForGridView.PermissionNo ?? "";
                bookingData.PermissionDate = bookingDataForGridView.PermissionDate;

                _csvBookingDataList.Add(bookingData);
            }
        }

        private async ValueTask DownloadContainersListAsync()
        {
            _csvContainerDataList.Clear();

            await CreateContainerDataListForCsvAsync();

            var sortedFilteredData = _containersListItemForReordering.FilteredItems.ToList();

            string fileName = string.Format("Booking_コンテナリスト_{0}.csv", DateTime.Now.ToString("yyyyMMddHHmmss"));

            await using var memoryStream = new MemoryStream();
            await using var fileStream = new StreamWriter(memoryStream, Encoding.UTF8);

            var columnHeaders = GetCsvHeaders(_containersListItemForReordering);
            var vesselNmJpn = _bookingListItems.Select(x => x.VesselNmJpn).FirstOrDefault();
            var voyNm = _bookingListItems.Select(x => x.VoyageNo).FirstOrDefault();
            var etd = _selectVesselVoyageListItem.Etd.ToString("yyyy/MM/dd HH:mm:ss");
            var operatorNm = _msmOperators.FindOperatorNmJpnByOperatorCd(_operatorCd);

            fileStream.WriteLine("輸出保税台帳");
            fileStream.WriteLine($"Vessel Name :{vesselNmJpn},Voy No. :{voyNm},Etd :{etd}, {operatorNm}");
            fileStream.WriteLine(columnHeaders);

            foreach (var row in sortedFilteredData.Select(GetCsvRowForBookingContainer))
            {
                fileStream.WriteLine(row);
            }

            await fileStream.FlushAsync();
            memoryStream.Position = 0;

            await FileDownloader.DownloadAsync(memoryStream, fileName);
        }

        private async ValueTask CreateContainerDataListForCsvAsync()
        {
            foreach (var containerDataForGridView in _containerList)
            {
                ContainerListForCsv containerData = new();

                containerData.ShippingCd = containerDataForGridView.ShippingCd ?? "";
                containerData.BookingNo = containerDataForGridView.BookingNo ?? "";
                containerData.ContainerNo = containerDataForGridView.ContainerNo ?? "";
                containerData.ContainerSize = containerDataForGridView.ContainerSize ?? "";
                containerData.ContainerType = containerDataForGridView.ContainerType ?? "";
                containerData.ListNo = containerDataForGridView.ListNo ?? "";
                containerData.Seal1 = containerDataForGridView.Seal1 ?? "";
                containerData.ConsigneeNm = containerDataForGridView.ConsigneeNm ?? "";
                containerData.VanFlg = containerDataForGridView.IsVan?.ToString() ?? "";
                containerData.YardLocation = containerDataForGridView.YardLocation ?? "";
                containerData.DangerFlg = containerDataForGridView.IsDangerous?.ToString() ?? "";
                containerData.CurrentReeferTemp = containerDataForGridView.CurrentReeferTemp ?? "";
                containerData.PickDt = containerDataForGridView.PickDt ?? "";
                containerData.PickupPlaceCdName = containerDataForGridView.PickupPlaceCdName ?? "";
                containerData.CarrierJp = containerDataForGridView.CarrierJp ?? "";
                containerData.Movement = containerDataForGridView.Movement ?? "";
                containerData.ReturnPlaceCdName = containerDataForGridView.ReturnPlaceCdName ?? "";
                containerData.GateOutPlanDate = containerDataForGridView.GateOutPlanDate ?? "";
                containerData.GateInDate = containerDataForGridView.GateInDate ?? "";
                containerData.ReexportPermissionNo = containerDataForGridView.ReexportPermissionNo ?? "";
                containerData.ReexportPermissionDate = containerDataForGridView.ReexportPermissionDate;
                containerData.DisplayGrossWeight = containerDataForGridView.DisplayGrossWeight;
                containerData.ForwarderCd = containerDataForGridView.ForwarderCd ?? "";
                containerData.NaccsCd = containerDataForGridView.NaccsCd ?? "";
                containerData.ManagementFlg = containerDataForGridView.HasManagementRights?.ToString() ?? "";

                _csvContainerDataList.Add(containerData);
            }
        }

        private async Task CheckBookingData(int portScheduleId)
        {
            ClearDisplayList();
            _errorMessages.Clear();
            _bookings.Clear();

            if (portScheduleId == 0)
            {
                var vesselCdAndImpVoyAndExpVoy = string.Format(" [{0} {1}/{2}] ", _selectPortSchedule?.VesselCd, _selectedImpVoyageNo, _selectPortSchedule?.ExpVoyageNo);
                _errorMessages.Add(string.Format("過去3ヶ月の本船スケジュールを対象に検索した結果、{1}入力された本船 {0} は見つかりませんでした。更に遡って検索する場合は 本船管理画面 から指定してください。", vesselCdAndImpVoyAndExpVoy, "<br />"));
                ClearDisplayData();
                _showsErrorMessageModal = true;
                return;
            }

            _bookings = await MstBookingQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);

            if (!_bookings.Any())
            {
                _errorMessages.Add(string.Format("Booking情報が登録されていません。"));
                _showsErrorMessageModal = true;
                return;
            }
        }

        private async Task BtnBookingCountPreview_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _bookingCountReportList.Clear();
                _bookingCountReportForSpecialContainerList.Clear();

                ValidateBookingTotal();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await CreateBookingCountReportAsync();
                _showsPreviewModal = true;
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

        private void ValidateBookingTotal()
        {
            _isSearchBtnDisabled = true;

            ValidateSearchSettings();
            if (_errorMessages.Any()) return;

            if (!_containerList.Any())
            {
                _errorMessages.Add("[本船]と[輸出VOY]を選択してください。");
                return;
            }
        }

        private async Task ShippingSummaryOneTab_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                activeTab = 1;
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task ShippingSummaryTwoTab_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                activeTab = 2;
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private IEnumerable<List<BookingCountReportForSpecialContainer>> GetPagedData()
        {
            var totalSpecialContainerCount = Convert.ToInt32(Math.Ceiling((double)_bookingCountReportForSpecialContainerList.Count / PageSizeSpecialContainer));

            for (int i = 1; i <= totalSpecialContainerCount; i++)
            {
                yield return _bookingCountReportForSpecialContainerList
                                .OrderBy(x => x.SPL)
                                .Skip(PageSizeSpecialContainer * (i - 1))
                                .Take(PageSizeSpecialContainer)
                                .ToList();
            }
        }

        private async Task BtnDownloadBondedLedgerList_OnClickAsync(EventArgs e)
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

        private bool IsValidForDownload()
        {
            _errorMessages.Clear();

            if (!VesselVoyage_IsSelected())
                return false;

            if (!_bookingListItems.Any())
            {
                _errorMessages.Add("実行したい処理  [ 検索  ] を選択してください。");
                return false;
            }

            return true;
        }

        private async ValueTask DownloadBondedLedgerReportAsync()
        {
            DataPrepareForBondedLedgerReport();
            await DownloadBondedLedgerReportFileAsync();
        }

        private void DataPrepareForBondedLedgerReport()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _totalBondedLedgerReportList.Clear();

                _bondedLedgerHeader = new BondedLedgerReportHeader()
                {
                    ShippingName = _vesselCd + " " + _vesselName,
                    VoyageNo = _selectedExpVoyageNo,
                    Etd = _selectPortSchedule?.Etd?.ToString("yyyy/MM/dd") ?? "",
                    ShippingNmJpn = _bookings?.FirstOrDefault()?.ShippingNmJpn ?? "",
                    BondedAreaName = _msmOperators.FindBondedAreaNameByOperatorCd(_operatorCd),
                };

                _shippingCdCount = _bookingListItems
                    .DistinctBy(x => x.ShippingCd)
                    .Select(x => x.ShippingCd ?? "")
                    .ToList();

                foreach (var shippingCd in _shippingCdCount)
                {
                    var reportList = _bookingListItems
                        .Where(x => x.ShippingCd == shippingCd)
                        .Select(item => new BondedLedgerReport(item, _containers, _inspections, _permissions))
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
                var fileName = $"輸出保税台帳.xlsx";
                await FileDownloader.DownloadAsync(exportStream, fileName);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BtnBookingContainerOutput_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!VesselVoyage_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                if (!_selectBookingListItem.Any())
                {
                    _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                    _showsErrorMessageModal = true;
                    return;
                }

                _shippingCd = _selectBookingListItem?.Select(x => x.ShippingCd).FirstOrDefault();

                _showsBookingContainerModal = true;
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task TotalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await DataPrepareForBookingContainerReportAsync();
                await DownloadBookingContainerReportAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DataPrepareForBookingContainerReportAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var isOptionZero = _selectedOption == 0;
                var shippingCd = isOptionZero ? _shippingCd : "ALL";

                _bookingContainerHeader = new BookingContainerReportHeader
                {
                    ShippingName = $"{_vesselCd} {_vesselName}",
                    VoyageNo = $"{_vesselCd} - {_selectedExpVoyageNo}",
                    ShippingCd = shippingCd
                };

                var filteredContainers = isOptionZero
                    ? _bookingListItems.Where(x => x.ShippingCd == _shippingCd)
                    : _bookingListItems;

                _bookingContainerList = filteredContainers
                    .Select(x => new BookingContainerReport(x, _containers, _inspections, _permissions, _containerLocationsList))
                    .ToList();

                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DownloadBookingContainerReportAsync()
        {
            var exportStream = await _excelWriter.BookingContainerExcelWriter(_bookingContainerList, _bookingContainerHeader);
            using var fileStream = new StreamWriter(exportStream, Encoding.UTF8);

            fileStream.Flush();
            exportStream.Position = 0;
            var fileName = $"Bookingコンテナリスト.xlsx";
            await FileDownloader.DownloadAsync(exportStream, fileName);
        }
    }
}
