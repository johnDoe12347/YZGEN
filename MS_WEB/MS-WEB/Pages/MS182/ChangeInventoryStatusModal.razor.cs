using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS182
{
    public partial class ChangeInventoryStatusModal
    {
        [Inject]
        public IMstContainerCommandService MstContainerCommandService { get; set; } = null!;
        [Inject]
        public IWorkManagementTransactionService WorkManagementTransactionService { get; set; } = null!;
        [Inject]
        public IMsmTerminalsQueryService MsmTerminalsQueryService { get; set; } = null!;
        [Inject]
        public ILogger<ChangeInventoryStatusModal> Logger { get; set; } = null!;

        [Parameter]
        public User User { get; set; } = new();
        private List<string> _errorMessageList = new();


        private bool _isDisplayed = false;
        [Parameter]
        public bool IsDisplayed
        {
            get => _isDisplayed;
            set
            {
                if (_isDisplayed == value) return;
                _isDisplayed = value;
                if (_isDisplayed)
                {
                    ChangeInventoryStatusModal_Shown();
                }
                IsDisplayedChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> IsDisplayedChanged { get; set; }
        [Parameter]
        public List<StatusChangeContainer> StatusChangeContainerList { get; set; } = new();
        [Parameter]
        public EventCallback OnSave { get; set; }

        private bool _showsConfirmationModal = false;

        private List<InventoryStatus> _inventoryStatusList = InventoryStatus.Items();
        private List<MsmTerminal> _msmTerminals = new();

        private string _selectedInventoryStatusCode = string.Empty;
        private string _selectedInYard = string.Empty;
        private string _selectedPreviousTerminalCd = string.Empty;
        private string _selectedNextTerminalCd = string.Empty;
        private string _inputWorkEndDateTextColor = DefaultColor.DateEmptyTextColor;

        private DateTime? _inputWorkEndDate = null;

        private int _selectKind = 0;
        private int _selectFE = 0;
        private int _selectInOut = 0;

        private bool _isCreateWorkResult = true;
        private bool _isOndock = true;
        private bool IsOndock
        {
            get => _isOndock;
            set
            {
                _isOndock = value;
                DisplayInventoryStatusList();
            }
        }
        private bool _isOffdock = true;
        private bool IsOffdock
        {
            get => _isOffdock;
            set
            {
                _isOffdock = value;
                DisplayInventoryStatusList();
            }
        }
        private bool _isInnerShip = true;
        private bool IsInnerShip
        {
            get => _isInnerShip;
            set
            {
                _isInnerShip = value;
                DisplayInventoryStatusList();
            }
        }
        private bool _isOutOfManage = true;
        private bool IsOutOfManage
        {
            get => _isOutOfManage;
            set
            {
                _isOutOfManage = value;
                DisplayInventoryStatusList();
            }
        }

        private bool _isDisabledInYard = false;
        private bool _isDisabledInPreviousTerminalCd = false;
        private bool _isDisabledNextTerminalCd = false;

        #region event
        protected override async Task OnInitializedAsync()
        {
            try
            {
                //await InitializeAsync();
                _msmTerminals = await MsmTerminalsQueryService.FetchAllAsync();
                DisplayInventoryStatusList();
            }
            catch (Exception ex)
            {
            }
        }

        private void ChangeInventoryStatusModal_Shown()
        {
            _selectedInventoryStatusCode = string.Empty;
            _isCreateWorkResult = true;
            _selectedInYard = FindInYard();
            _selectedPreviousTerminalCd = string.Empty;
            _selectedNextTerminalCd = string.Empty;
            _inputWorkEndDate = null;
            _selectKind = 0;
            _selectFE = 0;
            _selectInOut = 0;
            _isOndock = true;
            _isOffdock = true;
            _isInnerShip = true;
            _isOutOfManage = true;

            DisplayInventoryStatusList();
        }

        private void DisplayInventoryStatusList()
        {
            var lst= InventoryStatus.Items();

            //次のステータスとしてふさわしくないものは使用禁止
            foreach (var container in StatusChangeContainerList)
            {
                if (!string.IsNullOrEmpty (container.MstContainer?.InventoryStatus))
                {
                    var nextStatusList = InventoryStatus.NextStatusList(container.MstContainer.InventoryStatus);
                    lst.RemoveAll(x => !nextStatusList.Contains(x));
                }
            }

            switch (_selectKind)
            {
                case 1:
                    lst.RemoveAll(x => !InventoryStatus.IsImport(x.Code));
                    break;
                case 2:
                    lst.RemoveAll(x => !InventoryStatus.IsExport(x.Code));
                    break;
                case 3:
                    lst.RemoveAll(x => !InventoryStatus.IsVanpool(x.Code));
                    break;
                default:
                    break;
            }
            switch (_selectFE)
            {
                case 1:
                    lst.RemoveAll(x => !InventoryStatus.IsFull(x.Code));
                    break;
                case 2:
                    lst.RemoveAll(x => !InventoryStatus.IsEmptyWork(x.Code));
                    break;
                default:
                    break;
            }
            switch (_selectInOut)
            {
                case 1:
                    lst.RemoveAll(x => !InventoryStatus.IsInYard(x.Code));
                    break;
                case 2:
                    lst.RemoveAll(x => !InventoryStatus.IsOutYard(x.Code));
                    break;
                default:
                    break;
            }

            if (!IsOndock)
            {
                lst.RemoveAll(x => InventoryStatus.IsOndock(x.Code));
            }
            if (!IsOffdock)
            {
                lst.RemoveAll(x => InventoryStatus.IsOffdock(x.Code));
            }
            if (!IsInnerShip)
            {
                lst.RemoveAll(x => InventoryStatus.IsInnerShip(x.Code));
            }
            if (!IsOutOfManage)
            {
                lst.RemoveAll(x => InventoryStatus.IsOutOfManage(x));
            }

            _inventoryStatusList = lst;
            if (!_inventoryStatusList.Any(x => x.Code == _selectedInventoryStatusCode))
            {
                _selectedInventoryStatusCode = _inventoryStatusList.FirstOrDefault()?.Code ?? string.Empty;
                SetEnableWorkResultInputArea();
            }                
        }

        private async ValueTask SelectKind_OnChangeAsync(int kind)
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                _selectKind = kind;
                DisplayInventoryStatusList();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
                OpenErrorModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }
        private async ValueTask SelectFE_OnChangeAsync(int fe)
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                _selectFE = fe;
                DisplayInventoryStatusList();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
                OpenErrorModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }
        private async ValueTask SelectInOut_OnChangeAsync(int inOut)
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                _selectInOut = inOut;
                DisplayInventoryStatusList();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
                OpenErrorModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private void SetEnableWorkResultInputArea()
        {
            _isDisabledInYard = true;
            _isDisabledInPreviousTerminalCd = true;
            _isDisabledNextTerminalCd = true;
            if (InventoryStatus.IsGateInWork(_selectedInventoryStatusCode))
            {
                _isDisabledInYard = false;
                _isDisabledInPreviousTerminalCd = false;
            }
            else if (InventoryStatus.IsGateOutWork(_selectedInventoryStatusCode))
            {
                _isDisabledNextTerminalCd = false;
            }
        }

        public async Task InventoryStatusCode_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(User.Name, nameof(InventoryStatusCode_OnChange));

            try
            {
                if (e == null) return;

                //@bind = "@_selectedInventoryStatusCode"
                if (e?.Value?.ToString() is not string value) return;
                _selectedInventoryStatusCode= e.Value.ToString();

                SetEnableWorkResultInputArea();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
                OpenErrorModal(ex);
            }

            Logger.WriteMethodFinished(User.Name, nameof(InventoryStatusCode_OnChange));
        }

        private async ValueTask SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                await ValidateAsync();

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
                OpenErrorModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private async ValueTask ValidateAsync()
        {
            if (!InventoryStatus.TryParse(_selectedInventoryStatusCode, out var inventoryStatus))
                throw new Exception("インベントリーステータスを選択してください。");

            if (_isCreateWorkResult)
            {
                if (_inputWorkEndDate==null)
                    throw new Exception("作業日時を入力してください。");
            }
        }

        private void CancelButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                Close();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
                OpenErrorModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private async ValueTask YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                await SaveAsync();
                _showsConfirmationModal = false;

                if (OnSave.HasDelegate)
                    await OnSave.InvokeAsync();

                Close();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
                OpenErrorModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
                OpenErrorModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseErrorModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);
            try
            {
                CloseErrorModal();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
                OpenErrorModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }
        #endregion

        private void Close()
        {
            IsDisplayed = false;
        }

        private async ValueTask SaveAsync()
        {
            if (!InventoryStatus.TryParse(_selectedInventoryStatusCode, out var inventoryStatus))
                throw new Exception("インベントリーステータスを選択してください。");

            await MstContainerCommandService.SaveInventoryStatusAsync(StatusChangeContainerList, inventoryStatus, User);
            if (_isCreateWorkResult)
            {
                await WorkManagementTransactionService.CreateWorkResultsAsync(
                    User.Name, StatusChangeContainerList, inventoryStatus.Code,
                    _selectedInYard, _selectedPreviousTerminalCd, _selectedNextTerminalCd, _inputWorkEndDate);
            }
        }

        private void OpenErrorModal(Exception ex)
        {
            _errorMessageList.Add(ex.Message);
        }

        private void CloseErrorModal()
        {
            _errorMessageList.Clear();
        }

        private bool ShowsErrorModal()
        {
            return _errorMessageList.Any();
        }

        private string FindInYard()
        {
            var inYard = string.Empty;

            //全て輸入コンテナの場合は搬入先を表示しない
            var importNo = 1;
            if (StatusChangeContainerList.All(s => s.MstContainer.ImpOrExp == importNo)) return inYard;

            var statusChangeContainer = StatusChangeContainerList.First();
            inYard = statusChangeContainer?.MstPortschedule?.YardBlockId ?? string.Empty;
            return inYard;
        }

        private async Task InputWorkEndDate_OnChangeAsync(ChangeEventArgs e)
        {
            _inputWorkEndDateTextColor = DefaultColor.DateEmptyTextColor;

            if (string.IsNullOrWhiteSpace(e.Value.ToString())) return;

            _inputWorkEndDate = Convert.ToDateTime(e.Value);
            _inputWorkEndDateTextColor = DefaultColor.TextColor;
        }
    }

}
