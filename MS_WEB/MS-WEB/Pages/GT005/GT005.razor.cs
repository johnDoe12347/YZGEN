using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using Microsoft.AspNetCore.Components.Web;
using MS_WEB.Shared;
using MS_WEB.Shared.Exceptions;
using MudBlazor;
using MS_WEB.Pages.MS073;
using MS_WEB.Data.Link;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using MS_WEB.Data.Cts;

namespace MS_WEB.Pages.GT005
{
    public partial class GT005 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.GT005;
        public FunctionCode FunctionCode => FunctionCode.Gate;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmPortQueryService MsmPortQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IBookingContainerSaveTransactionService BookingContainerSaveTransactionService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerCommandService MstContainerCommandService { get; set; } = null!;
        [Inject]
        public IToscsvYardmapQueryService ToscsvYardmapQueryService { get; set; } = null!;
        [Inject]
        public ICstostGateInFTransactionService CstostGateInFTransactionService { get; set; } = null!;
        [Inject]
        public ICstostGateInCTransactionService CstostGateInCTransactionService { get; set; } = null!;
        [Inject]
        public IMstContainerDemagesQueryService MstContainerDemagesQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerDemageDetailsQueryService MstContainerDemageDetailsQueryService { get; set; } = null!;
        [Inject]
        public IMsmPrintersQueryService MsmPrintersQueryService { get; set; } = null!;
        [Inject]
        public IMstInspectionQueryService MstInspectionQueryService { get; set; } = null!;
        [Inject]
        public ICtstWorkScheduleQueryService CtstWorkScheduleQueryService { get; set; } = null!;
        [Inject]
        public IContainerDamageTransactionService ContainerDamageTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<GT005> Logger { get; set; } = null!;
        [Inject]
        public ScrollPositioner ScrollPositioner { get; set; } = null!;
        [Inject]
        ProtectedSessionStorage sessionStorage { get; set; }
        [Inject]
        public ClearInputDataList ClearInputDataList { get; set; } = null!;
        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;
        [Parameter]
        public int ContainerInfoId { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<ContainerDataListItems> _containerDataList = new();
        private HashSet<ContainerDataListItems> _selectedBlContainerList = new();
        private List<MsmVessel> _vessels = new();
        private List<MstPortschedule> _mstPortSchedules = new();
        private List<MstPortschedule> _iniMstPortSchedules = new();
        private List<MstPortschedule> _expVoyages = new();
        private List<MstPortschedule> _iniExpVoyages = new();
        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<MsmShippingLine> _msmShippingLinesForBookingContainer = new();
        private List<MsmPort> _msmPortsList = new();
        private List<MsmPort> _msmPortsForFdest = new();
        private List<MsmPort> _iniMsmPortsList = new();
        private List<ToscsvYardmap> _containerLocationsList = new();
        private List<MstBooking> _mstBookingList = new();
        private List<MstBooking> _iniMstBookingList = new();
        private List<MsmPrinter> _msmPrinterList = new();
        private List<MsmPrinter> _msmPrinterNoList = new();
        private List<string> _errorMessages = new();

        private User _user = new();
        private MstContainer _container = new();
        private MstContainer _saveMstContainer = new();
        private MstPermission _permission = new();
        private MstPortschedule _portSchedule = new();
        private MstBooking _booking = new();
        private BookingContainer _bookingContainer = new();
        private MsmVessel _vessel = new();
        private GT005DataForGridView _gt005DataForGridView = new();
        private ContainerDataForGridView _containerItem = new();
        private MstContainer _tempContainer = new();
        private MstInspection _inspection = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _vesselName = "";
        private string _inputContainerNo = "";
        private string _fullEmpty = "";
        private string _inputContainerNoBackColor = DefaultColor.BackColor;
        private string _inputSeal1BackColor = DefaultColor.BackColor;
        private string _inputSeal2BackColor = DefaultColor.BackColor;
        private string _inputSeal3BackColor = DefaultColor.BackColor;
        private string _inputReseal1BackColor = DefaultColor.BackColor;
        private string _inputReseal2BackColor = DefaultColor.BackColor;
        private string _inputReseal3BackColor = DefaultColor.BackColor;
        private string _inputGrossWeightBackColor = DefaultColor.BackColor;
        private string _inputPrinterBackColor = DefaultColor.BackColor;
        private string _inputSetReeferTempBackColor = DefaultColor.BackColor;
        private string _etdTextColor = DefaultColor.DateEmptyTextColor;
        private string _cyOpenTextColor = DefaultColor.DateEmptyTextColor;
        private string _periodStartTextColor = DefaultColor.DateEmptyTextColor;
        private string _periodEndTextColor = DefaultColor.DateEmptyTextColor;
        private string _deadLineTextColor = DefaultColor.DateEmptyTextColor;
        private string _blNoTextColor = DefaultColor.DateEmptyTextColor;
        private string _sketchTextColor = DefaultColor.DateEmptyTextColor;
        private string _containerNoBackgroundColor = DefaultColor.DisabledColor;
        private string _inputVentOpenRateBackColor = DefaultColor.BackColor;
        private string _inputAmountOfVentilationBackColor = DefaultColor.BackColor;

        private string _containerSizeBackgroundColor = "";
        private string _containerTypeBackgroundColor = "";
        private string _containerHeightBackgroundColor = "";
        private string _vesselCdBackgroundColor = "";
        private string _expVoyageBackgroundColor = "";
        private string _shippingCdBackgroundColor = "";
        private string _bookingNoBackgroundColor = "";
        private string _podBackgroundColor = "";
        private string _fDestBackgroundColor = "";
        private string _freightFormBackgroundColor = "";
        private string _printerNo;
        private string _currentBerthCd;
        private string _regBookingContainer;
        private string _berthCd;
        private string _gateUserCd;

        private const string SELECT_ORDER_1 = "SelectOrder1";
        private const string SELECT_ORDER_2 = "SelectOrder2";
        private const string SELECT_ORDER_3 = "SelectOrder3";
        private const string SELECT_ORDER_4 = "SelectOrder4";
        private const string SELECT_ORDER_5 = "SelectOrder5";
        private const string SELECT_ORDER_6 = "SelectOrder6";
        private const string SELECT_ORDER_7 = "SelectOrder7";

        private bool _showsErrorMessageModal = false;
        private bool _showsCancelMessageModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsBookingContainerRegisterModal = false;
        private bool _showsContainerUpdateModal = false;
        private bool _showsContainerCreationModal = false;
        private bool _showsBookingVesselErrorMessageModal = false;
        private bool _isDangerImdgUnError = false;
        private bool _isBookingVesselError = false;
        private bool _isDisabledFixBtn = true;
        private bool _isNotError = false;
        private bool _isDisabledOkBtn = false;
        private bool _isValidGrossWeightFormat = false;
        private bool _isValidPrinter = false;
        private bool _isRegisterSuccess = false;
        private bool _isBookingContainerRegisterSuccess = false;
        private bool _isSizeTypeError = false;
        private bool _isContainerTypeError = false;
        private bool _isContainerHeightError = false;
        private bool _isVesselCd = false;
        private bool _isExpVoyageNoError = false;
        private bool _isShippingCdError = false;
        private bool _isFreightformCd = false;
        private bool _isPodError = false;
        private bool _isFinalDestinationCd = false;
        private bool _isBookingNoError = false;
        private bool _isValidSeal1Format = false;
        private bool _isValidSeal2Format = false;
        private bool _isValidSeal3Format = false;
        private bool _isValidReseal1Format = false;
        private bool _isValidReseal2Format = false;
        private bool _isValidReseal3Format = false;
        private bool _showsContainerDmgModal = false;
        private bool _isProgramaticFocus = false;
        private bool _isDisabledPlacardNo = false;
        private bool _isYardLocationError = false;
        private bool _isDisabledPrinter = false;
        private bool _isValidSetReeferTempFormat = false;
        private bool _showsReprintModal = false;
        private bool _showsContainerCheckDigitErrorModal = false;
        private bool _showsDeletedBookingContainerMessageModal = false;
        private bool _isValidVentilatorOpeningDivFormat = false;
        private bool _isValidAmountOfVentilationFormat = false;
        private bool _isEirNewRecordAdd = true;
        private bool _showsLoadingIcon = false;
        private bool _isSearchProcess = false;

        private int _gateInOutDiv = 1;

        private ElementReference _focusNoContinueButton;
        private ElementReference _focusContainerNo;
        private ElementReference _focusGrossWeight;
        private ElementReference _focusErrorModalOkButton;
        private ElementReference _focusVesselCd;
        private ElementReference _focusExpVoyage;
        private ElementReference _focusShippingCd;
        private ElementReference _focusBookingNo;
        private ElementReference _focusFE;
        private ElementReference _focusPod;
        private ElementReference _focusFDest;
        private ElementReference _focusContainerOkbtn;
        private ElementReference _focusSeal1Input;
        private ElementReference _focusSeal2Input;
        private ElementReference _focusSeal3Input;
        private ElementReference _focusReSeal1Input;
        private ElementReference _focusReSeal2Input;
        private ElementReference _focusReSeal3Input;
        private ElementReference _focusSetReeferTempInput;
        private ElementReference _focusOkButton;
        private ElementReference _focusSaveSuccessfulButton;
        private ElementReference _focusSettingButton;
        private ElementReference _focusPrinterbox;
        private ElementReference _focusDamageConfirmButton;
        private ElementReference _focusCancelButton;
        private ElementReference _focusReprintButton;
        private ElementReference _focusDeleteSuccessfulButton;
        private ElementReference _focusVentilatorOpeningDiv;
        private ElementReference _focusAmountOfVentilationInput;
        private ElementReference _focusCancelModalYesButton;
        private ElementReference _focusCancelModalNoButton;
        private ElementReference _focusBookingVesselErrorModalYesButton;
        private ElementReference _focusBookingVesselErrorModalNoButton;
        private ElementReference _focusContainerDeletebtn;

        private List<ElementReference> _focusCancelModalButtonGroup = new();
        private List<ElementReference> _focusBookingVesselModalButtonGroup = new();
        private List<ElementReference> _focusBookingContainerRegisterModalButtonGroup = new();


        private class FreightFormEnum
        {
            public static FreightForm None => new() { Code = "", DisplayName = "指定なし" };
            public static FreightForm Full => new() { Code = "F", DisplayName = "F" };
            public static FreightForm Empty => new() { Code = "E", DisplayName = "E" };

            public static IReadOnlyList<FreightForm> AllFreightForms => new List<FreightForm>()
            {
                None,
                Full,
                Empty
            };
        }

        private record FreightForm
        {
            public string Code { get; set; } = "";
            public string DisplayName { get; set; } = "";
        }

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);

                await _focusContainerNo.FocusAsync();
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
            await LoadDisplayDataAsync();

