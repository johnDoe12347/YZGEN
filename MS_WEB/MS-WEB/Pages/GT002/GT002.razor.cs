using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using MS_WEB.Data;
using MS_WEB.Data.Link;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Pages.MS073;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;
using MudBlazor;
using Radzen;

namespace MS_WEB.Pages.GT002
{
    public partial class GT002 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.GT002;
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
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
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
        public ICstostGateOutAccFTransactionService CstostGateOutAccFTransactionService { get; set; } = null!;
        [Inject]
        public ICstostGateOutAccCTransactionService CstostGateOutAccCTransactionService { get; set; } = null!;
        [Inject]
        public IMstInspectionQueryService MstInspectionQueryService { get; set; } = null!;
        [Inject]
        public IMsmPrintersQueryService MsmPrintersQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerDemagesQueryService MstContainerDemagesQueryService { get; set; } = null!;
        [Inject]
        public ILogger<GT002> Logger { get; set; } = null!;
        [Inject]
        public ScrollPositioner ScrollPositioner { get; set; } = null!;
        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;

        [Parameter]
        public string? ContainerNumber { get; set; }
        [Parameter]
        public int ContainerInfoId { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<ContainerDataListItem> _containerDataForGridViewsList = new();
        private HashSet<ContainerDataListItem> _selectedBlContainerList = new();
        private HashSet<ContainerDataListItem> _selectedBlContainerListForDeliveryNo = new();
        private List<ToscsvYardmap> _containerLocationsList = new();
        private List<MsmPrinter> _msmPrinterList = new();
        private List<MsmPrinter> _msmPrinterNoList = new();
        private List<string> _errorMessages = new();

        private MstContainer _container = new();
        private User _user = new();
        private MstPortschedule _portSchedule = new();
        private MstBooking _booking = new();
        private MstPermission _permission = new();
        private MsmVessel _vessel = new();
        private MstInspection _mstInspection = new();
        private GT002DataForGridView _gt002DataForGridView = new();
        private ContainerDataForGridView _containerItem = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _inputContainerNo = "";
        private string _containerNoBackgroundColor = "";
        private string? _vesselName;
        private string _berthCd;
        private string _gateUserCd;
        private string _inputContainerNoBackColor = DefaultColor.BackColor;
        private string _inputPlacardNoBackColor = DefaultColor.BackColor;
        private string _etdTextColor = DefaultColor.DateEmptyTextColor;
        private string _cyOpenTextColor = DefaultColor.DateEmptyTextColor;
        private string _periodStartTextColor = DefaultColor.DateEmptyTextColor;
        private string _periodEndTextColor = DefaultColor.DateEmptyTextColor;
        private string _deadLineTextColor = DefaultColor.DateEmptyTextColor;
        private string _sketchTextColor = DefaultColor.DateEmptyTextColor;

        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _showsCancelMessageModal = false;
        private bool _showsContainerUpdateModal = false;
        private bool _isDisabledOkBtn = true;
        private bool _isDisabledFixBtn = true;
        private bool _isNotError = true;
        private bool _isCancelError = false;
        private bool _isPlacardNoError = false;
        private bool _isDisabledPlacardNo = false;
        private bool _isYardLocationError = false;
        private bool _showsContainerDmgModal = false;
        private bool _isDamageConfirmBtn = true;
        private bool _isProgramaticFocus = false;
        private bool _showsLoadingIcon = false;
        private bool _isSearchProcess = false;

        private ElementReference _focusYesContinueButton;
        private ElementReference _focusContainerNo;
        private ElementReference _focusPlacardNo;
        private ElementReference _focusOkButton;
        private ElementReference _focusErrorModalOkButton;
        private ElementReference _focusSuccessModalOkButton;
        private ElementReference _focusCancelButton;
        private ElementReference _focusDamageConfirmButton;
        private ElementReference _focusCancelModalYesButton;
        private ElementReference _focusCancelModalNoButton;

        private List<ElementReference> _focusCancelModalButtonGroup = new();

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
            if (ContainerInfoId != 0)
                ContainerNumber = (await MstContainerQueryService.FetchByContainerInfoIdAndOperatorCdAsync(ContainerInfoId, _operatorCd))?.ContainerNo;

            if (!string.IsNullOrWhiteSpace(ContainerNumber))
            {
                _inputContainerNo = ContainerNumber;
                await LoadContainerDataAsync();
            }
        }

        private async ValueTask LoadContainerDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ClearDisplayData();

                _container = await MstContainerQueryService.FetchExportContainerByContainerNoAndOperatorCdAsync(_inputContainerNo, _operatorCd);
                _msmPrinterNoList = await MsmPrintersQueryService.FetchAllAsync();

