using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using MudBlazor;

namespace MS_WEB.Pages.MS129
{
    public partial class MS129Forwarding : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS129;
        public FunctionCode FunctionCode => FunctionCode.Gate;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstForwardingQueryService MstForwardingQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMstDamageQueryService MstDamageQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkScheduleQueryService YotWorkScheduleQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IYotEirQueryService YotEirQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IGateInWorkCreateTransactionService GateInWorkCreateTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS129Forwarding> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<FGForwardingContainerInfo> _fgForwardingContainerInfoList = new();
        private List<FGForwardingContainerDamage> _fgForwardingContainerDamageList = new();
        private List<MsmCommon> _msmCommonList = new();
        private List<string> _errorMessageList = new();

        private FGForwardingContainerInfo _selectedForwardingContainer = null;
        private FGForwardingInquireInfo _fgForwardingInquireInfo = new();
        private FGForwardingContainerInfo _fgForwardingContainerInfo = new();
        private SelectForwardingContainer _selectForwardingContainer = new();
        private User _user = new();

        private string _errorTitle = "";
        private string _userName = "";
        private string _inputContainerNo = "";
        private string _inputForwardingNo = "";
        private string _inputContainerNoBackColor;
        private string _inputCarrierJpBackColor;
        private string _inputUserNmBackColor;
        private string _inputOverTopBackgroundColor;
        private string _inputOverWideLeftBackgroundColor;
        private string _inputOverWideRightBackgroundColor;
        private string _inputOverLengthFrontBackgroundColor;
        private string _inputOverLengthAfterBackgroundColor;

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isSearchProcess = false;
        private bool _hidesNewButton = false;
        private bool _hidesForwardingNumberPlacard1 = true;
        private bool _hidesReprintButton = true;
        private bool _showsContainerDamageRegistModal = false;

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

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                _msmCommonList = await MsmCommonQueryService.FetchRankCdAsync();
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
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
                if (_selectForwardingContainer.ContainerInfoId == 0)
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
                    _msmCommonList = new();
                });
                _msmCommonList = await MsmCommonQueryService.FetchRankCdAsync();
            }
            catch (Exception ex)
            {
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
            _inputForwardingNo = "";
        }

        private void ClearBasicInfoArea()
        {
            _fgForwardingContainerInfoList = new();
            _fgForwardingInquireInfo = new();
            _selectForwardingContainer = new();
            _selectedForwardingContainer = null;
        }

        private void ClearForwardingContainerArea()
        {
            _selectForwardingContainer = new();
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

                _inputContainerNoBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(_inputContainerNo))
                {
                    //チェック
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。");
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    return;
                }

                await InquireForwardingContainerAsync();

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

        private async ValueTask InquireForwardingContainerAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireForwardingContainerAsync));
            try
            {
                var isExistingData = false;
                var mstContainerlist = await MstContainerQueryService.FetchInManagementByContainerNoAsync(_inputContainerNo);

                if (!mstContainerlist.Any())
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。(コンテナ情報)");
                    Logger.WriteMethodFinished(_userName, nameof(InquireForwardingContainerAsync));
                    return;
                }

                foreach (var mstContainer in mstContainerlist)
                {
                    var mstForwarding = await MstForwardingQueryService.FetchByForwardingIdAsync(Convert.ToInt32(mstContainer.ForwardingId));

                    if (mstForwarding == null)
                        continue;

                    var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstForwarding.ShippingCd);
                    var msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(mstForwarding.VesselCd);

                    if (msmShippingLine == null)
                        msmShippingLine = new MsmShippingLine();

                    if (msmVessel == null)
                        msmVessel = new MsmVessel();

                    _fgForwardingInquireInfo = new FGForwardingInquireInfo(mstForwarding, msmShippingLine, msmVessel);

                    await CreateForwardingContainerList(_inputContainerNo, 0);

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
            Logger.WriteMethodFinished(_userName, nameof(InquireForwardingContainerAsync));
        }

        private async ValueTask CreateForwardingContainerList(string _inputContainerNo, int forwardingId)
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateForwardingContainerList));
            try
            {
                var _mstContainerList = await MstContainerQueryService.FetchByForwardingIdAndContainerNoAsync(_inputContainerNo, forwardingId);
                var forwardingContainerList = new List<MstContainer>();

                if (!_mstContainerList.Any())
                {
                    _errorMessageList.Add("データを取得できませんでした。(コンテナ情報)");
                    Logger.WriteMethodFinished(_userName, nameof(CreateForwardingContainerList));
                    return;
                }

                foreach (var mstContainer in _mstContainerList)
                {
                    var isYotWorkScheduleExit = await YotWorkScheduleQueryService.IsUsingSameForwardingContainerAsync(mstContainer.ContainerInfoId);

                    if (isYotWorkScheduleExit)
                        continue;

                    var isYotWorkResultExit = await YotWorkResultQueryService.IsUsingSameForwardingContainerAsync(mstContainer.ContainerInfoId);

                    if (isYotWorkResultExit)
                        continue;

                    forwardingContainerList.Add(mstContainer);
                }

                if (!forwardingContainerList.Any())
                {
                    _errorMessageList.Add("データを取得できませんでした。");
                    Logger.WriteMethodFinished(_userName, nameof(CreateForwardingContainerList));
                    return;
                }

                foreach (var forwardingContainer in forwardingContainerList)
                {
                    var fgForwardingContainerInfo = new FGForwardingContainerInfo(forwardingContainer);
                    _fgForwardingContainerInfoList.Add(fgForwardingContainerInfo);
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateForwardingContainerList));
        }

        private async ValueTask LoadFlexGridDamageAsync(int containerInfoId)
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadFlexGridDamageAsync));
            try
            {
                if (containerInfoId == null)
                    return;

                await GetFgInspectionContainerDamageAsync(containerInfoId);
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadFlexGridDamageAsync));
        }

        private async ValueTask GetFgInspectionContainerDamageAsync(int containerInfoId)
        {
            Logger.WriteMethodStarted(_userName, nameof(GetFgInspectionContainerDamageAsync));
            try
            {
                _fgForwardingContainerDamageList.Clear();

                //todo: 処理実装
                var damageList = await MstDamageQueryService.FetchInByContainerInfoIdAsync(Convert.ToInt32(containerInfoId));

                foreach (var damage in damageList)
                    _fgForwardingContainerDamageList.Add(new FGForwardingContainerDamage(damage));
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(GetFgInspectionContainerDamageAsync));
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

        private async Task ClearForwardingButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ClearForwardingButton_OnClickAsync));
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
            Logger.WriteMethodFinished(_userName, nameof(ClearForwardingButton_OnClickAsync));
        }

        private async Task InquireForwardingButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireForwardingButton_OnClickAsync));
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;

                ClearSearchArea1();
                ClearBasicInfoArea();
                ClearContainerDetailArea();

                if (string.IsNullOrWhiteSpace(_inputForwardingNo))
                {
                    //チェック
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。");
                    return;
                }

                await InquireForwardingForwardingAsync();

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
            Logger.WriteMethodFinished(_userName, nameof(InquireForwardingButton_OnClickAsync));
        }

        private async ValueTask InquireForwardingForwardingAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireForwardingForwardingAsync));
            try
            {
                var isExistingData = false;
                var mstForwardinglist = await MstForwardingQueryService.FetchByForwardingNoAsync(_inputForwardingNo);

                if (!mstForwardinglist.Any())
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。(回送情報)");
                    Logger.WriteMethodFinished(_userName, nameof(InquireForwardingForwardingAsync));
                    return;
                }

                foreach (var mstForwarding in mstForwardinglist)
                {
                    var mstContainer = await MstContainerQueryService.FetchByInventoryStatusAndForwardingIdAsync(Convert.ToInt32(mstForwarding.ForwardingId));

                    if (mstContainer == null)
                        continue;

                    var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstForwarding.ShippingCd);
                    var msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(mstForwarding.VesselCd);

                    if (msmShippingLine == null)
                        msmShippingLine = new MsmShippingLine();

                    if (msmVessel == null)
                        msmVessel = new MsmVessel();

                    _fgForwardingInquireInfo = new FGForwardingInquireInfo(mstForwarding, msmShippingLine, msmVessel);

                    await CreateForwardingContainerList(null, mstForwarding.ForwardingId);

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
            Logger.WriteMethodFinished(_userName, nameof(InquireForwardingForwardingAsync));
        }

        private async Task ForwardingContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ForwardingContainerButton_OnClickAsync));
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;

                ClearForwardingContainerArea();
                ClearContainerDetailArea();

                if (!IsSelectingContainer())
                {
                    //チェック
                    _errorTitle = "エラー";
                    _errorMessageList.Add("選択された行がありません。");
                    return;
                }

                await SelectForwardingContainer(_selectedForwardingContainer.ContainerInfoId);

                if (_errorMessageList.Any())
                    return;

                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
                //データが見つかりません。
                ClearBasicInfoArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ForwardingContainerButton_OnClickAsync));
        }

        private async ValueTask SelectForwardingContainer(int containerInfoId)
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectForwardingContainer));
            try
            {
                var mstContainer = await MstContainerQueryService.FetchInManagementByContainerInfoIdAsync(containerInfoId);

                if (mstContainer == null)
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。(コンテナ情報)");
                    Logger.WriteMethodFinished(_userName, nameof(SelectForwardingContainer));
                    return;
                }

                var yotWorkSchedule = await YotWorkScheduleQueryService.FetchByContainerInfoIdAsync(Convert.ToInt32(mstContainer.ContainerInfoId));

                if (yotWorkSchedule == null)
                    yotWorkSchedule = new YotWorkSchedule();

                var mstDamage = await MstDamageQueryService.FetchByContainerInfoIdAsync(Convert.ToInt32(mstContainer.ContainerInfoId));

                if (mstDamage == null)
                    mstDamage = new MstDamage();

                var yotEir = await YotEirQueryService.FetchByEirNoAsync(yotWorkSchedule.EirNo);

                if (yotEir == null)
                    yotEir = new YotEir();

                _selectForwardingContainer = new SelectForwardingContainer(_userName, mstContainer, mstDamage, yotEir);
                await LoadFlexGridDamageAsync(containerInfoId);
            }
            catch (Exception ex)
            {
                //データが見つかりません。
                ClearBasicInfoArea();
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectForwardingContainer));
        }

        private bool IsSelectingContainer()
        {
            return _selectedForwardingContainer is not null;
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                await ValidateSingleItemSaveAsync();

                if (_errorMessageList.Any())
                    return;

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

                if (!_selectForwardingContainer.ContainerNo.MatchesContainerNoFormat())
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("データが見つかりません。");
                }

                if (!_selectForwardingContainer.CarrierJp.MatchesCarrierJpFormat())
                {
                    _inputCarrierJpBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「運送業者」は50文字以下で入力してください。");
                }

                if (!_selectForwardingContainer.UserNm.MatchesCommonAlphanumericSpaceFormat(30, true))
                {
                    _inputUserNmBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「担当者」は30文字以下で入力してください。");
                }

                if (!_selectForwardingContainer.OverTop.MatchesOverTopFormat())
                {
                    _inputOverTopBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/H」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_selectForwardingContainer.OverWideLeft.MatchesOverWideLeftFormat())
                {
                    _inputOverWideLeftBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/W左」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_selectForwardingContainer.OverWideRight.MatchesOverWideRightFormat())
                {
                    _inputOverWideRightBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/W右」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_selectForwardingContainer.OverLengthFront.MatchesOverLengthFrontFormat())
                {
                    _inputOverLengthFrontBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/L前」は0以上99999以下の整数(半角)で入力してください。");
                }

                if (!_selectForwardingContainer.OverLengthAfter.MatchesOverLengthAfterFormat())
                {
                    _inputOverLengthAfterBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「O/L後」は0以上99999以下の整数(半角)で入力してください。");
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

        private void ResetInputError()
        {
            Logger.WriteMethodStarted(_userName, nameof(ResetInputError));
            try
            {
                _inputContainerNoBackColor = DefaultColor.BackColor;
                _inputCarrierJpBackColor = DefaultColor.BackColor;
                _inputUserNmBackColor = DefaultColor.BackColor;
                _inputOverTopBackgroundColor = DefaultColor.BackColor;
                _inputOverWideLeftBackgroundColor = DefaultColor.BackColor;
                _inputOverWideRightBackgroundColor = DefaultColor.BackColor;
                _inputOverLengthFrontBackgroundColor = DefaultColor.BackColor;
                _inputOverLengthAfterBackgroundColor = DefaultColor.BackColor;
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ResetInputError));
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

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                await RegisterForwardingAsync();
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

        private async ValueTask RegisterForwardingAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RegisterForwardingAsync));
            try
            {
                _selectForwardingContainer.LastUpdatedByCd = _userName;
                await GateInWorkCreateTransactionService.CreateWorkInForwardingAsync(_selectForwardingContainer);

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
                        _hidesForwardingNumberPlacard1 = false;
                    }
                    else
                    {
                        _hidesNewButton = true;
                        _hidesReprintButton = false;
                        _hidesForwardingNumberPlacard1 = true;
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

        private string GetSelectedRowStyle(FGForwardingContainerInfo selectedContainer, int rowIndex)
        {
            return _selectedForwardingContainer == selectedContainer ? ListStyle.Row.Selected : "";
        }

        private void ContainerInfo_RowClick(DataGridRowClickEventArgs<FGForwardingContainerInfo> selectRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerInfo_RowClick));
            try
            {
                if (selectRow.Item != null && _selectedForwardingContainer == selectRow.Item)
                    _selectedForwardingContainer = null;
                else
                    _selectedForwardingContainer = selectRow.Item;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ContainerInfo_RowClick));
        }
    }
}
