using Microsoft.AspNetCore.Components;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared;

namespace MS_WEB.Pages.MS188
{
    public partial class MS188 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS188;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmNotificationSettingQueryService MsmNotificationSettingQueryService { get; set; } = null!;
        [Inject]
        public IMsmNotificationSettingCommandService MsmNotificationSettingCommandService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Inject]
        public ILogger<MS188> Logger { get; set; } = null!;

        private CrudMode _crudMode = CrudMode.Read;

        private string _userName = "";
        private string _terminalCdBackgroundColor = "";
        private string _notificationTypeBackgroundColor = "";
        private string _shippingCdBackgroundColor = "";
        private string _sendingAddressBackgroundColor = "";
        private string _sendingMessageBackgroundColor = "";

        private bool _showsCreateModal = false;
        private bool _showsCreateConfirmationModal = false;
        private bool _showsCreatedModal = false;
        private bool _showsUpdateModal = false;
        private bool _showsUpdateConfirmationModal = false;
        private bool _showsUpdatedModal = false;
        private bool _showsDeleteConfirmationModal = false;
        private bool _showsDeletedModal = false;
        private bool _showsErrorModal = false;

        private List<string> _errorMessages = new();
        private List<NotificationDataForGridView> _notificationGridViewList = new();
        private HashSet<NotificationDataForGridView> _selectedNotificationList = new();
        private List<NotificationDataForGridView> _deletedNotificationListForCount = new();
        private List<MsmTerminal> _msmTerminalList = new();
        private List<MsmShippingLine> _msmShippingLineList = new();

        private User _user = new();
        private NotificationDataForGridView _updatedNotification = new();
        private MsmTerminal _msmTerminal = new();
        private MsmShippingLine _msmShippingLine = new();


        private class NotificationTypeEnum
        {
            public static NotificationType EDI => new() { Code = "EDI", DisplayName = "EDI" };
            public static NotificationType IMI => new() { Code = "IMI", DisplayName = "IMI" };
            public static NotificationType CODECO => new() { Code = "CODECO", DisplayName = "CODECO" };
            public static NotificationType COARRI => new() { Code = "COARRI", DisplayName = "COARRI" };


            public static IReadOnlyList<NotificationType> AllNotificationTypes => new List<NotificationType>()
            {
                EDI,
                IMI,
                CODECO,
                COARRI
            };
        }

        private record NotificationType
        {
            public string Code { get; set; } = "";
            public string DisplayName { get; set; } = "";
        }


        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadNotification();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
            }
        }

        private async ValueTask SetUserInfomationAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SetUserInfomationAsync));
            try
            {
                _userName = await authenticationStateTask.GetUserNameAsync();
                _user = await UsersQueryService.FetchByUserName(_userName);
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(SetUserInfomationAsync));
            }
        }

        public async ValueTask LoadNotification()
        {
            _selectedNotificationList = new();
            var notificationList = await MsmNotificationSettingQueryService.FetchAllAsync();
            var notificationDataForGridViewsList = new List<NotificationDataForGridView>();
            _msmTerminalList = await MsmTerminalQueryService.FetchAllTerminalsAsync();
            _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();

            foreach (var msmNotification in notificationList)
            {
                var notificationDataForView = new NotificationDataForGridView(msmNotification);
                notificationDataForGridViewsList.Add(notificationDataForView);
            }
            _notificationGridViewList = notificationDataForGridViewsList;
        }

        public async Task NotificationLoadButton_OnclickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NotificationLoadButton_OnclickAsync));
            try
            {
                await LoadNotification();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(NotificationLoadButton_OnclickAsync));
            }
        }

        public async Task OpenCreateModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OpenCreateModalButton_OnClickAsync));
            try
            {
                ResetInputErrors();
                _updatedNotification = new();
                _showsCreateModal = true;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(OpenCreateModalButton_OnClickAsync));
            }
        }

        public async Task OpenCreateConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OpenCreateConfirmationModalButton_OnClickAsync));
            try
            {
                await ValidateNotificationAsync();
                if (_errorMessages.Any())
                {
                    _showsErrorModal = true;
                    return;
                }
                _showsCreateConfirmationModal = true;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(OpenCreateConfirmationModalButton_OnClickAsync));
            }
        }

        public async Task DoCreateButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DoCreateButton_OnClickAsync));
            try
            {
                _showsCreateConfirmationModal = false;
                var notificationToSave = _updatedNotification.ConvertToMsmNotificationSetting();
                await MsmNotificationSettingCommandService.SaveAsync(notificationToSave, _userName);
                await LoadNotification();
                _showsCreatedModal = true;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(DoCreateButton_OnClickAsync));
            }
        }

        public async Task OpenUpdateModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OpenUpdateModalButton_OnClickAsync));
            try
            {
                if (_selectedNotificationList.Count == 0)
                {
                    _errorMessages.Add("行が未選択です。編集する1行を選択してください。");
                    _showsErrorModal = true;
                    return;
                }
                else if (_selectedNotificationList.Count > 1)
                {
                    _errorMessages.Add("行が複数選択されています。編集する1行を選択してください。");
                    _showsErrorModal = true;
                    return;
                }
                ResetInputErrors();
                _updatedNotification = _selectedNotificationList.Single().Clone();
                _showsUpdateModal = true;
                _selectedNotificationList.Clear();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(OpenUpdateModalButton_OnClickAsync));
            }
        }

        public async Task OpenUpdateConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OpenUpdateConfirmationModalButton_OnClickAsync));
            try
            {
                await ValidateNotificationAsync();
                if (_errorMessages.Any())
                {
                    _showsErrorModal = true;
                    return;
                }
                _showsUpdateConfirmationModal = true;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(OpenUpdateConfirmationModalButton_OnClickAsync));
            }
        }

        public async Task DoUpdateButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DoUpdateButton_OnClickAsync));
            try
            {
                _showsUpdateConfirmationModal = false;
                var notificationToUpdate = _updatedNotification.ConvertToMsmNotificationSetting();
                await MsmNotificationSettingCommandService.SaveAsync(notificationToUpdate, _userName);

                _showsUpdatedModal = true;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(DoUpdateButton_OnClickAsync));
            }
        }

        public async Task OpenDeleteConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OpenDeleteConfirmationModalButton_OnClickAsync));
            try
            {
                if (!IsSelectingNotification())
                {
                    _showsErrorModal = true;
                    return;
                }

                _showsDeleteConfirmationModal = true;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(OpenDeleteConfirmationModalButton_OnClickAsync));
            }
        }

        public void OpenDeleteConfirmationButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(OpenDeleteConfirmationButton_OnClick));
            try
            {
                if (!IsSelectingNotification())
                {
                    _showsErrorModal = true;
                    return;
                }

                _showsDeleteConfirmationModal = true;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(OpenDeleteConfirmationButton_OnClick));
            }
        }

        public async Task DoDeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DoDeleteButton_OnClickAsync));
            try
            {
                var deleteNotificationList = _selectedNotificationList
                    .Select(msmNotificationSetting => msmNotificationSetting.ConvertToMsmNotificationSetting())
                    .ToList();

                _deletedNotificationListForCount = _selectedNotificationList.ToList();

                await MsmNotificationSettingCommandService.DeleteAsync(deleteNotificationList, _userName);

                _showsDeleteConfirmationModal = false;
                _showsDeletedModal = true;

                await LoadNotification();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(DoDeleteButton_OnClickAsync));
            }
        }


        public async Task CloseCreateModal_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseCreateModal_OnClickAsync));
            try
            {
                _showsCreateModal = false;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseCreateModal_OnClickAsync));
            }
        }

        public async Task CloseCreateConfirmationModal_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseCreateConfirmationModal_OnClickAsync));
            try
            {
                _showsCreateConfirmationModal = false;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseCreateConfirmationModal_OnClickAsync));
            }
        }

        public async Task CloseCreatedModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseCreatedModalButton_OnClickAsync));
            try
            {
                _showsCreateModal = false;
                _showsCreatedModal = false;
                ResetInputErrors();

            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseCreatedModalButton_OnClickAsync));
            }
        }

        public async Task CloseUpdateModal_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseUpdateModal_OnClickAsync));
            try
            {
                _showsUpdateModal = false;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseUpdateModal_OnClickAsync));
            }
        }

        public async Task CloseUpdateConfirmationModal_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseUpdateConfirmationModal_OnClickAsync));
            try
            {
                _showsUpdateConfirmationModal = false;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseUpdateConfirmationModal_OnClickAsync));
            }
        }

        public async Task CloseUpdatedModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseUpdatedModalButton_OnClickAsync));
            try
            {
                _showsUpdateModal = false;
                _showsUpdatedModal = false;
                await LoadNotification();

            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseUpdatedModalButton_OnClickAsync));
            }
        }

        public async Task CloseDeleteConfirmationModal_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDeleteConfirmationModal_OnClickAsync));
            try
            {
                _showsDeleteConfirmationModal = false;
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseDeleteConfirmationModal_OnClickAsync));
            }
        }

        public async Task CloseDeletedModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseDeletedModalButton_OnClickAsync));
            try
            {
                _showsDeletedModal = false;
                await LoadNotification();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            finally
            {
                Logger.WriteMethodFinished(_userName, nameof(CloseDeletedModalButton_OnClickAsync));
            }
        }

        public async Task CloseErrorModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseErrorModalButton_OnClickAsync));
            try
            {
                CloseErrorModal();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseErrorModalButton_OnClickAsync));
        }

        public void OpenErrorModal(Exception ex)
        {
            _errorMessages.Add("予期せぬ障害が発生しました。");
            _showsErrorModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        public void CloseErrorModal()
        {
            _errorMessages.Clear();
            _showsErrorModal = false;
        }

        public void TerminalCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(TerminalCdSelectBox_OnChange));
            try
            {
                if (e == null) return;

                _updatedNotification.TerminalCd = e.Value.ToString();
            }
            catch (Exception ex)
            {
                OpenErrorModal(ex);
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(TerminalCdSelectBox_OnChange));
        }




        public async ValueTask ValidateNotificationAsync()
        {
            _errorMessages.Clear();
            if (_showsCreateModal == true)
            {
                if (await MsmNotificationSettingQueryService.HasSameNotificationAsync(
                _updatedNotification.TerminalCd, _updatedNotification.NotificationType, _updatedNotification.ShippingCd, _updatedNotification.SendingAddress))
                {
                    _errorMessages.Add("既に同じ送信先が登録されています。");
                }
            }
            if (!_updatedNotification.TerminalCd.MatchesTerminalCdFormat())
            {
                _terminalCdBackgroundColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「ターミナル」を選択してください。");
            }
            if (!_updatedNotification.NotificationType.MatchesNotificationTypeFormat())
            {
                _notificationTypeBackgroundColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「ファイル種別」は10文字以下で入力してください。");
            }
            if (!_updatedNotification.ShippingCd.MatchesShippingCdFormat())
            {
                _shippingCdBackgroundColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「船社」を選択してください。");
            }
            if (!_updatedNotification.SendingAddress.MatchesSendingAddressFormat())
            {
                _sendingAddressBackgroundColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「メールアドレス」は256文字以下で入力してください。");
            }
            if (!_updatedNotification.SendingMessage.MatchesSendingMessageFormat())
            {
                _sendingMessageBackgroundColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「定型文」は256文字以下で入力してください。");
            }
        }
        private void ResetInputErrors()
        {
            _terminalCdBackgroundColor = DefaultColor.BackColor;
            _notificationTypeBackgroundColor = DefaultColor.BackColor;
            _shippingCdBackgroundColor = DefaultColor.BackColor;
            _sendingAddressBackgroundColor = DefaultColor.BackColor;
            _sendingMessageBackgroundColor = DefaultColor.BackColor;
        }

        private bool IsSelectingNotification()
        {
            if (_selectedNotificationList.Count == 0)
            {
                _errorMessages.Add("行を選択してください。");
                return false;
            }
            return true;
        }

        private bool IsDisableNotifications()
        {
            return _selectedNotificationList?.Any(x => x is not null) ?? false;
        }

        private string GetSelectedNotificationDataForGridViewRowStyle(NotificationDataForGridView notificationDataForGridView, int rowIndex)
        {
            return _selectedNotificationList.Contains(notificationDataForGridView)? ListStyle.Row.Selected:"";
        }

        private string CurrentSelectedNofificationGridCountLabel
           => $"選択中：{_selectedNotificationList.Count}/{_notificationGridViewList.Count}";
        private bool CheckNotificationsSelected()
        {
            return _selectedNotificationList?.Any(x => x is not null) ?? false;
        }
    }
}