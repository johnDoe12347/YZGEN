using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.N4063
{
    public partial class N4063 : ComponentBase
    {
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IImiTransactionService ImiTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<N4063> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }
        [Parameter]
        public int? BlId { get; set; }
        [Parameter]
        public int PortScheduleId { get; set; }

        private List<string> _errorMessageList = new List<string>();

        private User _user = new();
        private N4063DataGridView _n4063DataGridView = new();
        private MsmOperator _msmOperator = new();

        private string _exportDateTime = "";
        private string _userName = "";
        private string _operatorCd = "";
        private string _categoryBackColor = DefaultColor.BackColor;
        private string _shipBackColor = DefaultColor.BackgroundColor;
        private string _podBackColor = DefaultColor.BackgroundColor;
        private string _portNumberBackColor = DefaultColor.BackColor;
        private string _shippingCdBackColor = DefaultColor.BackColor;
        private string _cycBackColor = DefaultColor.DisabledColor;

        private bool _showsErrorMessageModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isCyDisabled = false;
        private bool _isDisabledItem = false;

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
                _errorMessageList.Add("予期せぬ障害が発生しました。");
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
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask CreateDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var naccsCd = "";
                var callSign = "";
                _cycBackColor = DefaultColor.BackColor;

                if (BlId != 0)
                {
                    var mstBl = await MstBlQueryService.FetchByBlIdAsync(Convert.ToInt32(BlId));
                    naccsCd = (await MsmShippingLineQueryService.FetchByShippingCdAsync(mstBl.ShippingCd))?.NaccsCd;
                }

                callSign = (await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd))?.CallSign;

                _n4063DataGridView = new N4063DataGridView(callSign, naccsCd);

                if (!string.IsNullOrWhiteSpace(_n4063DataGridView.Sca) && _n4063DataGridView.Kbn == "D")
                {
                    _cycBackColor = DefaultColor.DisabledColor;
                    _isCyDisabled = true;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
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

                if (_errorMessageList.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask ValidateAsync()
        {
            _errorMessageList.Clear();
            ResetInputError();

            if (string.IsNullOrWhiteSpace(_n4063DataGridView.Kbn))
            {
                _categoryBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("必須項目[照会区分]が入力されていません。");
            }

            if (string.IsNullOrWhiteSpace(_n4063DataGridView.Sen))
            {
                _shipBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("必須項目[船舶]が入力されていません。");
            }

            if (string.IsNullOrWhiteSpace(_n4063DataGridView.Dpr))
            {
                _podBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("必須項目[船卸港]が入力されていません。");
            }

            if (!string.IsNullOrWhiteSpace(_n4063DataGridView.Eda))
            {
                if (!int.TryParse(_n4063DataGridView.Eda, out int number) || number < 1 || number > 9)
                {
                    _portNumberBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("船卸港枝番の値が正しくありません。");
                }
            }

            if (!string.IsNullOrWhiteSpace(_n4063DataGridView.Sca))
            {
                var msmShippingLine = await MsmShippingLineQueryService.FetchByNaccsCdAsync(_n4063DataGridView.Sca);

                if (msmShippingLine is null)
                {
                    _shippingCdBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("船会社コード[船会社]が正しくありません。");
                }
            }

            if (!string.IsNullOrWhiteSpace(_n4063DataGridView.Cyc))
            {
                _msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_n4063DataGridView.Cyc);

                if (_msmOperator is null)
                {
                    _cycBackColor = DefaultColor.ErrorColor;
                    _errorMessageList.Add("NACCS利用者コード（CY）は港運会社マスター内のNACCS利用者コード（CY）と一致しません。");
                }
            }
        }

        private void ResetInputError()
        {
            _categoryBackColor = DefaultColor.BackColor;
            _shipBackColor = DefaultColor.BackColor;
            _podBackColor = DefaultColor.BackColor;
            _portNumberBackColor = DefaultColor.BackColor;
        }

        private void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsErrorMessageModal = false;
                _errorMessageList.Clear();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CancelModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await CancelButtonCallBack.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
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
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var naccsImi = _n4063DataGridView.ConvertToMstNaccsImi(_operatorCd);
                naccsImi.Kbn = _n4063DataGridView.Kbn;
                naccsImi.Eda = _n4063DataGridView.Eda;
                naccsImi.Sca = _n4063DataGridView.Sca;
                naccsImi.Cyc = _msmOperator.NaccsCyUser;

                await ImiTransactionService.SaveImiInformationAsync(naccsImi, PortScheduleId);

                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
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
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _isDisabledItem = true;
                    _isCyDisabled = true;
                    _errorMessageList.Clear();
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task Sca_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _cycBackColor = DefaultColor.BackColor;
                _isCyDisabled = false;

                if (string.IsNullOrWhiteSpace(e?.Value.ToString())) return;

                var inputValue = e?.Value.ToString();

                if (!string.IsNullOrWhiteSpace(inputValue) || _n4063DataGridView.Kbn != "D")
                {
                    _cycBackColor = DefaultColor.DisabledColor;
                    _isCyDisabled = true;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task KbnSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _cycBackColor = DefaultColor.BackColor;
                _isCyDisabled = false;

                if (string.IsNullOrWhiteSpace(e.Value.ToString())) return;

                _n4063DataGridView.Kbn = e.Value.ToString();

                if (!string.IsNullOrWhiteSpace(_n4063DataGridView.Sca) || _n4063DataGridView.Kbn != "D")
                {
                    _cycBackColor = DefaultColor.DisabledColor;
                    _isCyDisabled = true;
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }
    }
}
