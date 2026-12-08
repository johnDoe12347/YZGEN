using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using MudBlazor;

namespace MS_WEB.Pages.MS071
{
    public partial class MS071 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS071;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmRouteQueryService MsmRouteQueryService { get; set; } = null!;
        [Inject]
        public IMsmDemurrageFreeTimeQueryService MsmDemurrageFreeTimeQueryService { get; set; } = null!;
        [Inject]
        public IMsmDemurragePriceQueryService MsmDemurragePriceQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS071> Logger { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;

        private User _user = new();
        private List<ShippingLineForGridView> _shippingLines = new();
        private HashSet<ShippingLineForGridView> _selectedShippingLines = new();
        private List<DemurrageFreeTimeForGridView> _demurrageFreeTimes = new();
        private HashSet<DemurrageFreeTimeForGridView> _selectedDemurrageFreeTimes = new();
        private List<DemurragePriceForGridView> _demurragePrices = new();
        private HashSet<DemurragePriceForGridView> _selectedDemurragePrices = new();
        private ShippingLineForGridView _selectedShippingLineItem = new();
        private MsmDemurrageFreeTime _msmDemurrageFreeTime = new();
        private ShippingLineForGridView _shippingLineItem = new();
        private DemurrageFreeTimeForGridView _demurrageFreeTimeItem = new();
        private DemurragePriceForGridView _demurragePriceItem = new();
        private bool _showsShippingLineCreationModal = false;
        private bool _showsShippingLineUpdateModal = false;
        private bool _showsShippingLineDeleteConfirmationModal = false;
        private bool _showsDemurrageFreeTimeCreationModal = false;
        private bool _showsDemurrageFreeTimeUpdateModal = false;
        private bool _showsDemurrageFreeTimeDeleteConfirmationModal = false;
        private bool _showsDemurragePriceCreationModal = false;
        private bool _showsDemurragePriceUpdateModal = false;
        private bool _showsDemurragePriceDeleteConfirmationModal = false;
        private bool _showsErrorMessageModal = false;
        private List<string> _errorMessages = new();
        private List<MsmRoute> _msmRoutes = new();
        private List<string> _routeCds = new();

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(OnInitializedAsync));
        }

        public void OpenShippingLineGroupMasterScreenButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(OpenShippingLineGroupMasterScreenButton_OnClick));

            try
            {
                var screenNo = "187";
                NavigationManager.NavigateTo($"/{screenNo}");
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(OpenShippingLineGroupMasterScreenButton_OnClick));
        }

        public async Task ReloadButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(ReloadButton_OnClickAsync));

            try
            {
                await ReloadDisplayDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(ReloadButton_OnClickAsync));
        }

        public void OpenShippingLineCreationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(OpenShippingLineCreationModalButton_OnClick));

            try
            {
                OpenShippingLineCreationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(OpenShippingLineCreationModalButton_OnClick));
        }

        public void OpenShippingLineUpdateModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(OpenShippingLineUpdateModalButton_OnClick));

            try
            {
                _shippingLineItem = _selectedShippingLines.Single().Clone();
                OpenShippingLineUpdateModal();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(OpenShippingLineUpdateModalButton_OnClick));
        }

        public void OpenShippingLineDeleteConfirmationButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(OpenShippingLineDeleteConfirmationButton_OnClick));

            try
            {
                _shippingLineItem = _selectedShippingLines.Single().Clone();
                OpenShippingLineDeleteConfirmationModal();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(OpenShippingLineDeleteConfirmationButton_OnClick));
        }

        public async Task OpenDemurrageFreeTimeCreationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(OpenDemurrageFreeTimeCreationModalButton_OnClickAsync));

            try
            {
                _shippingLineItem = _selectedShippingLines.Single().Clone();
                OpenDemurrageFreeTimeCreationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(OpenDemurrageFreeTimeCreationModalButton_OnClickAsync));
        }

        public void OpenDemurrageFreeTimeUpdateModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(OpenDemurrageFreeTimeUpdateModalButton_OnClick));

            try
            {
                _shippingLineItem = _selectedShippingLines.Single().Clone();

                _demurrageFreeTimeItem = _selectedDemurrageFreeTimes.Single().Clone();
                _msmDemurrageFreeTime = _demurrageFreeTimeItem.ConvertToMsmDemurrageFreeTime();
                _msmDemurrageFreeTime.CountsHolidays = _msmDemurrageFreeTime.CountsHolidays;
                _msmDemurrageFreeTime.CountsSundays = _msmDemurrageFreeTime.CountsSundays;
                _msmDemurrageFreeTime.CountsSaturdays = _msmDemurrageFreeTime.CountsSaturdays;
                OpenDemurrageFreeTimeUpdateModal();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(OpenDemurrageFreeTimeUpdateModalButton_OnClick));
        }

        public void OpenDemurrageFreeTimeDeleteConfirmationButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(OpenDemurrageFreeTimeDeleteConfirmationButton_OnClick));

            try
            {
                _demurrageFreeTimeItem = _selectedDemurrageFreeTimes.Single().Clone();
                OpenDemurrageFreeTimeDeleteConfirmationModal();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(OpenDemurrageFreeTimeDeleteConfirmationButton_OnClick));
        }

        public async Task OpenDemurragePriceCreationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(OpenDemurragePriceCreationModalButton_OnClickAsync));

            try
            {
                _shippingLineItem = _selectedShippingLines.Single().Clone();
                OpenDemurragePriceCreationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(OpenDemurragePriceCreationModalButton_OnClickAsync));
        }

        public void OpenDemurragePriceUpdateModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(OpenDemurragePriceUpdateModalButton_OnClick));

            try
            {
                _shippingLineItem = _selectedShippingLines.Single().Clone();
                _demurragePriceItem = _selectedDemurragePrices.Single().Clone();
                OpenDemurragePriceUpdateModal();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(OpenDemurragePriceUpdateModalButton_OnClick));
        }

        public void OpenDemurragePriceDeleteConfirmationButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(OpenDemurragePriceDeleteConfirmationButton_OnClick));

            try
            {
                _demurragePriceItem = _selectedDemurragePrices.Single().Clone();
                OpenDemurragePriceDeleteConfirmationModal();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(OpenDemurragePriceDeleteConfirmationButton_OnClick));
        }

        public void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(CloseErrorMessageModalButton_OnClick));

            try
            {
                CloseErrorMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(CloseErrorMessageModalButton_OnClick));
        }

        private void OpenShippingLineCreationModal()
        {
            _showsShippingLineCreationModal = true;
        }

        private void OpenShippingLineUpdateModal()
        {
            _showsShippingLineUpdateModal = true;
        }

        private void OpenShippingLineDeleteConfirmationModal()
        {
            _showsShippingLineDeleteConfirmationModal = true;
        }

        private void OpenDemurrageFreeTimeCreationModal()
        {
            _showsDemurrageFreeTimeCreationModal = true;
        }

        private void OpenDemurrageFreeTimeUpdateModal()
        {
            _showsDemurrageFreeTimeUpdateModal = true;
        }

        private void OpenDemurrageFreeTimeDeleteConfirmationModal()
        {
            _showsDemurrageFreeTimeDeleteConfirmationModal = true;
        }

        private void OpenDemurragePriceCreationModal()
        {
            _showsDemurragePriceCreationModal = true;
        }

        private void OpenDemurragePriceUpdateModal()
        {
            _showsDemurragePriceUpdateModal = true;
        }

        private void OpenDemurragePriceDeleteConfirmationModal()
        {
            _showsDemurragePriceDeleteConfirmationModal = true;
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
            _showsErrorMessageModal = false;
        }

        private async ValueTask SetUserInfomationAsync()
        {
            var userName = await AuthenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(userName);
        }

        private async ValueTask CreateDisplayDataAsync()
        {
            var shippingLines = await MsmShippingLineQueryService.FetchAllAsync();
            _shippingLines = shippingLines
                .Select(x => new ShippingLineForGridView(x))
                .ToList();

            _demurrageFreeTimes = new();
            _demurragePrices = new();
        }

        private async Task ShippingListItem_RowClickAsync(DataGridRowClickEventArgs<ShippingLineForGridView> selectedRow)
        {
            Logger.WriteMethodStarted(_user.Name, nameof(ShippingListItem_RowClickAsync));

            try
            {
                _demurrageFreeTimes = new();
                _demurragePrices = new();

                if (_selectedShippingLines.FirstOrDefault() != selectedRow.Item)
                {
                    _selectedShippingLines = new();
                    _selectedShippingLines.Add(selectedRow.Item);

                    await ShowAllListAsync(_selectedShippingLines.First());
                }
                else
                    _selectedShippingLines = new();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(ShippingListItem_RowClickAsync));
        }

        private async ValueTask FetchRoutesCdByShippingCdAsync(ShippingLineForGridView selectShippingLine)
        {
            string shippingCd = selectShippingLine.ShippingCd;

            _msmRoutes = await MsmRouteQueryService.FetchByShippingCdAsync(shippingCd);
            _routeCds = _msmRoutes.Select(x => x.RoutesCd).ToList();
        }

        private async ValueTask FetchDemurrageFreeTimeListByRouteCdAndShippingCdAsync(List<string> routeCds, string shippingCd)
        {
            var msmDemurrageFreeTimeList = await MsmDemurrageFreeTimeQueryService.FetchByRouteCdListAndShippingCdAsync(routeCds, shippingCd);

            if (msmDemurrageFreeTimeList == null || msmDemurrageFreeTimeList.Count == 0)
                return;

            _demurrageFreeTimes = msmDemurrageFreeTimeList
                .Select(x => new DemurrageFreeTimeForGridView(x))
                .Distinct()
                .OrderBy(x => x.PresetName)
                .ThenBy(x => x.ContainerType)
                .ThenBy(x => x.ApplicableLimitCount)
                .ToList();
        }

        private async ValueTask FetchDemurragePriceListByRouteCdAndShippingCdAsync(List<string> routeCdList, string shippingCd)
        {
            var msmDemurragePriceList = await MsmDemurragePriceQueryService.FetchByRouteCdListAndShippingCdAsync(routeCdList,shippingCd);

            if (msmDemurragePriceList.Count == 0)
                return;

            _demurragePrices = msmDemurragePriceList
                .Select(x => new DemurragePriceForGridView(x))
                .Distinct()
                .OrderBy(x => x.PresetName)
                .ThenBy(x => x.ContainerSize)
                .ThenBy(x => x.ContainerType)
                .ThenBy(x => x.ApplicableLimitDays)
                .ToList();
        }

        private void DemurrageFreeTimeListItem_RowClick(DataGridRowClickEventArgs<DemurrageFreeTimeForGridView> selectedRow)
        {
            Logger.WriteMethodStarted(_user.Name, nameof(DemurrageFreeTimeListItem_RowClick));

            try
            {
                if (_selectedDemurrageFreeTimes.FirstOrDefault() != selectedRow.Item)
                {
                    _selectedDemurrageFreeTimes = new();
                    _selectedDemurrageFreeTimes.Add(selectedRow.Item);
                }
                else
                    _selectedDemurrageFreeTimes = new();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(DemurrageFreeTimeListItem_RowClick));
        }

        private void DemurragePriceListItem_RowClick(DataGridRowClickEventArgs<DemurragePriceForGridView> selectedRow)
        {
            Logger.WriteMethodStarted(_user.Name, nameof(DemurragePriceListItem_RowClick));

            try
            {
                var a = _selectedDemurragePrices;
                if (_selectedDemurragePrices.FirstOrDefault() != selectedRow.Item)
                {
                    _selectedDemurragePrices = new();
                    _selectedDemurragePrices.Add(selectedRow.Item);
                }
                else
                    _selectedDemurragePrices = new();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(DemurragePriceListItem_RowClick));
        }

        private async Task ShippingListItem_ChangedAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(ShippingListItem_ChangedAsync));

            try
            {
                _demurrageFreeTimes = new();
                _demurragePrices = new();

                if (_selectedShippingLines.Count == 1)
                {
                    _selectedShippingLineItem = _selectedShippingLines.First();
                    await ShowAllListAsync(_selectedShippingLines.First());
                }
                else if (_selectedShippingLines.Count == 2)
                {
                    _selectedShippingLines.Remove(_selectedShippingLineItem);
                    _selectedShippingLineItem = new();
                    _selectedShippingLineItem = _selectedShippingLines.First();
                    await ShowAllListAsync(_selectedShippingLines.First());
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(ShippingListItem_ChangedAsync));
        }

        private async ValueTask ShowAllListAsync(ShippingLineForGridView shippingLine)
        {
            await FetchRoutesCdByShippingCdAsync(shippingLine);
            await FetchDemurrageFreeTimeListByRouteCdAndShippingCdAsync(_routeCds, shippingLine.ShippingCd);
            await FetchDemurragePriceListByRouteCdAndShippingCdAsync(_routeCds,shippingLine.ShippingCd);
        }

        private async ValueTask ReloadDisplayDataAsync()
        {
            _selectedShippingLines = new();
            _selectedDemurrageFreeTimes = new();
            _selectedDemurragePrices = new();
            await CreateDisplayDataAsync();
            StateHasChanged();
        }

        private async ValueTask LoadDisplayAsync()
        {
            _demurrageFreeTimes = new();
            _demurragePrices = new();
            _selectedDemurrageFreeTimes = new();
            _selectedDemurragePrices = new();

            await ShowAllListAsync(_selectedShippingLines.First());
            StateHasChanged();
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            _showsErrorMessageModal = true;
            Logger.WriteExpectedExceptionOccured(ex);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private string SelectedShippingLineRowStyleFunc(ShippingLineForGridView shippingLine, int rowIndex)
        {
            return _selectedShippingLines.Contains(shippingLine) ? ListStyle.Row.Selected : "";
        }

        private string SelectedDemurrageFreeTimeRowStyleFunc(DemurrageFreeTimeForGridView demurrageFreeTime, int rowIndex)
        {
            return _selectedDemurrageFreeTimes.Contains(demurrageFreeTime) ? ListStyle.Row.Selected : "";
        }

        private string SelectedDemurragePriceRowStyleFunc(DemurragePriceForGridView demurragePrice, int rowIndex)
        {
            return _selectedDemurragePrices.Contains(demurragePrice) ? ListStyle.Row.Selected : "";
        }

        private Func<ShippingLineForGridView, string> _shippingLineCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColor) ? DefaultColor.TextColor : x.TextColor;
            var backColor = string.IsNullOrWhiteSpace(x.BackColor) ? DefaultColor.BackColor : x.BackColor;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private bool IsSelectingShippingLine()
        {
            return _selectedShippingLines?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingDemurrageFreeTime()
        {
            return _selectedDemurrageFreeTimes?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingDemurragePrice()
        {
            return _selectedDemurragePrices?.Any(x => x is not null) ?? false;
        }
    }
}