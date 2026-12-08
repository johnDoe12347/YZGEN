using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;

namespace MS_WEB.Pages.GT004
{
    public partial class GT004 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.GT004;

        public FunctionCode FunctionCode => FunctionCode.Gate;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstDamageQueryService MstDamageQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IGateOutWorkConfirmTransactionService GateOutWorkConfirmTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMsmImdgUnQueryService MsmImdgUnQueryService { get; set; } = null!;
        [Inject]
        public ILogger<GT004> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<GT004FgContainerDamage> _fgImportContainerDamageList = new();
        private List<string> _errorMessageList = new();
        private List<MsmImdgUn> _msmImdgList = new();
        private List<MsmImdgUn> _msmUnList = new();

        private GT004FgGateOutConfirmContainer _fgGateOutConfirmContainer = new();
        private GT004FgChangedContainer _fgChangedContainer = new();

        private string _userName = "";
        private User _user = new();
        private string _inputContainerNo = "";
        private int? _inputPlacardNo;
        private int _noOfplacardPrint;
        private bool _showsModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsContainerDamageRegistModal = false;
        private bool _hidesNewButton = false;
        private bool _hidesReprintButton = true;
        private bool _isSearchProcess = false;
        private bool _isNotError = false;
        private string _errorTitle = "";
        private string _inputContainerNoBackColor;
        private string _inputPlacardNoBackColor;
        private string _inputUserNameBackColor;
        private string _gateRemarkBackColor;
        private string _carrierJpBackColor;
        private string _movementBackColor;
        private string _overTopBackColor;
        private string _overWideLeftBackColor;
        private string _overWideRightBackColor;
        private string _overLengthFrontBackColor;
        private string _overLengthAfterBackColor;
        private string _seal1BackColor;
        private string _seal2BackColor;
        private string _seal3BackColor;
        private string _reseal1BackColor;
        private string _reseal2BackColor;
        private string _reseal3BackColor;

