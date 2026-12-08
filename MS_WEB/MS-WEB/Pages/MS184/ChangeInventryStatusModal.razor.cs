using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS184
{
    public partial class ChangeInventryStatusModal : ComponentBase
    {

        [Inject]
        public ILogger<ChangeInventryStatusModal> Logger { get; set; } = null!;

        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public List<WorkingContainer> SelectedContainers { get; set; } = new();
        [Parameter]
        public bool ShowsChangeInventryStatusModal
        {
            get => _showsChangeInventryStatusModal;
            set
            {
                if (_showsChangeInventryStatusModal == value) return;
                _showsChangeInventryStatusModal = value;
                ShowsChangeInventryStatusModalChanged.InvokeAsync(value);
            }
        }
        private bool _showsChangeInventryStatusModal = false;

        [Parameter]
        public EventCallback<bool> ShowsChangeInventryStatusModalChanged { get; set; }

        [Parameter]
        public EventCallback SaveInventryStatusModalChanged { get; set; }
        
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private List<string> _errorMessages = new();

        private List<string> _inventryStatuses = new();
        private string _selectInventryStatus = "";

        #region インベントリステータス変更画面
        protected override async Task OnInitializedAsync()
        {
            //TODO 表示用の仮データ
            _inventryStatuses = new();
            _inventryStatuses.Add("test1");
            _inventryStatuses.Add("test2");
            _inventryStatuses.Add("test3");
        }
        //ChangeInventryStatusModal()
        //{
        //    Logger.WriteMethodStarted(User.Name, "ChangeInventryStatusModal");

        //    try
        //    {
        //        //TODO 表示用の仮データ
        //        _inventryStatuses = new();
        //        _inventryStatuses.Add("test1");
        //        _inventryStatuses.Add("test2");
        //        _inventryStatuses.Add("test3");

        //    }
        //    catch (Exception ex)
        //    {
        //        ShowUnexpectedErrorMessageModal(ex);
        //    }
        //    Logger.WriteMethodFinished(User.Name, "ChangeInventryStatusModal");
        //}

        private void SaveChangeInventryStatusButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name, nameof(SaveChangeInventryStatusButton_OnClickAsync));

            try
            {
                ValidateChangeInventryStatus();
                OpenConfirmationModal();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name, nameof(SaveChangeInventryStatusButton_OnClickAsync));
        }

        private void ValidateChangeInventryStatus()
        {
            if (string.IsNullOrEmpty(_selectInventryStatus))
                _errorMessages.Add("「インベントリ―ステータス」が選択されていません。");

            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private void CloseChangeInventryStatusModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name, nameof(CloseChangeInventryStatusModalButton_OnClick));

            try
            {
                CloseChangeInventryStatusModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name, nameof(CloseChangeInventryStatusModalButton_OnClick));
        }

        private void CloseChangeInventryStatusModal()
        {
            ShowsChangeInventryStatusModal = false;
        }
        #endregion

        #region 登録確認画面
        private void OpenConfirmationModal()
        {
            _showsConfirmationModal = true;
        }


        private async Task SaveConfirmationButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name, nameof(SaveConfirmationButton_OnClickAsync));

            try
            {
                //todo: 登録処理
                //    await RegisterInventryStatusAsync();
                CloseConfirmationModal();
                OpenSavedMessageModal();
            }
            //catch (DbUpdateFailureException ex)
            //{
            //    _errorMessages.Add(ex.Message);
            //    ShowExpectedErrorMessageModal(ex);
            //}
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name, nameof(SaveConfirmationButton_OnClickAsync));
        }

        private void CloseConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name, nameof(CloseConfirmationModalButton_OnClick));

            try
            {
                CloseConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name, nameof(CloseConfirmationModalButton_OnClick));
        }

        private void CloseConfirmationModal()
        {
            _showsConfirmationModal = false;
        }
        #endregion

        #region 登録成功画面
        private void OpenSavedMessageModal()
        {
            _showsSavedMessageModal = true;
        }

        private void CloseSavedMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseSavedMessageModal();
                CloseRegistrationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseSavedMessageModal()
        {
            _showsSavedMessageModal = false;
            SaveInventryStatusModalChanged!.InvokeAsync();
        }

        private void CloseRegistrationModal()
        {
            _selectInventryStatus = "";
            ShowsChangeInventryStatusModal = false;
        }
        #endregion

        #region エラー画面
        private void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name, nameof(CloseErrorMessageModalButton_OnClick));

            try
            {
                CloseErrorMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name, nameof(CloseErrorMessageModalButton_OnClick));
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
        }
        
        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            ShowUnexpectedErrorMessageModal(ex);
        }
        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add("予期せぬ障害が発生しました。");
            ShowUnexpectedErrorMessageModal(ex);
        }
        #endregion 
    }
}
