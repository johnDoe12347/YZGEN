using Microsoft.AspNetCore.Components;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using MS_WEB.Data;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Pages.MS001;
using MS_WEB.Data.Cts;

namespace MS_WEB.Pages.N4058
{
    public partial class N4058 : ComponentBase
    {
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public ICtstWorkResultQueryService CtstWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmNaccsTypeChangeQueryService MsmNaccsTypeChangeQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public ISaiTransactionService SaiTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<N4058> Logger { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int PortScheduleId { get; set; }
        [Parameter]
        public List<ContainerInfoIdListData> ContainerInfoIdList { get; set; }
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }

        private List<string> _errorMessages = new();
        private List<MsmCommon> _packageCdList = new();

        private User _user = new();
        private N4058ViewModel _n4058ViewModel = new();

        private string _exportDateTime = "";
        private string _userName = "";
        private string _operatorCd = "";
        private string _correctionReason = "";
        private string _blNoBackColor = DefaultColor.BackgroundColor;
        private string _correctionReasonCodeBackColor = DefaultColor.BackgroundColor;
        private string _dateOfArrivalBackColor = DefaultColor.BackgroundColor;
        private string _dateOfArrivalTextColor = DefaultColor.DateEmptyTextColor;
        private string _shipperNmBackColor = DefaultColor.BackgroundColor;
        private string _consigneeNmBackColor = DefaultColor.BackgroundColor;
        private string _commodityNmEngBackColor = DefaultColor.BackgroundColor;
        private string _quantityBackColor = DefaultColor.BackgroundColor;
        private string _packageCdBackColor = DefaultColor.BackgroundColor;
        private string _grossWeightBackColor = DefaultColor.BackgroundColor;
        private string _grossWeightUnitBackColor = DefaultColor.BackgroundColor;
        private string _cargoWeightBackColor = DefaultColor.BackColor;
        private string _cargoWeightUnitBackColor = DefaultColor.BackColor;
        private string _measurementBackColor = DefaultColor.BackColor;
        private string _measurementUnitBackColor = DefaultColor.BackColor;
        private string _vesselUnloadingPortCodeBackColor = DefaultColor.BackColor;
        private string _markNoBackColor = DefaultColor.BackColor;
        private string _consigneePhNoBackColor = DefaultColor.BackColor;
        private string _shipperPhNoBackColor = DefaultColor.BackColor;
        private string _dtmTextColor = DefaultColor.DateEmptyTextColor;
        private string _timTextColor = DefaultColor.DateEmptyTextColor;
        private string _isDisplayName = "非表示 ▲";

        private int _currentPgNo = 1;
        private int _totalPgCnt = 1;
        private int _pageSize = 1;
        private int _srno = 0;

        private bool _isShow = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showNext = false;
        private bool _showLast = false;
        private bool _showPrevious = false;
        private bool _showFirst = false;
        private bool _isDisableItem = false;

