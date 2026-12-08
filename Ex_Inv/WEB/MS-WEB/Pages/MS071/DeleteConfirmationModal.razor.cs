using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS071
{
    public partial class DeleteConfirmationModal : ComponentBase
    {
        [Inject]
        public IShippingLinesDeleteTransactionService ShippingLinesDeleteTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<MS071> Logger { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public bool ShowsDeleteConfirmationModal
        {
            get => _showsDeleteConfirmationModal;
            set
            {
                if (_showsDeleteConfirmationModal == value) return;
                _showsDeleteConfirmationModal = value;
                ShowsDeleteConfirmationModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsDeleteConfirmationModalChanged { get; set; }
        [Parameter]
        public HashSet<ShippingLineDataForGridView> ShippingLines { get; set; } = null!;
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private bool _showsDeleteConfirmationModal = false;
        private bool _showsDeletedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private List<string> _errorMessages = new();

        public async Task DeleteShippingLinesButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await DeleteShippingLinesAsync();
                OpenDeletedMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public void CloseDeleteConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseDeleteConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public async Task CloseDeletedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseDeleteConfirmationModal();
                CloseDeletedMessageModal();
                await OnAfterSaved.InvokeAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseErrorMessageModalButton_OnClick()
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

        private void OpenDeletedMessageModal()
        {
            _showsDeletedMessageModal = true;
        }

        private void CloseDeleteConfirmationModal()
        {
            ShowsDeleteConfirmationModal = false;
        }

        private void CloseDeletedMessageModal()
        {
            _showsDeletedMessageModal = false;
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
            _showsErrorMessageModal = false;
        }

        private async ValueTask DeleteShippingLinesAsync()
        {
            var shippingLines = ShippingLines
                    .Select(x => x.ConvertToMsmShippingLine(User.Name))
                    .ToList();

            await ShippingLinesDeleteTransactionService.ExecuteAsync(shippingLines);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }
    }
}
