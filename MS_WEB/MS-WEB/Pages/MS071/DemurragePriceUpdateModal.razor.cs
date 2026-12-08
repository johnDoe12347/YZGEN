using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS071
{
    public partial class DemurragePriceUpdateModal : ComponentBase
    {
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS071> Logger { get; set; } = null!;
        [Inject]
        public IMsmDemurragePriceCommandService MsmDemurragePriceCommandService { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public ShippingLineForGridView ShippingLine { get; set; } = null!;
        [Parameter]
        public bool ShowsDemurragePriceUpdateModal
        {
            get => _showsDemurragePriceUpdateModal;
            set
            {
                if (_showsDemurragePriceUpdateModal == value) return;
                _showsDemurragePriceUpdateModal = value;
                ShowsDemurragePriceUpdateModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsDemurragePriceUpdateModalChanged { get; set; }
        [Parameter]
        public DemurragePriceForGridView DemurragePrice { get; set; } = null!;
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private List<string> _errorMessages = new();
        private string _containerSizeBackColor = DefaultColor.BackColor;
        private string _containerTypeBackColor = DefaultColor.BackColor;
        private string _applicableLimitDaysBackColor = DefaultColor.BackColor;
        private string _unitPriceBackColor = DefaultColor.BackColor;
        private bool _showsDemurragePriceUpdateModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private List<MsmCommon> _msmCommonContainerSizes = new();
        private List<MsmCommon> _msmCommonContainerTypes = new();

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                _msmCommonContainerSizes = await MsmCommonQueryService.FetchContainerSizesAsync();
                _msmCommonContainerTypes = await MsmCommonQueryService.FetchContainerTypesAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        public void OpenDemurragePriceConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                ValidateDemurragePrice();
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

        public void CloseDemurragePriceUpdateModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseDemurragePriceUpdateModal();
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

        public async Task UpdateDemurragePriceButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await UpdateDemurragePriceAsync();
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
                CloseDemurragePriceUpdateModal();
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

        private void CloseDemurragePriceUpdateModal()
        {
            ShowsDemurragePriceUpdateModal = false;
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

        private void ValidateDemurragePrice()
        {
            ResetDemurragePricesInputeErrors();

            if (!DemurragePrice.ApplicableLimitDays.MatchApplicableLimitDaysFormat())
            {
                _applicableLimitDaysBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「適用上限日数」を数字で入力してください。");
            }
            if (!DemurragePrice.UnitPrice.MatchUnitPriceFormat())
            {
                _unitPriceBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「単価」を数字で入力してください。");
            }
            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private void ResetDemurragePricesInputeErrors()
        {
            _containerTypeBackColor = DefaultColor.BackColor;
            _containerSizeBackColor = DefaultColor.BackColor;
            _applicableLimitDaysBackColor = DefaultColor.BackColor;
            _unitPriceBackColor = DefaultColor.BackColor;
        }

        public async Task UpdateDemurragePriceAsync()
        {
            var demurragePrice = DemurragePrice.ConvertToMsmDemurragePrice();
            demurragePrice.ShippingCd = ShippingLine.ShippingCd;

            await MsmDemurragePriceCommandService.SaveAsync(demurragePrice, User.Name);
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
