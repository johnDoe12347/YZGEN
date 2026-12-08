using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS179
{
    public partial class MS179 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS179;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerCommandService MsmContainerCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS179> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public string RequestContainerNo { get; set; }

        private List<MsmCommon> _msmCommonContainerSizeList = new();
        private List<MsmCommon> _msmCommonContainerTypeList = new();
        private List<MsmCommon> _msmCommonContainerHeightList = new();
        private List<MsmCommon> _msmCommonOwnerShipCdList = new();
        private List<MsmCommon> _msmCommonApplicableTreatyCdList = new();
        private List<MsmCommon> _msmCommonVanningFormList = new();
        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<string> _errorMessageList = new();

        private MsmContainer _msmContainer = new();
        private ContainerDataForGridView _editedContainerData = new();
        private User _user = new();

        private string _userName = "";
        private string _maxGrossWeightBackColor;
        private string _tareWeightBackColor;
        private string _operatorCd;
        private string _containerProductionDateTextColor = DefaultColor.DateEmptyTextColor;

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadMasterDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
        }

        private async ValueTask SetUserInfomationAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SetUserInfomationAsync));
            try
            {
                _userName = await authenticationStateTask.GetUserNameAsync();
                _user = await UsersQueryService.FetchByUserName(_userName);
                _operatorCd = _user.OperatorCode.Value;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SetUserInfomationAsync));
        }

        private async ValueTask LoadMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadMasterDataAsync));
            try
            {
                _msmCommonContainerSizeList = await MsmCommonQueryService.FetchContainerSizesAsync();
                _msmCommonContainerTypeList = await MsmCommonQueryService.FetchContainerTypesAsync();
                _msmCommonContainerHeightList = await MsmCommonQueryService.FetchContainerHeightAsync();
                _msmCommonOwnerShipCdList = await MsmCommonQueryService.FetchOwnershipCdsAsync();
                _msmCommonApplicableTreatyCdList = await MsmCommonQueryService.FetchApplicableTreatyCdsAsync();
                _msmCommonVanningFormList = await MsmCommonQueryService.FetchVanningFormsAsync();
                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();

                await CreateDisplayData();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadMasterDataAsync));
        }

        private async ValueTask CreateDisplayData()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayData));
            try
            {
                _msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(RequestContainerNo);

                _editedContainerData = new ContainerDataForGridView(_msmContainer).Clone();

                if (!string.IsNullOrWhiteSpace(_editedContainerData.ContainerOwnershipCd))
                    _editedContainerData.OwnereShipValue = _msmCommonOwnerShipCdList.FindValueByCommonCd(_editedContainerData.ContainerOwnershipCd);

                if (!string.IsNullOrWhiteSpace(_editedContainerData.ContainerApplicableTreatyCd))
                    _editedContainerData.ApplicableTreatyValue = _msmCommonApplicableTreatyCdList.FindValueByCommonCd(_editedContainerData.ContainerApplicableTreatyCd);

                if (!string.IsNullOrWhiteSpace(_editedContainerData.VanningForm))
                    _editedContainerData.VanningFormValue = _msmCommonVanningFormList.FindValueByCommonCd(_editedContainerData.VanningForm);

                if (!string.IsNullOrWhiteSpace(_editedContainerData.ShippingCd))
                    _editedContainerData.ShippingNmJpn = _msmShippingLineList.FindShippingNmJpnByShippingCd(_editedContainerData.ShippingCd);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayData));
        }

        private void ShippingLineSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ShippingLineSelectBox_OnChange));
            try
            {
                if (e == null) return;

                _editedContainerData.ShippingCd = e.Value.ToString();
                _editedContainerData.ShippingNmJpn = _msmShippingLineList.FindShippingNmJpnByShippingCd(_editedContainerData.ShippingCd);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShippingLineSelectBox_OnChange));
        }

        private void OwnershipCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(OwnershipCdSelectBox_OnChange));
            try
            {
                if (e == null) return;

                _editedContainerData.ContainerOwnershipCd = e.Value.ToString();
                _editedContainerData.OwnereShipValue = _msmCommonOwnerShipCdList.FindValueByCommonCd(_editedContainerData.ContainerOwnershipCd);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OwnershipCdSelectBox_OnChange));
        }

        private void ApplicableTreatyCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ApplicableTreatyCdSelectBox_OnChange));
            try
            {
                if (e == null) return;

                _editedContainerData.ContainerApplicableTreatyCd = e.Value.ToString();
                _editedContainerData.ApplicableTreatyValue = _msmCommonApplicableTreatyCdList.FindValueByCommonCd(_editedContainerData.ContainerApplicableTreatyCd);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ApplicableTreatyCdSelectBox_OnChange));
        }

        private void VanningFormSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VanningFormSelectBox_OnChange));
            try
            {
                if (e == null) return;

                _editedContainerData.VanningForm = e.Value.ToString();
                _editedContainerData.VanningFormValue = _msmCommonVanningFormList.FindValueByCommonCd(_editedContainerData.VanningForm);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(VanningFormSelectBox_OnChange));
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                await ValidateAsync();

                if (_errorMessageList.Any())
                    return;

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveButton_OnClickAsync));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                MsmContainer containerToSave = _editedContainerData.ConvertToMsmContainer();
                containerToSave.LastUpdatedByCd = _userName;

                await MsmContainerCommandService.MS179SaveAsync(containerToSave);

                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private void CloseConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private void CloseSavedMessageModal_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _showsSavedMessageModal = false;
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private void CloseErrorModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _errorMessageList.Clear();
                _showsSavedMessageModal = false;
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (!_editedContainerData.MaxGrossWeight.MatchesMaxGrossWeightFormat())
                {
                    _maxGrossWeightBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「G/W」は1以上99999以下の整数(半角)で入力してください。");
                }

                if (!_editedContainerData.TareWeight.MatchesMaxTireWeightFormat())
                {
                    _tareWeightBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「T/W」は1以上99999以下の整数(半角)で入力してください。");
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateAsync));
        }

        private void ResetInputErrors()
        {
            _maxGrossWeightBackColor = DefaultColor.BackColor;
            _tareWeightBackColor = DefaultColor.BackColor;
        }

        private async Task ContainerProductionDate_OnChangeAsync(ChangeEventArgs e)
        {
            _containerProductionDateTextColor = DefaultColor.DateEmptyTextColor;
            _editedContainerData.ContainerProductionDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _editedContainerData.ContainerProductionDate = Convert.ToDateTime(e.Value);
            _containerProductionDateTextColor = DefaultColor.TextColor;
        }
    }
}
