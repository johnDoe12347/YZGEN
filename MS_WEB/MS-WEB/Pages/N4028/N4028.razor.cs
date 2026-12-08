using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.MS001;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.N4028
{
    public partial class N4028 : ComponentBase
    {
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IPkiTransactionService PkiTransactionService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public ILogger<N4028> Logger { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        [Parameter]
        public int PortScheduleId { get; set; }
        [Parameter]
        public List<PkiParamClass> PkiParamDataList { get; set; }
        [Parameter]
        public List<BlContainerInfo> BlContainerInfoList { get; set; }
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }

        private List<PkiNaccsCd> _naccsCdList = new();
        private List<MstBl> _mstBlList = new();
        private List<MstPermission> _mstPermissionList = new();
        private List<MstContainer> _mstContainerList = new();
        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<string> _errorMessages = new();

        private User _user = new();
        private MstPortschedule _mstPortschedule = new();
        private MsmOperator _msmOperator = new();
        private N4028DataGridView _n4028DataGridView = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _exportDateTime = "";
        private string _startDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _startTimeTextColor = DefaultColor.DateEmptyTextColor;
        private string _endTimeBackColor = DefaultColor.BackColor;
        private string _endDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _endTimeTextColor = DefaultColor.DateEmptyTextColor;
        private string _startDateBackColor = DefaultColor.BackgroundColor;
        private string _endDateBackColor = DefaultColor.BackgroundColor;
        private string _dischargeLocationBackcolor = DefaultColor.BackgroundColor;
        private string _shippingLinesBackColor = DefaultColor.BackgroundColor;
        private string _berthCdBackColor = DefaultColor.BackColor;
        private string _dcnBackColor = DefaultColor.BackColor;
        private string _edaBackColor = DefaultColor.BackColor;
        private string _vesselBackColor = DefaultColor.BackgroundColor;
        private string _warningMessage = "";

        private int _totalPgCnt = 1;
        private int _pageSize = 20;

        private bool _showsConfirmationModal = false;
        private bool _showsWarningModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isDisableItem = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
                await CreateDisplayDataAsync();
                FormDataBind();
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
                _mstPortschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
                _msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_mstPortschedule?.OperatorCd);
                var container = await MstContainerQueryService.FetchByContainerInfoIdAsync(PkiParamDataList.First().ContainerInfoId);

                List<int> blIdList = PkiParamDataList.Select(x => x.BlId).ToList();

                _mstBlList = await MstBlQueryService.FetchMstBlByBlIdListAsync(blIdList);
                var _containerInfoIdList = PkiParamDataList.Select(p => p.ContainerInfoId).ToList();
                _mstPermissionList = await MstPermissionQueryService.FetchByContainerInfoIdAndDsListAsync(_containerInfoIdList);

                if (_mstBlList.Any())
                {
                    var shippingCdList = _mstBlList.FindShippingCdList();
                    _msmShippingLineList = await MsmShippingLineQueryService.FetchByShippingCdListAsync(shippingCdList);

                    foreach (var shippingLine in _msmShippingLineList)
                    {
                        _naccsCdList.Add(new PkiNaccsCd(shippingLine?.NaccsCd?.Length > 4 ? shippingLine?.NaccsCd?.Substring(0, 4) : shippingLine?.NaccsCd));
                    }

                    _naccsCdList = _naccsCdList.DistinctBy(x => x.NaccsCd).ToList();
                }

                _n4028DataGridView = new N4028DataGridView(_mstPortschedule, _msmOperator, container, _mstPermissionList);
                if (_n4028DataGridView.WorkStartDt != null)
                    _startDateTextColor = DefaultColor.TextColor;

                if (_n4028DataGridView.Etd != null)
                    _endDateTextColor = DefaultColor.TextColor;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void FormDataBind()
        {
            //ページサイズ数により画面表示リストに空行を追加する。
            var BlankRecords = Enumerable.Range(_naccsCdList.Count, (_totalPgCnt * _pageSize) - _naccsCdList.Count)
                .Select(i => new PkiNaccsCd())
                .ToList();
            _naccsCdList.AddRange(BlankRecords);
        }

        private async Task SendButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                Validate();

                if (_errorMessages.Any())
                    return;

                await ValidateDcnAsync();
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
                    _exportDateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                    _isDisableItem = true;
                    _showsSavedMessageModal = false;
                    _showsConfirmationModal = false;
                    _errorMessages.Clear();
                    _endTimeBackColor = DefaultColor.DisabledColor;
                    _edaBackColor = DefaultColor.DisabledColor;
                    _dcnBackColor = DefaultColor.DisabledColor;
                    _berthCdBackColor = DefaultColor.DisabledColor;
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
                _showsWarningModal = false;
                _dcnBackColor = DefaultColor.BackColor;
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

        private async ValueTask ValidateDcnAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var naccsPki = _n4028DataGridView.ConvertToMstNaccsPKI(_operatorCd, _naccsCdList);
                if (naccsPki.Dcn == "Y")
                {
                    var _containerInfoIdList = PkiParamDataList.Select(p => p.ContainerInfoId).ToList();
                    _mstPermissionList = await MstPermissionQueryService.FetchByContainerInfoIdAndDsListAsync(_containerInfoIdList);

                    if (_mstPermissionList.Any())
                    {
                        var containerInfoIdList = _mstPermissionList.FindContainerInfoId();

                        List<string> _shippingCdList = new List<string>();

                        foreach (var bl in _mstBlList)
                        {
                            var shippingCd = bl.Containers
                                 .Where(x => containerInfoIdList.Contains(x.ContainerInfoId))
                                 .Select(x => x.ShippingCd)
                                 .FirstOrDefault();

                            _shippingCdList.Add(shippingCd);
                        }

                        var naccsCdList = _msmShippingLineList
                            .Where(x => _shippingCdList.Contains(x.ShippingCd))
                            .Select(x => x.NaccsCd)
                            .ToList();

                        var naccsCdListString = string.Join("、", naccsCdList);

                        _warningMessage = string.Format("卸コンテナ情報登録併せ表示（Y）：卸コンテナ輸入許可番号を取得済のコンテナを含む船社[{0}]が選択されました。", naccsCdListString);
                        _showsWarningModal = true;
                        return;
                    }
                }
                _showsConfirmationModal = true;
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
                _showsWarningModal = false;
                _showsConfirmationModal = false;

                var blContainerList = BlContainerInfoList.Where(bc => !string.IsNullOrEmpty(bc.ContainerNo)).ToList();
                var naccsPki = _n4028DataGridView.ConvertToMstNaccsPKI(_operatorCd, _naccsCdList);
                
                if (!string.IsNullOrWhiteSpace(naccsPki.Plc))
                    naccsPki.Brt = "";

                //コンテナ情報テーブルに送受信状況を更新する。
                List<int> containerInfoIdList = PkiParamDataList.Select(c => c.ContainerInfoId).Distinct().ToList();
                List<MstContainer> mstContainerList = await MstContainerQueryService.FetchByContainerInfoIdListAndOperatorCdAsync(containerInfoIdList, _operatorCd);

                await PkiTransactionService.SavePkiInformationAsync(naccsPki, blContainerList, mstContainerList);

                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task YesWarningModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsWarningModal = false;
                _showsConfirmationModal = true;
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

        private void Validate()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                ResetInputErrors();

                if (_n4028DataGridView.Stm != null)
                {
                    if (_n4028DataGridView.Etm == null)
                    {
                        _endTimeBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add("必須項目[船卸終了時刻]が入力されていません。");
                    }
                }

                if (_n4028DataGridView.WorkStartDt == null || DateTime.Now.AddYears(-1).Date > _n4028DataGridView.WorkStartDt.Value.Date ||
                        _n4028DataGridView.WorkStartDt.Value.Date > DateTime.Now.Date)
                {
                    _startDateBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[船卸開始年月日]が入力されていません。");
                }

                if (_n4028DataGridView.Etd == null || _n4028DataGridView.WorkStartDt.Value.Date > _n4028DataGridView.Etd.Value.Date ||
                        _n4028DataGridView.Etd.Value.Date > DateTime.Now.Date)
                {
                    _endDateBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[船卸終了年月日]が入力されていません。");
                }

                int? eda = string.IsNullOrWhiteSpace(_n4028DataGridView.Eda) ? null : Convert.ToInt32(_n4028DataGridView.Eda);

                if (eda is not null && (eda < 1 || eda > 9))
                {
                    _errorMessages.Add("[船卸港＊] は1~9のみ設定してください。");
                    _edaBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_n4028DataGridView.BerthCdName) && string.IsNullOrWhiteSpace(_n4028DataGridView.BondedAreaCd))
                {
                    _errorMessages.Add("必須項目[船卸場所]が入力されていません。");
                    _dischargeLocationBackcolor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[バース]が入力されていません。");
                    _berthCdBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_n4028DataGridView.Dcn))
                {
                    _errorMessages.Add("必須項目[卸リスト併せ表示＊]が入力されていません。");
                    _dcnBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_n4028DataGridView.CallSign))
                {
                    _errorMessages.Add("必須項目[船舶＊]が入力されていません。");
                    _vesselBackColor = DefaultColor.ErrorColor;
                }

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
            _startDateBackColor = DefaultColor.BackgroundColor;
            _endDateBackColor = DefaultColor.BackgroundColor;
            _dischargeLocationBackcolor = DefaultColor.BackgroundColor;
            _endTimeBackColor = DefaultColor.BackColor;
            _berthCdBackColor = DefaultColor.BackColor;
            _dcnBackColor = DefaultColor.BackColor;
            _edaBackColor = DefaultColor.BackColor;
        }

        private async Task WorkStartDt_OnChangeAsync(ChangeEventArgs e)
        {
            _startDateTextColor = DefaultColor.DateEmptyTextColor;
            _n4028DataGridView.WorkStartDt = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4028DataGridView.WorkStartDt = Convert.ToDateTime(e.Value);
            _startDateTextColor = DefaultColor.TextColor;
        }

        private async Task Etd_OnChangeAsync(ChangeEventArgs e)
        {
            _endDateTextColor = DefaultColor.DateEmptyTextColor;
            _n4028DataGridView.Etd = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4028DataGridView.Etd = Convert.ToDateTime(e.Value);
            _endDateTextColor = DefaultColor.TextColor;
        }

        private async Task StmTime_OnChangeAsync(ChangeEventArgs e)
        {
            _startTimeTextColor = DefaultColor.DateEmptyTextColor;
            _n4028DataGridView.Stm = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4028DataGridView.Stm = Convert.ToDateTime(e.Value);
            _startTimeTextColor = DefaultColor.TextColor;
        }

        private async Task EtmTime_OnChangeAsync(ChangeEventArgs e)
        {
            _endTimeTextColor = DefaultColor.DateEmptyTextColor;
            _n4028DataGridView.Etm = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4028DataGridView.Etm = Convert.ToDateTime(e.Value);
            _endTimeTextColor = DefaultColor.TextColor;
        }
    }
}
