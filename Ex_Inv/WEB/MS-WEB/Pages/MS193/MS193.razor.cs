using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS193
{
    public partial class MS193 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS193;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmEdiCostQueryService MsmEdiCostQueryService { get; set; } = null!;
        [Inject]
        public IMsmEdiCostCommandService MsmEdiCostCommandService { get; set; } = null!;
        [Inject]
        public IMsmPortQueryService MsmPortQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS193> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MsmEdicost> _msmEdiCostList = new();
        private List<EDICostDataForGridView> _ediCostGridViewDataList = new();
        private List<MsmCommon> _containerSizes = new();
        private List<MsmCommon> _containerTypes = new();
        private List<MsmPort> _msmPortList = new();
        private List<MsmTerminal> _msmTerminalList = new();
        private List<InventoryStatus> _inventoryStatusList = InventoryStatus.Items();
        private HashSet<EDICostDataForGridView> _selectedEdiCostList = new();
        private List<string> _errorMessageList = new();

        private User _user = new();
        private EDICostDataForGridView _editEDICostData = new();
        private CrudMode _crudMode = CrudMode.Read;

        private string _userName = "";
        private string _documentKindBackColor = "";
        private string _costCodeBackColor = "";
        private string _priceBackColor = "";
        private string _descriptionBackColor = "";
        private string _containerSizeBackColor = "";
        private string _containerTypeBackColor = "";
        private string _fullEmptyBackColor = "";
        private string _statusBackColor = "";
        private string _deliveryBackColor = "";
        private string _yardBackColor = "";
        private string _destinationBackColor = "";

        private bool _showsModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isReloadProcessing = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadLatestEdiCostDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
        }

        private async Task LoadLatestEdiCostDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadLatestEdiCostDataAsync));
            try
            {
                await LoadCurrentMasterDataAsync();
                CreateDisplayData();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadLatestEdiCostDataAsync));
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                var ediCostList = await MsmEdiCostQueryService.FetchAllAsync();
                _msmEdiCostList = ediCostList.OrderByDocumentKind();
                _containerSizes = await MsmCommonQueryService.FetchContainerSizesAsync();
                _containerTypes = await MsmCommonQueryService.FetchContainerTypesAsync();
                _msmPortList = await MsmPortQueryService.FetchByPortOfCallFlgAsync();
                _msmTerminalList = await MsmTerminalQueryService.FetchAllAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private void CreateDisplayData()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayData));
            try
            {
                var ediCostDataForGridViewsList = new List<EDICostDataForGridView>();
                foreach (var ediCost in _msmEdiCostList)
                {
                    var ediCostDataForView = new EDICostDataForGridView(ediCost);
                    ediCostDataForGridViewsList.Add(ediCostDataForView);
                }
                _ediCostGridViewDataList = ediCostDataForGridViewsList;

                if (IsSelectingOneEDICost())
                {
                    var selectedEdiCost = _selectedEdiCostList.First();
                    _selectedEdiCostList = _ediCostGridViewDataList
                        .Where(x => x.Id == selectedEdiCost.Id)
                        .ToHashSet();
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayData));
        }

        private async Task RedisplayButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RedisplayButton_OnClickAsync));
            try
            {
                if (_isReloadProcessing)
                    return;

                _isReloadProcessing = true;

                _selectedEdiCostList = new();
                await LoadCurrentMasterDataAsync();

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
                    _editEDICostData = new EDICostDataForGridView();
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
                if (!IsSelectingEDICost())
                    return;

                if (!IsSelectingOneEDICost())
                {
                    _errorMessageList.Clear();
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                _editEDICostData = _selectedEdiCostList.First().Clone();
                ResetInputErrors();
                _crudMode = CrudMode.Update;
                _showsModal = true;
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
                if (!IsSelectingEDICost())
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

        private async Task EditCancelButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(EditCancelButton_OnClickAsync));
            try
            {
                await CloseDialogAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(EditCancelButton_OnClickAsync));
        }

        private async Task CloseDialogAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDialogAsync));
            try
            {
                if (_crudMode == CrudMode.Delete)
                    _selectedEdiCostList = new();

                if (IsSelectingEDICost())
                    _editEDICostData = _selectedEdiCostList.FirstOrDefault().Clone();

                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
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

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                await ValidateEDICostAsync();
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

        private async ValueTask ValidateEDICostAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateEDICostAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (_editEDICostData.DocumentKind == null)
                {
                    _documentKindBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「請求区分」を選択してください。");
                }

                if (!_editEDICostData.CostCode.MatchesCostCodeFormat())
                {
                    _costCodeBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「コード」は8文字以下で入力してください。");
                }

                if (!_editEDICostData.Price.MatchesPriceFormat())
                {
                    _priceBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「単価」は1以上99999以下の整数(半角)で入力してください。");
                }

                if (!_editEDICostData.Description.MatchesDescriptionFormat())
                {
                    _descriptionBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「説明」は64文字以下で入力してください。");
                }


                if (!_msmPortList.HasMsmPort(_editEDICostData.Delivery))
                {
                    _deliveryBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("「DELIVERY」はPORTマスタに登録されているPORTコードを入力してください。");
                }

                if (_crudMode == CrudMode.Create)
                {
                    if (await MsmEdiCostQueryService.HasSameEdiCostAsync(_editEDICostData))
                    {
                        _documentKindBackColor = DefaultColor.ErrorColor;
                        _containerSizeBackColor = DefaultColor.ErrorColor;
                        _containerTypeBackColor = DefaultColor.ErrorColor;
                        _fullEmptyBackColor = DefaultColor.ErrorColor;
                        _statusBackColor = DefaultColor.ErrorColor;
                        _deliveryBackColor = DefaultColor.ErrorColor;
                        _yardBackColor = DefaultColor.ErrorColor;
                        _destinationBackColor = DefaultColor.ErrorColor;
                        _errorMessageList.Add("既に同じEDI請求が登録されています。");
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateEDICostAsync));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                var ediCost = _editEDICostData.ConvertToMsmEdiCost(_userName);
                await MsmEdiCostCommandService.SaveAsync(ediCost);

                _selectedEdiCostList = new();
                _selectedEdiCostList.Add(_editEDICostData);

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

        private async Task YesForDeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesForDeleteButton_OnClickAsync));
            try
            {
                var deleteEDICostList = _selectedEdiCostList
                    .Select(cost => cost.ConvertToMsmEdiCost(_userName))
                    .ToList();

                _errorMessageList.Clear();
                await MsmEdiCostCommandService.DeleteAsync(deleteEDICostList);

                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
            }
            catch (InvalidOperationException ex)
            {
                Logger.WriteExpectedExceptionOccured(ex);
                _errorMessageList.Add(ex.Message);
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesForDeleteButton_OnClickAsync));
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
                _showsSavedMessageModal = false;
                _showsConfirmationModal = false;

                if (_errorMessageList.Any())
                {
                    _errorMessageList.Clear();
                    _isReloadProcessing = false;
                    Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
                    return;
                }

                await LoadLatestEdiCostDataAsync();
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

        private bool IsSelectingEDICost()
        {
            return _selectedEdiCostList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneEDICost()
        {
            return _selectedEdiCostList?.Count(x => x is not null) == 1;
        }

        private void ResetInputErrors()
        {
            _documentKindBackColor = DefaultColor.BackColor;
            _costCodeBackColor = DefaultColor.BackColor;
            _priceBackColor = DefaultColor.BackColor;
            _descriptionBackColor = DefaultColor.BackColor;
            _deliveryBackColor = DefaultColor.BackColor;
            _yardBackColor = DefaultColor.BackColor;
            _destinationBackColor = DefaultColor.BackColor;
            _containerSizeBackColor = DefaultColor.BackColor;
            _containerTypeBackColor = DefaultColor.BackColor;
            _fullEmptyBackColor = DefaultColor.BackColor;
            _statusBackColor = DefaultColor.BackColor;
        }

        private string CurrentSelectedEDICostDataCountLabel
            => $"選択中：{_selectedEdiCostList.Count}/{_ediCostGridViewDataList.Count}";

        private string GetSelectedRowStyle(EDICostDataForGridView ediCostData, int rowIndex)
        {
            return _selectedEdiCostList.Contains(ediCostData) ? ListStyle.Row.Selected : "";
        }
    }
}