        private ElementReference _focusContainerNo;
        private ElementReference _focusYesContinueButton;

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
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private async Task ShowContainerDamageRegisterScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowContainerDamageRegisterScreenButton_OnClickAsync));
            try
            {
                //チェック
                //コンテナ番号が選択、または特定されていません。

                //ShowPopup
                //引数:ContainerNo、ContainerInfoId
                //他画面呼び出し MS032/ShowContainerDamageRegistScreen

                if (_fgGateOutConfirmContainer.ContainerInfoId == null)
                {
                    //チェック
                    _errorTitle = "エラー";
                    _errorMessageList.Add("コンテナ番号が選択、または特定されていません。");
                    return;
                }

                _showsContainerDamageRegistModal = true;
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowContainerDamageRegisterScreenButton_OnClickAsync));
        }

        /// <summary>
        /// クリアボタン(コンテナ番号)
        /// </summary>
        private async Task ClearContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ClearContainerButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    ClearSearchArea1();
                    ClearSearchArea2();
                    ClearBasicInfoArea();
                    ClearContainerDetailArea();
                });
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ClearContainerButton_OnClickAsync));
        }

        /// <summary>
        /// 照会ボタン(コンテナ番号)
        /// </summary>
        private async Task InquireContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireContainerButton_OnClickAsync));
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;
                _isNotError = false;

                ClearSearchArea2();
                ClearBasicInfoArea();
                ClearContainerDetailArea();

                _inputContainerNoBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(_inputContainerNo))
                {
                    //チェック
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。");
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    return;
                }

                if (!_inputContainerNo.MatchesCheckDigitFormat())
                    throw new ArgumentException();

                await InquireGateOutContainerAsync();

                if (_errorMessageList.Any())
                    return;

                _isSearchProcess = false;
            }
            catch (ArgumentException)
            {
                _errorTitle = "警告";
                _errorMessageList.Add(string.Format("入力されたコンテナ番号 [{0}] のチェックディジットが一致しません。処理を継続しますか。", _inputContainerNo));
                _isNotError = true;

                await Task.Delay(500);
                StateHasChanged();
                await _focusYesContinueButton.FocusAsync();

                return;
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquireContainerButton_OnClickAsync));
        }

        private async Task CloseContinueModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseContinueModalButton_OnClickAsync));
            try
            {
                _isNotError = false;
                _isSearchProcess = false;
                _errorTitle = "";

                if (_errorMessageList.Any())
                    _errorMessageList.Clear();

                await Task.Delay(500);
                StateHasChanged();
                await _focusContainerNo.FocusAsync();
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseContinueModalButton_OnClickAsync));
        }

        private async Task YesContinueButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesContinueButton_OnClickAsync));
            try
            {
                _errorMessageList.Clear();
                _isNotError = false;
                _errorTitle = "";

                await InquireGateOutContainerAsync();

                if (_errorMessageList.Any())
                    return;

                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesContinueButton_OnClickAsync));
        }

        /// <summary>
        /// クリアボタン(プラカード番号)
        /// </summary>
        private async Task ClearPlacardButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ClearPlacardButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    ClearSearchArea1();
                    ClearSearchArea2();
                    ClearBasicInfoArea();
                    ClearContainerDetailArea();
                });
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ClearPlacardButton_OnClickAsync));
        }

        /// <summary>
        /// 照会ボタン(コンテナ番号)
        /// </summary>
        private async Task InquirePlacardButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquirePlacardButton_OnClickAsync));
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;

                ClearSearchArea1();
                ClearBasicInfoArea();
                ClearContainerDetailArea();

                _inputPlacardNoBackColor = DefaultColor.BackColor;

                if (_inputPlacardNo == null)
                {
                    //チェック
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。");
                    _inputPlacardNoBackColor = DefaultColor.ErrorColor;
                    return;
                }

                await InquireByPlacardAsync();

                if (_errorMessageList.Any())
                    return;

                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquirePlacardButton_OnClickAsync));
        }

        /// <summary>
        /// 引取り実績削除ボタン
        /// </summary>
        private async Task ChangeContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ChangeContainerButton_OnClickAsync));
            try
            {
                //todo: 処理実装
                _fgChangedContainer.ContainerInfoId = _fgGateOutConfirmContainer.ContainerInfoId;
                _fgChangedContainer.ContainerNo = _fgGateOutConfirmContainer.ContainerNo;
                _fgChangedContainer.PlacardNo = _fgGateOutConfirmContainer.PlacardNo;
                _fgChangedContainer.ContainerSize = _fgGateOutConfirmContainer.ContainerSize;
                _fgChangedContainer.ContainerType = _fgGateOutConfirmContainer.ContainerType;
                _fgChangedContainer.ContainerHeight = _fgGateOutConfirmContainer.ContainerHeight;
                _fgChangedContainer.UserNm = _fgGateOutConfirmContainer.UserNm;
                _fgChangedContainer.LastUpdatedByCd = _userName;

                _showsModal = true;
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ChangeContainerButton_OnClickAsync));
        }

        /// <summary>
        /// 保存ボタン
        /// </summary>
        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                await ValidateSingleItemSaveAsync();

                if (_errorMessageList.Any())
                    return;

                //確認画面表示
                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveButton_OnClickAsync));
        }

        private async ValueTask ValidateSingleItemSaveAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateSingleItemSaveAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputError();

                //todo: チェックすべき項目
                if (!_fgGateOutConfirmContainer.ContainerNo.MatchesContainerNoFormat())
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「コンテナNO」が選択されていません。");
                }

                if (!_fgGateOutConfirmContainer.GateRemark.MatchesGateRemarksFormat())
                {
                    _gateRemarkBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「REMARKS(ゲートアウト)」は80文字以下で入力してください。");
                }

                if (!HasErrorInSealValidation())
                    _errorMessageList.Add("「SEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");

                if (!HasErrorInResealValidation())
                    _errorMessageList.Add("「RESEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");

                if (!_fgGateOutConfirmContainer.OverTop.MatchesOverTopFormat())
                {
                    _overTopBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/H」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgGateOutConfirmContainer.OverWideLeft.MatchesOverWideLeftFormat())
                {
                    _overWideLeftBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/W左」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgGateOutConfirmContainer.OverWideRight.MatchesOverWideRightFormat())
                {
                    _overWideRightBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/W右」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgGateOutConfirmContainer.OverLengthFront.MatchesOverLengthFrontFormat())
                {
                    _overLengthFrontBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/L前」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgGateOutConfirmContainer.OverLengthAfter.MatchesOverLengthAfterFormat())
                {
                    _overLengthAfterBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/L後」は0以上99999以下の整数(半角)で入力してください。");
                }

                //チェック例
                if (!_fgGateOutConfirmContainer.UserNm.MatchesCommonAlphanumericSpaceFormat(30, true))
                {
                    _inputUserNameBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「担当者」は30文字以下で入力してください。");
                }

                if (_errorMessageList.Any())
                    _errorTitle = "エラー";

            }
            catch (Exception ex)
            {
                //データが見つかりません。
                ClearBasicInfoArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateSingleItemSaveAsync));
        }

        /// <summary>
        /// EIR再印刷ボタン
        /// </summary>
        private async Task ReprintEirButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ReprintEirButton_OnClickAsync));
            try
            {
                //todo: 処理実装
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ReprintEirButton_OnClickAsync));
        }

        private void ClearSearchArea1()
        {
            _inputContainerNo = "";
        }

        private void ClearSearchArea2()
        {
            _inputPlacardNo = null;
        }

        private void ClearBasicInfoArea()
        {
            //todo: 処理実装
            _fgGateOutConfirmContainer = new();
        }

        private void ClearContainerDetailArea()
        {
            //todo: 処理実装
            _fgImportContainerDamageList.Clear();
        }

        private async Task InquireGateOutContainerAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireGateOutContainerAsync));
            try
            {
               
            }
            catch (Exception ex)
            {
                //データが見つかりません。
                ClearBasicInfoArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquireGateOutContainerAsync));
        }

        private async Task InquireByPlacardAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireByPlacardAsync));
            try
            {
                
            }
            catch (Exception ex)
            {
                //データが見つかりません。
                ClearBasicInfoArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquireByPlacardAsync));
        }

        private async Task LoadFlexGridDamageAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadFlexGridDamageAsync));
            try
            {
                if (_fgGateOutConfirmContainer == null)
                    return;

                await GetFgGateOutContainerDamageAsync();
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadFlexGridDamageAsync));
        }

        private async Task GetFgGateOutContainerDamageAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(GetFgGateOutContainerDamageAsync));
            try
            {

            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(GetFgGateOutContainerDamageAsync));
        }

        private async Task SaveChangedContainerAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveChangedContainerAsync));
            try
            {

            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveChangedContainerAsync));
        }

        /// <summary>
        /// 閉じるボタンまたは「いいえ」ボタン
        /// </summary>
        /// <returns></returns>
        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsModal = false;
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _errorTitle = "エラー";
                    _isSearchProcess = false;
                    _errorMessageList.Clear();
                });
            }
            catch (Exception ex)
            {
                _isSearchProcess = false;
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async Task NoButton_OnClickAsync()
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
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NoButton_OnClickAsync));
        }

        /// <summary>
        /// 「はい」ボタン
        /// </summary>
        /// <returns></returns>
        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                // 登録処理
                await RegisterGateOutContainerAsync();
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                _showsConfirmationModal = false;
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private async Task RegisterGateOutContainerAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RegisterGateOutContainerAsync));
            try
            {
                
            }
            catch (InvalidOperationException ex)
            {
                Logger.WriteExpectedExceptionOccured(ex);
                _errorMessageList.Add(ex.Message);
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(RegisterGateOutContainerAsync));
        }

        private async Task NewOrReprint_OnChangeAsync(int value)
        {
            Logger.WriteMethodStarted(_userName, nameof(NewOrReprint_OnChangeAsync));
            try
            {
                await Task.Run(() =>
                {
                    if (value == 0)
                    {
                        _hidesNewButton = false;
                        _hidesReprintButton = true;
                    }
                    else
                    {
                        _hidesNewButton = true;
                        _hidesReprintButton = false;
                    }
                });
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NewOrReprint_OnChangeAsync));
        }

        private bool HasErrorInSealValidation()
        {
            bool result = true;

            if (!_fgGateOutConfirmContainer.Seal1.MatchesSealFormat())
            {
                _seal1BackColor = DefaultColor.ErrorColor;
                result = false;
            }

            if (!_fgGateOutConfirmContainer.Seal2.MatchesSealFormat())
            {
                _seal2BackColor = DefaultColor.ErrorColor;
                result = false;
            }

            if (!_fgGateOutConfirmContainer.Seal3.MatchesSealFormat())
            {
                _seal3BackColor = DefaultColor.ErrorColor;
                result = false;
            }

            return result;
        }

        private void ResetInputError()
        {
            _inputContainerNoBackColor = DefaultColor.BackColor;
            _inputPlacardNoBackColor = DefaultColor.BackColor;
            _gateRemarkBackColor = DefaultColor.BackColor;
            _overTopBackColor = DefaultColor.BackColor;
            _overWideLeftBackColor = DefaultColor.BackColor;
            _overWideRightBackColor = DefaultColor.BackColor;
            _overLengthFrontBackColor = DefaultColor.BackColor;
            _overLengthAfterBackColor = DefaultColor.BackColor;
            _seal1BackColor = DefaultColor.BackColor;
            _seal2BackColor = DefaultColor.BackColor;
            _seal3BackColor = DefaultColor.BackColor;
            _reseal1BackColor = DefaultColor.BackColor;
            _reseal2BackColor = DefaultColor.BackColor;
            _reseal3BackColor = DefaultColor.BackColor;
            _inputUserNameBackColor = DefaultColor.BackColor;
        }

        private bool HasErrorInResealValidation()
        {
            bool result = true;

            if (!_fgGateOutConfirmContainer.Reseal1.MatchesResealFormat())
            {
                _reseal1BackColor = DefaultColor.ErrorColor;
                result = false;
            }

            if (!_fgGateOutConfirmContainer.Reseal2.MatchesResealFormat())
            {
                _reseal2BackColor = DefaultColor.ErrorColor;
                result = false;
            }

            if (!_fgGateOutConfirmContainer.Reseal3.MatchesResealFormat())
            {
                _reseal3BackColor = DefaultColor.ErrorColor;
                result = false;
            }

            return result;
        }
    }
}
