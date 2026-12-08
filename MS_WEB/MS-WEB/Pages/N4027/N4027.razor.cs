using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.MS001;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.N4027
{
    public partial class N4027 : ComponentBase
    {
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IPkkTransactionService PkkTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<N4027> Logger { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        [Parameter]
        public int PortScheduleId { get; set; }
        [Parameter]
        public List<BlContainerInfo> BlContainerInfoList { get; set; }
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }
        [Parameter]
        public List<MstContainer> PkkParamMstContainerList { get; set; } = new List<MstContainer>();

        private List<string> _errorMessages = new();

        private User _user = new();
        private MstContainer _mstContainer = new();
        private MstPortschedule _mstPortschedule = new();
        private MsmOperator _msmOperator = new();
        private N4027DataGridView _n4027DataGridView = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _exportDateTime = "";
        private string _showHideText = "非表示 ▲";
        private string _startDateBackColor = DefaultColor.BackgroundColor;
        private string _startDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _startTimeTextColor = DefaultColor.DateEmptyTextColor;
        private string _endDateBackColor = DefaultColor.BackgroundColor;
        private string _endDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _endTimeTextColor = DefaultColor.DateEmptyTextColor;
        private string _endTimeBackColor = DefaultColor.BackColor;
        private string _bondedAreaCdBackColor = DefaultColor.BackgroundColor;
        private string _berthCdBackColor = DefaultColor.BackColor;
        private string _dcnBackColor = DefaultColor.BackColor;
        private string _edaBackColor = DefaultColor.BackColor;

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isDisableItem = false;
        private bool _hideContainerInfo = false;
        private bool _showPrevious = false;
        private bool _showFirst = false;
        private bool _showNext = true;
        private bool _showLast = true;

        private int _currentPgNo = 1;
        private int _totalPgCnt = 1;
        private int _pageSize = 1;
        private int _srno = 0;
        private int _startIndex = 0;

        private string _lblsrno => (_srno + 1).ToString("D2");

        private DateTime _systemDate = DateTime.Now;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();

                _pageSize = 20;
                _totalPgCnt = (BlContainerInfoList.Count + _pageSize - 1) / _pageSize;

                await LoadCurrentMasterDataAsync();

                FormDataBind();
                SetPageBtnEnable();
                SetStartRowIndex();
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
            BlContainerInfoList = new List<BlContainerInfo>(BlContainerInfoList);

            var BlankRecords = Enumerable.Range(BlContainerInfoList.Count, (_totalPgCnt * _pageSize) - BlContainerInfoList.Count)
                .Select(i => new BlContainerInfo())
                .ToList();
            BlContainerInfoList.AddRange(BlankRecords);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async Task ShowHideButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _hideContainerInfo = !_hideContainerInfo;
                _showHideText = _hideContainerInfo ? "表示 ▼" : "非表示 ▲";
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _mstContainer = await MstContainerQueryService.FetchByContainerInfoIdOperatorCdAsync(BlContainerInfoList.First().ContainerInfoId, _operatorCd);
                _mstPortschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
                _msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_mstPortschedule?.OperatorCd);

                _n4027DataGridView = new N4027DataGridView(_mstPortschedule, _msmOperator, _mstContainer);

                if (_n4027DataGridView.WorkStartDt != null)
                    _startDateTextColor = DefaultColor.TextColor;

                if (_n4027DataGridView.Etd != null)
                    _endDateTextColor = DefaultColor.TextColor;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task SendBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                Validate();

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

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var blContainerList = BlContainerInfoList.Where(bc => !string.IsNullOrEmpty(bc.ContainerNo)).ToList();
                var pkk = _n4027DataGridView.ConvertToMstNaccsPkk(_operatorCd, blContainerList.Count);

                if (!string.IsNullOrWhiteSpace(pkk.Plc))
                    pkk.Brt = "";

                await PkkTransactionService.SavePkkAsync(pkk, blContainerList, PkkParamMstContainerList);

                _showsSavedMessageModal = true;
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
            _errorMessages.Clear();
            ResetInputBackColor();

            if (_n4027DataGridView.Stm != null)
            {
                if (_n4027DataGridView.Etm == null)
                {
                    _errorMessages.Add("必須項目[終了日時＊]が入力されていません。");
                    _endTimeBackColor = DefaultColor.ErrorColor;
                }
            }

            if (_n4027DataGridView.WorkStartDt == null)
            {
                _errorMessages.Add("必須項目[開始日時＊]が入力されていません。");
                _startDateBackColor = DefaultColor.ErrorColor;
            }

            if (DateTime.Now.AddYears(-1).Date >= _n4027DataGridView.WorkStartDt?.Date
                || _n4027DataGridView.WorkStartDt?.Date > _systemDate.Date)
            {
                _errorMessages.Add("日付項目[開始日時＊]が正しくありません。");
                _startDateBackColor = DefaultColor.ErrorColor;
            }

            if (_n4027DataGridView.Etd == null)
            {
                _errorMessages.Add("必須項目[終了日時＊]が入力されていません。");
                _endDateBackColor = DefaultColor.ErrorColor;
            }

            if (_n4027DataGridView.WorkStartDt?.Date > _n4027DataGridView.Etd?.Date
                || _n4027DataGridView.Etd?.Date > _systemDate.Date)
            {
                _errorMessages.Add("日付項目[終了日時＊]が正しくありません。");
                _endDateBackColor = DefaultColor.ErrorColor;
            }

            var eda = string.IsNullOrWhiteSpace(_n4027DataGridView.Eda) ? 0 : Convert.ToInt32(_n4027DataGridView.Eda);

            if (eda < 0 || eda > 9)
            {
                _errorMessages.Add("[船卸港＊]は1桁のみ設定してください。");
                _edaBackColor = DefaultColor.ErrorColor;
            }

            if (string.IsNullOrWhiteSpace(_n4027DataGridView.BondedAreaCd) && string.IsNullOrWhiteSpace(_n4027DataGridView.BerthCdName))
            {
                _errorMessages.Add("必須項目[船卸場所]が入力されていません。");
                _bondedAreaCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[バース]が入力されていません。");
                _berthCdBackColor = DefaultColor.ErrorColor;
            }

            if (string.IsNullOrWhiteSpace(_n4027DataGridView.Dcn))
            {
                _errorMessages.Add("必須項目[卸リスト併せ表示＊]が入力されていません。");
                _dcnBackColor = DefaultColor.ErrorColor;
            }
        }

        private void ResetInputBackColor()
        {
            _bondedAreaCdBackColor = DefaultColor.BackgroundColor;
            _startDateBackColor = DefaultColor.BackgroundColor;
            _endDateBackColor = DefaultColor.BackgroundColor;
            _endTimeBackColor = DefaultColor.BackColor;
            _berthCdBackColor = DefaultColor.BackColor;
            _dcnBackColor = DefaultColor.BackColor;
            _edaBackColor = DefaultColor.BackColor;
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

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
                    _isDisableItem = true;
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

        private async Task NextBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPgNo++;
                SetPageBtnEnable();
                SetStartRowIndex();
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
                SetStartRowIndex();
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
                SetStartRowIndex();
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
                SetStartRowIndex();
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

        private void SetInitSrno()
        {
            if (_currentPgNo < 1)
                _currentPgNo = 1;

            if (_currentPgNo > _totalPgCnt)
                _currentPgNo = _totalPgCnt;

            _srno = (_currentPgNo - 1) * _pageSize;
        }

        private void SetStartRowIndex()
        {
            _startIndex = (_currentPgNo - 1) * _pageSize;
        }

        private async Task StartDate_OnChangeAsync(ChangeEventArgs e)
        {
            _startDateTextColor = DefaultColor.DateEmptyTextColor;
            _n4027DataGridView.WorkStartDt = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4027DataGridView.WorkStartDt = Convert.ToDateTime(e.Value);
            _startDateTextColor = DefaultColor.TextColor;
        }

        private async Task EtdDate_OnChangeAsync(ChangeEventArgs e)
        {
            _endDateTextColor = DefaultColor.DateEmptyTextColor;
            _n4027DataGridView.Etd = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4027DataGridView.Etd = Convert.ToDateTime(e.Value);
            _endDateTextColor = DefaultColor.TextColor;
        }

        private async Task EtmTime_OnChangeAsync(ChangeEventArgs e)
        {
            _endTimeTextColor = DefaultColor.DateEmptyTextColor;
            _n4027DataGridView.Etm = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4027DataGridView.Etm = Convert.ToDateTime(e.Value);
            _endTimeTextColor = DefaultColor.TextColor;
        }

        private async Task StmTime_OnChangeAsync(ChangeEventArgs e)
        {
            _startTimeTextColor = DefaultColor.DateEmptyTextColor;
            _n4027DataGridView.Stm = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4027DataGridView.Stm = Convert.ToDateTime(e.Value);
            _startTimeTextColor = DefaultColor.TextColor;
        }
    }
}
