using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS137
{
    public partial class MS137Forwarding : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS137;
        public FunctionCode FunctionCode => FunctionCode.Gate;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstForwardingQueryService MstForwardingQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMstDamageQueryService MstDamageQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IYotEirQueryService YotEirQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IGateOutWorkConfirmTransactionService GateOutWorkConfirmTransactionService { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS137Forwarding> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<FgForwardingContainerStatus> _fgForwardingContainerStatusList = new();
        private List<FGForwardingContainerDamage> _fgForwardingContainerDamageList = new();
        private List<string> _errorMessageList = new();

        private FgForwardingContainer _fgForwardingContainer = new();
        private User _user = new();

        private int? _inputPlacardNo;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsContainerDamageRegistModal = false;
        private bool _hidesNewButton = false;
        private bool _hidesReprintButton = true;
        private bool _isSearchProcess = false;
        private string _errorTitle = "";
        private string _userName = "";
        private string _inputContainerNo = "";
        private string _inputContainerNoBackColor;
        private string _inputPlacardNoBackColor;
        private string _inputUserNameBackColor;
        private string _carrierJpBackColor;
        private string _overTopBackgroundColor;
        private string _overWideLeftBackgroundColor;
        private string _overWideRightBackgroundColor;
        private string _overLengthFrontBackgroundColor;
        private string _overLengthAfterBackgroundColor;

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
            Logger.WriteMethodStarted(_userName, nameof(SetUserInfomationAsync));
            try
            {
                _userName = await authenticationStateTask.GetUserNameAsync();
                _user = await UsersQueryService.FetchByUserName(_userName);
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SetUserInfomationAsync));
        }

        /// <summary>
        /// コンテナダメージ登録ボタン
        /// </summary>
        private async Task ShowContainerDamageRegisterScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowContainerDamageRegisterScreenButton_OnClickAsync));
            try
            {
                if (_fgForwardingContainer.ContainerInfoId == null)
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
                ClearBasicInfoArea();
                ClearContainerDetailArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NewOrReprint_OnChangeAsync));
        }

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
                ClearBasicInfoArea();
                ClearContainerDetailArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ClearContainerButton_OnClickAsync));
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
            _fgForwardingContainer = new();
            _fgForwardingContainerStatusList = new();
        }

        private void ClearContainerDetailArea()
        {
            _fgForwardingContainerDamageList = new();
        }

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

                ResetInputError();

                if (string.IsNullOrWhiteSpace(_inputContainerNo))
                {
                    //チェック
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。");
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    Logger.WriteMethodFinished(_userName, nameof(InquireContainerButton_OnClickAsync));
                    return;
                }

                await InquireForwardingContainerAsync();

                if (_errorMessageList.Any())
                    return;

                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
                ClearBasicInfoArea();
                ClearContainerDetailArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquireContainerButton_OnClickAsync));
        }

        private async ValueTask InquireForwardingContainerAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireForwardingContainerAsync));
            try
            {
                var isExistingData = false;

                var mstContainerList = await MstContainerQueryService.FetchAllContainerListByContainerNoAsync(_inputContainerNo);

                if (!mstContainerList.Any())
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。(コンテナ情報)");
                    Logger.WriteMethodFinished(_userName, nameof(InquireForwardingContainerAsync));
                    return;
                }

                foreach (var mstContainer in mstContainerList)
                {
                    var mstForwarding = await MstForwardingQueryService.FetchByForwardingIdAsync(Convert.ToInt32(mstContainer.ForwardingId));

                    if (mstForwarding == null)
                        continue;

                    var yotWorkResult = await YotWorkResultQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);

                    if (yotWorkResult == null)
                        continue;

                    var mstPortSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(Convert.ToInt32(mstContainer.PortScheduleId));

                    var mstDamage = await MstDamageQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);

                    var yotEir = await YotEirQueryService.FetchByEirNoAsync(yotWorkResult.EirNo);

                    var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);

                    var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstForwarding.ShippingCd);

                    var msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(mstForwarding.VesselCd);

                    var msmTerminal = await MsmTerminalQueryService.FetchByTerminalCdAsync(mstForwarding.ForwardingTo);

                    if (mstPortSchedule == null)
                        mstPortSchedule = new MstPortschedule();

                    if (mstDamage == null)
                        mstDamage = new MstDamage();

                    if (yotEir == null)
                        yotEir = new YotEir();

                    if (mstPermission == null)
                        mstPermission = new MstPermission();

                    if (msmShippingLine == null)
                        msmShippingLine = new MsmShippingLine();

                    if (msmVessel == null)
                        msmVessel = new MsmVessel();

                    if (msmTerminal == null)
                        msmTerminal = new MsmTerminal();

                    _fgForwardingContainer = new FgForwardingContainer(mstContainer, mstForwarding, mstPermission, mstDamage, yotEir,
                         msmShippingLine, msmVessel, msmTerminal);

                    _fgForwardingContainer.LastUpdatedByCd = _userName;

                    await LoadFlexGridDamageAsync();
                    await LoadContainerStatusAsync(mstContainerList);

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
                ClearContainerDetailArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquireForwardingContainerAsync));
        }

        private async ValueTask LoadFlexGridDamageAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadFlexGridDamageAsync));
            try
            {
                if (_fgForwardingContainer == null)
                    return;

                await GetFgForwardingContainerDamageAsync();
            }
            catch (Exception ex)
            {
                ClearBasicInfoArea();
                ClearContainerDetailArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadFlexGridDamageAsync));
        }

        private async ValueTask GetFgForwardingContainerDamageAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(GetFgForwardingContainerDamageAsync));
            try
            {
                _fgForwardingContainerDamageList.Clear();

                //todo: 処理実装
                var damageList = await MstDamageQueryService.FetchInByContainerInfoIdAsync(Convert.ToInt32(_fgForwardingContainer.ContainerInfoId));

                foreach (var damage in damageList)
                    _fgForwardingContainerDamageList.Add(new FGForwardingContainerDamage(damage));
            }
            catch (Exception ex)
            {
                ClearBasicInfoArea();
                ClearContainerDetailArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(GetFgForwardingContainerDamageAsync));
        }

        private async ValueTask LoadContainerStatusAsync(List<MstContainer> mstContainerList)
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadContainerStatusAsync));
            try
            {
                if (_fgForwardingContainer == null)
                    return;

                foreach (var mstContainer in mstContainerList)
                    _fgForwardingContainerStatusList.Add(new FgForwardingContainerStatus(mstContainer));
            }
            catch (Exception ex)
            {
                ClearBasicInfoArea();
                ClearContainerDetailArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadContainerStatusAsync));
        }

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

                ResetInputError();

                if (_inputPlacardNo == null)
                {
                    //チェック
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。");
                    _inputPlacardNoBackColor = DefaultColor.ErrorColor;
                    Logger.WriteMethodFinished(_userName, nameof(InquirePlacardButton_OnClickAsync));
                    return;
                }

                await InquireForwardingPlacardAsync();

                if (_errorMessageList.Any())
                    return;

                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
                ClearBasicInfoArea();
                ClearContainerDetailArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquirePlacardButton_OnClickAsync));
        }

        private async ValueTask InquireForwardingPlacardAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireForwardingPlacardAsync));
            try
            {
                var yotWorkResult = await YotWorkResultQueryService.FetchByPlacardNoAsync(Convert.ToInt32(_inputPlacardNo));

                if (yotWorkResult == null)
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。(プラカード情報)");
                    Logger.WriteMethodFinished(_userName, nameof(InquireForwardingPlacardAsync));
                    return;
                }

                var mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(Convert.ToInt32(yotWorkResult.ContainerInfoId));

                if (mstContainer == null)
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。(コンテナ情報)");
                    Logger.WriteMethodFinished(_userName, nameof(InquireForwardingPlacardAsync));
                    return;
                }

                var mstForwarding = await MstForwardingQueryService.FetchByForwardingIdAsync(Convert.ToInt32(mstContainer.ForwardingId));

                if (mstForwarding == null)
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。(回送情報)");
                    Logger.WriteMethodFinished(_userName, nameof(InquireForwardingPlacardAsync));
                    return;
                }

                var mstPortSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(Convert.ToInt32(mstContainer.PortScheduleId));

                var mstDamage = await MstDamageQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);

                var yotEir = await YotEirQueryService.FetchByEirNoAsync(yotWorkResult.EirNo);

                var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);

                var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstForwarding.ShippingCd);

                var msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(mstForwarding.VesselCd);

                if (mstPortSchedule == null)
                    mstPortSchedule = new MstPortschedule();

                if (mstDamage == null)
                    mstDamage = new MstDamage();

                if (yotEir == null)
                    yotEir = new YotEir();

                if (mstPermission == null)
                    mstPermission = new MstPermission();

                if (msmShippingLine == null)
                    msmShippingLine = new MsmShippingLine();

                if (msmVessel == null)
                    msmVessel = new MsmVessel();

                _fgForwardingContainer = new FgForwardingContainer(mstContainer, mstForwarding, mstPermission, mstDamage, yotEir,
                         msmShippingLine, msmVessel, null);

                _fgForwardingContainer.LastUpdatedByCd = _userName;

                await LoadFlexGridDamageAsync();

                _fgForwardingContainerStatusList.Add(new FgForwardingContainerStatus(mstContainer));
            }
            catch (Exception ex)
            {
                //データが見つかりません。
                ClearBasicInfoArea();
                ClearContainerDetailArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquireForwardingPlacardAsync));
        }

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
                ClearBasicInfoArea();
                ClearContainerDetailArea();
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

                if (!_fgForwardingContainer.ContainerNo.MatchesContainerNoFormat())
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("データが見つかりません。");
                }

                if (!_fgForwardingContainer.CarrierJp.MatchesCarrierJpFormat())
                {
                    _carrierJpBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「運送業者」は50文字以下で入力してください。");
                }

                if (!_fgForwardingContainer.OverTop.MatchesOverTopFormat())
                {
                    _overTopBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/H」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgForwardingContainer.OverWideLeft.MatchesOverWideLeftFormat())
                {
                    _overWideLeftBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/W左」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgForwardingContainer.OverWideRight.MatchesOverWideRightFormat())
                {
                    _overWideRightBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/W右」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgForwardingContainer.OverLengthFront.MatchesOverLengthFrontFormat())
                {
                    _overLengthFrontBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/L前」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgForwardingContainer.OverLengthAfter.MatchesOverLengthAfterFormat())
                {
                    _overLengthAfterBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/L後」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_fgForwardingContainer.LastUpdatedByCd.MatchesCommonAlphanumericSpaceFormat(30, true))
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
                ClearContainerDetailArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateSingleItemSaveAsync));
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
                ClearBasicInfoArea();
                ClearContainerDetailArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NoButton_OnClickAsync));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                await RegisterForwardingAsync();
            }
            catch (Exception ex)
            {
                ClearBasicInfoArea();
                ClearContainerDetailArea();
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

        private async ValueTask RegisterForwardingAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RegisterForwardingAsync));
            try
            {
                //todo: 必要な引数を追加して処理実装
                await GateOutWorkConfirmTransactionService.CreateWorkOutForwardingAsync(_fgForwardingContainer);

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
            Logger.WriteMethodFinished(_userName, nameof(RegisterForwardingAsync));
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _isSearchProcess = false;
                    _errorTitle = "";
                    _errorMessageList.Clear();
                });
            }
            catch (Exception ex)
            {
                _isSearchProcess = false;
                ClearBasicInfoArea();
                ClearContainerDetailArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async Task ReprintEirButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ReprintEirButton_OnClickAsync));
            try
            {
                //todo: 他画面呼び出し MS137/ShowGateInDetailReprintScreen
            }
            catch (Exception ex)
            {
                ClearBasicInfoArea();
                ClearContainerDetailArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ReprintEirButton_OnClickAsync));
        }

        private void ResetInputError()
        {
            Logger.WriteMethodStarted(_userName, nameof(ResetInputError));
            try
            {
                _inputContainerNoBackColor = DefaultColor.BackColor;
                _inputPlacardNoBackColor = DefaultColor.BackColor;
                _carrierJpBackColor = DefaultColor.BackColor;
                _overTopBackgroundColor = DefaultColor.BackColor;
                _overWideLeftBackgroundColor = DefaultColor.BackColor;
                _overWideRightBackgroundColor = DefaultColor.BackColor;
                _overLengthFrontBackgroundColor = DefaultColor.BackColor;
                _overLengthAfterBackgroundColor = DefaultColor.BackColor;
                _inputUserNameBackColor = DefaultColor.BackColor;
            }
            catch (Exception ex)
            {
                ClearBasicInfoArea();
                ClearContainerDetailArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ResetInputError));
        }
    }
}
