using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.N4031
{
    public partial class N4031 : ComponentBase
    {
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<N4031> Logger { get; set; } = null!;
        [Inject]
        public IDcl02TransactionService Dcl02TransactionService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        [Parameter]
        public int ContainerInfoId { get; set; }

        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }

        private List<string> _errorMessages = new();

        private User _user = new();
        private N4031DataGridView _n4031DataGridView = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _exportDateTime = "";
        private string _dslistnoBackColor = DefaultColor.BackgroundColor;
        private string _kndBackColor = DefaultColor.BackgroundColor;

        private bool _isDisabled = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
                await CreateDisplayData();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask CreateDisplayData()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var permission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(ContainerInfoId);

                _n4031DataGridView = new N4031DataGridView(permission);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async Task SendButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await ValidateAsync();

                if (_errorMessages.Any())
                    return;

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                ResetInputItemBackColor();

                if (string.IsNullOrWhiteSpace(_n4031DataGridView.DsListNo))
                {
                    _dslistnoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[卸コンテナリスト提出番号＊]が入力されていません。");
                }

                if (string.IsNullOrWhiteSpace(_n4031DataGridView.Knd))
                {
                    _kndBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[起動種別＊]が入力されていません。");
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ResetInputItemBackColor()
        {
            _dslistnoBackColor = DefaultColor.BackgroundColor;
            _kndBackColor = DefaultColor.BackgroundColor;
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await CancelButtonCallBack.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
                    _exportDateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                    _isDisabled = true;
                    _showsConfirmationModal = false;
                    _errorMessages.Clear();
                    _showsSavedMessageModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var naccsDcl02 = _n4031DataGridView.ConvertToMstNaccsDcl02(_operatorCd);

                MstContainer selectedMstContainer = await MstContainerQueryService.FetchByContainerInfoIdAndOperatorCdAsync(ContainerInfoId, _operatorCd);

                await Dcl02TransactionService.SaveDcl02Async(naccsDcl02, selectedMstContainer);

                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }
    }
}
