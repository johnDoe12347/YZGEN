using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;

namespace MS_WEB.Pages.MS137
{
    public partial class MS137Import : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS137;
        public FunctionCode FunctionCode => FunctionCode.Gate;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstDamageQueryService MstDamageQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IGateOutWorkConfirmTransactionService GateOutWorkConfirmTransactionService { get; set; } = null!;
        [Inject]
        public IYotEirQueryService YotEirQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmImdgUnQueryService MsmImdgUnQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS137Import> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<FgImportContainerDamage> _fgImportContainerDamageList = new();
        private List<string> _errorMessageList = new();
        private List<MsmImdgUn> _msmImdgList = new();
        private List<MsmImdgUn> _msmUnList = new();

        private FgImportContainer _fgImportContainer = new();

        private string _userName = "";
        private User _user = new();
        private string _inputContainerNo = "";
        private int? _inputPlacardNo;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsContainerDamageRegistModal = false;
        private bool _hidesNewButton = false;
        private bool _hidesReprintButton = true;
        private bool _isSearchProcess = false;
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
                _msmImdgList = await MsmImdgUnQueryService.FetchImdgAsync();
                _msmUnList = await MsmImdgUnQueryService.FetchUnAsync();
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        /// <summary>
        /// コンテナダメージ登録ボタン
        /// </summary>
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

                if (_fgImportContainer.ContainerInfoId == null)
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

                await InquireImportContainerAsync();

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
            Logger.WriteMethodFinished(_userName, nameof(InquireContainerButton_OnClickAsync));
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
        /// 照会ボタン(プラカード番号)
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

