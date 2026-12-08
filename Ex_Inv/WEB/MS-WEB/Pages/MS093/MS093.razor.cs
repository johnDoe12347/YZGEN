using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared;
using Radzen;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;

namespace MS_WEB.Pages.MS093
{
    public partial class MS093 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS093;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorCommandService MsmOperatorCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS093> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private string _userName = "";
        private MsmOperator _msmOperator = new();
        private List<MsmOperator> _msmOperatorList = new();
        private OperatorDataForGridView _editedOperatorData = new();
        private List<OperatorDataForGridView> _operatorGridViewDataList = new();
        private HashSet<OperatorDataForGridView> _selectedOperatorList = new();
        private int _deletedOperatorCounter = new();
        private string _operatorCdBackColor = DefaultColor.BackColor;
        private string _operatorNmEngBackColor = DefaultColor.BackColor;
        private string _operatorNmJpnBackColor = DefaultColor.BackColor;
        private string _operatorRnEngBackColor = DefaultColor.BackColor;
        private bool _showsModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private List<string> _errorMessageList = new();
        private bool _isReloadProcessing = false;
        private User _user = new();
        private CrudMode _crudMode = CrudMode.Read;


        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadLatestOperatorDataAsync();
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

        private async Task LoadLatestOperatorDataAsync()
        {
            await LoadCurrentMasterDataAsync();
            CreateDisplayData();
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            _msmOperatorList = await MsmOperatorQueryService.FetchAllAsync();

        }

        private void CreateDisplayData()
        {
            var operatorDataForGridViewsList = new List<OperatorDataForGridView>();
            foreach (var msmoperator in _msmOperatorList)
            {
                var operatorDataForView = new OperatorDataForGridView(msmoperator);
                operatorDataForGridViewsList.Add(operatorDataForView);
            }
            _operatorGridViewDataList = operatorDataForGridViewsList;

            if (IsSelectingOneOperator())
            {
                var selectedOperator = _selectedOperatorList.First();
                _selectedOperatorList = _operatorGridViewDataList
                    .Where(x => x.OperatorCd == selectedOperator.OperatorCd)
                    .ToHashSet();
            }
        }

        public async Task RedisplayButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RedisplayButton_OnClickAsync));
            try
            {
                if (_isReloadProcessing) return;

                _isReloadProcessing = true;

                _editedOperatorData = new();
                await LoadLatestOperatorDataAsync();

                if (_errorMessageList.Any())
                    return;

                _isReloadProcessing = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(RedisplayButton_OnClickAsync));
        }

        private async Task ShowSaveModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowSaveModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _editedOperatorData = new OperatorDataForGridView();
                    _crudMode = CrudMode.Create;
                    _showsModal = true;
                });

            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowSaveModalButton_OnClickAsync));

        }

        private async Task ShowEditModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowEditModalButton_OnClickAsync));
            try
            {
                if (!IsSelectingOperators())
                    return;

                if (!IsSelectingOneOperator())
                {
                    _errorMessageList.Clear();
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
                    return;
                }

                _editedOperatorData = _selectedOperatorList.First().Clone();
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

        private async Task ShowDeletePopupDialogButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowDeletePopupDialogButton_OnClickAsync));
            try
            {
                if (!IsSelectingOperators())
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
            Logger.WriteMethodFinished(_userName, nameof(ShowDeletePopupDialogButton_OnClickAsync));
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
            await Task.Run(() =>
            {
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;
                _crudMode = CrudMode.Read;
                _showsModal = false;
            });
        }

        private async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));
            try
            {
                await ValidateEditedOperatorsAsync();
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
                var operatorToSave = _editedOperatorData.ConvertToMsmOperator();
                await MsmOperatorCommandService.SaveAsync(operatorToSave, _userName);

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
                _errorMessageList.Clear();
                await DeleteMsmOperatorsAsync();

                //処理件数i件削除変数
                _deletedOperatorCounter = _selectedOperatorList.Count;
                _selectedOperatorList = new();
                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
                //

                await LoadLatestOperatorDataAsync();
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

                await LoadLatestOperatorDataAsync();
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

        private async ValueTask ValidateEditedOperatorsAsync()
        {
            ResetInputItemBackColor();
            _errorMessageList.Clear();

            if (_crudMode == CrudMode.Create)
            {
                if (await MsmOperatorQueryService.HasSameOperatorAsync(_editedOperatorData.OperatorCd))
                {
                    _operatorCdBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("既に同じ港運業者が登録されています。");
                    return;
                }
            }

            if (!_editedOperatorData.OperatorCd.MatchesOperatorCdFormat())
            {
                _operatorCdBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「港運業者コード」は半角英数字(記号「!\"#%&'()*+,-./:;<=>?@」を許可)5文字以下で入力してください。");
            }

            if (!_editedOperatorData.OperatorNmEng.MatchesOperatorNmEngFormat())
            {
                _operatorNmEngBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「港運業者名（英）」は半角英数字(記号「!\"#%&'()*+,-./:;<=>?@」を許可)50文字以下で入力してください。");
            }

            if (!_editedOperatorData.OperatorNmJpn.MatchesOperatorNmJpnFormat())
            {
                _operatorNmJpnBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「港運業者名（日）」は50文字以下で入力してください。");
            }

            if (!_editedOperatorData.OperatorRnEng.MatchesOperatorRnEngFormat())
            {
                _operatorRnEngBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「港運業者略名（英）」は半角英数字(記号「!\"#%&'()*+,-./:;<=>?@」を許可)20文字以下で入力してください。");
            }
        }

        private async ValueTask DeleteMsmOperatorsAsync()
        {
            var deleteOperatorList = _selectedOperatorList
                    .Select(msmoperator => msmoperator.ConvertToMsmOperator())
                    .ToList();

            foreach (var deleteOperator in deleteOperatorList)
                deleteOperator.LastUpdatedByCd = _userName;

            await MsmOperatorCommandService.DeleteAsync(deleteOperatorList);
        }

        private bool IsSelectingOperators()
        {
            return _selectedOperatorList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneOperator()
        {
            return _selectedOperatorList?.Count(x => x is not null) == 1;
        }

        private void ResetInputItemBackColor()
        {
            _operatorCdBackColor = DefaultColor.BackColor;
            _operatorNmEngBackColor = DefaultColor.BackColor;
            _operatorNmJpnBackColor = DefaultColor.BackColor;
            _operatorRnEngBackColor = DefaultColor.BackColor;
        }

        private string CurrentSelectedOperatorDataCountLabel
            => $"選択中：{_selectedOperatorList.Count}/{_operatorGridViewDataList.Count}";

        private string GetSelectedOperatorDataRowStyle(OperatorDataForGridView operatorData, int rowIndex)
        {
            return _selectedOperatorList.Contains(operatorData) ? ListStyle.Row.Selected : "";
        }
    }
}