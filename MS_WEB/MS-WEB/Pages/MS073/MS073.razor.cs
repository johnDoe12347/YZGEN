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
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS073> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<ContainerDataForGridView> _containerViewDataList = new();
        private List<MsmContainer> _msmContainerList = new();
        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<MsmCommon> _msmCommonOwnerShipCdList = new();
        private List<MsmCommon> _msmCommonApplicableTreatyCdList = new();
        private List<MsmCommon> _msmCommonVanningFormList = new();
        private List<string> _errorMessageList = new();
        private HashSet<ContainerDataForGridView> _selectedContainerList = new();

        private ContainerDataForGridView _containerItem = new();
        private CrudMode _crudMode = CrudMode.Read;
        private User _user = new();

        private bool _showsContainerUpdateModal = false;
        private bool _isReloadProcessing = false;
        private bool _showsContainerDeleteModal = false;
        private bool _showsContainerCreationModal = false;

        private string _userName = "";
        private readonly char[] _initials = Enumerable.Range('A', 26).Select(x => (char)x).ToArray();

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadLatestContainerDataAsync();
                CreateDisplayData();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
        }

        private async Task LoadLatestContainerDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _msmContainerList = await MsmContainerQueryService.FetchAllAsync();
                _msmCommonOwnerShipCdList = await MsmCommonQueryService.FetchOwnershipCdsAsync();
                _msmCommonApplicableTreatyCdList = await MsmCommonQueryService.FetchApplicableTreatyCdsAsync();
                _msmCommonVanningFormList = await MsmCommonQueryService.FetchVanningFormsAsync();
                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void CreateDisplayData()
        {
            Logger.WriteMethodStarted(_userName);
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
            Logger.WriteMethodFinished(_userName);
        }

        private async Task RedisplayButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (_isReloadProcessing)
                    return;

                _isReloadProcessing = true;

                _containerItem = new();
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
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ShowRegisterModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _containerItem = new();

                _containerItem.ContainerProductionDate = DateTime.Now;

                if (_containerItem.ContainerProductionDate.HasValue)
                    _containerItem.ContainerProductionDateTextColor = DefaultColor.TextColor;
                else
                    _containerItem.ContainerProductionDateTextColor = DefaultColor.DateEmptyTextColor;

                _showsContainerCreationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ShowEditModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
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

                _containerItem = _selectedContainerList.FirstOrDefault().Clone();

                if (!string.IsNullOrWhiteSpace(_containerItem.ContainerOwnershipCd))
                    _containerItem.OwnereShipValue = _msmCommonOwnerShipCdList.FindValueByCommonCd(_containerItem.ContainerOwnershipCd);

                if (!string.IsNullOrWhiteSpace(_containerItem.ContainerApplicableTreatyCd))
                    _containerItem.ApplicableTreatyValue = _msmCommonApplicableTreatyCdList.FindValueByCommonCd(_containerItem.ContainerApplicableTreatyCd);

                if (!string.IsNullOrWhiteSpace(_containerItem.VanningForm))
                    _containerItem.VanningFormValue = _msmCommonVanningFormList.FindValueByCommonCd(_containerItem.VanningForm);

                if (!string.IsNullOrWhiteSpace(_containerItem.ShippingCd))
                    _containerItem.ShippingNmJpn = _msmShippingLineList.FindShippingNmJpnByShippingCd(_containerItem.ShippingCd);

                if (_containerItem.ContainerProductionDate.HasValue)
                    _containerItem.ContainerProductionDateTextColor = DefaultColor.TextColor;
                else
                    _containerItem.ContainerProductionDateTextColor = DefaultColor.DateEmptyTextColor;

                _showsContainerUpdateModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ShowDeleteModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!IsSelectingContainers())
                    return;

                _showsContainerDeleteModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private bool IsSelectingContainers()
        {
            return _selectedContainerList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneContainer()
        {
            return _selectedContainerList?.Count(x => x is not null) == 1;
        }

        private async Task CloseDialogAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (_crudMode == CrudMode.Delete)
                    _selectedContainerList = new();

                if (IsSelectingContainers())
                    _containerItem = _selectedContainerList.FirstOrDefault().Clone();

            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseErrorModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessageList.Clear();
                await LoadLatestContainerDataAsync();
                await CloseDialogAsync();
            }
            catch (Exception ex)
            {
                _isReloadProcessing = false;
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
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

        private async ValueTask ReloadDisplayDataAsync()
        {
            await LoadLatestContainerDataAsync();
            CreateDisplayData();

            _selectedContainerList = _containerViewDataList
                .Where(x => x.ContainerNo == _containerItem.ContainerNo)
                .ToHashSet();

            StateHasChanged();
        }

        private async ValueTask ContainerCreationModal_OnAfterSaved()
        {
            _showsContainerCreationModal = false;
            await ReloadDisplayDataAsync();
        }

        private async ValueTask ContainerUpdateModal_OnAfterSaved()
        {
            _showsContainerUpdateModal = false;
            await ReloadDisplayDataAsync();
        }
    }
}
