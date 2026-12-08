using Microsoft.AspNetCore.Components;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using MS_WEB.Data;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Pages.MS001;
using MS_WEB.Data.Cts;

namespace MS_WEB.Pages.N4051
{
    public partial class N4051 : ComponentBase
    {
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null;
        [Inject]
        public ICtstWorkResultQueryService CtstWorkResultQueryService { get; set; } = null;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null;
        [Inject]
        public IMsmNaccsTypeChangeQueryService MsmNaccsTypeChangeQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public ICydTransactionService CydTransactionService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmImdgUnQueryService MsmImdgUnQueryService { get; set; } = null!;
        [Inject]
        public ILogger<N4051> Logger { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int PortScheduleId { get; set; }
        [Parameter]
        public List<ContainerInfoIdListData> ContainerInfoIdList { get; set; } = new();
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }

        private List<MsmCommon> _msmCommonList = new();
        private List<MsmImdgUn> _msmImdgUnList = new();
        private List<string> _errorMessages = new();

        private User _user = new();
        private N4051DataGridView _n4051DataGridView = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _exportDateTime = "";
        private string _blNoBackColor = DefaultColor.BackgroundColor;
        private string _icoltPermissionNoBackColor = DefaultColor.BackgroundColor;
        private string _deliveryDateBackColor = DefaultColor.BackgroundColor;
        private string _deliveryDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _deliveryTimeTextColor = DefaultColor.DateEmptyTextColor;
        private string _callSignBackColor = DefaultColor.BackgroundColor;
        private string _vesselNmEngBackColor = DefaultColor.BackgroundColor;
        private string _podBackColor = DefaultColor.BackColor;
        private string _etaBackColor = DefaultColor.BackgroundColor;
        private string _etaTextColor = DefaultColor.DateEmptyTextColor;
        private string _polBackColor = DefaultColor.BackgroundColor;
        private string _ctlBackColor = DefaultColor.BackColor;
        private string _consigneeNmBackColor = DefaultColor.BackgroundColor;
        private string _commodityNmEngBackColor = DefaultColor.BackgroundColor;
        private string _markNoBackColor = DefaultColor.BackgroundColor;
        private string _quantityBackColor = DefaultColor.BackgroundColor;
        private string _packageCdBackColor = DefaultColor.BackgroundColor;
        private string _grossWeightBackColor = DefaultColor.BackgroundColor;
        private string _measurementBackColor = DefaultColor.BackgroundColor;
        private string _grossWeightUnitBackColor = DefaultColor.BackgroundColor;
        private string _containerNoBackColor = DefaultColor.BackgroundColor;
        private string _dangerImdg1BackColor = DefaultColor.BackColor;
        private string _isDisplayName = "非表示 ▲";

        private bool _isShow = false;
        private bool _isDisableItem = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showNext = false;
        private bool _showLast = false;
        private bool _showPrevious = false;
        private bool _showFirst = false;

        private int _currentPgNo = 1;
        private int _totalPgCnt = 1;
        private int _pageSize = 1;
        private int _srno = 0;

        private string _lblsrno => (_srno + 1).ToString("D2");

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
                await LoadDisplayDataAsync();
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