        private string _lblsrno => (_srno + 1).ToString("D2");

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInformationAsync();
                await CreateDisplayData();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SetUserInformationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async ValueTask CreateDisplayData()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (PortScheduleId > 0)
                {
                    var mstPortschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
                    var mstBl = await MstBlQueryService.FetchByBlIdAsync(ContainerInfoIdList.First().BlId);
                    var msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(mstPortschedule?.VesselCd);
                    var mstPermission = await MstPermissionQueryService.FetchByIdAsync(mstBl.BlId);

                    _pageSize = 10;
                    List<MstContainer> mstContainerList = new();
                    CtstWorkResult ctstWorkResult = new();

                    if (ContainerInfoIdList.First().ContainerInfoIds.Count > 0)
                    {
                        mstContainerList = await MstContainerQueryService.FetchByContainerInfoIdListAndOperatorCdAsync(ContainerInfoIdList.First().ContainerInfoIds, _operatorCd);
                        ctstWorkResult = await CtstWorkResultQueryService.FetchByContainerNoAndDsVoyageAndOperationKindCdAsync(mstBl, mstBl.Containers?.First().ContainerNo);
                        _totalPgCnt = (mstContainerList.Count + _pageSize - 1) / _pageSize;
                    }

                    _packageCdList = await MsmCommonQueryService.FetchPackageCdsAsync();
                    _n4058ViewModel = new N4058ViewModel(mstPortschedule, mstBl, ctstWorkResult, mstPermission, msmVessel);
                    _n4058ViewModel.CnrCount = mstContainerList.Count;
                    _n4058ViewModel.OperatorCd = _operatorCd;

                    foreach (var mstContainer in mstContainerList)
                    {
                        var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(mstContainer.ContainerNo);
                        var msmNaccsTypeChange = await MsmNaccsTypeChangeQueryService.FetchByContainerSizeContainerTypeAndContainerHeightAsync(mstContainer.ContainerSize, mstContainer.ContainerType, mstContainer.ContainerHeight);
                        var containerInformation = new ContainerInformation(mstContainer, msmNaccsTypeChange, msmContainer, mstBl);
                        _n4058ViewModel.ContainerInformationList.Add(containerInformation);
                    }

                    var BlankRecords = Enumerable.Range(_n4058ViewModel.ContainerInformationList.Count, (_totalPgCnt * _pageSize) - _n4058ViewModel.ContainerInformationList.Count)
                        .Select(i => new ContainerInformation())
                        .ToList();
                    _n4058ViewModel.ContainerInformationList.AddRange(BlankRecords);

                    if (_n4058ViewModel.Eta != null)
                        _dateOfArrivalTextColor = DefaultColor.TextColor;

                    if (_n4058ViewModel.Dtm != null)
                        _dtmTextColor = DefaultColor.TextColor;

                    if (_n4058ViewModel.Tim != null)
                        _timTextColor = DefaultColor.TextColor;

                    SetPageBtnEnable();
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task SendButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await ValidateAsync();

                if (_errorMessages.Any())
                    return;

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                ResetInputItemBackColor();

                if (string.IsNullOrEmpty(_n4058ViewModel.Rsn))
                {
                    _correctionReasonCodeBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[訂正理由＊]が入力されていません。");
                }

                if (string.IsNullOrEmpty(_n4058ViewModel.Eta.ToString()))
                {
                    _dateOfArrivalBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[入港日＊]が入力されていません。");
                }
                else
                {
                    var date = DateTime.Now.AddYears(-1).Date;
                    if (_n4058ViewModel.Eta <= date || _n4058ViewModel.Eta > DateTime.Now)
                    {
                        _dateOfArrivalBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add("[入港日＊]の値が正しくありません。");
                    }
                }

                if (string.IsNullOrEmpty(_n4058ViewModel.Dpr))
                {
                    _vesselUnloadingPortCodeBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[船卸港]が入力されていません。");
                }

                if (string.IsNullOrEmpty(_n4058ViewModel.ShipperNm))
                {
                    _shipperNmBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[荷送人名]が入力されていません。");
                }

                if (!_n4058ViewModel.Sht.IsNumeric())
                {
                    _shipperPhNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「電話番号」は整数(半角)で入力してください。");
                }

                if (string.IsNullOrEmpty(_n4058ViewModel.ConsigneeNm))
                {
                    _consigneeNmBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[荷受人名]が入力されていません。");
                }

                if (!_n4058ViewModel.Ctl.IsNumeric())
                {
                    _consigneePhNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「電話番号」は整数(半角)で入力してください。");
                }

                if (string.IsNullOrEmpty(_n4058ViewModel.CommodityNmEng))
                {
                    _commodityNmEngBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[品名]が入力されていません。");
                }

                if (string.IsNullOrEmpty(_n4058ViewModel.MarkNo))
                {
                    _markNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[記号番号]が入力されていません。");
                }

                var minQuantity = 1;
                var maxQuantity = 99999999;

                if (!_n4058ViewModel.Quantity.HasValue)
                {
                    _quantityBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[個数＊]が入力されていません。");
                }
                else if (_n4058ViewModel.Quantity.ToString().Contains("."))
                {
                    _quantityBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("[個数＊]が正しくありません。");
                }
                else if (_n4058ViewModel.Quantity > maxQuantity || _n4058ViewModel.Quantity < minQuantity)
                {
                    _quantityBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「個数＊」は0以上99999999以下の整数(半角)で入力してください。");
                }

                if (string.IsNullOrEmpty(_n4058ViewModel.PackageCd))
                {
                    _packageCdBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[個数単位コード]が入力されていません。");
                }

                if (!_n4058ViewModel.GrossWeight.HasValue)
                {
                    _grossWeightBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[重量＊]が入力されていません。");
                }
                else if (!_n4058ViewModel.GrossWeight.MatchesGrossWeightAndMeasurementFormat())
                {
                    _grossWeightBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("[重量＊]は整数部6桁、小数部3桁で入力してください。");
                }

                if (string.IsNullOrEmpty(_n4058ViewModel.GrossWeightUnit))
                {
                    _grossWeightUnitBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[重量単位コード]が入力されていません。");
                }

                if (!_n4058ViewModel.CargoWeight.HasValue)
                {
                    _cargoWeightBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[ネット重量]が入力されていません。");
                }
                else if (!_n4058ViewModel.CargoWeight.MatchesGrossWeightAndMeasurementFormat())
                {
                    _cargoWeightBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("[ネット重量]は整数部6桁、小数部3桁で入力してください。");
                }

                if (string.IsNullOrEmpty(_n4058ViewModel.CargoWeightUnit))
                {
                    _cargoWeightUnitBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[重量単位コード]が入力されていません。");
                }

                if (!_n4058ViewModel.Measurement.MatchesGrossWeightAndMeasurementFormat())
                {
                    _measurementBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("[容積]は整数部6桁、小数部3桁で入力してください。");
                }

                if (_n4058ViewModel.Measurement.HasValue)
                {
                    if (string.IsNullOrEmpty(_n4058ViewModel.MeasurementUnit))
                    {
                        _measurementUnitBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add("必須項目[容積単位コード]が入力されていません。");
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

        private void ResetInputItemBackColor()
        {
            _blNoBackColor = DefaultColor.BackgroundColor;
            _correctionReasonCodeBackColor = DefaultColor.BackgroundColor;
            _dateOfArrivalBackColor = DefaultColor.BackgroundColor;
            _shipperNmBackColor = DefaultColor.BackgroundColor;
            _consigneeNmBackColor = DefaultColor.BackgroundColor;
            _commodityNmEngBackColor = DefaultColor.BackgroundColor;
            _quantityBackColor = DefaultColor.BackgroundColor;
            _packageCdBackColor = DefaultColor.BackgroundColor;
            _grossWeightBackColor = DefaultColor.BackgroundColor;
            _grossWeightUnitBackColor = DefaultColor.BackgroundColor;
            _cargoWeightBackColor = DefaultColor.BackColor;
            _cargoWeightUnitBackColor = DefaultColor.BackColor;
            _measurementBackColor = DefaultColor.BackColor;
            _measurementUnitBackColor = DefaultColor.BackColor;
            _vesselUnloadingPortCodeBackColor = DefaultColor.BackColor;
            _markNoBackColor = DefaultColor.BackColor;
            _consigneePhNoBackColor = DefaultColor.BackColor;
            _shipperPhNoBackColor = DefaultColor.BackColor;
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var naccsSai = _n4058ViewModel.ConvertToMstNaccsSAI();
                var naccsContainerList = _n4058ViewModel.ContainerInformationList
                    .Select(container => container.ConvertToMstNaccsContainer(_operatorCd))
                    .ToList();

                naccsContainerList.RemoveAll(container => string.IsNullOrEmpty(container.Cno));

                List<MstContainer> mstContainerList = await MstContainerQueryService.FetchByContainerInfoIdListAndOperatorCdAsync(ContainerInfoIdList.First().ContainerInfoIds, _operatorCd);

                MstBl mstBl = await MstBlQueryService.FetchByBlIdAndOperatorCdAsync(ContainerInfoIdList.First().BlId, _operatorCd);

                await SaiTransactionService.SaveSaiAsync(naccsSai, naccsContainerList, mstBl, mstContainerList);

                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ShowHideButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!_isShow)
                {
                    _isShow = true;
                    _isDisplayName = "表示 ▼";
                }
                else
                {
                    _isShow = false;
                    _isDisplayName = "非表示 ▲";
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void SelectCorrectionReasonCode_OnChange(ChangeEventArgs e)
        {
            if (e == null)
                return;

            switch (e.Value)
            {
                case "S1":
                    _n4058ViewModel.Rsn = "S1";
                    _correctionReason = "個数・重量・容積の入力ミスのため";
                    break;
                case "S2":
                    _n4058ViewModel.Rsn = "S2";
                    _correctionReason = "個数・重量・容積のカウントミスのため";
                    break;
                case "S3":
                    _n4058ViewModel.Rsn = "S3";
                    _correctionReason = "税関に事故を通知した貨物に関する訂正のため";
                    break;
                case "S4":
                    _n4058ViewModel.Rsn = "S4";
                    _correctionReason = "品名に誤りがあるため";
                    break;
                case "S5":
                    _n4058ViewModel.Rsn = "S5";
                    _correctionReason = "貨物の記号番号に誤りがあるため";
                    break;
                case "S6":
                    _n4058ViewModel.Rsn = "S6";
                    _correctionReason = "その他の理由のため";
                    break;
            }
        }

        private async Task CancelModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await CancelButtonCallBack.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsConfirmationModal = false;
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
                await Task.Run(() =>
                {
                    _isDisableItem = true;
                    _cargoWeightBackColor = DefaultColor.DisabledColor;
                    _cargoWeightUnitBackColor = DefaultColor.DisabledColor;
                    _measurementBackColor = DefaultColor.DisabledColor;
                    _measurementUnitBackColor = DefaultColor.DisabledColor;
                    _vesselUnloadingPortCodeBackColor = DefaultColor.DisabledColor;
                    _markNoBackColor = DefaultColor.DisabledColor;
                    _consigneePhNoBackColor = DefaultColor.DisabledColor;
                    _shipperPhNoBackColor = DefaultColor.DisabledColor;
                    _exportDateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _errorMessages.Clear();
                });
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void SetPageBtnEnable()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showNext = true;
                _showLast = true;
                _showPrevious = true;
                _showFirst = true;

                if (_currentPgNo <= 1)
                {
                    _showPrevious = false;
                    _showFirst = false;
                }

                if (_currentPgNo >= _totalPgCnt)
                {
                    _showNext = false;
                    _showLast = false;
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task FirstBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPgNo = 1;
                SetPageBtnEnable();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task PreviousBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPgNo--;
                SetPageBtnEnable();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task NextBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPgNo++;
                SetPageBtnEnable();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task LastBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPgNo = _totalPgCnt;
                SetPageBtnEnable();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void SetInitSrno()
        {
            if (_currentPgNo < 1)
                _currentPgNo = 1;

            if (_currentPgNo > _totalPgCnt)
                _currentPgNo = _totalPgCnt;

            _srno = (_currentPgNo - 1) * _pageSize;
        }

        private async Task EtaDate_OnChangeAsync(ChangeEventArgs e)
        {
            _dateOfArrivalTextColor = DefaultColor.DateEmptyTextColor;
            _n4058ViewModel.Eta = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4058ViewModel.Eta = Convert.ToDateTime(e.Value);
            _dateOfArrivalTextColor = DefaultColor.TextColor;
        }

        private async Task DtmDate_OnChangeAsync(ChangeEventArgs e)
        {
            _dtmTextColor = DefaultColor.DateEmptyTextColor;
            _n4058ViewModel.Dtm = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4058ViewModel.Dtm = Convert.ToDateTime(e.Value);
            _dtmTextColor = DefaultColor.TextColor;
        }
        private async Task TimTime_OnChangeAsync(ChangeEventArgs e)
        {
            _timTextColor = DefaultColor.DateEmptyTextColor;
            _n4058ViewModel.Tim = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4058ViewModel.Tim = Convert.ToDateTime(e.Value);
            _timTextColor = DefaultColor.TextColor;
        }

    }
}
