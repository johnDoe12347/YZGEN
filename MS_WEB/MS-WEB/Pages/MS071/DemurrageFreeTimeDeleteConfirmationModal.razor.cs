using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS071
{
    public partial class DemurrageFreeTimeDeleteConfirmationModal : ComponentBase
    {
        [Inject]
        public IMsmDemurrageFreeTimeCommandService MsmDemurrageFreeTimeCommandService { get; set; } = null!;
        [Inject]
        public ILogger<MS071> Logger { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public bool ShowsDemurrageFreeTimeDeleteConfirmationModal
        {
            get => _showsDemurrageFreeTimeDeleteConfirmationModal;
            set
            {
                if (_showsDemurrageFreeTimeDeleteConfirmationModal == value) return;
                _showsDemurrageFreeTimeDeleteConfirmationModal = value;
                ShowsDemurrageFreeTimeDeleteConfirmationModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsDemurrageFreeTimeDeleteConfirmationModalChanged { get; set; }

        [Parameter]
        public DemurrageFreeTimeForGridView DemurrageFreeTime { get; set; } = null!;
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private bool _showsDemurrageFreeTimeDeleteConfirmationModal = false;
        private bool _showsDeletedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private List<string> _errorMessages = new();

        public async Task DeleteDemurrageFreeTimesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await DeleteDemurrageFreeTimeAsync();
                OpenDeletedMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public void CloseDemurrageFreeTimeDeleteConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseDemurrageFreeTimeDeleteConfirmationModal();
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
                CloseDemurrageFreeTimeDeleteConfirmationModal();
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

        private void CloseDemurrageFreeTimeDeleteConfirmationModal()
        {
            ShowsDemurrageFreeTimeDeleteConfirmationModal = false;
        }

        private void CloseDeletedMessageModal()
        {
            _showsDeletedMessageModal = false;
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
            _showsErrorMessageModal = false;
            _showsDemurrageFreeTimeDeleteConfirmationModal = false;
        }

        private async ValueTask DeleteDemurrageFreeTimeAsync()
        {
            var demurrageFreeTime = DemurrageFreeTime.ConvertToMsmDemurrageFreeTime();
            await MsmDemurrageFreeTimeCommandService.DeleteAsync(demurrageFreeTime,User.Name);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }
    }
}
