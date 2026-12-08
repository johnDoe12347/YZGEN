using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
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
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS043> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int? InspectionId { get; set; } = 0;

        private List<MstContainer> _mstContainerList = new();
        private List<MsmCommon> _inspectionTypeList = new();
        private List<MsmCommon> _inspectionMethodList = new();
        private List<string> _errorMessageList = new();
        private readonly List<string> _timeSpanList = new List<string> { "09:00", "10:00", "11:00", "13:00", "14:00", "15:00", "16:00" };

        private InspectionDataForView _editedInspectionData = new();
        private MstContainer _mstContainer = new();
        private User _user = new();

        private string _userName = "";
        private string _operatorCd;
        private string _inspectionContentsDivName = string.Empty;
        private bool _showsModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isReturnFlgDisabled = false;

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
                _showsModal = true;

                _mstContainerList = await MstContainerQueryService.FetchByInventoryStatusAndOperatorCdAsync(_operatorCd);
                _inspectionTypeList = await MsmCommonQueryService.FetchInspectionTypesAsync();
                _inspectionMethodList = await MsmCommonQueryService.FetchInspectionMethodsAsync();

                if (InspectionId > 0)
                    await CreateDisplayDataAsync();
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
                var mstInspection = await MstInspectionQueryService.FetchByInspectionIdAsync(InspectionId ?? 0, _operatorCd);

                if (mstInspection != null)
                {
                    _mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAndOperatorCdAsync(mstInspection.ContainerInfoId ?? 0, mstInspection.OperatorCd);
                    _editedInspectionData = mstInspection.ConvertToInspectionDataForView(_mstContainer);
                    _inspectionContentsDivName = _inspectionMethodList.FindInspectionContentsDivNameByInspectionContentsDiv(mstInspection.InspectionContentsDiv?.ToString());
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

        private async Task SelectBoxContainerNo_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectBoxContainerNo_OnChangeAsync));
            try
            {
                if (e == null) return;

                _editedInspectionData.ContainerInfoId = Convert.ToInt32(e.Value?.ToString());
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectBoxContainerNo_OnChangeAsync));
        }

        private async Task SelectBoxInspectionCd_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectBoxInspectionCd_OnChangeAsync));
            try
            {
                if (e == null) return;

                _editedInspectionData.InspectionCd = e.Value?.ToString();

                if (!string.IsNullOrWhiteSpace(_editedInspectionData.InspectionCd))
                {
                    string inspectionNm = _inspectionTypeList.FindInspectionNmByInspectionCd(_editedInspectionData.InspectionCd);
                    _editedInspectionData.InspectionNm = inspectionNm;
                }
                else
                {
                    _editedInspectionData.InspectionNm = string.Empty;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectBoxInspectionCd_OnChangeAsync));
        }

        private async Task SelectBoxInspectionContentsDiv_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectBoxInspectionContentsDiv_OnChangeAsync));
            try
            {
                if (e == null) return;

                _editedInspectionData.InspectionContentsDiv = Convert.ToInt32(e.Value?.ToString());

                DisableForReturnCheckBox();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectBoxInspectionContentsDiv_OnChangeAsync));
        }

        private async Task EditCancelButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(EditCancelButton_OnClickAsync));
            try
            {
                await CloseDialogAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(EditCancelButton_OnClickAsync));
        }

        private async Task CloseDialogAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDialogAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsModal = false;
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
                Validate();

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

                var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAndImpOrExpAsync(_editedInspectionData.ContainerInfoId, Convert.ToInt32(mstContainer.ImpOrExp));
                var msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_operatorCd);

                var mstInspectionToSave = _editedInspectionData.ConvertToMstInspection(mstContainer, _operatorCd, msmOperator.OperatorNmJpn, _userName);

                await InspectionTransactionService.SaveAsync(mstInspectionToSave, mstContainer, mstPermission);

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

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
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

        private void Validate()
        {
            Logger.WriteMethodStarted(_userName, nameof(Validate));
            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (_editedInspectionData.ContainerInfoId == 0)
                {
                    _errorMessageList.Add("「コンテナNO」が選択されていません。");
                    _editedInspectionData.ContainerInfoIdBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_editedInspectionData.InspectionCd))
                {
                    _errorMessageList.Add("「検査」が選択されていません。");
                    _editedInspectionData.InspectionCdBackColor = DefaultColor.ErrorColor;
                }

                if (_editedInspectionData.InspectionContentsDiv == null || _editedInspectionData.InspectionContentsDiv == 0)
                {
                    _errorMessageList.Add("「検査内容」が選択されていません。");
                    _editedInspectionData.InspectionContentsDivBackColor = DefaultColor.ErrorColor;
                }

                if (!_editedInspectionData.SamplePermitNo.MatchesSamplePermitNoFormat())
                {
                    _editedInspectionData.SamplePermitNoBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「見本持出許可番号」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)8文字以下で入力してください。");
                }

                if (!_editedInspectionData.Reseal1.MatchesResealFormat())
                {
                    _editedInspectionData.Reseal1BackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「Reseal」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");
                }

                if (!_editedInspectionData.Reseal2.MatchesResealFormat())
                {
                    _editedInspectionData.Reseal2BackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「Reseal」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");
                }

                if (!_editedInspectionData.Reseal3.MatchesResealFormat())
                {
                    _editedInspectionData.Reseal3BackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「Reseal」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");
                }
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
            _editedInspectionData.ContainerInfoIdBackColor = DefaultColor.BackColor;
            _editedInspectionData.InspectionCdBackColor = DefaultColor.BackColor;
            _editedInspectionData.InspectionContentsDivBackColor = DefaultColor.BackColor;
            _editedInspectionData.SamplePermitNoBackColor = DefaultColor.BackColor;
            _editedInspectionData.Reseal1BackColor = DefaultColor.BackColor;
            _editedInspectionData.Reseal2BackColor = DefaultColor.BackColor;
            _editedInspectionData.Reseal3BackColor = DefaultColor.BackColor;
        }

        private void DisableForReturnCheckBox()
        {
            Logger.WriteMethodStarted(_userName, nameof(DisableForReturnCheckBox));
            try
            {
                if (_inspectionMethodList.FindValue5ByCommonCd(_editedInspectionData.InspectionContentsDiv.ToString()) == "1")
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
    }
}
