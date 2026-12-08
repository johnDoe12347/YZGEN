using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS092
{
    public partial class MS092 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS092;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmMenuAuthorityQueryService MsmMenuAuthorityQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMsmMenuAuthorityCommandService MsmMenuAuthorityCommandService { get; set; } = null!;
        [Inject]
        public ILogger<MS092> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MenuAuthorityDataForGridView> _menuAuthorityGridViewDataList = new();
        private HashSet<MenuAuthorityDataForGridView> _selectedMenuAuthorityList = new();
        private List<MenuAuthorityDataForGridView> _detailMenuAuthorityForViewList = new();
        private HashSet<MenuAuthorityDataForGridView> _selectedDetailMenuAuthorityList = new();
        private List<MsmMenuAuth> _msmMenuAuthorityList = new();
        private List<MsmCommon> _msmMenuAuthorityCommonList = new();
        private List<MsmCommon> _msmMenuFunctionCommonList = new();
        private List<MsmCommon> _msmSpecifyKindCommonList = new();
        private List<MsmCommon> _msmUseCdCommonList = new();
        private List<User> _userList = new();
        private List<string> _errorMessageList = new();
        private User _user = new();

        private CrudMode _crudMode = CrudMode.Read;

        private string _userName = "";
        private string _groupCd;
        private string _userCd;
        private string _groupCdBackColor;
        private string _userCdBackColor;

        private int _specifyKind;

        private bool _showsModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isSpecifyKindRadioDisable;
        private bool _isHideRegisterColumn;
        private bool _isGroupCdDisable;
        private bool _isUserCdDisable;
        private bool _isReloadProcessing = false;
        private bool _showsAnotherUserErrorMessageModal = false;
        private bool _isYesButtonDisabled = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadLatestDataAsync();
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
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
        }

        private async Task LoadLatestDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadLatestDataAsync));
            try
            {
                await LoadCurrentMasterDataAsync();
                CreateDisplayData();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadLatestDataAsync));
        }

        private async Task LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                _msmMenuAuthorityList = await MsmMenuAuthorityQueryService.FetchAllAsync();
                _msmMenuAuthorityCommonList = await MsmCommonQueryService.FetchMenuAuthorityAsync();
                _msmMenuFunctionCommonList = await MsmCommonQueryService.FetchMenuFunctionAsync();
                _msmSpecifyKindCommonList = await MsmCommonQueryService.FetchSpecifyKindAsync();
                _msmUseCdCommonList = await MsmCommonQueryService.FetchUseCdAsync();
                _userList = await UsersQueryService.FetchAllAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private void CreateDisplayData()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayData));
            try
            {
                _menuAuthorityGridViewDataList.Clear();
                _selectedMenuAuthorityList.Clear();

                foreach (var menuAuthority in _msmMenuAuthorityList)
                {
                    var menuAuthorityGridViewData = new MenuAuthorityDataForGridView(menuAuthority, _msmMenuAuthorityCommonList, _msmSpecifyKindCommonList, _msmUseCdCommonList);
                    _menuAuthorityGridViewDataList.Add(menuAuthorityGridViewData);
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
                _menuAuthorityGridViewDataList = null;
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayData));
        }

        private async Task SpecifyKindRadioButton_OnChangeAsync(int specifyKind)
        {
            Logger.WriteMethodStarted(_userName, nameof(SpecifyKindRadioButton_OnChangeAsync));
            try
            {
                if (specifyKind == 1)
                {
                    _isGroupCdDisable = false;
                    _isUserCdDisable = true;
                }
                else
                {
                    _isGroupCdDisable = true;
                    _isUserCdDisable = false;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SpecifyKindRadioButton_OnChangeAsync));
        }

        private async Task RedisplayButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RedisplayButton_OnClickAsync));
            try
            {
                if (_isReloadProcessing)
                    return;

                _isReloadProcessing = true;
                await LoadLatestDataAsync();

                if (_errorMessageList.Any())
                    return;

                _isReloadProcessing = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(RedisplayButton_OnClickAsync));
        }

        private async Task ShowRegisterModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowRegisterModalButton_OnClickAsync));
            try
            {
                ResetInputErrors();

                await Task.Run(() =>
                {
                    _crudMode = CrudMode.Create;
                    _isHideRegisterColumn = true;
                    _isSpecifyKindRadioDisable = false;
                    _specifyKind = 1;
                    _isGroupCdDisable = false;
                    _isUserCdDisable = true;

                    CreateDataForSaveDisplay();

                    _showsModal = true;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowRegisterModalButton_OnClickAsync));
        }

        private async Task ShowEditModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowEditModalButton_OnClickAsync));
            try
            {
                if (!IsSelectingMenuAuthorities())
                    return;

                if (!IsSelectingOneMenuAuthority())
                {
                    _errorMessageList.Clear();
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                ResetInputErrors();

                await Task.Run(() =>
                {
                    _crudMode = CrudMode.Update;
                    _isHideRegisterColumn = false;
                    _isSpecifyKindRadioDisable = true;
                    _specifyKind = 1;
                    _isGroupCdDisable = true;
                    _isUserCdDisable = true;

                    CreateDataForSaveDisplay();
                    _showsModal = true;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowEditModalButton_OnClickAsync));
        }

        private void CreateDataForSaveDisplay()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDataForSaveDisplay));
            try
            {
                int _registSpecifyKind;
                string _useCd;

                _detailMenuAuthorityForViewList.Clear();
                _selectedDetailMenuAuthorityList.Clear();
                _groupCd = null;
                _userCd = null;

                if (_crudMode == CrudMode.Create)
                {
                    _registSpecifyKind = 1;
                    _useCd = null;
                }
                else
                {
                    if (!IsSelectingMenuAuthorities())
                        return;

                    _registSpecifyKind = _selectedMenuAuthorityList.ToList().First().SpecifyKind;
                    _useCd = _selectedMenuAuthorityList.ToList().First().UseCd;

                    _specifyKind = _registSpecifyKind;

                    if (_specifyKind == 1)
                        _groupCd = _selectedMenuAuthorityList.ToList().First().UseNm;
                    else
                        _userCd = _selectedMenuAuthorityList.ToList().First().UseNm;
                }

                foreach (var msmMenuAuthorityCommon in _msmMenuAuthorityCommonList)
                {
                    var editedMenuAuthority = new MenuAuthorityDataForGridView();

                    var menuAuthority = _msmMenuAuthorityList.FindBySpecifyKindUseCdAndMenuCd(_registSpecifyKind, _useCd, msmMenuAuthorityCommon.CommonCd);

                    editedMenuAuthority.SpecifyKind = menuAuthority == null ? 0 : menuAuthority.SpecifyKind;
                    editedMenuAuthority.AlreadyRegistered = editedMenuAuthority.SpecifyKind == 0 ? "" : "登録済";
                    editedMenuAuthority.UseCd = menuAuthority == null ? string.Empty : menuAuthority.UseCd;
                    editedMenuAuthority.MenuCd = msmMenuAuthorityCommon.CommonCd;
                    editedMenuAuthority.MenuNm = msmMenuAuthorityCommon.Value1;
                    editedMenuAuthority.FunctionGroup = _msmMenuFunctionCommonList.FindValueOneByCommonCd(msmMenuAuthorityCommon.Value2);
                    editedMenuAuthority.UpdateDt = menuAuthority == null ? null : menuAuthority.UpdateDt;

                    if (_crudMode == CrudMode.Update && editedMenuAuthority.SpecifyKind != 0)
                        _selectedDetailMenuAuthorityList.Add(editedMenuAuthority);

                    _detailMenuAuthorityForViewList.Add(editedMenuAuthority);
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDataForSaveDisplay));
        }

        private async Task ShowDeletePopupDialogButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowDeletePopupDialogButton_OnClickAsync));
            try
            {
                _isYesButtonDisabled = false;

                if (!IsSelectingMenuAuthorities())
                    return;

                await Task.Run(() =>
                {
                    _showsConfirmationModal = true;
                    _crudMode = CrudMode.Delete;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowDeletePopupDialogButton_OnClickAsync));
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                _isYesButtonDisabled = false;

                if (_crudMode == CrudMode.Create)
                    await ValidateMenuAuthorityAsync();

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
                _isYesButtonDisabled = true;
                var msmMenuAuthToSaveList = new List<MsmMenuAuth>();

                if (_crudMode == CrudMode.Create)
                {
                    _selectedDetailMenuAuthorityList.All(menuAuthority => { menuAuthority.SpecifyKind = _specifyKind; return true; });

                    if (_specifyKind == 1)
                        _selectedDetailMenuAuthorityList.All(menuAuthority => { menuAuthority.UseCd = _groupCd; return true; });
                    else
                        _selectedDetailMenuAuthorityList.All(menuAuthority => { menuAuthority.UseCd = _userCd; return true; });

                    foreach (var detailMenuAuthority in _selectedDetailMenuAuthorityList)
                    {

                        var msmMenuAuthToSave = detailMenuAuthority.ConvertToMsmMenuAuth();
                        msmMenuAuthToSave.LastUpdatedByCd = _userName;
                        msmMenuAuthToSaveList.Add(msmMenuAuthToSave);
                    }

                    await MsmMenuAuthorityCommandService.SaveAsync(msmMenuAuthToSaveList);
                }
                else
                {
                    if (!IsSelectingMenuAuthorities())
                        return;

                    _selectedDetailMenuAuthorityList.All(menuAuthority => { menuAuthority.SpecifyKind = _selectedMenuAuthorityList.First().SpecifyKind; return true; });
                    _selectedDetailMenuAuthorityList.All(menuAuthority => { menuAuthority.UseCd = _selectedMenuAuthorityList.First().UseCd; return true; });

                    foreach (var detailMenuAuthority in _selectedDetailMenuAuthorityList)
                    {
                        var msmMenuAuthToSave = detailMenuAuthority.ConvertToMsmMenuAuth();
                        msmMenuAuthToSave.LastUpdatedByCd = _userName;
                        msmMenuAuthToSaveList.Add(msmMenuAuthToSave);
                    }

                    await MsmMenuAuthorityCommandService.UpdateAsync(msmMenuAuthToSaveList, _selectedMenuAuthorityList.ToList());
                }

                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
            }
            catch (InvalidOperationException ex)
            {
                Logger.WriteExpectedExceptionOccured(ex);
                _showsAnotherUserErrorMessageModal = true;
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private async Task YesForDeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesForDeleteButton_OnClickAsync));
            try
            {
                _isYesButtonDisabled = true;
                var msmMenuAuthToDeleteList = new List<MsmMenuAuth>();

                foreach (var selectedMenuAuthority in _selectedMenuAuthorityList)
                {
                    var msmMenuAuthToDelete = selectedMenuAuthority.ConvertToMsmMenuAuth();
                    msmMenuAuthToDelete.LastUpdatedByCd = _userName;
                    msmMenuAuthToDeleteList.Add(msmMenuAuthToDelete);
                }

                await MsmMenuAuthorityCommandService.DeleteAsync(msmMenuAuthToDeleteList);

                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesForDeleteButton_OnClickAsync));
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                _showsSavedMessageModal = false;
                _showsConfirmationModal = false;

                if (_errorMessageList.Any())
                {
                    _errorMessageList.Clear();
                    _isReloadProcessing = false;
                    Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
                    return;
                }

                await LoadLatestDataAsync();
                await EditCancelButton_OnClickAsync();
            }
            catch (Exception ex)
            {
                _isReloadProcessing = false;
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
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NoButton_OnClickAsync));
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
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _crudMode = CrudMode.Read;
                    _showsModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseDialogAsync));
        }

        private async ValueTask ValidateMenuAuthorityAsync()
        {
            _errorMessageList.Clear();
            ResetInputErrors();

            if (_specifyKind == 1)
                await ValidateGroupCdAsync();

            if (_specifyKind == 2)
                await ValidateUserCdAsync();
        }

        private async ValueTask ValidateGroupCdAsync()
        {
            if (string.IsNullOrWhiteSpace(_groupCd))
            {
                _errorMessageList.Add("「使用グループ」を選択してください。");
                _groupCdBackColor = DefaultColor.ErrorColor;
                return;
            }

            if (await MsmMenuAuthorityQueryService.HasSameMenuAuthAsync(_specifyKind, _groupCd))
            {
                _errorMessageList.Add("既に登録されている「指定種別」と「使用グループ」の組み合わせです。組み合わせ内容を変更してください。");
                _groupCdBackColor = DefaultColor.ErrorColor;
                return;
            }
        }

        private async ValueTask ValidateUserCdAsync()
        {
            if (string.IsNullOrWhiteSpace(_userCd))
            {
                _errorMessageList.Add("「使用者コード」を選択してください。");
                _userCdBackColor = DefaultColor.ErrorColor;
                return;
            }

            if (await MsmMenuAuthorityQueryService.HasSameMenuAuthAsync(_specifyKind, _userCd))
            {
                _errorMessageList.Add("既に登録されている「指定種別」と「使用者コード」の組み合わせです。組み合わせ内容を変更してください。");
                _userCdBackColor = DefaultColor.ErrorColor;
                return;
            }
        }

        private void ResetInputErrors()
        {
            _groupCdBackColor = DefaultColor.BackColor;
            _userCdBackColor = DefaultColor.BackColor;
        }

        private bool IsSelectingMenuAuthorities()
        {
            return _selectedMenuAuthorityList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneMenuAuthority()
        {
            return _selectedMenuAuthorityList?.Count(x => x is not null) == 1;
        }

        private string CurrentSelectedMenuAuthorityDataCountLabel
            => $"選択中：{_selectedMenuAuthorityList.Count}/{_menuAuthorityGridViewDataList.Count}";

        private string CurrentSelectedMenuAuthorityDataDetailCountLabel
            => $"選択中：{_selectedDetailMenuAuthorityList.Count}/{_detailMenuAuthorityForViewList.Count}";

        private string GetSelectedMenuAuthorityDataRowStyle(MenuAuthorityDataForGridView menuAuthorityData, int rowIndex)
        {
            return _selectedMenuAuthorityList.Contains(menuAuthorityData) ? ListStyle.Row.Selected : "";
        }

        private string GetSelectedMenuAuthorityDataDetailRowStyle(MenuAuthorityDataForGridView menuAuthorityData, int rowIndex)
        {
            return _selectedDetailMenuAuthorityList.Contains(menuAuthorityData) ? ListStyle.Row.Selected : "";
        }

        private async Task ShowReturnEditModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsAnotherUserErrorMessageModal = false;
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _isReloadProcessing = false;
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ReloadModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await LoadLatestDataAsync();
                await EditCancelButton_OnClickAsync();
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }
    }
}
