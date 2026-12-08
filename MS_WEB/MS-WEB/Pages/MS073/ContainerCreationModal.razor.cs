using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS073
{
    public partial class ContainerCreationModal : ComponentBase
    {
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerCommandService MsmContainerCommandService { get; set; } = null!;
        [Inject]
        public ILogger<MS073> Logger { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public bool ShowsContainerCreationModal
        {
            get => _showsContainerCreationModal;
            set
            {
                if (_showsContainerCreationModal == value) return;
                _showsContainerCreationModal = value;
                ShowsContainerCreationModalChanged.InvokeAsync(value);
            }
        }

        [Parameter]
        public ContainerDataForGridView Container { get; set; } = null!;
        [Parameter]
        public EventCallback<bool> ShowsContainerCreationModalChanged { get; set; }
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

        private string _maxGrossWeightBackgroundColor = "";
        private string _tareWeightBackgroundColor = "";
        private string _containerNoBackgroundColor = "";
        private string _containerSizeBackgroundColor = "";
        private string _containerTypeBackgroundColor = "";
        private string _containerHeightBackgroundColor = "";

        private bool _showsContainerCreationModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _showsContainerCheckDigitErrorModal = false;
        private bool _focusContainerNoTriggered = false;
        private bool _focusYesConfirmationTriggered = true;
        private bool _focusCloseSaveMsgOkTriggered = true;
        private bool _focusCloseErrorMsgOkTriggered = true;

        private ElementReference _focusContainerNo;
        private ElementReference _focusYesConfirmation;
        private ElementReference _focusCloseSaveMsgOkConfirmation;
        private ElementReference _focusCloseErrorMsgOkConfirmation;
        private ElementReference _focusNoConfirmation;

        private List<ElementReference> _focusConfirmationModalButtonGroup = new();

        protected override async Task OnInitializedAsync()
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
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private async Task CloseContainerCreationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                CloseContainerCreationModal();
                ResetContainerInputeErrors();
                await OnAfterSaved.InvokeAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private void ResetContainerInputeErrors()
        {
            _containerNoBackgroundColor = DefaultColor.BackColor;
            _containerSizeBackgroundColor = DefaultColor.BackColor;
            _containerTypeBackgroundColor = DefaultColor.BackColor;
            _containerHeightBackgroundColor = DefaultColor.BackColor;
            _maxGrossWeightBackgroundColor = DefaultColor.BackColor;
            _tareWeightBackgroundColor = DefaultColor.BackColor;
        }

        private void CloseContainerCreationModal()
        {
            Container = new();
            ShowsContainerCreationModal = false;
            _focusContainerNoTriggered = false;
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

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                await ValidateContainerAsync();

                if (_errorMessageList.Any())
                {
                    _showsErrorMessageModal = true;
                    await FocusErrorMsgOkConfirmationAsync();

                    return;
                }

                ValidateCheckDigit();
                OpenConfirmationModal();
            }
            catch (ArgumentException ex)
            {
                _showsContainerCheckDigitErrorModal = true;
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private async ValueTask ContinueContainerRegistrationAsync()
        {
            await RegisterContainerAsync();
            CloseConfirmationModal();
            OpenSavedMessageModal();
        }

        private void OpenConfirmationModal()
        {
            _showsConfirmationModal = true;
            _focusYesConfirmationTriggered = false;
        }

        private void ValidateCheckDigit()
        {
            if (!Container.ContainerNo.MatchesCheckDigitFormat())
                throw new ArgumentException();
        }

        private async ValueTask ValidateContainerAsync()
        {
            _errorMessageList.Clear();
            ResetContainerInputeErrors();

            if (!Container.ContainerNo.MatchesContainerNoFormat())
            {
                _containerNoBackgroundColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「コンテナNo.」は半角英数字（大文字を許可）14桁以下で入力してください。");
            }

            if (await MsmContainerQueryService.HasSameContainerAsync(Container.ContainerNo))
            {
                _containerNoBackgroundColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("既に存在するため、保存できません。");
            }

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

        private void CloseConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                _showsConfirmationModal = false;
                _focusYesConfirmationTriggered = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private async Task CreateContainerButton_OnClickAsync()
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

        private async void CloseConfirmationModal()
        {
            _showsConfirmationModal = false;
            _focusYesConfirmationTriggered = true;
        }

        private void OpenSavedMessageModal()
        {
            _showsSavedMessageModal = true;
            _focusCloseSaveMsgOkTriggered = false;

        }

        private async ValueTask RegisterContainerAsync()
        {
            var containerToSave = Container.ConvertToMsmContainer(User.Name);
            await MsmContainerCommandService.SaveAsync(containerToSave);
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

        private void CloseSavedMessageModal()
        {
            _showsSavedMessageModal = false;
            _focusContainerNoTriggered = false;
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
            _focusContainerNoTriggered = false;
            _focusCloseSaveMsgOkTriggered = true;
            _focusCloseErrorMsgOkTriggered = true;
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessageList.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            _focusContainerNoTriggered = false;
            _focusCloseErrorMsgOkTriggered = false;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (ShowsContainerCreationModal && !_focusContainerNoTriggered)
                await FocusContainerNoInputAsync();

            if (ShowsContainerCreationModal && !_focusYesConfirmationTriggered)
                await FocusYesConfirmationInputAsync();

            if (ShowsContainerCreationModal && !_focusCloseSaveMsgOkTriggered)
                await FocusSaveMsgOkConfirmationAsync();

            if (ShowsContainerCreationModal && !_focusCloseErrorMsgOkTriggered)
                await FocusErrorMsgOkConfirmationAsync();
        }

        private async Task FocusContainerNoInputAsync()
        {
            try
            {
                _focusContainerNoTriggered = true;
                await _focusContainerNo.FocusAsync();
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
                _focusConfirmationModalButtonGroup = new() { _focusYesConfirmation, _focusNoConfirmation };
                await _focusYesConfirmation.FocusAsync();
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
