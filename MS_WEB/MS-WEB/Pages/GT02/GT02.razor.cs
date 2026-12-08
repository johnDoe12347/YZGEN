using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Components.Web;
using MS_WEB.Data;
using MS_WEB.Data.Cts;
using MS_WEB.Data.Link;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Pages.MS073;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;
using Radzen;

namespace MS_WEB.Pages.GT02
{
    public partial class GT02 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.GT02;
        public FunctionCode FunctionCode => FunctionCode.Gate;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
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
        public IMstContainerCommandService MstContainerCommandService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IToscsvYardmapQueryService ToscsvYardmapQueryService { get; set; } = null!;
        [Inject]
        public ICstostGateOutTransactionService CstostGateOutTransactionService { get; set; } = null!;
        [Inject]
        public IMsmPrintersQueryService MsmPrintersQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerDemagesQueryService MstContainerDemagesQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerDemageDetailsQueryService MstContainerDemageDetailsQueryService { get; set; } = null!;
        [Inject]
        public IMstInspectionQueryService MstInspectionQueryService { get; set; } = null!;
        [Inject]
        public ICtstWorkResultQueryService CtstWorkResultQueryService { get; set; } = null!;
        [Inject]
        ProtectedSessionStorage sessionStorage { get; set; }
        [Inject]
        public ILogger<GT02> Logger { get; set; } = null!;
        [Inject]
        public ScrollPositioner ScrollPositioner { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<ContainerDataListItem> _containerDataForGridViewsList = new();
        private HashSet<ContainerDataListItem> _selectedBlContainerList = new();
        private List<ToscsvYardmap> _containerLocationsList = new();
        private List<MsmPrinter> _msmPrinterList = new();
        private List<MsmPrinter> _msmPrinterNoList = new();
        private List<MstPermission> _mstPermissionList = new();
        private List<string> _errorMessages = new();

        private MstContainer _container = new();
        private User _user = new();
        private MstPortschedule _portSchedule = new();
        private MstBl _bl = new();
        private MstBooking _booking = new();
        private MstPermission _permission = new();
        private MsmVessel _vessel = new();
        private GT02DataForGridView _gt02DataForGridView = new();
        private ContainerDataForGridView _containerItem = new();
        private BlAndBookingForGridView _blAndBookingForGridView = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _inputPlacardNo = "";
        private string? _vesselName;
        private string _containerNoBackgroundColor = DefaultColor.DisabledColor;
        private string _inputPlacardNoBackColor = DefaultColor.BackColor;
        private string _importTextColor = DefaultColor.TextColor;
        private string _exportTextColor = DefaultColor.TextColor;
        private string _etaTextColor = DefaultColor.DateEmptyTextColor;
        private string _etdTextColor = DefaultColor.DateEmptyTextColor;
        private string _cyOpenTextColor = DefaultColor.DateEmptyTextColor;
        private string _periodStartTextColor = DefaultColor.DateEmptyTextColor;
        private string _periodEndTextColor = DefaultColor.DateEmptyTextColor;
        private string _deadLineTextColor = DefaultColor.DateEmptyTextColor;
        private string _inputPrinterBackColor = DefaultColor.BackColor;
        private string _inputSeal1BackColor = DefaultColor.BackColor;
        private string _inputSeal2BackColor = DefaultColor.BackColor;
        private string _inputSeal3BackColor = DefaultColor.BackColor;
        private string _inputReseal1BackColor = DefaultColor.BackColor;
        private string _inputReseal2BackColor = DefaultColor.BackColor;
        private string _inputReseal3BackColor = DefaultColor.BackColor;
        private string _headerTextColor = DefaultColor.TextColor;
        private string _fullEmptyBackColor = DefaultColor.DisabledColor;
        private string _header = "";
        private string _fullEmpty = "";
        private string _printerNo;
        private string _currentBerthCd;
        private string _berthCd;
        private string _cancelReturnMessage = "";
        private string _secondaryTextColor = "#909090";
        private string _gateUserCd;

        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _showsContainerUpdateModal = false;
        private bool _showsContainerDmgModal = false;
        private bool _isDisabledOkBtn = true;
        private bool _isFixOkBtn = true;
        private bool _isPrinterNoError = false;
        private bool _isValidSeal1Format = false;
        private bool _isValidSeal2Format = false;
        private bool _isValidSeal3Format = false;
        private bool _isValidReseal1Format = false;
        private bool _isValidReseal2Format = false;
        private bool _isValidReseal3Format = false;
        private bool _isProgramaticFocus = false;
        private bool _showsReprintModal = false;
        private bool _showsCancelReturnModal = false;
        private bool _isEirNewRecordAdd = true;
        private bool _showsLoadingIcon = false;
        private bool _isSearchProcess = false;

        private int _gateInOutDiv = 2;

        private ElementReference _focusPrinterNo;
        private ElementReference _focusDamageConfirmButton;
        private ElementReference _focusPlacardNo;
        private ElementReference _focusReSeal1;
        private ElementReference _focusReSeal2;
        private ElementReference _focusReSeal3;
        private ElementReference _focusSeal1;
        private ElementReference _focusSeal2;
        private ElementReference _focusSeal3;
        private ElementReference _focusOkButton;
        private ElementReference _focusErrorModalOkButton;
        private ElementReference _focusSuccessModalOkButton;
        private ElementReference _focusReprintButton;
        private ElementReference _focusCancelReturnYesButton;
        private ElementReference _focusCancelReturnNoButton;

        private List<ElementReference> _focusCancelReturnButtonGroup = new();

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await CreateDisplayDataAsync();
                await FocusPlacardNoAsync();
            }
            catch (Exception ex)
            {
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

        private async ValueTask CreateDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _msmPrinterNoList = await MsmPrintersQueryService.FetchAllAsync();
            }
            catch (Exception ex)
            {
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

                _isDisabledOkBtn = true;
                _isFixOkBtn = true;
                _errorMessages.Clear();
                _inputPlacardNoBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(_inputPlacardNo))
                {
                    _inputPlacardNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._placardNoInputRequired);
                    _showsErrorMessageModal = true;
                    await FocusErrorModalOkAsync();
                    return;
                }

                _inputPlacardNo = _inputPlacardNo.ToUpper();

                if (!_inputPlacardNo.IsUpperCaseAndNumber())
                {
                    _inputPlacardNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「プラカード」は半角英数字(大文字)で入力してください。");
                    _showsErrorMessageModal = true;
                    await FocusErrorModalOkAsync();
                    return;
                }

                await LoadContainerDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask LoadContainerDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ClearDisplayData();

                _permission = await MstPermissionQueryService.FetchByGateOutReceptDateAndPlacardNoAsync(_inputPlacardNo);

                if (_permission is null) throw new DataNotFoundException();

                if (_permission.GateOutDate != null)
                {
                    _errorMessages.Add("入力されたプラカード番号 [" + _inputPlacardNo + "] は搬出済みです。");
                    _inputPlacardNoBackColor = DefaultColor.ErrorColor;
                    _showsErrorMessageModal = true;
                    await FocusErrorModalOkAsync();

                    return;
                }

                _container = await MstContainerQueryService.FetchByContainerInfoIdAndOperatorCdAsync(_permission.ContainerInfoId ?? 0, _operatorCd);

                if (_container is null) throw new DataNotFoundException();

                await DisplayDataAsync();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await DisplayContainerDataAsync(_container);

                _inputPlacardNo = "";
                await FocusReSeal1Async();
                _isDisabledOkBtn = false;
                _isFixOkBtn = false;
            }
            catch (DataNotFoundException)
            {
                _errorMessages.Add("該当するプラカード番号 [" + _inputPlacardNo + "] が存在しません。");
                _inputPlacardNoBackColor = DefaultColor.ErrorColor;
                _showsErrorMessageModal = true;

                await FocusErrorModalOkAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DisplayDataAsync()
        {
            _containerLocationsList = await ToscsvYardmapQueryService.FetchYardContainer();
            _mstPermissionList = await MstPermissionQueryService.FetchByContainersInfoIdAsync(_container.ContainerInfoId);

            if (_container.ImpOrExp == 1)
            {
                await FindVesselDataAsync();
                await DisplayBlDataAsync();
                await FindBlContainerDataListAsync(_bl?.BlId, _portSchedule);
            }
            else if (_container.ImpOrExp == 2)
            {
                await FindVesselDataAsync();
                await DisplayBookingDataAsync();
                await FindBookingContainerDataListAsync(_portSchedule);
            }
            else
            {
                if (_container.FreightformCd == "E")
                {
                    DisplayHeaderEmptyVanContainer();
                    await FindEmptyVanContainerDataListAsync();
                }
                else
                {
                    _errorMessages.Add("該当するコンテナはありません。");
                    _showsErrorMessageModal = true;
                    await FocusErrorModalOkAsync();
                }
            }

            _berthCd = FindBerthCd.GetBerthCdByContainerType(_container?.ContainerType, _portSchedule);
        }

        private void DisplayHeaderForBlContainer()
        {
            _fullEmpty = "搬出(実)";
            _header = "[GT004 輸入]";
            _fullEmptyBackColor = "aqua";
            _headerTextColor = DefaultColor.ImportHeaderTextColor;
        }

        private void DisplayHeaderForBookingContainer()
        {
            _fullEmpty = "搬出(実)";
            _header = "[GT004 輸出]";
            _fullEmptyBackColor = "aqua";
            _headerTextColor = DefaultColor.ExportHeaderTextColor;
        }

        private void DisplayHeaderEmptyVanContainer()
        {
            _fullEmpty = "搬出(空)";
            _header = "[GT004 空コンテナ]";
            _fullEmptyBackColor = DefaultColor.BackColor;
            _headerTextColor = DefaultColor.EmptyVanHeaderTextColor;
        }

        private async ValueTask DisplayBlDataAsync()
        {
            _bl = _container.Bls.FirstOrDefault();
            _blAndBookingForGridView = new BlAndBookingForGridView(_bl);
            _exportTextColor = _secondaryTextColor;
            _importTextColor = DefaultColor.TextColor;
            _etdTextColor = _secondaryTextColor;
            _cyOpenTextColor = _secondaryTextColor;

            if (_container.FreightformCd == "F")
                DisplayHeaderForBlContainer();
            else if (_container.FreightformCd == "E")
                DisplayHeaderEmptyVanContainer();

            if (_portSchedule?.Eta != null)
                _etaTextColor = DefaultColor.TextColor;
        }

        private async ValueTask DisplayBookingDataAsync()
        {
            _booking = await MstBookingQueryService.FetchByBookingIdAndOperatorCdAsync(_container.BookingId ?? 0, _operatorCd);
            _blAndBookingForGridView = new BlAndBookingForGridView(_booking);
            _exportTextColor = DefaultColor.TextColor;
            _importTextColor = _secondaryTextColor;
            _etaTextColor = _secondaryTextColor;

            if (_container.FreightformCd == "F")
                DisplayHeaderForBookingContainer();
            else if (_container.FreightformCd == "E")
                DisplayHeaderEmptyVanContainer();

            if (_portSchedule?.Etd != null)
                _etdTextColor = DefaultColor.TextColor;

            if (_portSchedule?.CyOpenDate != null)
                _cyOpenTextColor = DefaultColor.TextColor;
        }

        private async ValueTask FindVesselDataAsync()
        {
            _portSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(Convert.ToInt32(_container?.PortScheduleId), _operatorCd);
            _vessel = await MsmVesselQueryService.FetchByVesselCdAsync(_portSchedule?.VesselCd);
            _vesselName = !string.IsNullOrWhiteSpace(_vessel?.VesselNmEng) ? _vessel?.VesselNmEng : _vessel?.VesselNmJpn;
        }

        private async ValueTask FindEmptyVanContainerDataListAsync()
        {
            var containerLocation = _containerLocationsList.FindByContainerNo(_container?.ContainerNo.Trim());

            var yardLocation = FindLocation(_container.ContainerSize, containerLocation?.Location.Trim());
            var cargoHandling = _containerLocationsList.FindByLocation(containerLocation?.Location.Trim());
            var berthCd = FindBerthCd.GetBerthCdByContainerType(_container?.ContainerType, _portSchedule);

            _containerDataForGridViewsList.Add(new ContainerDataListItem(_container, _portSchedule, yardLocation, cargoHandling, berthCd));

            _containerDataForGridViewsList = _containerDataForGridViewsList.OrderBy(c => c.ContainerNo).ToList();
            _selectedBlContainerList = _containerDataForGridViewsList.Where(x => x.ContainerNo == _container.ContainerNo).ToHashSet();

            await InvokeAsync(StateHasChanged);

            await Task.Run(async () =>
            {
                await ScrollPositioner.ScrollToContainerRow(_selectedBlContainerList?.FirstOrDefault()?.ContainerNo);
            });
        }

        private async ValueTask FindBlContainerDataListAsync(int? blId, MstPortschedule portSchedule)
        {
            var bl = await MstBlQueryService.FetchByBlIdAndOperatorCdAsync(Convert.ToInt32(blId), _operatorCd);
            if (bl?.Containers?.Count > 0)
            {
                foreach (var container in bl.Containers)
                {
                    var containerLocation = _containerLocationsList.FindByContainerNo(container?.ContainerNo.Trim());

                    var yardLocation = FindLocation(container.ContainerSize, containerLocation?.Location.Trim());
                    var cargoHandling = _containerLocationsList.FindByLocation(containerLocation?.Location.Trim());
                    var berthCd = FindBerthCd.GetBerthCdByContainerType(container?.ContainerType, portSchedule);

                    _containerDataForGridViewsList.Add(new ContainerDataListItem(container, portSchedule, yardLocation, cargoHandling, berthCd));
                }

                _containerDataForGridViewsList = _containerDataForGridViewsList.OrderBy(c => c.ContainerNo).ToList();
                _selectedBlContainerList = _containerDataForGridViewsList.Where(x => x.ContainerNo == _container.ContainerNo).ToHashSet();

                await InvokeAsync(StateHasChanged);

                await Task.Run(async () =>
                {
                    await ScrollPositioner.ScrollToContainerRow(_selectedBlContainerList?.FirstOrDefault()?.ContainerNo);
                });
            }
        }

        private async ValueTask FindBookingContainerDataListAsync(MstPortschedule portSchedule)
        {
            var containerList = await MstContainerQueryService.FetchByBookingIdAndOperatorCdAsync(_booking.BookingId, _operatorCd);

            foreach (var container in containerList)
            {
                var containerLocation = _containerLocationsList.FindByContainerNo(container?.ContainerNo.Trim());

                var cargoHandling = _containerLocationsList.FindByLocation(containerLocation?.Location.Trim());
                var yardLocation = FindLocation(container.ContainerSize, containerLocation?.Location.Trim());
                var berthCd = FindBerthCd.GetBerthCdByContainerType(container?.ContainerType, portSchedule);

                _containerDataForGridViewsList.Add(new ContainerDataListItem(container, portSchedule, yardLocation, cargoHandling, berthCd));
            }

            _containerDataForGridViewsList = _containerDataForGridViewsList.OrderBy(c => c.ContainerNo).ToList();
            _selectedBlContainerList = _containerDataForGridViewsList.Where(x => x.ContainerNo == _container.ContainerNo).ToHashSet();

            await InvokeAsync(StateHasChanged);

            await Task.Run(async () =>
            {
                await ScrollPositioner.ScrollToContainerRow(_selectedBlContainerList?.FirstOrDefault()?.ContainerNo);
            });
        }

        private void ClearDisplayData()
        {
            ResetTextAndBackgroundColor();
            _blAndBookingForGridView = new();
            _containerDataForGridViewsList.Clear();
            _selectedBlContainerList.Clear();
            _portSchedule = new();
            _bl = new();
            _booking = new();
            _gt02DataForGridView = new();
            _vesselName = "";
            _header = "";
            _fullEmpty = "";
        }

        private void ResetTextAndBackgroundColor()
        {
            _containerNoBackgroundColor = DefaultColor.DisabledColor;
            _inputPlacardNoBackColor = DefaultColor.BackColor;
            _importTextColor = DefaultColor.TextColor;
            _exportTextColor = DefaultColor.TextColor;
            _etaTextColor = _secondaryTextColor;
            _etdTextColor = _secondaryTextColor;
            _cyOpenTextColor = _secondaryTextColor;
            _periodStartTextColor = _secondaryTextColor;
            _periodEndTextColor = _secondaryTextColor;
            _deadLineTextColor = _secondaryTextColor;
            _headerTextColor = DefaultColor.TextColor;
            _fullEmptyBackColor = DefaultColor.DisabledColor;
            ResetErrorBackgroundColor();
        }

        private void ResetErrorBackgroundColor()
        {
            _inputPrinterBackColor = DefaultColor.BackColor;
            _inputSeal1BackColor = DefaultColor.BackColor;
            _inputSeal2BackColor = DefaultColor.BackColor;
            _inputSeal3BackColor = DefaultColor.BackColor;
            _inputReseal1BackColor = DefaultColor.BackColor;
            _inputReseal2BackColor = DefaultColor.BackColor;
            _inputReseal3BackColor = DefaultColor.BackColor;
        }

        private async Task CloseErrorMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                _showsErrorMessageModal = false;

                if (_isValidSeal1Format)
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

                else if (_isPrinterNoError)
                    await FocusPrinterNoAsync();

                else
                    await FocusPlacardNoAsync();

                _isPrinterNoError = false;
                _isValidSeal1Format = false;
                _isValidSeal2Format = false;
                _isValidSeal3Format = false;
                _isValidReseal1Format = false;
                _isValidReseal2Format = false;
                _isValidReseal3Format = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DisplayContainerDataAsync(MstContainer container)
        {
            var msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(container.OperatorCd);
            var containerLocation = _containerLocationsList.FindByContainerNo(container?.ContainerNo.Trim());
            var yardLocation = FindLocation(container.ContainerSize, containerLocation?.Location?.Trim());
            var isContainerDamageExist = await MstContainerDemagesQueryService.HasContainerNoAsync(container.ContainerNo);

            _gt02DataForGridView = new GT02DataForGridView(_permission, container, msmOperator, yardLocation, isContainerDamageExist);

            if (_gt02DataForGridView.ContainerSize == "40")
                _containerNoBackgroundColor = DefaultColor.ContainerSize40BackColor;

            else if (_gt02DataForGridView.ContainerSize == "20")
                _containerNoBackgroundColor = DefaultColor.ContainerSize20BackColor;

            else
                _containerNoBackgroundColor = DefaultColor.DisabledColor;

            DisplayDateTextColor(_permission);

            _gateUserCd = _operatorCd != "NA" ? _berthCd : FindBerthCd.GetGateUserCd(_userName);
            if (!string.IsNullOrWhiteSpace(_gateUserCd))
                _msmPrinterList = _msmPrinterNoList.FindByPrinterNoAsync(_gateUserCd);
            else
                _msmPrinterList = _msmPrinterNoList.FindByBerthCdA1AndA2Async();

            if (string.IsNullOrWhiteSpace(_currentBerthCd) || _currentBerthCd != _portSchedule?.BerthCd)
            {
                _currentBerthCd = _portSchedule?.BerthCd;

                var printerKey = "PrinterNo" + _currentBerthCd;
                var currentPrinterNo = await sessionStorage.GetAsync<string>(printerKey);

                _printerNo = !string.IsNullOrWhiteSpace(currentPrinterNo.Value) ? currentPrinterNo.Value : _msmPrinterList?.Count == 1 ? _msmPrinterList?.FirstOrDefault()?.PrinterNo : "";
            }
        }

        private void DisplayDateTextColor(MstPermission permission)
        {
            if (permission?.IcoltPeriodFrom is not null)
                _periodStartTextColor = DefaultColor.TextColor;

            if (permission?.IcoltPeriodTo is not null)
            {
                _periodEndTextColor = DefaultColor.TextColor;
                _deadLineTextColor = DefaultColor.TextColor;
            }
        }

        private string GetSelectedBlContainerRowStyle(ContainerDataListItem containerData, int rowIndex)
        {
            return _selectedBlContainerList.Contains(containerData) ? ListStyle.Row.Selected : "";
        }

        private string CurrentSelectedContainerCountLabel
           => $"{_selectedBlContainerList.Count}/{_containerDataForGridViewsList.Count}";

        private async Task CancelBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _inputPlacardNo = "";
                _isDisabledOkBtn = true;
                _isFixOkBtn = true;
                ClearDisplayData();
                await FocusPlacardNoAsync();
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
                ResetErrorBackgroundColor();
                _errorMessages.Clear();

                if (_isSearchProcess) return;
                _isSearchProcess = true;
                _isDisabledOkBtn = true;
                ShowLoadingIcon();

                if (!string.IsNullOrWhiteSpace(_gt02DataForGridView.Seal1))
                {
                    if (!_gt02DataForGridView.Seal1.ToUpper().MatchesSealFormat())
                    {
                        _errorMessages.Add("「SEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputSeal1BackColor = DefaultColor.ErrorColor;
                        _isValidSeal1Format = true;
                    }
                }

                if (!string.IsNullOrWhiteSpace(_gt02DataForGridView.Seal2))
                {
                    if (!_gt02DataForGridView.Seal2.ToUpper().MatchesSealFormat())
                    {
                        _errorMessages.Add("「SEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputSeal2BackColor = DefaultColor.ErrorColor;
                        _isValidSeal2Format = true;
                    }
                }

                if (!string.IsNullOrWhiteSpace(_gt02DataForGridView.Seal3))
                {
                    if (!_gt02DataForGridView.Seal3.ToUpper().MatchesSealFormat())
                    {
                        _errorMessages.Add("「SEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputSeal3BackColor = DefaultColor.ErrorColor;
                        _isValidSeal3Format = true;
                    }
                }

                if (!string.IsNullOrWhiteSpace(_gt02DataForGridView.Reseal1))
                {
                    if (!_gt02DataForGridView.Reseal1.ToUpper().MatchesResealFormat())
                    {
                        _errorMessages.Add("「RESEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputReseal1BackColor = DefaultColor.ErrorColor;
                        _isValidReseal1Format = true;
                    }
                }

                if (!string.IsNullOrWhiteSpace(_gt02DataForGridView.Reseal2))
                {
                    if (!_gt02DataForGridView.Reseal2.ToUpper().MatchesResealFormat())
                    {
                        _errorMessages.Add("「RESEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputReseal2BackColor = DefaultColor.ErrorColor;
                        _isValidReseal2Format = true;
                    }
                }

                if (!string.IsNullOrWhiteSpace(_gt02DataForGridView.Reseal3))
                {
                    if (!_gt02DataForGridView.Reseal3.ToUpper().MatchesResealFormat())
                    {
                        _errorMessages.Add("「RESEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
                        _inputReseal3BackColor = DefaultColor.ErrorColor;
                        _isValidReseal3Format = true;
                    }
                }

                if (string.IsNullOrWhiteSpace(_printerNo))
                {
                    _errorMessages.Add("プリンタが設定されていません。");
                    _inputPrinterBackColor = DefaultColor.ErrorColor;
                    _isPrinterNoError = true;
                }

                await ChecktCtstWorkResult();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    await FocusErrorModalOkAsync();
                    return;
                }

                await SaveGateDataAsync();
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
            try
            {
                _isDisabledOkBtn = true;
                _isFixOkBtn = true;
                _errorMessages.Clear();

                var mstContainer = _gt02DataForGridView.ConvertToMstContainerForGate(_userName);

                var mstPermissions = new List<MstPermission>();
                foreach (var mstPermission in _mstPermissionList)
                {
                    var permission = _gt02DataForGridView.ConvertToMstPermission(_userName, mstPermission);
                    mstPermissions.Add(permission);

                    if (permission.PickDt != null && mstContainer.FreightformCd == "E")
                        mstContainer.FreightformCd = "F";
                }

                var gateOut = _gt02DataForGridView.ConvertGateOut(_userName);
                gateOut.BerthId = _gateUserCd;

                var mstEir = _gt02DataForGridView.ConvertToMstEir(_userName);
                mstEir.ReceptGateArea = _gateUserCd;

                if (_booking != null && _booking.BookingId > 0)
                {
                    mstEir.CargoManagedNo = _booking?.BookingNo;
                    mstEir.CargoOwner = _booking?.ShipperNm ?? "";
                    mstEir.VesselNmJpn = _booking?.VesselNmJpn ?? "";
                    mstEir.PlaceOfArrivalNm = _booking?.Por ?? "";
                    mstEir.Pod = _booking?.Pod ?? "";
                    mstEir.FinalDestinationCd = _booking?.FinalDestinationCd ?? "";
                }
                else if (_bl != null && _bl.BlId > 0)
                {
                    mstEir.CargoManagedNo = _bl?.BlNo;
                    mstEir.CargoOwner = _bl?.ConsigneeNm ?? "";
                    mstEir.VesselNmJpn = _bl?.VesselNmJpn ?? "";
                    mstEir.PlaceOfArrivalNm = !string.IsNullOrWhiteSpace(mstContainer.PlaceOfArrivalNm) ? mstContainer.PlaceOfArrivalNm : _bl?.PlaceOfArrivalNm ?? "";
                    mstEir.Pod = _bl?.Pod ?? "";
                    mstEir.FinalDestinationCd = _bl?.FinalDestinationCd ?? "";
                }
                else
                {
                    mstEir.CargoManagedNo = "";
                    mstEir.CargoOwner = "";
                    mstEir.VesselNmJpn = "";
                    mstEir.PlaceOfArrivalNm = "";
                    mstEir.Pod = mstContainer.Pod ?? "";
                    mstEir.FinalDestinationCd = mstContainer.FinalDestinationCd ?? "";
                }

                var containerDemageDetailsList = new List<MstContainerDamageDetail>();

                var containerDamage = await MstContainerDemagesQueryService.FetchByContainerNoAsync(mstEir.ContainerNo);
                var printers = await MsmPrintersQueryService.FetchByPrinterNoAsync(_printerNo);

                if (containerDamage != null)
                    containerDemageDetailsList = await MstContainerDemageDetailsQueryService.FetchAllContainerListByContainerNoAsync(containerDamage.Id);

                var errorMessage = await CstostGateOutTransactionService.CstostGateOutTransactionAsync(mstContainer, mstPermissions, gateOut, mstEir, containerDemageDetailsList, printers, ValidationMessage);

                if (string.IsNullOrWhiteSpace(errorMessage))
                {
                    _showsSavedMessageModal = true;
                    await FocusSuccessModalOkAsync();
                }
                else
                {
                    _errorMessages.Add(errorMessage);
                    _showsErrorMessageModal = true;
                    ClearDisplayData();
                    await FocusErrorModalOkAsync();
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

        private async Task FixBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var container = await MsmContainerQueryService.FetchByContainerNoAsync(_gt02DataForGridView.ContainerNo);

                if (container is null)
                {
                    _errorMessages.Add(ErrorMessage._searchContainerNotFound);
                    _showsErrorMessageModal = true;
                    return;
                }

                var shippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(container.ShippingCd);
                _containerItem = new ContainerDataForGridView(container, shippingLine);

                if (_containerItem.ContainerProductionDate.HasValue)
                    _containerItem.ContainerProductionDateTextColor = DefaultColor.TextColor;
                else
                    _containerItem.ContainerProductionDateTextColor = _secondaryTextColor;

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
                _containerDataForGridViewsList.Clear();

                var container = _gt02DataForGridView.ConvertToMstContainer(_containerItem, _userName);
                await MstContainerCommandService.ContainerSaveForGateAsync(container);

                var mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(container.ContainerInfoId);
                await DisplayContainerDataAsync(mstContainer);

                if (_bl != null && _bl.BlId > 0)
                    await FindBlContainerDataListAsync(_bl?.BlId, _portSchedule);

                else if (_booking != null && _booking.BookingId > 0)
                    await FindBookingContainerDataListAsync(_portSchedule);

                else
                    await FindEmptyVanContainerDataListAsync();

                _showsContainerUpdateModal = false;

                await FocusReSeal1Async();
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
                CloseSavedMessageModal();
                _inputPlacardNo = "";
                _isDisabledOkBtn = true;
                _isFixOkBtn = true;
                ClearDisplayData();

                await FocusPlacardNoAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void CloseSavedMessageModal()
        {
            _showsSavedMessageModal = false;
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

        private async Task CloseContainerDamageUpdateModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsContainerDmgModal = false;

                var isContainerDamageExist = await MstContainerDemagesQueryService.HasContainerNoAsync(_gt02DataForGridView.ContainerNo);
                _gt02DataForGridView.ContainerDamageFlg = isContainerDamageExist;

                await FocusDamageConfirmButtonAsync();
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

            return string.IsNullOrEmpty(statusCd) ? errMsg
                : errMsg + $"<br>Error Code = [{statusCd}]";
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

        private async void HandleEnterKeyAsync(KeyboardEventArgs e, ElementReference nextFocusElement)
        {
            if (e.Key == "Enter" || e.Key == "NumpadEnter")
                await nextFocusElement.FocusAsync();
        }

        private async Task HandleKeyForDemageConfirmButton(KeyboardEventArgs e, ElementReference nextFocusElement)
        {
            if (e.Key == "Enter" || e.Key == "NumpadEnter")
            {
                _isProgramaticFocus = true;
                HandleEnterKeyAsync(e, nextFocusElement);
                await BookingContainerDmgBtn_OnClickAsync();
            }
        }

        private async Task FocusErrorModalOkAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusErrorModalOkButton.FocusAsync();
        }

        private async Task FocusDamageConfirmButtonAsync()
        {
            StateHasChanged();
            await Task.Delay(500);
            await _focusDamageConfirmButton.FocusAsync();
        }

        private async Task FocusPlacardNoAsync()
        {
            StateHasChanged();
            await Task.Delay(500);
            await _focusPlacardNo.FocusAsync();
        }

        private async Task FocusSeal1Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusSeal1.FocusAsync();
        }

        private async Task FocusSeal2Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusSeal2.FocusAsync();
        }

        private async Task FocusSeal3Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusSeal3.FocusAsync();
        }

        private async Task FocusReSeal1Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusReSeal1.FocusAsync();
        }

        private async Task FocusReSeal2Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusReSeal2.FocusAsync();
        }

        private async Task FocusReSeal3Async()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusReSeal3.FocusAsync();
        }

        private async Task FocusPrinterNoAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusPrinterNo.FocusAsync();
        }

        private async Task FocusReprintButtonAsync()
        {
            StateHasChanged();
            await Task.Delay(500);
            await _focusReprintButton.FocusAsync();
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

                if (string.IsNullOrWhiteSpace(_gt02DataForGridView.ContainerNo))
                    await FocusPlacardNoAsync();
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

        private async ValueTask ChecktCtstWorkResult()
        {
            CtstWorkResult? ctstWorkResult = new();
            if (_container.ImpOrExp == 1 || _container.ImpOrExp == 2)
            {
                ctstWorkResult = await CtstWorkResultQueryService.FetchWorkResultExitsAsync(_container, _portSchedule);
            }
            else
            {
                ctstWorkResult = await CtstWorkResultQueryService.FetchEmptyVanWorkResultExitsAsync(_container);
            }

            if (ctstWorkResult is null)
            {
                _errorMessages.Add("コンテナ番号 [" + _container.ContainerNo + "] はヤード搬出作業が完了していません。");
                _inputPlacardNoBackColor = DefaultColor.ErrorColor;

                return;
            }
        }

        private async Task PlacardNo_OnInputAsync(ChangeEventArgs e)
        {
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _inputPlacardNo = inputValue.ToUpperInvariant();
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

                _gt02DataForGridView.Seal1 = inputValue.ToUpperInvariant();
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

                _gt02DataForGridView.Seal2 = inputValue.ToUpperInvariant();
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

                _gt02DataForGridView.Seal3 = inputValue.ToUpperInvariant();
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

                _gt02DataForGridView.Reseal1 = inputValue.ToUpperInvariant();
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

                _gt02DataForGridView.Reseal2 = inputValue.ToUpperInvariant();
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

                _gt02DataForGridView.Reseal3 = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task ReturnBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _cancelReturnMessage = $"コンテナ番号 [{_container.ContainerNo}]／プラカード番号 [{_gt02DataForGridView.PlacardNo}] の搬出をキャンセルします。\n" +
                    "オペレーションセンターへ連絡してください。";

                _showsCancelReturnModal = true;
                await FocusCancelReturnModalOkAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task FocusCancelReturnModalOkAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            _focusCancelReturnButtonGroup = new() { _focusCancelReturnYesButton, _focusCancelReturnNoButton };
            await _focusCancelReturnYesButton.FocusAsync();
        }

        private async Task CloseCancelReturnModalButton_OnClickAsync()
        {
            await Task.Run(async () =>
            {
                _showsCancelReturnModal = false;
            });
        }

        private async Task CancelReturnButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var cstostVanChg = _gt02DataForGridView.ConvertToCstostVanChg();
                cstostVanChg.VesselownerId = _blAndBookingForGridView?.ShippingCd ?? string.Empty;

                _permission.LastUpdatedByCd = _userName;
                _permission.GateOutReceptDate = null;

                var errorMessage = await CstostGateOutTransactionService.CstostGateOutTransactionAsync(cstostVanChg, _permission, ValidationMessage);

                if (string.IsNullOrWhiteSpace(errorMessage))
                {
                    _showsSavedMessageModal = true;
                    await FocusSuccessModalOkAsync();
                }
                else
                {
                    _errorMessages.Add(errorMessage);
                    _showsErrorMessageModal = true;
                    ClearDisplayData();
                    await FocusErrorModalOkAsync();
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                _showsCancelReturnModal = false;
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task FocusSuccessModalOkAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusSuccessModalOkButton.FocusAsync();
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;
    }
}
