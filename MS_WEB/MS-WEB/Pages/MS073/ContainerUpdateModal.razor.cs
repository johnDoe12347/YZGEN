using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS073
{
    public partial class ContainerUpdateModal : ComponentBase
    {
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerCommandService MsmContainerCommandService { get; set; } = null!;
        [Inject]
        public ILogger<ContainerUpdateModal> Logger { get; set; } = null!;

        [Parameter]
        public ContainerDataForGridView Container { get; set; } = null!;
        [Parameter]
        public bool ShowsContainerUpdateModal
        {
            get => _showsContainerUpdateModal;
            set
            {
                if (_showsContainerUpdateModal == value) return;
                _showsContainerUpdateModal = value;
                ShowsContainerUpdateModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsContainerUpdateModalChanged { get; set; }
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<MsmCommon> _msmCommonContainerSizeList = new();
        private List<MsmCommon> _msmCommonContainerTypeList = new();
        private List<MsmCommon> _msmCommonContainerHeightList = new();
        private List<MsmCommon> _msmCommonOwnerShipCdList = new();
        private List<MsmCommon> _msmCommonApplicableTreatyCdList = new();
        private List<MsmCommon> _msmCommonVanningFormList = new();
        private List<string> _errorMessageList = new();
        private List<ElementReference> _focusConfirmationModalButtonGroup = new();

        private string _maxGrossWeightBackgroundColor = "";
        private string _tareWeightBackgroundColor = "";
        private string _containerSizeBackgroundColor = "";
        private string _containerTypeBackgroundColor = "";
        private string _containerHeightBackgroundColor = "";

        private bool _showsContainerUpdateModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _focusContainerSizeTriggered = false;
        private bool _focusYesConfirmationTriggered = true;
        private bool _focusCloseSaveMsgOkTriggered = true;
        private bool _focusCloseErrorMsgOkTriggered = true;

        private ElementReference _focusContainerSize;
        private ElementReference _focusYesConfirmationButton;
        private ElementReference _focusCloseSaveMsgOkConfirmation;
        private ElementReference _focusCloseErrorMsgOkConfirmation;
        private ElementReference _focusNoConfirmationButton;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                await LoadLatestContainerDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private async Task CloseContainerUpdateModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                CloseContainerUpdateModal();
                ResetContainerInputeErrors();
                await OnAfterSaved.InvokeAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseContainerUpdateModal()
        {
            ShowsContainerUpdateModal = false;
            _focusContainerSizeTriggered = false;

        }

        private async ValueTask LoadLatestContainerDataAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                _msmCommonContainerSizeList = await MsmCommonQueryService.FetchContainerSizesAsync();
                _msmCommonContainerTypeList = await MsmCommonQueryService.FetchContainerTypesAsync();
                _msmCommonContainerHeightList = await MsmCommonQueryService.FetchContainerHeightAsync();
                _msmCommonOwnerShipCdList = await MsmCommonQueryService.FetchOwnershipCdsAsync();
                _msmCommonApplicableTreatyCdList = await MsmCommonQueryService.FetchApplicableTreatyCdsAsync();
                _msmCommonVanningFormList = await MsmCommonQueryService.FetchVanningFormsAsync();
                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                await ValidateContainerAsync();
                if (_errorMessageList.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                OpenConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                await RegisterContainerAsync();
                CloseConfirmationModal();
                OpenSavedMessageModal();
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

        private void OpenConfirmationModal()
        {
            _showsConfirmationModal = true;
            _focusYesConfirmationTriggered = false;

        }

        private async ValueTask ValidateContainerAsync()
        {
            _errorMessageList.Clear();
            ResetContainerInputeErrors();

            if (string.IsNullOrWhiteSpace(Container.ContainerSizeCd))
            {
                _containerSizeBackgroundColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「SZ」が選択されていません。");
            }

            if (string.IsNullOrWhiteSpace(Container.ContainerTypeCd))
            {
                _containerTypeBackgroundColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「TP」が選択されていません。");
            }

            if (string.IsNullOrWhiteSpace(Container.ContainerHeightCd))
            {
                _containerHeightBackgroundColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「高さ」が選択されていません。");
            }

            if (!Container.MaxGrossWeight.MatchesGrossWeightFormat())
            {
                _maxGrossWeightBackgroundColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「G/W」は1以上99999以下の整数(半角)で入力してください。");
            }

            if (!Container.TareWeight.MatchesTireWeightFormat())
            {
                _tareWeightBackgroundColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「T/W」は1以上99999以下の整数(半角)で入力してください。");
            }
        }

        private void ResetContainerInputeErrors()
        {
            _containerSizeBackgroundColor = DefaultColor.BackColor;
            _containerTypeBackgroundColor = DefaultColor.BackColor;
            _containerHeightBackgroundColor = DefaultColor.BackColor;
            _maxGrossWeightBackgroundColor = DefaultColor.BackColor;
            _tareWeightBackgroundColor = DefaultColor.BackColor;
        }

        private async ValueTask RegisterContainerAsync()
        {
            var containerToSave = Container.ConvertToMsmContainer(User.Name);
            await MsmContainerCommandService.SaveAsync(containerToSave);
        }

        private void OpenSavedMessageModal()
        {
            _showsSavedMessageModal = true;
            _focusCloseSaveMsgOkTriggered = false;

        }

        private void CloseSavedMessageModal()
        {
            _showsSavedMessageModal = false;
        }

        private async void CloseConfirmationModal()
        {
            _showsConfirmationModal = false;
            _focusYesConfirmationTriggered = true;
        }

        private void OwnershipCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                if (e == null) return;

                Container.ContainerOwnershipCd = e.Value.ToString();
                Container.OwnereShipValue = _msmCommonOwnerShipCdList.FindValueByCommonCd(Container.ContainerOwnershipCd);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private void ApplicableTreatyCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                if (e == null) return;

                Container.ContainerApplicableTreatyCd = e.Value.ToString();
                Container.ApplicableTreatyValue = _msmCommonApplicableTreatyCdList.FindValueByCommonCd(Container.ContainerApplicableTreatyCd);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private void VanningFormSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                if (e == null) return;

                Container.VanningForm = e.Value.ToString();
                Container.VanningFormValue = _msmCommonVanningFormList.FindValueByCommonCd(Container.VanningForm);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private void ShippingLineSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                if (e == null) return;

                Container.ShippingCd = e.Value.ToString();
                Container.ShippingNmJpn = _msmShippingLineList.FindShippingNmJpnByShippingCd(Container.ShippingCd);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private async Task ContainerProductionDate_OnChangeAsync(ChangeEventArgs e)
        {
            Container.ContainerProductionDateTextColor = DefaultColor.DateEmptyTextColor;
            Container.ContainerProductionDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            Container.ContainerProductionDate = Convert.ToDateTime(e.Value);
            Container.ContainerProductionDateTextColor = DefaultColor.TextColor;
        }

        private async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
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

        private void CloseErrorMessageModal()
        {
            _errorMessageList.Clear();
            _showsErrorMessageModal = false;
            _focusContainerSizeTriggered = false;
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessageList.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            _focusContainerSizeTriggered = false;
            _focusCloseErrorMsgOkTriggered = false;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (ShowsContainerUpdateModal && !_focusContainerSizeTriggered)
                await FocusContainerSizeAsync();

            if (ShowsContainerUpdateModal && !_focusYesConfirmationTriggered)
                await FocusYesConfirmationInputAsync();

            if (ShowsContainerUpdateModal && !_focusCloseSaveMsgOkTriggered)
                await FocusSaveMsgOkConfirmationAsync();

            if (ShowsContainerUpdateModal && !_focusCloseErrorMsgOkTriggered)
                await FocusErrorMsgOkConfirmationAsync();
        }

        private async Task FocusContainerSizeAsync()
        {
            try
            {
                _focusContainerSizeTriggered = true;
                await _focusContainerSize.FocusAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
        }

        private async Task FocusYesConfirmationInputAsync()
        {
            try
            {
                _focusYesConfirmationTriggered = true;
                _focusConfirmationModalButtonGroup = new() { _focusYesConfirmationButton, _focusNoConfirmationButton };
                await _focusYesConfirmationButton.FocusAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
        }

        private async Task FocusSaveMsgOkConfirmationAsync()
        {
            try
            {
                _focusCloseSaveMsgOkTriggered = true;
                await _focusCloseSaveMsgOkConfirmation.FocusAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
        }

        private async Task FocusErrorMsgOkConfirmationAsync()
        {
            try
            {
                _focusCloseErrorMsgOkTriggered = true;
                await _focusCloseErrorMsgOkConfirmation.FocusAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
        }
    }
}
