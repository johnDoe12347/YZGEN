using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS071
{
    public partial class DemurrageFreeTimeCreationModal : ComponentBase
    {
        [Inject]
        public ILogger<MS071> Logger { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmDemurrageFreeTimeQueryService MsmDemurrageFreeTimeQueryService { get; set; } = null!;
        [Inject]
        public IMsmDemurrageFreeTimeCommandService MsmDemurrageFreeTimeCommandService { get; set; } = null!;
        [Parameter]
        public ShippingLineForGridView ShippingLine { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public bool ShowsDemurrageFreeTimeCreationModal
        {
            get => _showsDemurrageFreeTimeCreationModal;
            set
            {
                if (_showsDemurrageFreeTimeCreationModal == value) return;
                _showsDemurrageFreeTimeCreationModal = value;
                ShowsDemurrageFreeTimeCreationModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsDemurrageFreeTimeCreationModalChanged { get; set; }
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private MsmDemurrageFreeTime _inputDemurrageFreeTime = new();
        private List<string> _errorMessages = new();
        private string _routeCdBackColor = DefaultColor.BackColor;
        private string _containerTypeBackColor = DefaultColor.BackColor;
        private string _startDateBackColor = DefaultColor.BackColor;
        private string _applicableLimitCountBackColor = DefaultColor.BackColor;
        private string _daysBackColor = DefaultColor.BackColor;
        private bool _showsDemurrageFreeTimeCreationModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;

        private List<MsmCommon> _msmCommonContainerTypes = new();

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                _msmCommonContainerTypes = await MsmCommonQueryService.FetchContainerTypesAsync();
                _inputDemurrageFreeTime.CountsHolidays = false;
                _inputDemurrageFreeTime.CountsSaturdays = false;
                _inputDemurrageFreeTime.CountsSundays = false;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public async Task OpenConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await ValidateDemurrageFreeTimeAsync();
                OpenConfirmationModal();
            }
            catch (DuplicateDataException ex)
            {
                ShowExpectedErrorMessageModal(ex);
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

        public void CloseDemurrageFreeTimeCreationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                ResetDemurrageFreeTimeInputeErrors();
                CloseDemurrageFreeTimeCreationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public void CloseConfirmationModalButton_OnClick()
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

        public async Task CreateDemurrageFreeTimeButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await CreateDemurrageFreeTime();
                CloseConfirmationModal();
                OpenSavedMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseSavedMessageModal();
                CloseDemurrageFreeTimeCreationModal();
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

        private void CloseDemurrageFreeTimeCreationModal()
        {
            _inputDemurrageFreeTime = new();
            _inputDemurrageFreeTime.CountsHolidays = false;
            _inputDemurrageFreeTime.CountsSundays = false;
            _inputDemurrageFreeTime.CountsSaturdays = false;
            ShowsDemurrageFreeTimeCreationModal = false;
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

        private async ValueTask ValidateDemurrageFreeTimeAsync()
        {
            ResetDemurrageFreeTimeInputeErrors();

            if (!_inputDemurrageFreeTime.ContainerType.MatchesContainerTypeFormat())
            {
                _containerTypeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「タイプ」を選択してください。");
            }

            if (!_inputDemurrageFreeTime.ApplicableLimitCount.MatchApplicableLimitCountFormat())
            {
                _applicableLimitCountBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「運用上限本数」を数字で入力してください。");
            }

            if (!_inputDemurrageFreeTime.Days.MatchDaysFormat())
            {
                _daysBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("フリータイム日数」を数字で入力してください。");
            }

            if (_errorMessages.Any())
                throw new InvalidOperationException();

            if (await IsRegisteredDemurrageFreeTimeAsync())
            {
                _routeCdBackColor = DefaultColor.ErrorColor;
                _containerTypeBackColor = DefaultColor.ErrorColor;
                _startDateBackColor = DefaultColor.ErrorColor;
                _applicableLimitCountBackColor = DefaultColor.ErrorColor;
                _daysBackColor = DefaultColor.ErrorColor;

                throw new DuplicateDataException();
            }
        }

        private async ValueTask<bool> IsRegisteredDemurrageFreeTimeAsync()
        {
            var IsItemExists = await MsmDemurrageFreeTimeQueryService.FetchAllAsync(_inputDemurrageFreeTime);
            if (!IsItemExists)
                return false;

            _errorMessages.Add("既に同じフリータイムが登録されています。");
            return true;
        }

        private async Task CreateDemurrageFreeTime()
        {
            _inputDemurrageFreeTime.CalculationPointType = 1;
            _inputDemurrageFreeTime.ShippingCd = ShippingLine.ShippingCd;
            await MsmDemurrageFreeTimeCommandService.SaveAsync(_inputDemurrageFreeTime, User.Name);
        }

        private void ResetDemurrageFreeTimeInputeErrors()
        {
            _routeCdBackColor = DefaultColor.BackColor;
            _containerTypeBackColor = DefaultColor.BackColor;
            _startDateBackColor = DefaultColor.BackColor;
            _applicableLimitCountBackColor = DefaultColor.BackColor;
            _daysBackColor = DefaultColor.BackColor;
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            _showsErrorMessageModal = true;
            Logger.WriteExpectedExceptionOccured(ex);
        }
    }
}
