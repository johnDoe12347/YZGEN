using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Shared;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS184
{
    public partial class MultiSelectInventoryStatusModal : ComponentBase
    {
        [Inject]
        public ILogger<MultiSelectInventoryStatusModal> Logger { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public bool ShowsSelectModal { get; set; } = false;
        [Parameter]
        public EventCallback<bool> ShowsSelectModalChanged { get; set; }
        [Parameter]
        public EventCallback<List<InventoryStatus>?> OnClose { get; set; }
        [Parameter]
        public List<InventoryStatus> CurrentSelectedInventoryStatusList { get; set; } = new();

        private List<string> _errorMessages = new();
        private List<InventoryStatus> _inventoryStatusList = InventoryStatus.Items();
        private List<InventoryStatus> _selectedInventoryStatusList = new();

        protected override async Task OnInitializedAsync()
        {
        }

        private async ValueTask DecideSelectButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                await OnClose.InvokeAsync(_selectedInventoryStatusList);
                await CloseSelectModalAsync();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private void SelectOutOfManagementItemsButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                _selectedInventoryStatusList = new();
                _selectedInventoryStatusList.AddRange(InventoryStatus.OutOfManages());
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private void DeselectAllItemsButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                _selectedInventoryStatusList = new();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private async ValueTask CancelSelectButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                _selectedInventoryStatusList = new(CurrentSelectedInventoryStatusList);
                await OnClose.InvokeAsync(null);
                await CloseSelectModalAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private async ValueTask CloseSelectModalAsync()
        {
            ShowsSelectModal = false;
            await ShowsSelectModalChanged.InvokeAsync(ShowsSelectModal);
        }

        private void CloseErrorModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                CloseErrorMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            ShowUnexpectedErrorMessageModal(ex);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add("予期せぬ障害が発生しました。");
            ShowUnexpectedErrorMessageModal(ex);
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
        }
    }
}
