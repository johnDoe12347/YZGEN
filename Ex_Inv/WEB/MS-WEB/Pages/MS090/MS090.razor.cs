using Microsoft.AspNetCore.Components;
using MS_WEB.Services.Interfaces;
using MS_WEB.Data;
using MS_WEB.Shared.Extensions;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Shared.CommonWrappers;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.User.FunctionAuthorities;
using MS_WEB.Shared;

namespace MS_WEB.Pages.MS090
{
    public partial class MS090 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS090;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IUsersCommandService UsersCommandService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS090> Logger { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        private User _operatingUser = new User();

        private List<User> _users = new();
        private List<UserGroup> _userGroups = new();
        private HashSet<User> _selectedUsers = new();
        private User _editedUser = new NewUser();
        private bool _showsEditModal = false;
        private bool _showsDeleteModal = false;
        private List<string> _errorMessages = new();

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_operatingUser.Name);
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_operatingUser, this);
                await LoadCurrentUserDataAsync();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_operatingUser.Name);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            var userName = await authenticationStateTask.GetUserNameAsync();
            _operatingUser = await UsersQueryService.FetchByUserName(userName);
        }

        private async ValueTask LoadCurrentUserDataAsync()
        {
            _users = await UsersQueryService.FetchAllAsync();
            _userGroups = await MsmCommonQueryService.FetchUserGroupsAsync();
            _selectedUsers.Clear();
        }

        private async Task ReloadButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_operatingUser.Name);
            try
            {
                await LoadCurrentUserDataAsync();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_operatingUser.Name);
        }

        private void OpenCreateModal()
        {
            _editedUser = new NewUser();
            _showsEditModal = true;
        }

        private void CreateModalDisplayButton_OnClick()
        {
            Logger.WriteMethodStarted(_operatingUser.Name);
            try
            {
                OpenCreateModal();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_operatingUser.Name);
        }

        private void OpenUpdateModal()
        {
            if (!IsSelectingSingleUser())
                throw new InvalidOperationException("編集するユーザーを1人のみ選択してください。");

            _editedUser = _selectedUsers.Single().Clone();
            _showsEditModal = true;
        }

        private void UpdateModalDisplayButton_OnClick()
        {
            Logger.WriteMethodStarted(_operatingUser.Name);
            try
            {
                OpenUpdateModal();
            }
            catch (InvalidOperationException ex)
            {
                OpenErrorModal(ex);
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_operatingUser.Name);
        }

        private void OpenDeleteModal()
        {
            if (!IsSelectingUsers())
                throw new InvalidOperationException("ユーザーを選択してください。");

            _showsDeleteModal = true;
        }

        private void DeleteModalDisplayButton_OnClick()
        {
            Logger.WriteMethodStarted(_operatingUser.Name);
            try
            {
                OpenDeleteModal();
            }
            catch (InvalidOperationException ex)
            {
                OpenErrorModal(ex);
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_operatingUser.Name);
        }

        private bool IsSelectingUsers()
            => _selectedUsers.Any();

        private bool IsSelectingSingleUser()
            => IsSelectingUsers() && _selectedUsers.Count == 1;

        private bool ShowsErrorModal()
            => _errorMessages.Any();

        private void OpenErrorModal(Exception exception)
        {
            _errorMessages = new() { exception.Message };
        }

        private void ErrorModalCloseButton_OnClick()
        {
            Logger.WriteMethodStarted(_operatingUser.Name);
            CloseErrorModal();
            Logger.WriteMethodFinished(_operatingUser.Name);
        }

        private void CloseErrorModal()
            => _errorMessages.Clear();

        private string GetAuthorityNameByAuthorityType(FunctionAuthority authority)
            => authority != null ? authority.AuthorityName : "";

        private string GetSelectedUserFunctionRowStyle(User user, int rowIndex)
        {
            return _selectedUsers.Contains(user) ? ListStyle.Row.Selected : "";
        }

        private string CurrentSelectedUserDataCountLabel
            => $"選択中：{_selectedUsers.Count}/{_users.Count}";
        private bool CheckUsersSelected()
        {
            return _selectedUsers?.Any(x => x is not null) ?? false;
        }
    }
}