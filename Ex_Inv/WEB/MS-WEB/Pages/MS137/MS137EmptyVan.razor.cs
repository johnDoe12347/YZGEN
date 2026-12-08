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
    public partial class MS137EmptyVan : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS137;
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
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS137EmptyVan> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<FgEmptyVanContainerDamage> _fgImportContainerDamageList = new();
        private List<string> _errorMessageList = new();

        private FgEmptyVanContainer _fgEmptyVanContainer = new();
        private FgChangeEmptyVanContainer _fgChangeEmptyVanContainer = new();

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

                if (_fgEmptyVanContainer.ContainerInfoId == null)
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

                await InquireEmptyVanContainerAsync();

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

                await InquireEmptyVanPlacardAsync();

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
        private async Task ChangeEmptyVanButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ChangeEmptyVanButton_OnClickAsync));
            try
            {
                //todo: 処理実装
                _fgChangeEmptyVanContainer.ContainerInfoId = _fgEmptyVanContainer.ContainerInfoId;
                _fgChangeEmptyVanContainer.ContainerNo = _fgEmptyVanContainer.ContainerNo;
                _fgChangeEmptyVanContainer.PlacardNo = _fgEmptyVanContainer.PlacardNo;
                _fgChangeEmptyVanContainer.ContainerSize = _fgEmptyVanContainer.ContainerSize;
                _fgChangeEmptyVanContainer.ContainerType = _fgEmptyVanContainer.ContainerType;
                _fgChangeEmptyVanContainer.ContainerHeight = _fgEmptyVanContainer.ContainerHeight;
                _fgChangeEmptyVanContainer.UserNm = _fgEmptyVanContainer.UserNm;

                _showsModal = true;
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ChangeEmptyVanButton_OnClickAsync));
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
                if (!_fgEmptyVanContainer.ContainerNo.MatchesContainerNoFormat())
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「コンテナNO」が選択されていません。");
                }

                if (!_fgEmptyVanContainer.GateRemark.MatchesGateRemarksFormat())
                {
                    _gateRemarkBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「REMARKS(ゲートアウト)」は80文字以下で入力してください。");
                }

                if (!_fgEmptyVanContainer.CarrierJp.MatchesCarrierJpFormat())
                {
                    _carrierJpBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「運送業者」は50文字以下で入力してください。");
                }

                if (!HasErrorInSealValidation())
                    _errorMessageList.Add("「SEAL」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");

                if (!_fgEmptyVanContainer.OverTop.MatchesOverTopFormat())
                {
                    _overTopBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/H」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgEmptyVanContainer.OverWideLeft.MatchesOverWideLeftFormat())
                {
                    _overWideLeftBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/W左」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgEmptyVanContainer.OverWideRight.MatchesOverWideRightFormat())
                {
                    _overWideRightBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/W右」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgEmptyVanContainer.OverLengthFront.MatchesOverLengthFrontFormat())
                {
                    _overLengthFrontBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/L前」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgEmptyVanContainer.OverLengthAfter.MatchesOverLengthAfterFormat())
                {
                    _overLengthAfterBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/L後」は0以上99999以下の整数(半角)で入力してください。");
                }

                //チェック例
                if (!_fgEmptyVanContainer.UserNm.MatchesCommonAlphanumericSpaceFormat(30, true))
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
            _fgEmptyVanContainer = new();
        }

        private void ClearContainerDetailArea()
        {
            //todo: 処理実装
            _fgImportContainerDamageList.Clear();
        }

        private async Task InquireEmptyVanContainerAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireEmptyVanContainerAsync));
            try
            {
                var isExistingData = false;
                //todo: 処理実装
                var mstContainerList = await MstContainerQueryService.FetchAllContainerListByContainerNoAsync(_inputContainerNo);

                if (!mstContainerList.Any())
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。(コンテナ情報)");
                    Logger.WriteMethodFinished(_userName, nameof(InquireEmptyVanContainerAsync));
                    return;
                }

                foreach(var mstContainer in mstContainerList)
                {
                    var mstBooking = await MstBookingQueryService.FetchByBookingIdAsync(Convert.ToInt32(mstContainer.BookingId));

                    if (mstBooking == null)
                    {
                        continue;
                    }

                    var mstPortSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(Convert.ToInt32(mstContainer.PortScheduleId));
                    var mstDamage = await MstDamageQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                    var yotWorkResult = await YotWorkResultQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);

                    if (yotWorkResult == null)
                    {
                        continue;
                    }

                    var yotEir = await YotEirQueryService.FetchByEirNoAsync(yotWorkResult.EirNo);
                    var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                    var msmCommon = await MsmCommonQueryService.FetchByVentilatorOpeningDivAsync(mstContainer.VentilatorOpeningDiv);
                    var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstBooking.ShippingCd);
                    var msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(mstBooking.VesselCd);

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

                    _fgEmptyVanContainer = new FgEmptyVanContainer(mstContainer, mstBooking, mstPortSchedule, mstDamage, yotWorkResult, yotEir,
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
            Logger.WriteMethodFinished(_userName, nameof(InquireEmptyVanContainerAsync));
        }

        private async Task InquireEmptyVanPlacardAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireEmptyVanPlacardAsync));
            try
            {
                //todo: 処理実装
                var yotWorkResult = await YotWorkResultQueryService.FetchByPlacardNoAsync(Convert.ToInt32(_inputPlacardNo));

                if (yotWorkResult == null)
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("指定コンテナの作業実績データが存在しない");
                    return;
                }

                var mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(Convert.ToInt32(yotWorkResult.ContainerInfoId));

                if (mstContainer == null)
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。(コンテナ情報)");
                    return;
                }

                var mstBooking = await MstBookingQueryService.FetchByBookingIdAsync(Convert.ToInt32(mstContainer.BookingId));

                if (mstBooking == null)
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。(Booking)");
                    Logger.WriteMethodFinished(_userName, nameof(InquireEmptyVanContainerAsync));
                    return;
                }

                var mstPortSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(Convert.ToInt32(mstContainer.PortScheduleId));
                var mstDamage = await MstDamageQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                var yotEir = await YotEirQueryService.FetchByEirNoAsync(yotWorkResult.EirNo);
                var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                var msmCommon = await MsmCommonQueryService.FetchByVentilatorOpeningDivAsync(mstContainer.VentilatorOpeningDiv);
                var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstBooking.ShippingCd);
                var msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(mstBooking.VesselCd);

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

                _fgEmptyVanContainer = new FgEmptyVanContainer(mstContainer, mstBooking, mstPortSchedule, mstDamage, yotWorkResult, yotEir,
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
            Logger.WriteMethodFinished(_userName, nameof(InquireEmptyVanPlacardAsync));
        }

        private async Task LoadFlexGridDamageAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadFlexGridDamageAsync));
            try
            {
                if (_fgEmptyVanContainer == null)
                    return;

                await GetFgEmptyVanContainerDamageAsync();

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

        private async Task GetFgEmptyVanContainerDamageAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(GetFgEmptyVanContainerDamageAsync));
            try
            {
                _fgImportContainerDamageList.Clear();

                //todo: 処理実装
                var damageList = await MstDamageQueryService.FetchInByContainerInfoIdAsync(Convert.ToInt32(_fgEmptyVanContainer.ContainerInfoId));

                foreach (var damage in damageList)
                    _fgImportContainerDamageList.Add(new FgEmptyVanContainerDamage(damage));
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(GetFgEmptyVanContainerDamageAsync));
        }

        private async Task SaveChangeEmptyVanAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveChangeEmptyVanAsync));
            try
            {
                await GateOutWorkConfirmTransactionService.GateOutWorkConfirmChangeEmptyVanOutAsync(_fgChangeEmptyVanContainer);

                _showsModal = false;
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveChangeEmptyVanAsync));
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
                await RegisterEmptyVanAsync();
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

        private async Task RegisterEmptyVanAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RegisterEmptyVanAsync));
            try
            {
                //todo: 必要な引数を追加して処理実装
                _fgEmptyVanContainer.LastUpdatedByCd = _userName;

                await GateOutWorkConfirmTransactionService.GateOutWorkConfirmEmptyVanOutAsync(_fgEmptyVanContainer);

                //成功時に画面クリア
                ClearSearchArea1();
                ClearSearchArea2();
                ClearBasicInfoArea();
                ClearContainerDetailArea();

                _showsSavedMessageModal = true;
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
            Logger.WriteMethodFinished(_userName, nameof(RegisterEmptyVanAsync));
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

            if (!_fgEmptyVanContainer.Seal1.MatchesSealFormat())
            {
                _seal1BackColor = DefaultColor.ErrorColor;
                result = false;
            }

            if (!_fgEmptyVanContainer.Seal2.MatchesSealFormat())
            {
                _seal2BackColor = DefaultColor.ErrorColor;
                result = false;
            }

            if (!_fgEmptyVanContainer.Seal3.MatchesSealFormat())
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
    }
}