                if (_container is null) throw new DataNotFoundException();

                var permission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(_container.ContainerInfoId);
                var yardMap = await ToscsvYardmapQueryService.FindByContainerNo(_inputContainerNo);

                if (permission?.GateOutReceptDate?.Date > DateTime.Now.Date.AddDays(-30) && permission.GateOutDate == null && (yardMap?.StoragestatusCd == 1 || yardMap?.StoragestatusCd == 5))
                {
                    _errorMessages.Add($@"入力されたコンテナ番号 [{_inputContainerNo}] は搬出受付済みです。<br>搬出作業をキャンセルしますか？");
                    _portSchedule = new();
                    _showsCancelMessageModal = true;

                    await FocusCancelMessageModalAsync();

                    return;
                }

                if (permission?.GateOutReceptDate != null)
                {
                    if (permission.GateOutDate == null && (yardMap == null || (yardMap?.StoragestatusCd != 1 && yardMap?.StoragestatusCd != 5)))
                        _errorMessages.Add("入力されたコンテナ番号 [" + _inputContainerNo + "] は搬出作業中または搬出作業が完了しています。");

                    else if (permission.GateOutDate != null && yardMap == null)
                        _errorMessages.Add("入力されたコンテナ番号 [" + _inputContainerNo + "] は搬出済みです。");

                    _portSchedule = new();

                    if (_errorMessages.Any())
                    {
                        _showsErrorMessageModal = true;
                        _isNotError = false;

                        await FocusErrorModalOk();
                        return;
                    }
                }

                _portSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(Convert.ToInt32(_container?.PortScheduleId), _operatorCd);

