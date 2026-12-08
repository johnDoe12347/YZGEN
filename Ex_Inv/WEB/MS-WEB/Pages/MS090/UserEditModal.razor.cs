using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.CommonWrappers;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.User.FunctionAuthorities;
using MS_WEB.Shared.User.Groups;
using MS_WEB.Shared.User.OperatorCodes;

namespace MS_WEB.Pages.MS090
{
    public partial class UserEditModal : ComponentBase
    {

        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IUsersCommandService UsersCommandService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public ILogger<UserEditModal> Logger { get; set; } = null!;

        [Parameter]
        public User EditedUser { get; set; } = new NewUser();
        [Parameter]
        public bool IsDisplayed
        {
            get => _isDisplayed;
            set
            {
                if (_isDisplayed == value)
                    return;

                _isDisplayed = value;
                if (value is true)
                {
                    ActivateSaveButton();
                    SetInitialSelectedData();
                }
                IsDisplayedChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> IsDisplayedChanged { get; set; }
        [Parameter]
        public User OperatingUser { get; set; } = null!;
        [Parameter]
        public EventCallback OnClose { get; set; }

        private bool _isDisplayed = false;
        private List<MsmOperator> _operators = new();
        private List<UserGroup> _userGroups = new();
        private List<MenuFunction> _menuFunctions = new();
        private List<MenuFunctionAuthorityKind> _menuFunctionAuthorityKinds = new();
        private HashSet<FunctionAuthority> _removedUserFunctionAuthorities = new();
        private MenuFunction? _selectedMenuFunction;
        private MenuFunctionAuthorityKind? _selectedMenuFunctionAuthorityKind;
        private bool _showsSaveSuccessModal = false;
        private List<string> _errorMessages = new();
        private bool _deactivatesSaveButton = true;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            try
            {
                await LoadMasterDataAsync();
            }
            catch (Exception ex)
            {
                OpenUnknownErrorModal();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private async ValueTask LoadMasterDataAsync()
        {
            _operators = await MsmOperatorQueryService.FetchAllAsync();
            _userGroups = await MsmCommonQueryService.FetchUserGroupsAsync();
            _menuFunctions = await MsmCommonQueryService.FetchMenuFunctionsAsync();
            _menuFunctionAuthorityKinds = await MsmCommonQueryService.FetchMenuFunctionAuthorityKindsAsync();
        }

        private void SetInitialSelectedData()
        {
            if (EditedUser is NewUser newUser)
            {
                var firstUserGroupCode = _userGroups?.FirstOrDefault()?.Code ?? "";
                EditedUser.Group = new(firstUserGroupCode);
                var firstOperatorCode = _operators?.FirstOrDefault()?.OperatorCd ?? "";
                EditedUser.OperatorCode = new(firstOperatorCode);
            }
            _selectedMenuFunction = _menuFunctions.FirstOrDefault();
            _selectedMenuFunctionAuthorityKind = _menuFunctionAuthorityKinds.FirstOrDefault();
        }

        private void FunctionAuthorityAddingButton_OnClick()
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            try
            {
                AddFunctionAuthority();
            }
            catch (InvalidOperationException ex)
            {
                OpenErrorModal(ex);
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                OpenUnknownErrorModal();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private void GroupSelectBox_OnChange(ChangeEventArgs args)
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            try
            {
                var selectedGroup = args.Value.ToString();
                EditedUser.ApplicationClaims.Add(new Group(selectedGroup));
            }
            catch (Exception ex)
            {
                OpenUnknownErrorModal();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private void OperatorSelectBox_OnChange(ChangeEventArgs args)
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            try
            {
                var selectedOperator = args.Value.ToString();
                EditedUser.ApplicationClaims.Add(new OperatorCode(selectedOperator));
            }
            catch (Exception ex)
            {
                OpenUnknownErrorModal();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private void MenuFunctionSelectBox_OnChange(ChangeEventArgs args)
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            try
            {

                var selectedMenuFunctionCode = int.Parse(args.Value.ToString());
                _selectedMenuFunction = _menuFunctions
                    .Single(x => x.Code == selectedMenuFunctionCode);
            }
            catch (Exception ex)
            {
                OpenUnknownErrorModal();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private void MenuFunctionAuthorityKindSelectBox_OnChange(ChangeEventArgs args)
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            try
            {
                var selectedMenuFunctionAuthorityKindCode = int.Parse(args.Value.ToString());
                _selectedMenuFunctionAuthorityKind = _menuFunctionAuthorityKinds
                    .Single(x => x.Code == selectedMenuFunctionAuthorityKindCode);
            }
            catch (Exception ex)
            {
                OpenUnknownErrorModal();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private void AddFunctionAuthority()
        {
            if (!IsSelectingAddedMenuFunction())
                throw new InvalidOperationException("追加する機能を選択してください。");
            if (!IsSelectingAddedMenuFunctionAuthorityKind())
                throw new InvalidOperationException("追加する権限を選択してください。");

            var functionAuthority = new FunctionAuthority(_selectedMenuFunction, _selectedMenuFunctionAuthorityKind);
            EditedUser.FunctionAuthorities.Add(functionAuthority);
        }

        private bool IsSelectingAddedMenuFunction()
            => _selectedMenuFunction is not null;

        private bool IsSelectingAddedMenuFunctionAuthorityKind()
            => _selectedMenuFunctionAuthorityKind is not null;

        private void FunctionAuthorityRemovingButton_OnClick()
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            try
            {
                RemoveFunctionAuthority();
            }
            catch (Exception ex)
            {
                OpenUnknownErrorModal();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private void RemoveFunctionAuthority()
        {
            if (!IsSelectingRemovedUserFunctionAuthorities())
                return;

            EditedUser.FunctionAuthorities.Remove(_removedUserFunctionAuthorities.ToList());
            _removedUserFunctionAuthorities = new();
        }

        private bool IsSelectingRemovedUserFunctionAuthorities()
            => _removedUserFunctionAuthorities.Any();

        private async ValueTask SaveUserAsync()
        {
            DeactivateSaveButton();
            await UsersCommandService.SaveAsync(EditedUser, OperatingUser);
            OpenSaveSuccessModal();
        }

        private async Task UserSaveButton_OnClick()
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            try
            {
                await SaveUserAsync();
            }
            catch (InvalidIdentityException ex)
            {
                OpenErrorModal(ex);
                Logger.WriteExpectedExceptionOccured(ex);
                ActivateSaveButton();
            }
            catch (Exception ex)
            {
                OpenUnknownErrorModal();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private void ActivateSaveButton()
            => _deactivatesSaveButton = false;

        private void DeactivateSaveButton()
            => _deactivatesSaveButton = true;

        private async ValueTask CloseAsync()
        {
            _removedUserFunctionAuthorities.Clear();
            IsDisplayed = false;
            if (OnClose.HasDelegate)
                await OnClose.InvokeAsync();
        }

        private async Task CloseButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            try
            {
                await CloseAsync();
            }
            catch (Exception ex)
            {
                OpenUnknownErrorModal();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private void OpenSaveSuccessModal()
            => _showsSaveSuccessModal = true;

        private async Task SaveSuccessModalCloseButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            try
            {
                await CloseSaveSuccessModalAsync();
            }
            catch (Exception ex)
            {
                OpenUnknownErrorModal();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private async ValueTask CloseSaveSuccessModalAsync()
        {
            _showsSaveSuccessModal = false;
            await CloseAsync();
        }

        private bool ShowsErrorModal()
            => _errorMessages.Any();

        private void OpenErrorModal(Exception exception)
        {
            _errorMessages = new() { exception.Message };
        }
        private void OpenUnknownErrorModal()
        {
            _errorMessages = new() { "予期せぬエラーが発生しました。" };
        }

        private void ErrorModalCloseButton_OnClick()
        {
            Logger.WriteMethodStarted(OperatingUser.Name);
            try
            {
                CloseErrorModal();
            }
            catch (Exception ex)
            {
                OpenUnknownErrorModal();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(OperatingUser.Name);
        }

        private void CloseErrorModal()
            => _errorMessages.Clear();

        private string GetSelectedUserFunctionRowStyle(FunctionAuthority user, int rowIndex)
        {
            return _removedUserFunctionAuthorities.Contains(user) ? ListStyle.Row.Selected : "";
        }

        private string CurrentSelectedUserDataCountLabel
            => $"選択中：{_removedUserFunctionAuthorities.Count}/{EditedUser.FunctionAuthorities.Items.ToList().Count}";
    }
}
