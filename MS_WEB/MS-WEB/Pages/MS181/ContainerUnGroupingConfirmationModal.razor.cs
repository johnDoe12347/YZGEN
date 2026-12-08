using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS181
{
    public partial class ContainerUnGroupingConfirmationModal : ComponentBase
    {
        [Inject]
        public IMstContainerCommandService MstContainerCommandService { get; set; } = null!;
        [Inject]
        public ILogger<MS181> Logger { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public List<ExportContainer> SelectedContainers { get; set; } = new();
        [Parameter]
        public bool ShowsContainerUnGroupingConfirmationModal
        {
            get => _showsContainerUnGroupingConfirmationModal;
            set
            {
                if (_showsContainerUnGroupingConfirmationModal == value) return;
                _showsContainerUnGroupingConfirmationModal = value;
                ShowsContainerUnGroupingConfirmationModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsContainerUnGroupingConfirmationModalChanged { get; set; }
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }


        private bool _showsContainerUnGroupingConfirmationModal = false;
        private bool _showsUnGroupedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private List<string> _errorMessages = new();

        private async Task UnGroupingContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await DeleteContainerGroupListNoAsync();
                OpenUnGroupedMessageModal();
            }
            catch (DataNotFoundException ex)
            {
                _errorMessages.Add("選択中のコンテナのデータが見つからず、グループ解除できませんでした。");
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private async Task CloseUnGroupedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseConfirmationModal();
                CloseUnGroupedMessageModal();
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

        private void OpenUnGroupedMessageModal()
        {
            _showsUnGroupedMessageModal = true;
        }

        private void CloseConfirmationModal()
        {
            ShowsContainerUnGroupingConfirmationModal = false;
        }

        private void CloseUnGroupedMessageModal()
        {
            _showsUnGroupedMessageModal = false;
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
            _showsErrorMessageModal = false;
        }

        private async ValueTask DeleteContainerGroupListNoAsync()
        {
            var _selectedMstContainers = SelectedContainers
                .Select(selectedContainer => selectedContainer.ConvertToMstContainer())
                .ToList();

            var deleteListNo = "";

            foreach (var container in _selectedMstContainers)
            {
                container.ListNo = deleteListNo;
                await MstContainerCommandService.SaveContainerGroupListNoAsync(container);
            }
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            _showsErrorMessageModal = true;
            Logger.WriteExpectedExceptionOccured(ex);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add(ErrorMessage._unexpectedException);
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }
    }
}
