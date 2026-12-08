using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.N4042
{
    public partial class N4042 : ComponentBase
    {
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstInspectionQueryService MstInspectionQueryService { get; set; } = null!;
        [Inject]
        public ICyoTransactionService CyoTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<N4042> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        [Parameter]
        public int ContainerInfoId { get; set; }
        [Parameter]
        public EventCallback CloseModalButtonCallBack { get; set; }

        private List<string> _errorMessages = new();

        private User _user = new();
        private MstContainer _selectedContainer = new();
        private MstInspection _selectedInspection = new();
        private N4042DataForGridView _n4042DataForGridView = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _processingDivisionBackColor = DefaultColor.BackgroundColor;
        private string _exportDateBackColor = DefaultColor.BackgroundColor;
        private string _exportDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _exportTimeTextColor = DefaultColor.DateEmptyTextColor;
        private string _deliveryDestinationBackColor = DefaultColor.BackgroundColor;
        private string _containerNumberBackColor = DefaultColor.BackgroundColor;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isDisabled = false;
        private bool _isExportDateDisabled = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
                await CreateDisplayDataAsync();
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

        private async ValueTask CreateDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _selectedContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(ContainerInfoId);
                _selectedInspection = await MstInspectionQueryService.FetchByContainerInfoIdAsync(_selectedContainer.ContainerInfoId);

                _n4042DataForGridView = new N4042DataForGridView(_selectedContainer, _selectedInspection);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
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

                var oneStr = "1";
                var nineStr = "9";

                if (string.IsNullOrWhiteSpace(_n4042DataForGridView.Knd))
                {
                    _errorMessages.Add("必須項目[処理区分 ＊]が入力されていません。");
                    _processingDivisionBackColor = DefaultColor.ErrorColor;
                }
                else if (_n4042DataForGridView.Knd != oneStr && _n4042DataForGridView.Knd != nineStr)
                {
                    _errorMessages.Add("[処理区分 ＊]は１または９を設定してください。");
                    _processingDivisionBackColor = DefaultColor.ErrorColor;
                }

                if (_n4042DataForGridView.Knd == nineStr)
                {
                    if (_n4042DataForGridView.Dtm == null)
                    {
                        _errorMessages.Add("必須項目[搬出日時]が入力されていません。");
                        _exportDateBackColor = DefaultColor.ErrorColor;
                    }

                    if (_n4042DataForGridView.Dtm?.Date > DateTime.Now.Date)
                    {
                        _errorMessages.Add("日付項目[搬出日時]が正しくありません。");
                        _exportDateBackColor = DefaultColor.ErrorColor;
                    }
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
            _processingDivisionBackColor = DefaultColor.BackgroundColor;
            _exportDateBackColor = DefaultColor.BackgroundColor;
            _deliveryDestinationBackColor = DefaultColor.BackgroundColor;
            _containerNumberBackColor = DefaultColor.BackgroundColor;
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await CloseModalButtonCallBack.InvokeAsync();
                _showsConfirmationModal = false;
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

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var mstNaccsCyo = _n4042DataForGridView.ConvertToMstNaccsCyo(_operatorCd);

                await CyoTransactionService.SaveCyoAsync(mstNaccsCyo, _selectedContainer);

                _showsSavedMessageModal = true;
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

        private async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
                    _isDisabled = true;
                    _isExportDateDisabled = true;
                    _showsConfirmationModal = false;
                    _errorMessages.Clear();
                    _showsSavedMessageModal = false;
                    _n4042DataForGridView.SystemDateTime = DateTime.Now;
                });
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task Knd_OnBlurAsync()
        {
            _isExportDateDisabled = false;

            if (_n4042DataForGridView.Knd == "1")
                _isExportDateDisabled = true;

            await InvokeAsync(StateHasChanged);
        }

        private async Task ExportDate_OnChangeAsync(ChangeEventArgs e)
        {
            _exportDateTextColor = DefaultColor.DateEmptyTextColor;
            _n4042DataForGridView.Dtm = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4042DataForGridView.Dtm = Convert.ToDateTime(e.Value);
            _exportDateTextColor = DefaultColor.TextColor;
        }

        private async Task ExportTime_OnChangeAsync(ChangeEventArgs e)
        {
            _exportTimeTextColor = DefaultColor.DateEmptyTextColor;
            _n4042DataForGridView.Tim = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4042DataForGridView.Tim = Convert.ToDateTime(e.Value);
            _exportTimeTextColor = DefaultColor.TextColor;
        }
    }
}