                await InquireImportPlacardAsync();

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
                if (!_fgImportContainer.ContainerNo.MatchesContainerNoFormat())
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("データが見つかりません。");
                }

                if (!_fgImportContainer.GateRemark.MatchesGateRemarksFormat())
                {
                    _gateRemarkBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「REMARKS(ゲートアウト)」は80文字以下で入力してください。");
                }

                if (!_fgImportContainer.CarrierJp.MatchesCarrierJpFormat())
                {
                    _carrierJpBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「運送業者」は50文字以下で入力してください。");
                }

                if (!_fgImportContainer.Movement.MatchesMovementFormat())
                {
                    _movementBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「運送先」は30文字以下で入力してください。");
                }

                if (!HasErrorInSealValidation())
                    _errorMessageList.Add("「SEAL」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");

                if (!HasErrorInResealValidation())
                    _errorMessageList.Add("「RESEAL」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");

                if (!_fgImportContainer.OverTop.MatchesOverTopFormat())
                {
                    _overTopBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/H」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgImportContainer.OverWideLeft.MatchesOverWideLeftFormat())
                {
                    _overWideLeftBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/W左」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgImportContainer.OverWideRight.MatchesOverWideRightFormat())
                {
                    _overWideRightBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/W右」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgImportContainer.OverLengthFront.MatchesOverLengthFrontFormat())
                {
                    _overLengthFrontBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/L前」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgImportContainer.OverLengthAfter.MatchesOverLengthAfterFormat())
                {
                    _overLengthAfterBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/L後」は0以上99999以下の整数(半角)で入力してください。");
                }

                //チェック例
                if (!_fgImportContainer.UserNm.MatchesCommonAlphanumericSpaceFormat(30, true))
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
                //todo: 他画面呼び出し MS137/ShowGateInDetailReprintScreen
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
            _fgImportContainer = new();
        }

        private void ClearContainerDetailArea()
        {
            //todo: 処理実装
            _fgImportContainerDamageList.Clear();

        }

        private async Task InquireImportContainerAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireImportContainerAsync));
            try
            {
                var isExistingData = false;
                //todo: 処理実装
                var mstContainerList = await MstContainerQueryService.FetchAllContainerListByContainerNoAsync(_inputContainerNo);

                if (!mstContainerList.Any())
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。(コンテナ情報)");
                    Logger.WriteMethodFinished(_userName, nameof(InquireImportContainerAsync));
                    return;
                }
                foreach (var mstContainer in mstContainerList)
                {
                    var mstBl = mstContainer.Bls.FirstOrDefault();
                    if (mstBl == null)
                    {
                        continue;
                        //_errorTitle = "エラー";
                        //_errorMessageList.Add("データが見つかりません。(BL情報)");
                        //Logger.WriteMethodFinished(_userName, nameof(InquireImportContainerAsync));
                        //return;
                    }

                    var mstPortSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(Convert.ToInt32(mstContainer.PortScheduleId));

                    var mstDamage = await MstDamageQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);

                    var yotWorkResult = await YotWorkResultQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);

                    if (yotWorkResult == null)
                    {
                        continue;
                        //_errorTitle = "エラー";
                        //_errorMessageList.Add("指定コンテナの作業実績データが存在しません。");
                        //Logger.WriteMethodFinished(_userName, nameof(InquireImportContainerAsync));
                        //return;
                    }

                    var yotEir = await YotEirQueryService.FetchByEirNoAsync(yotWorkResult.EirNo);

                    var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);

                    var msmCommon = await MsmCommonQueryService.FetchByVentilatorOpeningDivAsync(mstContainer.VentilatorOpeningDiv);

                    var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstBl.ShippingCd);

                    var msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(mstBl.VesselCd);

                    if (yotEir == null)
                        yotEir = new YotEir();

                    if (mstPortSchedule == null)
                        mstPortSchedule = new MstPortschedule();

                    if (mstDamage == null)
                        mstDamage = new MstDamage();

                    if (mstPermission == null)
                        mstPermission = new MstPermission();

                    if (msmCommon == null)
                        msmCommon = new MsmCommon();

                    if (msmShippingLine == null)
                        msmShippingLine = new MsmShippingLine();

                    if (msmVessel == null)
                        msmVessel = new MsmVessel();

                    _fgImportContainer = new FgImportContainer(mstContainer, mstBl, mstPortSchedule, mstDamage, yotWorkResult, yotEir,
                        mstPermission, msmCommon, msmShippingLine, msmVessel);

                    await LoadFlexGridDamageAsync();

                    isExistingData = true;
                    break;
                }

                if (isExistingData == false)
                    _errorMessageList.Add("データが見つかりません。");
            }
            catch (Exception ex)
            {
                //データが見つかりません。
                ClearBasicInfoArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquireImportContainerAsync));
        }

        private async Task InquireImportPlacardAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireImportPlacardAsync));
            try
            {
                //todo: 処理実装
                var yotWorkResult = await YotWorkResultQueryService.FetchByPlacardNoAsync(Convert.ToInt32(_inputPlacardNo));

                if (yotWorkResult == null)
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。(プラカード情報)");
                    return;
                }

                var mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(Convert.ToInt32(yotWorkResult.ContainerInfoId));

                if (mstContainer == null)
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。(コンテナ情報)");
                    return;
                }
                var mstBl = mstContainer.Bls.FirstOrDefault();
                if (mstBl == null)
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。(BL情報)");
                    return;
                }

                var mstPortSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(Convert.ToInt32(mstContainer.PortScheduleId));

                var mstDamage = await MstDamageQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);

                var yotEir = await YotEirQueryService.FetchByEirNoAsync(yotWorkResult.EirNo);

                var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);

                var msmCommon = await MsmCommonQueryService.FetchByVentilatorOpeningDivAsync(mstContainer.VentilatorOpeningDiv);

                var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstContainer.ShippingCd);

                var msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(mstContainer.VesselCd);

                if (yotEir == null)
                    yotEir = new YotEir();

                if (mstPortSchedule == null)
                    mstPortSchedule = new MstPortschedule();

                if (mstDamage == null)
                    mstDamage = new MstDamage();

                if (mstPermission == null)
                    mstPermission = new MstPermission();

                if (msmCommon == null)
                    msmCommon = new MsmCommon();

                if (msmShippingLine == null)
                    msmShippingLine = new MsmShippingLine();

                if (msmVessel == null)
                    msmVessel = new MsmVessel();

                _fgImportContainer = new FgImportContainer(mstContainer, mstBl, mstPortSchedule, mstDamage, yotWorkResult, yotEir,
                    mstPermission, msmCommon, msmShippingLine, msmVessel);

                await LoadFlexGridDamageAsync();
            }
            catch (Exception ex)
            {
                //データが見つかりません。
                ClearBasicInfoArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquireImportPlacardAsync));
        }

        private async Task LoadFlexGridDamageAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadFlexGridDamageAsync));
            try
            {
                if (_fgImportContainer == null)
                    return;

                await GetFgImportContainerDamageAsync();

                //if (!_fgImportContainerDamageList.Any())
                //{
                //    // エラー表示
                //    _errorTitle = "エラー";
                //    _errorMessageList.Add("データを取得できませんでした。");
                //}
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadFlexGridDamageAsync));
        }

        private async Task GetFgImportContainerDamageAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(GetFgImportContainerDamageAsync));
            try
            {
                _fgImportContainerDamageList.Clear();

                //todo: 処理実装
                var damageList = await MstDamageQueryService.FetchInByContainerInfoIdAsync(Convert.ToInt32(_fgImportContainer.ContainerInfoId));

                foreach (var damage in damageList)
                    _fgImportContainerDamageList.Add(new FgImportContainerDamage(damage));
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(GetFgImportContainerDamageAsync));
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
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _errorTitle = "";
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
                await RegisterImportAsync();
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

        private async ValueTask RegisterImportAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RegisterImportAsync));
            try
            {
                //todo: 必要な引数を追加して処理実装
                _fgImportContainer.LastUpdatedByCd = _userName;
                await GateOutWorkConfirmTransactionService.GateOutWorkConfirmImportOutAsync(_fgImportContainer);

                //成功時に画面クリア
                ClearSearchArea1();
                ClearSearchArea2();
                ClearBasicInfoArea();
                ClearContainerDetailArea();

                _showsSavedMessageModal = true;
            }
            catch (InvalidOperationException ex)
            {
                _errorTitle = "エラー";
                Logger.WriteExpectedExceptionOccured(ex);
                _errorMessageList.Add(ex.Message);
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(RegisterImportAsync));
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
            Logger.WriteMethodStarted(_userName, nameof(HasErrorInSealValidation));
            bool result = true;
            try
            {
                if (string.IsNullOrWhiteSpace(_fgImportContainer.Seal1) || !_fgImportContainer.Seal1.MatchesSealFormat())
                {
                    _seal1BackColor = DefaultColor.ErrorColor;
                    result = false;
                }

                if (!_fgImportContainer.Seal2.MatchesSealFormat())
                {
                    _seal2BackColor = DefaultColor.ErrorColor;
                    result = false;
                }

                if (!_fgImportContainer.Seal3.MatchesSealFormat())
                {
                    _seal3BackColor = DefaultColor.ErrorColor;
                    result = false;
                }
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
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
                if (!_fgImportContainer.Reseal1.MatchesResealFormat())
                {
                    _reseal1BackColor = DefaultColor.ErrorColor;
                    result = false;
                }

                if (!_fgImportContainer.Reseal2.MatchesResealFormat())
                {
                    _reseal2BackColor = DefaultColor.ErrorColor;
                    result = false;
                }

                if (!_fgImportContainer.Reseal3.MatchesResealFormat())
                {
                    _reseal3BackColor = DefaultColor.ErrorColor;
                    result = false;
                }
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(HasErrorInResealValidation));
            return result;
        }

        private void ResetInputError()
        {
            Logger.WriteMethodStarted(_userName, nameof(ResetInputError));
            try
            {
                _inputContainerNoBackColor = DefaultColor.BackColor;
                _gateRemarkBackColor = DefaultColor.BackColor;
                _carrierJpBackColor = DefaultColor.BackColor;
                _movementBackColor = DefaultColor.BackColor;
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
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ResetInputError));
        }
    }
}