using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS073
{
    public partial class ContainerDeleteConfirmationModal : ComponentBase
    {
        [Inject]
        public IMsmContainerCommandService MsmContainerCommandService { get; set; } = null!;
        [Inject]
        public ILogger<ContainerDeleteConfirmationModal> Logger { get; set; } = null!;
        [Parameter]
        public bool ShowsContainerDeleteModal
        {
            get => _showsContainerDeleteModal;
            set
            {
                if (_showsContainerDeleteModal == value)
                    return;

                _showsContainerDeleteModal = value;

                ShowsContainerDeleteModalChanged.InvokeAsync(value);
            }
        }

        [Parameter]
        public EventCallback<bool> ShowsContainerDeleteModalChanged { get; set; }
        [Parameter]
        public IReadOnlyList<ContainerDataForGridView> Containers { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = null!;
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private List<string> _errorMessages = new();

        private bool _showsContainerDeleteModal = false;
        private bool _showsDeleteCompletionModal = false;

        protected override void OnInitialized()
        {
            Logger.WriteMethodStarted(User.Name);
            Logger.WriteMethodFinished(User.Name);
        }

        private async Task YesForDeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                var deleteContainerList = Containers
                   .Select(container => container.ConvertToMsmContainer(User.Name))
                   .ToList();

                await MsmContainerCommandService.DeleteAsync(deleteContainerList);

                ShowsContainerDeleteModal = false;
                await OpenDeleteCompletionModalAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private async ValueTask OpenDeleteCompletionModalAsync()
        {
            _showsDeleteCompletionModal = true;
        }

        private async ValueTask CloseAsync()
        {
            ShowsContainerDeleteModal = false;
            await OnAfterSaved.InvokeAsync();
        }

        private async Task CloseButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                await CloseAsync();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private async Task CloseDeletedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                await CloseDeleteMessageModalAsync();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private async ValueTask CloseDeleteMessageModalAsync()
        {
            _showsDeleteCompletionModal = false;
            await CloseAsync();
        }

        private bool ShowsErrorModal()
            => _errorMessages.Any();

        private void OpenErrorModal(Exception exception)
        {
            _errorMessages = new() { exception.Message };
        }

        private async void ErrorModalCloseButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                CloseErrorModal();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
                Logger.WriteUnexpectedExceptionOccured(ex);
                await CloseAsync();
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseErrorModal()
            => _errorMessages.Clear();
    }
}
