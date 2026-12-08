using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared;
using MS_WEB.Services.Interfaces;
using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;

namespace MS_WEB.Pages.MS077
{
    public partial class MS077Contents : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS077;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmDamageQueryService MsmDamageQueryService { get; set; } = null!;
        [Inject]
        public IMsmDamageCommandService MsmDamageCommandService { get; set; } = null!;
        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS077Contents> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MsmDamage> _msmDamageContents = new();
        private List<DamageDataForGridView> _damageContentsGridViewDataList = new();
        private HashSet<DamageDataForGridView> _selectedDamageContentsList = new();
        private List<string> _errorMessageList = new();

        private DamageDataForGridView _editedDamageContentsData = new();
        private CrudMode _crudMode = CrudMode.Read;
        private User _user = new();

        private bool _showsModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsAnotherUserErrorMessageModal = false;
        private bool _isReloadProcessing = false;

        private string _userName = "";
        private string _operatorCd;
        private string _damagePartsContentsCdBackColor = "";
        private string _damagePartsContentsNmEngBackColor = "";
        private string _damagePartsContentsNmJpnBackColor = "";

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadLatestDamageContentsDataAsync();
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
            _operatorCd = _user.OperatorCode.Value;
        }

        private async Task LoadLatestDamageContentsDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadLatestDamageContentsDataAsync));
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
            Logger.WriteMethodFinished(_userName, nameof(LoadLatestDamageContentsDataAsync));
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                _msmDamageContents = await MsmDamageQueryService.FetchDamageContentsAsync();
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
                _damageContentsGridViewDataList = _msmDamageContents
                    .Select(x => new DamageDataForGridView(x))
                    .ToList();

                if (IsSelectingDamageContents())
                {
                    var damageContentsDiv = 2;
                    var selectedDamageConents = _selectedDamageContentsList.First().Clone();

                    _selectedDamageContentsList = _damageContentsGridViewDataList
                        .Where(x =>
                            x.DamagePartsContentsCd == selectedDamageConents.DamagePartsContentsCd
                            && x.DamagePartsContentsDiv == damageContentsDiv)
                        .ToHashSet();
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayData));
        }

        private async Task NavigateDamageCombinationsScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateDamageCombinationsScreen_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    var screenId = "/077/";
                    NavigationManager.NavigateTo(screenId, true);
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NavigateDamageCombinationsScreen_OnClickAsync));
        }

        private async Task RedisplayButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RedisplayButton_OnClickAsync));
            try
            {
                if (_isReloadProcessing) return;

                _isReloadProcessing = true;
                _showsAnotherUserErrorMessageModal = false;

                _editedDamageContentsData = new();
                _selectedDamageContentsList = new();

                await LoadLatestDamageContentsDataAsync();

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
                _editedDamageContentsData = new DamageDataForGridView();
                ResetInputErrors();

                await Task.Run(() =>
                {
                    _crudMode = CrudMode.Create;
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
                if (!IsSelectingDamageContents())
                    return;

                if (!IsSelectingOneDamageContents())
                {
                    _errorMessageList.Clear();
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                _editedDamageContentsData = _selectedDamageContentsList.First().Clone();

                await Task.Run(() =>
                {
                    ResetInputErrors();
                    _crudMode = CrudMode.Update;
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

        private async Task ShowDeleteModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowDeleteModalButton_OnClickAsync));
            try
            {
                if (!IsSelectingDamageContents())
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
            Logger.WriteMethodFinished(_userName, nameof(ShowDeleteModalButton_OnClickAsync));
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
                if (_crudMode == CrudMode.Delete)
                    _selectedDamageContentsList = new();

                if (IsSelectingDamageContents())
                    _editedDamageContentsData = _selectedDamageContentsList.First().Clone();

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

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                await ValidateEditedDamageContentsAsync();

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
                var damageToSave = _editedDamageContentsData.ConvertToMsmDamage(_userName);
                damageToSave.DamagePartsContentsDiv = 2;
                await MsmDamageCommandService.SaveDamagePartsContentsAsync(damageToSave);

                _selectedDamageContentsList = new();
                _selectedDamageContentsList.Add(_editedDamageContentsData);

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

        private async Task YesForDeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesForDeleteButton_OnClickAsync));
            try
            {
                var deleteDamageList = _selectedDamageContentsList
                    .Select(x => x.ConvertToMsmDamage(_userName))
                    .ToList();

                await MsmDamageCommandService.DeleteDamagePartsContentsAsync(deleteDamageList);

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

                await LoadLatestDamageContentsDataAsync();
                await CloseDialogAsync();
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

        private async ValueTask ValidateEditedDamageContentsAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateEditedDamageContentsAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (!_editedDamageContentsData.DamagePartsContentsCd.MatchesDamagePartsContentsCdFormat())
                {
                    _damagePartsContentsCdBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「ダメージ内容コード」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)2文字以下で入力してください。");
                }

                if (!_editedDamageContentsData.DamagePartsContentsNmEng.MatchesDamagePartsContentsNmEngFormat())
                {
                    _damagePartsContentsNmEngBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「ダメージ内容(英)」は半角英数字(記号「!\"#%&'()*+,-./:;<=>?@$[\\]^_`{|}~」を許可)30文字以下で入力してください。");
                }

                if (!_editedDamageContentsData.DamagePartsContentsNmJpn.MatchesDamagePartsContentsNmJpnFormat())
                {
                    _damagePartsContentsNmJpnBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「ダメージ内容(日)」は30文字以下で入力してください。\r\n");
                }

                if (_crudMode == CrudMode.Create && !_errorMessageList.Any())
                {
                    if (await MsmDamageQueryService.HasSameDamageContentsAsync(_editedDamageContentsData.DamagePartsContentsCd))
                    {
                        _damagePartsContentsCdBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("既に存在するため、保存できません。");
                    }
                }

                if (_crudMode != CrudMode.Create && !_errorMessageList.Any())
                {
                    if (!await MsmDamageQueryService.HasSameDamageContentsAsync(_editedDamageContentsData.DamagePartsContentsCd, _editedDamageContentsData.UpdateDt))
                    {
                        _damagePartsContentsCdBackColor = DefaultColor.ErrorColor;
                        _showsAnotherUserErrorMessageModal = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateEditedDamageContentsAsync));
        }

        private void ResetInputErrors()
        {
            _damagePartsContentsCdBackColor = DefaultColor.BackColor;
            _damagePartsContentsNmEngBackColor = DefaultColor.BackColor;
            _damagePartsContentsNmJpnBackColor = DefaultColor.BackColor;
        }

        private bool IsSelectingDamageContents()
        {
            return _selectedDamageContentsList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneDamageContents()
        {
            return _selectedDamageContentsList?.Count(x => x is not null) == 1;
        }

        private string CurrentSelectedDamageContentsCountLabel
            => $"選択中：{_selectedDamageContentsList.Count}/{_damageContentsGridViewDataList.Count}";

        private string GetSelectedRowStyle(DamageDataForGridView damageData, int rowIndex)
        {
            return _selectedDamageContentsList.Contains(damageData) ? ListStyle.Row.Selected : "";
        }

        private async Task ReloadModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!IsSelectingDamageContents())
                    return;

                if (!IsSelectingOneDamageContents())
                {
                    _errorMessageList.Clear();
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                await LoadLatestDamageContentsDataAsync();
                _showsAnotherUserErrorMessageModal = false;
                _showsConfirmationModal = false;
                _editedDamageContentsData = _selectedDamageContentsList.First().Clone();

                await Task.Run(() =>
                {
                    ResetInputErrors();
                    _crudMode = CrudMode.Update;
                    _showsModal = true;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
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
    }
}
