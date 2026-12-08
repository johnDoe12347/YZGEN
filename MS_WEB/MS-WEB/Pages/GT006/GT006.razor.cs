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
using MudBlazor;
using MS_WEB.Pages.MS073;
using MS_WEB.Data.Link;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using MS_WEB.Data.Cts;

namespace MS_WEB.Pages.GT006
{
    public partial class GT006 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.GT006;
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
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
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
        public IMsmImdgUnQueryService MsmImdgUnQueryService { get; set; } = null!;
        [Inject]
        public ICtstWorkScheduleQueryService CtstWorkScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerCommandService MstContainerCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<GT006> Logger { get; set; } = null!;
        [Inject]
        public ScrollPositioner ScrollPositioner { get; set; } = null!;
        [Inject]
        ProtectedSessionStorage sessionStorage { get; set; }
        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int ContainerInfoId { get; set; }

        private List<ContainerDataListItems> _containerDataList = new();
        private HashSet<ContainerDataListItems> _selectedBlContainerList = new();
        private List<MsmVessel> _vessels = new();
        private List<MstPortschedule> _mstPortSchedules = new();
        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<ToscsvYardmap> _containerLocationsList = new();
        private List<MsmPrinter> _msmPrinterList = new();
        private List<MsmPrinter> _msmPrinterNoList = new();
        private List<MsmImdgUn> _msmImdgList = new();
        private List<MsmImdgUn> _msmUnList = new();
        private List<string> _errorMessages = new();

        private User _user = new();
        private MstContainer _container = new();
        private MstPermission _permission = new();
        private MstPortschedule _portSchedule = new();
        private MstBl _bl = new();
        private MsmVessel _vessel = new();
        private MstInspection _inspection = new();
        private GT006DataForGridView _gt006DataForGridView = new();
        private ContainerDataForGridView _containerItem = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _vesselName = "";
        private string _inputContainerNo = "";
        private string _fullEmpty = "";
        private string _inputContainerNoBackColor = DefaultColor.BackColor;
        private string _inputPlacardNoBackColor = DefaultColor.BackColor;
        private string _inputGrossWeightBackColor = DefaultColor.BackColor;
        private string _inputSeal1BackColor = DefaultColor.BackColor;
        private string _inputSeal2BackColor = DefaultColor.BackColor;
        private string _inputSeal3BackColor = DefaultColor.BackColor;
        private string _inputReseal1BackColor = DefaultColor.BackColor;
        private string _inputReseal2BackColor = DefaultColor.BackColor;
        private string _inputReseal3BackColor = DefaultColor.BackColor;
        private string _inputSetReeferTempBackColor = DefaultColor.BackColor;
        private string _inputVentOpenRateBackColor = DefaultColor.BackColor;
        private string _inputAmountOfVentilationBackColor = DefaultColor.BackColor;
        private string _inputDangerImdg1BackColor = DefaultColor.BackColor;
        private string _inputDangerImdg2BackColor = DefaultColor.BackColor;
        private string _inputDangerImdg3BackColor = DefaultColor.BackColor;
        private string _inputDangerImdg4BackColor = DefaultColor.BackColor;
        private string _inputDangerImdg5BackColor = DefaultColor.BackColor;
        private string _inputDangerImdg6BackColor = DefaultColor.BackColor;
        private string _inputDangerImdg7BackColor = DefaultColor.BackColor;
        private string _inputDangerImdg8BackColor = DefaultColor.BackColor;
        private string _inputDangerImdg9BackColor = DefaultColor.BackColor;
        private string _inputDangerImdg10BackColor = DefaultColor.BackColor;
        private string _inputDangerUn1BackColor = DefaultColor.BackColor;
        private string _inputDangerUn2BackColor = DefaultColor.BackColor;
        private string _inputDangerUn3BackColor = DefaultColor.BackColor;
        private string _inputDangerUn4BackColor = DefaultColor.BackColor;
        private string _inputDangerUn5BackColor = DefaultColor.BackColor;
        private string _inputDangerUn6BackColor = DefaultColor.BackColor;
        private string _inputDangerUn7BackColor = DefaultColor.BackColor;
        private string _inputDangerUn8BackColor = DefaultColor.BackColor;
        private string _inputDangerUn9BackColor = DefaultColor.BackColor;
        private string _inputDangerUn10BackColor = DefaultColor.BackColor;
        private string _inputOverTopBackColor = DefaultColor.BackColor;
        private string _inputOverWideLeftBackColor = DefaultColor.BackColor;
        private string _inputOverWideRightBackColor = DefaultColor.BackColor;
        private string _inputOverLengthFrontBackColor = DefaultColor.BackColor;
        private string _inputOverLengthAfterBackColor = DefaultColor.BackColor;
        private string _inputPrinterBackColor = DefaultColor.BackColor;
        private string _periodStartTextColor = DefaultColor.DateEmptyTextColor;
        private string _periodEndTextColor = DefaultColor.DateEmptyTextColor;
        private string _deadLineTextColor = DefaultColor.DateEmptyTextColor;
        private string _bookingNoTextColor = DefaultColor.DateEmptyTextColor;
        private string _sketchTextColor = DefaultColor.DateEmptyTextColor;
        private string _containerNoBackgroundColor = DefaultColor.DisabledColor;
        private string _printerNo;
        private string _currentBerthCd;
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
        private bool _showsContainerUpdateModal = false;
        private bool _showsContainerCreationModal = false;
        private bool _isDisabledFixBtn = true;
        private bool _isDisabledItem = true;
        private bool _isNotError = false;
        private bool _isDisabledOkBtn = false;
        private bool _isValidGrossWeightFormat = false;
        private bool _isValidPrinter = false;
        private bool _isRegisterSuccess = false;
        private bool _isBookingContainerRegisterSuccess = false;
        private bool _isValidSeal1Format = false;
        private bool _isValidSeal2Format = false;
        private bool _isValidSeal3Format = false;
        private bool _isValidReseal1Format = false;
        private bool _isValidReseal2Format = false;
        private bool _isValidReseal3Format = false;
        private bool _isValidSetReeferTempFormat = false;
        private bool _isValidVentilatorOpeningDivFormat = false;
        private bool _isValidAmountOfVentilationFormat = false;
        private bool _isValidDangerIMDG1Format = false;
        private bool _isValidDangerIMDG2Format = false;
        private bool _isValidDangerIMDG3Format = false;
        private bool _isValidDangerIMDG4Format = false;
        private bool _isValidDangerIMDG5Format = false;
        private bool _isValidDangerIMDG6Format = false;
        private bool _isValidDangerIMDG7Format = false;
        private bool _isValidDangerIMDG8Format = false;
        private bool _isValidDangerIMDG9Format = false;
        private bool _isValidDangerIMDG10Format = false;
        private bool _isValidDangerUN1Format = false;
        private bool _isValidDangerUN2Format = false;
        private bool _isValidDangerUN3Format = false;
        private bool _isValidDangerUN4Format = false;
        private bool _isValidDangerUN5Format = false;
        private bool _isValidDangerUN6Format = false;
        private bool _isValidDangerUN7Format = false;
        private bool _isValidDangerUN8Format = false;
        private bool _isValidDangerUN9Format = false;
        private bool _isValidDangerUN10Format = false;
        private bool _isValidOverTopFormat = false;
        private bool _isValidOverWideLeftFormat = false;
        private bool _isValidOverWideRightFormat = false;
        private bool _isValidOverLengthFrontFormat = false;
        private bool _isValidOverLengthAfterFormat = false;
        private bool _isProgramaticFocus = false;
        private bool _showsContainerDmgModal = false;
        private bool _isDisabledPrinter = false;
        private bool _isYardLocationError = false;
        private bool _showsReprintModal = false;
        private bool _showsContainerCheckDigitErrorModal = false;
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
        private ElementReference _focusOkButton;
        private ElementReference _focusSaveSuccessfulButton;
        private ElementReference _focusSettingButton;
        private ElementReference _focusPrinterbox;
        private ElementReference _focusSeal1Input;
        private ElementReference _focusSeal2Input;
        private ElementReference _focusSeal3Input;
        private ElementReference _focusReSeal1Input;
        private ElementReference _focusReSeal2Input;
        private ElementReference _focusReSeal3Input;
        private ElementReference _focusSetReeferTemp;
        private ElementReference _focusVentilatorOpeningDiv;
        private ElementReference _focusAmountOfVentilationInput;
        private ElementReference _focusDangerImdg1Input;
        private ElementReference _focusDangerImdg2Input;
        private ElementReference _focusDangerImdg3Input;
        private ElementReference _focusDangerImdg4Input;
        private ElementReference _focusDangerImdg5Input;
        private ElementReference _focusDangerImdg6Input;
        private ElementReference _focusDangerImdg7Input;
        private ElementReference _focusDangerImdg8Input;
        private ElementReference _focusDangerImdg9Input;
        private ElementReference _focusDangerImdg10Input;
        private ElementReference _focusDangerUn1Input;
        private ElementReference _focusDangerUn2Input;
        private ElementReference _focusDangerUn3Input;
        private ElementReference _focusDangerUn4Input;
        private ElementReference _focusDangerUn5Input;
        private ElementReference _focusDangerUn6Input;
        private ElementReference _focusDangerUn7Input;
        private ElementReference _focusDangerUn8Input;
        private ElementReference _focusDangerUn9Input;
        private ElementReference _focusDangerUn10Input;
        private ElementReference _focusOverTopInput;
        private ElementReference _focusOverWideLeftInput;
        private ElementReference _focusOverWideRightInput;
        private ElementReference _focusOverLengthFrontInput;
        private ElementReference _focusOverLengthAfterInput;
        private ElementReference _focusDamageConfirmButton;
        private ElementReference _focusCancelButton;
        private ElementReference _focusReprintButton;
        private ElementReference _focusCancelModalYesButton;
        private ElementReference _focusCancelModalNoButton;