                await DisplayData(_container, _portSchedule);
                DisplayDateTextColor(_portSchedule);
            }
            catch (DataNotFoundException)
            {
                _errorMessages.Add("該当するコンテナ番号 [" + _inputContainerNo + "] が存在しません。");
                _showsErrorMessageModal = true;

                await FocusErrorModalOk();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DisplayData(MstContainer container, MstPortschedule portSchedule)
        {
            _vessel = await MsmVesselQueryService.FetchByVesselCdAsync(_portSchedule?.VesselCd);
            _vesselName = !string.IsNullOrWhiteSpace(_vessel?.VesselNmEng) ? _vessel?.VesselNmEng : _vessel?.VesselNmJpn;

            _booking = await MstBookingQueryService.FetchByBookingIdAndOperatorCdAsync(Convert.ToInt32(container.BookingId), _operatorCd);
            _berthCd = FindBerthCd.GetBerthCdByContainerType(container?.ContainerType, portSchedule);
            _gateUserCd = _operatorCd != "NA" ? _berthCd : FindBerthCd.GetGateUserCd(_userName);

            await FindBookingContainerDataList(_booking?.BookingId, portSchedule);
            await LoadContainerDataByInFoIdAsync(_selectedBlContainerList.FirstOrDefault());
        }

        private async ValueTask FindBookingContainerDataList(int? bookingId, MstPortschedule portSchedule)
        {
            var bookingList = await MstContainerQueryService.FetchByBookingIdAndOperatorCdAsync(_booking.BookingId, _operatorCd);
            _containerLocationsList = await ToscsvYardmapQueryService.FetchYardContainer();

            foreach (var container in bookingList)
            {
                var containerLocation = _containerLocationsList.FindByContainerNo(container?.ContainerNo.Trim());

                var yardLocation = FindLocation(container.ContainerSize, containerLocation?.Location.Trim());
                var cargoHandling = _containerLocationsList.FindByLocation(containerLocation?.Location.Trim());
                var berthCd = FindBerthCd.GetBerthCdByContainerType(container?.ContainerType, portSchedule);

                _containerDataForGridViewsList.Add(new ContainerDataListItem(container, portSchedule, yardLocation, cargoHandling, berthCd));
            }

            _containerDataForGridViewsList = _containerDataForGridViewsList.OrderBy(c => c.ContainerNo).ToList();

            if (!string.IsNullOrWhiteSpace(_inputContainerNo))
                _selectedBlContainerList = _containerDataForGridViewsList.Where(x => x.ContainerNo == _inputContainerNo).ToHashSet();
            else
                _selectedBlContainerList = _containerDataForGridViewsList.Where(x => x.ContainerNo == _selectedBlContainerList?.FirstOrDefault()?.ContainerNo).ToHashSet();

            await InvokeAsync(StateHasChanged);

            await Task.Run(async () =>
            {
                await ScrollPositioner.ScrollToContainerRow(_selectedBlContainerList?.FirstOrDefault()?.ContainerNo);
            });
        }

        private void DisplayDateTextColor(MstPortschedule portSchedule)
        {
            if (_portSchedule?.Etd != null)
                _etdTextColor = DefaultColor.TextColor;

            if (_portSchedule?.CyOpenDate != null)
                _cyOpenTextColor = DefaultColor.TextColor;
        }

        private void ClearDisplayData()
        {
            _errorMessages.Clear();
            _containerDataForGridViewsList.Clear();
            _selectedBlContainerList.Clear();
            _portSchedule = new();
            _booking = new();
            _gt002DataForGridView = new();
            _vesselName = "";
        }

        private async Task CloseErrorMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                _showsErrorMessageModal = false;
                _showsCancelMessageModal = false;

                if (_isPlacardNoError)
                {
                    await FocusPlacardInputBox();
                    _isPlacardNoError = false;
                }
                else if (_isYardLocationError)
                {
                    await FocusCancelBtnAsync();
                    _isYardLocationError = false;
                }
                else
                {
                    NavigationManager.NavigateTo("/GT01");
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask LoadContainerDataByInFoIdAsync(ContainerDataListItem containerItem)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var container = await MstContainerQueryService.FetchByContainerInfoIdOperatorCdAsync(_container.ContainerInfoId, _operatorCd);

                if (container is null) throw new DataNotFoundException();

                _mstInspection = await MstInspectionQueryService.FetchByContainerInfoIdAsync(container.ContainerInfoId);

                await DisplayContainerData(container);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DisplayContainerData(MstContainer container)
        {
            _permission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(container.ContainerInfoId);

            var msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(container.OperatorCd);
            var yardMap = await ToscsvYardmapQueryService.FindByContainerNo(container?.ContainerNo.Trim());
            var yardLocation = FindLocation(container.ContainerSize, yardMap?.Location?.Trim());
            var isContainerDamageExist = await MstContainerDemagesQueryService.HasContainerNoAsync(container.ContainerNo);

            _gt002DataForGridView = new GT002DataForGridView(_permission, _mstInspection, container, msmOperator, yardLocation, isContainerDamageExist);

            if (!string.IsNullOrWhiteSpace(_gt002DataForGridView.PlacardNo))
                _isDisabledOkBtn = false;

            if (!string.IsNullOrWhiteSpace(_gt002DataForGridView.ContainerSize) && !string.IsNullOrWhiteSpace(_gt002DataForGridView.ContainerType) &&
                !string.IsNullOrWhiteSpace(_gt002DataForGridView.ContainerHeight))
                _isDisabledFixBtn = false;

            if (_gt002DataForGridView.ContainerSize == "40")
                _containerNoBackgroundColor = DefaultColor.ContainerSize40BackColor;

            else if (_gt002DataForGridView.ContainerSize == "20")
                _containerNoBackgroundColor = DefaultColor.ContainerSize20BackColor;

            else _containerNoBackgroundColor = DefaultColor.DisabledColor;

            _isDisabledPlacardNo = false;
            _isDisabledOkBtn = false;
            _isDamageConfirmBtn = false;
            _inputPlacardNoBackColor = DefaultColor.BackColor;

            if (string.IsNullOrWhiteSpace(_gt002DataForGridView.YardLocation))
            {
                _isDisabledPlacardNo = true;
                _isDisabledOkBtn = true;
                var errMsg = string.Format("他社の取り扱いコンテナです。アクセスできません。");
                _errorMessages.Add(errMsg);
                _showsErrorMessageModal = true;
                _isNotError = false;
                _isYardLocationError = true;
                _inputPlacardNoBackColor = DefaultColor.DisabledColor;
                await FocusErrorModalOk();
            }

            DisplayDateTextColor(_permission);

            _inputContainerNo = "";

            if (!_isYardLocationError)
                await FocusPlacardNoAsync();
        }

        private async Task ContainerList_RowClickAsync(DataGridRowClickEventArgs<ContainerDataListItem> container)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _selectedBlContainerList.Clear();
                _container.ContainerInfoId = container.Item.ContainerInfoId;

                _selectedBlContainerList.Add(container.Item);

                await LoadContainerDataByInFoIdAsync(_selectedBlContainerList?.FirstOrDefault());
                await InvokeAsync(StateHasChanged);

                if (!_isYardLocationError)
                    await FocusPlacardInputBox();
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
            if (permission?.FreetimeFrom is not null)
                _periodStartTextColor = DefaultColor.TextColor;

            if (permission?.FreetimeTo is not null)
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
                _inputContainerNo = "";
                _containerNoBackgroundColor = "";
                _isDisabledFixBtn = true;
                _isDisabledOkBtn = true;
                _isDamageConfirmBtn = true;
                ClearDisplayData();

                NavigationManager.NavigateTo("/GT01");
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

                if (!await ValidateForSaveAsync())
                    return;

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
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SaveGateDataAsync()
        {
            try
            {
                var mstContainer = _gt002DataForGridView.ConvertToMstContainerForGate(_userName);
                var mstPermission = _gt002DataForGridView.ConvertToMstPermission(_userName, _permission);
                var gateOutAccF = _gt002DataForGridView.ConvertGateOutAccF(_userName);
                var gateOutAcc = _gt002DataForGridView.ConvertGateOutAcc(_userName);

                gateOutAccF.BerthId = _gateUserCd;
                gateOutAccF.GateLaneNo = _gateUserCd;
                gateOutAccF.VesselId = string.IsNullOrWhiteSpace(_portSchedule?.VesselCd) ? "" : _portSchedule?.VesselCd;
                gateOutAccF.VesselownerId = _booking.ShippingCd;
                gateOutAccF.VoyNo = _portSchedule?.ExpVoyageNo;
                gateOutAccF.Line = _portSchedule?.RoutesCd;
                gateOutAccF.BookingNo = _booking?.BookingNo;
                gateOutAccF.Pol = _booking?.Pol;
                gateOutAccF.Pod = _booking?.Pod;
                gateOutAccF.PortOfFinalDestination = _booking?.FinalDestinationCd;

                gateOutAcc.BerthId = _gateUserCd;
                gateOutAcc.GateLaneNo = _gateUserCd;

                var permissionList = new List<MstPermission>();
                permissionList.Add(mstPermission);

                var errorMessage = await CstostGateOutAccFTransactionService.CstostGateOutAccFTransactionAsync(mstContainer, permissionList, gateOutAccF, gateOutAcc, ValidationMessage);

                if (string.IsNullOrWhiteSpace(errorMessage))
                {
                    _showsSavedMessageModal = true;
                    await FocusSuccessModalOk();
                }
                else
                {
                    _errorMessages.Add(errorMessage);
                    _showsErrorMessageModal = true;
                    _isNotError = false;
                    await FocusErrorModalOk();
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

                var container = await MsmContainerQueryService.FetchByContainerNoAsync(_gt002DataForGridView.ContainerNo);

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
                _containerDataForGridViewsList.Clear();

                var container = _gt002DataForGridView.ConvertToMstContainer(_containerItem, _userName);
                await MstContainerCommandService.ContainerSaveForGateAsync(container);

                var mstCcontainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(container.ContainerInfoId);
                await DisplayContainerData(mstCcontainer);
                await FindBookingContainerDataList(_booking?.BookingId, _portSchedule);

                _showsContainerUpdateModal = false;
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
                _inputContainerNo = "";
                _berthCd = "";
                _isDisabledOkBtn = true;
                _isDisabledFixBtn = true;
                _isDamageConfirmBtn = true;
                ClearDisplayData();

                NavigationManager.NavigateTo("/GT01");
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

        private async Task PlacardNoEnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                _errorMessages.Clear();
                _inputPlacardNoBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(_gt002DataForGridView.PlacardNo))
                {
                    _inputPlacardNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._placardNoInputRequired);
                    _isNotError = false;
                    _showsErrorMessageModal = true;
                    await FocusErrorModalOk();
                    _isPlacardNoError = true;

                    return;
                }

                _gt002DataForGridView.PlacardNo = _gt002DataForGridView.PlacardNo.ToUpper();

                if (!_gt002DataForGridView.PlacardNo.IsUpperCaseAndNumber())
                {
                    _inputPlacardNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「プラカード番号」は半角英数字(大文字)で入力してください。");
                    _isNotError = false;
                    _showsErrorMessageModal = true;
                    await FocusErrorModalOk();
                    _isPlacardNoError = true;

                    return;
                }

                _isDisabledOkBtn = false;
                await _focusOkButton.FocusAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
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

                await FocusContainerNo();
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
                _showsCancelMessageModal = false;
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

        private async Task OkBtn_OnKeyDownAsync(KeyboardEventArgs e)
        {
            if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

            await SaveGateDataAsync();
        }

        private string ValidationMessage(string containerNo, string statusCd)
        {
            var errMsg = string.Format("コンテナ番号[{0}]は登録できませんでした。", containerNo);

            return string.IsNullOrEmpty(statusCd) ? errMsg
                : errMsg + $"<br>Error Code = [{statusCd}]";
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                _showsCancelMessageModal = false;
                _showsErrorMessageModal = false;
                _errorMessages.Clear();

                var permissionList = await MstPermissionQueryService.FetchByContainersInfoIdAsync(_container.ContainerInfoId);
                var gateOutAccC = _gt002DataForGridView.ConvertGateOutAccC(_userName);

                gateOutAccC.ContainerNo = _inputContainerNo;

                var statusCd = await CstostGateOutAccCTransactionService.CstostGateOutAccCTransactionAsync(permissionList, gateOutAccC);

                if (statusCd != null)
                {
                    if (statusCd == 0)
                        _errorMessages.Add("受付済の作業をキャンセルしました。");
                    else
                        _errorMessages.Add("キャンセルできませんでした。" + $"<br>Error Code = [{statusCd}]");
                }
                else
                {
                    _errorMessages.Add(string.Format("コンテナ番号[{0}]はキャンセルできませんでした。", _inputContainerNo));
                }

                _showsErrorMessageModal = true;
                _isNotError = false;

                await FocusErrorModalOk();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private async Task FocusContainerNo()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusContainerNo.FocusAsync();
        }

        private async Task FocusErrorModalOk()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusErrorModalOkButton.FocusAsync();
        }

        private async Task FocusPlacardInputBox()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusPlacardNo.FocusAsync();
        }

        private async Task FocusSuccessModalOk()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusSuccessModalOkButton.FocusAsync();
        }

        private async Task FocusYesContinueButton()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusYesContinueButton.FocusAsync();
        }

        private async Task FocusCancelBtnAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusCancelButton.FocusAsync();
        }

        private async Task FocusPlacardNoAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusPlacardNo.FocusAsync();
        }

        private async Task CloseContainerDamageUpdateModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsContainerDmgModal = false;

                var isContainerDamageExist = await MstContainerDemagesQueryService.HasContainerNoAsync(_gt002DataForGridView.ContainerNo);
                _gt002DataForGridView.ContainerDamageFlg = isContainerDamageExist;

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
            StateHasChanged();
            await Task.Delay(500);
            await _focusDamageConfirmButton.FocusAsync();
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

        private async Task EnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                _isNotError = false;
                _errorMessages.Clear();
                _inputContainerNoBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(_inputContainerNo))
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._containerNoInputRequired);
                    _showsErrorMessageModal = true;
                    return;
                }

                _inputContainerNo = _inputContainerNo.ToUpper();

                if (!_inputContainerNo.IsUpperCaseAndNumber())
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「コンテナ番号」は半角英数字(大文字)で入力してください。");
                    _showsErrorMessageModal = true;
                    await FocusYesContinueButton();
                    return;
                }

                if (!_inputContainerNo.MatchesCheckDigitFormat())
                    throw new ArgumentException();

                await LoadContainerDataAsync();
            }
            catch (ArgumentException)
            {
                _errorMessages.Add(string.Format("入力されたコンテナ番号 [{0}] のチェックディジットが一致しません。処理を継続しますか。", _inputContainerNo));
                _isNotError = true;
                _showsErrorMessageModal = true;

                await FocusYesContinueButton();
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

        private async Task PlacardNo_OnInputAsync(ChangeEventArgs e)
        {
            _isDisabledOkBtn = true;

            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _gt002DataForGridView.PlacardNo = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            _isDisabledOkBtn = false;
        }

        private async Task FocusCancelMessageModalAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            _focusCancelModalButtonGroup = new() { _focusCancelModalYesButton, _focusCancelModalNoButton };
            await _focusCancelModalNoButton.FocusAsync();
        }

        private async Task<bool> ValidateForSaveAsync()
        {
            _isDisabledOkBtn = true;
            _errorMessages.Clear();
            _inputPlacardNoBackColor = DefaultColor.BackColor;

            if (string.IsNullOrWhiteSpace(_gt002DataForGridView.PlacardNo))
            {
                _inputPlacardNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add(ErrorMessage._placardNoInputRequired);
                _isNotError = false;
                _showsErrorMessageModal = true;
                await FocusErrorModalOk();
                _isPlacardNoError = true;
                return false;
            }

            if (!_gt002DataForGridView.PlacardNo.IsUpperCaseAndNumber())
            {
                _inputPlacardNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「プラカード番号」は半角英数字(大文字)で入力してください。");
                _isNotError = false;
                _showsErrorMessageModal = true;
                await FocusErrorModalOk();
                _isPlacardNoError = true;
                return false;
            }

            return true;
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;
    }
}
