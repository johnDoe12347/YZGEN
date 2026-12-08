using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.MS001;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.N4061
{
    public partial class N4061 : ComponentBase
    {
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IFtrTransactionService FtrTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<N4061> Logger { get; set; } = null!;

        [Parameter]
        public List<FtrParamClass> FtrParamDataList { get; set; } = new List<FtrParamClass>();
        private List<FtrParamClass> FtrDataList { get; set; } = new List<FtrParamClass>();
        [Parameter]
        public string ProcessType { get; set; } = "C";//C：コンテナ番号単位（初期値／固定）
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }
        [Parameter]
        public List<MstContainer> FtrParamMstContainerList { get; set; } = new List<MstContainer>();
        [Parameter]
        public List<MstBl> FtrParamMstBlList { get; set; } = new List<MstBl>();

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<string> _errorMessageList = new();

        private User _user = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _sendDate = string.Empty;//送信日付
        private string _isDisplayName = "非表示　▲";
        private string _lblsrno => (_srno + 1).ToString("D2");

        private int _currentPgNo = 1;
        private int _totalPgCnt = 1;
        private int _pageSize = 1;
        private int _srno = 0;

        private bool _showPrevious = false;
        private bool _showFirst = false;
        private bool _showNext = true;
        private bool _showLast = true;
        private bool _isContainerListShown = true;//コンテナリストの表示／非表示
        private bool _isSendBtnDisable = false;//送信ボタンの活性／非活性
        private bool _showsConfirmMessageModal = false;
        private bool _showsSentMessageModal = false;
        #region　初期表示

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();

                //ページ数計算
                _pageSize = 40;
                _totalPgCnt = (FtrParamDataList.Count + _pageSize - 1) / _pageSize;

                SetPageBtnEnable();

                //必須項目が全てセットされている場合にボタンをアクティブ化する。
                _isSendBtnDisable = HasRequired();

                //画面に表示するデータバインド
                FormDataBind();

                HideAllMessagePopup();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        /// <summary>
        /// 画面に表示するデータバインド
        /// </summary>
        private void FormDataBind()
        {
            FtrDataList = new List<FtrParamClass>(FtrParamDataList);
            //ページサイズ数により画面表示リストに空行を追加する。
            var BlankRecords = Enumerable.Range(FtrDataList.Count, (_totalPgCnt * _pageSize) - FtrDataList.Count)
                .Select(i => new FtrParamClass())
                .ToList();
            FtrDataList.AddRange(BlankRecords);
        }

        /// <summary>
        /// 必須項目チェック
        /// </summary>
        /// <returns></returns>
        private bool HasRequired()
        {
            //以下の項目にデータが設定されているかチェック
            //①処理識別
            //②コンテナ番号
            //③フリータイム日付
            bool required = true;
            if (!string.IsNullOrEmpty(ProcessType) &&
                (FtrParamDataList.Where(val =>
                    string.IsNullOrEmpty(val.ContainerNo) || string.IsNullOrEmpty(val.FreetimeTo)
                ).Count() == 0)
            )
            {
                required = false;
            }

            //TODO : 入力チェック仕様
            //必須項目[％]が入力されていません。？？？

            return required;
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        #endregion

        /// <summary>
        /// コンテナリストの表示／非表示切替
        /// </summary>
        protected void ShowContainerList_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _isContainerListShown = !_isContainerListShown;

                if (_isContainerListShown)
                    _isDisplayName = "非表示　▲";
                else
                    _isDisplayName = "表示　▼";
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        #region ページング

        /// <summary>
        /// 行番号の初期化
        /// </summary>
        private void SetInitSrno()
        {
            if (_currentPgNo < 1)
                _currentPgNo = 1;

            if (_currentPgNo > _totalPgCnt)
                _currentPgNo = _totalPgCnt;

            _srno = (_currentPgNo - 1) * _pageSize;
        }

        /// <summary>
        /// 最初のページに移動
        /// </summary>
        private void MoveToFirst_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPgNo = 1;
                SetPageBtnEnable();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        /// <summary>
        /// 前のページに移動
        /// </summary>
        private void MoveToPrevious_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPgNo--;
                SetPageBtnEnable();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        /// <summary>
        /// 次のページに移動
        /// </summary>
        private void MoveToNext_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPgNo++;
                SetPageBtnEnable();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        /// <summary>
        /// 最後のページに移動
        /// </summary>
        private void MoveToLast_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPgNo = _totalPgCnt;
                SetPageBtnEnable();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        /// <summary>
        /// 現在のページ番号によりページングボタンの活性・非活性
        /// </summary>
        protected void SetPageBtnEnable()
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

        #endregion

        #region 送信処理

        /// <summary>
        /// 送信ボタン押下
        /// </summary>
        private void SendButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (_errorMessageList.Any())
                    return;

                _showsConfirmMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                //送信ボタン押下にて画面データを該当テーブルに出力し、
                //送信要求テーブルにフラグをセットする。
                DateTime currentdt = DateTime.Now;
                var mstNaccsFtr = ConvertToMstNaccsFtr(currentdt);
                await FtrTransactionService.SaveFtrAsync(mstNaccsFtr, FtrParamDataList, FtrParamMstContainerList, FtrParamMstBlList);

                //送信ボタンを非活性にする。
                _isSendBtnDisable = true;

                //処理終了メッセージを表示する。
                _showsSentMessageModal = true;

                StateHasChanged();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        /// <summary>
        /// NACCS送信情報（FTR）のデータタイプに変換
        /// </summary>
        /// <returns></returns>
        public MstNaccsFtr ConvertToMstNaccsFtr(DateTime currentdt)
        {
            return new MstNaccsFtr
            {
                ReqId = 0,//処理要求ID※DB_SEQ
                ReqGroupId = 1,//要求グループID※'1’（初期値）
                OperatorCd = _operatorCd,//港運会社コード※(ログインユーザーの元請コード)：IK,SK,SW,DK,NT
                NaccsCd = "FTR",//業務コード※'FTR’
                Mdc = ProcessType, //処理識別※S：保税地域、船舶、航海番号単位・C：コンテナ番号単位・B：Ｂ／Ｌ番号単位
                CnrCount = FtrParamDataList.Count(),//コンテナ本数
                //TODO : BlCount = ??? //B/L件数
                LastUpdatedByCd = "FTR_UI",//最終更新ユーザー※'FTR_UI’
                CreateDt = currentdt,//作成日時※システム日時
                UpdateDt = currentdt,//更新日時※システム日時
            };
        }

        #endregion

        #region 画面・ポップアップの閉じる処理

        /// <summary>
        /// 終了ボタン押下
        /// </summary>
        private void CloseButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                HideAllMessagePopup();

                //ダイアログを閉じる。
                CancelButtonCallBack.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        /// <summary>
        /// 確認ポップアップの「ｘ」・「NO」ボタン押下
        /// </summary>
        private void CloseConfirmMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                HideAllMessagePopup();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        /// <summary>
        /// 処理終了ポップアップの「ｘ」・「OK」ボタン押下
        /// </summary>
        private void CloseSentMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _sendDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                HideAllMessagePopup();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        /// <summary>
        /// エラーポップアップの「ｘ」・「OK」ボタン押下
        /// </summary>
        private void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                HideAllMessagePopup();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        /// <summary>
        /// 全てのポップアップを閉じる。
        /// </summary>
        private void HideAllMessagePopup()
        {
            _errorMessageList.Clear();
            _showsSentMessageModal = false;
            _showsConfirmMessageModal = false;
        }

        #endregion
    }
}
