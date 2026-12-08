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

namespace MS_WEB.Pages.GT003
{
    public partial class GT003 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.GT003;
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
        public ICstostGateOutAccCTransactionService CstostGateOutAccCTransactionService { get; set; } = null!;
        [Inject]
        public IMstInspectionQueryService MstInspectionQueryService { get; set; } = null!;
        [Inject]
        public IMsmPrintersQueryService MsmPrintersQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerDemagesQueryService MstContainerDemagesQueryService { get; set; } = null!;
        [Inject]
        public ICstostGateOutAccETransactionService CstostGateOutAccETransactionService { get; set; } = null!;
        [Inject]
        public ILogger<GT003> Logger { get; set; } = null!;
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
        private HashSet<ContainerDataListItem> _selectedContainerList = new();
        private HashSet<ContainerDataListItem> _selectedBookingContainerList = new();
        private List<ToscsvYardmap> _containerLocationsList = new();
        private List<MsmPrinter> _msmPrinterList = new();
        private List<MsmPrinter> _msmPrinterNoList = new();
        private List<MsmOperator> _msmOperatorList = new();
        private List<string> _errorMessages = new();
        private List<string> _warnMessages = new();

        private MstContainer _container = new();
        private User _user = new();
        private MstPortschedule _portSchedule = new();
        private MstBl _bl = new();
        private MstBooking _booking = new();
        private MstPermission _permission = new();
        private MsmVessel _vessel = new();
        private MstInspection _mstInspection = new();
        private GT003DataForGridView _gt003DataForGridView = new();
        private ContainerDataForGridView _containerItem = new();
        private BlAndBookingForGridView _blAndBookingForGridView = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _inputContainerNo = "";
        private string _containerNoBackgroundColor = "";
        private string? _vesselName;
        private string _berthCd;
        private string _gateUserCd;
        private string _inputContainerNoBackColor = DefaultColor.BackColor;
        private string _inputPlacardNoBackColor = DefaultColor.BackColor;
        private string _inputGrossWeightBackColor = DefaultColor.BackColor;
        private string _cyOpenTextColor = DefaultColor.DateEmptyTextColor;
        private string _periodStartTextColor = DefaultColor.DateEmptyTextColor;
        private string _periodEndTextColor = DefaultColor.DateEmptyTextColor;
        private string _deadLineTextColor = DefaultColor.DateEmptyTextColor;
        private string _importTextColor = "#909090";
        private string _exportTextColor = "#909090";

        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _showsWarningMessageModal = false;
        private bool _showsContainerUpdateModal = false;
        private bool _showsCancelMessageModal = false;
        private bool _isDisabledOkBtn = true;
        private bool _isDisabledFixBtn = true;
        private bool _isPlacardNoError = false;
        private bool _isGrossWeightError = false;
        private bool _isDisabledPlacardNo = false;
        private bool _isYardLocationError = false;
        private bool _showsContainerDmgModal = false;
        private bool _isDamageConfirmBtn = true;
        private bool _isProgramaticFocus = false;
        private bool _showsLoadingIcon = false;
        private bool _isSearchProcess = false;
        private bool _isDisabledYesBtn = false;

        private ElementReference _focusContainerNo;
        private ElementReference _focusPlacardNo;
        private ElementReference _focusGrossWeight;
        private ElementReference _focusOkButton;
        private ElementReference _focusErrorModalOkButton;
        private ElementReference _focusWarningModalOkButton;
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
                await FocusContainerNoAsync();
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

                _container = await MstContainerQueryService.FetchByContainerInfoIdAndOperatorCdAsync(ContainerInfoId, _operatorCd);

                if (_container is null) throw new DataNotFoundException();

                var permission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(_container.ContainerInfoId);
                var yardMap = await ToscsvYardmapQueryService.FindByContainerNo(_inputContainerNo);
                var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(_inputContainerNo);

                if (permission?.GateOutReceptDate?.Date > DateTime.Now.Date.AddDays(-30) && permission.GateOutDate == null && (yardMap?.StoragestatusCd == 1 || yardMap?.StoragestatusCd == 5))
                {
                    _errorMessages.Add($@"入力されたコンテナ番号 [{_inputContainerNo}] は搬出受付済みです。<br>搬出作業をキャンセルしますか？");

                    _portSchedule = new();
                    _showsCancelMessageModal = true;

                    await FocusCancelNoBtnAsync();

                    return;
                }

