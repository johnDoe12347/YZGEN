using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS035
{
    public partial class MS035 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS035;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null;
        [Inject]
        public IMstDamageQueryService MstDamageQueryService { get; set; } = null;
        [Inject]
        public IMstForwardingQueryService MstForwardingQueryService { get; set; } = null;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMstForwardingDeleteTransactionService MstForwardingDeleteTransactionService { get; set; } = null;
        [Inject]
        public ILogger<MS035> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<FgContainer> _containerGripViewList = new();
        private List<MstContainer> _mstContaienrList = new();
        private List<FgForwarding> _fgForwardingGripViewList = new();
        private List<YotWorkResult> _yotWorkResultList = new();
        private HashSet<FgForwarding> _selectedFgForwardingList = new();
        private HashSet<FgContainer> _selectedContainerGripViewList = new();
        private List<string> _errorMessageList = new();

        private User _user = new();

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsForwardingRegistModal = false;
        private bool _showsForwardingUpdateModal = false;
        private bool _findByContainerNo = false;
        private bool _showsModal = true;
        private bool _isProcessSearching = false;
        private bool _showsAnotherUserErrorMessageModal = false;

        private string _userName = "";
        private string _operatorCd;
        private string _shippingCd;
        private string _shippingNmJpn;
        private string _containerNo;

        private int _displayScope = 1;
        private int _forwardingDiv = 1;

        private DateTime _forwardingDate;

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
                _forwardingDate = DateTime.Now.Date;

                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();
                var containerNoList = await MsmContainerQueryService.FetchContainerNoAsync();
                _mstContaienrList = await MstContainerQueryService.FetchByContainerNoListAndOperatorCdAsync(containerNoList, _operatorCd);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadMasterDataAsync));
        }

        public async Task NavigateRegistForwardingScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateRegistForwardingScreen_OnClickAsync));
            try
            {
                _showsForwardingRegistModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NavigateRegistForwardingScreen_OnClickAsync));
        }

        public async Task NavigateUpdateForwardingScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateUpdateForwardingScreen_OnClickAsync));
            try
            {
                if (!IsSelectingOneForwarding())
                {
                    _errorMessageList.Add("行が選択、または特定されていません。");
                    return;
                }

                _showsForwardingUpdateModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NavigateUpdateForwardingScreen_OnClickAsync));
        }

        public void ShippingLineSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ShippingLineSelectBox_OnChange));
            try
            {
                if (e == null) return;

                _shippingCd = e.Value.ToString();
                var selectedShippingLine = _msmShippingLineList.FindByShippingCd(_shippingCd);

                if (selectedShippingLine != null)
                    _shippingNmJpn = selectedShippingLine.ShippingNmJpn;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShippingLineSelectBox_OnChange));
        }

        private async Task DisplayForwardingAndContainerData_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DisplayForwardingAndContainerData_OnClickAsync));
            try
            {
                if (_isProcessSearching)
                    return;

                _isProcessSearching = true;

                await CreateDisplayDataAsync();

                if (!IsExistingForwardingForView())
                {
                    _errorMessageList.Add("データを取得できませんでした。");
                    return;
                }

                _isProcessSearching = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DisplayForwardingAndContainerData_OnClickAsync));
        }

        private async Task CreateDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayDataAsync));
            try
            {
                await CreateDisplayForwardingDataForView();
                await CreateDisplayContainerDataForView();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayDataAsync));
        }

        private async ValueTask CreateDisplayForwardingDataForView()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayForwardingDataForView));
            try
            {
                _fgForwardingGripViewList = new();
                _containerGripViewList = new();

                var contaienrList = await MstContainerQueryService.FetchByOperatorCdAndDeleteFlgAsync(_operatorCd);
                var fgForwardingCountList = contaienrList.FindForwardingIdAndCountList();
                _yotWorkResultList = await YotWorkResultQueryService.FetchByContainerInfoListAsync(contaienrList);

                foreach (var fgForwardingCount in fgForwardingCountList)
                {
                    var containerIdList = contaienrList.FindContainerInfoIdList(fgForwardingCount.ForwardingId);
                    fgForwardingCount.ContainerCompletionCount = _yotWorkResultList.FindContainerCountByContainerInfoIdList(containerIdList);
                }

                if (string.IsNullOrEmpty(_containerNo))
                {
                    var forwardingList = await MstForwardingQueryService.FetchByShippingCdForwardingDivForwardingDateAndOperatorCdAsync(_shippingCd, _forwardingDiv, _forwardingDate, _operatorCd);

                    foreach (var forwarding in forwardingList)
                    {
                        var forwardingIdAndCount = fgForwardingCountList.FirstOrDefault(x => x.ForwardingId == forwarding.ForwardingId);

                        if (_displayScope == 0)
                        {
                            InitializeForwardingDataForView(forwarding, forwardingIdAndCount);
                        }
                        else if (_displayScope == 1 && forwardingIdAndCount != null && forwardingIdAndCount.ContainerCount == forwardingIdAndCount.ContainerCompletionCount)
                        {
                            InitializeForwardingDataForView(forwarding, forwardingIdAndCount);
                        }
                        else if (_displayScope == 2 && (forwardingIdAndCount == null || forwardingIdAndCount.ContainerCount > forwardingIdAndCount.ContainerCompletionCount))
                        {
                            InitializeForwardingDataForView(forwarding, forwardingIdAndCount);
                        }
                    }
                }
                else
                {
                    var forwardingIdList = contaienrList.CreateForwardingIdListByContainerNo(_containerNo);
                    var forwardingList = await MstForwardingQueryService.FetchByForwardingIdListAndOperatorCdAsync(forwardingIdList, _operatorCd);

                    if (forwardingList.Any())
                    {
                        foreach (var forwarding in forwardingList)
                        {
                            var forwardingIdAndCount = fgForwardingCountList.FirstOrDefault(x => x.ForwardingId == forwarding.ForwardingId);
                            InitializeForwardingDataForView(forwarding, forwardingIdAndCount);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayForwardingDataForView));
        }

        private void InitializeForwardingDataForView(MstForwarding forwarding, FgForwardingCount forwardingIdAndCount)
        {
            Logger.WriteMethodStarted(_userName, nameof(InitializeForwardingDataForView));
            try
            {
                var fgForwarding = new FgForwarding(forwarding, forwardingIdAndCount);
                _fgForwardingGripViewList.Add(fgForwarding);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(InitializeForwardingDataForView));
        }

        private async ValueTask CreateDisplayContainerDataForView()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayContainerDataForView));
            try
            {
                _containerGripViewList = new();

                var forwardingIdList = _fgForwardingGripViewList.Select(x => x.ForwardingId.ToString()).ToList();
                var contaienrList = await MstContainerQueryService.FetchByForwardingIdListAndOperatorCdAsync(forwardingIdList, _operatorCd);

                foreach (var container in contaienrList)
                {
                    var yotWorkResult = _yotWorkResultList.FindByContainerInfoIdList(container.ContainerInfoId);
                    var fgContainer = new FgContainer(container, yotWorkResult);

                    _containerGripViewList.Add(fgContainer);
                }

                foreach (var container in _containerGripViewList)
                {
                    var damageList = await MstDamageQueryService.FetchInByContainerInfoIdAsync(container.ContainerInfoId);

                    if (damageList.Any())
                    {
                        var damageRepair = new Dictionary<int?, string>() {
                            {1, "小修理"}, {2, "大修理" }, {3, "仮修理" }, {4, "修理不要" }
                        };

                        var damageClean = new Dictionary<int?, string>() {
                            {1, "水洗い" }, {2, "科学洗浄" }, {3, "温水洗浄" }, {4, "清掃" }, {5, "洗浄不要" }
                        };

                        container.DamageRepair = string.Join(", ", damageList.Select(d =>
                            damageRepair.ContainsKey(d.DamageRepairDiv) ? damageRepair[d.DamageRepairDiv] : "なし"));
                        container.DamageClean = damageList.Select(d =>
                            damageClean.ContainsKey(d.DamageCleanDiv) ? damageClean[d.DamageCleanDiv] : "なし").FirstOrDefault();
                    }
                    else
                    {
                        container.DamageRepair = "なし";
                        container.DamageClean = "なし";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayContainerDataForView));
        }

        private void ContainerNoSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerNoSelectBox_OnChange));
            try
            {
                if (e == null) return;

                _containerNo = e.Value.ToString();
                _findByContainerNo = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ContainerNoSelectBox_OnChange));
        }

        private async Task DeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DeleteButton_OnClickAsync));
            try
            {
                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DeleteButton_OnClickAsync));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                var deleteForwardingList = _selectedFgForwardingList
                    .Select(x => x.ConvertToMstForwarding())
                    .ToList();

                await MstForwardingDeleteTransactionService.DeleteAsync(deleteForwardingList, _operatorCd);

                _showsSavedMessageModal = true;
            }
            catch (InvalidOperationException ex)
            {
                Logger.WriteExpectedExceptionOccured(ex);
                _showsAnotherUserErrorMessageModal = true;
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private async Task NoButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NoButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NoButton_OnClickAsync));
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _isProcessSearching = false;
                });

                if (_errorMessageList.Any())
                {
                    _errorMessageList.Clear();
                    Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
                    return;
                }

                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                _isProcessSearching = false;
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private bool IsExistingForwardingForView()
        {
            return _fgForwardingGripViewList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingForwarding()
        {
            return _selectedFgForwardingList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneForwarding()
        {
            return _selectedFgForwardingList?.Count(x => x is not null) == 1;
        }

        private string CurrentSelectedForwardingCountLabel
            => $"選択中：{_selectedFgForwardingList.Count}/{_fgForwardingGripViewList.Count}";

        private string GetSelectedRowStyle(FgForwarding fgForwarding, int rowIndex)
        {
            return _selectedFgForwardingList.Contains(fgForwarding) ? ListStyle.Row.Selected : "";
        }

        private string CurrentSelectedContainerCountLabel
            => $"選択中：{_selectedContainerGripViewList.Count}/{_containerGripViewList.Count}";

        private string GetSelectedContinerGripRowStyle(FgContainer fgContainer, int rowIndex)
        {
            return _selectedContainerGripViewList.Contains(fgContainer) ? ListStyle.Row.Selected : "";
        }

        private async Task ShowReturnEditModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsAnotherUserErrorMessageModal = false;
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ReloadModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await CreateDisplayDataAsync();
                _showsAnotherUserErrorMessageModal = false;
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }
    }
}
