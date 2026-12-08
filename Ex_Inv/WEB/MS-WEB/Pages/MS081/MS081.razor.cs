using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS081
{
    public partial class MS081 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS081;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalCommandService MsmTerminalCommandService { get; set; } = null!;
        [Inject]
        public IMsmPortQueryService MsmPortQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS081> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;

        private List<TerminalListItem> _terminalListItems = new();
        private HashSet<TerminalListItem> _selectedTerminalListItems = new();
        private TerminalListItem _editingTerminalListItem = new();

        private IEnumerable<MsmCommon> _ownershipFlgs = null!;
        private IEnumerable<MsmCommon> _bondedAreaKinds = null!;
        private List<MsmOperator> _msmOperators = new();
        private List<MsmPort> _msmPorts = new();
        private User _user = new();

        private List<string> _confirmationMessages = new();
        private string _completionMessage = string.Empty;
        private List<string> _errorMessages = new();
        private bool _showsEditModal = false;
        private bool _showsConfirmationMessageModal = false;
        private bool _showsCompletionMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _isUpdating = false;
        private bool _isDeleting = false;
        private bool _isReloadProcessing = false;
        private CrudMode _crudMode = CrudMode.Read;
        private const int MAXINT_TERMINAL_CD = 5;
        private const int MAXINT_TERMINAL_NM_JPN = 50;
        private const int MAXINT_BONDED_AREA_CD = 5;
        private const string PLACEHOLDER_COMBO = "選択してください";
        private string _terminalCdBackColor;
        private string _terminalNmJpnBackColor;
        private string _bondedAreaCdBackColor;
        private string _ownershipFlgBackColor;
        private string _bondedAreaKindBackColor;
        private string _operatorBackColor;
        private string _portBackColor;
        private string _userName = "";

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await FetchListDataAsync();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await AuthenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
        }

        #region event
        internal async Task BtnReload_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnReload_OnClickAsync));
            try
            {
                if (_isReloadProcessing) return;

                _isReloadProcessing = true;

                await FetchListDataAsync();

                _selectedTerminalListItems = new();
                _editingTerminalListItem = new();
                if (_errorMessages.Any())
                    return;

                _isReloadProcessing = false;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnReload_OnClickAsync));
        }
        internal void BtnRegist_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnRegist_OnClick));
            try
            {
                ResetInputErrors();

                _editingTerminalListItem = new()
                {
                    TerminalCd = "",
                    TerminalNmJpn = "",
                    BondedAreaCd = "",
                };

                _crudMode = CrudMode.Create;
                _showsEditModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnRegist_OnClick));
        }
        internal void BtnEdit_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnEdit_OnClick));
            try
            {
                if (NotSelectedAtMsmTerminalList(out string errorMessage1))
                {
                    _errorMessages.Add(errorMessage1);
                }
                else if (IsSelectedMultipleMsmTerminalList(out string errorMessage2))
                {
                    _errorMessages.Add(errorMessage2);
                }

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                }
                else
                {
                    _editingTerminalListItem = new(_selectedTerminalListItems.Single());
                    if (!_editingTerminalListItem.TrySetOwnershipFlgDataFrom(_ownershipFlgs))
                        _editingTerminalListItem.OwnershipFlgData = new();
                    if (!_editingTerminalListItem.TrySetBondedAreaKindDataFrom(_bondedAreaKinds))
                        _editingTerminalListItem.BondedAreaKindData = new();

                    ResetInputErrors();
                    _crudMode = CrudMode.Update;
                    _showsEditModal = true;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnEdit_OnClick));
        }
        internal void BtnRemove_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnRemove_OnClick));
            try
            {
                if (NotSelectedAtMsmTerminalList(out string errorMessage1))
                {
                    _errorMessages.Add(errorMessage1);
                    _showsErrorMessageModal = true;
                }
                else
                {
                    _crudMode = CrudMode.Delete;
                    _confirmationMessages.Clear();
                    _confirmationMessages.Add("選択した行を削除します。");
                    _confirmationMessages.Add("よろしいですか？");
                    _showsConfirmationMessageModal = true;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnRemove_OnClick));
        }
        internal void BtnCloseEditModal_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnCloseEditModal_OnClick));
            try
            {
                _crudMode = CrudMode.Read;
                _showsEditModal = false;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnCloseEditModal_OnClick));
        }
        internal void OwnershipFlgSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(OwnershipFlgSelectBox_OnChange));
            try
            {
                if (!int.TryParse(e?.Value?.ToString(), out var value)) return;
                _editingTerminalListItem.OwnershipFlg = value;
                if (!_editingTerminalListItem.TrySetOwnershipFlgDataFrom(_ownershipFlgs))
                    _editingTerminalListItem.OwnershipFlgData = new();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OwnershipFlgSelectBox_OnChange));
        }
        internal void TerminalTypeSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(TerminalTypeSelectBox_OnChange));
            try
            {
                if (!int.TryParse(e?.Value?.ToString(), out var value)) return;
                _editingTerminalListItem.TerminalType = value;
                if (!_editingTerminalListItem.TrySetBondedAreaKindDataFrom(_bondedAreaKinds))
                    _editingTerminalListItem.BondedAreaKindData = new();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(TerminalTypeSelectBox_OnChange));
        }
        internal async Task BtnSave_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnSave_OnClick));
            try
            {
                _errorMessages.Clear();
                ResetInputErrors();

                if (_editingTerminalListItem.TerminalCd == null ||
                    !ValidateAlphaNumeric(_editingTerminalListItem.TerminalCd, MAXINT_TERMINAL_CD, required: true))
                {
                    _errorMessages.Add(ErrorMessageOfAlphaNumeric("拠点コード", MAXINT_TERMINAL_CD));
                    _terminalCdBackColor = DefaultColor.ErrorColor;
                }
                else if (_crudMode == CrudMode.Create)
                {
                    if (await MsmTerminalQueryService.HasSameTerminalCdAlreadyExist(_editingTerminalListItem.TerminalCd))
                    {
                        _errorMessages.Add("既に存在するため、保存できません。");
                        _terminalCdBackColor = DefaultColor.ErrorColor;
                    }
                }

                if (!_ownershipFlgs.Contains(_editingTerminalListItem.OwnershipFlgData))
                {
                    _errorMessages.Add(ErrorMessageOfSelectBox("所有フラグ"));
                    _ownershipFlgBackColor = DefaultColor.ErrorColor;
                }

                if (_editingTerminalListItem.TerminalNmJpn == null ||
                    !ValidateString(_editingTerminalListItem.TerminalNmJpn, MAXINT_TERMINAL_NM_JPN, required: true))
                {
                    _errorMessages.Add(ErrorMessageOfString("拠点名（日）", MAXINT_TERMINAL_NM_JPN));
                    _terminalNmJpnBackColor = DefaultColor.ErrorColor;
                }

                if (!_bondedAreaKinds.Contains(_editingTerminalListItem.BondedAreaKindData))
                {
                    _errorMessages.Add(ErrorMessageOfSelectBox("拠点タイプ"));
                    _bondedAreaKindBackColor = DefaultColor.ErrorColor;
                }

                if (!_msmOperators.Any(o => o.OperatorCd == _editingTerminalListItem.OperatorCd))
                {
                    _errorMessages.Add(ErrorMessageOfSelectBox("港運業者コード"));
                    _operatorBackColor = DefaultColor.ErrorColor;
                }

                if (_editingTerminalListItem.BondedAreaCd == null ||
                    !ValidateAlphaNumeric(_editingTerminalListItem.BondedAreaCd, MAXINT_BONDED_AREA_CD, required: false))
                {
                    _errorMessages.Add(ErrorMessageOfAlphaNumeric("保税地域コード", MAXINT_BONDED_AREA_CD));
                    _bondedAreaCdBackColor = DefaultColor.ErrorColor;
                }

                if (!string.IsNullOrWhiteSpace(_editingTerminalListItem.PortCode) &&
                    !_msmPorts.Any(o => o.PortCd == _editingTerminalListItem.PortCode))
                {
                    _errorMessages.Add(ErrorMessageOfSelectBox("港コード"));
                    _portBackColor = DefaultColor.ErrorColor;
                }

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                }
                else
                {
                    _confirmationMessages.Clear();
                    _confirmationMessages.Add("入力した内容で保存しますか？");
                    _showsConfirmationMessageModal = true;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnSave_OnClick));
        }
        internal async Task BtnCloseMessageModal_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnCloseMessageModal_OnClickAsync));
            try
            {
                if (_showsCompletionMessageModal)
                {
                    await FetchListDataAsync();
                    _showsEditModal = false;
                    _crudMode = CrudMode.Read;
                }
                await Task.Run(() =>
                {
                    _showsConfirmationMessageModal = false;
                    _showsCompletionMessageModal = false;
                    _showsErrorMessageModal = false;
                    _isDeleting = false;
                    _isReloadProcessing = false;
                    _errorMessages.Clear();
                });
            }
            catch (Exception ex)
            {
                _isReloadProcessing = false;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnCloseMessageModal_OnClickAsync));
        }
        internal async Task BtnYes_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnYes_OnClickAsync));
            try
            {
                if (_crudMode == CrudMode.Delete)
                {
                    await DeleteMsmTerminalsAsync();
                    _completionMessage = $"{_selectedTerminalListItems.Count}件、削除しました。";
                    _selectedTerminalListItems.Clear();
                }
                else
                {
                    await SaveMsmTerminalAsync();

                    _completionMessage = "保存しました。";
                    _selectedTerminalListItems.Clear();
                    _selectedTerminalListItems.Add(_editingTerminalListItem);
                }
                _showsConfirmationMessageModal = false;
                _showsCompletionMessageModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnYes_OnClickAsync));
        }
        #endregion
        #region private method
        private async ValueTask FetchListDataAsync()
        {
            var msmTerminals = await MsmTerminalQueryService.FetchAllAsync();
            msmTerminals.Sort((x1, x2) => x1.TerminalCd.CompareTo(x2.TerminalCd));
            _ownershipFlgs = (await MsmCommonQueryService.FetchOwnershipFlgsAsync())
                .Where(o => int.TryParse(o.CommonCd, out int _));
            _bondedAreaKinds = (await MsmCommonQueryService.FetchBondedAreaKindsAsync())
                .Where(b => int.TryParse(b.CommonCd, out int _));
            _msmOperators = await MsmOperatorQueryService.FetchAllAsync();
            _msmPorts = await MsmPortQueryService.FetchByPortOfCallFlgAsync();

            _terminalListItems.Clear();
            var selectedTerminalCds = _selectedTerminalListItems.Select(t => t.TerminalCd)
                .ToList();// 遅延評価を回避する
            _selectedTerminalListItems.Clear();
            foreach (var msmTerminal in msmTerminals)
            {
                var item = new TerminalListItem(msmTerminal);
                if (!item.TrySetOwnershipFlgDataFrom(_ownershipFlgs))
                    item.OwnershipFlgData = new();
                if (!item.TrySetBondedAreaKindDataFrom(_bondedAreaKinds))
                    item.BondedAreaKindData = new();

                _terminalListItems.Add(item);

                if (selectedTerminalCds.Any(cd => cd == msmTerminal.TerminalCd))
                    _selectedTerminalListItems.Add(item);
            }
            await InvokeAsync(StateHasChanged);
        }
        private bool NotSelectedAtMsmTerminalList()
        {
            return !_selectedTerminalListItems.Any();
        }
        private bool NotSelectedAtMsmTerminalList(out string errorMessage)
        {
            var ret = NotSelectedAtMsmTerminalList();
            errorMessage = ret ? "行が選択されていません。" : string.Empty;
            return ret;
        }
        private bool IsSelectedMultipleMsmTerminalList()
        {
            return _selectedTerminalListItems.Count > 1;
        }
        private bool IsSelectedMultipleMsmTerminalList(out string errorMessage)
        {
            var ret = IsSelectedMultipleMsmTerminalList();
            errorMessage = ret ? "複数行を同時に編集することはできません。" : string.Empty;
            return ret;
        }
        private static int? IntParseOrNull(string? value)
            => int.TryParse(value, out int result) ? result : null;
        private static bool ValidateAlphaNumeric(string target, int maxLength, bool required = false)
        {
            if (!ValidateString(target, maxLength, required)) return false;
            // HACK target.Length == 0 の時 target.IsAlphanumeric() が false になるので別処理
            if (target.Length == 0 && !required) return true;
            return target.IsAlphanumeric();
        }
        private static bool ValidateString(string target, int maxLength, bool required = false)
            => (required ? 1 : 0) <= target.Length && target.Length <= maxLength;
        private static string ErrorMessageOfSelectBox(string itemName)
            => $"「{itemName}」が選択されていません。";
        private static string ErrorMessageOfAlphaNumeric(string itemName, int maxLength)
            => $"「{itemName}」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可){maxLength}文字以下で入力してください。";
        private static string ErrorMessageOfString(string itemName, int maxLength)
            => $"「{itemName}」は{maxLength}文字以下で入力してください。";
        #endregion

        private void ResetInputErrors()
        {
            _terminalCdBackColor = DefaultColor.BackColor;
            _terminalNmJpnBackColor = DefaultColor.BackColor;
            _bondedAreaCdBackColor = DefaultColor.BackColor;
            _ownershipFlgBackColor = DefaultColor.BackColor;
            _bondedAreaKindBackColor = DefaultColor.BackColor;
            _operatorBackColor = DefaultColor.BackColor;
            _portBackColor = DefaultColor.BackColor;
        }

        private async ValueTask SaveMsmTerminalAsync()
        {
            _editingTerminalListItem.LastUpdatedByCd = _userName;
            await MsmTerminalCommandService.SaveAsync(_editingTerminalListItem);
        }

        private async ValueTask DeleteMsmTerminalsAsync()
        {
            foreach (var terminal in _selectedTerminalListItems)
                terminal.LastUpdatedByCd = _userName;

            await MsmTerminalCommandService.DeleteAsync(_selectedTerminalListItems);
        }

        private string GetSelectedTerminalRowStyle(TerminalListItem terminalData, int rowIndex)
        {
            return _selectedTerminalListItems.Contains(terminalData) ? ListStyle.Row.Selected : "";
        }

        private string CurrentSelectedTerminalCountLabel
            => $"選択中：{_selectedTerminalListItems.Count}/{_terminalListItems.Count}";
    }
}
