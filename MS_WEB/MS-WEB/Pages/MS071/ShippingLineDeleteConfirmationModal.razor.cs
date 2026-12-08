using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS071
{
    public partial class ShippingLineDeleteConfirmationModal : ComponentBase
    {
        [Inject]
        public IShippingLinesDeleteTransactionService ShippingLinesDeleteTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<MS071> Logger { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public bool ShowsShippingLineDeleteConfirmationModal
        {
            get => _showsShippingLineDeleteConfirmationModal;
            set
            {
                if (_showsShippingLineDeleteConfirmationModal == value) return;
                _showsShippingLineDeleteConfirmationModal = value;
                ShowsShippingLineDeleteConfirmationModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsShippingLineDeleteConfirmationModalChanged { get; set; }
        [Parameter]
        public ShippingLineForGridView ShippingLine { get; set; } = null!;
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private bool _showsShippingLineDeleteConfirmationModal = false;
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

        public void CloseShippingLineDeleteConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseShippingLineDeleteConfirmationModal();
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
                CloseShippingLineDeleteConfirmationModal();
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

        private void CloseShippingLineDeleteConfirmationModal()
        {
            ShowsShippingLineDeleteConfirmationModal = false;
        }

        private void CloseDeletedMessageModal()
        {
            _showsDeletedMessageModal = false;
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
            _showsErrorMessageModal = false;
            _showsShippingLineDeleteConfirmationModal = false;
        }

        private async ValueTask DeleteShippingLinesAsync()
        {
            var shippingLine = ShippingLine.ConvertToMsmShippingLine();
            await ShippingLinesDeleteTransactionService.ExecuteAsync(shippingLine, User.Name);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }
    }
}
