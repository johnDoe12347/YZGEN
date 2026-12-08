using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS180
{
    public partial　class ContainerGroupingConfirmationModal : ComponentBase
    {
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerCommandService MstContainerCommandService { get; set; } = null!;
        [Inject]
        public ILogger<MS180> Logger { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public List<ImportContainer> SelectedContainers { get; set; } = new();
        [Parameter]
        public string InputGroupListNo { get; set; } = "";
        [Parameter]
        public bool ShowsContainerGroupingConfirmationModal
        {
            get => _showsContainerGroupingConfirmationModal;
            set
            {
                if (_showsContainerGroupingConfirmationModal == value) return;
                _showsContainerGroupingConfirmationModal = value;
                ShowsContainerGroupingConfirmationModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsContainerGroupingConfirmationModalChanged { get; set; }
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }


        private bool _showsContainerGroupingConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private List<string> _errorMessages = new();


        private async Task GroupingContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await RegisterContainerGroupListNoAsync();
                OpenSavedMessageModal();
            }
            catch (DataNotFoundException ex)
            {
                _errorMessages.Add("選択中のコンテナのデータが見つからず、グループ化できませんでした。");
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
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

        private async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseConfirmationModal();
                CloseSavedMessageModal();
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

        private void OpenSavedMessageModal()
        {
            _showsSavedMessageModal = true;
        }

        private void CloseConfirmationModal()
        {
            ShowsContainerGroupingConfirmationModal = false;
        }

        private void CloseSavedMessageModal()
        {
            _showsSavedMessageModal = false;
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
            _showsErrorMessageModal = false;
        }

        private async ValueTask RegisterContainerGroupListNoAsync()
        {
            var _selectedMstContainers = SelectedContainers
                .Select(selectedContainer => selectedContainer.ConvertToMstContainer())
                .ToList();

            foreach (var container in _selectedMstContainers)
            {
                container.ListNo = InputGroupListNo;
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
