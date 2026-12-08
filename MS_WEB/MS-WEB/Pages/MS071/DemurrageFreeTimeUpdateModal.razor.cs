using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS071
{
    public partial class DemurrageFreeTimeUpdateModal : ComponentBase
    {
        [Inject]
        public ILogger<MS071> Logger { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmDemurrageFreeTimeCommandService MsmDemurrageFreeTimeCommandService { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public bool ShowsDemurrageFreeTimeUpdateModal
        {
            get => _showsDemurrageFreeTimeUpdateModal;
            set
            {
                if (_showsDemurrageFreeTimeUpdateModal == value) return;
                _showsDemurrageFreeTimeUpdateModal = value;
                ShowsDemurrageFreeTimeUpdateModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsDemurrageFreeTimeUpdateModalChanged { get; set; }
        [Parameter]
        public MsmDemurrageFreeTime DemurrageFreeTime { get; set; }
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }
        [Parameter]
        public ShippingLineForGridView ShippingLine { get; set; } = null!;

        private List<string> _errorMessages = new();
        private string _containerTypeBackColor = DefaultColor.BackColor;
        private string _applicableLimitCountBackColor = DefaultColor.BackColor;
        private string _startDateBackColor = DefaultColor.BackColor;
        private string _daysBackColor = DefaultColor.BackColor;
        private bool _showsDemurrageFreeTimeUpdateModal = false;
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
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public void OpenDemurrageFreeTimeConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                ValidateDemurrageFreeTime();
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

        public void CloseDemurrageFreeTimeUpdateModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                ResetDemurrageFreeTimeInputeErrors();
                CloseDemurrageFreeTimeUpdateModal();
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

        public async Task UpdateDemurrageFreeTimeButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await UpdateDemurrageFreeTimeAsync();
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
                CloseDemurrageFreeTimeUpdateModal();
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

        private void CloseDemurrageFreeTimeUpdateModal()
        {

            ShowsDemurrageFreeTimeUpdateModal = false;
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

        private void ValidateDemurrageFreeTime()
        {
            ResetDemurrageFreeTimeInputeErrors();

            if (!DemurrageFreeTime.ApplicableLimitCount.MatchApplicableLimitCountFormat())
            {
                _applicableLimitCountBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「適用上限本数」を数字で入力してください。");
            }
            if (DemurrageFreeTime.CalculationPointType==0)
            {
               _startDateBackColor  = DefaultColor.ErrorColor;
                _errorMessages.Add("「起算日」を選択してください。");
            }
            if (!DemurrageFreeTime.Days.MatchDaysFormat())
            {
                _daysBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「フリータイム日数」を数字で入力してください。");
            }

            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private void ResetDemurrageFreeTimeInputeErrors()
        {
            _containerTypeBackColor = DefaultColor.BackColor;
            _applicableLimitCountBackColor = DefaultColor.BackColor;
            _startDateBackColor = DefaultColor.BackColor;
            _daysBackColor = DefaultColor.BackColor;
        }

        public async Task UpdateDemurrageFreeTimeAsync()
        {
            DemurrageFreeTime.CalculationPointType = 1;
            DemurrageFreeTime.ShippingCd = ShippingLine.ShippingCd;
            await MsmDemurrageFreeTimeCommandService.SaveAsync(DemurrageFreeTime,User.Name);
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

