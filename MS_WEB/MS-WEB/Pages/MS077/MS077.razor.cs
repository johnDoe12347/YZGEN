using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared;
using MS_WEB.Services.Interfaces;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;

namespace MS_WEB.Pages.MS077
{
    public partial class MS077 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS077;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmDamageCombinationQueryService MsmDamageCombinationQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmDamageQueryService MsmDamageQueryService { get; set; } = null!;
        [Inject]
        public IMsmDamageCombinationCommandService MsmDamageCombinationCommandService { get; set; } = null!;
        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS077> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MsmDamageCombination> _msmDamageCombinationList = new();
        private List<MsmDamageCombination> _editedMsmDamageCombinationList = new();
        private List<MsmCommon> _msmCommonList = new();
        private List<MsmDamage> _msmDamageParts = new();
        private List<MsmDamage> _msmDamageContents = new();
        private List<DamageCombinationDataForGridView> _damageCombinationGridViewDataList = new();
        private List<DamageDataForGridView> _damagePartsGridViewDataList = new();
        private List<DamageDataForGridView> _damageContentsGridViewDataList = new();
        private HashSet<DamageDataForGridView> _selectedDamagePartsDataList = new();
        private HashSet<DamageDataForGridView> _selectedDamageContentsDataList = new();
        private HashSet<DamageCombinationDataForGridView> _selectedDamageCombinationList = new();
        private List<string> _errorMessageList = new();

        private MsmDamageCombination _msmDamageCombination = new();
        private DamageCombinationDataForGridView _editedDamageCombinationData = new();
        private CrudMode _crudMode = CrudMode.Read;
        private User _user = new();

        private string _userName = "";
        private string _operatorCd;

