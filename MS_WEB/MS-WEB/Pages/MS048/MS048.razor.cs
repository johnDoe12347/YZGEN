using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS048
{
    public partial class MS048 : ComponentBase, IAppPage
    {

        public AppPageId Id => AppPageId.MS048;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService IMstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS048> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private string _userName = "";
        private string _operatorCd = "";
        private string _inputContainerNo = "";
        private string _inputBookingNo = "";
        private string _containerNoBackColor = DefaultColor.BackColor;
        private string _bookingNoBackColor = DefaultColor.BackColor;
        private string _icoltPeriodFromTextColor = DefaultColor.DateEmptyTextColor;
        private string _icoltPeriodToTextColor = DefaultColor.DateEmptyTextColor;
        private string _approvalDateTextColor = DefaultColor.DateEmptyTextColor;

        private bool _isSearchProcess = false;
        private bool _showsContainerNoLoadingIcon = false;
        private bool _showsBookingNoLoadingIcon = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsConfirmationModal = false;

        private User _user = new();
        private MstContainer _container = new();
        private MstBooking _booking = new();
        private MstPortschedule _portschedule = new();
        private MstPermission _permission = new();
        private ExportPermissionSettingForView _exportPermissionSettingForView = new();

        private List<string> _errorMessages = new();
        private List<string> _dummyList = new();

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInformationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task SetUserInformationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async Task InquireContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;
                ShwoContainerLoadingIcon();
                ClearDisplayData();

                _inputBookingNo = "";
                _containerNoBackColor = DefaultColor.BackColor;
                _bookingNoBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(_inputContainerNo))
                {
                    _containerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._containerNoInputRequired);
                    return;
                }

                await LoadDataByContainerNoAsync();

                if (_errorMessages.Any())
                    return;

                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideContainerNoLoadingIcon();
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask LoadDataByContainerNoAsync()
        {
            Logger.WriteMethodFinished(_userName);
            try
            {
                _container = await MstContainerQueryService.FetchByContainerNoAndOperatorCdAndImpOrExpAsync(_inputContainerNo, _operatorCd);

                if (_container == null)
                {
                    _errorMessages.Add("データが見つかりません。(コンテナ情報)");
                    Logger.WriteMethodFinished(_userName);
                    return;
                }

                _booking = await IMstBookingQueryService.FetchByBookingIdAndOperatorCdAsync(Convert.ToInt32(_container.BookingId), _operatorCd);

                if (_booking == null)
                {
                    _errorMessages.Add("データが見つかりません。(Booking情報)");
                    Logger.WriteMethodFinished(_userName);
                    return;
                }

                _portschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(Convert.ToInt32(_booking.PortScheduleId), _operatorCd);
                _permission = await MstPermissionQueryService.FetchByContainerInfoIdAndPortscheduleIdAsync(_container.ContainerInfoId, _portschedule.PortScheduleId);

                _exportPermissionSettingForView = new ExportPermissionSettingForView(_container, _booking, _portschedule, _permission);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task InquireBookingButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;
                ShwoBookingLoadingIcon();
                ClearDisplayData();

                _inputContainerNo = "";
                _containerNoBackColor = DefaultColor.BackColor;
                _bookingNoBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(_inputBookingNo))
                {
                    _bookingNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._bookingNoInputRequired);
                    return;
                }

                await LoadDataByBookingNoAsync();

                if (_errorMessages.Any())
                    return;

                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideBookingNoLoadingIcon();
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask LoadDataByBookingNoAsync()
        {
            Logger.WriteMethodFinished(_userName);
            try
            {
                _booking = await IMstBookingQueryService.FetchByBookingNoAndOperatorCdAsync(_inputBookingNo, _operatorCd);

                if (_booking == null)
                {
                    _errorMessages.Add("データが見つかりません。(Booking情報)");
                    Logger.WriteMethodFinished(_userName);
                    return;
                }

                _container = await MstContainerQueryService.FetchContainerByBookingIdAndOperatorCdAsync(_booking.BookingId, _operatorCd);

                if (_container == null)
                {
                    _errorMessages.Add("データが見つかりません。(コンテナ情報)");
                    Logger.WriteMethodFinished(_userName);
                    return;
                }

                _portschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(Convert.ToInt32(_booking.PortScheduleId), _operatorCd);
                _permission = await MstPermissionQueryService.FetchByContainerInfoIdAndPortscheduleIdAsync(_container.ContainerInfoId, _portschedule.PortScheduleId);

                _exportPermissionSettingForView = new ExportPermissionSettingForView(_container, _booking, _portschedule, _permission);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ClearDisplayData()
        {
            _exportPermissionSettingForView = new();
            _container = new();
            _booking = new();
            _portschedule = new();
            _permission = new();
        }

        private void ShwoContainerLoadingIcon() => _showsContainerNoLoadingIcon = true;
        private void HideContainerNoLoadingIcon() => _showsContainerNoLoadingIcon = false;
        private void ShwoBookingLoadingIcon() => _showsBookingNoLoadingIcon = true;
        private void HideBookingNoLoadingIcon() => _showsBookingNoLoadingIcon = false;

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _isSearchProcess = false;
                    _errorMessages.Clear();
                });
            }
            catch (Exception ex)
            {
                _isSearchProcess = false;
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task IcoltPeriodFrom_OnChangeAsync(ChangeEventArgs e)
        {
            _icoltPeriodFromTextColor = DefaultColor.DateEmptyTextColor;
            _exportPermissionSettingForView.IcoltPeriodFrom = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _exportPermissionSettingForView.IcoltPeriodFrom = Convert.ToDateTime(e.Value);
            _icoltPeriodFromTextColor = DefaultColor.TextColor;
        }

        private async Task IcoltPeriodTo_OnChangeAsync(ChangeEventArgs e)
        {
            _icoltPeriodToTextColor = DefaultColor.DateEmptyTextColor;
            _exportPermissionSettingForView.IcoltPeriodTo = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _exportPermissionSettingForView.IcoltPeriodTo = Convert.ToDateTime(e.Value);
            _icoltPeriodToTextColor = DefaultColor.TextColor;
        }
        private async Task ApprovalDate_OnChangeAsync(ChangeEventArgs e)
        {
            _approvalDateTextColor = DefaultColor.DateEmptyTextColor;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _approvalDateTextColor = DefaultColor.TextColor;
        }
    }
}
