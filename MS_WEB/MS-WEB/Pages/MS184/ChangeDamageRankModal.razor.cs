using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS184
{
    public partial class ChangeDamageRankModal : ComponentBase
    {
        [Inject]
        public IMstContainerCommandService MstContainerCommandService { get; set; } = null!;
        [Inject]
        public ILogger<ChangeDamageRankModal> Logger { get; set; } = null!;

        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public List<WorkingContainer> SelectedContainers { get; set; } = new();
        [Parameter]
        public bool ShowsChangeDamageRankModal
        {
            get => _showsChangeDamageRankModal;
            set
            {
                if (_showsChangeDamageRankModal == value) return;
                _showsChangeDamageRankModal = value;
                ShowsChangeDamageRankModalChanged.InvokeAsync(value);
            }
        }
        private bool _showsChangeDamageRankModal = false;

        [Parameter]
        public EventCallback<bool> ShowsChangeDamageRankModalChanged { get; set; }

        [Parameter]
        public EventCallback SaveDamageRankModalChanged { get; set; }
        
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private List<string> _errorMessages = new();

        private List<string> _damageRanks = new();
        private string _selectDamageRank = "";

        #region ダメージランク変更画面
        protected override async Task OnInitializedAsync()
        {
            //TODO 表示用の仮データ
            _damageRanks = new();
            _damageRanks.Add("SA");
            _damageRanks.Add("SB");
            _damageRanks.Add("SC");
            _damageRanks.Add("SD");
            _damageRanks.Add("SE");
            _damageRanks.Add("DA");
            _damageRanks.Add("DB");
            _damageRanks.Add("DC");
            _damageRanks.Add("DD");
            _damageRanks.Add("DE");
        }
        //ChangeDamageRankModal()
        //{
        //    Logger.WriteMethodStarted(User.Name, "ChangeDamageRankModal");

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
        //    Logger.WriteMethodFinished(User.Name, "ChangeDamageRankModal");
        //}

        private void SaveChangeDamageRankButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name, nameof(SaveChangeDamageRankButton_OnClickAsync));

            try
            {
                ValidateChangeDamageRank();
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

            Logger.WriteMethodFinished(User.Name, nameof(SaveChangeDamageRankButton_OnClickAsync));
        }

        private void ValidateChangeDamageRank()
        {
            if (string.IsNullOrEmpty(_selectDamageRank))
                _errorMessages.Add("「ダメージランク」が選択されていません。");

            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private void CloseChangeDamageRankModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name, nameof(CloseChangeDamageRankModalButton_OnClick));

            try
            {
                CloseChangeDamageRankModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name, nameof(CloseChangeDamageRankModalButton_OnClick));
        }

        private void CloseChangeDamageRankModal()
        {
            ShowsChangeDamageRankModal = false;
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
                 await RegisterDamageRankAsync();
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

        private async ValueTask RegisterDamageRankAsync()
        {
            foreach (var container in SelectedContainers)
            {
                await MstContainerCommandService.SaveDamageRankAsync(container.ContainerInfoId, _selectDamageRank, User.Name);
            }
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
            SaveDamageRankModalChanged!.InvokeAsync();
        }

        private void CloseRegistrationModal()
        {
            _selectDamageRank = "";
            ShowsChangeDamageRankModal = false;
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
