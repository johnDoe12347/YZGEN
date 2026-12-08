using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS071
{
    public partial class DemurragePriceDeleteConfirmationModal : ComponentBase
    {
        [Inject]
        public IMsmDemurragePriceCommandService DemurragePriceCommandService { get; set; } = null!;
        [Inject]
        public ILogger<MS071> Logger { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public bool ShowsDemurragePriceDeleteConfirmationModal
        {
            get => _showsDemurragePriceDeleteConfirmationModal;
            set
            {
                if (_showsDemurragePriceDeleteConfirmationModal == value) return;
                _showsDemurragePriceDeleteConfirmationModal = value;
                ShowsDemurragePriceDeleteConfirmationModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsDemurragePriceDeleteConfirmationModalChanged { get; set; }
        [Parameter]
        public DemurragePriceForGridView DemurragePrice { get; set; } = null!;
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private bool _showsDemurragePriceDeleteConfirmationModal = false;
        private bool _showsDeletedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private List<string> _errorMessages = new();

        public async Task DeleteDemurragePricesButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await DeleteDemurragePriceAsync();
                OpenDeletedMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public void CloseDemurragePriceDeleteConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseDemurragePriceDeleteConfirmationModal();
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
                CloseDemurragePriceDeleteConfirmationModal();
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

        private void CloseDemurragePriceDeleteConfirmationModal()
        {
            ShowsDemurragePriceDeleteConfirmationModal = false;
        }

        private void CloseDeletedMessageModal()
        {
            _showsDeletedMessageModal = false;
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
            _showsErrorMessageModal = false;
            _showsDemurragePriceDeleteConfirmationModal = false;
        }

        private async ValueTask DeleteDemurragePriceAsync()
        {
            var demurragePrice = DemurragePrice.ConvertToMsmDemurragePrice();
            await DemurragePriceCommandService.DeleteAsync(demurragePrice,User.Name);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }
    }
}