        private List<ElementReference> _focusCancelModalButtonGroup = new();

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
                await FocusContainerNoAsync();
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
            if (ContainerInfoId != 0)
            {
                _inputContainerNo = (await MstContainerQueryService.FetchByContainerInfoIdAndOperatorCdAsync(ContainerInfoId, _operatorCd))?.ContainerNo;

                await LoadDisplayDataAsync();
                await LoadContainerDataAsync();
            }
        }

        private async Task LoadDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _vessels = await MsmVesselQueryService.FetchAllAsync();
                _mstPortSchedules = await MstPortscheduleQueryService.FetchExportIncompletePortscheduleAsync(_operatorCd);
                _msmPrinterNoList = await MsmPrintersQueryService.FetchAllAsync();
                _msmImdgList = await MsmImdgUnQueryService.FetchImdgAsync();
                _msmUnList = await MsmImdgUnQueryService.FetchUnAsync();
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

                var workSchedule = await CtstWorkScheduleQueryService.FindByContainerNo(_inputContainerNo);

                if (workSchedule?.OperationkindCd == "II")
                {
                    if (_permission?.GateInReceptDate?.Date == DateTime.Now.Date && workSchedule?.WorkStatusCd == 0)
                    {
                        _errorMessages.Add($@"入力されたコンテナ番号 [{_inputContainerNo}] は搬入受付済みです。<br>搬入作業をキャンセルしますか？");

                        _portSchedule = new();
                        _showsCancelMessageModal = true;

                        await FocusCancelMessageModalAsync();

                        return;
                    }

                    if (_permission?.GateInReceptDate?.Date == DateTime.Now.Date && workSchedule?.WorkStatusCd == 1)
                    {
                        _errorMessages.Add("入力されたコンテナ番号 [" + _inputContainerNo + "] は搬入作業中です。");

                        _portSchedule = new();
                        _showsErrorMessageModal = true;
                        await FocusOkButtonForErrorModalAsync();
                        return;
                    }

                    if (_permission?.GateInReceptDate?.Date != null && workSchedule?.WorkStatusCd == 9)
                    {
                        _errorMessages.Add("入力されたコンテナ番号 [" + _inputContainerNo + "] は搬入済みです。");

                        _portSchedule = new();
                        _showsErrorMessageModal = true;
                        await FocusOkButtonForErrorModalAsync();
                        return;
                    }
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

                await DisplayBookingContainerData();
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
            var containerNo = _inputContainerNo;

            _container = await MstContainerQueryService.FetchImportContainerByContainerNoAndOperatorCdAsync(containerNo, _operatorCd);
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
            _bl = new();
            _containerDataList.Clear();
            _portSchedule = new();
            _gt006DataForGridView = new();
            _vesselName = "";
            ResetInputErrors();
        }

        private async ValueTask DisplayData(MstContainer container, MstPortschedule portSchedule)
        {
            if (container.FreightformCd == "F")
                _fullEmpty = "搬入(実)";
            else if (container.FreightformCd == "E")
                _fullEmpty = "搬入(空)";

            _vessel = _vessels.Find(x => x.VesselCd == (portSchedule?.VesselCd ?? ""));
            _vesselName = !string.IsNullOrWhiteSpace(_vessel?.VesselNmEng) ? _vessel?.VesselNmEng : _vessel?.VesselNmJpn;

            _bl = container?.Bls?.Count > 0 ? container?.Bls.FirstOrDefault() : new();
            _berthCd = FindBerthCd.GetBerthCdByContainerType(container?.ContainerType, portSchedule);

            await DisplayContainerListData(_bl?.BlId, portSchedule);
            await DisplayContainerData(_selectedBlContainerList?.FirstOrDefault()?.ContainerNo);
        }

        private async ValueTask DisplayContainerListData(int? blId, MstPortschedule portSchedule)
        {
            var bl = await MstBlQueryService.FetchByBlIdAndOperatorCdAsync(Convert.ToInt32(blId), _operatorCd);
            _containerLocationsList = await ToscsvYardmapQueryService.FetchYardContainer();

            if (bl?.Containers?.Count > 0)
            {
                foreach (var container in bl.Containers)
                {
                    var containerLocation = _containerLocationsList.FindByContainerNo(container?.ContainerNo.Trim());

                    var yardLocation = FindLocation(container.ContainerSize, containerLocation?.Location.Trim());
                    var cargoHandling = _containerLocationsList.FindByLocation(containerLocation?.Location.Trim());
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
                }
            }
        }

        private async Task ContainerList_RowClickAsync(DataGridRowClickEventArgs<ContainerDataListItems> container)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _selectedBlContainerList.Clear();
                _selectedBlContainerList.Add(container.Item);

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
                var container = await MstContainerQueryService.FetchImportContainerByContainerNoAndOperatorCdAsync(containerNo, _operatorCd);
                _permission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(container?.ContainerInfoId ?? 0);

                var msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(container?.OperatorCd);
                var mstInspection = await MstInspectionQueryService.FetchByContainerInfoIdAsync(container?.ContainerInfoId ?? 0);
                var isContainerDamageExist = await MstContainerDemagesQueryService.HasContainerNoAsync(containerNo);

                var yardMap = _containerLocationsList.FindByContainerNo(containerNo);
                var yardLocation = FindLocation(container?.ContainerSize, yardMap?.Location?.Trim());

                _gt006DataForGridView = new GT006DataForGridView(_permission, container, msmOperator, mstInspection, isContainerDamageExist, yardLocation);

                //if (!string.IsNullOrWhiteSpace(_gt006DataForGridView.ContainerSize) && !string.IsNullOrWhiteSpace(_gt006DataForGridView.ContainerType) &&
                //    !string.IsNullOrWhiteSpace(_gt006DataForGridView.ContainerHeight))
                //    _isDisabledFixBtn = false;

                if (_gt006DataForGridView.ContainerSize == "40")
                    _containerNoBackgroundColor = DefaultColor.ContainerSize40BackColor;

                else if (_gt006DataForGridView.ContainerSize == "20")
                    _containerNoBackgroundColor = DefaultColor.ContainerSize20BackColor;

                else _containerNoBackgroundColor = DefaultColor.DisabledColor;

                _isDisabledPrinter = false;
                _isDisabledOkBtn = false;
                _inputPrinterBackColor = DefaultColor.BackColor;

                if (!string.IsNullOrWhiteSpace(_gt006DataForGridView.YardLocation))
                {
                    _isDisabledPrinter = true;
                    var errMsg = string.Format("入力されたコンテナ[{0}]は在庫しています。", _gt006DataForGridView.ContainerNo);
                    _isDisabledOkBtn = true;
                    _errorMessages.Add(errMsg);
                    _showsErrorMessageModal = true;
                    _isYardLocationError = true;
                    _isNotError = false;
                    _inputPrinterBackColor = DefaultColor.DisabledColor;
                    await FocusOkButtonForErrorModalAsync();
                }

                DisplayDateTextColor(_permission);

                _inputContainerNo = "";

                if (!_isYardLocationError)
                    await FocuOkSaveBtnAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                _showsErrorMessageModal = false;

                _errorMessages.Clear();
                _showsErrorMessageModal = false;

                if (_isValidGrossWeightFormat) await FocusGrossWeightAsync();

                else if (_isValidSeal1Format) await FocusSeal1Async();

                else if (_isValidSeal2Format) await FocusSeal2Async();

                else if (_isValidSeal3Format) await FocusSeal3Async();

                else if (_isValidReseal1Format) await FocusReSeal1Async();

                else if (_isValidReseal2Format) await FocusReSeal2Async();

                else if (_isValidReseal3Format) await FocusReSeal3Async();

                else if (_isValidSetReeferTempFormat) await FocusSetReeferTempAsync();

                else if (_isValidVentilatorOpeningDivFormat) await FocusVentilatorOpeningDivAsync();

                else if (_isValidAmountOfVentilationFormat) await FocusAmountOfVentilationAsync();

                else if (_isValidDangerIMDG1Format) await FocusDangerIMDG1Async();

                else if (_isValidDangerIMDG2Format) await FocusDangerIMDG2Async();

                else if (_isValidDangerIMDG3Format) await FocusDangerIMDG3Async();

                else if (_isValidDangerIMDG4Format) await FocusDangerIMDG4Async();

                else if (_isValidDangerIMDG5Format) await FocusDangerIMDG5Async();

                else if (_isValidDangerIMDG6Format) await FocusDangerIMDG6Async();

                else if (_isValidDangerIMDG7Format) await FocusDangerIMDG7Async();

                else if (_isValidDangerIMDG8Format) await FocusDangerIMDG8Async();

                else if (_isValidDangerIMDG9Format) await FocusDangerIMDG9Async();

                else if (_isValidDangerIMDG10Format) await FocusDangerIMDG10Async();

                else if (_isValidDangerUN1Format) await FocusDangerUN1Async();

                else if (_isValidDangerUN2Format) await FocusDangerUN2Async();

                else if (_isValidDangerUN3Format) await FocusDangerUN3Async();

                else if (_isValidDangerUN4Format) await FocusDangerUN4Async();

                else if (_isValidDangerUN5Format) await FocusDangerUN5Async();

                else if (_isValidDangerUN6Format) await FocusDangerUN6Async();

                else if (_isValidDangerUN7Format) await FocusDangerUN7Async();

                else if (_isValidDangerUN8Format) await FocusDangerUN8Async();

                else if (_isValidDangerUN9Format) await FocusDangerUN9Async();

                else if (_isValidDangerUN10Format) await FocusDangerUN10Async();

                else if (_isValidOverTopFormat) await FocusOverTopAsync();

                else if (_isValidOverWideLeftFormat) await FocusOverWideLeftAsync();

                else if (_isValidOverWideRightFormat) await FocusOverWideRightAsync();

                else if (_isValidOverLengthFrontFormat) await FocusOverLengthFrontAsync();

                else if (_isValidOverLengthAfterFormat) await FocusOverLengthAfterAsync();

                else if (_isValidPrinter) await FocusPrinterAsync();

                else if (_isYardLocationError) await FocusCancelBtnAsync();

                else NavigationManager.NavigateTo("/GT03");

                _isYardLocationError = false;
                _isValidGrossWeightFormat = false;
                _isValidSeal1Format = false;
                _isValidSeal2Format = false;
                _isValidSeal3Format = false;
                _isValidReseal1Format = false;
                _isValidReseal2Format = false;
                _isValidReseal3Format = false;
                _isValidSetReeferTempFormat = false;
                _isValidVentilatorOpeningDivFormat = false;
                _isValidAmountOfVentilationFormat = false;
                _isValidDangerIMDG1Format = false;
                _isValidDangerIMDG2Format = false;
                _isValidDangerIMDG3Format = false;
                _isValidDangerIMDG4Format = false;
                _isValidDangerIMDG5Format = false;
                _isValidDangerIMDG6Format = false;
                _isValidDangerIMDG7Format = false;
                _isValidDangerIMDG8Format = false;
                _isValidDangerIMDG9Format = false;
                _isValidDangerIMDG10Format = false;
                _isValidDangerUN1Format = false;
                _isValidDangerUN2Format = false;
                _isValidDangerUN3Format = false;
                _isValidDangerUN4Format = false;
                _isValidDangerUN5Format = false;
                _isValidDangerUN6Format = false;
                _isValidDangerUN7Format = false;
                _isValidDangerUN8Format = false;
                _isValidDangerUN9Format = false;
                _isValidDangerUN10Format = false;
                _isValidOverTopFormat = false;
                _isValidOverWideLeftFormat = false;
                _isValidOverWideRightFormat = false;
                _isValidOverLengthFrontFormat = false;
                _isValidOverLengthAfterFormat = false;
                _isValidPrinter = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ResetInputErrors()
        {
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
            _inputDangerImdg1BackColor = DefaultColor.BackColor;
            _inputDangerImdg2BackColor = DefaultColor.BackColor;
            _inputDangerImdg3BackColor = DefaultColor.BackColor;
            _inputDangerImdg4BackColor = DefaultColor.BackColor;
            _inputDangerImdg5BackColor = DefaultColor.BackColor;
            _inputDangerImdg6BackColor = DefaultColor.BackColor;
            _inputDangerImdg7BackColor = DefaultColor.BackColor;
            _inputDangerImdg8BackColor = DefaultColor.BackColor;
            _inputDangerImdg9BackColor = DefaultColor.BackColor;
            _inputDangerImdg10BackColor = DefaultColor.BackColor;
            _inputDangerUn1BackColor = DefaultColor.BackColor;
            _inputDangerUn2BackColor = DefaultColor.BackColor;
            _inputDangerUn3BackColor = DefaultColor.BackColor;
            _inputDangerUn4BackColor = DefaultColor.BackColor;
            _inputDangerUn5BackColor = DefaultColor.BackColor;
            _inputDangerUn6BackColor = DefaultColor.BackColor;
            _inputDangerUn7BackColor = DefaultColor.BackColor;
            _inputDangerUn8BackColor = DefaultColor.BackColor;
            _inputDangerUn9BackColor = DefaultColor.BackColor;
            _inputDangerUn10BackColor = DefaultColor.BackColor;
            _inputOverTopBackColor = DefaultColor.BackColor;
            _inputOverWideLeftBackColor = DefaultColor.BackColor;
            _inputOverWideRightBackColor = DefaultColor.BackColor;
            _inputOverLengthFrontBackColor = DefaultColor.BackColor;
            _inputOverLengthAfterBackColor = DefaultColor.BackColor;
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

                await LoadContainerDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesContinueButton_OnClickAsync));
        }

        private async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _isDisabledFixBtn = true;
                _isDisabledItem = true;
                _showsSavedMessageModal = false;
                _msmPrinterList.Clear();

                if (_isRegisterSuccess)
                {
                    ClearDisplayData();
                    NavigationManager.NavigateTo("/GT03");
                }
                else
                {
                    if (_isBookingContainerRegisterSuccess)
                        await FocuOkSaveBtnAsync();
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
                _isDisabledItem = true;
                ClearDisplayData();

                NavigationManager.NavigateTo("/GT03");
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

                if (_gt006DataForGridView.GrossWeight == null)
                {
                    _inputGrossWeightBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("G/W が入力されていません。");
                    _isValidGrossWeightFormat = true;
                }
                else if (!_gt006DataForGridView.GrossWeight.MatchesGrossWeightFormat())
                {
                    _inputGrossWeightBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「G/W」は0以上99999.999以下の整数(半角)で入力してください。");
                    _isValidGrossWeightFormat = true;
                }

                if (_gt006DataForGridView.FreightformCd != "E" && string.IsNullOrWhiteSpace(_gt006DataForGridView.Seal1))
                {
                    _errorMessages.Add("SEAL_NO が入力されていません。");
                    _inputSeal1BackColor = DefaultColor.ErrorColor;
                    _isValidSeal1Format = true;
                }
                else if (!_gt006DataForGridView.Seal1.MatchesSealFormat())
                {
                    _errorMessages.Add("「SEAL1」は半角英数字（大文字を許可）15桁以下で入力してください。");
                    _inputSeal1BackColor = DefaultColor.ErrorColor;
                    _isValidSeal1Format = true;
                }

                if (!string.IsNullOrWhiteSpace(_gt006DataForGridView.Seal2))
                {
                    if (!_gt006DataForGridView.Seal2.MatchesSealFormat())
                    {
                        _errorMessages.Add("「SEAL2」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputSeal2BackColor = DefaultColor.ErrorColor;
                        _isValidSeal2Format = true;
                    }
                }

                if (!string.IsNullOrWhiteSpace(_gt006DataForGridView.Seal3))
                {
                    if (!_gt006DataForGridView.Seal3.MatchesSealFormat())
                    {
                        _errorMessages.Add("「SEAL3」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputSeal3BackColor = DefaultColor.ErrorColor;
                        _isValidSeal3Format = true;
                    }
                }

                if (!string.IsNullOrWhiteSpace(_gt006DataForGridView.Reseal1))
                {
                    if (!_gt006DataForGridView.Reseal1.MatchesResealFormat())
                    {
                        _errorMessages.Add("「RESEAL1」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputReseal1BackColor = DefaultColor.ErrorColor;
                        _isValidReseal1Format = true;
                    }
                }

                if (!string.IsNullOrWhiteSpace(_gt006DataForGridView.Reseal2))
                {
                    if (!_gt006DataForGridView.Reseal2.MatchesResealFormat())
                    {
                        _errorMessages.Add("「RESEAL2」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputReseal2BackColor = DefaultColor.ErrorColor;
                        _isValidReseal2Format = true;
                    }
                }

                if (!string.IsNullOrWhiteSpace(_gt006DataForGridView.Reseal3))
                {
                    if (!_gt006DataForGridView.Reseal3.MatchesResealFormat())
                    {
                        _errorMessages.Add("「RESEAL3」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputReseal3BackColor = DefaultColor.ErrorColor;
                        _isValidReseal3Format = true;
                    }
                }

                if (_gt006DataForGridView.VentOpenRate.HasValue && !string.IsNullOrWhiteSpace(_gt006DataForGridView.AmountOfVentilation))
                {
                    _errorMessages.Add("「開度」と「換気量」はどちらか一方のみを入力してください。");
                    _inputVentOpenRateBackColor = DefaultColor.ErrorColor;
                    _inputAmountOfVentilationBackColor = DefaultColor.ErrorColor;
                    _isValidVentilatorOpeningDivFormat = true;
                }

                if (!_gt006DataForGridView.VentOpenRate.MatchesVentOpenRateFormat())
                {
                    _errorMessages.Add("「開度」は0以上100以下の数値(半角、小数点以下第1位まで)で入力してください。");
                    _inputVentOpenRateBackColor = DefaultColor.ErrorColor;
                    _isValidVentilatorOpeningDivFormat = true;
                }

                if (!_gt006DataForGridView.AmountOfVentilation.MatchesAmountOfVentilationFormat())
                {
                    _errorMessages.Add("「換気量」は0以上9999以下の整数(半角)で入力してください。");
                    _inputAmountOfVentilationBackColor = DefaultColor.ErrorColor;
                    _isValidAmountOfVentilationFormat = true;
                }

                if (!_gt006DataForGridView.OverTop.MatchesOverTopFormat())
                {
                    _errorMessages.Add("「O/H」は0以上9999以下の整数(半角)で入力してください。");
                    _inputOverTopBackColor = DefaultColor.ErrorColor;
                    _isValidOverTopFormat = true;
                }

                if (!_gt006DataForGridView.OverWideLeft.MatchesOverWideLeftFormat())
                {
                    _errorMessages.Add("「O/W左」は0以上9999以下の整数(半角)で入力してください。");
                    _inputOverWideLeftBackColor = DefaultColor.ErrorColor;
                    _isValidOverWideLeftFormat = true;
                }

                if (!_gt006DataForGridView.OverWideRight.MatchesOverWideRightFormat())
                {
                    _errorMessages.Add("「O/W右」は0以上9999以下の整数(半角)で入力してください。");
                    _inputOverWideRightBackColor = DefaultColor.ErrorColor;
                    _isValidOverWideRightFormat = true;
                }

                if (!_gt006DataForGridView.OverLengthFront.MatchesOverLengthFrontFormat())
                {
                    _errorMessages.Add("「O/L前」は0以上9999以下の整数(半角)で入力してください。");
                    _inputOverLengthFrontBackColor = DefaultColor.ErrorColor;
                    _isValidOverLengthFrontFormat = true;
                }

                if (!_gt006DataForGridView.OverLengthAfter.MatchesOverLengthAfterFormat())
                {
                    _errorMessages.Add("「O/L後」は0以上9999以下の整数(半角)で入力してください。");
                    _inputOverLengthAfterBackColor = DefaultColor.ErrorColor;
                    _isValidOverLengthAfterFormat = true;
                }

                if (string.IsNullOrWhiteSpace(_printerNo))
                {
                    _errorMessages.Add("プリンタが設定されていません。");
                    _inputPrinterBackColor = DefaultColor.ErrorColor;
                    _isValidPrinter = true;
                }

                var setReeferTemp = _gt006DataForGridView.SetReeferTemp;

                if (!string.IsNullOrWhiteSpace(setReeferTemp))
                {
                    if (!setReeferTemp.MatchesReeferTempFormat())
                    {
                        _errorMessages.Add("「設定温度」は-99.9以上99.9以下の数値(半角、小数点以下第1位まで)で入力してください。");
                        _inputSetReeferTempBackColor = DefaultColor.ErrorColor;
                        _isValidSetReeferTempFormat = true;
                    }
                    else
                    {
                        bool isUnitCelsius = _gt006DataForGridView.SetReeferUnit.GetValueOrDefault() == 0;
                        _gt006DataForGridView.RadioSetReeferUnit = isUnitCelsius ? 1 : 2;
                        _gt006DataForGridView.SetReeferUnit = isUnitCelsius ? 0 : 1;
                    }
                }
                else
                {
                    _gt006DataForGridView.SetReeferTemp = null;
                    _gt006DataForGridView.SetReeferUnit = null;
                }

                if (_errorMessages.Any())
                {
                    _isNotError = false;
                    _showsErrorMessageModal = true;
                    await FocusOkButtonForErrorModalAsync();

                    return;
                }

                await SaveGateDataAsync();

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

        private async ValueTask SaveGateDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var mstContainer = _gt006DataForGridView.ConvertToMstContainerForGate(_userName, _container);

                if (mstContainer.VentOpenRate >= 0)
                    mstContainer.VentilatorOpeningDiv = 0;
                else if (!string.IsNullOrWhiteSpace(mstContainer.AmountOfVentilation))
                    mstContainer.VentilatorOpeningDiv = 1;
                else
                    mstContainer.VentilatorOpeningDiv = null;

                var cstostGatein = _gt006DataForGridView.ConvertCstostGatein(_userName);
                cstostGatein.BerthId = _gateUserCd;
                cstostGatein.GateLaneNo = _gateUserCd;

                // Build GateIn F/E
                var (cstostGateinF, cstostGateinE) = BuildGateInData(mstContainer);

                var mstEir = _gt006DataForGridView.ConvertToMstEir(_userName);
                mstEir.DrayNmJpn = mstContainer.DrayNmJpn ?? "";
                mstEir.ShippingCd = mstContainer.ShippingCd ?? "";
                mstEir.ShippingNmJpn = mstContainer.ShippingNmJpn ?? "";
                mstEir.PlaceOfArrivalNm = mstContainer.PlaceOfArrivalNm ?? "";
                mstEir.Pod = mstContainer.Pod ?? "";
                mstEir.FinalDestinationCd = mstContainer.FinalDestinationCd ?? "";
                mstEir.ReceptGateArea = _gateUserCd;
                mstEir.CargoManagedNo = _bl?.BlNo ?? "";
                mstEir.CargoOwner = _bl?.ConsigneeNm ?? "";
                mstEir.VesselNmJpn = _bl?.VesselNmJpn ?? "";
                mstEir.VoyageNo = _bl?.VoyageNo ?? "";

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
                    permission.BlId = _bl.BlId;
                    permission.BlNo = _bl.BlNo;
                    permission.LastUpdatedByCd = _operatorCd;
                }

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
            var voyNo = _portSchedule?.ImpVoyageNo ?? string.Empty;
            var vesselownerId = _bl?.ShippingCd ?? string.Empty;
            var pol = _bl?.Pol ?? string.Empty;
            var por = _bl?.Por ?? string.Empty;
            var cstostGateinF = new CstostGateinF();
            var cstostGateinE = new CstostGateinE();

            if (mstContainer.FreightformCd == "F")
            {
                cstostGateinF = _gt006DataForGridView.ConvertCstostGateinF(_userName);
                cstostGateinF.BerthId = gateLaneNo;
                cstostGateinF.GateLaneNo = gateLaneNo;
                cstostGateinF.VesselId = vesselId;
                cstostGateinF.VesselownerId = vesselownerId;
                cstostGateinF.VoyNo = voyNo;
                cstostGateinF.Line = line;
                cstostGateinF.BookingNo = _bl?.BlNo ?? string.Empty;
                cstostGateinF.Pol = pol;
                cstostGateinF.PlaceOfReceipt = por;
            }
            else if (mstContainer.FreightformCd == "E")
            {
                cstostGateinE = _gt006DataForGridView.ConvertCstostGateinE(_userName);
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
                var container = await MsmContainerQueryService.FetchByContainerNoAsync(_gt006DataForGridView.ContainerNo);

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

        public async Task CheckSetReeFerUnit_OnChange(int setReeferUnit)
        {
            try
            {
                if (setReeferUnit == 1)
                    _gt006DataForGridView.SetReeferUnit = 0;
                else
                    _gt006DataForGridView.SetReeferUnit = 1;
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
                var gateInC = _gt006DataForGridView.ConvertGateInC(_userName);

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
                if (string.IsNullOrWhiteSpace(e.Value.ToString())) return;

                _printerNo = e.Value.ToString();

                await sessionStorage.SetAsync("PrinterNo" + _currentBerthCd, _printerNo);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task FocusOkButtonForErrorModalAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusErrorModalOkButton.FocusAsync();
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

        private async Task FocuOkSaveBtnAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusOkButton.FocusAsync();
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
            await _focusSetReeferTemp.FocusAsync();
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

        private async Task FocusDangerIMDG1Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerImdg1Input.FocusAsync();
        }

        private async Task FocusDangerIMDG2Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerImdg2Input.FocusAsync();
        }

        private async Task FocusDangerIMDG3Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerImdg3Input.FocusAsync();
        }

        private async Task FocusDangerIMDG4Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerImdg4Input.FocusAsync();
        }

        private async Task FocusDangerIMDG5Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerImdg5Input.FocusAsync();
        }

        private async Task FocusDangerIMDG6Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerImdg6Input.FocusAsync();
        }

        private async Task FocusDangerIMDG7Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerImdg7Input.FocusAsync();
        }

        private async Task FocusDangerIMDG8Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerImdg8Input.FocusAsync();
        }

        private async Task FocusDangerIMDG9Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerImdg9Input.FocusAsync();
        }

        private async Task FocusDangerIMDG10Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerImdg10Input.FocusAsync();
        }

        private async Task FocusDangerUN1Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerUn1Input.FocusAsync();
        }

        private async Task FocusDangerUN2Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerUn2Input.FocusAsync();
        }

        private async Task FocusDangerUN3Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerUn3Input.FocusAsync();
        }

        private async Task FocusDangerUN4Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerUn4Input.FocusAsync();
        }

        private async Task FocusDangerUN5Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerUn5Input.FocusAsync();
        }

        private async Task FocusDangerUN6Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerUn6Input.FocusAsync();
        }

        private async Task FocusDangerUN7Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerUn7Input.FocusAsync();
        }

        private async Task FocusDangerUN8Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerUn8Input.FocusAsync();
        }

        private async Task FocusDangerUN9Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerUn9Input.FocusAsync();
        }

        private async Task FocusDangerUN10Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusDangerUn10Input.FocusAsync();
        }

        private async Task FocusOverTopAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusOverTopInput.FocusAsync();
        }

        private async Task FocusOverWideLeftAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusOverWideLeftInput.FocusAsync();
        }

        private async Task FocusOverWideRightAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusOverWideRightInput.FocusAsync();
        }

        private async Task FocusOverLengthFrontAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusOverLengthFrontInput.FocusAsync();
        }

        private async Task FocusOverLengthAfterAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusOverLengthAfterInput.FocusAsync();
        }

        private async Task FocusDamageConfirmButtonAsync()
        {
            StateHasChanged();
            await Task.Delay(500);
            await _focusDamageConfirmButton.FocusAsync();
        }

        public async Task SelectBoxImdg_Un_Onchange(ChangeEventArgs e, string imdgUn)
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectBoxImdg_Un_Onchange));
            try
            {
                if (e == null)
                {
                    Logger.WriteMethodFinished(_userName, nameof(SelectBoxImdg_Un_Onchange));
                    return;
                }

                switch (imdgUn)
                {
                    case "IMDG1":
                        _gt006DataForGridView.DangerImdg1 = e.Value.ToString();
                        break;

                    case "IMDG2":
                        _gt006DataForGridView.DangerImdg2 = e.Value.ToString();
                        break;

                    case "IMDG3":
                        _gt006DataForGridView.DangerImdg3 = e.Value.ToString();
                        break;

                    case "IMDG4":
                        _gt006DataForGridView.DangerImdg4 = e.Value.ToString();
                        break;

                    case "IMDG5":
                        _gt006DataForGridView.DangerImdg5 = e.Value.ToString();
                        break;

                    case "IMDG6":
                        _gt006DataForGridView.DangerImdg6 = e.Value.ToString();
                        break;

                    case "IMDG7":
                        _gt006DataForGridView.DangerImdg7 = e.Value.ToString();
                        break;

                    case "IMDG8":
                        _gt006DataForGridView.DangerImdg8 = e.Value.ToString();
                        break;

                    case "IMDG9":
                        _gt006DataForGridView.DangerImdg9 = e.Value.ToString();
                        break;

                    case "IMDG10":
                        _gt006DataForGridView.DangerImdg10 = e.Value.ToString();
                        break;

                    case "UN1":
                        _gt006DataForGridView.DangerUn1 = e.Value.ToString();
                        break;

                    case "UN2":
                        _gt006DataForGridView.DangerUn2 = e.Value.ToString();
                        break;

                    case "UN3":
                        _gt006DataForGridView.DangerUn3 = e.Value.ToString();
                        break;

                    case "UN4":
                        _gt006DataForGridView.DangerUn4 = e.Value.ToString();
                        break;

                    case "UN5":
                        _gt006DataForGridView.DangerUn5 = e.Value.ToString();
                        break;

                    case "UN6":
                        _gt006DataForGridView.DangerUn6 = e.Value.ToString();
                        break;

                    case "UN7":
                        _gt006DataForGridView.DangerUn7 = e.Value.ToString();
                        break;

                    case "UN8":
                        _gt006DataForGridView.DangerUn8 = e.Value.ToString();
                        break;

                    case "UN9":
                        _gt006DataForGridView.DangerUn9 = e.Value.ToString();
                        break;

                    case "UN10":
                        _gt006DataForGridView.DangerUn10 = e.Value.ToString();
                        break;
                }

                _gt006DataForGridView.DangerFlg = string.IsNullOrWhiteSpace(_gt006DataForGridView.DangerImdg1 + _gt006DataForGridView.DangerImdg2
                    + _gt006DataForGridView.DangerImdg3 + _gt006DataForGridView.DangerImdg4 + _gt006DataForGridView.DangerImdg5 + _gt006DataForGridView.DangerImdg6 + _gt006DataForGridView.DangerImdg7
                    + _gt006DataForGridView.DangerImdg8 + _gt006DataForGridView.DangerImdg9 + _gt006DataForGridView.DangerImdg10 + _gt006DataForGridView.DangerUn1 + _gt006DataForGridView.DangerUn2
                    + _gt006DataForGridView.DangerUn3 + _gt006DataForGridView.DangerUn4 + _gt006DataForGridView.DangerUn5 + _gt006DataForGridView.DangerUn6 + _gt006DataForGridView.DangerUn7
                    + _gt006DataForGridView.DangerUn8 + _gt006DataForGridView.DangerUn9 + _gt006DataForGridView.DangerUn10) ? false : true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectBoxImdg_Un_Onchange));
        }

        public async Task OverSizeTextBox_OnChangeAsync(ChangeEventArgs e, string overSize)
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectBoxImdg_Un_Onchange));
            try
            {
                if (e == null)
                {
                    Logger.WriteMethodFinished(_userName, nameof(SelectBoxImdg_Un_Onchange));
                    return;
                }

                switch (overSize)
                {
                    case "OverTop":
                        _gt006DataForGridView.OverTop = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : Convert.ToInt32(e.Value.ToString());
                        break;

                    case "OverWideLeft":
                        _gt006DataForGridView.OverWideLeft = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : Convert.ToInt32(e.Value.ToString());
                        break;

                    case "OverWideRight":
                        _gt006DataForGridView.OverWideRight = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : Convert.ToInt32(e.Value.ToString());
                        break;

                    case "OverLengthFront":
                        _gt006DataForGridView.OverLengthFront = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : Convert.ToInt32(e.Value.ToString());
                        break;

                    case "OverLengthAfter":
                        _gt006DataForGridView.OverLengthAfter = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : Convert.ToInt32(e.Value.ToString());
                        break;
                }

                _gt006DataForGridView.OverSizeFlg = _gt006DataForGridView.OverTop.GetValueOrDefault() + _gt006DataForGridView.OverWideLeft.GetValueOrDefault() + _gt006DataForGridView.OverWideRight.GetValueOrDefault()
                    + _gt006DataForGridView.OverLengthFront.GetValueOrDefault() + _gt006DataForGridView.OverLengthAfter.GetValueOrDefault() > 0 ? true : false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectBoxImdg_Un_Onchange));
        }

        public async Task VentilationTextBox_OnChangeAsync(ChangeEventArgs e, string overSize)
        {
            Logger.WriteMethodStarted(_userName, nameof(VentilationTextBox_OnChangeAsync));
            try
            {
                if (e == null)
                {
                    Logger.WriteMethodFinished(_userName, nameof(VentilationTextBox_OnChangeAsync));
                    return;
                }

                switch (overSize)
                {
                    case "VentOpenRate":
                        _gt006DataForGridView.VentOpenRate = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : Convert.ToInt32(e.Value.ToString());
                        break;

                    case "AmountOfVentilation":
                        _gt006DataForGridView.AmountOfVentilation = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : e.Value.ToString();
                        break;
                }

                _gt006DataForGridView.VentilatorOpeningDiv = _gt006DataForGridView.VentOpenRate.GetValueOrDefault() + Convert.ToInt32(_gt006DataForGridView.AmountOfVentilation) > 0 ? true : false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectBoxImdg_Un_Onchange));
        }

        public void RefFlgCheckbox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(RefFlgCheckbox_OnChange));

            try
            {
                _gt006DataForGridView.RefFlg = (bool)e.Value;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(RefFlgCheckbox_OnChange));
        }

        public void VentilatorOpeningDivCheckbox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VentilatorOpeningDivCheckbox_OnChange));

            try
            {
                _gt006DataForGridView.VentilatorOpeningDiv = (bool)e.Value;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(VentilatorOpeningDivCheckbox_OnChange));
        }

        public void DangerFlgCheckbox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(DangerFlgCheckbox_OnChange));

            try
            {
                _gt006DataForGridView.DangerFlg = (bool)e.Value;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(DangerFlgCheckbox_OnChange));
        }

        public void OverSizeFlgCheckbox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(OverSizeFlgCheckbox_OnChange));

            try
            {
                _gt006DataForGridView.OverSizeFlg = (bool)e.Value;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(OverSizeFlgCheckbox_OnChange));
        }

        public void AsDryFlgCheckbox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(AsDryFlgCheckbox_OnChange));

            try
            {
                if ((bool)e.Value)
                    _gt006DataForGridView.AsDryFlg = 1;
                else
                    _gt006DataForGridView.AsDryFlg = 0;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(AsDryFlgCheckbox_OnChange));
        }

        public void SetReeferTempTextBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SetReeferTempTextBox_OnChange));

            try
            {
                if (string.IsNullOrEmpty(e?.Value.ToString()))
                {
                    _gt006DataForGridView.RefFlg = false;
                    _gt006DataForGridView.SetReeferTemp = null;

                    return;
                }

                _gt006DataForGridView.RefFlg = true;
                _gt006DataForGridView.SetReeferTemp = e.Value.ToString();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(SetReeferTempTextBox_OnChange));
        }

        public void AmountOfVentilationTextBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(AmountOfVentilationTextBox_OnChange));

            try
            {
                if (string.IsNullOrEmpty(e?.Value.ToString()))
                {
                    _gt006DataForGridView.VentilatorOpeningDiv = false;
                    _gt006DataForGridView.AmountOfVentilation = null;

                    return;
                }

                _gt006DataForGridView.VentilatorOpeningDiv = true;
                _gt006DataForGridView.AmountOfVentilation = e.Value.ToString();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(AmountOfVentilationTextBox_OnChange));
        }

        private async Task HandleKeyForDemageConfirmButton(KeyboardEventArgs e, ElementReference nextFocusElement)
        {
            if (e.Key == "Enter" || e.Key == "NumpadEnter")
            {
                _isProgramaticFocus = true;
                await BLContainerDmgBtn_OnClickAsync();
                HandleEnterKeyAsync(e, nextFocusElement);
            }
        }

        private async void HandleEnterKeyAsync(KeyboardEventArgs e, ElementReference nextFocusElement)
        {
            if (e.Key == "Enter" || e.Key == "NumpadEnter")
                await nextFocusElement.FocusAsync();
        }

        private async Task BLContainerDmgBtn_OnClickAsync()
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

                var isContainerDamageExist = await MstContainerDemagesQueryService.HasContainerNoAsync(_gt006DataForGridView.ContainerNo);
                _gt006DataForGridView.ContainerDamageFlg = isContainerDamageExist;

                await FocusDamageConfirmButtonAsync();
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
            {
                _periodEndTextColor = DefaultColor.TextColor;
                _deadLineTextColor = DefaultColor.TextColor;
            }
        }

        private async Task FocusCancelBtnAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusCancelButton.FocusAsync();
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

                if (string.IsNullOrWhiteSpace(_gt006DataForGridView.ContainerNo))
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

        private async Task ReloadDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _containerDataList.Clear();

                var container = _gt006DataForGridView.ConvertToMstContainer(_containerItem, _userName);
                await MstContainerCommandService.ContainerSaveForGateAsync(container);

                var mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(container.ContainerInfoId);
                await DisplayContainerData(mstContainer?.ContainerNo);
                await DisplayContainerListData(_bl?.BlId, _portSchedule);

                _showsContainerUpdateModal = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task EnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                _errorMessages.Clear();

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

                _gt006DataForGridView.Pod = inputValue.ToUpperInvariant();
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

                _gt006DataForGridView.FinalDestinationCd = inputValue.ToUpperInvariant();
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
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _gt006DataForGridView.Seal1 = inputValue.ToUpperInvariant();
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

                _gt006DataForGridView.Seal2 = inputValue.ToUpperInvariant();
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

                _gt006DataForGridView.Seal3 = inputValue.ToUpperInvariant();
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

                _gt006DataForGridView.Reseal1 = inputValue.ToUpperInvariant();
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

                _gt006DataForGridView.Reseal2 = inputValue.ToUpperInvariant();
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

                _gt006DataForGridView.Reseal3 = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task FocusCancelMessageModalAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            _focusCancelModalButtonGroup = new() { _focusCancelModalYesButton, _focusCancelModalNoButton };
            await _focusCancelModalNoButton.FocusAsync();
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;
    }
}
