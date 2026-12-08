using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using MudBlazor;

namespace MS_WEB.Pages.MS032
{
    public partial class MS032 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS032;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmDamageQueryService MsmDamageQueryService { get; set; } = null!;
        [Inject]
        public IMstDamageQueryService MstDamageQueryService { get; set; } = null!;
        [Inject]
        public IMstDamageCommandService MstDamageCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS032> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int RequestContainerInfoId { get; set; }

        private List<MsmCommon> _msmDamagePointList = new();
        private List<MsmDamage> _msmDamagePartList = new();
        private List<MsmDamage> _msmDamageContentsList = new();
        private List<MstDamage> _mstDamageList = new();
        private List<DamageDataForGridView> _editedDamageDataList = new();
        private List<DamageDataForGridView> _selectedDamageDataList = new();
        private List<string> _errorMessageList = new();

        private MstContainer _mstContainer = new();
        private MsmVessel _msmVessel = new();
        private MsmShippingLine _msmShippingLine = new();
        private DamageDataForGridView _editedDamageData = new();
        private User _user = new();

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsRemoveSelectedRecordModal = false;
        private bool _showsClearListModal = false;
        private string _userName = "";
        private string _operatorCd;
        private string _damagePointBackColor = DefaultColor.BackColor;
        private string _damagePartsCdBackColor = DefaultColor.BackColor;
        private string _damageContentsCdBackColor = DefaultColor.BackColor;
        private string _damageSplitCdBackColor = DefaultColor.BackColor;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadCurrentMasterDataAsync();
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

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                _msmDamagePointList = await MsmCommonQueryService.FetchDamagePointsAsync();
                _msmDamagePartList = await MsmDamageQueryService.FetchPartsAsync();
                _msmDamageContentsList = await MsmDamageQueryService.FetchContentsAsync();

