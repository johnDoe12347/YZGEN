using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;

namespace MS_WEB.Pages.MS080
{
    public partial class MS080 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS080;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmHsItemQueryService MsmHsItemQueryService { get; set; } = null!;
        [Inject]
        public IMsmHsItemCommandService MsmHsItemCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS080> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MsmHsItem> _hsItemList = new();
        private List<HsItemDataForGridView> _hsItemGridViewList = new();

        private HashSet<HsItemDataForGridView> _selectedhsItemList = new();

        private List<string> _errorMessageList = new();

        private HsItemDataForGridView _editedMsmHsItemData = new();
        private User _user = new();
        private CrudMode _crudMode = CrudMode.Read;

        private bool _showsModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isReloadProcessing = false;
        private string _hsCdBackColor = DefaultColor.BackColor;
        private string _commodityNameEngBackColor = DefaultColor.BackColor;
        private string _commodityNmJpnBackColor = DefaultColor.BackColor;
        private string _userName = "";
        private string _operatorCd = "";

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadLatestHsItemDataAsync();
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

        private async Task LoadLatestHsItemDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadLatestHsItemDataAsync));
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
            Logger.WriteMethodFinished(_userName, nameof(LoadLatestHsItemDataAsync));
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                _hsItemList = await MsmHsItemQueryService.FetchAllAsync();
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
                _hsItemGridViewList = new();

                foreach (var hsItem in _hsItemList)
                {
                    var hsItemForView = new HsItemDataForGridView(hsItem);
                    _hsItemGridViewList.Add(hsItemForView);
                }

                if (IsSelectingOneHsItem())
                {
                    var hsItem = _selectedhsItemList.First().Clone();

                    _selectedhsItemList = _hsItemGridViewList
                        .Where(x => x.HsCd == hsItem.HsCd)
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

        private async Task RedisplayButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RedisplayButton_OnClickAsync));
            try
            {
                if (_isReloadProcessing)
                    return;

                _isReloadProcessing = true;

                _editedMsmHsItemData = new();
                _selectedhsItemList = new();

                await LoadLatestHsItemDataAsync();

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
                _editedMsmHsItemData = new();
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
                if (!IsSelectingHsItem())
                    return;

                if (!IsSelectingOneHsItem())
                {
                    _errorMessageList.Clear();
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                _editedMsmHsItemData = _selectedhsItemList.First().Clone();
                ResetInputErrors();

                await Task.Run(() =>
                {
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
                if (!IsSelectingHsItem())
                    return;

                await Task.Run(() =>
                {
                    _crudMode = CrudMode.Delete;
                    _showsConfirmationModal = true;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowDeleteModalButton_OnClickAsync));
        }

        private async Task CloseDialogAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDialogAsync));
            try
            {
                if (_crudMode == CrudMode.Delete)
                    _selectedhsItemList = new();

                if (IsSelectingHsItem())
                    _editedMsmHsItemData = _selectedhsItemList.First().Clone();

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
                await ValidateEditedHsItemAsync();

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
                await SaveMsmHsItemAsync();

                _selectedhsItemList = new();
                _selectedhsItemList.Add(_editedMsmHsItemData);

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
                await DeleteMsmHsItemsAsync();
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

                await LoadLatestHsItemDataAsync();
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

        private async ValueTask ValidateEditedHsItemAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateEditedHsItemAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (!_editedMsmHsItemData.HsCd.MatchesHsCdFormat())
                {
                    _hsCdBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「品目コード」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)10文字以下で入力してください。");
                }

                if (!_editedMsmHsItemData.CommodityNmEng.MatchesCommodityNameEngFormat())
                {
                    _commodityNameEngBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「品目名（英）」は半角英数字(記号「!\"#%&'()*+,-./:;<=>?@」を許可)100文字以下で入力してください。");
                }

                if (string.IsNullOrWhiteSpace(_editedMsmHsItemData.CommodityNmJpn))
                {
                    _commodityNmJpnBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「品目名（日）」は100文字以下で入力してください。");
                }

                if (_crudMode == CrudMode.Create && !_errorMessageList.Any())
                {
                    if (await MsmHsItemQueryService.HasSameHsItemAsync(_editedMsmHsItemData.HsCd))
                    {
                        _errorMessageList.Add("既に存在するため、保存できません。");
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateEditedHsItemAsync));
        }

        private async ValueTask SaveMsmHsItemAsync()
        {
            var hsItemToSave = _editedMsmHsItemData.ConvertToMsmHsItem();
            hsItemToSave.LastUpdatedByCd = _userName;
            await MsmHsItemCommandService.SaveAsync(hsItemToSave);
        }

        private async ValueTask DeleteMsmHsItemsAsync()
        {
            var deleteHsItemList = _selectedhsItemList
                    .Select(x => x.ConvertToMsmHsItem())
                    .ToList();

            foreach (var hsItem in deleteHsItemList)
                hsItem.LastUpdatedByCd = _userName;

            await MsmHsItemCommandService.DeleteAsync(deleteHsItemList);

        }

        private void ResetInputErrors()
        {
            _hsCdBackColor = DefaultColor.BackColor;
            _commodityNameEngBackColor = DefaultColor.BackColor;
            _commodityNmJpnBackColor = DefaultColor.BackColor;
        }

        private bool IsSelectingHsItem()
        {
            return _selectedhsItemList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneHsItem()
        {
            return _selectedhsItemList?.Count(x => x is not null) == 1;
        }

        private string GetSelectedHsItemRowStyle(HsItemDataForGridView hsItemData, int rowIndex)
        {
            return _selectedhsItemList.Contains(hsItemData) ? ListStyle.Row.Selected : "";
        }

        private string CurrentSelectedHsItemCountLabel
           => $"選択中：{_selectedhsItemList.Count}/{_hsItemGridViewList.Count}";
    }
}
