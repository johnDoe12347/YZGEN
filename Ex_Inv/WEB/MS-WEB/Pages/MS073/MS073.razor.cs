using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS073
{
    public partial class MS073 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS073;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerCommandService MsmContainerCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS073> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<ContainerDataForGridView> _containerViewDataList = new();
        private List<MsmContainer> _msmContainerList = new();
        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<MsmCommon> _msmCommonContainerSizeList = new();
        private List<MsmCommon> _msmCommonContainerTypeList = new();
        private List<MsmCommon> _msmCommonContainerHeightList = new();
        private List<MsmCommon> _msmCommonOwnerShipCdList = new();
        private List<MsmCommon> _msmCommonApplicableTreatyCdList = new();
        private List<MsmCommon> _msmCommonVanningFormList = new();
        private List<string> _errorMessageList = new();
        private HashSet<ContainerDataForGridView> _selectedContainerList = new();

        private ContainerDataForGridView _editedContainerData = new();
        private CrudMode _crudMode = CrudMode.Read;
        private User _user = new();

        private bool _showsModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsContainerCheckDigitErrorModal = false;
        private bool _isReloadProcessing = false;
        private string _userName = "";
        private string _maxGrossWeightBackgroundColor = "";
        private string _tareWeightBackgroundColor = "";
        private string _containerNoBackgroundColor = "";
        private string _containerSizeBackgroundColor = "";
        private string _containerTypeBackgroundColor = "";
        private string _containerHeightBackgroundColor = "";
        private readonly char[] _initials = Enumerable.Range('A', 26).Select(x => (char)x).ToArray();

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadLatestContainerDataAsync();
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
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
        }

        private async Task LoadLatestContainerDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadLatestContainerDataAsync));
            try
            {
                _msmContainerList = await MsmContainerQueryService.FetchAllAsync();
                _msmCommonContainerSizeList = await MsmCommonQueryService.FetchContainerSizesAsync();
                _msmCommonContainerTypeList = await MsmCommonQueryService.FetchContainerTypesAsync();
                _msmCommonContainerHeightList = await MsmCommonQueryService.FetchContainerHeightAsync();
                _msmCommonOwnerShipCdList = await MsmCommonQueryService.FetchOwnershipCdsAsync();
                _msmCommonApplicableTreatyCdList = await MsmCommonQueryService.FetchApplicableTreatyCdsAsync();
                _msmCommonVanningFormList = await MsmCommonQueryService.FetchVanningFormsAsync();
                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();

                CreateDisplayData();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadLatestContainerDataAsync));
        }

        private void CreateDisplayData()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayData));
            try
            {
                var containerDataForGridViewsList = new List<ContainerDataForGridView>();

                foreach (var container in _msmContainerList)
                {
                    var shippingLine = _msmShippingLineList.FindByShippingCd(container.ShippingCd);
                    ContainerDataForGridView vesselDataForView = new ContainerDataForGridView(container, shippingLine);

                    containerDataForGridViewsList.Add(vesselDataForView);
                }

                _containerViewDataList = containerDataForGridViewsList;

                if (IsSelectingOneContainer())
                {
                    var selectedContainer = _selectedContainerList.First();
                    _selectedContainerList = _containerViewDataList
                        .Where(x => x.ContainerNo == selectedContainer.ContainerNo)
                        .ToHashSet();
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
                _containerViewDataList = null;
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayData));
        }

        public void OwnershipCdSelectBox_OnChange(ChangeEventArgs e)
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

        public void ApplicableTreatyCdSelectBox_OnChange(ChangeEventArgs e)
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

        public void VanningFormSelectBox_OnChange(ChangeEventArgs e)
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

        private async Task RedisplayButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RedisplayButton_OnClickAsync));
            try
            {
                if (_isReloadProcessing)
                    return;

                _isReloadProcessing = true;

                _editedContainerData = new();
                _selectedContainerList = new();
                await LoadLatestContainerDataAsync();

                if (_errorMessageList.Any())
                    return;

                _isReloadProcessing = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(RedisplayButton_OnClickAsync));
        }

        private async Task ShowRegisterModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowRegisterModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _editedContainerData = new ContainerDataForGridView();
                    _editedContainerData.ContainerProductionDate = DateTime.Now;
                    ResetInputErrors();
                    _crudMode = CrudMode.Create;
                    _showsModal = true;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowRegisterModalButton_OnClickAsync));
        }

        private async Task ShowEditModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowEditModalButton_OnClickAsync));
            try
            {
                if (!IsSelectingContainers())
                    return;

                if (!IsSelectingOneContainer())
                {
                    _errorMessageList.Clear();
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                _editedContainerData = _selectedContainerList.FirstOrDefault().Clone();

                if (!string.IsNullOrWhiteSpace(_editedContainerData.ContainerOwnershipCd))
                    _editedContainerData.OwnereShipValue = _msmCommonOwnerShipCdList.FindValueByCommonCd(_editedContainerData.ContainerOwnershipCd);

                if (!string.IsNullOrWhiteSpace(_editedContainerData.ContainerApplicableTreatyCd))
                    _editedContainerData.ApplicableTreatyValue = _msmCommonApplicableTreatyCdList.FindValueByCommonCd(_editedContainerData.ContainerApplicableTreatyCd);

                if (!string.IsNullOrWhiteSpace(_editedContainerData.VanningForm))
                    _editedContainerData.VanningFormValue = _msmCommonVanningFormList.FindValueByCommonCd(_editedContainerData.VanningForm);

                if (!string.IsNullOrWhiteSpace(_editedContainerData.ShippingCd))
                    _editedContainerData.ShippingNmJpn = _msmShippingLineList.FindShippingNmJpnByShippingCd(_editedContainerData.ShippingCd);

                await Task.Run(() =>
                {
                    ResetInputErrors();
                    _crudMode = CrudMode.Update;
                    _showsModal = true;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowEditModalButton_OnClickAsync));
        }

        private async Task ShowDeleteModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowDeleteModalButton_OnClickAsync));
            try
            {
                if (!IsSelectingContainers())
                    return;

                await Task.Run(() =>
                {
                    _showsConfirmationModal = true;
                    _crudMode = CrudMode.Delete;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowDeleteModalButton_OnClickAsync));
        }

        private bool IsSelectingContainers()
        {
            return _selectedContainerList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneContainer()
        {
            return _selectedContainerList?.Count(x => x is not null) == 1;
        }

        public async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                await ValidateAsync();
                if (_errorMessageList.Any()) return;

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
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveButton_OnClickAsync));
        }

        public async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                await RegisterContainerAsync();
                ResetSelectedContainerList();
                CloseConfirmationModal();
                OpenSavedMessageModal();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private async Task YesForDeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesForDeleteButton_OnClickAsync));
            try
            {
                var deleteContainerList = _selectedContainerList
                   .Select(container => container.ConvertToMsmContainer(_userName))
                   .ToList();

                await MsmContainerCommandService.DeleteAsync(deleteContainerList);

                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesForDeleteButton_OnClickAsync));
        }

        private void CloseConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseConfirmationModalButton_OnClick));
            try
            {
                CloseConfirmationModal();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseConfirmationModalButton_OnClick));
        }

        private async Task CloseDialogAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDialogAsync));
            try
            {
                if (_crudMode == CrudMode.Delete)
                    _selectedContainerList = new();

                if (IsSelectingContainers())
                    _editedContainerData = _selectedContainerList.FirstOrDefault().Clone();

                await Task.Run(() =>
                {
                    _crudMode = CrudMode.Read;
                    _showsModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseDialogAsync));
        }

        public async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                CloseSavedMessageModal();
                CloseConfirmationModal();

                if (_errorMessageList.Any())
                {
                    _errorMessageList.Clear();
                    _isReloadProcessing = false;
                    Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
                    return;
                }

                await LoadLatestContainerDataAsync();
                await CloseDialogAsync();
            }
            catch (Exception ex)
            {
                _isReloadProcessing = false;
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async ValueTask ValidateAsync()
        {
            _errorMessageList.Clear();
            ResetInputErrors();

            if (!_editedContainerData.ContainerNo.MatchesContainerNoFormat())
            {
                _containerNoBackgroundColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「コンテナNo.」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)14文字以下で入力してください。");
            }
            else if (_crudMode == CrudMode.Create)
            {
                if (await MsmContainerQueryService.HasSameContainerAsync(_editedContainerData.ContainerNo))
                {
                    _containerNoBackgroundColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("既に存在するため、保存できません。");
                }
            }

            if (string.IsNullOrWhiteSpace(_editedContainerData.ContainerSizeCd))
            {
                _containerSizeBackgroundColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「SZ」が選択されていません。");
            }

            if (string.IsNullOrWhiteSpace(_editedContainerData.ContainerTypeCd))
            {
                _containerTypeBackgroundColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「TP」が選択されていません。");
            }

            if (string.IsNullOrWhiteSpace(_editedContainerData.ContainerHeightCd))
            {
                _containerHeightBackgroundColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「高さ」が選択されていません。");
            }

            if (!_editedContainerData.MaxGrossWeight.MatchesGrossWeightFormat())
            {
                _maxGrossWeightBackgroundColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「G/W」は1以上99999以下の整数(半角)で入力してください。");
            }

            if (!_editedContainerData.TareWeight.MatchesTireWeightFormat())
            {
                _tareWeightBackgroundColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「T/W」は1以上99999以下の整数(半角)で入力してください。");
            }
        }

        private void ResetInputErrors()
        {
            _containerNoBackgroundColor = DefaultColor.BackColor;
            _containerSizeBackgroundColor = DefaultColor.BackColor;
            _containerTypeBackgroundColor = DefaultColor.BackColor;
            _containerHeightBackgroundColor = DefaultColor.BackColor;
            _maxGrossWeightBackgroundColor = DefaultColor.BackColor;
            _tareWeightBackgroundColor = DefaultColor.BackColor;
        }

        private void ValidateCheckDigit()
        {
            if (!_editedContainerData.ContainerNo.MatchesCheckDigitFormat())
                throw new ArgumentException();
        }

        private async ValueTask ContinueContainerRegistrationAsync()
        {
            await RegisterContainerAsync();
            ResetSelectedContainerList();
            CloseConfirmationModal();
            OpenSavedMessageModal();
        }

        private async ValueTask RegisterContainerAsync()
        {
            var containerToSave = _editedContainerData.ConvertToMsmContainer(_userName);
            await MsmContainerCommandService.SaveAsync(containerToSave);
        }

        private void ResetSelectedContainerList()
        {
            _selectedContainerList = new();
            _selectedContainerList.Add(_editedContainerData);
        }

        private void OpenSavedMessageModal()
        {
            _showsSavedMessageModal = true;
        }

        private void CloseSavedMessageModal()
        {
            _showsSavedMessageModal = false;
        }

        private void OpenConfirmationModal()
        {
            _showsConfirmationModal = true;
        }

        private void CloseConfirmationModal()
        {
            _showsConfirmationModal = false;
        }

        private string GetSelectedRowStyle(ContainerDataForGridView containerData, int rowIndex)
        {
            return _selectedContainerList.Contains(containerData) ? ListStyle.Row.Selected : "";
        }

        private string CurrentSelectedContainerCountLabel
            => $"選択中：{_selectedContainerList.Count}/{_containerViewDataList.Count}";

        private Func<ContainerDataForGridView, string> _shippingCdCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.ShippingLineTextColor) ? DefaultColor.TextColor : x.ShippingLineTextColor;
            var backColor = string.IsNullOrWhiteSpace(x.ShippingLineBackColor) ? DefaultColor.BackColor : x.ShippingLineBackColor;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private async Task FilterContainesButton_OnClickAsync(char? initial)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await RedisplayButton_OnClickAsync();
                _containerViewDataList = FilterContainesByInitial(initial);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add(ErrorMessage._unexpectedException);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private List<ContainerDataForGridView> FilterContainesByInitial(char? initial)
        {
            List<ContainerDataForGridView> containers = new();

            if (initial is null)
                containers = _containerViewDataList
                    .Where(c => !_initials.Contains(c.ContainerNo.FirstOrDefault()))
                    .ToList();
            else
                containers = _containerViewDataList
                    .Where(c => c.ContainerNo.StartsWith((char)initial))
                    .ToList();

            return containers.OrderBy(c => c.ContainerNo).ToList();
        }
    }
}
