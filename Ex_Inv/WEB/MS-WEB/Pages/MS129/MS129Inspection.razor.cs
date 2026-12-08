using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS129
{
    public partial class MS129Inspection : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS129;
        public FunctionCode FunctionCode => FunctionCode.Gate;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkScheduleQueryService YotWorkScheduleQueryService { get; set; } = null!;
        [Inject]
        public IYotEirQueryService YotEirQueryService { get; set; } = null!;
        [Inject]
        public IMstDamageQueryService MstDamageQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMstInspectionQueryService MstInspectionQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmImdgUnQueryService MsmImdgUnQueryService { get; set; } = null!;
        [Inject]
        public IGateInWorkCreateTransactionService GateInWorkCreateTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<MS129Inspection> Logger { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<FGInspectionContainerDamage> _fgInspectionContainerDamageList = new();
        private List<MsmImdgUn> _msmImdgList = new();
        private List<MsmImdgUn> _msmUnList = new();
        private List<string> _errorMessageList = new();

        private FGInspectionContainer _fgInspectionContainer = new();
        private User _user = new();

        private string _userName = "";
        private string _errorTitle = "";
        private string _inputContainerNoBackColor;
        private string _inputInspectionGrossWeightNoBackColor;
        private string _inputInspectionCarrierJpNoBackColor;
        private string _inputInspectionUserNmNoBackColor;
        private string _seal1BackColor;
        private string _seal2BackColor;
        private string _seal3BackColor;
        private string _reseal1BackColor;
        private string _reseal2BackColor;
        private string _reseal3BackColor;
        private string _inputContainerNo = "";
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _hidesNewButton = false;
        private bool _hidesInspectionNumberPlacard1 = true;
        private bool _hidesInspectionNumberPlacard2 = true;
        private bool _hidesReprintButton = true;
        private bool _isSearchProcess = false;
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

        private async Task ShowContainerDamageRegisterScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowContainerDamageRegisterScreenButton_OnClickAsync));
            try
            {
                if (_fgInspectionContainer.ContainerInfoId == null)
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
                await ClearDisplayData();
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ClearContainerButton_OnClickAsync));
        }

        private async ValueTask ClearDisplayData()
        {
            Logger.WriteMethodStarted(_userName, nameof(ClearDisplayData));
            try
            {
                ClearSearchArea1();
                ClearBasicInfoArea();
                ClearContainerDetailArea();

                _msmImdgList = new();
                _msmUnList = new();
                await LoadCurrentMasterDataAsync();
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ClearDisplayData));
        }

        private void ClearContainerDetailArea()
        {

            _fgInspectionContainerDamageList.Clear();

        }

        private void ClearBasicInfoArea()
        {
            _fgInspectionContainer = new();
        }

        private void ClearSearchArea1()
        {
            _inputContainerNo = "";
        }

        private async Task InquireContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireContainerButton_OnClickAsync));
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;

                _inputContainerNoBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(_inputContainerNo))
                {
                    ClearDisplayData();
                    //チェック
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。");
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    return;
                }

                ClearBasicInfoArea();
                ClearContainerDetailArea();

                await InquireInspectionContainerAsync();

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

        private async ValueTask InquireInspectionContainerAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireInspectionContainerAsync));
            try
            {
                var isExistingData = false;
                var mstContainerList = await MstContainerQueryService.FetchContainerListByContainerNoAsync(_inputContainerNo);

                if (!mstContainerList.Any())
                {
                    _errorTitle = "エラー";
                    _errorMessageList.Add("データが見つかりません。(コンテナ情報)");
                    Logger.WriteMethodFinished(_userName, nameof(InquireInspectionContainerAsync));
                    return;
                }

                foreach (var mstContainer in mstContainerList)
                {
                    var mstInspection = await MstInspectionQueryService.FetchByInspectionIdAsync(Convert.ToInt32(mstContainer.InspectionId));

                    if (mstInspection == null)
                        continue;

                    var mstBl = mstContainer.Bls.FirstOrDefault();
                    var mstBooking = await MstBookingQueryService.FetchByBookingIdAsync(Convert.ToInt32(mstContainer.BookingId));
                    var mstPortSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(Convert.ToInt32(mstContainer.PortScheduleId));
                    var mstDamage = await MstDamageQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                    var yotWorkSchedule = await YotWorkScheduleQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                    var yotEir = await YotEirQueryService.FetchByEirNoAsync(yotWorkSchedule?.EirNo);
                    var msmCommon = await MsmCommonQueryService.FetchByVentilatorOpeningDivAsync(mstContainer.VentilatorOpeningDiv);
                    var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstInspection.ShippingCd);
                    var msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(mstInspection.VesselCd);

                    if (mstBl == null)
                        mstBl = new MstBl();

                    if (mstBooking == null)
                        mstBooking = new MstBooking();

                    if (yotWorkSchedule == null)
                        yotWorkSchedule = new YotWorkSchedule();

                    if (yotEir == null)
                        yotEir = new YotEir();

                    if (mstPortSchedule == null)
                        mstPortSchedule = new MstPortschedule();

                    if (mstInspection == null)
                        mstInspection = new MstInspection();

                    if (mstDamage == null)
                        mstDamage = new MstDamage();

                    if (msmCommon == null)
                        msmCommon = new MsmCommon();

                    if (msmShippingLine == null)
                        msmShippingLine = new MsmShippingLine();

                    if (msmVessel == null)
                        msmVessel = new MsmVessel();

                    _fgInspectionContainer = new FGInspectionContainer(_userName, mstContainer, mstInspection, mstBooking, mstBl, mstPortSchedule, mstDamage, yotEir,
                         msmCommon, msmShippingLine, msmVessel);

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
            Logger.WriteMethodFinished(_userName, nameof(InquireInspectionContainerAsync));
        }

        private async ValueTask LoadFlexGridDamageAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadFlexGridDamageAsync));
            try
            {
                if (_fgInspectionContainer == null)
                    return;

                await GetFgInspectionContainerDamageAsync();
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadFlexGridDamageAsync));
        }

        private async ValueTask GetFgInspectionContainerDamageAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(GetFgInspectionContainerDamageAsync));
            try
            {
                _fgInspectionContainerDamageList.Clear();

                //todo: 処理実装
                var damageList = await MstDamageQueryService.FetchInByContainerInfoIdAsync(Convert.ToInt32(_fgInspectionContainer.ContainerInfoId));

                foreach (var damage in damageList)
                    _fgInspectionContainerDamageList.Add(new FGInspectionContainerDamage(damage));
            }
            catch (Exception ex)
            {
                _errorTitle = "エラー";
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(GetFgInspectionContainerDamageAsync));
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

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                await RegisterInspectionAsync();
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

        private async ValueTask RegisterInspectionAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RegisterInspectionAsync));
            try
            {
                //todo: 必要な引数を追加して処理実装
                _fgInspectionContainer.LastUpdatedByCd = _userName;
                await GateInWorkCreateTransactionService.CreateWorkInspectionInAsync(_fgInspectionContainer);

                //成功時に画面クリア
                ClearSearchArea1();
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
            Logger.WriteMethodFinished(_userName, nameof(RegisterInspectionAsync));
        }

        private async ValueTask ValidateSingleItemSaveAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateSingleItemSaveAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputError();

                if (!_fgInspectionContainer.ContainerNo.MatchesContainerNoFormat())
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("データが見つかりません。");
                }

                if (!_fgInspectionContainer.GrossWeight.MatchesGrossWeightFormatForMS129Inspection())
                {
                    _inputInspectionGrossWeightNoBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「G/W(KG)」は1以上999999以下の整数(半角)で入力してください。");
                }

                if (!_fgInspectionContainer.CarrierJp.MatchesCarrierJpFormat())
                {
                    _inputInspectionCarrierJpNoBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「運送業者」は50文字以下で入力してください。");
                }

                if (!HasErrorInSealValidation())
                    _errorMessageList.Add("「SEAL」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");

                if (!HasErrorInResealValidation())
                    _errorMessageList.Add("「RESEAL」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");

                if (!_fgInspectionContainer.UserNm.MatchesCommonAlphanumericSpaceFormat(30, true))
                {
                    _inputInspectionUserNmNoBackColor = DefaultColor.ErrorColor;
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
                        _hidesInspectionNumberPlacard1 = false;
                        _hidesInspectionNumberPlacard2 = false;
                    }
                    else
                    {
                        _hidesNewButton = true;
                        _hidesReprintButton = false;
                        _hidesInspectionNumberPlacard1 = true;
                        _hidesInspectionNumberPlacard2 = true;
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
                if (string.IsNullOrWhiteSpace(_fgInspectionContainer.Seal1) || !_fgInspectionContainer.Seal1.MatchesSealFormat())
                {
                    _seal1BackColor = DefaultColor.ErrorColor;
                    result = false;
                }

                if (!_fgInspectionContainer.Seal2.MatchesSealFormat())
                {
                    _seal2BackColor = DefaultColor.ErrorColor;
                    result = false;
                }

                if (!_fgInspectionContainer.Seal3.MatchesSealFormat())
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
                if (!_fgInspectionContainer.Reseal1.MatchesResealFormat())
                {
                    _reseal1BackColor = DefaultColor.ErrorColor;
                    result = false;
                }

                if (!_fgInspectionContainer.Reseal2.MatchesResealFormat())
                {
                    _reseal2BackColor = DefaultColor.ErrorColor;
                    result = false;
                }

                if (!_fgInspectionContainer.Reseal3.MatchesResealFormat())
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
                _inputInspectionGrossWeightNoBackColor = DefaultColor.BackColor;
                _inputInspectionCarrierJpNoBackColor = DefaultColor.BackColor;
                _seal1BackColor = DefaultColor.BackColor;
                _seal2BackColor = DefaultColor.BackColor;
                _seal3BackColor = DefaultColor.BackColor;
                _reseal1BackColor = DefaultColor.BackColor;
                _reseal2BackColor = DefaultColor.BackColor;
                _reseal3BackColor = DefaultColor.BackColor;
                _inputInspectionUserNmNoBackColor = DefaultColor.BackColor;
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