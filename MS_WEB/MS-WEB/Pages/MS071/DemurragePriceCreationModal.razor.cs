using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS071
{
    public partial class DemurragePriceCreationModal : ComponentBase
    {
        [Inject]
        public ILogger<MS071> Logger { get; set; } = null!;
        [Inject]
        public IMsmDemurragePriceCommandService MsmDemurragePriceCommandService { get; set; } = null!;
        [Inject]
        public IMsmDemurragePriceQueryService MsmDemurragePriceQueryService { get; set; } = null!;
        [Parameter]
        public ShippingLineForGridView ShippingLine { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public bool ShowsDemurragePriceCreationModal
        {
            get => _showsDemurragePriceCreationModal;
            set
            {
                if (_showsDemurragePriceCreationModal == value) return;
                _showsDemurragePriceCreationModal = value;
                ShowsDemurragePriceCreationModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsDemurragePriceCreationModalChanged { get; set; }
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private DemurragePriceForGridView _inputDemurragePrice = new();
        private List<string> _errorMessages = new();
        private string _routeCdBackColor = DefaultColor.BackColor;
        private string _containerSizeBackColor = DefaultColor.BackColor;
        private string _containerTypeBackColor = DefaultColor.BackColor;
        private string _applicableLimitDaysBackColor = DefaultColor.BackColor;
        private string _unitPriceBackColor = DefaultColor.BackColor;
        private bool _showsDemurragePriceCreationModal = false;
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

        public async Task OpenConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await ValidateDemurragePriceAsync();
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

        public void CloseDemurragePriceCreationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                ResetDemurragePricesInputeErrors();
                CloseDemurragePriceCreationModal();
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

        public async Task CreateDemurragePriceButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await CreateDemurragePrice();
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
                CloseDemurragePriceCreationModal();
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

        private void CloseDemurragePriceCreationModal()
        {
            _inputDemurragePrice = new();
            ShowsDemurragePriceCreationModal = false;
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

        private async ValueTask ValidateDemurragePriceAsync()
        {
            ResetDemurragePricesInputeErrors();

            if (!_inputDemurragePrice.ContainerSize.MatchesContainerSizeFormat())
            {
                _containerSizeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「サイズ」を選択してください。");
            }

            if (!_inputDemurragePrice.ContainerType.MatchesContainerTypeFormat())
            {
                _containerTypeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「タイプ」を選択してください。");
            }
            if (!_inputDemurragePrice.ApplicableLimitDays.MatchApplicableLimitDaysFormat())
            {
                _applicableLimitDaysBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「適用上限日数」を数字で入力してください。");
            }
            if (!_inputDemurragePrice.UnitPrice.MatchUnitPriceFormat())
            {
                _unitPriceBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「単価」を数字で入力してください。");
            }

            if (_errorMessages.Any())
                throw new InvalidOperationException();

            if (await IsRegisteredShippingLineAsync())
            {
                _routeCdBackColor = DefaultColor.ErrorColor;
                _containerTypeBackColor = DefaultColor.ErrorColor;
                _containerSizeBackColor = DefaultColor.ErrorColor;
                _applicableLimitDaysBackColor = DefaultColor.ErrorColor;
                _unitPriceBackColor = DefaultColor.ErrorColor;
                throw new DuplicateDataException();
            }
        }

        private async ValueTask<bool> IsRegisteredShippingLineAsync()
        {
            var IsItemExists = await MsmDemurragePriceQueryService.FetchAllAsync(_inputDemurragePrice);
            if (!IsItemExists)
                return false;

            _errorMessages.Add("既に同じ単価が登録されています。");
            return true;
        }

        private async Task CreateDemurragePrice()
        {
            var demurragePrice = _inputDemurragePrice.ConvertToMsmDemurragePrice();
            demurragePrice.ShippingCd = ShippingLine.ShippingCd;

            await MsmDemurragePriceCommandService.SaveAsync(demurragePrice,User.Name);
        }

        private void ResetDemurragePricesInputeErrors()
        {
            _routeCdBackColor = DefaultColor.BackColor;
            _containerTypeBackColor = DefaultColor.BackColor;
            _containerSizeBackColor = DefaultColor.BackColor;
            _applicableLimitDaysBackColor = DefaultColor.BackColor;
            _unitPriceBackColor = DefaultColor.BackColor;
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
