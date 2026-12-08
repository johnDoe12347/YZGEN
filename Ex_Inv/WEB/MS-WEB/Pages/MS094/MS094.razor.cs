using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared;
using Radzen;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;

namespace MS_WEB.Pages.MS094
{
    public partial class MS094 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS094;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonCommandService MsmCommonCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS094> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MsmCommon> _msmCommonList = new();
        private List<CommonDataForGridView> _commonGridViewDataList = new();
        private HashSet<CommonDataForGridView> _selectedCommonList = new();
        private List<string> _errorMessageList = new();

        private MsmCommon _msmCommon = new();
        private CommonDataForGridView _editedCommonData = new();
        private User _user = new();
        private CrudMode _crudMode = CrudMode.Read;

        private string _userName = "";
        private string _commonDivBackColor = "";
        private string _commonCdBackColor = "";

        private bool _showsModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isReloadProcessing = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadLatestCommonDataAsync();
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

        private async Task LoadLatestCommonDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadLatestCommonDataAsync));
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
            Logger.WriteMethodFinished(_userName, nameof(LoadLatestCommonDataAsync));
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                _msmCommonList = await MsmCommonQueryService.FetchAllAsync();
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
                _commonGridViewDataList = new();

                foreach (var common in _msmCommonList)
                {
                    var commonDataForView = new CommonDataForGridView(common);
                    _commonGridViewDataList.Add(commonDataForView);
                }

                if (IsSelectingOneCommon())
                {
                    var selectedCommon = _selectedCommonList.First();

                    _selectedCommonList = _commonGridViewDataList
                        .Where(x =>
                            x.CommonDiv == selectedCommon.CommonDiv
                            && x.CommonCd == selectedCommon.CommonCd)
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

                _editedCommonData = new();
                _selectedCommonList = new();
                await LoadLatestCommonDataAsync();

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
                _editedCommonData = new CommonDataForGridView();

                ResetInputErrors();
                _crudMode = CrudMode.Create;

                await Task.Run(() =>
                {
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
                if (!IsSelectingCommons())
                    return;

                if (!IsSelectingOneCommon())
                {
                    _errorMessageList.Clear();
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                _editedCommonData = _selectedCommonList.First().Clone();

                ResetInputErrors();
                _crudMode = CrudMode.Update;

                await Task.Run(() =>
                {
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
                if (!IsSelectingCommons())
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
                if (IsSelectingCommons())
                    _editedCommonData = _selectedCommonList.First().Clone();

                if (_crudMode == CrudMode.Delete)
                    _selectedCommonList = new();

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
                await ValidateEditedCommonsAsync();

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
                await SaveMsmCommonAsync();

                _selectedCommonList = new();
                _selectedCommonList.Add(_editedCommonData);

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
                await DeleteMsmCommonsAsync();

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

                await LoadLatestCommonDataAsync();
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

        private async ValueTask ValidateEditedCommonsAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateEditedCommonsAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (!_editedCommonData.CommonDiv.MatchesCommonDivFormat())
                {
                    _commonDivBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「共通区分」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)8文字以下で入力してください。");
                }

                if (!_editedCommonData.CommonCd.MatchesCommonCdFormat())
                {
                    _commonCdBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「共通コード」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)8文字以下で入力してください。");
                }

                if (_crudMode == CrudMode.Create && !_errorMessageList.Any())
                {
                    if (await MsmCommonQueryService.HasSameCommonAsync(_editedCommonData.CommonDiv, _editedCommonData.CommonCd))
                    {
                        _commonDivBackColor = DefaultColor.ErrorColor;
                        _commonCdBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("既に存在するため、保存できません。");
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateEditedCommonsAsync));
        }

        private async ValueTask SaveMsmCommonAsync()
        {
            var commonToSave = _editedCommonData.ConvertToMsmCommon();
            commonToSave.LastUpdatedByCd = _userName;
            await MsmCommonCommandService.SaveAsync(commonToSave);

        }

        private async ValueTask DeleteMsmCommonsAsync()
        {
            var deleteCommonList = _selectedCommonList
                    .Select(x => x.ConvertToMsmCommon())
                    .ToList();

            foreach (var common in deleteCommonList)
                common.LastUpdatedByCd = _userName;

            await MsmCommonCommandService.DeleteAsync(deleteCommonList);
        }

        private void ResetInputErrors()
        {
            _commonDivBackColor = DefaultColor.BackColor;
            _commonCdBackColor = DefaultColor.BackColor;
        }

        private bool IsSelectingCommons()
        {
            return _selectedCommonList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneCommon()
        {
            return _selectedCommonList?.Count(x => x is not null) == 1;
        }

        private string CurrentSelectedCommonDataCountLabel
            => $"選択中：{_selectedCommonList.Count}/{_commonGridViewDataList.Count}";

        private string GetSelectedCommonDataRowStyle(CommonDataForGridView commonData, int rowIndex)
        {
            return _selectedCommonList.Contains(commonData) ? ListStyle.Row.Selected : "";
        }
    }
}