            if (ContainerInfoId != 0)
            {
                _inputContainerNo = (await MstContainerQueryService.FetchByContainerInfoIdAndOperatorCdAsync(ContainerInfoId, _operatorCd))?.ContainerNo;
                await LoadContainerDataAsync();
            }
            else
            {
                var inputContainerNo = await sessionStorage.GetAsync<string>("InputContainerNo");
                await sessionStorage.DeleteAsync("InputContainerNo");

                _inputContainerNo = inputContainerNo.Value;
                _bookingContainer.ContainerNo = _inputContainerNo;
                _regBookingContainer = _bookingContainer.ContainerNo;

                var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(_inputContainerNo);
                if (msmContainer != null)
                {
                    _bookingContainer.ContainerSize = msmContainer.ContainerSizeCd;
                    _bookingContainer.ContainerType = msmContainer.ContainerTypeCd;
                    _bookingContainer.ContainerHeight = msmContainer.ContainerHeightCd;
                }
                _showsBookingContainerRegisterModal = true;

                await FocusSettingBtnAsync();
            }
        }

        private async Task LoadDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _vessels = await MsmVesselQueryService.FetchAllAsync();
                _mstPortSchedules = await MstPortscheduleQueryService.FetchExportIncompletePortscheduleAsync(_operatorCd);
                _iniMstPortSchedules = _mstPortSchedules;
                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();
                _msmShippingLinesForBookingContainer = _msmShippingLineList;
                _msmPortsList = await MsmPortQueryService.FetchAllAsync();
                _msmPortsForFdest = _msmPortsList;
                _iniMsmPortsList = _msmPortsList;
                _msmPrinterNoList = await MsmPrintersQueryService.FetchAllAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async ValueTask LoadContainerDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ClearDisplayData();
                await FindContainerAndPortScheduleData();

                var tdyDate = DateTime.Now;
                var workSchedule = await CtstWorkScheduleQueryService.FindByContainerNo(_inputContainerNo);

                if (_permission?.GateInReceptDate?.Date == tdyDate.Date && workSchedule?.WorkStatusCd == 0)
                {
                    _errorMessages.Add($@"入力されたコンテナ番号 [{_inputContainerNo}] は搬入受付済みです。<br>搬入作業をキャンセルしますか？");

                    _portSchedule = new();
                    _showsCancelMessageModal = true;

                    await FocusCancelMessageModalAsync();

                    return;
                }

                if (_permission?.GateInReceptDate?.Date == tdyDate.Date && workSchedule?.WorkStatusCd == 1)
                {
                    _errorMessages.Add("入力されたコンテナ番号 [" + _inputContainerNo + "] は搬入作業中です。");

                    _portSchedule = new();
                    _showsErrorMessageModal = true;
                    await FocusOkButtonForErrorModalAsync();
                    return;
                }

                if (!AcceptsReEntryGateIn.IsAcceptReEntryGateInAsync(workSchedule, _inspection))
                {
                    if (_permission?.GateInReceptDate?.Date != null && workSchedule?.WorkStatusCd == 9)
                    {
                        _errorMessages.Add("入力されたコンテナ番号 [" + _inputContainerNo + "] は搬入済みです。");

                        _portSchedule = new();
                        _showsErrorMessageModal = true;
                        await FocusOkButtonForErrorModalAsync();
                        return;
                    }
                }

                if (_portSchedule?.FinishedFlg.GetValueOrDefault() != 0 || _portSchedule?.WorkFinishDate != null)
                {
                    _portSchedule = new();
                    var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(_inputContainerNo);

                    _mstPortSchedules = _iniMstPortSchedules;
                    _msmShippingLinesForBookingContainer = _msmShippingLineList;
                    _msmPortsList = _iniMsmPortsList;
                    _msmPortsForFdest = _iniMsmPortsList;
                    _showsBookingContainerRegisterModal = true;

                    await FocusSettingBtnAsync();

                    if (msmContainer != null)
                    {
                        _bookingContainer.ContainerNo = msmContainer.ContainerNo;
                        _bookingContainer.ContainerSize = msmContainer.ContainerSizeCd;
                        _bookingContainer.ContainerType = msmContainer.ContainerTypeCd;
                        _bookingContainer.ContainerHeight = msmContainer.ContainerHeightCd;

                        await FocusVesselCdInputBoxAsync();
                    }
                    else
                    {
                        _bookingContainer.ContainerNo = _inputContainerNo.ToUpper();
                        await FocusSettingBtnAsync();
                    }
                    _regBookingContainer = _bookingContainer.ContainerNo;
                }
                else
                {
                    await DisplayBookingContainerData();
                }

                await ValidateBookingVesselData(tdyDate);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask FindContainerAndPortScheduleData()
        {
            var containerNo = "";

            if (!string.IsNullOrWhiteSpace(_bookingContainer.ContainerNo))
                containerNo = _bookingContainer.ContainerNo;
            else
                containerNo = _inputContainerNo;

            _container = await MstContainerQueryService.FetchExportContainerByContainerNoAndOperatorCdAsync(containerNo, _operatorCd);
            _permission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(Convert.ToInt32(_container?.ContainerInfoId));
            _portSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(Convert.ToInt32(_container?.PortScheduleId), _operatorCd);
            _inspection = await MstInspectionQueryService.FetchByContainerInfoIdAsync(Convert.ToInt32(_container?.ContainerInfoId));
        }

        private async ValueTask DisplayBookingContainerData()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await DisplayData(_container, _portSchedule);
                DisplayDateTextColor(_portSchedule);

                _gateUserCd = _operatorCd != "NA" ? _berthCd : FindBerthCd.GetGateUserCd(_userName);
                _msmPrinterList = _msmPrinterNoList.FindByPrinterNoAsync(_gateUserCd);

                if (string.IsNullOrWhiteSpace(_currentBerthCd) || _currentBerthCd != _portSchedule?.BerthCd)
                {
                    _currentBerthCd = _portSchedule?.BerthCd;

                    var printerKey = "PrinterNo" + _currentBerthCd;
                    var currentPrinterNo = await sessionStorage.GetAsync<string>(printerKey);

                    _printerNo = !string.IsNullOrWhiteSpace(currentPrinterNo.Value) ? currentPrinterNo.Value : _msmPrinterList?.Count == 1 ? _msmPrinterList?.FirstOrDefault()?.PrinterNo : "";
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ClearDisplayData()
        {
            _errorMessages.Clear();
            _booking = new();
            _containerDataList.Clear();
            _bookingContainer = new();
            _portSchedule = new();
            _gt005DataForGridView = new();
            _vesselName = "";
            _expVoyages.Clear();
            _mstBookingList.Clear();
            ResetInputErrors();
        }

        private async ValueTask DisplayData(MstContainer container, MstPortschedule portSchedule)
        {
            if (container.FreightformCd == "F")
                _fullEmpty = "搬入(実)";
            else if (container.FreightformCd == "E")
                _fullEmpty = "搬入(空)";

            _vessel = _vessels.Find(x => x.VesselCd == (portSchedule?.VesselCd ?? ""));

            if (_vessel != null)
                _vesselName = !string.IsNullOrWhiteSpace(_vessel?.VesselNmEng) ? _vessel?.VesselNmEng : _vessel?.VesselNmJpn;

            _booking = await MstBookingQueryService.FetchByBookingIdAndOperatorCdAsync(Convert.ToInt32(container?.BookingId), _operatorCd);
            _berthCd = FindBerthCd.GetBerthCdByContainerType(container?.ContainerType, portSchedule);

            await DisplayContainerListData(portSchedule);
        }

        private async ValueTask DisplayContainerListData(MstPortschedule portSchedule)
        {
            _containerDataList.Clear();

            var containerList = await MstContainerQueryService.FetchByBookingIdAndOperatorCdAsync(_booking.BookingId, _operatorCd);
            _containerLocationsList = await ToscsvYardmapQueryService.FetchYardContainer();

            foreach (var container in containerList)
            {
                var containerLocation = _containerLocationsList.FindByContainerNo(container?.ContainerNo?.Trim());

                var cargoHandling = _containerLocationsList.FindByLocation(containerLocation?.Location?.Trim());
                var yardLocation = FindLocation(container?.ContainerSize, containerLocation?.Location?.Trim());
                var berthCd = FindBerthCd.GetBerthCdByContainerType(container?.ContainerType, portSchedule);

                _containerDataList.Add(new ContainerDataListItems(container, portSchedule, yardLocation, cargoHandling, berthCd));
            }

            if (_containerDataList.Any())
            {
                _containerDataList = _containerDataList.OrderBy(c => c.ContainerNo).ToList();

                if (!string.IsNullOrWhiteSpace(_inputContainerNo))
                    _selectedBlContainerList = _containerDataList.Where(x => x.ContainerNo == _inputContainerNo).ToHashSet();
                else
                    _selectedBlContainerList = _containerDataList.Where(x => x.ContainerNo == _selectedBlContainerList?.FirstOrDefault()?.ContainerNo).ToHashSet();

                await InvokeAsync(StateHasChanged);

                await Task.Run(async () =>
                {
                    await ScrollPositioner.ScrollToContainerRow(_selectedBlContainerList?.FirstOrDefault()?.ContainerNo);
                });

                await DisplayContainerData(_selectedBlContainerList?.FirstOrDefault()?.ContainerNo);
            }
        }

        private async Task ContainerList_RowClickAsync(DataGridRowClickEventArgs<ContainerDataListItems> container)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _selectedBlContainerList.Clear();
                _selectedBlContainerList.Add(container.Item);
                _containerNoBackgroundColor = DefaultColor.DisabledColor;

                await DisplayContainerData(_selectedBlContainerList?.FirstOrDefault()?.ContainerNo);
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DisplayContainerData(string containerNo)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var container = await MstContainerQueryService.FetchExportContainerByContainerNoAndOperatorCdAsync(containerNo, _operatorCd);
                var msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(container.OperatorCd);
                var mstInspection = await MstInspectionQueryService.FetchByContainerInfoIdAsync(container.ContainerInfoId);
                var yardMap = _containerLocationsList.FindByContainerNo(containerNo);
                var yardLocation = FindLocation(container.ContainerSize, yardMap?.Location?.Trim());
                var isContainerDamageExist = await MstContainerDemagesQueryService.HasContainerNoAsync(container.ContainerNo);

                _gt005DataForGridView = new GT005DataForGridView(_permission, container, msmOperator, mstInspection, yardLocation, isContainerDamageExist);

                if (!string.IsNullOrWhiteSpace(_gt005DataForGridView.ContainerSize) && !string.IsNullOrWhiteSpace(_gt005DataForGridView.ContainerType) &&
                    !string.IsNullOrWhiteSpace(_gt005DataForGridView.ContainerHeight))
                    _isDisabledFixBtn = false;

                if (_gt005DataForGridView.ContainerSize == "40")
                    _containerNoBackgroundColor = DefaultColor.ContainerSize40BackColor;

                else if (_gt005DataForGridView.ContainerSize == "20")
                    _containerNoBackgroundColor = DefaultColor.ContainerSize20BackColor;

                else _containerNoBackgroundColor = DefaultColor.DisabledColor;

                _isDisabledPrinter = false;
                _isDisabledOkBtn = false;
                _inputPrinterBackColor = DefaultColor.BackColor;

                if (!string.IsNullOrWhiteSpace(_gt005DataForGridView.YardLocation))
                {
                    _isDisabledPrinter = true;
                    _isDisabledOkBtn = true;
                    var errMsg = string.Format("入力されたコンテナ[{0}]は在庫しています。", _gt005DataForGridView.ContainerNo);
                    _errorMessages.Add(errMsg);
                    _showsErrorMessageModal = true;
                    _isNotError = false;
                    _isYardLocationError = true;
                    _inputPrinterBackColor = DefaultColor.DisabledColor;
                    await FocusOkButtonForErrorModalAsync();
                }

                DisplayDateTextColor(_permission);

                _inputContainerNo = "";

                if (!_isYardLocationError)
                    await _focusGrossWeight.FocusAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void DisplayDateTextColor(MstPermission permission)
        {
            if (permission?.FreetimeFrom != null)
                _periodStartTextColor = DefaultColor.TextColor;

            if (permission?.FreetimeTo != null)
                _periodEndTextColor = DefaultColor.TextColor;

            if (permission?.DeliveryDate != null)
                _deadLineTextColor = DefaultColor.TextColor;
        }

        private void DisplayDateTextColor(MstPortschedule portSchedule)
        {
            if (portSchedule?.Etd != null)
                _etdTextColor = DefaultColor.TextColor;

            if (portSchedule?.CyOpenDate != null)
                _cyOpenTextColor = DefaultColor.TextColor;
        }

        private async void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                _showsErrorMessageModal = false;
                _inputContainerNoBackColor = DefaultColor.ErrorColor;
                await FocusContainerNoAsync();

                if (_isVesselCd)
                    await FocusVesselCdInputBoxAsync();
                else if (_isExpVoyageNoError)
                    await FocusExpVoyageInputBoxAsync();
                else if (_isShippingCdError)
                    await FocusShippingCdInputBoxAsync();
                else if (_isBookingNoError)
                    await FocusBookingNoInputBoxAsync();
                else if (_isFreightformCd)
                    await FocusFEInputBoxAsync();
                else if (_isPodError)
                    await FocusPodInputBoxAsync();
                else if (_isFinalDestinationCd)
                    await FocusFDestInputBoxAsync();
                else if (_isValidGrossWeightFormat)
                    await FocusGrossWeightAsync();
                else if (_isValidSeal1Format)
                    await FocusSeal1Async();
                else if (_isValidSeal2Format)
                    await FocusSeal2Async();
                else if (_isValidSeal3Format)
                    await FocusSeal3Async();
                else if (_isValidReseal1Format)
                    await FocusReSeal1Async();
                else if (_isValidReseal2Format)
                    await FocusReSeal2Async();
                else if (_isValidReseal3Format)
                    await FocusReSeal3Async();
                else if (_isValidSetReeferTempFormat)
                    await FocusSetReeferTempAsync();
                else if (_isValidVentilatorOpeningDivFormat)
                    await FocusVentilatorOpeningDivAsync();
                else if (_isValidAmountOfVentilationFormat)
                    await FocusAmountOfVentilationAsync();
                else if (_isValidPrinter)
                    await FocusPrinterAsync();
                else if (_isYardLocationError)
                    await FocusCancelBtnAsync();

                _isYardLocationError = false;
                _isVesselCd = false;
                _isExpVoyageNoError = false;
                _isShippingCdError = false;
                _isBookingNoError = false;
                _isFreightformCd = false;
                _isPodError = false;
                _isFinalDestinationCd = false;
                _isValidGrossWeightFormat = false;
                _isValidPrinter = false;
                _isValidSeal1Format = false;
                _isValidSeal2Format = false;
                _isValidSeal3Format = false;
                _isValidReseal1Format = false;
                _isValidReseal2Format = false;
                _isValidReseal3Format = false;
                _isValidSetReeferTempFormat = false;
                _isValidVentilatorOpeningDivFormat = false;
                _isValidAmountOfVentilationFormat = false;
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
            Logger.WriteMethodStarted(_userName);
            try
            {
                _bookingContainer.VesselName = "";
                _bookingContainer.VesselCd = "";
                _bookingContainer.ExpVoyageNo = "";
                _bookingContainer.BookingNo = "";
                _expVoyages.Clear();
                _mstBookingList.Clear();
                if (string.IsNullOrWhiteSpace(e.Value.ToString())) return;

                _bookingContainer.VesselCd = e.Value.ToString().ToUpper();

                var vessel = _vessels.Find(x => x.VesselCd == (_bookingContainer.VesselCd ?? ""));

                if (vessel != null)
                    _bookingContainer.VesselName = !string.IsNullOrWhiteSpace(vessel?.VesselNmEng) ? vessel?.VesselNmEng : vessel?.VesselNmJpn;

                _expVoyages = _mstPortSchedules
                    .OrderBy(x => x.Etd)
                    .Where(x => x.VesselCd == _bookingContainer.VesselCd)
                    .ToList();
                _iniExpVoyages = _expVoyages;

                if (_expVoyages?.Count == 1)
                {
                    _bookingContainer.ExpVoyageNo = _expVoyages.FirstOrDefault().ExpVoyageNo;
                }

                if (!string.IsNullOrWhiteSpace(_bookingContainer.ExpVoyageNo))
                {
                    var portScheduleId = _expVoyages
                       .Where(x => x.ExpVoyageNo == _bookingContainer.ExpVoyageNo)
                       .Select(x => x.PortScheduleId)
                       .FirstOrDefault();

                    _mstBookingList = await MstBookingQueryService.FetchByPortScheduleIdAndOperatorCdAsync(portScheduleId, _operatorCd);
                    _iniMstBookingList = _mstBookingList;

                    if (_mstBookingList?.Count == 1)
                        _bookingContainer.BookingNo = _mstBookingList.FirstOrDefault().BookingNo;
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ExpVoyageSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _mstBookingList.Clear();
                _bookingContainer.ExpVoyageNo = "";
                _bookingContainer.BookingNo = "";
                if (string.IsNullOrWhiteSpace(e.Value.ToString())) return;

                _bookingContainer.ExpVoyageNo = e.Value.ToString().ToUpper();

                var portScheduleId = _expVoyages
                       .Where(x => x.ExpVoyageNo == _bookingContainer.ExpVoyageNo)
                       .Select(x => x.PortScheduleId)
                       .FirstOrDefault();

                _mstBookingList = await MstBookingQueryService.FetchByPortScheduleIdAndOperatorCdAsync(portScheduleId, _operatorCd);
                _iniMstBookingList = _mstBookingList;

                if (_mstBookingList?.Count == 1)
                    _bookingContainer.BookingNo = _mstBookingList.FirstOrDefault().BookingNo;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private string SetVesselCodeColor()
        {
            if (String.IsNullOrWhiteSpace(_bookingContainer.VesselCd))
                return $"background-color:{_vesselCdBackgroundColor};";

            var vesselColor = _vessels.GetSelectedVesselColor(_bookingContainer.VesselCd);
            return vesselColor;
        }

        private void ShippingLineSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _bookingContainer.ShippingNmEng = "";
                _bookingContainer.ShippingCd = "";
                if (string.IsNullOrWhiteSpace(e.Value.ToString())) return;

                _bookingContainer.ShippingCd = e.Value.ToString().ToUpper();
                _bookingContainer.ShippingNmEng = _msmShippingLineList.FindShippingNmJpnByShippingCd(_bookingContainer.ShippingCd);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BookingContainerOKBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ValidateBookingContainerData();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;

                    await FocusOkButtonForErrorModalAsync();

                    return;
                }

                await SaveBookingContainerAsync();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    await FocusOkButtonForErrorModalAsync();

                    return;
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SaveBookingContainerAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var mstBooking = _mstBookingList.FirstOrDefault(x => x.BookingNo == _bookingContainer.BookingNo.ToUpper());
                var mstContainer = await MstContainerQueryService.FetchByPortscheduleIdAndBookingIdAndConatinerSizeAndContainerTypeAndOperatorCdAsync(mstBooking, _bookingContainer.ContainerSize, _bookingContainer.ContainerType, _bookingContainer.ShippingCd, _operatorCd);

                if (mstContainer == null)
                {
                    _errorMessages.Add($"本船[{_bookingContainer.VesselCd}]/輸出VOY[{_bookingContainer.ExpVoyageNo}]/Booking_NO[{_bookingContainer.BookingNo.ToUpper()}]：コンテナ番号を登録できるBooking枠がありません。");
                    _containerSizeBackgroundColor = DefaultColor.ErrorColor;
                    _containerTypeBackgroundColor = DefaultColor.ErrorColor;
                    _freightFormBackgroundColor = DefaultColor.ErrorColor;
                    _isVesselCd = true;
                    return;
                }

                mstBooking.FreightformCd = _bookingContainer.FreightformCd.ToUpper();
                mstBooking.Pod = _bookingContainer.Pod.ToUpper();
                mstBooking.FinalDestinationCd = _bookingContainer.FinalDestinationCd.ToUpper();
                mstBooking.LastUpdatedByCd = _operatorCd;

                mstContainer.ContainerNo = _bookingContainer.ContainerNo;
                mstContainer.ContainerHeight = _bookingContainer.ContainerHeight;
                mstContainer.VesselCd = _bookingContainer.VesselCd;
                mstContainer.VesselNmJpn = _bookingContainer.VesselName;
                mstContainer.ShippingCd = _bookingContainer.ShippingCd;
                mstContainer.ShippingNmJpn = _bookingContainer.ShippingNmEng;
                mstContainer.FinalDestinationCd = _bookingContainer.FinalDestinationCd?.ToUpper();
                mstContainer.Pod = _bookingContainer.Pod?.ToUpper();
                mstContainer.FreightformCd = _bookingContainer.FreightformCd?.ToUpper();
                mstContainer.ImpOrExp = 2;
                mstContainer.UpdateDt = DateTime.Now;
                mstContainer.LastUpdatedByCd = _operatorCd;

                await BookingContainerSaveTransactionService.SaveBookingContainerAsync(mstBooking, mstContainer);

                _tempContainer = mstContainer;
                _isBookingContainerRegisterSuccess = true;
                _showsSavedMessageModal = true;
                await FocusOkButtonForSaveModalAsync();
            }
            catch (DataNotFoundException ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ValidateBookingContainerData()
        {
            _errorMessages.Clear();
            ResetInputErrors();

            if (string.IsNullOrWhiteSpace(_bookingContainer.ContainerSize))
            {
                _containerSizeBackgroundColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「SIZE」が選択されていません。");
                _isSizeTypeError = true;
            }

            if (string.IsNullOrWhiteSpace(_bookingContainer.ContainerType))
            {
                _containerTypeBackgroundColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「TYPE」が選択されていません。");
                _isContainerTypeError = true;
            }

            if (string.IsNullOrWhiteSpace(_bookingContainer.ContainerHeight))
            {
                _containerHeightBackgroundColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「高さ」が選択されていません。");
                _isContainerHeightError = true;
            }

            if (string.IsNullOrWhiteSpace(_bookingContainer.VesselCd))
            {
                _vesselCdBackgroundColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「本船」が選択されていません。");
                _isVesselCd = true;
            }

            if (string.IsNullOrWhiteSpace(_bookingContainer.ExpVoyageNo))
            {
                _expVoyageBackgroundColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「輸出VOY」が選択されていません。");
                _isExpVoyageNoError = true;
            }
            else
            {
                var expVoyageNo = _expVoyages.FirstOrDefault(x => x.ExpVoyageNo == _bookingContainer.ExpVoyageNo);

                if (expVoyageNo == null)
                {
                    _expVoyageBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(string.Format("選択された本船に輸出VOY「{0}」がありません。", _bookingContainer.ExpVoyageNo));
                }
            }

            if (string.IsNullOrWhiteSpace(_bookingContainer.ShippingCd))
            {
                _shippingCdBackgroundColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「船社」が選択されていません。");
                _isShippingCdError = true;
            }

            if (string.IsNullOrWhiteSpace(_bookingContainer.BookingNo))
            {
                _bookingNoBackgroundColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「BOOKING NO」を入力してください。");
                _isBookingNoError = true;
            }
            else
            {
                var bookingNo = _mstBookingList.FirstOrDefault(x => x.BookingNo == _bookingContainer.BookingNo.ToUpper());

                if (bookingNo == null)
                {
                    _bookingNoBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(string.Format("選択された本船と輸出VOYにBOOKING NO「{0}」がありません。", _bookingContainer.BookingNo.ToUpper()));
                }
            }

            if (string.IsNullOrWhiteSpace(_bookingContainer.FreightformCd))
            {
                _freightFormBackgroundColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「F/E」が選択されていません。");
                _isFreightformCd = true;
            }

            if (string.IsNullOrWhiteSpace(_bookingContainer.Pod))
            {
                _podBackgroundColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「POD」が選択されていません。");
                _isPodError = true;
            }

            if (string.IsNullOrWhiteSpace(_bookingContainer.FinalDestinationCd))
            {
                _fDestBackgroundColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「F.DEST」が選択されていません。");
                _isFinalDestinationCd = true;
            }
        }

        private void ResetInputErrors()
        {
            _containerSizeBackgroundColor = DefaultColor.BackColor;
            _containerTypeBackgroundColor = DefaultColor.BackColor;
            _containerHeightBackgroundColor = DefaultColor.BackColor;
            _vesselCdBackgroundColor = DefaultColor.BackColor;
            _expVoyageBackgroundColor = DefaultColor.BackColor;
            _shippingCdBackgroundColor = DefaultColor.BackColor;
            _bookingNoBackgroundColor = DefaultColor.BackColor;
            _freightFormBackgroundColor = DefaultColor.BackColor;
            _podBackgroundColor = DefaultColor.BackColor;
            _fDestBackgroundColor = DefaultColor.BackColor;
            _inputGrossWeightBackColor = DefaultColor.BackColor;
            _inputPrinterBackColor = DefaultColor.BackColor;
            _inputSeal1BackColor = DefaultColor.BackColor;
            _inputSeal2BackColor = DefaultColor.BackColor;
            _inputSeal3BackColor = DefaultColor.BackColor;
            _inputReseal1BackColor = DefaultColor.BackColor;
            _inputReseal2BackColor = DefaultColor.BackColor;
            _inputReseal3BackColor = DefaultColor.BackColor;
            _inputSetReeferTempBackColor = DefaultColor.BackColor;
            _inputVentOpenRateBackColor = DefaultColor.BackColor;
            _inputAmountOfVentilationBackColor = DefaultColor.BackColor;
        }

        private async Task CloseContinueModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseContinueModalButton_OnClickAsync));
            try
            {
                _showsErrorMessageModal = false;
                _isNotError = false;

                if (_errorMessages.Any())
                    _errorMessages.Clear();

                await FocusContainerNoAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseContinueModalButton_OnClickAsync));
        }

        private async Task YesContinueButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesContinueButton_OnClickAsync));
            try
            {
                _showsErrorMessageModal = false;
                _errorMessages.Clear();
                _isNotError = false;

                if (!string.IsNullOrWhiteSpace(_tempContainer.ContainerNo) && _tempContainer.ContainerNo != _inputContainerNo)
                {
                    await UpdateContainerNoAsync(_tempContainer.ContainerInfoId);
                    await UpdateContainerDemageAsync(_tempContainer.ContainerNo);
                }

                await LoadContainerDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesContinueButton_OnClickAsync));
        }

        private async Task BookingContainerCloseBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsBookingContainerRegisterModal = false;
                NavigationManager.NavigateTo("/GT03");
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
                _isDisabledFixBtn = true;
                _showsSavedMessageModal = false;
                _showsBookingContainerRegisterModal = false;
                _isDangerImdgUnError = false;
                _isBookingVesselError = false;
                _showsBookingVesselErrorMessageModal = false;
                _msmPrinterList.Clear();

                if (_isRegisterSuccess)
                {
                    ClearDisplayData();
                    NavigationManager.NavigateTo("/GT03");
                }
                else
                {
                    if (_isBookingContainerRegisterSuccess)
                        await FocusGrossWeightAsync();
                    else
                        await FocusContainerNoAsync();

                    await FindContainerAndPortScheduleData();
                    await DisplayBookingContainerData();
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CancelBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _inputContainerNo = "";
                _isDisabledFixBtn = true;

                if (_selectedBlContainerList.Any())
                {
                    if (_selectedBlContainerList.FirstOrDefault().ContainerNo == _regBookingContainer)
                    {
                        await UpdateContainerNoAsync(_selectedBlContainerList.FirstOrDefault().ContainerInfoId);
                        await UpdateContainerDemageAsync(_tempContainer.ContainerNo);

                        _showsDeletedBookingContainerMessageModal = true;
                        await FocusDeleteSuccessfulAsync();
                    }
                    else
                    {
                        NavigationManager.NavigateTo("/GT03");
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

        private async Task OkBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (_isSearchProcess) return;
                _isSearchProcess = true;
                ShowLoadingIcon();

                _isDisabledOkBtn = true;
                _errorMessages.Clear();
                ResetInputErrors();

                if (_gt005DataForGridView.GrossWeight == null)
                {
                    _inputGrossWeightBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("G/W が入力されていません。");
                    _isValidGrossWeightFormat = true;
                }
                else if (!_gt005DataForGridView.GrossWeight.MatchesGrossWeightFormat())
                {
                    _inputGrossWeightBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「G/W」は0以上99999.999以下の整数(半角)で入力してください。");
                    _isValidGrossWeightFormat = true;
                }

                if (_gt005DataForGridView.FreightformCd != "E" && string.IsNullOrWhiteSpace(_gt005DataForGridView.Seal1))
                {
                    _errorMessages.Add("SEAL_NO が入力されていません。");
                    _inputSeal1BackColor = DefaultColor.ErrorColor;
                    _isValidSeal1Format = true;
                }
                else if (!_gt005DataForGridView.Seal1.MatchesSealFormat())
                {
                    _errorMessages.Add("「SEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
                    _inputSeal1BackColor = DefaultColor.ErrorColor;
                    _isValidSeal1Format = true;
                }

                if (!string.IsNullOrWhiteSpace(_gt005DataForGridView.Seal2))
                {
                    if (!_gt005DataForGridView.Seal2.MatchesSealFormat())
                    {
                        _errorMessages.Add("「SEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputSeal2BackColor = DefaultColor.ErrorColor;
                        _isValidSeal2Format = true;
                    }
                }

                if (!string.IsNullOrWhiteSpace(_gt005DataForGridView.Seal3))
                {
                    if (!_gt005DataForGridView.Seal3.MatchesSealFormat())
                    {
                        _errorMessages.Add("「SEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputSeal3BackColor = DefaultColor.ErrorColor;
                        _isValidSeal3Format = true;
                    }
                }

                if (!string.IsNullOrWhiteSpace(_gt005DataForGridView.Reseal1))
                {
                    if (!_gt005DataForGridView.Reseal1.MatchesResealFormat())
                    {
                        _errorMessages.Add("「RESEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputReseal1BackColor = DefaultColor.ErrorColor;
                        _isValidReseal1Format = true;
                    }
                }

                if (!string.IsNullOrWhiteSpace(_gt005DataForGridView.Reseal2))
                {
                    if (!_gt005DataForGridView.Reseal2.MatchesResealFormat())
                    {
                        _errorMessages.Add("「RESEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputReseal2BackColor = DefaultColor.ErrorColor;
                        _isValidReseal2Format = true;
                    }
                }

                if (!string.IsNullOrWhiteSpace(_gt005DataForGridView.Reseal3))
                {
                    if (!_gt005DataForGridView.Reseal3.MatchesResealFormat())
                    {
                        _errorMessages.Add("「RESEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputReseal3BackColor = DefaultColor.ErrorColor;
                        _isValidReseal3Format = true;
                    }
                }

                bool isReeferItem = !_gt005DataForGridView.IsNotReeferItem == true;
                bool isFreightFormF = _gt005DataForGridView.FreightformCd == "F";
                bool isDryFlagOff = _gt005DataForGridView.AsDryFlg.GetValueOrDefault() != 1;

                bool requiresReeferTemp = isReeferItem && isFreightFormF && isDryFlagOff;

                if (requiresReeferTemp)
                {
                    if (string.IsNullOrWhiteSpace(_gt005DataForGridView.SetReeferTemp))
                    {
                        _errorMessages.Add("設定温度が登録されていません。");
                        _inputSetReeferTempBackColor = DefaultColor.ErrorColor;
                        _isValidSetReeferTempFormat = true;
                    }
                    else if (!_gt005DataForGridView.SetReeferTemp.MatchesReeferTempFormat())
                    {
                        _errorMessages.Add("「設定温度」は-99.9以上99.9以下の数値(半角、小数点以下第1位まで)で入力してください。");
                        _inputSetReeferTempBackColor = DefaultColor.ErrorColor;
                        _isValidSetReeferTempFormat = true;
                    }
                    else
                    {
                        bool isCelsius = _gt005DataForGridView.SetReeferUnit.GetValueOrDefault() == 0;
                        _gt005DataForGridView.RadioSetReeferUnit = isCelsius ? 1 : 2;
                        _gt005DataForGridView.SetReeferUnit = isCelsius ? 0 : 1;
                    }
                }

                if (_gt005DataForGridView.VentOpenRate.HasValue && !string.IsNullOrWhiteSpace(_gt005DataForGridView.AmountOfVentilation))
                {
                    _errorMessages.Add("「開度」と「換気量」はどちらか一方のみを入力してください。");
                    _inputVentOpenRateBackColor = DefaultColor.ErrorColor;
                    _inputAmountOfVentilationBackColor = DefaultColor.ErrorColor;
                    _isValidVentilatorOpeningDivFormat = true;
                }

                if (!_gt005DataForGridView.VentOpenRate.MatchesVentOpenRateFormat())
                {
                    _errorMessages.Add("「開度」は0以上100以下の数値(半角、小数点以下第1位まで)で入力してください。");
                    _inputVentOpenRateBackColor = DefaultColor.ErrorColor;
                    _isValidVentilatorOpeningDivFormat = true;
                }

                if (!_gt005DataForGridView.AmountOfVentilation.MatchesAmountOfVentilationFormat())
                {
                    _errorMessages.Add("「換気量」は0以上9999以下の整数(半角)で入力してください。");
                    _inputAmountOfVentilationBackColor = DefaultColor.ErrorColor;
                    _isValidAmountOfVentilationFormat = true;
                }

                if (string.IsNullOrWhiteSpace(_printerNo))
                {
                    _errorMessages.Add("プリンタが設定されていません。");
                    _inputPrinterBackColor = DefaultColor.ErrorColor;
                    _isValidPrinter = true;
                }

                if (_errorMessages.Any())
                {
                    await ShowErrorModalAsync();
                    return;
                }

                _saveMstContainer = _gt005DataForGridView.ConvertToMstContainerForGate(_userName, _container);

                if (IsImdgUn(_saveMstContainer) && DateTime.Now < _portSchedule?.HazardCyOpenDate)
                {
                    _errorMessages.Add($"危険品のCYオープン日 [{_portSchedule?.HazardCyOpenDate:yyyy/MM/dd HH:mm}] 前です。受付しますか。");
                    _isDangerImdgUnError = true;
                    _isBookingVesselError = true;
                    _showsBookingVesselErrorMessageModal = true;
                    await FocusOkButtonForBookingVesselErrorModalAsync();
                    return;
                }

                await SaveGateDataAsync(_saveMstContainer);

                await Task.Delay(500);
                StateHasChanged();

                if (_showsSavedMessageModal)
                    await _focusSaveSuccessfulButton.FocusAsync();
                else
                    await _focusErrorModalOkButton.FocusAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchProcess = false;
                _isDisabledOkBtn = false;
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask ShowErrorModalAsync()
        {
            _isNotError = false;
            _showsErrorMessageModal = true;
            await FocusOkButtonForErrorModalAsync();
        }

        private async ValueTask SaveGateDataAsync(MstContainer mstContainer)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                // Build GateIn F/E
                var (cstostGateinF, cstostGateinE) = BuildGateInData(mstContainer);

                var cstostGatein = _gt005DataForGridView.ConvertCstostGatein(_userName);
                cstostGatein.BerthId = _gateUserCd;
                cstostGatein.GateLaneNo = _gateUserCd;

                var mstEir = _gt005DataForGridView.ConvertToMstEir(_userName);
                mstEir.DrayNmJpn = mstContainer.DrayNmJpn ?? "";
                mstEir.ShippingCd = mstContainer.ShippingCd ?? "";
                mstEir.ShippingNmJpn = mstContainer.ShippingNmJpn ?? "";
                mstEir.PlaceOfArrivalNm = mstContainer.PlaceOfArrivalNm ?? "";
                mstEir.Pod = mstContainer.Pod ?? "";
                mstEir.FinalDestinationCd = mstContainer.FinalDestinationCd ?? "";
                mstEir.ReceptGateArea = _gateUserCd;
                mstEir.CargoManagedNo = _booking?.BookingNo;
                mstEir.CargoOwner = _booking?.ShipperNm;
                mstEir.VesselNmJpn = _booking?.VesselNmJpn;
                mstEir.VoyageNo = _booking?.VoyageNo;

                var containerDemageDetailsList = new List<MstContainerDamageDetail>();

                var containerDamage = await MstContainerDemagesQueryService.FetchByContainerNoAsync(mstEir.ContainerNo);
                var printers = await MsmPrintersQueryService.FetchByPrinterNoAsync(_printerNo);

                if (containerDamage != null)
                    containerDemageDetailsList = await MstContainerDemageDetailsQueryService.FetchAllContainerListByContainerNoAsync(containerDamage.Id);

                var permission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(_container.ContainerInfoId) ?? new MstPermission();

                if (permission.PermitId == 0)
                {
                    permission.ContainerInfoId = _container.ContainerInfoId;
                    permission.PortScheduleId = _container.PortScheduleId;
                    permission.ContainerNo = _container.ContainerNo;
                    permission.ImpOrExp = _container.ImpOrExp;
                    permission.BookingId = _booking.BookingId;
                    permission.BookingNo = _booking.BookingNo;
                    permission.LastUpdatedByCd = _operatorCd;
                }

                if (!string.IsNullOrWhiteSpace(_tempContainer.ContainerNo) && _tempContainer.ContainerNo != _inputContainerNo)
                    permission.ContainerNo = _tempContainer.ContainerNo;
                else
                    permission.ContainerNo = mstContainer.ContainerNo;

                var errorMessage = await CstostGateInFTransactionService.SaveCstostGateInFTransactionAsync(cstostGateinF, cstostGateinE, mstContainer, permission, mstEir, containerDemageDetailsList, printers, cstostGatein, ValidationMessage);

                if (string.IsNullOrWhiteSpace(errorMessage))
                {
                    _isRegisterSuccess = true;
                    _showsSavedMessageModal = true;

                    await FocusOkButtonForSaveModalAsync();
                }
                else
                {
                    _isRegisterSuccess = false;
                    _errorMessages.Add(errorMessage);
                    _showsErrorMessageModal = true;
                    _isNotError = false;
                    _isValidPrinter = false;

                    await FocusOkButtonForErrorModalAsync();
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private (CstostGateinF cstostGateinF, CstostGateinE cstostGateinE) BuildGateInData(MstContainer mstContainer)
        {
            var vesselId = _portSchedule?.VesselCd ?? string.Empty;
            var line = _portSchedule?.RoutesCd ?? string.Empty;
            var gateLaneNo = _gateUserCd ?? string.Empty;
            var voyNo = _portSchedule?.ExpVoyageNo ?? string.Empty;
            var vesselownerId = _booking?.ShippingCd ?? string.Empty;
            var pol = _booking?.Pol ?? string.Empty;
            var por = _booking?.Por ?? string.Empty;
            var cstostGateinF = new CstostGateinF();
            var cstostGateinE = new CstostGateinE();

            if (mstContainer.FreightformCd == "F")
            {
                cstostGateinF = _gt005DataForGridView.ConvertCstostGateinF(_userName);
                cstostGateinF.BerthId = gateLaneNo;
                cstostGateinF.GateLaneNo = gateLaneNo;
                cstostGateinF.VesselId = vesselId;
                cstostGateinF.VesselownerId = vesselownerId;
                cstostGateinF.VoyNo = voyNo;
                cstostGateinF.Line = line;
                cstostGateinF.BookingNo = _booking?.BookingNo ?? string.Empty;
                cstostGateinF.Pol = pol;
                cstostGateinF.PlaceOfReceipt = por;
            }
            else if (mstContainer.FreightformCd == "E")
            {
                cstostGateinE = _gt005DataForGridView.ConvertCstostGateinE(_userName);
                cstostGateinE.BerthId = gateLaneNo;
                cstostGateinE.GateLaneNo = gateLaneNo;
                cstostGateinE.VesselId = vesselId;
                cstostGateinE.VoyNo = voyNo;
                cstostGateinE.Line = line;
                cstostGateinE.RankCd = mstContainer.RankCd;
                cstostGateinE.VesselownerId = vesselownerId;
                cstostGateinE.Pol = pol;
                cstostGateinE.PlaceOfReceipt = por;
            }
            return (cstostGateinF, cstostGateinE);
        }

        private async Task FixBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var container = await MsmContainerQueryService.FetchByContainerNoAsync(_gt005DataForGridView.ContainerNo);

                if (container is null)
                {
                    _errorMessages.Add(ErrorMessage._searchContainerNotFound);
                    _showsErrorMessageModal = true;
                    await FocusOkButtonForErrorModalAsync();
                    return;
                }

                var shippingLine = _msmShippingLineList.FindByShippingCd(container.ShippingCd);
                _containerItem = new ContainerDataForGridView(container, shippingLine);

                if (_containerItem.ContainerProductionDate.HasValue)
                    _containerItem.ContainerProductionDateTextColor = DefaultColor.TextColor;
                else
                    _containerItem.ContainerProductionDateTextColor = DefaultColor.DateEmptyTextColor;

                _showsContainerUpdateModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ReloadDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _containerDataList.Clear();

                var mstContainer = _gt005DataForGridView.ConvertToMstContainer(_containerItem, _userName);
                await MstContainerCommandService.ContainerSaveForGateAsync(mstContainer);

                var container = await MstContainerQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                await DisplayContainerListData(_portSchedule);

                var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(_containerItem.ContainerNo);

                _bookingContainer.ContainerNo = msmContainer.ContainerNo;
                _bookingContainer.ContainerSize = msmContainer.ContainerSizeCd;
                _bookingContainer.ContainerType = msmContainer.ContainerTypeCd;
                _bookingContainer.ContainerHeight = msmContainer.ContainerHeightCd;

                _showsContainerUpdateModal = false;

                await FocusVesselCdInputBoxAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        public async Task CheckSetReeFerUnit_OnChange(int setReeferUnit)
        {
            try
            {
                if (setReeferUnit == 1)
                    _gt005DataForGridView.SetReeferUnit = 0;
                else
                    _gt005DataForGridView.SetReeferUnit = 1;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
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

        private string CurrentSelectedContainerCountLabel
           => $"{_selectedBlContainerList.Count}/{_containerDataList.Count}";

        private string GetSelectedBlContainerRowStyle(ContainerDataListItems containerData, int rowIndex)
        {
            return _selectedBlContainerList.Contains(containerData) ? ListStyle.Row.Selected : "";
        }

        private void HandleEnterKey(KeyboardEventArgs e, ElementReference nextFocusElement)
        {
            if (e.Key == "Enter" || e.Key == "NumpadEnter")
                nextFocusElement.FocusAsync();
        }

        private async Task OpenContainerCreationModal_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _containerItem = new ContainerDataForGridView();
                _containerItem.ContainerNo = _inputContainerNo.ToUpper();
                _containerItem.ContainerProductionDate = DateTime.Now;

                var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(_containerItem.ContainerNo);

                if (msmContainer != null)
                {
                    var shippingLine = _msmShippingLineList.FindByShippingCd(msmContainer.ShippingCd);

                    _containerItem = new ContainerDataForGridView(msmContainer, shippingLine);
                    _showsContainerUpdateModal = true;
                }
                else
                    _showsContainerCreationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ReloadContainerDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(_containerItem.ContainerNo);
                if (msmContainer != null)
                {
                    _bookingContainer.ContainerSize = msmContainer.ContainerSizeCd;
                    _bookingContainer.ContainerType = msmContainer.ContainerTypeCd;
                    _bookingContainer.ContainerHeight = msmContainer.ContainerHeightCd;
                    await FocusVesselCdInputBoxAsync();
                }
                else
                {
                    await FocusSettingBtnAsync();
                }
                _showsContainerCreationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private string ValidationMessage(string containerNo, string statusCd)
        {
            var errMsg = string.Format("コンテナ番号[{0}]は登録できませんでした。", containerNo);

            return string.IsNullOrEmpty(statusCd) ? errMsg : errMsg + $"<br>Error Code = [{statusCd}]";
        }

        private async Task CloseErrorMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                _showsErrorMessageModal = false;
                _showsCancelMessageModal = false;

                NavigationManager.NavigateTo("/GT03");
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
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                _showsCancelMessageModal = false;
                _errorMessages.Clear();

                var permission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(_container.ContainerInfoId);
                var gateInC = _gt005DataForGridView.ConvertGateInC(_userName);

                gateInC.ContainerNo = _inputContainerNo;

                var statusCd = await CstostGateInCTransactionService.CstostGateInCTransactionAsync(permission, gateInC);

                if (statusCd != null)
                {
                    if (statusCd == 0)
                        _errorMessages.Add("受付済の作業をキャンセルしました。");
                    else
                        _errorMessages.Add(string.Format("キャンセルできませんでした。" + $"<br>Error Code = [{statusCd}]"));
                }
                else
                {
                    _errorMessages.Add(string.Format("コンテナ番号[{0}]はキャンセルできませんでした。", _inputContainerNo));
                }

                _showsErrorMessageModal = true;
                _isNotError = false;
                await FocusOkButtonForErrorModalAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private async Task ChangeForPrinterNo(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var value = e.Value?.ToString()?.Trim();
                if (string.IsNullOrWhiteSpace(value)) return;

                _printerNo = value;

                await sessionStorage.SetAsync("PrinterNo" + _currentBerthCd, _printerNo);
                await CheckErrorExit();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task HandleKeyUpAsync(KeyboardEventArgs e, ElementReference nextFocusElement, string selectOrder)
        {
            const string DELETE = "Delete";
            switch (selectOrder)
            {
                case SELECT_ORDER_1:
                    if (!string.IsNullOrWhiteSpace(_bookingContainer.VesselCd))
                    {
                        var mstPortSchedule = _iniMstPortSchedules.FirstOrDefault(portSchedule => portSchedule.VesselCd == _bookingContainer.VesselCd);
                        if (mstPortSchedule == null)
                            e.Key = DELETE;
                    }
                    break;

                case SELECT_ORDER_2:
                    if (!string.IsNullOrWhiteSpace(_bookingContainer.ExpVoyageNo))
                    {
                        var mstPortSchedule = _iniExpVoyages.FirstOrDefault(portSchedule => portSchedule.ExpVoyageNo == _bookingContainer.ExpVoyageNo);
                        if (mstPortSchedule == null)
                            e.Key = DELETE;
                    }
                    break;

                case SELECT_ORDER_3:
                    if (!string.IsNullOrWhiteSpace(_bookingContainer.ShippingCd))
                    {
                        var msmShippingLine = _msmShippingLineList.FirstOrDefault(shippingLine => shippingLine.ShippingCd == _bookingContainer.ShippingCd);
                        if (msmShippingLine == null)
                            e.Key = DELETE;
                    }
                    break;

                case SELECT_ORDER_4:
                    if (!string.IsNullOrWhiteSpace(_bookingContainer.BookingNo))
                    {
                        var mstBooking = _iniMstBookingList.FirstOrDefault(booking => booking.BookingNo == _bookingContainer.BookingNo.ToUpper());
                        if (mstBooking == null)
                            e.Key = DELETE;
                    }
                    break;

                case SELECT_ORDER_5:
                    if (!string.IsNullOrWhiteSpace(_bookingContainer.FreightformCd))
                    {
                        var freightFormCd = FreightFormEnum.AllFreightForms.FirstOrDefault(freightForm => freightForm.Code == _bookingContainer.FreightformCd.ToUpper());
                        if (freightFormCd == null)
                            e.Key = DELETE;
                    }
                    break;

                case SELECT_ORDER_6:
                    if (!string.IsNullOrWhiteSpace(_bookingContainer.Pod))
                    {
                        var msmPort = _iniMsmPortsList.FirstOrDefault(port => port.PortCd == _bookingContainer.Pod.ToUpper());
                        if (msmPort == null)
                            e.Key = DELETE;
                    }
                    break;

                case SELECT_ORDER_7:
                    if (!string.IsNullOrWhiteSpace(_bookingContainer.FinalDestinationCd))
                    {
                        var msmPort = _iniMsmPortsList.FirstOrDefault(port => port.PortCd == _bookingContainer.FinalDestinationCd.ToUpper());
                        if (msmPort == null)
                            e.Key = DELETE;
                    }
                    break;
            }

            if (e.Key == DELETE)
            {
                switch (selectOrder)
                {
                    case SELECT_ORDER_1:
                        _bookingContainer.VesselName = "";
                        _bookingContainer.VesselCd = "";
                        _bookingContainer.ExpVoyageNo = "";
                        _bookingContainer.BookingNo = "";
                        _mstBookingList.Clear();
                        _expVoyages.Clear();
                        _mstPortSchedules = _iniMstPortSchedules;

                        await Task.Run(async () =>
                        {
                            await ClearInputDataList.ClearInputData("GT005_VesselCd_Input");
                        });
                        break;

                    case SELECT_ORDER_2:
                        _bookingContainer.ExpVoyageNo = "";
                        _bookingContainer.BookingNo = "";
                        _mstBookingList.Clear();
                        _expVoyages = _iniExpVoyages;

                        await Task.Run(async () =>
                        {
                            await ClearInputDataList.ClearInputData("GT005_ExpVoyage_Input");
                        });
                        break;

                    case SELECT_ORDER_3:
                        _bookingContainer.ShippingCd = "";
                        _bookingContainer.ShippingNmEng = "";
                        _msmShippingLinesForBookingContainer = _msmShippingLineList;

                        await Task.Run(async () =>
                        {
                            await ClearInputDataList.ClearInputData("GT005_ShippingCd_Input");
                        });
                        break;

                    case SELECT_ORDER_4:
                        _bookingContainer.BookingNo = "";
                        _mstBookingList = _iniMstBookingList;

                        await Task.Run(async () =>
                        {
                            await ClearInputDataList.ClearInputData("GT005_BookingNo_Input");
                        });
                        break;

                    case SELECT_ORDER_5:
                        _bookingContainer.FreightformCd = "";

                        await Task.Run(async () =>
                        {
                            await ClearInputDataList.ClearInputData("GT005_Fe_Input");
                        });
                        break;

                    case SELECT_ORDER_6:
                        _bookingContainer.Pod = "";
                        _msmPortsList = _iniMsmPortsList;

                        await Task.Run(async () =>
                        {
                            await ClearInputDataList.ClearInputData("GT005_Pod_Input");
                        });
                        break;

                    case SELECT_ORDER_7:
                        _bookingContainer.FinalDestinationCd = "";
                        _msmPortsForFdest = _iniMsmPortsList;

                        await Task.Run(async () =>
                        {
                            await ClearInputDataList.ClearInputData("GT005_FDest_Input");
                        });
                        break;
                }
            }
            else
            {
                HandleEnterKey(e, nextFocusElement);
            }
        }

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
                _errorMessages.Add("予期せぬ障害が発生しました。");
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ExpVoyageSelectBox_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e == null) return;

                var inputValue = e.Value.ToString();

                if (!string.IsNullOrWhiteSpace(inputValue))
                {
                    _expVoyages = _iniExpVoyages
                        .Where(x => x.ExpVoyageNo.StartsWith(inputValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                else
                {
                    _expVoyages = _iniExpVoyages;
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ShippingLineSelectBox_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e == null) return;

                var inputValue = e.Value.ToString();

                if (!string.IsNullOrWhiteSpace(inputValue))
                {
                    _msmShippingLinesForBookingContainer = _msmShippingLineList
                        .Where(x => x.ShippingCd.StartsWith(inputValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                else
                {
                    _msmShippingLinesForBookingContainer = _msmShippingLineList;
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BookingNoSelectBox_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _bookingContainer.FreightformCd = "";
                _bookingContainer.Pod = "";
                _bookingContainer.FinalDestinationCd = "";

                if (e == null) return;

                var inputValue = e.Value.ToString();

                if (!string.IsNullOrWhiteSpace(inputValue))
                {
                    _mstBookingList = _iniMstBookingList
                        .Where(x => x.BookingNo.StartsWith(inputValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    var mstBooking = _mstBookingList.FirstOrDefault(x => x.BookingNo.Equals(inputValue, StringComparison.OrdinalIgnoreCase));

                    if (mstBooking is not null)
                    {
                        _bookingContainer.FreightformCd = _mstBookingList?.FirstOrDefault()?.FreightformCd;
                        _bookingContainer.Pod = _mstBookingList?.FirstOrDefault()?.Pod;
                        _bookingContainer.FinalDestinationCd = _mstBookingList?.FirstOrDefault()?.FinalDestinationCd;
                        await FocusBookingContainerRegisterModalAsync();
                    }
                }
                else
                {
                    _mstBookingList = _iniMstBookingList;
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task PodSelectBox_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e == null) return;

                var inputValue = e.Value.ToString();

                if (!string.IsNullOrWhiteSpace(inputValue))
                {
                    _msmPortsList = _iniMsmPortsList
                        .Where(x => x.PortCd.StartsWith(inputValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                else
                {
                    _msmPortsList = _iniMsmPortsList;
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task FdestSelectBox_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e == null) return;

                var inputValue = e.Value.ToString();

                if (!string.IsNullOrWhiteSpace(inputValue))
                {
                    _msmPortsForFdest = _iniMsmPortsList
                        .Where(x => x.PortCd.StartsWith(inputValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                else
                {
                    _msmPortsForFdest = _iniMsmPortsList;
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task FocusOkButtonForErrorModalAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusErrorModalOkButton.FocusAsync();
        }

        private async Task FocusVesselCdInputBoxAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusVesselCd.FocusAsync();
        }

        private async Task FocusExpVoyageInputBoxAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusExpVoyage.FocusAsync();
        }

        private async Task FocusShippingCdInputBoxAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusShippingCd.FocusAsync();
        }

        private async Task FocusBookingNoInputBoxAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusBookingNo.FocusAsync();
        }

        private async Task FocusFEInputBoxAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusFE.FocusAsync();
        }

        private async Task FocusPodInputBoxAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusPod.FocusAsync();
        }

        private async Task FocusFDestInputBoxAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusFDest.FocusAsync();
        }

        private async Task FocusContainerNoAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusContainerNo.FocusAsync();
        }

        private async Task FocusOkButtonForSaveModalAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusSaveSuccessfulButton.FocusAsync();
        }

        private async Task FocusGrossWeightAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusGrossWeight.FocusAsync();
        }

        private async Task FocusPrinterAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusPrinterbox.FocusAsync();
        }

        private async Task FocusNoContinueAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusNoContinueButton.FocusAsync();
        }

        private async Task FocusSeal1Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusSeal1Input.FocusAsync();
        }

        private async Task FocusSeal2Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusSeal2Input.FocusAsync();
        }

        private async Task FocusSeal3Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusSeal3Input.FocusAsync();
        }

        private async Task FocusReSeal1Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusReSeal1Input.FocusAsync();
        }

        private async Task FocusReSeal2Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusReSeal2Input.FocusAsync();
        }

        private async Task FocusReSeal3Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusReSeal3Input.FocusAsync();
        }

        private async Task FocusSetReeferTempAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusSetReeferTempInput.FocusAsync();
        }

        private async Task FocusVentilatorOpeningDivAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusVentilatorOpeningDiv.FocusAsync();
        }

        private async Task FocusAmountOfVentilationAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusAmountOfVentilationInput.FocusAsync();
        }

        private async Task FocusCancelBtnAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusCancelButton.FocusAsync();
        }

        private async Task FocusSettingBtnAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusSettingButton.FocusAsync();
        }

        private async Task FocusOkButtonAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusOkButton.FocusAsync();
        }

        private async Task BookingContainerDmgBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (_isProgramaticFocus)
                {
                    _isProgramaticFocus = false;
                    return;
                }

                _showsContainerDmgModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseContainerDamageUpdateModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsContainerDmgModal = false;

                var isContainerDamageExist = await MstContainerDemagesQueryService.HasContainerNoAsync(_gt005DataForGridView.ContainerNo);
                _gt005DataForGridView.ContainerDamageFlg = isContainerDamageExist;

                await FocusDamageConfirmButtonAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task HandleKeyForDemageConfirmButtonAsync(KeyboardEventArgs e, ElementReference nextFocusElement)
        {
            if (e.Key == "Enter" || e.Key == "NumpadEnter")
            {
                _isProgramaticFocus = true;
                await BookingContainerDmgBtn_OnClickAsync();
                await nextFocusElement.FocusAsync();
            }
        }

        private async Task FocusDamageConfirmButtonAsync()
        {
            StateHasChanged();
            await Task.Delay(500);
            await _focusDamageConfirmButton.FocusAsync();
        }

        public async Task SetReeferTempTextBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SetReeferTempTextBox_OnChangeAsync));

            try
            {
                _inputSetReeferTempBackColor = DefaultColor.BackColor;
                string newValue = e?.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(newValue))
                {
                    _gt005DataForGridView.RefFlg = false;
                    _gt005DataForGridView.SetReeferTemp = string.Empty;
                }
                else
                {
                    _gt005DataForGridView.RefFlg = true;
                    _gt005DataForGridView.SetReeferTemp = newValue;

                    if (!_gt005DataForGridView.SetReeferTemp.MatchesReeferTempFormat())
                    {
                        _errorMessages.Add("「設定温度」は-99.9以上99.9以下の数値(半角、小数点以下第1位まで)で入力してください。");
                        _inputSetReeferTempBackColor = DefaultColor.ErrorColor;
                        _isValidSetReeferTempFormat = true;
                        _showsErrorMessageModal = true;
                    }
                }
                await CheckErrorExit();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(SetReeferTempTextBox_OnChangeAsync));
        }

        private async Task EirRePrintBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsReprintModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseReprintModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsReprintModal = false;

                if (string.IsNullOrWhiteSpace(_gt005DataForGridView.ContainerNo))
                    await FocusContainerNoAsync();
                else
                    await FocusReprintButtonAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task FocusReprintButtonAsync()
        {
            StateHasChanged();
            await Task.Delay(500);
            await _focusReprintButton.FocusAsync();
        }

        private async Task EnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                _errorMessages.Clear();

                _isDisabledOkBtn = false;
                _isNotError = false;
                _inputContainerNoBackColor = DefaultColor.BackColor;
                _inputContainerNo = _inputContainerNo.ToUpper();

                if (string.IsNullOrWhiteSpace(_inputContainerNo))
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._containerNoInputRequired);
                }
                else if (!_inputContainerNo.IsUpperCaseAndNumber())
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「コンテナ番号」は半角英数字(大文字)で入力してください。");
                }

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;

                    await FocusOkButtonForErrorModalAsync();
                    return;
                }

                if (!_inputContainerNo.MatchesCheckDigitFormat())
                    throw new ArgumentException();

                if (!string.IsNullOrWhiteSpace(_tempContainer.ContainerNo) && _tempContainer.ContainerNo != _inputContainerNo)
                {
                    await UpdateContainerNoAsync(_tempContainer.ContainerInfoId);
                    await UpdateContainerDemageAsync(_tempContainer.ContainerNo);
                }

                await FindContainerDataAsync();
            }
            catch (ArgumentException ex)
            {
                _showsContainerCheckDigitErrorModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask FindContainerDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ClearDisplayData();
                var container = await MstContainerQueryService.FetchByContainerNoAndOperatorCdAsync(_inputContainerNo, _operatorCd);

                if (container is null)
                {
                    _errorMessages.Add($"コンテナ情報が見つかりません。");
                    _showsErrorMessageModal = true;
                    await FocusOkButtonForErrorModalAsync();
                    return;
                }

                ContainerInfoId = container.ContainerInfoId;
                var containerLocation = await ToscsvYardmapQueryService.FindByContainerNo(_inputContainerNo);

                if (containerLocation is not null)
                {
                    _errorMessages.Add($"入力されたコンテナ[{_inputContainerNo}]は在庫しています。");
                    _showsErrorMessageModal = true;
                    await FocusOkButtonForErrorModalAsync();
                    return;
                }

                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask UpdateContainerNoAsync(int containerInfoId)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var container = await MstContainerQueryService.FetchByContainerInfoIdAndOperatorCdAsync(containerInfoId, _operatorCd);
                var permission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(containerInfoId);

                await CstostGateInFTransactionService.UpdateMstContainerAndMstPermissionAsync(container, permission);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseDeletedBookingContainerMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsDeletedBookingContainerMessageModal = false;
                NavigationManager.NavigateTo("/GT03");
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task FocusDeleteSuccessfulAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDeleteSuccessfulButton.FocusAsync();
        }

        private async ValueTask UpdateContainerDemageAsync(string containerNo)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var containerDamage = await MstContainerDemagesQueryService.FetchContainerDemageByContainNoAsync(containerNo);

                if (containerDamage != null)
                {
                    var containerDamageDetail = await MstContainerDemageDetailsQueryService.FetchAllContainerDemageListByContainerNoAsync(containerDamage.Id);

                    containerDamage.DeleteFlg = 1;
                    containerDamage.LastUpdatedByCd = _userName;
                    containerDamage.UpdateDt = DateTime.Now;

                    var modifiedDetails = new List<MstContainerDamageDetail>();

                    foreach (var detail in containerDamageDetail)
                    {
                        detail.DeleteFlg = 1;
                        detail.LastUpdatedByCd = _userName;
                        detail.UpdateDt = DateTime.Now;

                        modifiedDetails.Add(detail);
                    }

                    await ContainerDamageTransactionService.UpdateForDeletedBookingContainer(containerDamage, containerDamageDetail);
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void AsDryFlgCheckbox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if ((bool)e.Value)
                    _gt005DataForGridView.AsDryFlg = 1;
                else
                    _gt005DataForGridView.AsDryFlg = 0;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task VentilationTextBox_OnChangeAsync(ChangeEventArgs e, string overSize)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e == null)
                {
                    Logger.WriteMethodFinished(_userName);
                    return;
                }

                switch (overSize)
                {
                    case "VentOpenRate":
                        _gt005DataForGridView.VentOpenRate = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : Convert.ToInt32(e.Value.ToString());
                        break;

                    case "AmountOfVentilation":
                        _gt005DataForGridView.AmountOfVentilation = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : e.Value.ToString();
                        break;
                }

                _gt005DataForGridView.VentilatorOpeningDiv = _gt005DataForGridView.VentOpenRate.GetValueOrDefault() + Convert.ToInt32(_gt005DataForGridView.AmountOfVentilation) > 0 ? true : false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task SelectBoxImdg_Un_Onchange(ChangeEventArgs e, string imdgUn)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e == null)
                {
                    Logger.WriteMethodFinished(_userName);
                    return;
                }

                switch (imdgUn)
                {
                    case "IMDG1":
                        _gt005DataForGridView.DangerImdg1 = e.Value.ToString();
                        break;

                    case "IMDG2":
                        _gt005DataForGridView.DangerImdg2 = e.Value.ToString();
                        break;

                    case "IMDG3":
                        _gt005DataForGridView.DangerImdg3 = e.Value.ToString();
                        break;

                    case "IMDG4":
                        _gt005DataForGridView.DangerImdg4 = e.Value.ToString();
                        break;

                    case "IMDG5":
                        _gt005DataForGridView.DangerImdg5 = e.Value.ToString();
                        break;

                    case "IMDG6":
                        _gt005DataForGridView.DangerImdg6 = e.Value.ToString();
                        break;

                    case "IMDG7":
                        _gt005DataForGridView.DangerImdg7 = e.Value.ToString();
                        break;

                    case "IMDG8":
                        _gt005DataForGridView.DangerImdg8 = e.Value.ToString();
                        break;

                    case "IMDG9":
                        _gt005DataForGridView.DangerImdg9 = e.Value.ToString();
                        break;

                    case "IMDG10":
                        _gt005DataForGridView.DangerImdg10 = e.Value.ToString();
                        break;

                    case "UN1":
                        _gt005DataForGridView.DangerUn1 = e.Value.ToString();
                        break;

                    case "UN2":
                        _gt005DataForGridView.DangerUn2 = e.Value.ToString();
                        break;

                    case "UN3":
                        _gt005DataForGridView.DangerUn3 = e.Value.ToString();
                        break;

                    case "UN4":
                        _gt005DataForGridView.DangerUn4 = e.Value.ToString();
                        break;

                    case "UN5":
                        _gt005DataForGridView.DangerUn5 = e.Value.ToString();
                        break;

                    case "UN6":
                        _gt005DataForGridView.DangerUn6 = e.Value.ToString();
                        break;

                    case "UN7":
                        _gt005DataForGridView.DangerUn7 = e.Value.ToString();
                        break;

                    case "UN8":
                        _gt005DataForGridView.DangerUn8 = e.Value.ToString();
                        break;

                    case "UN9":
                        _gt005DataForGridView.DangerUn9 = e.Value.ToString();
                        break;

                    case "UN10":
                        _gt005DataForGridView.DangerUn10 = e.Value.ToString();
                        break;
                }

                _gt005DataForGridView.DangerFlg = string.IsNullOrWhiteSpace(_gt005DataForGridView.DangerImdg1 + _gt005DataForGridView.DangerImdg2
                    + _gt005DataForGridView.DangerImdg3 + _gt005DataForGridView.DangerImdg4 + _gt005DataForGridView.DangerImdg5 + _gt005DataForGridView.DangerImdg6 + _gt005DataForGridView.DangerImdg7
                    + _gt005DataForGridView.DangerImdg8 + _gt005DataForGridView.DangerImdg9 + _gt005DataForGridView.DangerImdg10 + _gt005DataForGridView.DangerUn1 + _gt005DataForGridView.DangerUn2
                    + _gt005DataForGridView.DangerUn3 + _gt005DataForGridView.DangerUn4 + _gt005DataForGridView.DangerUn5 + _gt005DataForGridView.DangerUn6 + _gt005DataForGridView.DangerUn7
                    + _gt005DataForGridView.DangerUn8 + _gt005DataForGridView.DangerUn9 + _gt005DataForGridView.DangerUn10) ? false : true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task OverSizeTextBox_OnChangeAsync(ChangeEventArgs e, string overSize)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e == null)
                {
                    Logger.WriteMethodFinished(_userName);
                    return;
                }

                switch (overSize)
                {
                    case "OverTop":
                        _gt005DataForGridView.OverTop = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : Convert.ToInt32(e.Value.ToString());
                        break;

                    case "OverWideLeft":
                        _gt005DataForGridView.OverWideLeft = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : Convert.ToInt32(e.Value.ToString());
                        break;

                    case "OverWideRight":
                        _gt005DataForGridView.OverWideRight = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : Convert.ToInt32(e.Value.ToString());
                        break;

                    case "OverLengthFront":
                        _gt005DataForGridView.OverLengthFront = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : Convert.ToInt32(e.Value.ToString());
                        break;

                    case "OverLengthAfter":
                        _gt005DataForGridView.OverLengthAfter = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : Convert.ToInt32(e.Value.ToString());
                        break;
                }

                _gt005DataForGridView.OverSizeFlg = _gt005DataForGridView.OverTop.GetValueOrDefault() + _gt005DataForGridView.OverWideLeft.GetValueOrDefault() + _gt005DataForGridView.OverWideRight.GetValueOrDefault()
                    + _gt005DataForGridView.OverLengthFront.GetValueOrDefault() + _gt005DataForGridView.OverLengthAfter.GetValueOrDefault() > 0 ? true : false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ContainerNo_OnInputAsync(ChangeEventArgs e)
        {
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _inputContainerNo = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task Pod_OnInputAsync(ChangeEventArgs e)
        {
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _gt005DataForGridView.Pod = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task FinalDestinationCd_OnInputAsync(ChangeEventArgs e)
        {
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _gt005DataForGridView.FinalDestinationCd = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task Seal1_OnInputAsync(ChangeEventArgs e)
        {
            try
            {
                _gt005DataForGridView.Seal1 = "";
                _gt005DataForGridView.Seal1 = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(_gt005DataForGridView.Seal1)) return;

                _gt005DataForGridView.Seal1 = _gt005DataForGridView.Seal1.ToUpperInvariant();
                _isDisabledOkBtn = false;
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task Seal2_OnInputAsync(ChangeEventArgs e)
        {
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _gt005DataForGridView.Seal2 = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task Seal3_OnInputAsync(ChangeEventArgs e)
        {
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _gt005DataForGridView.Seal3 = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task Reseal1_OnInputAsync(ChangeEventArgs e)
        {
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _gt005DataForGridView.Reseal1 = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task Reseal2_OnInputAsync(ChangeEventArgs e)
        {
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _gt005DataForGridView.Reseal2 = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task Reseal3_OnInputAsync(ChangeEventArgs e)
        {
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _gt005DataForGridView.Reseal3 = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task GrossWeight_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _gt005DataForGridView.GrossWeight = null;

                var inputValue = e.Value?.ToString()?.Trim();
                if (!string.IsNullOrWhiteSpace(inputValue) && decimal.TryParse(inputValue, out var weight) && weight != 0m)
                {
                    _gt005DataForGridView.GrossWeight = weight;
                    _isDisabledOkBtn = false;
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask CheckErrorExit()
        {
            _isDisabledOkBtn = true;

            if (!_errorMessages.Any())
            {
                _isDisabledOkBtn = false;
                await FocusOkButtonAsync();
            }

            await InvokeAsync(StateHasChanged);
        }

        private async Task FocusCancelMessageModalAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            _focusCancelModalButtonGroup = new() { _focusCancelModalYesButton, _focusCancelModalNoButton };
            await _focusCancelModalNoButton.FocusAsync();
        }

        private async ValueTask ValidateBookingVesselData(DateTime today)
        {
            if (_booking?.CyOpenDate is not null && today < _booking?.CyOpenDate)
            {
                await ShowErrorAsync($"このBOOKINGのCYオープン日 [{_booking?.CyOpenDate:yyyy/MM/dd HH:mm}] 前です。受付しますか。", isBookingVesselModal: true);
                return;
            }

            if (IsReeferContainer(_container) && today < _portSchedule?.ReeferCyOpenDate)
            {
                await ShowErrorAsync($"REEFERコンテナのCYオープン日 [{_portSchedule?.ReeferCyOpenDate:yyyy/MM/dd HH:mm}] 前です。受付しますか。", isBookingVesselModal: true);
                return;
            }

            if (IsImdgUn(_container) && today < _portSchedule?.HazardCyOpenDate)
            {
                await ShowErrorAsync($"危険品のCYオープン日 [{_portSchedule?.HazardCyOpenDate:yyyy/MM/dd HH:mm}] 前です。受付しますか。", isBookingVesselModal: true);
                return;
            }

            if (_portSchedule?.CyOpenDate == null)
            {
                await ShowErrorAsync($"CYオープン日が設定されていません。港運会社へ連絡してください。", isCyOpenDataeError: true, isBookingVesselModal: true);
                return;
            }
            else if (today < _portSchedule?.CyOpenDate)
            {
                await ShowErrorAsync($"本船のCYオープン日[{_portSchedule?.CyOpenDate:yyyy/MM/dd HH:mm}]前です。受付しますか。", isBookingVesselModal: true);
                return;
            }

            if (_portSchedule?.CyCutDate == null)
            {
                await ShowErrorAsync($"CYカット日が設定されていません。受付しますか。", isBookingVesselModal: true);
                return;
            }
            else if (today > _portSchedule?.CyCutDate)
            {
                await ShowErrorAsync($"本船のCYカット日[{_portSchedule?.CyCutDate:yyyy/MM/dd HH:mm}]を過ぎています。受付しますか。", isBookingVesselModal: true);
                return;
            }
        }

        private bool IsReeferContainer(MstContainer container)
        {
            if (string.IsNullOrWhiteSpace(container.ContainerType)) return false;

            return (container.ContainerType.StartsWith("R") && container.FreightformCd == "F" && container.AsDryFlg.GetValueOrDefault() != 1);
        }

        private bool IsImdgUn(MstContainer container)
        {
            return (!string.IsNullOrWhiteSpace(container.DangerImdg1) || !string.IsNullOrWhiteSpace(container.DangerUn1) || !string.IsNullOrWhiteSpace(container.DangerImdg2) || !string.IsNullOrWhiteSpace(container.DangerUn2) || !string.IsNullOrWhiteSpace(container.DangerImdg3) || !string.IsNullOrWhiteSpace(container.DangerUn3) || !string.IsNullOrWhiteSpace(container.DangerImdg4) || !string.IsNullOrWhiteSpace(container.DangerUn4)
              || !string.IsNullOrWhiteSpace(container.DangerImdg5) || !string.IsNullOrWhiteSpace(container.DangerUn5) || !string.IsNullOrWhiteSpace(container.DangerImdg6) || !string.IsNullOrWhiteSpace(container.DangerUn6));
        }

        private async ValueTask FocusOkButtonForBookingVesselErrorModalAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            _focusBookingVesselModalButtonGroup = new() { _focusBookingVesselErrorModalYesButton, _focusBookingVesselErrorModalNoButton };
            await _focusBookingVesselErrorModalYesButton.FocusAsync();
        }

        private async ValueTask ShowErrorAsync(string message, bool isCyOpenDataeError = false, bool isBookingVesselModal = false)
        {
            _errorMessages.Add(message);

            _isBookingVesselError = isBookingVesselModal && !isCyOpenDataeError;

            _showsBookingVesselErrorMessageModal = true;
            await FocusOkButtonForBookingVesselErrorModalAsync();
        }

        private async Task YesBookingVesselButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsBookingVesselErrorMessageModal = false;
                _isBookingVesselError = false;
                _errorMessages.Clear();

                if (_isDangerImdgUnError)
                {
                    if (_isSearchProcess) return;
                    _isSearchProcess = true;
                    _isDisabledOkBtn = true;
                    ShowLoadingIcon();

                    await SaveGateDataAsync(_saveMstContainer);
                }
                else
                    await FocusGrossWeightAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                if (_isDangerImdgUnError)
                {
                    HideLoadingIcon();
                    _isSearchProcess = false;
                    _isDisabledOkBtn = false;
                } 
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BookingVesselOkButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsBookingVesselErrorMessageModal = false;
                _isBookingVesselError = false;
                _errorMessages.Clear();
                await FocusContainerNoAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task FocusBookingContainerRegisterModalAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            _focusBookingContainerRegisterModalButtonGroup = new() { _focusContainerOkbtn, _focusContainerDeletebtn };
            await _focusContainerOkbtn.FocusAsync();
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;
    }
}
