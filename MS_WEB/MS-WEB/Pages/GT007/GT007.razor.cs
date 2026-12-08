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

namespace MS_WEB.Pages.GT007
{
    public partial class GT007 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.GT007;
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
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public IToscsvYardmapQueryService ToscsvYardmapQueryService { get; set; } = null!;
        [Inject]
        public ICstostGateInETransactionService CstostGateInETransactionService { get; set; } = null!;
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
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public ICtstWorkScheduleQueryService CtstWorkScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerCommandService MstContainerCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IEmptyContainerSaveTransactionService EmptyContainerSaveTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<GT007> Logger { get; set; } = null!;
        [Inject]
        public ScrollPositioner ScrollPositioner { get; set; } = null!;
        [Inject]
        ProtectedSessionStorage sessionStorage { get; set; }
        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;
        [Parameter]
        public int ContainerInfoId { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<ContainerDataListItems> _containerDataList = new();
        private HashSet<ContainerDataListItems> _selectedContainerList = new();
        private List<MsmVessel> _vessels = new();
        private List<MstPortschedule> _expVoyages = new();
        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<ToscsvYardmap> _containerLocationsList = new();
        private List<MstBooking> _mstBookingList = new();
        private List<MsmPrinter> _msmPrinterList = new();
        private List<MsmPrinter> _msmPrinterNoList = new();
        private List<MsmOperator> _msmOperatorList = new();
        private List<string> _errorMessages = new();
        private List<string> _warnMessages = new();

        private User _user = new();
        private MstContainer _container = new();
        private MstPermission _permission = new();
        private MstPortschedule _portSchedule = new();
        private MstBooking _booking = new();
        private MstBl _bl = new();
        private MsmVessel _vessel = new();
        private GT007DataForGridView _gt007DataForGridView = new();
        private ContainerDataForGridView _containerItem = new();
        private BlAndBookingForGridView _blAndBookingForGridView = new();
        private MstInspection _inspection = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _vesselName = "";
        private string _inputContainerNo = "";
        private string _gateNo = "";
        private string _gateUserCd;
        private string _printerNo = "";
        private string _currentGateNo;
        private string _inputPrinterBackColor = DefaultColor.BackColor;
        private string _inputGrossWeightBackColor = DefaultColor.BackColor;
        private string _inputOperatorCdBackColor = DefaultColor.BackColor;
        private string _containerNoBackgroundColor = DefaultColor.BackColor;
        private string _importTextColor = "#909090";
        private string _exportTextColor = "#909090";
        private string _etaTextColor = DefaultColor.DateEmptyTextColor;
        private string _etdTextColor = DefaultColor.DateEmptyTextColor;
        private string _cyOpenTextColor = DefaultColor.DateEmptyTextColor;
        private string _periodStartTextColor = DefaultColor.DateEmptyTextColor;
        private string _periodEndTextColor = DefaultColor.DateEmptyTextColor;
        private string _deadLineTextColor = DefaultColor.DateEmptyTextColor;
        private string _inputGateBackColor = DefaultColor.DisabledColor;

        private bool _showsErrorMessageModal = false;
        private bool _showsWarningMessageModal = false;
        private bool _showsCancelMessageModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isGrossWeightError = false;
        private bool _isOperatorCdError = false;
        private bool _isPrinterNoError = false;
        private bool _isRegisterSuccess = false;
        private bool _showsContainerDmgModal = false;
        private bool _showsContainerUpdateModal = false;
        private bool _isProgramaticFocus = false;
        private bool _isDisabledPrinter = false;
        private bool _isYardLocationError = false;
        private bool _isDisabledOkBtn = false;
        private bool _showsContainerCreationModal = false;
        private bool _showsReprintModal = false;
        private bool _isDisabledGate = false;
        private bool _isGateNoError = false;
        private bool _isEirNewRecordAdd = true;
        private bool _showsLoadingIcon = false;
        private bool _isSearchProcess = false;

        private int _gateInOutDiv = 1;

        private ElementReference _focusNoContinueButton;
        private ElementReference _focusContainerNo;
        private ElementReference _focusGrossWeight;
        private ElementReference _focusErrorModalOkButton;
        private ElementReference _focusWarningModalOkButton;
        private ElementReference _focusContainerOkbtn;
        private ElementReference _focusOkButton;
        private ElementReference _focusSaveSuccessfulButton;
        private ElementReference _focusSettingButton;
        private ElementReference _focusPrinterbox;
        private ElementReference _focusOperatorCdbox;
        private ElementReference _focusDamageConfirmButton;
        private ElementReference _focusCancelButton;
        private ElementReference _focusReprintButton;
        private ElementReference _focusGateNo;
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

            var containerNo = await sessionStorage.GetAsync<string>("InputContainerNo");
            var inputContainerNo = containerNo.Value;
            await sessionStorage.DeleteAsync("InputContainerNo");

            var mstContainer = await MstContainerQueryService.FetchEmptyContainerInfoAsync(inputContainerNo, _operatorCd);

            if (mstContainer is not null)
                ContainerInfoId = mstContainer.ContainerInfoId;

            if (ContainerInfoId != 0)
            {
                await LoadContainerDataAsync();
            }
            else
            {
                var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(inputContainerNo);

                if (msmContainer is not null)
                {
                    _gt007DataForGridView = new GT007DataForGridView
                    {
                        ContainerNo = msmContainer.ContainerNo,
                        ContainerSize = msmContainer.ContainerSizeCd,
                        ContainerType = msmContainer.ContainerTypeCd,
                        ContainerHeight = msmContainer.ContainerHeightCd,
                        FreightformCd = "E"
                    };

                    DisplayContainerBackColor();
                    await DisplayPrinter();
                    await FocusOkButtonAsync();
                }
                else
                {
                    _containerItem = new ContainerDataForGridView
                    {
                        ContainerNo = inputContainerNo,
                        ContainerProductionDate = DateTime.Now
                    };
                    _showsContainerCreationModal = true;
                }
            }
        }