                if (RequestContainerInfoId > 0)
                {
                    _mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(RequestContainerInfoId);
                    _msmVessel = await MsmVesselQueryService.FetchByVesselCdAsync(_mstContainer.VesselCd) ?? new MsmVessel();
                    _msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(_mstContainer.ShippingCd) ?? new MsmShippingLine();

                    //if (InventoryStatus.IsManage(_mstContainer.InventoryStatus))
                    //{
                    _mstDamageList = await MstDamageQueryService.FetchDamageContainerListByContainerInfoIdAsync(RequestContainerInfoId);

                    foreach (var mstDamage in _mstDamageList)
                    {
                        DamageDataForGridView mstDamageDataForGridView = new DamageDataForGridView(mstDamage);
                        _editedDamageDataList.Add(mstDamageDataForGridView);
                    }
                    //}
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private async ValueTask ValidateAsync(bool isCreateMode)
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateAsync));
            try
            {
                _errorMessageList.Clear();
                ResetInputErrors();

                if (_editedDamageData.DamagePointDtlCd == null)
                {
                    _errorMessageList.Add("「ダメージ場所」が選択されていません。");
                    _damagePointBackColor = DefaultColor.ErrorColor;
                }

                if (!_editedDamageData.DamageSplitCd.MatchesDamageSplitCdFormat())
                {
                    _errorMessageList.Add("「コンテナ分割コード」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)2文字以下で入力してください。");
                    _damageSplitCdBackColor = DefaultColor.ErrorColor;
                }

                if (_editedDamageData.DamagePartsCd == null)
                {
                    _errorMessageList.Add("「ダメージ部品」が選択されていません。");
                    _damagePartsCdBackColor = DefaultColor.ErrorColor;
                }

                if (_editedDamageData.DamageContentsCd == null)
                {
                    _errorMessageList.Add("「ダメージ内容」が選択されていません。");
                    _damageContentsCdBackColor = DefaultColor.ErrorColor;
                }

                bool hasSameDamageData = _editedDamageDataList
                    .Any(damage =>
                        damage.DamagePointDtlCd == _editedDamageData.DamagePointDtlCd
                        && damage.DamagePartsCd == _editedDamageData.DamagePartsCd
                        && damage.DamageContentsCd == _editedDamageData.DamageContentsCd);

                if (isCreateMode && hasSameDamageData)
                    _errorMessageList.Add("既に存在するため、登録できません。");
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
            _damagePointBackColor = DefaultColor.BackColor;
            _damagePartsCdBackColor = DefaultColor.BackColor;
            _damageContentsCdBackColor = DefaultColor.BackColor;
            _damageSplitCdBackColor = DefaultColor.BackColor;
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = true;
                });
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
                var mstDamageList = _editedDamageDataList
                    .Select(editedDamageData => editedDamageData.ConvertToMstDamage(RequestContainerInfoId, _editedDamageData.DamageCleanDiv, _editedDamageData.DamageCleanCostDiv))
                    .ToList();

                foreach (var mstDamage in mstDamageList)
                {
                    if (mstDamage.DamageId > 0 && !await MstDamageQueryService.HasSameDamageAsync(mstDamage.DamageId, mstDamage.UpdateDt))
                    {
                        _errorMessageList.Add("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
                        break;
                    }
                }

                _showsConfirmationModal = false;

                if (_errorMessageList.Any())
                    return;

                await MstDamageCommandService.SaveAsync(mstDamageList, RequestContainerInfoId, _userName);

                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private void CloseModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessageList.Clear();
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseConfirmationModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();

                    _showsRemoveSelectedRecordModal = false;
                    _showsClearListModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseConfirmationModalButton_OnClickAsync));
        }

        private async Task YesRemoveSelectedRecordButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesRemoveSelectedRecordButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    if (_selectedDamageDataList.Count > 0)
                        _editedDamageDataList.Remove(_selectedDamageDataList[0]);

                    _selectedDamageDataList = new();

                    _showsRemoveSelectedRecordModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesRemoveSelectedRecordButton_OnClickAsync));
        }

        private async Task YesClearListButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesClearListButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _editedDamageDataList.Clear();
                    _selectedDamageDataList = new();
                    _showsClearListModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesClearListButton_OnClickAsync));
        }

        private async Task CloseSaveModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseSaveModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();
                    ResetInputErrors();

                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseSaveModalButton_OnClickAsync));
        }

        private async Task AddDamage_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(AddDamage_OnClickAsync));
            try
            {
                await ValidateAsync(true);

                if (_errorMessageList.Any())
                    return;

                _editedDamageDataList.Add(_editedDamageData.Clone());
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AddDamage_OnClickAsync));
        }

        private async Task RemoveDamage_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RemoveDamage_OnClickAsync));
            try
            {
                if (!_selectedDamageDataList.Any())
                {
                    _errorMessageList.Add("「ダメージ」が選択されていません。");
                    return;
                }

                _showsRemoveSelectedRecordModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(RemoveDamage_OnClickAsync));
        }

        private async Task SaveDamage_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveDamage_OnClickAsync));
            try
            {
                if (_selectedDamageDataList.Count > 0 && _editedDamageDataList.IndexOf(_selectedDamageDataList[0]) >= 0)
                {
                    await ValidateAsync(false);

                    if (_errorMessageList.Any())
                        return;

                    int indexOfList = _editedDamageDataList.IndexOf(_selectedDamageDataList[0]);
                    int damageId = _editedDamageDataList[indexOfList].DamageId;
                    DateTime? updateDt = _editedDamageDataList[indexOfList].UpdateDt;
                    _editedDamageDataList[indexOfList] = _editedDamageData.Clone(damageId, updateDt);
                }
                else
                {
                    _errorMessageList.Add(ErrorMessage._containerSelectionRequired);
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveDamage_OnClickAsync));
        }

        private async Task ClearDamageList_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ClearDamageList_OnClickAsync));
            try
            {
                if (!_editedDamageDataList.Any())
                {
                    _errorMessageList.Add("データが存在しません。");
                    return;
                }

                _showsClearListModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ClearDamageList_OnClickAsync));
        }

        private string GetSelectedDamageBLDataRowStyle(DamageDataForGridView damageData, int rowIndex)
        {
            return _selectedDamageDataList.Contains(damageData) ? ListStyle.Row.Selected : "";
        }

        private void EditedDamageBLGridView_RowClick(DataGridRowClickEventArgs<DamageDataForGridView> item)
        {
            Logger.WriteMethodStarted(_userName, nameof(EditedDamageBLGridView_RowClick));
            try
            {
                DamageDataForGridView previousItem = _selectedDamageDataList.FirstOrDefault();

                if (item.Item != null && item.Item.Equals(previousItem))
                {
                    _selectedDamageDataList.Clear();
                }
                else
                {
                    _selectedDamageDataList.Clear();
                    _selectedDamageDataList.Add(item.Item);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(EditedDamageBLGridView_RowClick));
        }
    }
}
