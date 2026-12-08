using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.MS043;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.N7012
{
    public partial class N7012 : ComponentBase
    {
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMhoTransactionService MhoTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<N7012> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        [Parameter]
        public InspectionDataForView InspectionDataForView { get; set; }
        [Parameter]
        public EventCallback CancelButtonCallBackForNaccs { get; set; }

        private List<string> _errorMessages = new();

        private User _user = new();
        private MhoViewModel _mhoViewModel = new();

        private string _operatorCd;
        private string _userName = "";
        private string _processingDivisionBackColor = DefaultColor.BackgroundColor;
        private string _SampleExportPermissionNumberBackColor = DefaultColor.BackgroundColor;
        private string _exportDateBackColor = DefaultColor.BackgroundColor;
        private string _exportDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _exportTimeTextColor = DefaultColor.DateEmptyTextColor;
        private string _exportDateTime = "";

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isDisabled = false;
        private bool _isDisabledBtn = false;
        private bool _isExportDateDisabled = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
                await LoadCurrentMasterDataAsync();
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
            Logger.WriteMethodStarted(_userName);
            try
            {
                _userName = await authenticationStateTask.GetUserNameAsync();
                _user = await UsersQueryService.FetchByUserName(_userName);
                _operatorCd = _user.OperatorCode.Value;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _isDisabledBtn = false;

                _mhoViewModel = new MhoViewModel(InspectionDataForView);

                if (string.IsNullOrWhiteSpace(_mhoViewModel.Knd) && string.IsNullOrWhiteSpace(_mhoViewModel.Pno) &&
                    _mhoViewModel.Dtm == null && _mhoViewModel.Tim == null)
                {
                    _isDisabledBtn = true;
                }

                if (_mhoViewModel.Dtm != null)
                    _exportDateTextColor = DefaultColor.TextColor;

                if (_mhoViewModel.Tim != null)
                    _exportTimeTextColor = DefaultColor.TextColor;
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
                var naccsMho = _mhoViewModel.ConvertToMstNaccsMho(_operatorCd);
                var inspection = _mhoViewModel.ConvertToMstInspection(_operatorCd);
                await MhoTransactionService.SaveMhoInformationAsync(naccsMho, inspection);
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsConfirmationModal = false;
                await CancelButtonCallBackForNaccs.InvokeAsync();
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
                    _isDisabledBtn = true;
                    _isExportDateDisabled = true;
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

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                ResetInputItemBackColor();


                if (string.IsNullOrWhiteSpace(_mhoViewModel.Knd))
                {
                    _errorMessages.Add("必須項目[処理区分 ＊]が入力されていません。");
                    _processingDivisionBackColor = DefaultColor.ErrorColor;
                }

                if (string.IsNullOrWhiteSpace(_mhoViewModel.Pno))
                {
                    _errorMessages.Add("必須項目[見本持出許可申請番号＊]が入力されていません。");
                    _SampleExportPermissionNumberBackColor = DefaultColor.ErrorColor;
                }

                if (_mhoViewModel.Dtm == null)
                {
                    _errorMessages.Add("必須項目[一時持出日時]が入力されていません。");
                    _exportDateBackColor = DefaultColor.ErrorColor;
                }

                if (_mhoViewModel.Dtm < _mhoViewModel.TakeOutStartDate || _mhoViewModel.Dtm > _mhoViewModel.TakeOutEndDate)
                {
                    _errorMessages.Add("入力された一時持出年月日[" + _mhoViewModel.Dtm.ToString("yyyy/MM/dd") + "]は持出期間内ではありません。");
                    _exportDateBackColor = DefaultColor.ErrorColor;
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
            _SampleExportPermissionNumberBackColor = DefaultColor.BackgroundColor;
            _exportDateBackColor = DefaultColor.BackgroundColor;
        }

        private async Task ExportDate_OnChangeAsync(ChangeEventArgs e)
        {
            _mhoViewModel.Dtm = null;
            _isDisabledBtn = false;
            _exportDateTextColor = DefaultColor.DateEmptyTextColor;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString()))
            {
                if (string.IsNullOrWhiteSpace(_mhoViewModel.Knd) && string.IsNullOrWhiteSpace(_mhoViewModel.Pno) &&
                    _mhoViewModel.Dtm == null && _mhoViewModel.Tim == null)
                {
                    _isDisabledBtn = true;
                }
            }
            else
            {
                _exportDateTextColor = DefaultColor.TextColor;
                _mhoViewModel.Dtm = Convert.ToDateTime(e.Value);
            }
        }

        private async Task ExportTime_OnChangeAsync(ChangeEventArgs e)
        {
            _mhoViewModel.Tim = null;
            _isDisabledBtn = false;
            _exportTimeTextColor = DefaultColor.DateEmptyTextColor;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString()))
            {
                if (string.IsNullOrWhiteSpace(_mhoViewModel.Knd) && string.IsNullOrWhiteSpace(_mhoViewModel.Pno) &&
                    _mhoViewModel.Dtm == null && _mhoViewModel.Tim == null)
                {
                    _isDisabledBtn = true;
                }
            }
            else
            {
                _exportTimeTextColor = DefaultColor.TextColor;
                _mhoViewModel.Tim = Convert.ToDateTime(e.Value);
            }
        }

        private async Task Knd_OnInputAsync(ChangeEventArgs e)
        {
            _mhoViewModel.Knd = null;
            _isDisabledBtn = false;

            _isDisabledBtn = false;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString()))
            {
                if (string.IsNullOrWhiteSpace(_mhoViewModel.Knd) && string.IsNullOrWhiteSpace(_mhoViewModel.Pno) &&
                    _mhoViewModel.Dtm == null && _mhoViewModel.Tim == null)
                {
                    _isDisabledBtn = true;
                }
            }
            else
            {
                _mhoViewModel.Knd = e.Value.ToString();
            }
        }

        private async Task Pno_OnInputAsync(ChangeEventArgs e)
        {
            _mhoViewModel.Pno = null;
            _isDisabledBtn = false;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString()))
            {
                if (string.IsNullOrWhiteSpace(_mhoViewModel.Knd) && string.IsNullOrWhiteSpace(_mhoViewModel.Pno) &&
                    _mhoViewModel.Dtm == null && _mhoViewModel.Tim == null)
                {
                    _isDisabledBtn = true;
                }
            }
            else
            {
                _mhoViewModel.Pno = e.Value.ToString();
            }
        }
    }
}
