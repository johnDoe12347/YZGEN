using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.N4910
{
    public partial class N4910 : ComponentBase
    {
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<N4910> Logger { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IDcaTransactionService DcaTransactionService { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public List<int> PortScheduleIdList { get; set; } = new();
        [Parameter]
        public int PortScheduleId { get; set; }
        [Parameter]
        public bool IsBlScreen { get; set; } = false;
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }

        private List<MstPortschedule> _portScheduleList = new List<MstPortschedule>();
        private List<string> _errorMessages = new();

        private User _user = new();
        private N4910DataGridView _n4910DataGridView = new();
        private MstPortschedule _portSchedule = new();

        private string _domesticCargoTransportDeclarationNo1BackColor = DefaultColor.BackgroundColor;
        private string _domesticCargoTransportDeclarationNo2BackColor = DefaultColor.BackColor;
        private string _domesticCargoTransportDeclarationNo3BackColor = DefaultColor.BackColor;
        private string _domesticCargoTransportDeclarationNo4BackColor = DefaultColor.BackColor;
        private string _domesticCargoTransportDeclarationNo5BackColor = DefaultColor.BackColor;
        private string _arrivalDate1BackColor = DefaultColor.BackgroundColor;
        private string _arrivalDate1TextColor = DefaultColor.DateEmptyTextColor;
        private string _arrivalDate2BackColor = DefaultColor.DisabledColor;
        private string _arrivalDate2TextColor = DefaultColor.DateEmptyTextColor;
        private string _arrivalDate3BackColor = DefaultColor.DisabledColor;
        private string _arrivalDate3TextColor = DefaultColor.DateEmptyTextColor;
        private string _arrivalDate4BackColor = DefaultColor.DisabledColor;
        private string _arrivalDate4TextColor = DefaultColor.DateEmptyTextColor;
        private string _arrivalDate5BackColor = DefaultColor.DisabledColor;
        private string _arrivalDate5TextColor = DefaultColor.DateEmptyTextColor;
        private string _arrivalPortCode1BackColor = DefaultColor.BackgroundColor;
        private string _arrivalPortCode2BackColor = DefaultColor.DisabledColor;
        private string _arrivalPortCode3BackColor = DefaultColor.DisabledColor;
        private string _arrivalPortCode4BackColor = DefaultColor.DisabledColor;
        private string _arrivalPortCode5BackColor = DefaultColor.DisabledColor;
        private string _userName = "";
        private string _operatorCd;
        private string _exportDateTime = "";

        private DateTime? _initialEtaDate1 = null;
        private DateTime? _initialEtaDate2 = null;
        private DateTime? _initialEtaDate3 = null;
        private DateTime? _initialEtaDate4 = null;
        private DateTime? _initialEtaDate5 = null;

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isDisableItem = false;
        private bool _isDisableItem2 = true;
        private bool _isDisableItem3 = true;
        private bool _isDisableItem4 = true;
        private bool _isDisableItem5 = true;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
                await LoadDisplayDataAsync();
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

        private async ValueTask LoadDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var arrivalPortCode = "JPTYO";
                var customsOfficeCode = "1A";

                _n4910DataGridView.OperatorCd = _operatorCd;

                if (IsBlScreen)
                {
                    _portSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);

                    _n4910DataGridView.Ard1 = _portSchedule.Eta.Value;
                    _n4910DataGridView.Arh1 = arrivalPortCode;
                    _n4910DataGridView.Acc1 = customsOfficeCode;
                    _initialEtaDate1 = _portSchedule.Eta?.Date;
                }
                else
                {
                    _portScheduleList = await MstPortscheduleQueryService.FetchByPortScheduleIdListAndOperatorCdAsync(PortScheduleIdList, _operatorCd);

                    var index = 1;

                    foreach (var portSchedule in _portScheduleList)
                    {
                        switch (index)
                        {
                            case 1:
                                _n4910DataGridView.Ard1 = portSchedule.Eta?.Date;
                                _n4910DataGridView.Arh1 = arrivalPortCode;
                                _n4910DataGridView.Acc1 = customsOfficeCode;
                                _initialEtaDate1 = portSchedule.Eta?.Date;
                                break;
                            case 2:
                                _n4910DataGridView.Ard2 = portSchedule.Eta?.Date;
                                _n4910DataGridView.Arh2 = arrivalPortCode;
                                _n4910DataGridView.Acc2 = customsOfficeCode;
                                _initialEtaDate2 = portSchedule.Eta?.Date;
                                _isDisableItem2 = false;
                                _arrivalDate2BackColor = DefaultColor.BackColor;
                                _arrivalDate2TextColor = DefaultColor.TextColor;
                                _arrivalPortCode2BackColor = DefaultColor.BackColor;
                                break;
                            case 3:
                                _n4910DataGridView.Ard3 = portSchedule.Eta?.Date;
                                _n4910DataGridView.Arh3 = arrivalPortCode;
                                _n4910DataGridView.Acc3 = customsOfficeCode;
                                _initialEtaDate3 = portSchedule.Eta?.Date;
                                _isDisableItem3 = false;
                                _arrivalDate3BackColor = DefaultColor.BackColor;
                                _arrivalDate3TextColor = DefaultColor.TextColor;
                                _arrivalPortCode3BackColor = DefaultColor.BackColor;
                                break;
                            case 4:
                                _n4910DataGridView.Ard4 = portSchedule.Eta?.Date;
                                _n4910DataGridView.Arh4 = arrivalPortCode;
                                _n4910DataGridView.Acc4 = customsOfficeCode;
                                _initialEtaDate4 = portSchedule.Eta?.Date;
                                _isDisableItem4 = false;
                                _arrivalDate4BackColor = DefaultColor.BackColor;
                                _arrivalDate4TextColor = DefaultColor.TextColor;
                                _arrivalPortCode4BackColor = DefaultColor.BackColor;
                                break;
                            case 5:
                                _n4910DataGridView.Ard5 = portSchedule.Eta?.Date;
                                _n4910DataGridView.Arh5 = arrivalPortCode;
                                _n4910DataGridView.Acc5 = customsOfficeCode;
                                _initialEtaDate5 = portSchedule.Eta?.Date;
                                _isDisableItem5 = false;
                                _arrivalDate5BackColor = DefaultColor.BackColor;
                                _arrivalDate5TextColor = DefaultColor.TextColor;
                                _arrivalPortCode5BackColor = DefaultColor.BackColor;
                                break;
                        }
                        index++;
                    }
                }
                if (_n4910DataGridView?.Ard1 != null)
                    _arrivalDate1TextColor = DefaultColor.TextColor;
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
                Validate();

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

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var naccsDca = _n4910DataGridView.ConvertToMstNaccsDca();

                if (IsBlScreen)
                    await DcaTransactionService.SaveDcaInformationAsync(naccsDca, new[] { _portSchedule });
                else
                    await DcaTransactionService.SaveDcaInformationAsync(naccsDca, _portScheduleList);

                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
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
                _errorMessages.Add("予期せぬ障害が発生しました。");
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
                    DisableInput();
                    _exportDateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _errorMessages.Clear();
                });
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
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

        private void Validate()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                ResetInputErrors();
                Validate1();
                Validate2();
                Validate3();
                Validate4();
                Validate5();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task DomesticCargoTransportDeclarationNo2_OnInputAsync(ChangeEventArgs elementAttribute)
        {
            Logger.WriteMethodStarted(_userName);

            if (elementAttribute.Equals(null))
                return;

            if (string.IsNullOrEmpty(elementAttribute.Value.ToString()))
                return;

            _isDisableItem2 = false;
            _arrivalDate2BackColor = DefaultColor.BackColor;
            _arrivalPortCode2BackColor = DefaultColor.BackColor;

            await InvokeAsync(StateHasChanged);
            Logger.WriteMethodFinished(_userName);
        }

        private async Task DomesticCargoTransportDeclarationNo3_OnInputAsync(ChangeEventArgs elementAttribute)
        {
            Logger.WriteMethodStarted(_userName);

            if (elementAttribute.Equals(null))
                return;

            if (string.IsNullOrEmpty(elementAttribute.Value.ToString()))
                return;

            _isDisableItem3 = false;
            _arrivalDate3BackColor = DefaultColor.BackColor;
            _arrivalPortCode3BackColor = DefaultColor.BackColor;

            await InvokeAsync(StateHasChanged);
            Logger.WriteMethodFinished(_userName);
        }

        private async Task DomesticCargoTransportDeclarationNo4_OnInputAsync(ChangeEventArgs elementAttribute)
        {
            Logger.WriteMethodStarted(_userName);

            if (elementAttribute.Equals(null))
                return;

            if (string.IsNullOrEmpty(elementAttribute.Value.ToString()))
                return;

            _isDisableItem4 = false;
            _arrivalDate4BackColor = DefaultColor.BackColor;
            _arrivalPortCode4BackColor = DefaultColor.BackColor;

            await InvokeAsync(StateHasChanged);
            Logger.WriteMethodFinished(_userName);
        }

        private async Task DomesticCargoTransportDeclarationNo5_OnInputAsync(ChangeEventArgs elementAttribute)
        {
            Logger.WriteMethodStarted(_userName);

            if (elementAttribute.Equals(null))
                return;

            if (string.IsNullOrEmpty(elementAttribute.Value.ToString()))
                return;

            _isDisableItem5 = false;
            _arrivalDate5BackColor = DefaultColor.BackColor;
            _arrivalPortCode5BackColor = DefaultColor.BackColor;

            await InvokeAsync(StateHasChanged);
            Logger.WriteMethodFinished(_userName);
        }

        private void Validate1()
        {
            if (string.IsNullOrEmpty(_n4910DataGridView.Rno1))
            {
                _domesticCargoTransportDeclarationNo1BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[01 内国貨物運送申告番号＊]が入力されていません。");
            }

            if (string.IsNullOrEmpty(_n4910DataGridView.Ard1.ToString()))
            {
                _arrivalDate1BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[01 到着日＊]が入力されていません。");
            }
            else if (_n4910DataGridView.Ard1 < _initialEtaDate1)
            {
                _arrivalDate1BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("[01 到着日＊]の値が正しくありません。");
            }

            if (string.IsNullOrEmpty(_n4910DataGridView.Arh1))
            {
                _arrivalPortCode1BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[01 港＊]が入力されていません。");
            }
        }

        private void Validate2()
        {
            var rnoExist = true;
            var placeOfArrivalExist = false;

            if (!string.IsNullOrEmpty(_n4910DataGridView.Ard2.ToString()) || !string.IsNullOrEmpty(_n4910DataGridView.Arh2)
                   || !string.IsNullOrEmpty(_n4910DataGridView.Arw2) || !string.IsNullOrEmpty(_n4910DataGridView.Acc2))
                placeOfArrivalExist = true;

            if (string.IsNullOrEmpty(_n4910DataGridView.Rno2))
                rnoExist = false;

            if (!placeOfArrivalExist && !rnoExist)
                return;

            if (!rnoExist)
            {
                _domesticCargoTransportDeclarationNo2BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[02 内国貨物運送申告番号＊]が入力されていません。");
            }

            if (string.IsNullOrEmpty(_n4910DataGridView.Ard2.ToString()))
            {
                _arrivalDate2BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[02 到着日＊]が入力されていません。");
            }
            else if (_n4910DataGridView.Ard2 < _initialEtaDate2)
            {
                _arrivalDate2BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("[02 到着日＊]の値が正しくありません。");
            }

            if (string.IsNullOrEmpty(_n4910DataGridView.Arh2))
            {
                _arrivalPortCode2BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[02 港＊]が入力されていません。");
            }
        }

        private void Validate3()
        {
            var rnoExist = true;
            var placeOfArrivalExist = false;

            if (!string.IsNullOrEmpty(_n4910DataGridView.Ard3.ToString()) || !string.IsNullOrEmpty(_n4910DataGridView.Arh3)
                   || !string.IsNullOrEmpty(_n4910DataGridView.Arw3) || !string.IsNullOrEmpty(_n4910DataGridView.Acc3))
                placeOfArrivalExist = true;

            if (string.IsNullOrEmpty(_n4910DataGridView.Rno3))
                rnoExist = false;

            if (!placeOfArrivalExist && !rnoExist)
                return;

            if (!rnoExist)
            {
                _domesticCargoTransportDeclarationNo3BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[03 内国貨物運送申告番号＊]が入力されていません。");
            }

            if (string.IsNullOrEmpty(_n4910DataGridView.Ard3.ToString()))
            {
                _arrivalDate3BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[03 到着日＊]が入力されていません。");
            }
            else if (_n4910DataGridView.Ard3 < _initialEtaDate3)
            {
                _arrivalDate3BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("[03 到着日＊]の値が正しくありません。");
            }

            if (string.IsNullOrEmpty(_n4910DataGridView.Arh3))
            {
                _arrivalPortCode3BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[03 港＊]が入力されていません。");
            }
        }

        private void Validate4()
        {
            var rnoExist = true;
            var placeOfArrivalExist = false;

            if (!string.IsNullOrEmpty(_n4910DataGridView.Ard4.ToString()) || !string.IsNullOrEmpty(_n4910DataGridView.Arh4)
                   || !string.IsNullOrEmpty(_n4910DataGridView.Arw4) || !string.IsNullOrEmpty(_n4910DataGridView.Acc4))
                placeOfArrivalExist = true;

            if (string.IsNullOrEmpty(_n4910DataGridView.Rno4))
                rnoExist = false;

            if (!placeOfArrivalExist && !rnoExist)
                return;

            if (!rnoExist)
            {
                _domesticCargoTransportDeclarationNo4BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[04 内国貨物運送申告番号＊]が入力されていません。");
            }

            if (string.IsNullOrEmpty(_n4910DataGridView.Ard4.ToString()))
            {
                _arrivalDate4BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[04 到着日＊]が入力されていません。");
            }
            else if (_n4910DataGridView.Ard4 < _initialEtaDate4)
            {
                _arrivalDate4BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("[04 到着日＊]の値が正しくありません。");
            }

            if (string.IsNullOrEmpty(_n4910DataGridView.Arh4))
            {
                _arrivalPortCode4BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[04 港＊]が入力されていません。");
            }
        }

        private void Validate5()
        {
            var rnoExist = true;
            var placeOfArrivalExist = false;

            if (!string.IsNullOrEmpty(_n4910DataGridView.Ard5.ToString()) || !string.IsNullOrEmpty(_n4910DataGridView.Arh5)
                   || !string.IsNullOrEmpty(_n4910DataGridView.Arw5) || !string.IsNullOrEmpty(_n4910DataGridView.Acc5))
                placeOfArrivalExist = true;

            if (string.IsNullOrEmpty(_n4910DataGridView.Rno5))
                rnoExist = false;

            if (!placeOfArrivalExist && !rnoExist)
                return;

            if (!rnoExist)
            {
                _domesticCargoTransportDeclarationNo5BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[05 内国貨物運送申告番号＊]が入力されていません。");
            }

            if (string.IsNullOrEmpty(_n4910DataGridView.Ard5.ToString()))
            {
                _arrivalDate5BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[05 到着日＊]が入力されていません。");
            }
            else if (_n4910DataGridView.Ard5 < _initialEtaDate5)
            {
                _arrivalDate5BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("[05 到着日＊]の値が正しくありません。");
            }

            if (string.IsNullOrEmpty(_n4910DataGridView.Arh5))
            {
                _arrivalPortCode5BackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("必須項目[05 港＊]が入力されていません。");
            }
        }

        private void DisableInput()
        {
            _isDisableItem = true;
            _isDisableItem2 = true;
            _isDisableItem3 = true;
            _isDisableItem4 = true;
            _isDisableItem5 = true;

            _domesticCargoTransportDeclarationNo2BackColor = DefaultColor.DisabledColor;
            _domesticCargoTransportDeclarationNo3BackColor = DefaultColor.DisabledColor;
            _domesticCargoTransportDeclarationNo4BackColor = DefaultColor.DisabledColor;
            _domesticCargoTransportDeclarationNo5BackColor = DefaultColor.DisabledColor;
            _arrivalDate2BackColor = DefaultColor.DisabledColor;
            _arrivalDate3BackColor = DefaultColor.DisabledColor;
            _arrivalDate4BackColor = DefaultColor.DisabledColor;
            _arrivalDate5BackColor = DefaultColor.DisabledColor;
            _arrivalPortCode2BackColor = DefaultColor.DisabledColor;
            _arrivalPortCode3BackColor = DefaultColor.DisabledColor;
            _arrivalPortCode4BackColor = DefaultColor.DisabledColor;
            _arrivalPortCode5BackColor = DefaultColor.DisabledColor;
        }

        private void ResetInputErrors()
        {
            _domesticCargoTransportDeclarationNo1BackColor = DefaultColor.BackgroundColor;
            _domesticCargoTransportDeclarationNo2BackColor = DefaultColor.BackColor;
            _domesticCargoTransportDeclarationNo3BackColor = DefaultColor.BackColor;
            _domesticCargoTransportDeclarationNo4BackColor = DefaultColor.BackColor;
            _domesticCargoTransportDeclarationNo5BackColor = DefaultColor.BackColor;
            _arrivalDate1BackColor = DefaultColor.BackgroundColor;
            _arrivalDate2BackColor = !_isDisableItem2 ? DefaultColor.BackColor : DefaultColor.DisabledColor;
            _arrivalDate3BackColor = !_isDisableItem3 ? DefaultColor.BackColor : DefaultColor.DisabledColor;
            _arrivalDate4BackColor = !_isDisableItem4 ? DefaultColor.BackColor : DefaultColor.DisabledColor;
            _arrivalDate5BackColor = !_isDisableItem5 ? DefaultColor.BackColor : DefaultColor.DisabledColor;
            _arrivalPortCode1BackColor = DefaultColor.BackgroundColor;
            _arrivalPortCode2BackColor = !_isDisableItem2 ? DefaultColor.BackColor : DefaultColor.DisabledColor;
            _arrivalPortCode3BackColor = !_isDisableItem3 ? DefaultColor.BackColor : DefaultColor.DisabledColor;
            _arrivalPortCode4BackColor = !_isDisableItem4 ? DefaultColor.BackColor : DefaultColor.DisabledColor;
            _arrivalPortCode5BackColor = !_isDisableItem5 ? DefaultColor.BackColor : DefaultColor.DisabledColor;
        }

        private async Task ArrivalDate1_OnChangeAsync(ChangeEventArgs e)
        {
            _arrivalDate1TextColor = DefaultColor.DateEmptyTextColor;
            _n4910DataGridView.Ard1 = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4910DataGridView.Ard1 = Convert.ToDateTime(e.Value);
            _arrivalDate1TextColor = DefaultColor.TextColor;
        }

        private async Task ArrivalDate2_OnChangeAsync(ChangeEventArgs e)
        {
            _arrivalDate2TextColor = DefaultColor.DateEmptyTextColor;
            _n4910DataGridView.Ard2 = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4910DataGridView.Ard2 = Convert.ToDateTime(e.Value);
            _arrivalDate2TextColor = DefaultColor.TextColor;
        }

        private async Task ArrivalDate3_OnChangeAsync(ChangeEventArgs e)
        {
            _arrivalDate3TextColor = DefaultColor.DateEmptyTextColor;
            _n4910DataGridView.Ard3 = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4910DataGridView.Ard3 = Convert.ToDateTime(e.Value);
            _arrivalDate3TextColor = DefaultColor.TextColor;
        }

        private async Task ArrivalDate4_OnChangeAsync(ChangeEventArgs e)
        {
            _arrivalDate4TextColor = DefaultColor.DateEmptyTextColor;
            _n4910DataGridView.Ard4 = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4910DataGridView.Ard4 = Convert.ToDateTime(e.Value);
            _arrivalDate4TextColor = DefaultColor.TextColor;
        }

        private async Task ArrivalDate5_OnChangeAsync(ChangeEventArgs e)
        {
            _arrivalDate5TextColor = DefaultColor.DateEmptyTextColor;
            _n4910DataGridView.Ard5 = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n4910DataGridView.Ard5 = Convert.ToDateTime(e.Value);
            _arrivalDate5TextColor = DefaultColor.TextColor;
        }
    }
}
