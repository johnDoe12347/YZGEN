using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;

namespace MS_WEB.Pages.MS172
{
    public partial class MS172 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS172;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public ICarryOutScheduleRegisterTransactionService SaveCarryOutScheduleTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS172> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int ContainerInfoId { get; set; }
        [Parameter]
        public int BlId { get; set; }
        [Parameter]
        public int PortScheduleId { get; set; }

        private List<MstContainer> _containerListForUpdate = new();
        private List<MsmTerminal> _msmTerminalList = new();
        private List<string> _errorMessageList = new();

        private MsmTerminal _msmTerminal = new();
        private MstContainer _mstContainer = new();
        private MstContainer _mstContainerForUpdate = new();
        private User _user = new();

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private int _gateOutPlanType = 2;
        private string _operatorCd;
        private string _terminalCd;
        private string _terminalNmJpn;
        private string _userName = "";
        private string _terminalCdBackColor;
        private string _gateOutPlanDateTextColor = DefaultColor.TextColor;
        private DateTime? _gateOutPlanDate;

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
                _mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(ContainerInfoId);
                _msmTerminalList = await MsmTerminalQueryService.FetchAllTerminalsAsync();

                _terminalCdBackColor = DefaultColor.BackColor;

                if (_mstContainer != null)
                {
                    _terminalCd = _mstContainer.ReturnPlaceCd;
                    _terminalNmJpn = _mstContainer.ReturnPreplace;
                }

                _gateOutPlanDate = DateTime.Now.Date;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private async void SelectTerminal_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectTerminal_OnChange));
            try
            {
                if (e == null) return;

                _terminalCd = e.Value.ToString();
                _terminalNmJpn = _msmTerminalList.FindTerminalNmJpnByTerminalCd(_terminalCd);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectTerminal_OnChange));
        }

        private async Task ShowConfirmationDialog_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowConfirmationDialog_OnClickAsync));
            try
            {
                await ValidateAsync();

                if (_errorMessageList.Any())
                    return;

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
            Logger.WriteMethodFinished(_userName, nameof(ShowConfirmationDialog_OnClickAsync));
        }

        private async Task CloseDialog()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDialog));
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
            Logger.WriteMethodFinished(_userName, nameof(CloseDialog));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                _mstContainerForUpdate.ReturnPlaceCd = _terminalCd;
                _mstContainerForUpdate.ReturnPreplace = _terminalNmJpn;
                _mstContainerForUpdate.LastUpdatedByCd = _userName;

                await SaveCarryOutScheduleTransactionService.SaveAsync(_containerListForUpdate, _mstContainerForUpdate, PortScheduleId, _gateOutPlanDate, _userName);

                _showsSavedMessageModal = true;
                _showsConfirmationModal = false;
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
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;

                if (_errorMessageList.Any())
                {
                    _errorMessageList.Clear();
                    return;
                }

                await OnInitializedAsync();
                await CloseDialog();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateAsync));
            try
            {
                _terminalCdBackColor = DefaultColor.BackColor;
                _errorMessageList.Clear();

                if (string.IsNullOrWhiteSpace(_terminalCd))
                {
                    _errorMessageList.Add("返却先は選択されていません。");
                    _terminalCdBackColor = DefaultColor.ErrorColor;
                }

                switch (_gateOutPlanType)
                {
                    case 1:
                        var container = await MstContainerQueryService.FetchByContainerInfoIdAsync(ContainerInfoId);
                        _containerListForUpdate.Add(container);
                        break;
                    case 2:
                        var bl = await MstBlQueryService.FetchByBlIdAsync(BlId);
                        _containerListForUpdate = bl?.Containers;
                        break;
                    case 3:
                        _containerListForUpdate = await MstContainerQueryService.FetchByPortscheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
                        break;
                    default:
                        break;
                }

                if (_containerListForUpdate == null || !_containerListForUpdate.Any())
                {
                    _errorMessageList.Add("データが見つかりません。");
                }
                else
                {
                    foreach (var container in _containerListForUpdate)
                    {
                        var permission = await MstPermissionQueryService.FetchByContainersInfoIdAsync(container.ContainerInfoId);

                        if (permission != null && permission.Count > 1)
                            _errorMessageList.Add("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateAsync));
        }

        private async Task GateOutPlanDate_OnChangeAsync(ChangeEventArgs e)
        {
            _gateOutPlanDateTextColor = DefaultColor.DateEmptyTextColor;
            _gateOutPlanDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _gateOutPlanDate = Convert.ToDateTime(e.Value);
            _gateOutPlanDateTextColor = DefaultColor.TextColor;
        }
    }
}
