using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS133
{
    public partial class MS133Inspection : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS133;
        public FunctionCode FunctionCode => FunctionCode.Gate;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstInspectionQueryService MstInspectionQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkScheduleQueryService YotWorkScheduleQueryService { get; set; } = null!;
        [Inject]
        public IYotEirQueryService YotEirQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmImdgUnQueryService MsmImdgUnQueryService { get; set; } = null!;
        [Inject]
        public IGateOutWorkCreateTransactionService GateOutWorkCreateTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS133Inspection> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MsmImdgUn> _msmImdgList = new();
        private List<MsmImdgUn> _msmUnList = new();
        private List<string> _errorMessageList = new();

        private InspectionContainerForGridView _inspectionContainer = new();
        private User _user = new();

        private string _userName = "";
        private string _inputContainerNo = "";
        private string _inputContainerNoBackColor;
        private string _handOverSealNo1BackColor;
        private string _handOverSealNo2BackColor;
        private string _handOverSealNo3BackColor;
        private string _carrierJpBackColor;
        private string _userNmBackColor;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isSearchProcess = false;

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
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private async Task ClearContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ClearContainerButton_OnClickAsync));
            try
            {
                ClearSearchData();
                ClearSearchResultData();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ClearContainerButton_OnClickAsync));
        }

        private async Task InquireContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(InquireContainerButton_OnClickAsync));
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;

                ClearSearchResultData();

                _inputContainerNoBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(_inputContainerNo))
                {
                    _errorMessageList.Add("データを取得できませんでした。");
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    return;
                }

                await InquireInspectionContainerAsync();

                if (_errorMessageList.Any())
                    return;

                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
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
                    _errorMessageList.Add("データが見つかりません。(コンテナ情報)");
                    Logger.WriteMethodFinished(_userName, nameof(InquireInspectionContainerAsync));
                    return;
                }

                foreach (var mstContainer in mstContainerList)
                {
                    var mstInspection = await MstInspectionQueryService.FetchByInspectionIdAsync(Convert.ToInt32(mstContainer.InspectionId));

                    if (mstInspection == null)
                        continue;

                    var mstPortSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(Convert.ToInt32(mstContainer.PortScheduleId));
                    var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                    var yotWorkSchedule = await YotWorkScheduleQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                    var yotEir = await YotEirQueryService.FetchByEirNoAsync(yotWorkSchedule?.EirNo);
                    var mstBl = mstContainer.Bls.FirstOrDefault() ?? new();
                    var mstBooking = await MstBookingQueryService.FetchByBookingIdAsync(Convert.ToInt32(mstContainer.BookingId));
                    var msmCommon = await MsmCommonQueryService.FetchByVentilatorOpeningDivAsync(mstContainer.VentilatorOpeningDiv.GetValueOrDefault());
                    var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstContainer.ShippingCd);
                    var msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(mstContainer.VesselCd);

                    if (mstPortSchedule == null)
                        mstPortSchedule = new MstPortschedule();

                    if (mstPermission == null)
                        mstPermission = new MstPermission();

                    if (yotWorkSchedule == null)
                        yotWorkSchedule = new YotWorkSchedule();

                    if (yotEir == null)
                        yotEir = new YotEir();

                    if (mstBl == null)
                        mstBl = new MstBl();

                    if (mstBooking == null)
                        mstBooking = new MstBooking();

                    if (msmCommon == null)
                        msmCommon = new MsmCommon();

                    if (msmShippingLine == null)
                        msmShippingLine = new MsmShippingLine();

                    if (msmVessel == null)
                        msmVessel = new MsmVessel();

                    _inspectionContainer = new InspectionContainerForGridView(mstContainer, mstInspection, mstPortSchedule,
                        mstPermission, yotWorkSchedule, yotEir, mstBl, mstBooking, msmCommon, msmShippingLine, msmVessel);

                    isExistingData = true;
                    break;
                }

                if (isExistingData == false)
                    _errorMessageList.Add("データが見つかりません。");
            }
            catch (Exception ex)
            {
                //データが見つかりません。
                ClearSearchResultData();
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InquireInspectionContainerAsync));
        }

        private void ClearSearchData()
        {
            _inputContainerNo = "";
        }

        private void ClearSearchResultData()
        {
            _inspectionContainer = new();
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                await ValidateAsync();

                if (_errorMessageList.Any())
                    return;

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveButton_OnClickAsync));
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputError();

                if (!_inspectionContainer.HandOverSealNo1.MatchesHandOverSealFormat())
                {
                    _handOverSealNo1BackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「渡しシール」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");
                }

                if (!_inspectionContainer.HandOverSealNo2.MatchesHandOverSealFormat())
                {
                    _handOverSealNo2BackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「渡しシール」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");
                }

                if (!_inspectionContainer.HandOverSealNo3.MatchesHandOverSealFormat())
                {
                    _handOverSealNo3BackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「渡しシール」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");
                }

                if (!_inspectionContainer.CarrierJp.MatchesCarrierJpFormat())
                {
                    _carrierJpBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「運送業者」は50文字以下で入力してください。");
                }

                if (!_inspectionContainer.UserNm.MatchesCommonAlphanumericSpaceFormat(30, true))
                {
                    _userNmBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「担当者」は30文字以下で入力してください。");
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateAsync));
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
                var mstContainer = _inspectionContainer.ConvertToMstContainer();
                mstContainer.LastUpdatedByCd = _userName;

                await GateOutWorkCreateTransactionService.CreateInspectionWorkAsync(mstContainer);

                _showsSavedMessageModal = true;
            }
            catch (InvalidOperationException ex)
            {
                Logger.WriteExpectedExceptionOccured(ex);
                _errorMessageList.Add(ex.Message);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                _showsConfirmationModal = false;
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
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
                    _errorMessageList.Clear();
                });
            }
            catch (Exception ex)
            {
                _isSearchProcess = false;
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private void ResetInputError()
        {
            _inputContainerNoBackColor = DefaultColor.BackColor;
            _carrierJpBackColor = DefaultColor.BackColor;
            _userNmBackColor = DefaultColor.BackColor;
            _handOverSealNo1BackColor = DefaultColor.BackColor;
            _handOverSealNo2BackColor = DefaultColor.BackColor;
            _handOverSealNo3BackColor = DefaultColor.BackColor;
        }
    }
}
