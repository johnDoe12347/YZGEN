using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS071
{
    public partial class ShippingLineUpdateModal : ComponentBase
    {
        [Inject]
        public IMsmShippingLineCommandService MsmShippingLineCommandService { get; set; } = null!;
        [Inject]
        public ILogger<MS071> Logger { get; set; } = null!;
        [Parameter]
        public User User { get; set; } = new();
        [Parameter]
        public bool ShowsShippingLineUpdateModal
        {
            get => _showsShippingLineUpdateModal;
            set
            {
                if (_showsShippingLineUpdateModal == value) return;
                _showsShippingLineUpdateModal = value;
                ShowsShippingLineUpdateModalChanged.InvokeAsync(value);
            }
        }
        [Parameter]
        public EventCallback<bool> ShowsShippingLineUpdateModalChanged { get; set; }
        [Parameter]
        public ShippingLineForGridView ShippingLine { get; set; } = null!;
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        private List<string> _errorMessages = new();
        private string _shippingNmJpnBackColor = DefaultColor.BackColor;
        private string _shippingNmEngBackColor = DefaultColor.BackColor;
        private string _naccsCdBackColor = DefaultColor.BackColor;
        private string _adminAddressBackColor = DefaultColor.BackColor;
        private string _nmOfRepresentativeBackColor = DefaultColor.BackColor;
        private bool _showsShippingLineUpdateModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;

        public void OpenShippingLineConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                ValidateShippingLine();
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
            Logger.WriteMethodFinished(User.Name);
        }

        public async Task UpdateShippingLineButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                await UpdateShippingLineAsync();
                CloseConfirmationModal();
                OpenSavedMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(User.Name);
        }

        public void CloseShippingLineUpdateModalButton_OnClick()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseShippingLineUpdateModal();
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

        public async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(User.Name);

            try
            {
                CloseSavedMessageModal();
                CloseShippingLineUpdateModal();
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

        private void CloseShippingLineUpdateModal()
        {
            ShowsShippingLineUpdateModal = false;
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

        private void ValidateShippingLine()
        {
            ResetShippingLineInputeErrors();

            if (!ShippingLine.ShippingNmEng.MatchesShippingNmEngFormat())
            {
                _shippingNmEngBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「船社名（英）」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)50文字以下で入力してください。");
            }

            if (!ShippingLine.ShippingNmJpn.MatchesShippingNmJpnFormat())
            {
                _shippingNmJpnBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「船社名（日）」は50文字以下で入力してください。");
            }

            if (!ShippingLine.NaccsCd.MatchesShippingNaccsCdFormat())
            {
                _naccsCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「NACCSコード」は半角英数字（大文字を許可）8桁以下で入力してください。");
            }

            if (!ShippingLine.AdminAddress.MatchesAdminAddressFormat())
            {
                _adminAddressBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「管理者住所」は200文字以下で入力してください。");
            }

            if (!ShippingLine.NmOfRepresentative.MatchesNmOfRepresentativeFormat())
            {
                _nmOfRepresentativeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「氏名又は名称」は50文字以下で入力してください。");
            }

            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private async ValueTask UpdateShippingLineAsync()
        {
            var shippingLine = ShippingLine.ConvertToMsmShippingLine();
            await MsmShippingLineCommandService.SaveAsync(shippingLine, User.Name);
        }

        private void ResetShippingLineInputeErrors()
        {
            _shippingNmEngBackColor = DefaultColor.BackColor;
            _naccsCdBackColor = DefaultColor.BackColor;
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
