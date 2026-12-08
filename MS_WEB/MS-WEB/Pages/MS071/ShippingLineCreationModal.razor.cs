using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS071
{
    public partial class ShippingLineCreationModal : ComponentBase
    {
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineCommandService MsmShippingLineCommnandService { get; set; } = null!;
        [Inject]
        public ILogger<MS071> Logger { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public bool ShowsShippingLineCreationModal
        {
            get => _showsShippingLineCreationModal;
            set
            {
                if (_showsShippingLineCreationModal == value) return;
                _showsShippingLineCreationModal = value;
                ShowsShippingLineCreationModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsShippingLineCreationModalChanged { get; set; }
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private ShippingLineForGridView _inputShippingLine = new();
        private List<string> _errorMessages = new();
        private string _shippingCdBackColor = DefaultColor.BackColor;
        private string _shippingNmEngBackColor = DefaultColor.BackColor;
        private string _shippingNmJpnBackColor = DefaultColor.BackColor;
        private string _naccsCdBackColor = DefaultColor.BackColor;
        private string _adminAddressBackColor = DefaultColor.BackColor;
        private string _nmOfRepresentativeBackColor = DefaultColor.BackColor;
        private bool _showsShippingLineCreationModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;

        public async Task OpenConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await ValidateShippingLineAsync();
                OpenConfirmationModal();
            }
            catch (DuplicateDataException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public void CloseShippingLineCreationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseShippingLineCreationModal();
                ResetShippingLineInputeErrors();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public void CloseConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(User.Name);
        }

        public async Task CreateShippingLineButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await CreateShippingLineSettingsAsync();
                CloseConfirmationModal();
                OpenSavedMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseSavedMessageModal();
                CloseShippingLineCreationModal();
                await OnAfterSaved.InvokeAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseErrorMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        private void OpenConfirmationModal()
        {
            _showsConfirmationModal = true;
        }

        private void OpenSavedMessageModal()
        {
            _showsSavedMessageModal = true;
        }

        private void CloseShippingLineCreationModal()
        {
            _inputShippingLine = new();
            ShowsShippingLineCreationModal = false;
        }

        private void CloseConfirmationModal()
        {
            _showsConfirmationModal = false;
        }

        private void CloseSavedMessageModal()
        {
            _showsSavedMessageModal = false;
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages.Clear();
            _showsErrorMessageModal = false;
        }

        private async ValueTask ValidateShippingLineAsync()
        {
            ResetShippingLineInputeErrors();

            if (!_inputShippingLine.ShippingCd.MatchesShippingCdFormat())
            {
                _shippingCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「船社コード」は半角英数字(大文字)(改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)5文字以下で入力してください。");
            }

            if (!_inputShippingLine.ShippingNmEng.MatchesShippingNmEngFormat())
            {
                _shippingNmEngBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「船社名（英）」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)50文字以下で入力してください。");
            }

            if (!_inputShippingLine.ShippingNmJpn.MatchesShippingNmJpnFormat())
            {
                _shippingNmJpnBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「船社名（日）」は50文字以下で入力してください。");
            }

            if (!_inputShippingLine.NaccsCd.MatchesShippingNaccsCdFormat())
            {
                _naccsCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「NACCSコード」は半角英数字（大文字を許可）8桁以下で入力してください。");
            }

            if (!_inputShippingLine.AdminAddress.MatchesAdminAddressFormat())
            {
                _adminAddressBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「管理者住所」は200文字以下で入力してください。");
            }

            if (!_inputShippingLine.NmOfRepresentative.MatchesNmOfRepresentativeFormat())
            {
                _nmOfRepresentativeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「氏名又は名称」は50文字以下で入力してください。");
            }

            if (_errorMessages.Any())
                throw new InvalidOperationException();

            if (await IsRegisteredShippingLineAsync())
            {
                _shippingCdBackColor = DefaultColor.ErrorColor;
                throw new DuplicateDataException();
            }
        }

        private async ValueTask<bool> IsRegisteredShippingLineAsync()
        {
            var targetShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(_inputShippingLine.ShippingCd);
            if (targetShippingLine is null) return false;

            _errorMessages.Add("既に同じ船社が登録されています。");
            return true;
        }

        private async ValueTask CreateShippingLineSettingsAsync()
        {
            var shippingLine = _inputShippingLine.ConvertToMsmShippingLine();
            await MsmShippingLineCommnandService.SaveAsync(shippingLine, User.Name);
        }

        private void ResetShippingLineInputeErrors()
        {
            _shippingCdBackColor = DefaultColor.BackColor;
            _shippingNmEngBackColor = DefaultColor.BackColor;
            _naccsCdBackColor = DefaultColor.BackColor;
            _shippingNmJpnBackColor = DefaultColor.BackColor;
            _adminAddressBackColor = DefaultColor.BackColor;
            _nmOfRepresentativeBackColor = DefaultColor.BackColor;
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            _showsErrorMessageModal = true;
            Logger.WriteExpectedExceptionOccured(ex);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }
    }
}
