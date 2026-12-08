using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.Exceptions;

namespace MS_WEB.Pages.MS030
{
    public partial class MS030 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS030;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstInspectionQueryService MstInspectionQueryService { get; set; } = null!;
        [Inject]
        public IMstForwardingQueryService MstForwardingQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmImdgUnQueryService MsmImdgUnQueryService { get; set; } = null!;
        [Inject]
        public ICtstWorkResultQueryService CtstWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IToscsvYardmapQueryService ToscsvYardmapQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IContainerInfoAttributesTransactionService ContainerInfoAttributesTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<MS030> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public bool IsBlScreen { get; set; } = false;
        [Parameter]
        public bool IsBookingScreen { get; set; } = false;
        [Parameter]
        public int RequestContainerInfoId { get; set; } = 0;
        public string RequestContainerNo { get; set; }
        [Parameter]
        public EventCallback<int> OnSaved { get; set; }

        private List<MsmCommon> _msmCommonContainerSizeList = new();
        private List<MsmCommon> _msmCommonContainerTypeList = new();
        private List<MsmCommon> _msmCommonContainerHeightList = new();
        private List<MsmCommon> _msmCommonInventoryStatusList = new();
        private List<MsmCommon> _msmCommonRankCdList = new();
        private List<MsmCommon> _msmCommonVentilatorOpeningDivList = new();
        private List<MsmImdgUn> _msmImdgList = new();
        private List<MsmImdgUn> _msmUnList = new();
        private List<string> _errorMessageList = new();

        private MstContainer _mstContainer = new();
        private MsmContainer _msmContainer = new();
        private MstPermission _mstPermission = new();
        private MstBl _mstBl = new();
        private MstBooking _mstBooking = new();
        private MstPortschedule _mstPortSchedule = new();
        private MstInspection _mstInspection = new();
        private MstForwarding _mstForwarding = new();
        private MsmVessel _msmVessel = new();
        private MsmShippingLine _msmShippingLine = new();
        private ContainerInfo _editedContainer = new();
        private User _user = new();

        private string _userName = "";
        private string _inventoryStatusType;
        private string _operatorCd;
        private string? _pickupPlaceCd = "";
        private string _containerNoBackColor = DefaultColor.BackColor;
        private string _ptiDateTextColor = DefaultColor.DateEmptyTextColor;
        private bool _isSearchProcess = false;
        private bool _isSearchBtnDisabled = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _hidesContainerMenuButton = true;
        private bool _ShowsContainerHistoryUpdateModal = false;
        private bool _showsContainerBasicInfoModal = false;
        private bool _showsLoadingIcon = false;
        private bool _showsContainerDamageUpdateModal = false;

        private bool IsAsDry
        {
            get { return _mstContainer.AsDryFlg == 1; }
            set { _mstContainer.AsDryFlg = value ? 1 : 0; }
        }

        private class FreightFormEnum
        {
            public static FreightForm None => new() { Code = "None", DisplayName = "指定なし" };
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
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadCurrentMasterDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
        }