        private bool _showsModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsAnotherUserErrorMessageModal = false;
        private bool _isHideRegisterColumn = false;
        private bool _isReloadProcessing = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadLatestDamageCombinationDataAsync();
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
            _operatorCd = _user.OperatorCode.Value;
        }

        private async Task LoadLatestDamageCombinationDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadLatestDamageCombinationDataAsync));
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
            Logger.WriteMethodFinished(_userName, nameof(LoadLatestDamageCombinationDataAsync));
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                _msmDamageCombinationList = await MsmDamageCombinationQueryService.FetchAllAsync();
                _msmCommonList = await MsmCommonQueryService.FetchDamagePointsAsync();
                _msmDamageParts = await MsmDamageQueryService.FetchDamagePartsAsync();
                _msmDamageContents = await MsmDamageQueryService.FetchDamageContentsAsync();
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
                _damageCombinationGridViewDataList = new();

                foreach (var msmDamageCombination in _msmDamageCombinationList)
                {
                    var damagePoint = _msmCommonList.FindByCommonCd(msmDamageCombination.DamagePointCd);
                    var damagePart = _msmDamageParts.FindByDamagePartsContentsCd(msmDamageCombination.DamagePartsCd);
                    var damageContent = _msmDamageContents.FindByDamagePartsContentsCd(msmDamageCombination.DamageContentsCd);

                    _damageCombinationGridViewDataList.Add(new DamageCombinationDataForGridView(msmDamageCombination, damagePoint, damagePart, damageContent));
                }

                _damagePartsGridViewDataList = _msmDamageParts
                    .Select(x => new DamageDataForGridView(x))
                    .ToList();

                _damageContentsGridViewDataList = _msmDamageContents
                    .Select(x => new DamageDataForGridView(x))
                    .ToList();

                if (IsExistEditedMsmDamageCombination())
                {
                    var selectDamageList = new List<DamageCombinationDataForGridView>();

                    foreach (var editedDamage in _editedMsmDamageCombinationList)
                    {
                        var damage = _damageCombinationGridViewDataList
                            .FirstOrDefault(x =>
                                x.DamagePointCd == editedDamage.DamagePointCd
                                && x.DamagePartsCd == editedDamage.DamagePartsCd
                                && x.DamageContentsCd == editedDamage.DamageContentsCd);

                        selectDamageList.Add(damage);
                    }

                    _selectedDamageCombinationList = selectDamageList.ToHashSet();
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
                if (_isReloadProcessing) return;

                _isReloadProcessing = true;

                _editedDamageCombinationData = new();
                _editedMsmDamageCombinationList = new();
                _selectedDamageCombinationList = new();

                await LoadLatestDamageCombinationDataAsync();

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

        private async Task NavigateDamagePartsScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateDamagePartsScreen_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    var screenId = "/077Parts/";
                    NavigationManager.NavigateTo(screenId, true);
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NavigateDamagePartsScreen_OnClickAsync));
        }

        private async Task NavigateDamageContentsScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateDamageContentsScreen_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    var screenId = "/077Contents/";
                    NavigationManager.NavigateTo(screenId, true);
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NavigateDamageContentsScreen_OnClickAsync));
        }

        private async Task ShowRegisterModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowRegisterModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    CreateRegisterDisplayData();

                    _crudMode = CrudMode.Create;
                    _showsModal = true;
                    _isHideRegisterColumn = true;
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
                if (!IsSelectingDamageCombinations())
                    return;

                if (!IsSelectingOneDamageCombination())
                {
                    _errorMessageList.Clear();
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                CreateEditDisplayData();

                await Task.Run(() =>
                {
                    _crudMode = CrudMode.Update;
                    _showsModal = true;
                    _isHideRegisterColumn = false;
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
                if (!IsSelectingDamageCombinations())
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

        private void CreateRegisterDisplayData()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateRegisterDisplayData));
            try
            {
                _editedDamageCombinationData = new DamageCombinationDataForGridView();

                _damagePartsGridViewDataList = _msmDamageParts
                    .Select(x => new DamageDataForGridView(x))
                    .ToList();

                _damageContentsGridViewDataList = _msmDamageContents
                    .Select(x => new DamageDataForGridView(x))
                    .ToList();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateRegisterDisplayData));
        }

        private void CreateEditDisplayData()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateEditDisplayData));
            try
            {
                _editedDamageCombinationData = _selectedDamageCombinationList.First().Clone();

                _damagePartsGridViewDataList = _msmDamageParts
                    .Where(x => x.DamagePartsContentsCd == _editedDamageCombinationData.DamagePartsCd)
                    .Select(x => new DamageDataForGridView(x))
                    .ToList();

                _selectedDamagePartsDataList = new();
                _selectedDamagePartsDataList.Add(_damagePartsGridViewDataList.First());

                _damageContentsGridViewDataList = _msmDamageContents
                    .Select(x => new DamageDataForGridView(x))
                    .ToList();

                _selectedDamageContentsDataList = new();

                foreach (var damageContent in _damageContentsGridViewDataList)
                {
                    var selectedContent = _msmDamageCombinationList
                        .FirstOrDefault(x =>
                            x.DamagePointCd == _editedDamageCombinationData.DamagePointCd
                            && x.DamagePartsCd == _editedDamageCombinationData.DamagePartsCd
                            && x.DamageContentsCd == damageContent.DamagePartsContentsCd);

                    if (selectedContent != null)
                    {
                        damageContent.AlreadyRegistered = "登録済";
                        damageContent.UpdateDt = selectedContent.UpdateDt;

                        _selectedDamageContentsDataList.Add(damageContent);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateEditDisplayData));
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
                    _selectedDamageCombinationList = new();

                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _crudMode = CrudMode.Read;
                    _showsModal = false;
                    _selectedDamagePartsDataList.Clear();
                    _selectedDamageContentsDataList.Clear();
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
                await ValidateEditedDamageCombinationsAsync();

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
                _editedMsmDamageCombinationList = new List<MsmDamageCombination>();

                foreach (var part in _selectedDamagePartsDataList)
                {
                    foreach (var content in _selectedDamageContentsDataList)
                    {
                        var msmDamageCombination = new MsmDamageCombination();
                        msmDamageCombination.DamagePointCd = _editedDamageCombinationData.DamagePointCd;
                        msmDamageCombination.DamagePartsCd = part.DamagePartsContentsCd;
                        msmDamageCombination.DamageContentsCd = content.DamagePartsContentsCd;
                        msmDamageCombination.LastUpdatedByCd = _userName;

                        if (!string.IsNullOrWhiteSpace(content.AlreadyRegistered))
                            msmDamageCombination.UpdateDt = content.UpdateDt;
                        else
                            msmDamageCombination.UpdateDt = null;

                        _editedMsmDamageCombinationList.Add(msmDamageCombination);
                    }
                }

                if (_crudMode == CrudMode.Create)
                    await MsmDamageCombinationCommandService.SaveAsync(_editedMsmDamageCombinationList);
                else
                    await MsmDamageCombinationCommandService.UpdateAsync(_editedMsmDamageCombinationList);

                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
            }
            catch (InvalidOperationException ex)
            {
                Logger.WriteExpectedExceptionOccured(ex);
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;
                _showsAnotherUserErrorMessageModal = true;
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
                var msmDamageCombinationToDeleteList = _selectedDamageCombinationList
                    .Select(x => x.ConvertToMsmDamageCombination(_userName))
                    .ToList();

                await MsmDamageCombinationCommandService.DeleteAsync(msmDamageCombinationToDeleteList);

                _showsConfirmationModal = false;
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
            Logger.WriteMethodFinished(_userName, nameof(YesForDeleteButton_OnClickAsync));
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

                await LoadLatestDamageCombinationDataAsync();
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

        private async ValueTask ValidateEditedDamageCombinationsAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateEditedDamageCombinationsAsync));
            try
            {
                _errorMessageList.Clear();

                if (!IsSelectingDamageParts() || !IsSelectingDamageContents())
                {
                    _errorMessageList.Add("行が選択、または特定されていません。");
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateEditedDamageCombinationsAsync));
        }

        private bool IsSelectingDamageCombinations()
        {
            return _selectedDamageCombinationList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneDamageCombination()
        {
            return _selectedDamageCombinationList?.Count(x => x is not null) == 1;
        }

        private bool IsSelectingDamageParts()
        {
            return _selectedDamagePartsDataList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingDamageContents()
        {
            return _selectedDamageContentsDataList?.Any(x => x is not null) ?? false;
        }

        private bool IsExistEditedMsmDamageCombination()
        {
            return _editedMsmDamageCombinationList?.Any(x => x is not null) ?? false;
        }

        private string CurrentSelectedDamageCountLabel
            => $"選択中：{_selectedDamageCombinationList.Count}/{_damageCombinationGridViewDataList.Count}";

        private string GetSelectedRowStyle(DamageCombinationDataForGridView damageData, int rowIndex)
        {
            return _selectedDamageCombinationList.Contains(damageData) ? ListStyle.Row.Selected : "";
        }

        private string CurrentSelectedDamagePartsCountLabel
            => $"選択中：{_selectedDamagePartsDataList.Count}/{_damagePartsGridViewDataList.Count}";

        private string GetSelectedDamagePartsRowStyle(DamageDataForGridView damageData, int rowIndex)
        {
            return _selectedDamagePartsDataList.Contains(damageData) ? ListStyle.Row.Selected : "";
        }

        private string CurrentSelectedDamageContentsCountLabel
            => $"選択中：{_selectedDamageContentsDataList.Count}/{_damageContentsGridViewDataList.Count}";

        private string GetSelectedDamageContentsRowStyle(DamageDataForGridView damageData, int rowIndex)
        {
            return _selectedDamageContentsDataList.Contains(damageData) ? ListStyle.Row.Selected : "";
        }

        private async Task ShowReturnEditModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsConfirmationModal = false;
                _showsAnotherUserErrorMessageModal = false;
            }
            catch (Exception ex)
            {
                _isReloadProcessing = false;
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
                if (!IsSelectingDamageCombinations())
                    return;

                if (!IsSelectingOneDamageCombination())
                {
                    _errorMessageList.Clear();
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                await LoadLatestDamageCombinationDataAsync();
                _showsAnotherUserErrorMessageModal = false;
                _showsConfirmationModal = false;
                _editedDamageCombinationData = _selectedDamageCombinationList.First().Clone();

                await Task.Run(() =>
                {
                    _crudMode = CrudMode.Update;
                    _showsModal = true;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ReloadModalButtonForDelete_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await LoadLatestDamageCombinationDataAsync();
                _showsAnotherUserErrorMessageModal = false;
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
