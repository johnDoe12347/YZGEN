using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using MS_WEB.Data;
using MS_WEB.Data.Link;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS043
{
    public partial class MS043 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS043;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstInspectionQueryService MstInspectionQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IInspectionSaveTransactionService InspectionTransactionService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public IToscsvYardmapQueryService ToscsvYardmapQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS043> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int? InspectionId { get; set; } = 0;
        [Parameter]
        public int? ContainerInfoId { get; set; } = 0;
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }

        private List<ToscsvYardmap> _toscsvYardmapList = new();
        private List<MsmCommon> _inspectionMethodList = new();
        private List<string> _errorMessageList = new();

        private InspectionDataForView _editedInspectionData = new();
        private InspectionDataForView _inspectionDataforView = new();
        private MstContainer _mstContainer = new();
        private User _user = new();
        private MstContainer _resealItem = new();

        private string _userName = "";
        private string _operatorCd;
        private string _inspectionDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _inspectionTimeTextColor = DefaultColor.DateEmptyTextColor;
        private string _takeOutStartDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _takeOutEndDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _inspectionCompletionDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _inspectionCompletionTimeTextColor = DefaultColor.DateEmptyTextColor;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsMhoScreenModal = false;
        private bool _showsCcxScreenModal = false;
        private bool _isPermitNoDisabled = true;
        private bool _isMhoBtnDisabled = true;
        private bool _isReturnFlgDisabled = false;
        private bool _isContainerDisabled = false;
        private bool _isCcxBtnDisabled = false;
        private bool _isNotError = false;
        private ElementReference _focusContainerNo;
        private bool _isContinuationInspectionDisabled = false;
        private bool _showsContainerCheckDigitErrorModal = false;

        private string? DisabledIf(bool condition) => condition ? "disabled" : null;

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
                _operatorCd = _user.OperatorCode.Value;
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
                _toscsvYardmapList = await ToscsvYardmapQueryService.FetchYardContainer();
                _inspectionMethodList = await MsmCommonQueryService.FetchInspectionMethodsAsync();

                if (InspectionId > 0 || ContainerInfoId > 0)
                {
                    _isContainerDisabled = true;
                    await CreateDisplayDataAsync();
                }
                else
                {
                    await _focusContainerNo.FocusAsync();
                }

                _inspectionDataforView = _editedInspectionData.Clone();

                if (_editedInspectionData.IsContinuationInspection)
                    _isContinuationInspectionDisabled = true;

                if (string.IsNullOrWhiteSpace(_editedInspectionData.Reseal1 + _editedInspectionData.Reseal2
                    + _editedInspectionData.Reseal3 + _editedInspectionData.Reseal4 + _editedInspectionData.Reseal5 + _editedInspectionData.Reseal6))
                    _isCcxBtnDisabled = true;

                if (_editedInspectionData.InspectionCd == "06")
                {
                    _isPermitNoDisabled = false;
                    if (!string.IsNullOrWhiteSpace(_editedInspectionData.SamplePermitNo))
                        _isMhoBtnDisabled = false;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private async ValueTask CreateDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayDataAsync));
            try
            {
                if (InspectionId > 0)
                {
                    var mstInspection = await MstInspectionQueryService.FetchByInspectionIdAsync(InspectionId ?? 0, _operatorCd);
                    var gateOutForbidFlg = false;

                    if (mstInspection != null)
                    {
                        _mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAndOperatorCdAsync(mstInspection.ContainerInfoId ?? 0, mstInspection.OperatorCd);
                        var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(_mstContainer.ContainerInfoId);

                        if (mstPermission != null)
                            gateOutForbidFlg = mstPermission.GateOutForbidFlg.GetValueOrDefault() == 1;

                        _editedInspectionData = mstInspection.ConvertToInspectionDataForView(_mstContainer, gateOutForbidFlg);

                        SetDateTextColor();

                        DisableForReturnCheckBox();
                    }
                }
                else if (ContainerInfoId > 0)
                {
                    _mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAndOperatorCdAsync(ContainerInfoId.Value, _operatorCd);
                    var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(ContainerInfoId.Value);
                    var gateOutForbidFlg = mstPermission?.GateOutForbidFlg == 1;
                    var mstInspection = new MstInspection { InspectionId = 0, };
                    _editedInspectionData = mstInspection.ConvertToInspectionDataForView(_mstContainer, gateOutForbidFlg)!;

                    SetDateTextColor();
                    DisableForReturnCheckBox();
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayDataAsync));
        }

        private async Task ContainerNo_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerNo_OnKeyUpAsync));
            try
            {
                _editedInspectionData.ContainerInfoId = 0;
                _editedInspectionData.ContainerNoBackColor = DefaultColor.BackColor;

                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                _errorMessageList.Clear();
                _isNotError = false;

                ValidateContainerNoFormat();

                if (_errorMessageList.Any())
                {
                    return;
                }

                await ValidateContainerAsync();

                if (_errorMessageList.Any())
                {
                    return;
                }
            }
            catch (ArgumentException ex)
            {
                _showsContainerCheckDigitErrorModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ContainerNo_OnKeyUpAsync));
        }

        private async Task ValidateContainerNo_OnFocusAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateContainerNo_OnFocusAsync));
            try
            {
                if (_isContainerDisabled) return;

                _editedInspectionData.ContainerInfoId = 0;
                _editedInspectionData.ContainerNoBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(_mstContainer.ContainerNo)) return;

                _errorMessageList.Clear();
                _isNotError = false;

                ValidateContainerNoFormat();

                if (_errorMessageList.Any())
                {
                    _editedInspectionData.ContainerNoBackColor = DefaultColor.ErrorColor;
                    return;
                }

                await ValidateContainerAsync();

                if (_errorMessageList.Any())
                {
                    _editedInspectionData.ContainerNoBackColor = DefaultColor.ErrorColor;
                    return;
                }
            }
            catch (ArgumentException)
            {
                _errorMessageList.Add(string.Format("入力されたコンテナ番号 [{0}] のチェックディジットが一致しません。<br> 処理を継続しますか。", _mstContainer.ContainerNo));
                _isNotError = true;
                return;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateContainerNo_OnFocusAsync));
        }

        private async Task YesContinueButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesContinueButton_OnClickAsync));
            try
            {
                SetDateTextColor();
                _errorMessageList.Clear();
                _isNotError = false;

                await ValidateContainerAsync();

                if (_errorMessageList.Any())
                {
                    _editedInspectionData.ContainerNoBackColor = DefaultColor.ErrorColor;
                    return;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesContinueButton_OnClickAsync));
        }

        private async Task CloseContinueModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseContinueModalButton_OnClickAsync));
            try
            {
                await _focusContainerNo.FocusAsync();
                _isNotError = false;
                SetDateTextColor();

                if (_errorMessageList.Any())
                    _errorMessageList.Clear();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseContinueModalButton_OnClickAsync));
        }

        private void ValidateContainerNoFormat()
        {
            ResetContainerSizeType();
            _mstContainer.ContainerNo = _mstContainer.ContainerNo?.ToUpper();

            if (string.IsNullOrWhiteSpace(_mstContainer.ContainerNo))
            {
                _editedInspectionData.ContainerNoBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「コンテナ番号」を入力してください。");
                return;
            }

            if (!_mstContainer.ContainerNo.MatchesCheckDigitFormat())
                throw new ArgumentException();
        }

        private async ValueTask ValidateContainerAsync()
        {
            ResetContainerSizeType();
            _editedInspectionData.GateOutForbidFlg = false;
            var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(_mstContainer.ContainerNo);
            if (msmContainer is null)
            {
                _editedInspectionData.ContainerNoBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add(string.Format("コンテナ番号 [{0}]はシステムに登録されていません。", _mstContainer.ContainerNo));
                return;
            }

            var mstContainer = await MstContainerQueryService.FetchByContainerNoAndOperatorCdAsync(_mstContainer.ContainerNo, _operatorCd);
            var toscsvYardmap = _toscsvYardmapList?.FindByContainerNo(mstContainer?.ContainerNo);
            if (toscsvYardmap is null)
            {
                _editedInspectionData.ContainerNoBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add(string.Format("入港前あるいは搬入前の新規コンテナ番号 [{0}]の事前の検査登録できません。", _mstContainer.ContainerNo));
                return;
            }

            _mstContainer = mstContainer;
            _editedInspectionData.ContainerInfoId = mstContainer.ContainerInfoId;

            var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(_editedInspectionData.ContainerInfoId);

            if (mstPermission != null)
                _editedInspectionData.GateOutForbidFlg = mstPermission.GateOutForbidFlg.GetValueOrDefault() == 1 ? true : false;
        }

        private async Task SelectBoxInspectionCd_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectBoxInspectionCd_OnChangeAsync));
            try
            {
                _isPermitNoDisabled = true;
                _isMhoBtnDisabled = true;

                if (e == null) return;

                _editedInspectionData.InspectionCd = e.Value?.ToString();
                _editedInspectionData.InspectionNm = !string.IsNullOrWhiteSpace(_editedInspectionData.InspectionCd)
                                                        && inspectionCd.TryGetValue(_editedInspectionData.InspectionCd, out string inspectionNm) ? inspectionNm : string.Empty;

                if (_editedInspectionData.InspectionCd == "06")
                {
                    _isPermitNoDisabled = false;
                    if (!string.IsNullOrWhiteSpace(_editedInspectionData.SamplePermitNo))
                        _isMhoBtnDisabled = false;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectBoxInspectionCd_OnChangeAsync));
        }

        private async Task MhoBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _editedInspectionData = await FindInspectionData(_editedInspectionData.ContainerInfoId, DateTime.Now);
                _showsMhoScreenModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseDialogAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDialogAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;

                    _errorMessageList.Clear();
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseDialogAsync));
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                await Validate();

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

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                var mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAndOperatorCdAsync(_editedInspectionData.ContainerInfoId, _operatorCd);
                mstContainer.Reseal1 = _editedInspectionData.Reseal1;
                mstContainer.Reseal2 = _editedInspectionData.Reseal2;
                mstContainer.Reseal3 = _editedInspectionData.Reseal3;
                mstContainer.Reseal4 = _editedInspectionData.Reseal4;
                mstContainer.Reseal5 = _editedInspectionData.Reseal5;
                mstContainer.Reseal6 = _editedInspectionData.Reseal6;

                var mstPermissions = await MstPermissionQueryService.FetchByContainersInfoIdAsync(_editedInspectionData.ContainerInfoId);

                if (mstPermissions.Any())
                {
                    foreach (var mstPermission in mstPermissions)
                        mstPermission.GateOutForbidFlg = _editedInspectionData.GateOutForbidFlg is false ? 0 : 1;
                }

                var msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_operatorCd);

                var mstInspectionToSave = _editedInspectionData.ConvertToMstInspection(mstContainer, _operatorCd, msmOperator.OperatorNmJpn, _userName);

                await InspectionTransactionService.SaveAsync(mstInspectionToSave, mstContainer, mstPermissions, _inspectionDataforView.IsContinuationInspection);

                _inspectionDataforView = _editedInspectionData.Clone();

                if (_editedInspectionData.IsContinuationInspection)
                    _isContinuationInspectionDisabled = true;

                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        public async Task InspectionButton_OnChangeAsync(int inspestion)
        {
            Logger.WriteMethodStarted(_userName, nameof(InspectionButton_OnChangeAsync));
            try
            {
                if (_inspectionMethodList.FindValue5ByCommonCd(inspestion.ToString()) == "0")
                {
                    _isReturnFlgDisabled = true;
                    _editedInspectionData.IsNotReturn = true;
                }
                else
                {
                    _isReturnFlgDisabled = false;

                    if (_editedInspectionData.InspectionContentsDiv == 0)
                        _editedInspectionData.IsNotReturn = false;
                }

                _editedInspectionData.InspectionContentsDiv = inspestion;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(InspectionButton_OnChangeAsync));
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    if (_editedInspectionData.ContainerInfoId == 0)
                        _focusContainerNo.FocusAsync();

                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;

                    if (_errorMessageList.Any())
                        _errorMessageList.Clear();
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async ValueTask Validate()
        {
            Logger.WriteMethodStarted(_userName, nameof(Validate));
            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (!_isContainerDisabled)
                {
                    ValidateContainerNoFormat();

                    if (!string.IsNullOrEmpty(_mstContainer.ContainerNo))
                        await ValidateContainerAsync();
                }

                if (string.IsNullOrWhiteSpace(_editedInspectionData.InspectionCd))
                {
                    _errorMessageList.Add("「検査」が選択されていません。");
                    _editedInspectionData.InspectionCdBackColor = DefaultColor.ErrorColor;
                }

                if (!_editedInspectionData.SamplePermitNo.MatchesSamplePermitNoFormat())
                {
                    _editedInspectionData.SamplePermitNoBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「見本持出許可番号」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)8文字以下で入力してください。");
                }

                if (!_editedInspectionData.Reseal1.MatchesResealFormat())
                {
                    _editedInspectionData.Reseal1BackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「RESEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
                }

                if (!_editedInspectionData.Reseal2.MatchesResealFormat())
                {
                    _editedInspectionData.Reseal2BackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「RESEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
                }

                if (!_editedInspectionData.Reseal3.MatchesResealFormat())
                {
                    _editedInspectionData.Reseal3BackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「RESEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
                }

                if (_editedInspectionData.InspectionDate is null)
                {
                    _editedInspectionData.InspectionDateBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「検査予定日」が選択されていません。");
                }
            }
            catch (ArgumentException)
            {
                _errorMessageList.Add(string.Format("入力されたコンテナ番号 [{0}] のチェックディジットが一致しません。<br>処理を継続しますか。", _mstContainer.ContainerNo));
                _isNotError = true;
                return;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(Validate));
        }

        private void ResetInputErrors()
        {
            _editedInspectionData.ContainerNoBackColor = DefaultColor.BackColor;
            _editedInspectionData.InspectionCdBackColor = DefaultColor.BackColor;
            _editedInspectionData.SamplePermitNoBackColor = DefaultColor.BackColor;
            _editedInspectionData.Reseal1BackColor = DefaultColor.BackColor;
            _editedInspectionData.Reseal2BackColor = DefaultColor.BackColor;
            _editedInspectionData.Reseal3BackColor = DefaultColor.BackColor;
            _editedInspectionData.InspectionDateBackColor = DefaultColor.BackColor;
        }

        private void ResetContainerSizeType()
        {
            _mstContainer.ContainerSize = null;
            _mstContainer.ContainerType = null;
        }

        private void DisableForReturnCheckBox()
        {
            Logger.WriteMethodStarted(_userName, nameof(DisableForReturnCheckBox));
            try
            {
                if (_inspectionMethodList.FindValue5ByCommonCd(_editedInspectionData.InspectionContentsDiv.ToString()) == "0")
                {
                    _isReturnFlgDisabled = true;
                    _editedInspectionData.IsNotReturn = true;
                }
                else
                {
                    _isReturnFlgDisabled = false;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DisableForReturnCheckBox));
        }

        private async Task CcxBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CcxBtn_OnClickAsync));

            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (!_isContainerDisabled)
                {
                    ValidateContainerNoFormat();

                    if (!string.IsNullOrEmpty(_mstContainer.ContainerNo))
                        await ValidateContainerAsync();
                }

                if (_errorMessageList.Any())
                    return;

                _resealItem = new MstContainer();
                _resealItem.Reseal1 = _editedInspectionData.Reseal1;
                _resealItem.Reseal2 = _editedInspectionData.Reseal2;
                _resealItem.Reseal3 = _editedInspectionData.Reseal3;
                _resealItem.Reseal4 = _editedInspectionData.Reseal4;
                _resealItem.Reseal5 = _editedInspectionData.Reseal5;
                _resealItem.Reseal6 = _editedInspectionData.Reseal6;
                _resealItem.ContainerInfoId = _editedInspectionData.ContainerInfoId;
                _resealItem.ContainerNo = _mstContainer.ContainerNo;
                _resealItem.LastUpdatedByCd = _userName;

                var selectedContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(_editedInspectionData.ContainerInfoId);

                await InspectionTransactionService.UpdateMstContainerAsync(selectedContainer, _resealItem);

                _showsCcxScreenModal = true;
            }
            catch (ArgumentException)
            {
                _errorMessageList.Add(string.Format("入力されたコンテナ番号 [{0}] のチェックディジットが一致しません。<br>処理を継続しますか。", _mstContainer.ContainerNo));
                _isNotError = true;
                return;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CcxBtn_OnClickAsync));
        }

        private async Task DisableForCCXBtn(ChangeEventArgs e, string Reseal)
        {
            Logger.WriteMethodStarted(_userName, nameof(DisableForCCXBtn));
            try
            {
                if (e == null)
                {
                    Logger.WriteMethodFinished(_userName, nameof(DisableForCCXBtn));
                    return;
                }

                var resealStr = string.IsNullOrWhiteSpace(e.Value.ToString()) ? "" : e.Value.ToString().ToUpper();
                switch (Reseal)
                {
                    case "Reseal1":
                        _editedInspectionData.Reseal1 = resealStr;
                        break;

                    case "Reseal2":
                        _editedInspectionData.Reseal2 = resealStr;
                        break;

                    case "Reseal3":
                        _editedInspectionData.Reseal3 = resealStr;
                        break;

                    case "Reseal4":
                        _editedInspectionData.Reseal4 = resealStr;
                        break;

                    case "Reseal5":
                        _editedInspectionData.Reseal5 = resealStr;
                        break;

                    case "Reseal6":
                        _editedInspectionData.Reseal6 = resealStr;
                        break;
                }

                _editedInspectionData.IsReseal = string.IsNullOrWhiteSpace(_editedInspectionData.Reseal1 + _editedInspectionData.Reseal2
                    + _editedInspectionData.Reseal3 + _editedInspectionData.Reseal4 + _editedInspectionData.Reseal5 + _editedInspectionData.Reseal6) ? false : true;

                if (_editedInspectionData.IsReseal)
                    _isCcxBtnDisabled = false;
                else
                    _isCcxBtnDisabled = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DisableForCCXBtn));
        }

        private async Task CancelModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CancelModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _editedInspectionData = new();

                    if (_errorMessageList.Any())
                        _errorMessageList.Clear();
                });

                await CancelButtonCallBack.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CancelModalButton_OnClickAsync));
        }

        private void SetDateTextColor()
        {
            if (_editedInspectionData.InspectionDate != null)
                _inspectionDateTextColor = DefaultColor.TextColor;

            if (_editedInspectionData.InspectionStartDate != null)
                _inspectionTimeTextColor = DefaultColor.TextColor;

            if (_editedInspectionData.TakeOutStartDate != null)
                _takeOutStartDateTextColor = DefaultColor.TextColor;

            if (_editedInspectionData.TakeOutEndDate != null)
                _takeOutEndDateTextColor = DefaultColor.TextColor;

            if (_editedInspectionData.InspectionCompletionDate != null)
                _inspectionCompletionDateTextColor = DefaultColor.TextColor;

            if (_editedInspectionData.InspectionEndDate != null)
                _inspectionCompletionTimeTextColor = DefaultColor.TextColor;
        }

        private async Task InspectionDate_OnChangeAsync(ChangeEventArgs e)
        {
            _inspectionDateTextColor = DefaultColor.DateEmptyTextColor;
            _editedInspectionData.InspectionDate = null;
            _isMhoBtnDisabled = true;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _editedInspectionData.InspectionDate = Convert.ToDateTime(e.Value);
            _inspectionDateTextColor = DefaultColor.TextColor;

            if (!string.IsNullOrWhiteSpace(_editedInspectionData.SamplePermitNo) && _editedInspectionData.InspectionDate != null)
                _isMhoBtnDisabled = false;
            else
                _isMhoBtnDisabled = true;
        }

        private async Task InspectionTime_OnChangeAsync(ChangeEventArgs e)
        {
            _inspectionTimeTextColor = DefaultColor.DateEmptyTextColor;
            _editedInspectionData.InspectionStartDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _editedInspectionData.InspectionStartDate = Convert.ToDateTime(e.Value);
            _inspectionTimeTextColor = DefaultColor.TextColor;
        }

        private async Task TakeOutStartDate_OnChangeAsync(ChangeEventArgs e)
        {
            _takeOutStartDateTextColor = DefaultColor.DateEmptyTextColor;
            _editedInspectionData.TakeOutStartDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _editedInspectionData.TakeOutStartDate = Convert.ToDateTime(e.Value);
            _takeOutStartDateTextColor = DefaultColor.TextColor;
        }

        private async Task TakeOutEndDate_OnChangeAsync(ChangeEventArgs e)
        {
            _takeOutEndDateTextColor = DefaultColor.DateEmptyTextColor;
            _editedInspectionData.TakeOutEndDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _editedInspectionData.TakeOutEndDate = Convert.ToDateTime(e.Value);
            _takeOutEndDateTextColor = DefaultColor.TextColor;
        }

        private async Task InspectionCompletionDate_OnChangeAsync(ChangeEventArgs e)
        {
            _inspectionCompletionDateTextColor = DefaultColor.DateEmptyTextColor;
            _editedInspectionData.InspectionCompletionDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _editedInspectionData.InspectionCompletionDate = Convert.ToDateTime(e.Value);
            _inspectionCompletionDateTextColor = DefaultColor.TextColor;
        }

        private async Task InspectionCompletionTime_OnChangeAsync(ChangeEventArgs e)
        {
            _inspectionCompletionTimeTextColor = DefaultColor.DateEmptyTextColor;
            _editedInspectionData.InspectionEndDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _editedInspectionData.InspectionEndDate = Convert.ToDateTime(e.Value);
            _inspectionCompletionTimeTextColor = DefaultColor.TextColor;
        }

        private readonly Dictionary<string, string> inspectionCd = new Dictionary<string, string>
        {
            { "01", "税関検査" },
            { "02", "動物検査" },
            { "03", "食品検査" },
            { "04", "植物検査" },
            { "05", "貨物取扱" },
            { "06", "見本持出" },
            { "07", "見本採取" },
            { "08", "X線検査" },
            { "09", "内容点検" },
            { "10", "滅却廃棄" },
            { "11", "ガス検" }
        };

        private async Task PermitNo_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _editedInspectionData.SamplePermitNo = e?.Value?.ToString();

                if (!string.IsNullOrWhiteSpace(_editedInspectionData.SamplePermitNo) && _editedInspectionData.InspectionDate != null)
                    _isMhoBtnDisabled = false;
                else
                    _isMhoBtnDisabled = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void CancelButtonCallBackForNaccs()
        {
            _showsCcxScreenModal = false;
        }

        private async Task CancelButtonCallBackForMho()
        {
            _editedInspectionData = await FindInspectionData(_editedInspectionData.ContainerInfoId, DateTime.Now);
            _showsMhoScreenModal = false;
            SetDateTextColor();
            await InvokeAsync(StateHasChanged);
        }

        private async ValueTask<InspectionDataForView> FindInspectionData(int containerInfoId, DateTime now)
        {
            var mstInspection = await MstInspectionQueryService.FetchByContainerInfoIdAndCreateDtAsync(_editedInspectionData.ContainerInfoId, DateTime.Now);

            if (mstInspection is not null)
            {
                _editedInspectionData.InspectionId = mstInspection.InspectionId;
                _editedInspectionData.SamplePermitNo = mstInspection.SamplePermitNo;
                _editedInspectionData.InspectionCompletionDate = mstInspection.InspectionCompletionDate;
                _editedInspectionData.InspectionEndDate = mstInspection.InspectionEndDt;
            }
            return _editedInspectionData;
        }
    }
}
