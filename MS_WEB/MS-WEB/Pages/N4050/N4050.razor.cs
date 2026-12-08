using Microsoft.AspNetCore.Components;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using MS_WEB.Data;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Pages.MS001;
using MS_WEB.Data.Cts;

namespace MS_WEB.Pages.N4050
{
    public partial class N4050 : ComponentBase
    {
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmNaccsTypeChangeQueryService MsmNaccsTypeChangeQuery { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public ICtstWorkResultQueryService CtstWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public ICybTransactionService CybTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<N4050> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        [Parameter]
        public CybContainerData CybDataInfo { get; set; } = new();
        [Parameter]
        public EventCallback CloseModalButtonCallBack { get; set; }

        private List<string> _errorMessages = new();
        private List<MstBl> _selectedBlList = new();

        private User _user = new();
        private MstContainer _selectedContainer = new();
        private MsmContainer _msmContainer = new();
        private CtstWorkResult _ctstWorkResult = new();
        private N4050DataForGridView _n4050DataForGridView = new();
        private CybContainerBL cybContainerBL = new();
        private MstPermission _mstPermission = new();
        private MstPortschedule _mstPortschedule = new();

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showPrevious = false;
        private bool _showFirst = false;
        private bool _showNext = true;
        private bool _showLast = true;
        private bool _isDisableItem = false;

        public int _currentPgNo = 1;
        public int _totalPgCnt = 1;
        public int _pageSize = 2;
        public int _srno = 1;

        private string _lblsrno => _srno.ToString("D2");
        private string _userName = "";
        private string _operatorCd = "";
        private string _exportDateTime = "";
        private string _deliveryDateBackColor = DefaultColor.BackgroundColor;
        private string _ctrBackColor = DefaultColor.BackColor;
        private string _icoltPermissionNoBackColor = DefaultColor.BackColor;
        private string _callSignBackColor = DefaultColor.BackColor;
        private string _etaBackColor = DefaultColor.BackColor;
        private string _podBackColor = DefaultColor.BackColor;
        private string _polBackColor = DefaultColor.BackColor;
        private string _consigneeNmBackColor = DefaultColor.BackColor;
        private string _commodityNmEngBackColor = DefaultColor.BackColor;
        private string _markNoBackColor = DefaultColor.BackColor;
        private string _quantityBackColor = DefaultColor.BackColor;
        private string _packageCdBackColor = DefaultColor.BackColor;
        private string _grossWeightBackColor = DefaultColor.BackColor;
        private string _grossWeightUnitBackColor = DefaultColor.BackColor;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
                await CreateDisplayDataAsync();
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

        private async ValueTask CreateDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var selectedCybData = CybDataInfo;
                _selectedContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(selectedCybData.ContainerInfoId);

                var selectedNaccsSize = await MsmNaccsTypeChangeQuery.FetchByContainerSizeContainerHeightAsync(selectedCybData.ContainerSize, selectedCybData.ContainerHeight);
                var selectedNaccsType = await MsmNaccsTypeChangeQuery.FetchByContainerTypeAsync(selectedCybData.ContainerType);
                _msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(_selectedContainer.ContainerNo);
                var mstBl = _selectedContainer?.Bls?.FirstOrDefault() ?? new();
                selectedCybData.DsServiceCd = mstBl?.DsServiceCd;

                _ctstWorkResult = await CtstWorkResultQueryService.FetchByContainerNoAndDsVoyageAndOperationKindCdAsync(mstBl, _selectedContainer.ContainerNo);

                var lstCybContainerbl = new List<CybContainerBL>();
                foreach (var blId in selectedCybData.bls)
                {
                    var selectedBl = await MstBlQueryService.FetchByBlIdAsync(blId);
                    _mstPermission = await MstPermissionQueryService.FetchBlIdAsync(blId);
                    _mstPortschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(selectedBl.PortScheduleId, _operatorCd);
                    var cybContainerBl = new CybContainerBL(selectedBl, _mstPermission, _mstPortschedule);
                    lstCybContainerbl.Add(cybContainerBl);
                    _selectedBlList.Add(selectedBl);
                }
                _n4050DataForGridView = new N4050DataForGridView(selectedCybData, _ctstWorkResult, selectedNaccsSize, selectedNaccsType, _msmContainer, lstCybContainerbl);
                _n4050DataForGridView.BlCount = selectedCybData.bls.Count;
                _totalPgCnt = (_n4050DataForGridView.CybContainerBlList.Count + _pageSize - 1) / _pageSize;
                SetPageBtnEnable();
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
                await CloseModalButtonCallBack.InvokeAsync();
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

                if (!_n4050DataForGridView.Dtm.HasValue ||
                    _n4050DataForGridView.Dtm.Value.Date <= DateTime.Now.AddYears(-1).Date ||
                    _n4050DataForGridView.Dtm.Value.Date > DateTime.Now.Date)
                {
                    _errorMessages.Add("必須項目[搬入日時＊]が入力されていません。");
                    _deliveryDateBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_n4050DataForGridView.CTR))
                {
                    _errorMessages.Add("必須項目[条約識別＊]が入力されていません。");
                    _ctrBackColor = DefaultColor.ErrorColor;
                }

