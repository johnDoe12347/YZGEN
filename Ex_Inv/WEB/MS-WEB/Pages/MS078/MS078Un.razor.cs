using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS078
{
    public partial class MS078Un : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS078;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmImdgUnQueryService MsmImdgUnQueryService { get; set; } = null!;
        [Inject]
        public IMsmImdgUnCommandService MsmImdgUnCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS078Un> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MsmImdgUn> _unList = new();
        private List<ImdgUnDataForView> _unDataForViewList = new();
        private List<string> _errorMessageList = new();
        private HashSet<ImdgUnDataForView> _selectedUnList = new();

        private ImdgUnDataForView? _editedUnData = new();
        private User _user = new();
        private CrudMode _crudMode = CrudMode.Read;

        private string _userName = "";
        private string _operatorCd;
        private string _unCdBackColor;
        private string _unNmBackColor;
        private bool _showsRegistrationModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isReloadProcessing = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ReloadButton_OnClickAsync));

            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ReloadButton_OnClickAsync));
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async Task ReloadButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ReloadButton_OnClickAsync));

            try
            {
                if (_isReloadProcessing)
                    return;

                _isReloadProcessing = true;

                _editedUnData = new();
                _selectedUnList = new();
                await CreateDisplayDataAsync();
                StateHasChanged();

                if (_errorMessageList.Any())
                    return;

                _isReloadProcessing = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ReloadButton_OnClickAsync));
        }

        private async Task CreateButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateButton_OnClickAsync));

            try
            {
                ResetInputErrors();
                _editedUnData = new();
                _crudMode = CrudMode.Create;
                _showsRegistrationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CreateButton_OnClickAsync));
        }

        private async Task EditButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(EditButton_OnClickAsync));

            try
            {
                if (!IsSelectingUns())
                    return;

                if (!IsSelectingOneUn())
                {
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                ResetInputErrors();
                _editedUnData = _selectedUnList.First().Clone();
                _crudMode = CrudMode.Update;
                _showsRegistrationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(EditButton_OnClickAsync));
            }
        }

        private async Task DeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DeleteButton_OnClickAsync));

            try
            {
                if (!IsSelectingUns())
                    return;

                _crudMode = CrudMode.Delete;
                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(DeleteButton_OnClickAsync));
            }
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
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(SaveButton_OnClickAsync));
            }
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));

            try
            {
                if (_crudMode == CrudMode.Delete)
                {
                    var deleteUnList = _selectedUnList
                        .Select(un => un.ConvertToMsmImdgUn(_userName))
                        .ToList();

                    await MsmImdgUnCommandService.DeleteAsync(deleteUnList);
                }
                else
                {
                    var unDataToSave = _editedUnData.ConvertToMsmImdgUn(_userName);
                    var imdgScreenNo = 2;
                    unDataToSave.ImdgUnDiv = imdgScreenNo;

                    await MsmImdgUnCommandService.SaveAsync(unDataToSave);

                    _selectedUnList = new();
                    _selectedUnList.Add(_editedUnData);
                }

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

        private async Task CloseRegistrationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseRegistrationModalButton_OnClickAsync));

            try
            {
                _showsRegistrationModal = false;

                if (_crudMode == CrudMode.Delete)
                    _selectedUnList = new();

                await CloseMessageModalButton_OnClickAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseRegistrationModalButton_OnClickAsync));
        }

        private async Task CancelButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CancelButton_OnClickAsync));

            try
            {
                _showsRegistrationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CancelButton_OnClickAsync));
        }

        private async Task NoButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NoButton_OnClickAsync));

            try
            {
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(NoButton_OnClickAsync));
        }

        private async Task CloseMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseMessageModalButton_OnClickAsync));

            try
            {
                if (_errorMessageList.Any())
                {
                    _errorMessageList.Clear();
                    _isReloadProcessing = false;
                    Logger.WriteMethodFinished(_userName, nameof(CloseMessageModalButton_OnClickAsync));
                    return;
                }

                await Task.Run(() =>
                {
                    _crudMode = CrudMode.Read;
                    _errorMessageList.Clear();
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                });

                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                _isReloadProcessing = false;
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseMessageModalButton_OnClickAsync));
        }

        private async ValueTask CreateDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayDataAsync));

            try
            {
                var imdgUnList = new List<ImdgUnDataForView>();
                _unList = await MsmImdgUnQueryService.FetchUnAsync();

                foreach (var unData in _unList)
                {
                    ImdgUnDataForView imdgUnData = new ImdgUnDataForView(unData);
                    imdgUnList.Add(imdgUnData);
                }
                _unDataForViewList = imdgUnList;

                if (IsSelectingOneUn())
                {
                    var selectedUn = _selectedUnList.First().Clone();
                    _selectedUnList = _unDataForViewList
                        .Where(x =>
                            x.ImdgUnCd == selectedUn.ImdgUnCd
                            && x.ImdgUnDiv == 2)
                        .ToHashSet();
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayDataAsync));
        }

        private bool IsSelectingUns()
        {
            return _selectedUnList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneUn()
        {
            return _selectedUnList?.Count(x => x is not null) == 1;
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateAsync));

            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (!_editedUnData.ImdgUnCd.MatchesUnCdFormat())
                {
                    _errorMessageList.Add("「危険品UNコード」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)4文字以下で入力してください。");
                    _unCdBackColor = DefaultColor.ErrorColor;
                }
                else
                {
                    if (_crudMode == CrudMode.Create)
                    {
                        var targetUn = await MsmImdgUnQueryService.FetchByUnDivAndUnCdAsync(_editedUnData.ImdgUnCd);

                        if (targetUn != null)
                        {
                            _errorMessageList.Add("既に同じ危険品が登録されています。");
                            _unCdBackColor = DefaultColor.ErrorColor;
                        }
                    }
                }

                if (!_editedUnData.ImdgUnNm.MatchesUnNmFormat())
                {
                    _errorMessageList.Add("「危険品UN名」は20文字以下で入力してください。");
                    _unNmBackColor = DefaultColor.ErrorColor;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ValidateAsync));
        }

        private void ResetInputErrors()
        {
            _unCdBackColor = DefaultColor.BackColor;
            _unNmBackColor = DefaultColor.BackColor;
        }

        private string GetSelectedRowStyle(ImdgUnDataForView imgUnData, int rowIndex)
        {
            return _selectedUnList.Contains(imgUnData) ? ListStyle.Row.Selected : "";
        }

        private string CurrentSelectedUnDataCountLabel
           => $"選択中：{_selectedUnList.Count}/{_unDataForViewList.Count}";
    }
}