        private async ValueTask LoadDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (PortScheduleId > 0)
                {
                    var mstPortschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
                    var mstBl = await MstBlQueryService.FetchByBlIdAsync(ContainerInfoIdList.First().BlId);
                    var mstPermission = await MstPermissionQueryService.FetchByIdAsync(mstBl.BlId);
                    var msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(mstPortschedule.VesselCd);

                    _msmCommonList = await MsmCommonQueryService.FetchPackageCdsAsync();
                    _msmImdgUnList = await MsmImdgUnQueryService.FetchImdgAsync();
                    _pageSize = 10;

                    CtstWorkResult ctstWorkResult = new();
                    List<MstContainer> mstContainerList = new();

                    if (ContainerInfoIdList.First().ContainerInfoIds.Count > 0)
                    {
                        ctstWorkResult = await CtstWorkResultQueryService.FetchByContainerNoAndDsVoyageAndOperationKindCdAsync(mstBl, mstBl.Containers?.First().ContainerNo);
                        mstContainerList = await MstContainerQueryService.FetchByContainerInfoIdListAndOperatorCdAsync(ContainerInfoIdList.First().ContainerInfoIds, _operatorCd);
                        _totalPgCnt = (mstContainerList.Count + _pageSize - 1) / _pageSize;
                    }

                    _n4051DataGridView = new N4051DataGridView(mstPortschedule, mstBl, mstPermission, msmVessel, ctstWorkResult);

                    foreach (var container in mstContainerList)
                    {
                        var msmNaccsTypeChange = await MsmNaccsTypeChangeQueryService.FetchByContainerSizeContainerTypeAndContainerHeightAsync(container.ContainerSize, container.ContainerType, container.ContainerHeight);
                        var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(container.ContainerNo);
                        var containerInfo = new ContainerInformation(container, msmNaccsTypeChange, msmContainer, mstBl);
                        _n4051DataGridView.ContainerInformationList.Add(containerInfo);
                    }

                    _n4051DataGridView.OperatorCd = _operatorCd;
                    _n4051DataGridView.CnrCount = mstContainerList.Count;

                    var BlankRecords = Enumerable.Range(_n4051DataGridView.ContainerInformationList.Count, (_totalPgCnt * _pageSize) - _n4051DataGridView.ContainerInformationList.Count)
                       .Select(i => new ContainerInformation())
                       .ToList();
                    _n4051DataGridView.ContainerInformationList.AddRange(BlankRecords);

                    if (_n4051DataGridView.Eta != null)
                        _etaTextColor = DefaultColor.TextColor;

                    if (_n4051DataGridView.Dtm != null)
                        _deliveryDateTextColor = DefaultColor.TextColor;

                    if (_n4051DataGridView.Tim != null)
                        _deliveryTimeTextColor = DefaultColor.TextColor;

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

        private void ResetInputItemBackColor()
        {
            _blNoBackColor = DefaultColor.BackgroundColor;
            _icoltPermissionNoBackColor = DefaultColor.BackgroundColor;
            _deliveryDateBackColor = DefaultColor.BackgroundColor;
            _callSignBackColor = DefaultColor.BackgroundColor;
            _vesselNmEngBackColor = DefaultColor.BackgroundColor;
            _podBackColor = DefaultColor.BackColor;
            _etaBackColor = DefaultColor.BackgroundColor;
            _polBackColor = DefaultColor.BackgroundColor;
            _ctlBackColor = DefaultColor.BackColor;
            _consigneeNmBackColor = DefaultColor.BackgroundColor;
            _commodityNmEngBackColor = DefaultColor.BackgroundColor;
            _markNoBackColor = DefaultColor.BackgroundColor;
            _quantityBackColor = DefaultColor.BackgroundColor;
            _packageCdBackColor = DefaultColor.BackgroundColor;
            _grossWeightBackColor = DefaultColor.BackgroundColor;
            _measurementBackColor = DefaultColor.BackgroundColor;
            _grossWeightUnitBackColor = DefaultColor.BackgroundColor;
            _containerNoBackColor = DefaultColor.BackgroundColor;
            _dangerImdg1BackColor = DefaultColor.BackColor;
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                ResetInputItemBackColor();

                if (string.IsNullOrWhiteSpace(_n4051DataGridView.BlNo))
                {
                    _blNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[Ｂ／Ｌ番号＊]が入力されていません。");
                }

                if (!_n4051DataGridView.IcoltPermissionNo.MatchesIcoltPermissionNoFormatForCyd())
                {
                    _icoltPermissionNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「保税運送承認番号＊」は半角英数字(大文字)(小文字)(記号「!\"#%&'()*+-./:;<=>?@」を許可)11文字以内で入力してください。");
                }

                if (!_n4051DataGridView.Ctl.IsNumeric())
                {
                    _ctlBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「電話番号」は整数(半角)で入力してください。");
                }

                if (string.IsNullOrWhiteSpace(_n4051DataGridView.CallSign))
                {
                    _callSignBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[船舶＊]が入力されていません。");
                }

                if (_n4051DataGridView.CallSign == "9999")
                {
                    if (string.IsNullOrWhiteSpace(_n4051DataGridView.VesselNmEng))
                    {
                        _vesselNmEngBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add("必須項目[積載船名]が入力されていません。");
                    }
                }

                if (string.IsNullOrWhiteSpace(_n4051DataGridView.Pod))
                {
                    _podBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[船卸港＊]が入力されていません。");
                }

                var date = DateTime.Now.AddYears(-1).Date;

                if (string.IsNullOrWhiteSpace(_n4051DataGridView.Dtm?.Date.ToString()))
                {
                    _deliveryDateBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("[搬入日時＊]が入力されていません。");
                }

                if (!string.IsNullOrWhiteSpace(_n4051DataGridView.Dtm?.Date.ToString()) && (date >= _n4051DataGridView.Dtm?.Date || _n4051DataGridView.Dtm?.Date > DateTime.Now.Date))
                {
                    _deliveryDateBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("[搬入日時＊]の値が正しくありません。");
                }

                if (_n4051DataGridView.Eta == null)
                {
                    _errorMessages.Add("必須項目[入港日＊]が入力されていません。");
                    _etaBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_n4051DataGridView.Pol))
                {
                    _errorMessages.Add("必須項目[積出地＊]が入力されていません。");
                    _polBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_n4051DataGridView.ConsigneeNm))
                {
                    _errorMessages.Add("必須項目[名称]が入力されていません。");
                    _consigneeNmBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_n4051DataGridView.CommodityNmEng))
                {
                    _errorMessages.Add("必須項目[品名＊]が入力されていません。");
                    _commodityNmEngBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_n4051DataGridView.MarkNo))
                {
                    _errorMessages.Add("必須項目[記号番号＊]が入力されていません。");
                    _markNoBackColor = DefaultColor.ErrorColor;
                }

                var minQuantity = 1;
                var maxQuantity = 99999999;

                if (!_n4051DataGridView.Quantity.HasValue)
                {
                    _quantityBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[個数＊]が入力されていません。");
                }
                else if (_n4051DataGridView.Quantity.ToString().Contains("."))
                {
                    _quantityBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("[個数＊]が正しくありません。");
                }
                else if (_n4051DataGridView.Quantity > maxQuantity || _n4051DataGridView.Quantity < minQuantity)
                {
                    _quantityBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「個数＊」は0以上99999999以下の整数(半角)で入力してください。");
                }

                if (string.IsNullOrWhiteSpace(_n4051DataGridView.PackageCd))
                {
                    _errorMessages.Add("必須項目[個数単位コード]が入力されていません。");
                    _packageCdBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_n4051DataGridView.DangerImdg1))
                {
                    _errorMessages.Add("必須項目[危険貨物]が入力されていません。");
                    _dangerImdg1BackColor = DefaultColor.ErrorColor;
                }

                if (!_n4051DataGridView.GrossWeight.MatchesGrossWeightAndMeasurementFormat())
                {
                    _grossWeightBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「総重量＊」は整数部6桁、小数部3桁で入力してください。");
                }

                if (!_n4051DataGridView.Measurement.MatchesGrossWeightAndMeasurementFormat())
                {
                    _measurementBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「容積」は整数部6桁、小数部3桁で入力してください。");
                }

                if (string.IsNullOrWhiteSpace(_n4051DataGridView.GrossWeight.ToString()))
                {
                    _errorMessages.Add("必須項目[総重量＊]が入力されていません。");
                    _grossWeightBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_n4051DataGridView.GrossWeightUnit))
                {
                    _errorMessages.Add("必須項目[重量単位コード]が入力されていません。");
                    _grossWeightUnitBackColor = DefaultColor.ErrorColor;
                }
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
                var naccsContainerList = _n4051DataGridView.ContainerInformationList
                   .Where(container => !string.IsNullOrWhiteSpace(container.ContainerNo))
                   .Select(container => container.ConvertToMstNaccsContainer(_operatorCd))
                   .ToList();

                var naccsCyd = _n4051DataGridView.ConvertToMstNaccsCyd(naccsContainerList.Count);

                List<MstContainer>  mstContainerList = await MstContainerQueryService.FetchByContainerInfoIdListAndOperatorCdAsync(ContainerInfoIdList.First().ContainerInfoIds, _operatorCd);

                MstBl mstBl = await MstBlQueryService.FetchByBlIdAndOperatorCdAsync(ContainerInfoIdList.First().BlId,_operatorCd);

                await CydTransactionService.SaveCydAsync(naccsCyd, naccsContainerList, mstBl, mstContainerList);
                _isDisableItem = true;
                _showsSavedMessageModal = true;

                _exportDateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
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

        public async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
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

        private void CloseConfirmationModalButton_OnClick()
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
            _etaTextColor = DefaultColor.DateEmptyTextColor;
            _n4051DataGridView.Eta = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4051DataGridView.Eta = Convert.ToDateTime(e.Value);
            _etaTextColor = DefaultColor.TextColor;
        }

        private async Task DtmDate_OnChangeAsync(ChangeEventArgs e)
        {
            _deliveryDateTextColor = DefaultColor.DateEmptyTextColor;
            _n4051DataGridView.Dtm = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4051DataGridView.Dtm = Convert.ToDateTime(e.Value);
            _deliveryDateTextColor = DefaultColor.TextColor;
        }

        private async Task TimTime_OnChangeAsync(ChangeEventArgs e)
        {
            _deliveryTimeTextColor = DefaultColor.DateEmptyTextColor;
            _n4051DataGridView.Tim = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4051DataGridView.Tim = Convert.ToDateTime(e.Value);
            _deliveryTimeTextColor = DefaultColor.TextColor;
        }
    }
}