                foreach (var bl in _n4050DataForGridView.CybContainerBlList)
                {
                    if (string.IsNullOrWhiteSpace(bl.IcoltPermissionNo))
                    {
                        _errorMessages.Add("必須項目[保税運送承認番号]が入力されていません。");
                        _icoltPermissionNoBackColor = DefaultColor.ErrorColor;
                    }
                    if (string.IsNullOrWhiteSpace(bl.CallSign))
                    {
                        _errorMessages.Add("必須項目[船舶]が入力されていません。");
                        _callSignBackColor = DefaultColor.ErrorColor;
                    }
                    if (string.IsNullOrWhiteSpace(bl.Pod))
                    {
                        _errorMessages.Add("必須項目[船卸港]が入力されていません。");
                        _podBackColor = DefaultColor.ErrorColor;
                    }
                    if (string.IsNullOrWhiteSpace(bl.Eta.ToString()))
                    {
                        _errorMessages.Add("必須項目[入港日]が入力されていません。");
                        _etaBackColor = DefaultColor.ErrorColor;
                    }
                    if (string.IsNullOrWhiteSpace(bl.Pol))
                    {
                        _errorMessages.Add("必須項目[積出地]が入力されていません。");
                        _polBackColor = DefaultColor.ErrorColor;
                    }
                    if (string.IsNullOrWhiteSpace(bl.ConsigneeNm))
                    {
                        _errorMessages.Add("必須項目[名称]が入力されていません。");
                        _consigneeNmBackColor = DefaultColor.ErrorColor;
                    }
                    if (string.IsNullOrWhiteSpace(bl.CommodityNmEng))
                    {
                        _errorMessages.Add("必須項目[品名]が入力されていません。");
                        _commodityNmEngBackColor = DefaultColor.ErrorColor;
                    }
                    if (string.IsNullOrWhiteSpace(bl.MarkNo))
                    {
                        _errorMessages.Add("必須項目[記号番号]が入力されていません。");
                        _markNoBackColor = DefaultColor.ErrorColor;
                    }
                    if (string.IsNullOrWhiteSpace(bl.Quantity.ToString()))
                    {
                        _errorMessages.Add("必須項目[到着個数]が入力されていません。");
                        _quantityBackColor = DefaultColor.ErrorColor;
                    }
                    if (string.IsNullOrWhiteSpace(bl.PackageCd))
                    {
                        _errorMessages.Add("必須項目[到着個数]が入力されていません。");
                        _packageCdBackColor = DefaultColor.ErrorColor;
                    }
                    if (string.IsNullOrWhiteSpace(bl.GrossWeight.ToString()))
                    {
                        _errorMessages.Add("必須項目[総重量]が入力されていません。");
                        _grossWeightBackColor = DefaultColor.ErrorColor;
                    }
                    if (string.IsNullOrWhiteSpace(bl.GrossWeightUnit))
                    {
                        _errorMessages.Add("必須項目[総重量]が入力されていません。");
                        _grossWeightUnitBackColor = DefaultColor.ErrorColor;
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
            _ctrBackColor = DefaultColor.BackColor;
            _icoltPermissionNoBackColor = DefaultColor.BackColor;
            _callSignBackColor = DefaultColor.BackColor;
            _etaBackColor = DefaultColor.BackColor;
            _podBackColor = DefaultColor.BackColor;
            _polBackColor = DefaultColor.BackColor;
            _consigneeNmBackColor = DefaultColor.BackColor;
            _commodityNmEngBackColor = DefaultColor.BackColor;
            _markNoBackColor = DefaultColor.BackColor;
            _quantityBackColor = DefaultColor.BackColor;
            _packageCdBackColor = DefaultColor.BackColor;
            _grossWeightBackColor = DefaultColor.BackColor;
            _grossWeightUnitBackColor = DefaultColor.BackColor;
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var naccsContainerList = _n4050DataForGridView.ConvertToMstNaccsContainerList(_operatorCd);
                var naccsCyb = _n4050DataForGridView.ConvertToMstNaccsCyb(naccsContainerList.Count, _operatorCd);

                await CybTransactionService.SaveCybInformationAsync(naccsCyb, naccsContainerList, _selectedContainer, _selectedBlList);
                _showsSavedMessageModal = true;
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
                    _showsConfirmationModal = false;
                    _errorMessages.Clear();
                    _showsSavedMessageModal = false;
                    _exportDateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                });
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

            _srno = (_currentPgNo - 1) * _pageSize + 1;
        }
    }
}