                if (permission?.GateOutReceptDate != null)
                {
                    if (permission.GateOutDate == null && (yardMap == null || (yardMap?.StoragestatusCd != 1 && yardMap?.StoragestatusCd != 5)))
                        _errorMessages.Add("入力されたコンテナ番号 [" + _inputContainerNo + "] は搬出作業中または搬出作業が完了しています。");

                    else if (permission.GateOutDate != null && yardMap == null)
                        _errorMessages.Add("入力されたコンテナ番号 [" + _inputContainerNo + "] は搬出済みです。");

                    if (_errorMessages.Any())
                    {
                        _portSchedule = new();
                        _showsErrorMessageModal = true;

                        await FocusErrorModalOkAsync();
                        return;
                    }
                }

                if (msmContainer.IsSoc == true && permission?.GateOutForbidFlg.GetValueOrDefault() == 1)
                {
                    _errorMessages.Add("入力されたコンテナ番号 [" + _inputContainerNo + "] はSOCです。" +
                        "搬出許可されていません。港運会社へ連絡してください。");

                    _showsErrorMessageModal = true;
                    await FocusErrorModalOkAsync();
                    return;
                }

                _portSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(Convert.ToInt32(_container?.PortScheduleId), _operatorCd);

                await DisplayData(_container, _portSchedule);
                await LoadContainerDataByInFoIdAsync(_selectedContainerList?.FirstOrDefault()?.ContainerInfoId ?? 0);
            }
            catch (DataNotFoundException)
            {
                _errorMessages.Add("該当するコンテナ番号 [" + _inputContainerNo + "] が存在しません。");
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

        private async ValueTask FindVesselDataAsync()
        {
            _portSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(Convert.ToInt32(_container?.PortScheduleId), _operatorCd);
            _vessel = await MsmVesselQueryService.FetchByVesselCdAsync(_portSchedule?.VesselCd);
            _vesselName = !string.IsNullOrWhiteSpace(_vessel?.VesselNmEng) ? _vessel?.VesselNmEng : _vessel?.VesselNmJpn;
        }

        private async ValueTask DisplayData(MstContainer container, MstPortschedule portSchedule)
        {
            _containerLocationsList = await ToscsvYardmapQueryService.FetchYardContainer();
            await FindVesselDataAsync();

            if (_container.ImpOrExp == 1)
            {
                await DisplayBlDataAsync();
                await FindBlContainerDataList(_bl?.BlId, portSchedule);
            }
            else if (_container.ImpOrExp == 2)
            {
                await DisplayBookingDataAsync();
                await FindBookingContainerDataListAsync(portSchedule);
            }
            else
            {
                _exportTextColor = DefaultColor.TextColor;
                _importTextColor = DefaultColor.TextColor;
                _portSchedule = new MstPortschedule();
                await DisplayContainerDataAsync();
                await FindEmptyVanContainerDataListAsync();
            }

            _berthCd = FindBerthCd.GetBerthCdByContainerType(container?.ContainerType, portSchedule);
            _gateUserCd = _operatorCd != "NA" ? _berthCd : FindBerthCd.GetGateUserCd(_userName);
        }

        private async ValueTask DisplayBlDataAsync()
        {
            _bl = _container.Bls.FirstOrDefault(bl => bl.DeleteFlg == 0) ?? new();
            _blAndBookingForGridView = new BlAndBookingForGridView(_bl);
            _importTextColor = DefaultColor.TextColor;
        }

        private async ValueTask DisplayBookingDataAsync()
        {
            _booking = await MstBookingQueryService.FetchByBookingIdAndOperatorCdAsync(_container.BookingId ?? 0, _operatorCd) ?? new MstBooking();
            _blAndBookingForGridView = new BlAndBookingForGridView(_booking);
            _exportTextColor = DefaultColor.TextColor;
        }

        private async ValueTask DisplayContainerDataAsync()
        {
            _blAndBookingForGridView = new BlAndBookingForGridView(_container);
        }

        private async ValueTask FindBlContainerDataList(int? blId, MstPortschedule portSchedule)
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

                if (_containerDataForGridViewsList.Any())
                {
                    _containerDataForGridViewsList = _containerDataForGridViewsList.OrderBy(c => c.ContainerNo).ToList();

                    if (!string.IsNullOrWhiteSpace(_inputContainerNo))
                        _selectedContainerList = _containerDataForGridViewsList.Where(x => x.ContainerNo == _inputContainerNo).ToHashSet();
                    else
                        _selectedContainerList = _containerDataForGridViewsList.Where(x => x.ContainerNo == _selectedContainerList?.FirstOrDefault()?.ContainerNo).ToHashSet();

                    await InvokeAsync(StateHasChanged);

                    await Task.Run(async () =>
                    {
                        await ScrollPositioner.ScrollToContainerRow(_selectedContainerList?.FirstOrDefault()?.ContainerNo);
                    });
                }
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

            if (_containerDataForGridViewsList.Any())
            {
                _containerDataForGridViewsList = _containerDataForGridViewsList.OrderBy(c => c.ContainerNo).ToList();

                if (!string.IsNullOrWhiteSpace(_inputContainerNo))
                    _selectedContainerList = _containerDataForGridViewsList.Where(x => x.ContainerNo == _inputContainerNo).ToHashSet();
                else
                    _selectedContainerList = _containerDataForGridViewsList.Where(x => x.ContainerNo == _selectedContainerList?.FirstOrDefault()?.ContainerNo).ToHashSet();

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

            _containerDataForGridViewsList.Add(new ContainerDataListItem(_container, _portSchedule, yardLocation, cargoHandling, berthCd));

            _containerDataForGridViewsList = _containerDataForGridViewsList.OrderBy(c => c.ContainerNo).ToList();

            if (!string.IsNullOrWhiteSpace(_inputContainerNo))
                _selectedContainerList = _containerDataForGridViewsList.Where(x => x.ContainerNo == _inputContainerNo).ToHashSet();
            else
                _selectedContainerList = _containerDataForGridViewsList.Where(x => x.ContainerNo == _selectedContainerList?.FirstOrDefault()?.ContainerNo).ToHashSet();

            await InvokeAsync(StateHasChanged);

            await Task.Run(async () =>
            {
                await ScrollPositioner.ScrollToContainerRow(_selectedContainerList?.FirstOrDefault()?.ContainerNo);
            });
        }

        private void ClearDisplayData()
        {
            _errorMessages.Clear();
            _warnMessages.Clear();
            _containerDataForGridViewsList.Clear();
            _selectedContainerList.Clear();
            _portSchedule = new();
            _bl = new();
            _booking = new();
            _blAndBookingForGridView = new();
            _gt003DataForGridView = new();
            _vesselName = "";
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
                {
                    await FocusGrossWeightAsync();
                    _isGrossWeightError = false;
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                _isDisabledOkBtn = false;
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseErrorMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _errorMessages.Clear();
                _warnMessages.Clear();
                _showsErrorMessageModal = false;
                _showsCancelMessageModal = false;

                if (_isPlacardNoError)
                {
                    await FocusPlacardNoAsync();
                    _isPlacardNoError = false;
                }
                else if (_isGrossWeightError)
                {
                    await FocusGrossWeightAsync();
                    _isGrossWeightError = false;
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
            finally
            {
                _isDisabledOkBtn = false;
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask LoadContainerDataByInFoIdAsync(int containerInfoId)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var container = await MstContainerQueryService.FetchByContainerInfoIdOperatorCdAsync(containerInfoId, _operatorCd);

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
            var yardMap = _containerLocationsList.FindByContainerNo(container?.ContainerNo.Trim());
            var yardLocation = FindLocation(container.ContainerSize, yardMap?.Location?.Trim());
            var isContainerDamageExist = await MstContainerDemagesQueryService.HasContainerNoAsync(container.ContainerNo);

            _gt003DataForGridView = new GT003DataForGridView(_permission, _mstInspection, container, msmOperator, yardLocation, isContainerDamageExist);

            if (!string.IsNullOrWhiteSpace(_gt003DataForGridView.PlacardNo))
                _isDisabledOkBtn = false;

            if (!string.IsNullOrWhiteSpace(_gt003DataForGridView.ContainerSize) && !string.IsNullOrWhiteSpace(_gt003DataForGridView.ContainerType) &&
                !string.IsNullOrWhiteSpace(_gt003DataForGridView.ContainerHeight))
                _isDisabledFixBtn = false;

            if (_gt003DataForGridView.ContainerSize == "40")
                _containerNoBackgroundColor = DefaultColor.ContainerSize40BackColor;

            else if (_gt003DataForGridView.ContainerSize == "20")
                _containerNoBackgroundColor = DefaultColor.ContainerSize20BackColor;

            else _containerNoBackgroundColor = DefaultColor.DisabledColor;

            _isDisabledOkBtn = false;
            _isDisabledPlacardNo = false;
            _isDamageConfirmBtn = false;
            _inputPlacardNoBackColor = DefaultColor.BackColor;
            _inputGrossWeightBackColor = DefaultColor.BackColor;

            if (string.IsNullOrWhiteSpace(_gt003DataForGridView.YardLocation))
            {
                _isDisabledOkBtn = true;
                var errMsg = string.Format("他社の取り扱いコンテナです。アクセスできません。");
                _errorMessages.Add(errMsg);
                _showsErrorMessageModal = true;
                _isYardLocationError = true;
                _isDisabledPlacardNo = true;
                _inputPlacardNoBackColor = DefaultColor.DisabledColor;
                await FocusErrorModalOkAsync();
            }

            DisplayDateTextColor();

            _inputContainerNo = "";

            if (!_isYardLocationError)
                await FocusPlacardNoAsync();
        }

        private async Task ContainerList_RowClickAsync(DataGridRowClickEventArgs<ContainerDataListItem> container)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _selectedContainerList.Clear();

                _selectedContainerList.Add(container.Item);

                await LoadContainerDataByInFoIdAsync(_selectedContainerList?.FirstOrDefault()?.ContainerInfoId ?? 0);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void DisplayDateTextColor()
        {
            if (!string.IsNullOrWhiteSpace(_gt003DataForGridView?.IcoltPeriodFrom))
                _periodStartTextColor = DefaultColor.TextColor;

            if (!string.IsNullOrWhiteSpace(_gt003DataForGridView?.IcoltPeriodTo))
                _periodEndTextColor = DefaultColor.TextColor;

            if (!string.IsNullOrWhiteSpace(_gt003DataForGridView?.FreeTimeDemurrageTo))
                _deadLineTextColor = DefaultColor.TextColor;
        }

        private string GetSelectedBlContainerRowStyle(ContainerDataListItem containerData, int rowIndex)
        {
            return _selectedContainerList.Contains(containerData) ? ListStyle.Row.Selected : "";
        }

        private string CurrentSelectedContainerCountLabel
           => $"{_selectedContainerList.Count}/{_containerDataForGridViewsList.Count}";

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

        private async Task<bool> ValidateForSaveAsync()
        {
            _isDisabledOkBtn = true;
            _errorMessages.Clear();
            _warnMessages.Clear();
            _inputPlacardNoBackColor = DefaultColor.BackColor;
            _inputGrossWeightBackColor = DefaultColor.BackColor;

            if (string.IsNullOrWhiteSpace(_gt003DataForGridView.PlacardNo))
            {
                _inputPlacardNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add(ErrorMessage._placardNoInputRequired);
                _showsErrorMessageModal = true;
                await FocusErrorModalOkAsync();
                _isPlacardNoError = true;
                return false;
            }

            if (!_gt003DataForGridView.PlacardNo.IsUpperCaseAndNumber())
            {
                _inputPlacardNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「プラカード番号」は半角英数字(大文字)で入力してください。");
                _showsErrorMessageModal = true;
                await FocusErrorModalOkAsync();
                _isPlacardNoError = true;
                return false;
            }

            if (_gt003DataForGridView.GrossWeight is null)
            {
                _warnMessages.Add("G/Wが入力されていませんがよろしいですか？");
                _showsWarningMessageModal = true;
                _isGrossWeightError = true;
                await FocusOkButtonForWarningModalAsync();
                return false;
            }
            else if (!_gt003DataForGridView.GrossWeight.MatchesGrossWeightFormat())
            {
                _inputGrossWeightBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「G/W」は0以上99999.999以下の整数(半角)で入力してください。");
                _showsErrorMessageModal = true;
                _isGrossWeightError = true;
                await FocusErrorModalOkAsync();
                return false;
            }

            return true;
        }

        private async ValueTask SaveGateDataAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                var mstContainer = _gt003DataForGridView.ConvertToMstContainerForGate(_userName);
                var mstPermission = _gt003DataForGridView.ConvertToMstPermission(_userName, _permission);
                var gateOutAccE = _gt003DataForGridView.ConvertGateOutAccE(_userName);
                gateOutAccE.RankCd = mstContainer?.RankCd ?? "";
                gateOutAccE.PickupType = !string.IsNullOrWhiteSpace(gateOutAccE.RankCd) ? "0" : "1";

                if (_bl != null && _bl.BlId > 0)
                {
                    gateOutAccE.VesselownerId = _bl?.ShippingCd ?? "";
                }
                else if (_booking != null && _booking.BookingId > 0)
                {
                    gateOutAccE.VesselownerId = _booking?.ShippingCd ?? "";
                }
                else
                    gateOutAccE.VesselownerId = _container?.ShippingCd ?? "";

                var gateOutAcc = _gt003DataForGridView.ConvertGateOutAcc(_userName);
                gateOutAcc.BerthId = _gateUserCd;
                gateOutAcc.GateLaneNo = _gateUserCd;

                var permissionList = new List<MstPermission>();
                permissionList.Add(mstPermission);

                var errorMessage = await CstostGateOutAccETransactionService.CstostGateOutAccETransactionAsync(mstContainer, permissionList, gateOutAccE, gateOutAcc, ValidationMessage);

                if (string.IsNullOrWhiteSpace(errorMessage))
                {
                    _showsWarningMessageModal = false;
                    _showsSavedMessageModal = true;
                    await FocusSuccessMsgOkAsync();
                }
                else
                {
                    _errorMessages.Add(errorMessage);
                    _showsErrorMessageModal = true;
                    _showsWarningMessageModal = false;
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

                var container = await MsmContainerQueryService.FetchByContainerNoAsync(_gt003DataForGridView.ContainerNo);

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

                var container = _gt003DataForGridView.ConvertToMstContainer(_containerItem, _userName);
                await MstContainerCommandService.ContainerSaveForGateAsync(container);

                var mstCcontainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(container.ContainerInfoId);
                await DisplayContainerData(mstCcontainer);

                if (_bl != null && _bl.BlId > 0)
                    await FindBlContainerDataList(_bl?.BlId, _portSchedule);

                else if (_booking != null && _booking.BookingId > 0)
                    await FindBookingContainerDataListAsync(_portSchedule);

                else
                    await FindEmptyVanContainerDataListAsync();

                _showsContainerUpdateModal = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask AcceptWarningButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (_isSearchProcess) return;
                _isSearchProcess = true;
                _isDisabledYesBtn = true;
                ShowLoadingIcon();

                _isPlacardNoError = false;
                _isGrossWeightError = false;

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
                _isDisabledYesBtn = false;
                _isSearchProcess = false;
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                CloseSavedMessageModal();
                _inputContainerNo = "";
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
                _warnMessages.Clear();
                _inputPlacardNoBackColor = DefaultColor.BackColor;
                _inputGrossWeightBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(_gt003DataForGridView.PlacardNo))
                {
                    _inputPlacardNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._placardNoInputRequired);
                    _showsErrorMessageModal = true;
                    await FocusErrorModalOkAsync();
                    _isPlacardNoError = true;
                    return;
                }

                _gt003DataForGridView.PlacardNo = _gt003DataForGridView.PlacardNo.ToUpper();

                if (!_gt003DataForGridView.PlacardNo.IsUpperCaseAndNumber())
                {
                    _inputPlacardNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「プラカード番号」は半角英数字(大文字)で入力してください。");
                    _showsErrorMessageModal = true;
                    await FocusErrorModalOkAsync();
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

        private async Task PlacardNo_OnChangeAsync(ChangeEventArgs e)
        {
            _isDisabledOkBtn = true;
            if (string.IsNullOrWhiteSpace(e.Value.ToString())) return;
            _gt003DataForGridView.PlacardNo = e.Value.ToString().ToUpper();
            _isDisabledOkBtn = false;
            await InvokeAsync(StateHasChanged);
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
                _errorMessages.Clear();
                _warnMessages.Clear();

                var permissionList = await MstPermissionQueryService.FetchByContainersInfoIdAsync(_container.ContainerInfoId);
                var gateOutAccC = _gt003DataForGridView.ConvertGateOutAccC(_userName);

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

                await FocusErrorModalOkAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private async Task FocusContainerNoAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusContainerNo.FocusAsync();
        }

        private async Task FocusErrorModalOkAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusErrorModalOkButton.FocusAsync();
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

        private async Task FocusSuccessMsgOkAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusSuccessModalOkButton.FocusAsync();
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

        private async Task FocusCancelNoBtnAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            _focusCancelModalButtonGroup = new() { _focusCancelModalYesButton, _focusCancelModalNoButton };
            await _focusCancelModalNoButton.FocusAsync();
        }

        private async Task CloseContainerDamageUpdateModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsContainerDmgModal = false;

                var isContainerDamageExist = await MstContainerDemagesQueryService.HasContainerNoAsync(_gt003DataForGridView.ContainerNo);
                _gt003DataForGridView.ContainerDamageFlg = isContainerDamageExist;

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

        private async Task PlacardNo_OnInputAsync(ChangeEventArgs e)
        {
            _isDisabledOkBtn = true;

            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _gt003DataForGridView.PlacardNo = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            _isDisabledOkBtn = false;
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;
    }
}
