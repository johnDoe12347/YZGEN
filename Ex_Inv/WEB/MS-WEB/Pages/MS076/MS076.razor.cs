using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;

namespace MS_WEB.Pages.MS076
{
    public partial class MS076 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS076;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmCommonChangeQueryService MsmCommonChangeQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonChangeCommandService MsmCommonChangeCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS076> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MsmCommonChange> _msmCommonChangeList = new();
        private List<CommonChangeDataForGridView> _commonChangeGridViewDataList = new();
        private List<string> _errorMessageList = new();
        private HashSet<CommonChangeDataForGridView> _selectedCommonChangeList = new();

        private MsmCommonChange _msmCommonChange = new();
        private CommonChangeDataForGridView _editedCommonChangeData = new();
        private User _user = new();
        private CrudMode _crudMode = CrudMode.Read;

        private bool _showsModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isReloadProcessing = false;
        private string _userName = "";
        private string _commonDivBackColor = "";
        private string _commonCdBackColor = "";

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadLatestCommonChangeDataAsync();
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

        private async Task LoadLatestCommonChangeDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadLatestCommonChangeDataAsync));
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
            Logger.WriteMethodFinished(_userName, nameof(LoadLatestCommonChangeDataAsync));
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                _msmCommonChangeList = await MsmCommonChangeQueryService.FetchAllAsync();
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
                _commonChangeGridViewDataList = new();

                foreach (var commonChange in _msmCommonChangeList)
                {
                    var commonChangeDataForView = new CommonChangeDataForGridView(commonChange);
                    _commonChangeGridViewDataList.Add(commonChangeDataForView);
                }

                if (IsSelectingOneCommonChange())
                {
                    var selectedCommonChange = _selectedCommonChangeList.First();

                    _selectedCommonChangeList = _commonChangeGridViewDataList
                        .Where(x =>
                            x.CommonDiv == selectedCommonChange.CommonDiv
                            && x.CommonCd == selectedCommonChange.CommonCd)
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

                _editedCommonChangeData = new();
                _selectedCommonChangeList = new();
                await LoadLatestCommonChangeDataAsync();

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
                _editedCommonChangeData = new CommonChangeDataForGridView();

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
                if (!IsSelectingCommonChanges())
                    return;

                if (!IsSelectingOneCommonChange())
                {
                    _errorMessageList.Clear();
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                _editedCommonChangeData = _selectedCommonChangeList.First().Clone();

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
                if (!IsSelectingCommonChanges())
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
                if (IsSelectingCommonChanges())
                    _editedCommonChangeData = _selectedCommonChangeList.First().Clone();

                if (_crudMode == CrudMode.Delete)
                    _selectedCommonChangeList = new();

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
                await ValidateEditedCommonChangesAsync();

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
                var commonChangeToSave = _editedCommonChangeData.ConvertToMsmCommonChange(_userName);

                await MsmCommonChangeCommandService.SaveAsync(commonChangeToSave);

                _selectedCommonChangeList = new();
                _selectedCommonChangeList.Add(_editedCommonChangeData);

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
                var deleteCommonChangeList = _selectedCommonChangeList
                    .Select(x => x.ConvertToMsmCommonChange(_userName))
                    .ToList();

                await MsmCommonChangeCommandService.DeleteAsync(deleteCommonChangeList);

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

                await LoadLatestCommonChangeDataAsync();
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

        private async ValueTask ValidateEditedCommonChangesAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateEditedCommonChangesAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (!_editedCommonChangeData.CommonDiv.MatchesCommonDivFormat())
                {
                    _commonDivBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「共通区分」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)8文字以下で入力してください。");
                }

                if (!_editedCommonChangeData.CommonCd.MatchesCommonCdFormat())
                {
                    _commonCdBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「共通コード」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)8文字以下で入力してください。");
                }

                if (_crudMode == CrudMode.Create && !_errorMessageList.Any())
                {
                    if (await MsmCommonChangeQueryService.HasSameCommonChangesAsync(_editedCommonChangeData.CommonDiv, _editedCommonChangeData.CommonCd))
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
            Logger.WriteMethodFinished(_userName, nameof(ValidateEditedCommonChangesAsync));
        }

        private void ResetInputErrors()
        {
            _commonDivBackColor = DefaultColor.BackColor;
            _commonCdBackColor = DefaultColor.BackColor;
        }

        private bool IsSelectingCommonChanges()
        {
            return _selectedCommonChangeList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneCommonChange()
        {
            return _selectedCommonChangeList?.Count(x => x is not null) == 1;
        }

        private string CurrentSelectedCommonChangeCountLabel
            => $"選択中：{_selectedCommonChangeList.Count}/{_commonChangeGridViewDataList.Count}";

        private string GetSelectedRowStyle(CommonChangeDataForGridView commonChangeData, int rowIndex)
        {
            return _selectedCommonChangeList.Contains(commonChangeData) ? ListStyle.Row.Selected : "";
        }
    }
}
