using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS180
{
    public partial class ContainerWorkEndDateRegistrationModal : ComponentBase
    {
        [Inject]
        public ILogger<MS180> Logger { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultCommandService YotWorkResultCommandService { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public List<YotWorkResult> SelectedYotWorkResults { get; set; } = new();
        [Parameter]
        public bool ShowsContainerWorkEndDateRegistrationModal
        {
            get => _showsContainerWorkEndDateRegistrationModal;
            set
            {
                if (_showsContainerWorkEndDateRegistrationModal == value) return;
                _showsContainerWorkEndDateRegistrationModal = value;
                ShowsContainerWorkEndDateRegistrationModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsContainerWorkEndDateRegistrationModalChanged { get; set; }
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }


        private DateTime? _inputWorkEndDate = null;
        private string _workEndDateBackColor = DefaultColor.BackColor;
        private string _inputWorkEndDateTextColor = DefaultColor.TextColor;
        private bool _showsContainerWorkEndDateRegistrationModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private List<string> _errorMessages = new();

        private void SaveContainerWorkEndDateButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                ValidateContainerWorkEndDate();
                OpenConfirmationModal();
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

        private void CloseRegistrationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseContainerWorkEndDateRegistrationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private async Task RegisterContainerWorkEndDateButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await RegisterContainerWorkEndDateAsync();
                CloseConfirmationModal();
                OpenSavedMessageModal();
            }
            catch (DataNotFoundException ex)
            {
                _errorMessages.Add("作業実績がないため、揚完了日の登録ができませんでした。");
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
                CloseSavedMessageModal();
                CloseContainerWorkEndDateRegistrationModal();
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

        private void OpenConfirmationModal()
        {
            _showsConfirmationModal = true;
        }

        private void OpenSavedMessageModal()
        {
            _showsSavedMessageModal = true;
        }

        private void CloseContainerWorkEndDateRegistrationModal()
        {
            _inputWorkEndDate = null;
            ResetInputItemBackColor();
            ShowsContainerWorkEndDateRegistrationModal = false;
        }

        private void CloseConfirmationModal()
        {
            _showsConfirmationModal = false;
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

        private void ValidateContainerWorkEndDate()
        {
            ResetInputItemBackColor();

            if (_inputWorkEndDate == null)
            {
                _workEndDateBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「揚完了日」を選択してください。");
            }

            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private async ValueTask RegisterContainerWorkEndDateAsync()
        {
            foreach (var yotWorkResult in SelectedYotWorkResults)
            {
                yotWorkResult.WorkEndDt = _inputWorkEndDate;
                await YotWorkResultCommandService.SaveWorkEndDateAsync(yotWorkResult);
            }
        }

        private void ResetInputItemBackColor()
        {
            _workEndDateBackColor = DefaultColor.BackColor;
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

        private async Task InputWorkEndDate_OnChangeAsync(ChangeEventArgs e)
        {
            _inputWorkEndDateTextColor = DefaultColor.DateEmptyTextColor;
            _inputWorkEndDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _inputWorkEndDate = Convert.ToDateTime(e.Value);
            _inputWorkEndDateTextColor = DefaultColor.TextColor;
        }
    }
}
