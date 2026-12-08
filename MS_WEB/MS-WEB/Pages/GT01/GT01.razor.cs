using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.GT01
{
    public partial class GT01 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.GT01;
        public FunctionCode FunctionCode => FunctionCode.Gate;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<GT01> Logger { get; set; } = null!;
        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<ContainerDataListItem> _containerDataForGridViewsList = new();
        private HashSet<ContainerDataListItem> _selectedBlContainerList = new();
        private List<string> _errorMessages = new();

        private MstContainer _container = new();
        private User _user = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _inputContainerNo = "";
        private string _containerNoBackgroundColor = "";
        private string _inputContainerNoBackColor = DefaultColor.BackColor;
        private string _etaTextColor = DefaultColor.DateEmptyTextColor;
        private string _etdTextColor = DefaultColor.DateEmptyTextColor;
        private string _cyOpenTextColor = DefaultColor.DateEmptyTextColor;
        private string _periodStartTextColor = DefaultColor.DateEmptyTextColor;
        private string _periodEndTextColor = DefaultColor.DateEmptyTextColor;
        private string _deadLineTextColor = DefaultColor.DateEmptyTextColor;
        private string _blNoTextColor = "#909090";
        private string _bookingNoTextColor = "#909090";

        private bool _showsErrorMessageModal = false;
        private bool _showsCancelMessageModal = false;
        private bool _isDisabledItem = true;
        private bool _isDisabledOkBtn = true;
        private bool _isNotError = true;
        private bool _showsContainerCheckDigitErrorModal = false;

        private ElementReference _focusYesContinueButton;
        private ElementReference _focusContainerNo;
        private ElementReference _focusOkButton;
        private ElementReference _focusErrorModalOkButton;
        private ElementReference _focusSuccessModalOkButton;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInformationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await FocusContainerNoAsync();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SetUserInformationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async Task EnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                _isNotError = false;
                _errorMessages.Clear();
                _inputContainerNoBackColor = DefaultColor.BackColor;
                _inputContainerNo = _inputContainerNo.ToUpper();

                if (string.IsNullOrWhiteSpace(_inputContainerNo))
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._containerNoInputRequired);
                }
                else if (!_inputContainerNo.IsUpperCaseAndNumber())
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「コンテナ番号」は半角英数字(大文字)で入力してください。");
                }

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;

                    await FocusErrorModalOkAsync();
                    return;
                }

                if (!_inputContainerNo.MatchesCheckDigitFormat())
                    throw new ArgumentException();

                await LoadContainerDataAsync();
            }
            catch (ArgumentException ex)
            {
                _showsContainerCheckDigitErrorModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask LoadContainerDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ClearDisplayData();
                _container = await MstContainerQueryService.FetchByContainerNoAndOperatorCdAsync(_inputContainerNo, _operatorCd);

                if (_container is null) throw new DataNotFoundException();

                int containerInfoId = _container.ContainerInfoId;

                if (_container.FreightformCd == "E")
                {
                    NavigationManager.NavigateTo($"/GT003/{containerInfoId}");
                }
                else if (_container.ImpOrExp == 1 && _container.FreightformCd == "F")
                {
                    NavigationManager.NavigateTo($"/GT001/{containerInfoId}");
                }
                else if (_container.ImpOrExp == 2 && _container.FreightformCd == "F")
                {
                    NavigationManager.NavigateTo($"/GT002/{containerInfoId}");
                }
                else
                {
                    _errorMessages.Add("他社の取り扱いコンテナです。アクセスできません。");
                    _showsErrorMessageModal = true;
                    await FocusErrorModalOkAsync();
                }
            }
            catch (DataNotFoundException)
            {
                _inputContainerNo = _inputContainerNo.ToUpper();
                _inputContainerNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("他社の取り扱いコンテナです。アクセスできません。");
                _showsErrorMessageModal = true;
                await FocusErrorModalOkAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseErrorMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                _showsErrorMessageModal = false;
                _showsCancelMessageModal = false;

                await FocusContainerNoAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private string CurrentSelectedContainerCountLabel
           => $"{_selectedBlContainerList.Count}/{_containerDataForGridViewsList.Count}";

        private async Task FocusContainerNoAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusContainerNo.FocusAsync();
        }

        private async Task FocusErrorModalOkAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusErrorModalOkButton.FocusAsync();
        }

        private async Task FocusYesContinueButton()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusYesContinueButton.FocusAsync();
        }

        private async Task CloseContinueModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseContinueModalButton_OnClickAsync));
            try
            {
                _showsErrorMessageModal = false;
                _isNotError = false;

                if (_errorMessages.Any())
                    _errorMessages.Clear();

                await FocusContainerNoAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseContinueModalButton_OnClickAsync));
        }

        private async Task YesContinueButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesContinueButton_OnClickAsync));
            try
            {
                _showsErrorMessageModal = false;
                _errorMessages.Clear();
                _isNotError = false;
                await FocusContainerNoAsync();
                await LoadContainerDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesContinueButton_OnClickAsync));
        }

        private void ClearDisplayData()
        {
            _errorMessages.Clear();
        }

        private async Task CancelBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _inputContainerNo = "";
                _isDisabledItem = true;
                ClearDisplayData();
                await FocusContainerNoAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ContainerNo_OnInputAsync(ChangeEventArgs e)
        {
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _inputContainerNo = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async Task NoButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                _inputContainerNoBackColor = DefaultColor.ErrorColor;
                await FocusContainerNoAsync();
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
