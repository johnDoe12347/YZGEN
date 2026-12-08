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
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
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
        public IMstContainerCommandService MstContainerCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS030> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int RequestContainerInfoId { get; set; } = 0;
        public string RequestContainerNo { get; set; }
        [Parameter]
        public EventCallback<int> OnSaved { get; set; }

        private List<MsmCommon> _msmCommonRankCdList = new();
        private List<MsmCommon> _msmCommonVentilatorOpeningDivList = new();
        private List<MsmImdgUn> _msmImdgList = new();
        private List<MsmImdgUn> _msmUnList = new();
        private List<string> _errorMessageList = new();

        private MstContainer _mstContainer = new();
        private MsmContainer _msmContainer = new();
        private MstPermission _mstPermission = new();
        private List<YotWorkResult> _yotWorkResults = new();
        private MstBl _mstBl = new();
        private MstBooking _mstBooking = new();
        private MstPortschedule _mstPortSchedule = new();
        private MstInspection _mstInspection = new();
        private MstForwarding _mstForwarding = new();
        private MsmVessel _msmVessel = new();
        private MsmShippingLine _msmShippingLine = new();
        private ContainerInfo _editedContainer = new();
        private ContainerDamage _containerDamage = new();
        private readonly string[] _containerStatusList = new string[] {"D", "S", "U" };
        private User _user = new();

        private string _userName = "";
        private string _inventoryStatusType;
        private string _operatorCd;
        private string _containerNoBackColor = DefaultColor.BackColor;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _hidesContainerMenuButton = true;
        private bool _ShowsContainerHistoryUpdateModal = false;
        private bool _showsContainerBasicInfoModal = false;
        private bool _showsContainerDamageUpdateModal = false;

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
            _msmCommonRankCdList = await MsmCommonQueryService.FetchRankCdAsync();
            _msmCommonVentilatorOpeningDivList = await MsmCommonQueryService.FetchVentilatorOpeningDivAsync();
            _msmImdgList = await MsmImdgUnQueryService.FetchImdgAsync();
            _msmUnList = await MsmImdgUnQueryService.FetchUnAsync();

            if (RequestContainerInfoId > 0)
                await SearchMstContainerAsync();
        }

        public async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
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

            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask SearchMstContainerAsync()
        {
            _mstContainer = new();
            _containerDamage = new();

            if (!string.IsNullOrWhiteSpace(RequestContainerNo))
            {
                _mstContainer = await MstContainerQueryService.FetchByContainerNoAndOperatorCdAsync(RequestContainerNo, _operatorCd);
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

            _containerDamage = new(_mstContainer.RankCd);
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

            _mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(_mstContainer.ContainerInfoId);
            _mstInspection = await MstInspectionQueryService.FetchByContainerInfoIdAsync(_mstContainer.ContainerInfoId);
            _msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(_mstContainer.ContainerNo);
            _msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(_mstContainer.VesselCd);
            _msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(_mstContainer.ShippingCd);
            _yotWorkResults = await YotWorkResultQueryService.FetchListByContainerInfoIdAsync(_mstContainer.ContainerInfoId);

            _mstBl = _mstContainer.Bls.FirstOrDefault() ?? new();

            if (_mstContainer.BookingId != null && _mstContainer.BookingId > 0)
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

            //WorkEndDt で降順ソートし、直近作業を取得
            var result = _yotWorkResults.OrderByDescending(x => x.WorkEndDt).FirstOrDefault();
            _editedContainer.YardLocation = result?.LocationTo;

            result = _yotWorkResults.Find(x => x.OperationCd == "IO");
            _editedContainer.FullGateOutDate = result != null ? $"{result?.WorkEndDt:yyyy/MM/dd}" : null;

            result = _yotWorkResults.Find(x => x.OperationCd == "VI");
            _editedContainer.EmptyGateInDate = result != null ? $"{result?.WorkEndDt:yyyy/MM/dd}" : null;

            result = _yotWorkResults.Find(x => x.OperationCd == "VO");
            _editedContainer.EmptyGateOutDate = result != null ? $"{result?.WorkEndDt:yyyy/MM/dd}" : null;

            result = _yotWorkResults.Find(x => x.OperationCd == "EI");
            _editedContainer.FullGateInDate = result != null ? $"{result?.WorkEndDt:yyyy/MM/dd}" : null;
        }

        public async Task SelectBoxInventoryStatus_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectBoxInventoryStatus_OnChange));
            try
            {
                if (e.Value == null)
                    return;

                _mstContainer.InventoryStatus = e.Value.ToString();
                ShowInventoryStatusType();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectBoxInventoryStatus_OnChange));
        }

        private void ShowInventoryStatusType()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowInventoryStatusType));
            try
            {
                string inventoryStatusCode;

                if (!string.IsNullOrWhiteSpace(_mstContainer.InventoryStatus))
                {
                    if (InventoryStatus.IsOutOfManage(_mstContainer.InventoryStatus))
                        _inventoryStatusType = "管理外";
                    else if (InventoryStatus.IsImport(_mstContainer.InventoryStatus))
                        _inventoryStatusType = "輸入";
                    else if (InventoryStatus.IsExport(_mstContainer.InventoryStatus))
                        _inventoryStatusType = "輸出";
                    else if (InventoryStatus.IsEmpty(_mstContainer.InventoryStatus))
                        _inventoryStatusType = "空VAN";
                    else
                        _inventoryStatusType = string.Empty;
                }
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
                }
                _mstContainer.DangerFlg = string.IsNullOrWhiteSpace(_mstContainer.DangerImdg1 + _mstContainer.DangerImdg2
                    + _mstContainer.DangerImdg3 + _mstContainer.DangerImdg4 + _mstContainer.DangerImdg5 + _mstContainer.DangerUn1
                    + _mstContainer.DangerUn2 + _mstContainer.DangerUn3 + _mstContainer.DangerUn4 + _mstContainer.DangerUn5) ? 0 : 1;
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
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                _mstContainer.LastUpdatedByCd = _userName;
                _mstContainer.RankCd = _containerDamage.Code;
                await MstContainerCommandService.MS030SaveAsync(_mstContainer);

                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                _showsSavedMessageModal = false;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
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
                    _errorMessageList.Add("「G/W」は1以上999999以下の整数(半角)で入力してください。");
                }

                if (!HasErrorInSealValidation())
                    _errorMessageList.Add("「SEAL」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");

                if (!HasErrorInResealValidation())
                    _errorMessageList.Add("「RESEAL」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");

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

                if (!_mstContainer.AmountOfVentilation.MatchesAmountOfVentilationFormat())
                {
                    _editedContainer.AmountOfVentilationBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「換気量」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)10文字以下で入力してください。");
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
    }
}