        private async ValueTask SetUserInfomationAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SetUserInfomationAsync));
            try
            {
                _userName = await authenticationStateTask.GetUserNameAsync();
                _user = await UsersQueryService.FetchByUserName(_userName);
                _operatorCd = _user.OperatorCode.Value;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SetUserInfomationAsync));
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            _msmCommonInventoryStatusList = await MsmCommonQueryService.FetchInventoryStatusAsync();
            _msmCommonRankCdList = await MsmCommonQueryService.FetchRankCdAsync();
            _msmCommonVentilatorOpeningDivList = await MsmCommonQueryService.FetchVentilatorOpeningDivAsync();
            _msmImdgList = await MsmImdgUnQueryService.FetchImdgAsync();
            _msmUnList = await MsmImdgUnQueryService.FetchUnAsync();
            _msmCommonContainerSizeList = await MsmCommonQueryService.FetchContainerSizesAsync();
            _msmCommonContainerTypeList = await MsmCommonQueryService.FetchContainerTypesAsync();
            _msmCommonContainerHeightList = await MsmCommonQueryService.FetchContainerHeightAsync();

            if (RequestContainerInfoId > 0)
            {
                await SearchMstContainerAsync();
                await LoadContainerInformationAsync();
            }
        }

        public async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (_isSearchProcess) return;
                _isSearchProcess = true;
                _isSearchBtnDisabled = true;
                ShowLoadingIcon();
                ValidateContainerNo();
                await SearchMstContainerAsync();
                await LoadContainerInformationAsync();
            }
            catch (DataNotFoundException ex)
            {
                _errorMessageList.Add(ErrorMessage._searchContainerNotFound);
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add(ErrorMessage._unexpectedException);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchProcess = false;
                _isSearchBtnDisabled = false;
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private async ValueTask SearchMstContainerAsync()
        {
            _mstContainer = new();

            if (!string.IsNullOrWhiteSpace(RequestContainerNo))
            {
                if (IsBlScreen)
                    _mstContainer = await MstContainerQueryService.FetctBlContainerByContainerNoAndOperatorCdAndImpOrExpAsync(RequestContainerNo, _operatorCd);
                else if (IsBookingScreen)
                    _mstContainer = await MstContainerQueryService.FetctBookingContainerByContainerNoAndOperatorCdAndImpOrExpAsync(RequestContainerNo, _operatorCd);
                else
                    _mstContainer = await MstContainerQueryService.FetctContainerByContainerNoAndOperatorCdAsync(RequestContainerNo, _operatorCd);
            }
            else if (RequestContainerInfoId > 0)
            {
                _mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(RequestContainerInfoId);
                RequestContainerNo = _mstContainer.ContainerNo ?? "";
            }

            if (_mstContainer is null)
            {
                _mstContainer = new();
                throw new DataNotFoundException();
            }

            RequestContainerInfoId = _mstContainer.ContainerInfoId;
        }

        public async ValueTask LoadContainerInformationAsync()
        {
            _editedContainer = new ContainerInfo();
            ShowInventoryStatusType();

            if (_mstContainer.SetReeferUnit != null && _mstContainer.SetReeferUnit == 1)
                _editedContainer.RadioSetReeferUnit = 2;
            else
                _editedContainer.RadioSetReeferUnit = 1;

            if (_mstContainer.CurrentReeferUnit != null && _mstContainer.CurrentReeferUnit == 1)
                _editedContainer.RadioCurReeferUnit = 2;
            else
                _editedContainer.RadioCurReeferUnit = 1;

            if (_mstContainer.FreightformCd == "E")
                _editedContainer.FreightformCd = "E";
            else if (_mstContainer.FreightformCd == "F")
                _editedContainer.FreightformCd = "F";

            if (_mstContainer.ImpOrExp != 1)
                _pickupPlaceCd = _mstContainer.PickupPlaceCd;

            if (_mstContainer.PtiDate != null)
                _ptiDateTextColor = DefaultColor.TextColor;

            _mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(_mstContainer.ContainerInfoId);
            _mstInspection = await MstInspectionQueryService.FetchByContainerInfoIdAsync(_mstContainer.ContainerInfoId);
            _msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(_mstContainer.ContainerNo);
            _msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(_mstContainer.VesselCd);
            _msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(_mstContainer.ShippingCd);

            _mstBl = _mstContainer.Bls.FirstOrDefault() ?? new();

            if (_mstContainer.BookingId != null)
                _mstBooking = await MstBookingQueryService.FetchByBookingIdAsync(Convert.ToInt32(_mstContainer.BookingId));

            if (_mstContainer.PortScheduleId != null)
                _mstPortSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(Convert.ToInt32(_mstContainer.PortScheduleId));

            if (_mstContainer.ForwardingId != null)
                _mstForwarding = await MstForwardingQueryService.FetchByForwardingIdAsync(Convert.ToInt32(_mstContainer.ForwardingId));

            if (_msmContainer == null)
                _msmContainer = new MsmContainer();

            if (_mstPortSchedule == null)
                _mstPortSchedule = new MstPortschedule();

            if (_msmVessel == null)
                _msmVessel = new MsmVessel();

            if (_msmShippingLine == null)
                _msmShippingLine = new MsmShippingLine();

            await CreateDisplayDataAsync();
            _hidesContainerMenuButton = false;
        }

        private async ValueTask CreateDisplayDataAsync()
        {
            _editedContainer.MarukanFlg = _msmContainer?.MarukanFlg?.CompareTo(1) == 0 ? 1 : 0;
            _editedContainer.InspectionFlg = _mstInspection == null ? 0 : 1;
            _editedContainer.IcPermitFlg = _mstPermission?.IcoltDiv?.CompareTo(0) == 0 ? _mstPermission?.IcoltPermitFlg?.CompareTo(1) == 0 ? 1 : 0 : 0;
            _editedContainer.OltPermitFlg = _mstPermission?.IcoltDiv?.CompareTo(1) == 0 ? _mstPermission?.IcoltPermitFlg?.CompareTo(1) == 0 ? 1 : 0 : 0;
            _editedContainer.IcoltDiv = _mstPermission?.IcoltDiv?.CompareTo(2) == 0 ? 1 : 0;
            _editedContainer.DoPermitFlg = _mstPermission?.DoPermitFlg?.CompareTo(1) == 0 ? 1 : 0;
            _editedContainer.ForwardingNo = _mstForwarding == null ? null : _mstForwarding.ForwardingNo;

            _editedContainer.EtaDateStr = _mstPortSchedule?.Eta == null ? null : $"{_mstPortSchedule.Eta:yyyy/MM/dd}";
            _editedContainer.EtbDateStr = _mstPortSchedule?.Etb == null ? null : $"{_mstPortSchedule.Etb:yyyy/MM/dd}";
            _editedContainer.EtdDateStr = _mstPortSchedule?.Etd == null ? null : $"{_mstPortSchedule.Etd:yyyy/MM/dd}";
            _editedContainer.FreetimeToDateStr = _mstPermission?.FreetimeTo == null ? null : $"{_mstPermission.FreetimeTo:yyyy/MM/dd}";

            if (_mstContainer.ImpOrExp == 1)
                _editedContainer.ApplicationDateStr = _mstPermission?.DsListDate == null ? null : $"{_mstPermission?.DsListDate:yyyy/MM/dd}";
            else if (_mstContainer.ImpOrExp == 2)
                _editedContainer.ApplicationDateStr = _mstPermission?.LdListDate == null ? null : $"{_mstPermission?.LdListDate:yyyy/MM/dd}";

            var ctstWorkResultList = await CtstWorkResultQueryService.FetchByContainerNoContainerSizeAndContainerTypeAsync(_mstContainer);
            var containerLocation = await ToscsvYardmapQueryService.FindYardContainer(_mstContainer.ContainerNo.Trim());
            _editedContainer.YardLocation = ReviseLocationTo(containerLocation?.Location.Trim(), _mstContainer.ContainerSize);

            //WorkEndDt で降順ソートし、直近作業を取得
            var result = ctstWorkResultList.OrderByDescending(x => x.VehicleWorkEndToDt).FirstOrDefault();

            result = ctstWorkResultList.Find(x => x.OperationkindCd == "IO");
            _editedContainer.FullGateOutDate = result != null ? $"{result?.VehicleWorkEndToDt:yyyy/MM/dd}" : null;

            result = ctstWorkResultList.Find(x => x.OperationkindCd == "VI");
            _editedContainer.EmptyGateInDate = result != null ? $"{result?.VehicleWorkEndToDt:yyyy/MM/dd}" : null;

            result = ctstWorkResultList.Find(x => x.OperationkindCd == "VO");
            _editedContainer.EmptyGateOutDate = result != null ? $"{result?.VehicleWorkEndToDt:yyyy/MM/dd}" : null;

            result = ctstWorkResultList.Find(x => x.OperationkindCd == "EI");
            _editedContainer.FullGateInDate = result != null ? $"{result?.VehicleWorkEndToDt:yyyy/MM/dd}" : null;
        }

        private string ReviseLocationTo(string locationTo, string containerSize)
        {
            var yardLocation = string.Empty;

            if (string.IsNullOrWhiteSpace(locationTo))
                return yardLocation;

            if (containerSize.StartsWith("4"))
            {
                yardLocation = locationTo.Substring(0, 2) + " " + locationTo.Substring(2, 2) + "-" + locationTo.Substring(4, 2) + "/"
                    + (Convert.ToInt32(locationTo.Substring(4, 2)) + 1).ToString("00") + "-" + locationTo.Substring(6);
            }
            else if (containerSize.StartsWith("2"))
            {
                yardLocation = locationTo.Substring(0, 2) + " " + locationTo.Substring(2, 2) + "-" + locationTo.Substring(4, 2) + "/\u00A0\u00A0"
                    + "-" + locationTo.Substring(6);
            }

            return yardLocation;
        }

        private void ShowInventoryStatusType()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowInventoryStatusType));
            try
            {
                if (_mstContainer.ImpOrExp == 1)
                    _inventoryStatusType = "輸入";
                else if (_mstContainer.ImpOrExp == 2)
                    _inventoryStatusType = "輸出";
                else
                    _inventoryStatusType = "VAN";
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowInventoryStatusType));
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
                        _mstContainer.DangerImdg1 = e.Value.ToString();
                        break;

                    case "IMDG2":
                        _mstContainer.DangerImdg2 = e.Value.ToString();
                        break;

                    case "IMDG3":
                        _mstContainer.DangerImdg3 = e.Value.ToString();
                        break;

                    case "IMDG4":
                        _mstContainer.DangerImdg4 = e.Value.ToString();
                        break;

                    case "IMDG5":
                        _mstContainer.DangerImdg5 = e.Value.ToString();
                        break;

                    case "IMDG6":
                        _mstContainer.DangerImdg6 = e.Value.ToString();
                        break;

                    case "IMDG7":
                        _mstContainer.DangerImdg7 = e.Value.ToString();
                        break;

                    case "IMDG8":
                        _mstContainer.DangerImdg8 = e.Value.ToString();
                        break;

                    case "IMDG9":
                        _mstContainer.DangerImdg9 = e.Value.ToString();
                        break;

                    case "IMDG10":
                        _mstContainer.DangerImdg10 = e.Value.ToString();
                        break;

                    case "UN1":
                        _mstContainer.DangerUn1 = e.Value.ToString();
                        break;

                    case "UN2":
                        _mstContainer.DangerUn2 = e.Value.ToString();
                        break;

                    case "UN3":
                        _mstContainer.DangerUn3 = e.Value.ToString();
                        break;

                    case "UN4":
                        _mstContainer.DangerUn4 = e.Value.ToString();
                        break;

                    case "UN5":
                        _mstContainer.DangerUn5 = e.Value.ToString();
                        break;

                    case "UN6":
                        _mstContainer.DangerUn6 = e.Value.ToString();
                        break;

                    case "UN7":
                        _mstContainer.DangerUn7 = e.Value.ToString();
                        break;

                    case "UN8":
                        _mstContainer.DangerUn8 = e.Value.ToString();
                        break;

                    case "UN9":
                        _mstContainer.DangerUn9 = e.Value.ToString();
                        break;

                    case "UN10":
                        _mstContainer.DangerUn10 = e.Value.ToString();
                        break;
                }
                _mstContainer.DangerFlg = string.IsNullOrWhiteSpace(_mstContainer.DangerImdg1 + _mstContainer.DangerImdg2
                    + _mstContainer.DangerImdg3 + _mstContainer.DangerImdg4 + _mstContainer.DangerImdg5 + _mstContainer.DangerImdg6 + _mstContainer.DangerImdg7
                    + _mstContainer.DangerImdg8 + _mstContainer.DangerImdg9 + _mstContainer.DangerImdg10 + _mstContainer.DangerUn1
                    + _mstContainer.DangerUn2 + _mstContainer.DangerUn3 + _mstContainer.DangerUn4 + _mstContainer.DangerUn5 + _mstContainer.DangerUn6
                    + _mstContainer.DangerUn7 + _mstContainer.DangerUn8 + _mstContainer.DangerUn9 + _mstContainer.DangerUn10) ? 0 : 1;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectBoxImdg_Un_Onchange));
        }

        public async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                await ValidateAsync();

                if (_errorMessageList.Any())
                    return;

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveButton_OnClickAsync));
        }

        public async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _mstContainer.LastUpdatedByCd = _userName;

                if (_mstContainer.VentOpenRate >= 0)
                    _mstContainer.VentilatorOpeningDiv = 0;
                else if (!string.IsNullOrWhiteSpace(_mstContainer.AmountOfVentilation))
                    _mstContainer.VentilatorOpeningDiv = 1;
                else
                    _mstContainer.VentilatorOpeningDiv = null;

                if (!string.IsNullOrWhiteSpace(_mstContainer.SetReeferTemp) && _mstContainer.SetReeferUnit == null)
                    _mstContainer.SetReeferUnit = 0;

                if (!string.IsNullOrWhiteSpace(_mstContainer.CurrentReeferTemp) && _mstContainer.CurrentReeferUnit == null)
                    _mstContainer.CurrentReeferUnit = 0;

                var msmContainer = new MsmContainer
                {
                    ContainerNo = _mstContainer.ContainerNo,
                    ContainerSizeCd = _mstContainer.ContainerSize,
                    ContainerTypeCd = _mstContainer.ContainerType,
                    ContainerHeightCd = _mstContainer?.ContainerHeight,
                };

                await ContainerInfoAttributesTransactionService.SaveContainerInfoAttributesAsync(_mstContainer, msmContainer);

                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                _showsSavedMessageModal = false;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        public async Task NoButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NoButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NoButton_OnClickAsync));
        }

        public async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                _errorMessageList.Clear();
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        public async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseSavedMessageModalButton_OnClickAsync));
            try
            {
                _errorMessageList.Clear();
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;

                await OnSaved!.InvokeAsync(RequestContainerInfoId);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseSavedMessageModalButton_OnClickAsync));
        }

        public async Task CheckSetReeFerUnit_OnChange(int setReeferUnit)
        {
            Logger.WriteMethodStarted(_userName, nameof(CheckSetReeFerUnit_OnChange));
            try
            {
                if (setReeferUnit == 1)
                    _mstContainer.SetReeferUnit = 0;
                else
                    _mstContainer.SetReeferUnit = 1;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CheckSetReeFerUnit_OnChange));
        }

        public async Task CheckCurrentReeFerUnit_OnChange(int currentReeferUnit)
        {
            Logger.WriteMethodStarted(_userName, nameof(CheckCurrentReeFerUnit_OnChange));
            try
            {
                if (currentReeferUnit == 1)
                    _mstContainer.CurrentReeferUnit = 0;
                else
                    _mstContainer.CurrentReeferUnit = 1;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CheckCurrentReeFerUnit_OnChange));
        }

        public async Task CheckChartFlg_OnChange(int chartFlg)
        {
            Logger.WriteMethodStarted(_userName, nameof(CheckChartFlg_OnChange));
            try
            {
                if (chartFlg == 1)
                    _mstContainer.ChartFlg = 0;
                else
                    _mstContainer.ChartFlg = 1;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CheckChartFlg_OnChange));
        }

        public async Task CheckManagementFlg_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(CheckManagementFlg_OnChange));
            try
            {
                if ((bool)e.Value)
                    _mstContainer.ManagementFlg = 1;
                else
                    _mstContainer.ManagementFlg = 0;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CheckManagementFlg_OnChange));
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (_mstContainer.ContainerInfoId == 0)
                {
                    _editedContainer.ContainerNoBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「コンテナNo.」が選択されていません。");
                }

                if (!_mstContainer.GrossWeight.MatchesGrossWeightFormat())
                {
                    _editedContainer.GrossWeightBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「G/W」は0以上99999.999以下の整数(半角)で入力してください。");
                }

                if (!HasErrorInSealValidation())
                    _errorMessageList.Add("「SEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");

                if (!HasErrorInResealValidation())
                    _errorMessageList.Add("「RESEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");

                if (!_mstContainer.SetReeferTemp.MatchesReeferTempFormat())
                {
                    _editedContainer.SetReeferTempBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「設定温度」は-99.9以上99.9以下の数値(半角、小数点以下第1位まで)で入力してください。");
                }

                if (!_mstContainer.CurrentReeferTemp.MatchesCurrentReeferTempFormat())
                {
                    _editedContainer.CurrentReeferTempBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「現在温度」は-99.9以上99.9以下の数値(半角、小数点以下第1位まで)で入力してください。");
                }

                if (!_mstContainer.VentOpenRate.MatchesVentOpenRateFormat())
                {
                    _editedContainer.VentOpenRateBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「開度」は0以上100以下の整数(半角)で入力してください。");
                }

                if (!_mstContainer.AmountOfVentilation.MatchesAmountOfVentilationFormat())
                {
                    _editedContainer.AmountOfVentilationBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「換気量」は0以上9999以下の整数(半角)で入力してください。");
                }

                if (!_mstContainer.OverTop.MatchesOverTopFormat())
                {
                    _editedContainer.OverTopBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/H」は0以上9999以下の整数(半角)で入力してください。");
                }

                if (!_mstContainer.OverWideLeft.MatchesOverWideLeftFormat())
                {
                    _editedContainer.OverWideLeftBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/W左」は0以上9999以下の整数(半角)で入力してください。");
                }

                if (!_mstContainer.OverWideRight.MatchesOverWideRightFormat())
                {
                    _editedContainer.OverWideRightBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/W右」は0以上9999以下の整数(半角)で入力してください。");
                }

                if (!_mstContainer.OverLengthFront.MatchesOverLengthFrontFormat())
                {
                    _editedContainer.OverLengthFrontBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/L前」は0以上9999以下の整数(半角)で入力してください。");
                }

                if (!_mstContainer.OverLengthAfter.MatchesOverLengthAfterFormat())
                {
                    _editedContainer.OverLengthAfterBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/L後」は0以上9999以下の整数(半角)で入力してください。");
                }

                if (_mstContainer.VentOpenRate.HasValue && !string.IsNullOrWhiteSpace(_mstContainer.AmountOfVentilation))
                {
                    _editedContainer.VentOpenRateBackgroundColor = DefaultColor.ErrorColor;
                    _editedContainer.AmountOfVentilationBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「開度」と「換気量」はどちらか一方のみを入力してください。");
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateAsync));
        }

        private void ResetInputErrors()
        {
            _editedContainer.ContainerNoBackgroundColor = DefaultColor.BackColor;
            _editedContainer.GrossWeightBackgroundColor = DefaultColor.BackColor;
            _editedContainer.Seal1BackgroundColor = DefaultColor.BackColor;
            _editedContainer.Seal2BackgroundColor = DefaultColor.BackColor;
            _editedContainer.Seal3BackgroundColor = DefaultColor.BackColor;
            _editedContainer.Reseal1BackgroundColor = DefaultColor.BackColor;
            _editedContainer.Reseal2BackgroundColor = DefaultColor.BackColor;
            _editedContainer.Reseal3BackgroundColor = DefaultColor.BackColor;
            _editedContainer.SetReeferTempBackgroundColor = DefaultColor.BackColor;
            _editedContainer.CurrentReeferTempBackgroundColor = DefaultColor.BackColor;
            _editedContainer.AmountOfVentilationBackgroundColor = DefaultColor.BackColor;
            _editedContainer.OverTopBackgroundColor = DefaultColor.BackColor;
            _editedContainer.OverWideLeftBackgroundColor = DefaultColor.BackColor;
            _editedContainer.OverWideRightBackgroundColor = DefaultColor.BackColor;
            _editedContainer.OverLengthFrontBackgroundColor = DefaultColor.BackColor;
            _editedContainer.OverLengthAfterBackgroundColor = DefaultColor.BackColor;
            _editedContainer.VentOpenRateBackgroundColor = DefaultColor.BackColor;
            _editedContainer.AmountOfVentilationBackgroundColor = DefaultColor.BackColor;
        }

        private bool HasErrorInSealValidation()
        {
            Logger.WriteMethodStarted(_userName, nameof(HasErrorInSealValidation));
            bool result = true;
            try
            {
                if (!_mstContainer.Seal1.MatchesSealFormat())
                {
                    _editedContainer.Seal1BackgroundColor = DefaultColor.ErrorColor;
                    result = false;
                }

                if (!_mstContainer.Seal2.MatchesSealFormat())
                {
                    _editedContainer.Seal2BackgroundColor = DefaultColor.ErrorColor;
                    result = false;
                }

                if (!_mstContainer.Seal3.MatchesSealFormat())
                {
                    _editedContainer.Seal3BackgroundColor = DefaultColor.ErrorColor;
                    result = false;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(HasErrorInSealValidation));
            return result;
        }

        private bool HasErrorInResealValidation()
        {
            Logger.WriteMethodStarted(_userName, nameof(HasErrorInResealValidation));
            bool result = true;
            try
            {
                if (!_mstContainer.Reseal1.MatchesResealFormat())
                {
                    _editedContainer.Reseal1BackgroundColor = DefaultColor.ErrorColor;
                    result = false;
                }

                if (!_mstContainer.Reseal2.MatchesResealFormat())
                {
                    _editedContainer.Reseal2BackgroundColor = DefaultColor.ErrorColor;
                    result = false;
                }

                if (!_mstContainer.Reseal3.MatchesResealFormat())
                {
                    _editedContainer.Reseal3BackgroundColor = DefaultColor.ErrorColor;
                    result = false;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(HasErrorInResealValidation));
            return result;
        }

        private bool IsCheckBoxChecked(int? checkedValue)
        {
            Logger.WriteMethodStarted(_userName, nameof(IsCheckBoxChecked));
            bool result = true;
            try
            {
                result = checkedValue == 1;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(IsCheckBoxChecked));
            return result;
        }

        public async Task NavigateContainerInfoHistoryScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateContainerInfoHistoryScreen_OnClickAsync));
            try
            {
                _ShowsContainerHistoryUpdateModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NavigateContainerInfoHistoryScreen_OnClickAsync));
        }

        public async Task NavigateContainerBasicInfoScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateContainerBasicInfoScreen_OnClickAsync));
            try
            {
                _showsContainerBasicInfoModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NavigateContainerBasicInfoScreen_OnClickAsync));
        }

        public async Task NavigateContainerDamageUpdateScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateContainerDamageUpdateScreen_OnClickAsync));
            try
            {
                _showsContainerDamageUpdateModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NavigateContainerDamageUpdateScreen_OnClickAsync));
        }

        private void ValidateContainerNo()
        {
            _containerNoBackColor = DefaultColor.BackColor;

            if (string.IsNullOrWhiteSpace(RequestContainerNo))
            {
                _containerNoBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「コンテナNo.」を入力してください。");
            }
        }

        private async Task PtiDate_OnChangeAsync(ChangeEventArgs e)
        {
            _ptiDateTextColor = DefaultColor.DateEmptyTextColor;
            _mstContainer.PtiDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _mstContainer.PtiDate = Convert.ToDateTime(e.Value);
            _ptiDateTextColor = DefaultColor.TextColor;
        }

        private async Task ContainerNo_OnInputAsync(ChangeEventArgs e)
        {
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                RequestContainerNo = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task SealTextBox_OnChangeAsync(ChangeEventArgs e, string sealVal)
        {
            var inputValue = e.Value?.ToString()?.Trim();

            switch (sealVal)
            {
                case "Seal1":
                    _mstContainer.Seal1 = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : inputValue.ToUpperInvariant();
                    break;

                case "Seal2":
                    _mstContainer.Seal2 = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : inputValue.ToUpperInvariant();
                    break;

                case "Seal3":
                    _mstContainer.Seal3 = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : inputValue.ToUpperInvariant();
                    break;

                case "Seal4":
                    _mstContainer.Seal4 = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : inputValue.ToUpperInvariant();
                    break;

                case "Seal5":
                    _mstContainer.Seal5 = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : inputValue.ToUpperInvariant();
                    break;

                case "Seal6":
                    _mstContainer.Seal6 = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : inputValue.ToUpperInvariant();
                    break;

                case "Reseal1":
                    _mstContainer.Reseal1 = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : inputValue.ToUpperInvariant();
                    break;

                case "Reseal2":
                    _mstContainer.Reseal2 = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : inputValue.ToUpperInvariant();
                    break;

                case "Reseal3":
                    _mstContainer.Reseal3 = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : inputValue.ToUpperInvariant();
                    break;

                case "Reseal4":
                    _mstContainer.Reseal4 = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : inputValue.ToUpperInvariant();
                    break;

                case "Reseal5":
                    _mstContainer.Reseal5 = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : inputValue.ToUpperInvariant();
                    break;

                case "Reseal6":
                    _mstContainer.Reseal6 = string.IsNullOrWhiteSpace(e.Value.ToString()) ? null : inputValue.ToUpperInvariant();
                    break;
            }

            await InvokeAsync(StateHasChanged);
        }

        private async Task TempTextBox_OnChangeAsync(ChangeEventArgs e, string temp)
        {
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                switch (temp)
                {
                    case "SET":
                        _mstContainer.SetReeferTemp = inputValue;
                        break;

                    case "CURRENT":
                        _mstContainer.CurrentReeferTemp = inputValue;
                        break;
                }

                _mstContainer.RefFlg = string.IsNullOrWhiteSpace(_mstContainer.SetReeferTemp + _mstContainer.CurrentReeferTemp) ? 0 : 1;

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }
    }
}
