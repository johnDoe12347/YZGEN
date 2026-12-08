using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.N4026
{
    public partial class N4026 : ComponentBase
    {
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IPidTransactionService PidTransactionService { get; set; } = null!;
        [Inject]
        public IMsmHolidayQueryService MsmHolidayQueryService { get; set; } = null!;
        [Inject]
        public ILogger<N4026> Logger { get; set; } = null!;

        [Parameter]
        public int PortScheduleId { get; set; } = 0;
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<string> _errorMessages = new();

        private User _user = new();
        private PidViewModel _pidViewModel = new();
        private MstPortschedule _portschedule = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _exportDateTime;
        private string _arrivalDateBackColor = DefaultColor.BackgroundColor;
        private string _edaBackColor = DefaultColor.BackColor;
        private string _arrivalDateTextColor = DefaultColor.DateEmptyTextColor;

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isDisableItem = false;

        private DateTime _systemDate = DateTime.Now;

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
                _portschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);

                if (_portschedule == null)
                    return;

                _pidViewModel = new PidViewModel(_portschedule, _operatorCd);

                if (_pidViewModel?.Idt != null)
                    _arrivalDateTextColor = DefaultColor.TextColor;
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

        private async Task ValidateAsync()
        {
            _errorMessages.Clear();
            ResetInputError();

            DateTime last14BusinessDays = await FindLast14Days(_systemDate);

            if (_pidViewModel.Idt == null || _pidViewModel.Idt < last14BusinessDays || _pidViewModel.Idt > _systemDate)
            {
                _errorMessages.Add("必須項目[入港日 ＊]が入力されていません。");
                _arrivalDateBackColor = DefaultColor.ErrorColor;
            }

            var eda = string.IsNullOrWhiteSpace(_pidViewModel.Dpe) ? 0 : Convert.ToInt32(_pidViewModel.Dpe);

            if (eda < 0 || eda > 9)
            {
                _errorMessages.Add("[船卸港＊] は1桁のみ設定してください。");
                _edaBackColor = DefaultColor.ErrorColor;
            }
        }

        private async Task<DateTime> FindLast14Days(DateTime systemDate)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var holidayList = await MsmHolidayQueryService.FetchLast14Days(_systemDate.Date);

                bool isDayCountExit = true;
                var dayCount = 0;
                var totalDayCount = 14;

                while (isDayCountExit)
                {
                    systemDate = systemDate.AddDays(-1);

                    if (!systemDate.DayOfWeek.Equals(DayOfWeek.Sunday) && !holidayList.FindHolidayDate(systemDate.Date))
                        dayCount++;

                    if (dayCount == totalDayCount)
                        isDayCountExit = false;
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
            return systemDate;
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var naccsPid = _pidViewModel.ConvertToMstNacccsPid(_operatorCd);

                await PidTransactionService.SavePidInformationAsync(naccsPid, _portschedule);

                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ResetInputError()
        {
            _arrivalDateBackColor = DefaultColor.BackgroundColor;
            _edaBackColor = DefaultColor.BackColor;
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
                    _isDisableItem = true;
                    _showsConfirmationModal = false;
                    _errorMessages.Clear();
                    _showsSavedMessageModal = false;
                    _exportDateTime = _systemDate.ToString("yyyy/MM/dd HH:mm:ss");
                    _edaBackColor = DefaultColor.DisabledColor;
                });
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
                await CancelButtonCallBack.InvokeAsync();
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void CloseConfirmationModalButton_OnClick()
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

        private async Task ArrivalDate_OnChangeAsync(ChangeEventArgs e)
        {
            _arrivalDateTextColor = DefaultColor.DateEmptyTextColor;
            _pidViewModel.Idt = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _pidViewModel.Idt = Convert.ToDateTime(e.Value);
            _arrivalDateTextColor = DefaultColor.TextColor;
        }
    }
}