        private async Task LoadDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _vessels = await MsmVesselQueryService.FetchAllAsync();
                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();
                _msmPrinterNoList = await MsmPrintersQueryService.FetchAllAsync();
                _msmOperatorList = await MsmOperatorQueryService.FetchAllAsync();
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
                await FindContainerAndPermissionData();

                var workSchedule = await CtstWorkScheduleQueryService.FindByContainerNo(_inputContainerNo);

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

                await DisplayContainerData();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask FindContainerAndPermissionData()
        {
            _container = await MstContainerQueryService.FetchByContainerInfoIdAndOperatorCdAsync(ContainerInfoId, _operatorCd);
            _permission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(Convert.ToInt32(_container?.ContainerInfoId));
            _inputContainerNo = _container?.ContainerNo;
            _containerLocationsList = await ToscsvYardmapQueryService.FetchYardContainer();
            _portSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(Convert.ToInt32(_container?.PortScheduleId), _operatorCd);
            _inspection = await MstInspectionQueryService.FetchByContainerInfoIdAsync(Convert.ToInt32(_container?.ContainerInfoId));
        }

        private async ValueTask DisplayContainerData()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await DisplayData(_container, _portSchedule);
                await DisplayPrinter();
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
            _warnMessages.Clear();
            _booking = new();
            _containerDataList.Clear();
            _portSchedule = new();
            _gt007DataForGridView = new();
            _vesselName = "";
            _expVoyages.Clear();
            _mstBookingList.Clear();
            ResetInputErrors();
        }

        private async ValueTask DisplayData(MstContainer container, MstPortschedule portSchedule)
        {
            _vessel = _vessels.Find(x => x.VesselCd == (portSchedule?.VesselCd ?? ""));

            if (_vessel != null)
                _vesselName = !string.IsNullOrWhiteSpace(_vessel?.VesselNmEng) ? _vessel?.VesselNmEng : _vessel?.VesselNmJpn;

            bool isWorkFinished = _portSchedule?.WorkFinishDate != null && _portSchedule?.FinishedFlg.GetValueOrDefault() == 1;

            if (isWorkFinished)
            {
                await InsertMstContainer();
            }
            else
            {
                switch (container.ImpOrExp)
                {
                    case 1:
                        await DisplayBlDataAsync();
                        await DisplayBlContainerDataListAsync(_bl?.BlId, portSchedule);
                        break;
                    case 2:
                        _booking = await MstBookingQueryService.FetchByBookingIdAndOperatorCdAsync(Convert.ToInt32(container.BookingId), _operatorCd);
                        await DisplayBookingDataAsync();
                        await DisplayBookingContainerListData(portSchedule);
                        break;
                    default:
                        _portSchedule = new MstPortschedule();
                        _vesselName = "";
                        await FindEmptyVanContainerDataListAsync();
                        break;
                }
            }

            await DisplayContainerData(_selectedContainerList?.FirstOrDefault()?.ContainerInfoId ?? 0);
        }

        private async ValueTask InsertMstContainer()
        {
            var insertData = new MstContainer()
            {
                ContainerNo = _inputContainerNo,
                ContainerSize = _container.ContainerSize,
                ContainerType = _container.ContainerType,
                ContainerHeight = _container.ContainerHeight,
                ImpOrExp = null,
                ManagementFlg = 0,
                OperatorCd = _operatorCd,
                FreightformCd = "E",
                ShippingCd = "",
                LastUpdatedByCd = _userName,
                CreateDt = DateTime.Now,
                DeleteFlg = 0
            };

            await EmptyContainerSaveTransactionService.SaveEmptyContainerAsync(insertData);

            _portSchedule = new MstPortschedule();
            _vesselName = "";
            await DisplayWorkFinishedDataListAsync(insertData.ContainerInfoId);
        }

        private async ValueTask DisplayWorkFinishedDataListAsync(int containerInfoId)
        {
            _container = await MstContainerQueryService.FetchByContainerInfoIdAndOperatorCdAsync(containerInfoId, _operatorCd);
            var containerLocation = _containerLocationsList.FindByContainerNo(_container?.ContainerNo.Trim());
            var cargoHandling = _containerLocationsList.FindByLocation(containerLocation?.Location.Trim());
            var yardLocation = FindLocation(_container?.ContainerSize, containerLocation?.Location.Trim());
            var berthCd = FindBerthCd.GetBerthCdByContainerType(_container?.ContainerType, _portSchedule);

            _containerDataList.Add(new ContainerDataListItems(_container, _portSchedule, yardLocation, cargoHandling, berthCd));

            if (_containerDataList.Any())
            {
                _containerDataList = _containerDataList.OrderBy(c => c.ContainerNo).ToList();
                _selectedContainerList = _containerDataList.Where(x => x.ContainerNo == _inputContainerNo).ToHashSet();

                await InvokeAsync(StateHasChanged);

                await Task.Run(async () =>
                {
                    await ScrollPositioner.ScrollToContainerRow(_selectedContainerList?.FirstOrDefault()?.ContainerNo);
                });
            }
        }

        private async ValueTask DisplayBookingDataAsync()
        {
            _booking = await MstBookingQueryService.FetchByBookingIdAndOperatorCdAsync(_container.BookingId ?? 0, _operatorCd);
            _blAndBookingForGridView = new BlAndBookingForGridView(_booking);
            _exportTextColor = DefaultColor.TextColor;
            _etaTextColor = DefaultColor.DateEmptyTextColor;

            if (_portSchedule?.Etd != null)
                _etdTextColor = DefaultColor.TextColor;

            if (_portSchedule?.CyOpenDate != null)
                _cyOpenTextColor = DefaultColor.TextColor;
        }

        private async ValueTask DisplayBlDataAsync()
        {
            _bl = _container.Bls.FirstOrDefault();
            _blAndBookingForGridView = new BlAndBookingForGridView(_bl);
            _importTextColor = DefaultColor.TextColor;
            _etdTextColor = DefaultColor.DateEmptyTextColor;
            _cyOpenTextColor = DefaultColor.DateEmptyTextColor;

            if (_portSchedule?.Eta != null)
                _etaTextColor = DefaultColor.TextColor;
        }

        private async ValueTask DisplayBlContainerDataListAsync(int? blId, MstPortschedule portSchedule)
        {
            var bl = await MstBlQueryService.FetchByBlIdAndOperatorCdAsync(Convert.ToInt32(blId), _operatorCd);
            if (bl?.Containers?.Count > 0)
            {
                foreach (var container in bl.Containers)
                {
                    var containerLocation = _containerLocationsList.FindByContainerNo(container?.ContainerNo.Trim());

                    var yardLocation = FindLocation(container.ContainerSize, containerLocation?.Location.Trim());
                    var cargoHandling = _containerLocationsList.FindByLocation(containerLocation?.Location.Trim());
                    var berthCd = FindBerthCd.GetBerthCdByContainerType(_container?.ContainerType, _portSchedule);

                    _containerDataList.Add(new ContainerDataListItems(container, portSchedule, yardLocation, cargoHandling, berthCd));
                }

                _containerDataList = _containerDataList.OrderBy(c => c.ContainerNo).ToList();
                _selectedContainerList = _containerDataList.Where(x => x.ContainerNo == _container.ContainerNo).ToHashSet();

                await InvokeAsync(StateHasChanged);

                await Task.Run(async () =>
                {
                    await ScrollPositioner.ScrollToContainerRow(_selectedContainerList?.FirstOrDefault()?.ContainerNo);
                });
            }
        }

        private async ValueTask DisplayBookingContainerListData(MstPortschedule portSchedule)
        {
            var containerList = await MstContainerQueryService.FetchByBookingIdAndOperatorCdAsync(_booking.BookingId, _operatorCd);

            foreach (var container in containerList)
            {
                var containerLocation = _containerLocationsList.FindByContainerNo(container?.ContainerNo.Trim());

                var cargoHandling = _containerLocationsList.FindByLocation(containerLocation?.Location.Trim());
                var yardLocation = FindLocation(container.ContainerSize, containerLocation?.Location.Trim());
                var berthCd = FindBerthCd.GetBerthCdByContainerType(_container?.ContainerType, _portSchedule);

                _containerDataList.Add(new ContainerDataListItems(container, portSchedule, yardLocation, cargoHandling, berthCd));
            }

            if (_containerDataList.Any())
            {
                _containerDataList = _containerDataList.OrderBy(c => c.ContainerNo).ToList();
                _selectedContainerList = _containerDataList.Where(x => x.ContainerNo == _inputContainerNo).ToHashSet();

                await InvokeAsync(StateHasChanged);

                await Task.Run(async () =>
                {
                    await ScrollPositioner.ScrollToContainerRow(_selectedContainerList?.FirstOrDefault()?.ContainerNo);
                });
            }
        }

        private async ValueTask FindEmptyVanContainerDataListAsync()
        {
            var containerLocation = _containerLocationsList.FindByContainerNo(_container?.ContainerNo.Trim());

            var yardLocation = FindLocation(_container.ContainerSize, containerLocation?.Location.Trim());
            var cargoHandling = _containerLocationsList.FindByLocation(containerLocation?.Location.Trim());
            var berthCd = FindBerthCd.GetBerthCdByContainerType(_container?.ContainerType, _portSchedule);

            _containerDataList.Add(new ContainerDataListItems(_container, _portSchedule, yardLocation, cargoHandling, berthCd));

            _selectedContainerList = _containerDataList.Where(x => x.ContainerNo == _container.ContainerNo).ToHashSet();

            await InvokeAsync(StateHasChanged);

            await Task.Run(async () =>
            {
                await ScrollPositioner.ScrollToContainerRow(_selectedContainerList?.FirstOrDefault()?.ContainerNo);
            });
        }

        private async Task ContainerList_RowClickAsync(DataGridRowClickEventArgs<ContainerDataListItems> container)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _selectedContainerList.Clear();

                _selectedContainerList.Add(container.Item);

                await DisplayContainerData(_selectedContainerList?.FirstOrDefault()?.ContainerInfoId ?? 0);
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DisplayContainerData(int containerInfoId)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var container = await MstContainerQueryService.FetchByContainerInfoIdAndOperatorCdAsync(containerInfoId, _operatorCd);
                var msmOperator = _msmOperatorList.FindOperatorByOperatorCd(container.OperatorCd);
                var yardMap = _containerLocationsList.FindByContainerNo(container.ContainerNo);
                var yardLocation = FindLocation(container.ContainerSize, yardMap?.Location?.Trim());
                var mstInspection = await MstInspectionQueryService.FetchByContainerInfoIdAsync(container.ContainerInfoId);
                var isContainerDamageExist = await MstContainerDemagesQueryService.HasContainerNoAsync(container.ContainerNo);

                _gt007DataForGridView = new GT007DataForGridView(_permission, container, msmOperator, mstInspection, yardLocation, isContainerDamageExist);

                //if (!string.IsNullOrWhiteSpace(_gt007DataForGridView.ContainerSize) && !string.IsNullOrWhiteSpace(_gt007DataForGridView.ContainerType) &&
                //    !string.IsNullOrWhiteSpace(_gt007DataForGridView.ContainerHeight))
                //    _isDisabledFixBtn = false;

                if (_gt007DataForGridView.ContainerSize == "40")
                    _containerNoBackgroundColor = DefaultColor.ContainerSize40BackColor;

                else if (_gt007DataForGridView.ContainerSize == "20")
                    _containerNoBackgroundColor = DefaultColor.ContainerSize20BackColor;

                else
                    _containerNoBackgroundColor = DefaultColor.DisabledColor;

                _isDisabledPrinter = false;
                _isDisabledOkBtn = false;
                _inputPrinterBackColor = DefaultColor.BackColor;

                if (!string.IsNullOrWhiteSpace(_gt007DataForGridView.YardLocation))
                {
                    _isDisabledPrinter = true;
                    _isDisabledOkBtn = true;
                    var errMsg = string.Format("入力されたコンテナ[{0}]は在庫しています。", _gt007DataForGridView.ContainerNo);
                    _errorMessages.Add(errMsg);
                    _showsErrorMessageModal = true;
                    _isYardLocationError = true;
                    _inputPrinterBackColor = DefaultColor.DisabledColor;
                    await FocusOkButtonForErrorModalAsync();
                }

                DisplayDateTextColor(_permission);

                _inputContainerNo = "";

                if (!_isYardLocationError)
                    await FocusOkButtonAsync();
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

            if (permission?.FreetimeTo != null)
                _deadLineTextColor = DefaultColor.TextColor;
        }

        private async ValueTask CloseWarningMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _errorMessages.Clear();
                _warnMessages.Clear();
                _showsWarningMessageModal = false;
                if (_isGrossWeightError)
                    await FocusGrossWeightAsync();

                _isGateNoError = false;
                _isGrossWeightError = false;
                _isPrinterNoError = false;
                _isOperatorCdError = false;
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
                _warnMessages.Clear();
                _showsErrorMessageModal = false;

                if (_isGateNoError)
                    await FocusGateNoAsync();
                else if (_isGrossWeightError)
                    await FocusGrossWeightAsync();
                else if (_isOperatorCdError)
                    await FocusOperatorCdAsync();
                else if (_isPrinterNoError)
                    await FocusPrinterAsync();
                else if (_isYardLocationError)
                {
                    await FocusCancelBtnAsync();
                    _isYardLocationError = false;
                }
                else
                    NavigationManager.NavigateTo("/GT03");

                _isGateNoError = false;
                _isGrossWeightError = false;
                _isPrinterNoError = false;
                _isOperatorCdError = false;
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
            if (!string.IsNullOrWhiteSpace(_gateNo))
                _inputGateBackColor = DefaultColor.BackColor;
            else
                _inputGateBackColor = DefaultColor.DisabledColor;

            _inputGrossWeightBackColor = DefaultColor.BackColor;
            _inputOperatorCdBackColor = DefaultColor.BackColor;
            _inputPrinterBackColor = DefaultColor.BackColor;
        }

        private async ValueTask AcceptWarningButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                if (_isSearchProcess) return;
                _isSearchProcess = true;
                _isDisabledOkBtn = true;
                ShowLoadingIcon();

                _isGateNoError = false;
                _isGrossWeightError = false;
                _isPrinterNoError = false;
                _isOperatorCdError = false;
                _showsWarningMessageModal = false;

                _gateUserCd = _operatorCd != "NA" ? _gateNo : FindBerthCd.GetGateUserCd(_userName);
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
            Logger.WriteMethodFinished(_user.Name);
        }

        private async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsSavedMessageModal = false;
                _msmPrinterList.Clear();

                if (_isRegisterSuccess)
                {
                    ClearDisplayData();
                    NavigationManager.NavigateTo("/GT03");
                }
                else
                {
                    await FocusContainerNoAsync();
                    await FindContainerAndPermissionData();
                    await DisplayContainerData();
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
                _containerNoBackgroundColor = "";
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
                _warnMessages.Clear();
                ResetInputErrors();

                if (string.IsNullOrWhiteSpace(_gateNo))
                {
                    _inputGateBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("受付ゲートが選択されていません。");
                    _isGateNoError = true;
                    _showsErrorMessageModal = true;

                    await FocusOkButtonForErrorModalAsync();
                    return;
                }

                if (_gt007DataForGridView.GrossWeight is null)
                {
                    _warnMessages.Add("G/Wが入力されていませんがよろしいですか？");
                    _isGrossWeightError = true;
                }
                else if (!_gt007DataForGridView.GrossWeight.MatchesGrossWeightFormat())
                {
                    _inputGrossWeightBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「G/W」は0以上99999.999以下の整数(半角)で入力してください。");
                    _isGrossWeightError = true;
                }

                if (string.IsNullOrWhiteSpace(_gt007DataForGridView.OperatorCd))
                {
                    _inputOperatorCdBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("港運会社が設定されていません。");
                    _isOperatorCdError = true;
                }

                if (string.IsNullOrWhiteSpace(_printerNo))
                {
                    _errorMessages.Add("プリンタが設定されていません。");
                    _inputPrinterBackColor = DefaultColor.ErrorColor;
                    _isPrinterNoError = true;
                }

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    await FocusOkButtonForErrorModalAsync();
                    return;
                }

                if (_warnMessages.Any())
                {
                    _showsWarningMessageModal = true;
                    await FocusOkButtonForWarningModalAsync();
                    return;
                }

                _gateUserCd = _operatorCd != "NA" ? _gateNo : FindBerthCd.GetGateUserCd(_userName);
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
                var mstContainer = new MstContainer();

                if (ContainerInfoId == 0)
                {
                    var container = new MstContainer()
                    {
                        ContainerNo = _gt007DataForGridView.ContainerNo,
                        ContainerSize = _gt007DataForGridView.ContainerSize,
                        ContainerType = _gt007DataForGridView.ContainerType,
                        ContainerHeight = _gt007DataForGridView.ContainerHeight,
                        GrossWeight = _gt007DataForGridView.GrossWeight ?? 0m,
                        ImpOrExp = null,
                        ManagementFlg = 0,
                        OperatorCd = _operatorCd,
                        FreightformCd = "E",
                        ShippingCd = "",
                        DeleteFlg = 0,
                        LastUpdatedByCd = _userName,
                        CreateDt = DateTime.Now
                    };

                    await EmptyContainerSaveTransactionService.SaveEmptyContainerAsync(container);
                    mstContainer = _gt007DataForGridView.ConvertToMstContainerForGate(container, _userName);
                }
                else
                {
                    mstContainer = _container;
                    mstContainer = _gt007DataForGridView.ConvertToMstContainerForGate(_container, _userName);
                }

                var cstostGateinE = _gt007DataForGridView.ConvertCstostGateinE(_userName);
                cstostGateinE.BerthId = _gateUserCd;
                cstostGateinE.GateLaneNo = _gateUserCd;
                cstostGateinE.VesselId = !string.IsNullOrWhiteSpace(_portSchedule?.VesselCd) ? _portSchedule?.VesselCd : "";
                cstostGateinE.VoyNo = mstContainer.ImpOrExp == 1 ? _portSchedule?.ImpVoyageNo : mstContainer.ImpOrExp == 2 ? _portSchedule?.ExpVoyageNo : "";
                cstostGateinE.Line = !string.IsNullOrWhiteSpace(_portSchedule?.RoutesCd) ? _portSchedule?.RoutesCd : "";
                cstostGateinE.VesselownerId = "";
                cstostGateinE.Pol = mstContainer.Pol ?? "";
                cstostGateinE.PlaceOfReceipt = "";
                cstostGateinE.ImportExportId = mstContainer.ImpOrExp == 1 ? "1" : mstContainer.ImpOrExp == 2 ? "2" : "0";

                var cstostGatein = _gt007DataForGridView.ConvertCstostGatein(_userName);
                cstostGatein.BerthId = _gateUserCd;
                cstostGatein.GateLaneNo = _gateUserCd;

                var mstEir = _gt007DataForGridView.ConvertToMstEir(_userName);
                mstEir.DrayNmJpn = mstContainer.DrayNmJpn ?? "";
                mstEir.ShippingCd = mstContainer.ShippingCd ?? "";
                mstEir.ShippingNmJpn = mstContainer.ShippingNmJpn ?? "";
                mstEir.PlaceOfArrivalNm = mstContainer.PlaceOfArrivalNm ?? "";
                mstEir.Pod = mstContainer.Pod ?? "";
                mstEir.FinalDestinationCd = mstContainer.FinalDestinationCd ?? "";
                mstEir.ReceptGateArea = _gateUserCd;
                mstEir.CargoManagedNo = "";
                mstEir.CargoOwner = "";
                mstEir.VesselNmJpn = "";
                mstEir.VoyageNo = "";

                var containerDemageDetailsList = new List<MstContainerDamageDetail>();

                var containerDamage = await MstContainerDemagesQueryService.FetchByContainerNoAsync(mstEir.ContainerNo);
                var printers = await MsmPrintersQueryService.FetchByPrinterNoAsync(_printerNo);

                if (containerDamage != null)
                    containerDemageDetailsList = await MstContainerDemageDetailsQueryService.FetchAllContainerListByContainerNoAsync(containerDamage.Id);

                var permission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId) ?? new MstPermission();

                if (permission.PermitId == 0)
                {
                    permission.ContainerInfoId = mstContainer.ContainerInfoId;
                    permission.PortScheduleId = mstContainer.PortScheduleId;
                    permission.ContainerNo = mstContainer.ContainerNo;
                    permission.ImpOrExp = mstContainer.ImpOrExp;
                    permission.LastUpdatedByCd = _operatorCd;

                    if (_booking != null && _booking.BookingId > 0)
                    {
                        permission.BookingId = _booking.BookingId;
                        permission.BookingNo = _booking.BookingNo;
                    }
                    else if (_bl != null && _bl.BlId > 0)
                    {
                        permission.BlId = _bl.BlId;
                        permission.BlNo = _bl.BlNo;
                    }
                }

                var errorMessage = await CstostGateInETransactionService.SaveCstostGateInETransactionAsync(cstostGateinE, mstContainer, permission, mstEir, containerDemageDetailsList, printers, cstostGatein, ValidationMessage);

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

        private async Task FixBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var container = await MsmContainerQueryService.FetchByContainerNoAsync(_gt007DataForGridView.ContainerNo);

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
           => $"{_selectedContainerList.Count}/{_containerDataList.Count}";

        private string GetSelectedBlContainerRowStyle(ContainerDataListItems containerData, int rowIndex)
        {
            return _selectedContainerList.Contains(containerData) ? ListStyle.Row.Selected : "";
        }

        private async void HandleEnterKeyAsync(KeyboardEventArgs e, ElementReference nextFocusElement)
        {
            if (e.Key == "Enter" || e.Key == "NumpadEnter")
                await nextFocusElement.FocusAsync();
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
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsCancelMessageModal = false;
                _errorMessages.Clear();

                var permission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(_container.ContainerInfoId);
                var gateInC = _gt007DataForGridView.ConvertGateInC(_userName);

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
                await FocusOkButtonForErrorModalAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ChangeForPrinterNoAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _printerNo = "";

                if (string.IsNullOrWhiteSpace(e?.Value.ToString())) return;

                _printerNo = e?.Value.ToString();

                await sessionStorage.SetAsync("PrinterNo" + _currentGateNo, _printerNo);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ChangeForOperatorCdAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (string.IsNullOrWhiteSpace(e.Value.ToString())) return;

                _gt007DataForGridView.OperatorCd = e.Value.ToString();
                _gt007DataForGridView.OperatorNmJpn = _msmOperatorList.FindOperatorNmJpnByOperatorCd(_gt007DataForGridView.OperatorCd);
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
            try
            {
                await Task.Delay(500);
                StateHasChanged();
                await _focusErrorModalOkButton.FocusAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task FocusOkButtonForWarningModalAsync()
        {
            try
            {
                await Task.Delay(500);
                StateHasChanged();
                await _focusWarningModalOkButton.FocusAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task HandleKeyForDemageConfirmButton(KeyboardEventArgs e, ElementReference nextFocusElement)
        {
            if (e.Key == "Enter" || e.Key == "NumpadEnter")
            {
                _isProgramaticFocus = true;
                await BookingContainerDmgBtn_OnClickAsync();
                HandleEnterKeyAsync(e, nextFocusElement);
            }
        }

        private async Task CloseContainerDamageUpdateModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsContainerDmgModal = false;

                var isContainerDamageExist = await MstContainerDemagesQueryService.HasContainerNoAsync(_gt007DataForGridView.ContainerNo);
                _gt007DataForGridView.ContainerDamageFlg = isContainerDamageExist;

                await FocusDamageConfirmButtonAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task FocusDamageConfirmButtonAsync()
        {
            try
            {
                StateHasChanged();
                await Task.Delay(500);
                await _focusDamageConfirmButton.FocusAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task FocusContainerNoAsync()
        {
            try
            {
                await Task.Delay(500);
                StateHasChanged();
                await _focusContainerNo.FocusAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task FocusOkButtonForSaveModalAsync()
        {
            try
            {
                await Task.Delay(500);
                StateHasChanged();
                await _focusSaveSuccessfulButton.FocusAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task FocusOkButtonAsync()
        {
            try
            {
                await Task.Delay(500);
                StateHasChanged();
                await _focusOkButton.FocusAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task FocusNoContinueAsync()
        {
            try
            {
                await Task.Delay(500);
                StateHasChanged();
                await _focusNoContinueButton.FocusAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task FocusPrinterAsync()
        {
            try
            {
                await Task.Delay(500);
                StateHasChanged();
                await _focusPrinterbox.FocusAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task FocusOperatorCdAsync()
        {
            try
            {
                await Task.Delay(500);
                StateHasChanged();
                await _focusOperatorCdbox.FocusAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task FocusCancelBtnAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusCancelButton.FocusAsync();
        }

        private async Task FocusGateNoAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusGateNo.FocusAsync();
        }

        private async Task FocusGrossWeightAsync()
        {
            try
            {
                await Task.Delay(500);
                StateHasChanged();
                await _focusGrossWeight.FocusAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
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

                if (string.IsNullOrWhiteSpace(_gt007DataForGridView.ContainerNo))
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

        private async Task ReloadContainerDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(_containerItem.ContainerNo);
                if (msmContainer != null)
                {
                    _gt007DataForGridView.ContainerNo = msmContainer.ContainerNo;
                    _gt007DataForGridView.ContainerSize = msmContainer.ContainerSizeCd;
                    _gt007DataForGridView.ContainerType = msmContainer.ContainerTypeCd;
                    _gt007DataForGridView.ContainerHeight = msmContainer.ContainerHeightCd;
                    _gt007DataForGridView.FreightformCd = "E";
                    _showsContainerCreationModal = false;

                    DisplayContainerBackColor();
                    await DisplayPrinter();
                    await FocusOkButtonAsync();
                }
                else
                {
                    NavigationManager.NavigateTo("/GT03"); ;
                }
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
                _showsContainerUpdateModal = false;

                var container = _gt007DataForGridView.ConvertToMstContainer(_containerItem, _userName);
                await MstContainerCommandService.ContainerSaveForGateAsync(container);

                var mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(container.ContainerInfoId);
                if (mstContainer != null)
                {
                    ContainerInfoId = mstContainer.ContainerInfoId;
                    await FindContainerAndPermissionData();
                    await DisplayContainerData();
                }
                else
                {
                    _gt007DataForGridView.ContainerNo = _containerItem.ContainerNo;
                    _gt007DataForGridView.ContainerSize = _containerItem.ContainerSizeCd;
                    _gt007DataForGridView.ContainerType = _containerItem.ContainerTypeCd;
                    _gt007DataForGridView.ContainerHeight = _containerItem.ContainerHeightCd;
                }
                await FocusOkButtonAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ChangeForGateNoAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _gateNo = "";
                _printerNo = "";
                _msmPrinterList.Clear();

                if (string.IsNullOrWhiteSpace(e?.Value.ToString())) return;

                _gateNo = e?.Value.ToString();

                if (!string.IsNullOrWhiteSpace(_gateNo))
                    _msmPrinterList = _msmPrinterNoList.FindByPrinterNoAsync(_gateNo);

                await sessionStorage.SetAsync("GateNo" + _currentGateNo, _gateNo);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task DisplayPrinter()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!string.IsNullOrWhiteSpace(_portSchedule?.BerthCd))
                {
                    _isDisabledGate = true;
                    _gateNo = _portSchedule?.BerthCd;
                    _msmPrinterList = _msmPrinterNoList.FindByPrinterNoAsync(_portSchedule?.BerthCd);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(_currentGateNo) || _currentGateNo != _gateNo)
                    {
                        _inputGateBackColor = DefaultColor.BackColor;

                        _currentGateNo = _gateNo;

                        var gateKey = "GateNo" + _currentGateNo;
                        var currentGateNo = await sessionStorage.GetAsync<string>(gateKey);

                        _gateNo = !string.IsNullOrWhiteSpace(currentGateNo.Value) ? currentGateNo.Value : _gateNo ?? "";
                        _msmPrinterList = _msmPrinterNoList.FindByPrinterNoAsync(_gateNo);
                    }
                }

                if (string.IsNullOrWhiteSpace(_currentGateNo) || _currentGateNo != _portSchedule?.BerthCd)
                {
                    _currentGateNo = _portSchedule?.BerthCd;

                    var printerKey = "PrinterNo" + _currentGateNo;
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

        private void DisplayContainerBackColor()
        {
            if (_gt007DataForGridView.ContainerSize == "40")
                _containerNoBackgroundColor = DefaultColor.ContainerSize40BackColor;

            else if (_gt007DataForGridView.ContainerSize == "20")
                _containerNoBackgroundColor = DefaultColor.ContainerSize20BackColor;

            else
                _containerNoBackgroundColor = DefaultColor.DisabledColor;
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
