using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using Microsoft.AspNetCore.Components.Web;
using MS_WEB.Shared;
using MS_WEB.Shared.Exceptions;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace MS_WEB.Pages.GT03
{
    public partial class GT03 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.GT03;
        public FunctionCode FunctionCode => FunctionCode.Gate;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IToscsvYardmapQueryService ToscsvYardmapQueryService { get; set; } = null!;
        [Inject]
        public IMstInspectionQueryService MstInspectionQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public ICtstWorkResultQueryService CtstWorkResultQueryService { get; set; } = null!;
        [Inject]
        public ILogger<GT03> Logger { get; set; } = null!;
        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;
        [Inject]
        ProtectedSessionStorage sessionStorage { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<ContainerDataListItems> _containerDataList = new();
        private HashSet<ContainerDataListItems> _selectedBlContainerList = new();
        private List<string> _errorMessages = new();

        private User _user = new();
        private MstContainer _container = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _vesselName = "";
        private string _inputContainerNo = "";
        private string _inputContainerNoBackColor = DefaultColor.BackColor;
        private string _inputPlacardNoBackColor = DefaultColor.BackColor;
        private string _inputGrossWeightBackColor = DefaultColor.BackColor;
        private string _inputPrinterBackColor = DefaultColor.BackColor;
        private string _inputYardLocationBackColor = DefaultColor.BackColor;
        private string _etaTextColor = DefaultColor.DateEmptyTextColor;
        private string _etdTextColor = DefaultColor.DateEmptyTextColor;
        private string _cyOpenTextColor = DefaultColor.DateEmptyTextColor;
        private string _periodStartTextColor = DefaultColor.DateEmptyTextColor;
        private string _periodEndTextColor = DefaultColor.DateEmptyTextColor;
        private string _deadLineTextColor = DefaultColor.DateEmptyTextColor;
        private string _blNoTextColor = DefaultColor.DateEmptyTextColor;
        private string _bookingNoTextColor = DefaultColor.DateEmptyTextColor;
        private string _containerNoBackgroundColor = "";

        private bool _showsErrorMessageModal = false;
        private bool _showsCancelMessageModal = false;
        private bool _isDisabledItem = true;
        private bool _isNotError = false;
        private bool _isDisabledOkBtn = true;
        private bool _isBookingContainerRegisterSuccess = false;
        private bool _showsReprintModal = false;
        private bool _showsConfirmMessageModal = false;
        private bool _showsContainerCheckDigitErrorModal = false;
        private bool _isEirNewRecordAdd = true;

        private int _gateInOutDiv = 1;

        private ElementReference _focusNoContinueButton;
        private ElementReference _focusContainerNo;
        private ElementReference _focusErrorModalOkButton;
        private ElementReference _focusContainerOkbtn;
        private ElementReference _focusOkButton;
        private ElementReference _focusExportButton;
        private ElementReference _focusImportButton;
        private ElementReference _focusEmptyContainerButton;
        private ElementReference _focusConfirmCancelButton;

        private List<ElementReference> _focusConfirmMessageButtonGroup = new();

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
                _errorMessages.Add("予期せぬ障害が発生しました。");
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

                _errorMessages.Clear();

                _isNotError = false;
                _inputContainerNoBackColor = DefaultColor.BackColor;
                _inputYardLocationBackColor = DefaultColor.BackColor;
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

                    await FocusOkButtonForErrorModalAsync();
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

                var containerLocation = await ToscsvYardmapQueryService.FindByContainerNo(_inputContainerNo);

                if (containerLocation is not null)
                {
                    _errorMessages.Add($"入力されたコンテナ[{_inputContainerNo}]は在庫しています。");
                    _showsErrorMessageModal = true;
                    await FocusOkButtonForErrorModalAsync();
                    return;
                }

                var navigationPath = await ExportNavigationAsync();

                if (string.IsNullOrWhiteSpace(navigationPath))
                    throw new DataNotFoundException();

                NavigationManager.NavigateTo(navigationPath);
            }
            catch (DataNotFoundException)
            {
                _showsConfirmMessageModal = true;
                await FocusImportExportBtnAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask<string> ExportNavigationAsync()
        {
            var navigationPath = "";

            var bookingContainer = await MstContainerQueryService.FetchExportContainerByContainerNoAndOperatorCdAsync(_inputContainerNo, _operatorCd);
            if (bookingContainer is null) return navigationPath;

            // Gate in history を確認
            var gateInHistory = await MstPermissionQueryService.FetchExportPermissionAsync(bookingContainer);
            if (gateInHistory is null || gateInHistory.GateInReceptDate is not null) return navigationPath;

            var mstPortschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(Convert.ToInt32(bookingContainer.PortScheduleId));
            var ctstWorkResult = await CtstWorkResultQueryService.FetchExportContainerByContainerNoVesselCdAndExpVoyageNoAsync(_inputContainerNo, mstPortschedule.VesselCd, mstPortschedule.ExpVoyageNo);

            bool shipNotCompleted = mstPortschedule != null && mstPortschedule.FinishedFlg.GetValueOrDefault() != 1 && mstPortschedule.WorkFinishDate is null;
            bool lastOperationIsNotLD = ctstWorkResult == null || ctstWorkResult.OperationkindCd != "LD";

            if (shipNotCompleted && lastOperationIsNotLD)
                navigationPath = $"/GT005/{gateInHistory?.ContainerInfoId}";

            return navigationPath;
        }

        private void ClearDisplayData()
        {
            _errorMessages.Clear();
        }

        private async void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                _showsErrorMessageModal = false;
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

                await LoadContainerDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesContinueButton_OnClickAsync));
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

        private string CurrentSelectedContainerCountLabel
           => $"{_selectedBlContainerList.Count}/{_containerDataList.Count}";

        private async Task FocusOkButtonForErrorModalAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusErrorModalOkButton.FocusAsync();
        }

        private async Task FocusContainerNoAsync()
        {
            _showsConfirmMessageModal = false;

            await Task.Delay(500);
            StateHasChanged();
            await _focusContainerNo.FocusAsync();
        }

        private async Task FocusNoContinueBtnAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusNoContinueButton.FocusAsync();
        }

        private async Task FocusImportExportBtnAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            _focusConfirmMessageButtonGroup = new() { _focusExportButton, _focusImportButton, _focusEmptyContainerButton, _focusConfirmCancelButton };
            await _focusExportButton.FocusAsync();
        }

        private async Task ExportButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsConfirmMessageModal = false;

                await sessionStorage.SetAsync("InputContainerNo", _inputContainerNo.ToUpper());
                NavigationManager.NavigateTo($"/GT005");
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task EmptyContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsConfirmMessageModal = false;

                await sessionStorage.SetAsync("InputContainerNo", _inputContainerNo.ToUpper());
                NavigationManager.NavigateTo($"/GT007");
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async void CloseConfirmMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await FocusContainerNoAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task EirRePrintBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsReprintModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseReprintModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsReprintModal = false;
                await FocusContainerNoAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ImportButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsConfirmMessageModal = false;

                if (_container is null)
                {
                    _errorMessages.Add("マスター登録されていない輸入コンテナは受付できません。");
                    _showsErrorMessageModal = true;
                    await FocusOkButtonForErrorModalAsync();
                }
                else
                {
                    NavigationManager.NavigateTo($"/GT006/{_container?.ContainerInfoId}");
                }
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
    }
}
