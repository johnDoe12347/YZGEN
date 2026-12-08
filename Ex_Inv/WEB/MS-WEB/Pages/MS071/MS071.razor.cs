using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS071
{
    public partial class MS071 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS071;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmDetensionSettingQueryService MsmDetensionSettingQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS071> Logger { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;

        private User _user = new();
        private List<ShippingLineDataForGridView> _shippingLines = new();
        private HashSet<ShippingLineDataForGridView> _selectedShippingLines = new();
        private ShippingLineDataForGridView _selectedShippingLine = new();
        private List<MsmDetensionSetting> _detensionSettingsForGridView = new();
        private bool _showsShippingLineCreationModal = false;
        private bool _showsShippingLineUpdateModal = false;
        private bool _showsrShippingLineDeleteConfirmationModal = false;
        private bool _showsErrorMessageModal = false;
        private List<string> _errorMessages = new();

        protected override async Task OnInitializedAsync()
        {
            await SetUserInfomationAsync();
            await PageAccessValidator.ValidateAsync(_user, this);
            await CreateDisplayDataAsync();
        }

        public void OpenShippingLineGroupMasterScreenButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                var screenNo = "187";
                NavigationManager.NavigateTo($"/{screenNo}");
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        public async Task ReloadButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                await ReloadDisplayDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        public void OpenCreationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                OpenCreationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        public async Task OpenUpdateModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (IsSelectingOneShippingLine())
                {
                    _selectedShippingLine = _selectedShippingLines.Single().Clone();
                    _detensionSettingsForGridView = await MsmDetensionSettingQueryService.FetchByShippingCdAsync(_selectedShippingLine.ShippingCd);
                    OpenUpdateModal();
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        public void OpenDeleteConfirmationButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (IsSelectingShippingLine())
                    OpenDeleteConfirmationModal();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        public void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                CloseErrorMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void OpenCreationModal()
        {
            _showsShippingLineCreationModal = true;
        }

        private void OpenUpdateModal()
        {
            _showsShippingLineUpdateModal = true;
        }

        private void OpenDeleteConfirmationModal()
        {
            _showsrShippingLineDeleteConfirmationModal = true;
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
            _showsErrorMessageModal = false;
        }

        private async ValueTask SetUserInfomationAsync()
        {
            var userName = await AuthenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(userName);
        }

        private async ValueTask CreateDisplayDataAsync()
        {
            var shippingLines = await MsmShippingLineQueryService.FetchAllAsync();

            _shippingLines = shippingLines
                .Select(x => new ShippingLineDataForGridView(x))
                .ToList();
        }

        private async ValueTask ReloadDisplayDataAsync()
        {
            _selectedShippingLines = new();
            await CreateDisplayDataAsync();
            StateHasChanged();
        }

        private bool IsSelectingOneShippingLine()
        {
            if (_selectedShippingLines.Count == 1)
                return true;

            IsSelectingShippingLine();

            if (_selectedShippingLines.Count > 1)
            {
                _errorMessages.Add("複数の船社を同時に編集することはできません。");
                throw new InvalidOperationException();
            }

            return true;
        }

        private bool IsSelectingShippingLine()
        {
            if (_selectedShippingLines.Count > 0)
                return true;

            _errorMessages.Add("船社を選択してください。");
            throw new InvalidOperationException();
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            _showsErrorMessageModal = true;
            Logger.WriteExpectedExceptionOccured(ex);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private string CurrentSelectedShippingLinesCountLabel
            => $"選択中：{_selectedShippingLines.Count}/{_shippingLines.Count}";

        private string GetSelectedRowStyle(ShippingLineDataForGridView shippingLines, int rowIndex)
        {
            return _selectedShippingLines.Contains(shippingLines) ? ListStyle.Row.Selected : "";
        }

        private Func<ShippingLineDataForGridView, string> _shippingLineCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColor) ? DefaultColor.TextColor : x.TextColor;
            var backColor = string.IsNullOrWhiteSpace(x.BackColor) ? DefaultColor.BackColor : x.BackColor;

            return $"color: {textColor}; background-color: {backColor};";
        };
        private bool CheckVesselsSelected()
        {
            return _selectedShippingLines?.Any(x => x is not null) ?? false;
        }
    }
}