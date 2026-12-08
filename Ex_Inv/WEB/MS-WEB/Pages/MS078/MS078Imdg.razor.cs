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
    public partial class MS078Imdg : ComponentBase, IAppPage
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
        public ILogger<MS078Imdg> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MsmImdgUn> _imdgList = new();

        private List<ImdgUnDataForView> _imdgDataForViewList = new();
        private List<string> _errorMessageList = new();
        private HashSet<ImdgUnDataForView> _selectedImdgList = new();

        private ImdgUnDataForView? _editedImdgData = new();
        private User _user = new();
        private CrudMode _crudMode = CrudMode.Read;

        private string _userName = "";
        private string _operatorCd;
        private string _imdgCdBackColor;
        private string _imdgNmBackColor;
        private bool _showsRegistrationModal = false;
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
                await CreateDisplayDataAsync();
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

        private async Task ReloadButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ReloadButton_OnClickAsync));
            try
            {
                if (_isReloadProcessing)
                    return;

                _isReloadProcessing = true;
                _editedImdgData = new();
                _selectedImdgList = new();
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
                _editedImdgData = new();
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
                if (!IsSelectingImdgs())
                    return;

                if (!IsSelectingOneImdg())
                {
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                _editedImdgData = _selectedImdgList.First().Clone();
                _crudMode = CrudMode.Update;
                ResetInputErrors();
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
                if (!IsSelectingImdgs())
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
                    var deleteImdgList = _selectedImdgList
                        .Select(imdg => imdg.ConvertToMsmImdgUn(_userName))
                        .ToList();

                    await MsmImdgUnCommandService.DeleteAsync(deleteImdgList);
                }
                else
                {
                    var imdgDataToSave = _editedImdgData.ConvertToMsmImdgUn(_userName);
                    var imdgScreenNo = 1;
                    imdgDataToSave.ImdgUnDiv = imdgScreenNo;

                    await MsmImdgUnCommandService.SaveAsync(imdgDataToSave);

                    _selectedImdgList = new();
                    _selectedImdgList.Add(_editedImdgData);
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
                    _selectedImdgList = new();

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
                    _errorMessageList.Clear();
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _crudMode = CrudMode.Read;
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
                _imdgList = await MsmImdgUnQueryService.FetchImdgAsync();

                foreach (var imdgData in _imdgList)
                {
                    ImdgUnDataForView imdgUnData = new ImdgUnDataForView(imdgData);
                    imdgUnList.Add(imdgUnData);
                }

                _imdgDataForViewList = imdgUnList;

                if (IsSelectingOneImdg())
                {
                    var selectedImdg = _selectedImdgList.First().Clone();
                    _selectedImdgList = _imdgDataForViewList
                        .Where(x =>
                            x.ImdgUnCd == selectedImdg.ImdgUnCd
                            && x.ImdgUnDiv == 1)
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

        private bool IsSelectingImdgs()
        {
            return _selectedImdgList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneImdg()
        {
            return _selectedImdgList?.Count(x => x is not null) == 1;
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateAsync));

            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (!_editedImdgData.ImdgUnCd.MatchesImdgCdFormat())
                {
                    _errorMessageList.Add("「危険品IMDGコード」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)3文字以下で入力してください。");
                    _imdgCdBackColor = DefaultColor.ErrorColor;
                }
                else
                {
                    if (_crudMode == CrudMode.Create)
                    {
                        var targetImdg = await MsmImdgUnQueryService.FetchByImdgDivAndImdgCdAsync(_editedImdgData.ImdgUnCd);

                        if (targetImdg != null)
                        {
                            _errorMessageList.Add("既に同じ危険品が登録されています。");
                            _imdgCdBackColor = DefaultColor.ErrorColor;
                        }
                    }
                }

                if (!_editedImdgData.ImdgUnNm.MatchesImdgNmFormat())
                {
                    _errorMessageList.Add("「危険品IMDG名」は100文字以下で入力してください。");
                    _imdgNmBackColor = DefaultColor.ErrorColor;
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
            _imdgCdBackColor = DefaultColor.BackColor;
            _imdgNmBackColor = DefaultColor.BackColor;
        }

        private string GetSelectedRowStyle(ImdgUnDataForView imdgUnData, int rowIndex)
        {
            return _selectedImdgList.Contains(imdgUnData) ? ListStyle.Row.Selected : "";
        }

        private string CurrentSelectedImdgDataCountLabel
            => $"選択中：{_selectedImdgList.Count}/{_imdgDataForViewList.Count}";
    }
}