using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS180
{
    public partial class CoarriSendingConfirmationModal : ComponentBase
    {
        [Inject]
        public ILogger<MS180>Logger { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultCommandService YotWorkResultCommandService { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public List<YotWorkResult> SelectedYotWorkResults { get; set; } = new();
        [Parameter]
        public bool ShowsCoarriSendingConfirmationModal
        {
            get => _showsCoarriSendingConfirmationModal;
            set
            {
                if (_showsCoarriSendingConfirmationModal == value) return;
                _showsCoarriSendingConfirmationModal = value;
                ShowsCoarriSendingConfirmationModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsCoarriSendingConfirmationModalChanged { get; set; }
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }


        private bool _showsCoarriSendingConfirmationModal = false;
        private bool _showsCoarriSentMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private List<string> _errorMessages = new();

        private async Task SendCoarriButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await RegisterRequestingSendingEdifactAsync();
                CloseSendCoarriConfirmationModal();
                OpenCoarriSentMessageModal();
            }
            catch (DataNotFoundException ex)
            {
                _errorMessages.Add("作業実績がないため、COARRIを送信できませんでした。");
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseSendCoarriConfirmationButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseSendCoarriConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private async Task CloseSentCoarriMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseCoarriSentMessageModal();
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

        private async ValueTask RegisterRequestingSendingEdifactAsync()
        {
            foreach (var yotWorkResult in SelectedYotWorkResults)
                await YotWorkResultCommandService.SaveRequestingSendingEdifactAsync(yotWorkResult);
        }

        private void OpenCoarriSentMessageModal()
        {
            _showsCoarriSentMessageModal = true;
        }

        private void CloseSendCoarriConfirmationModal()
        {
            ShowsCoarriSendingConfirmationModal = false;
        }

        private void CloseCoarriSentMessageModal()
        {
            _showsCoarriSentMessageModal = false;
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
            _showsErrorMessageModal = false;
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
