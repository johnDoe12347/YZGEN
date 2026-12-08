using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.MS001;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.N4029
{
    public partial class N4029 : ComponentBase
    {
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IDcl01TransactionService Dcl01TransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<N4029> Logger { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        [Parameter]
        public int PortScheduleId { get; set; }
        [Parameter]
        public List<ContainerInfoData> ContainerInfoDataList { get; set; } = new List<ContainerInfoData>();
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }

        private User _user = new();

        private N4029DataGridView _n4029DataGridView { get; set; } = new();

        private List<string> _errorMessages = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _exportDateTime = "";
        private string _isDisplayName = "非表示 ▲";
        private string _cyBackColor = DefaultColor.BackgroundColor;
        private string _edaBackColor = DefaultColor.BackColor;

        private bool _isShow = false;
        private bool _isDisabled = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showPrevious = false;
        private bool _showFirst = false;
        private bool _showNext = true;
        private bool _showLast = true;

        private int _currentPgNo = 1;
        private int _totalPgCnt = 1;
        private int _pageSize = 1;
        private int _srno = 0;
        private int _cnrCount = 0;

        private string _lblsrno => (_srno + 1).ToString("D2");

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInformationAsync();

                _pageSize = 100;
                _totalPgCnt = (ContainerInfoDataList.Count + _pageSize - 1) / _pageSize;

                SetPageBtnEnable();

                await CreateDisplayData();

                _cnrCount = ContainerInfoDataList.Count();

                FormDataBind();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void FormDataBind()
        {
            ContainerInfoDataList = new List<ContainerInfoData>(ContainerInfoDataList);

            var BlankRecords = Enumerable.Range(ContainerInfoDataList.Count, (_totalPgCnt * _pageSize) - ContainerInfoDataList.Count)
                .Select(i => new ContainerInfoData())
                .ToList();
            ContainerInfoDataList.AddRange(BlankRecords);
        }

        private async ValueTask CreateDisplayData()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var portSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
                var permission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(ContainerInfoDataList.First().ContainerInfoId);
                var bl = await MstBlQueryService.FetchByBlIdAsync(ContainerInfoDataList.First().BlId);
                var shippingLines = await MsmShippingLineQueryService.FetchByShippingCdAsync(bl?.ShippingCd);
                var container = await MstContainerQueryService.FetchByContainerInfoIdAsync(ContainerInfoDataList.First().ContainerInfoId);
                var msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(container?.OperatorCd);

                _n4029DataGridView = new N4029DataGridView(portSchedule, permission, shippingLines, msmOperator, container);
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

        private async Task ShowHideButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!_isShow)
                {
                    _isShow = true;
                    _isDisplayName = "表示 ▼";
                }
                else
                {
                    _isShow = false;
                    _isDisplayName = "非表示 ▲";
                }
                await InvokeAsync(StateHasChanged);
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

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var mstNaccsDcl01 = _n4029DataGridView.ConvertToMstNaccsDcl01(_operatorCd, _cnrCount);

                List<int> selectedContainerInfoIdList = ContainerInfoDataList.Select(c => c.ContainerInfoId).ToList();

                List<MstContainer> selectedMstContainerList = await MstContainerQueryService.FetchByContainerInfoIdListAndOperatorCdAsync(selectedContainerInfoIdList, _operatorCd);

                await Dcl01TransactionService.SaveDcl01Async(mstNaccsDcl01, ContainerInfoDataList, selectedMstContainerList);

                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                ResetInputItemBackColor();

                if (string.IsNullOrWhiteSpace(_n4029DataGridView.NaccsCyUser))
                {
                    _cyBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[ＣＹ＊]が入力されていません。");
                }

                var eda = !string.IsNullOrWhiteSpace(_n4029DataGridView.Eda) ? Convert.ToInt32(_n4029DataGridView.Eda) : 0;

                if (eda < 0 || eda > 9)
                {
                    _edaBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("[船卸港＊] は1桁のみ設定してください。");
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ResetInputItemBackColor()
        {
            _cyBackColor = DefaultColor.BackgroundColor;
            _edaBackColor = DefaultColor.BackColor;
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
                    _exportDateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                    _isDisabled = true;
                    _showsConfirmationModal = false;
                    _errorMessages.Clear();
                    _showsSavedMessageModal = false;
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

        private async Task FirstBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPgNo = 1;
                SetPageBtnEnable();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void SetPageBtnEnable()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showNext = true;
                _showLast = true;
                _showPrevious = true;
                _showFirst = true;

                if (_currentPgNo <= 1)
                {
                    _showPrevious = false;
                    _showFirst = false;
                }

                if (_currentPgNo >= _totalPgCnt)
                {
                    _showNext = false;
                    _showLast = false;
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task PreviousBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPgNo--;
                SetPageBtnEnable();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task NextBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPgNo++;
                SetPageBtnEnable();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task LastBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPgNo = _totalPgCnt;
                SetPageBtnEnable();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void SetInitSrno()
        {
            if (_currentPgNo < 1)
                _currentPgNo = 1;

            if (_currentPgNo > _totalPgCnt)
                _currentPgNo = _totalPgCnt;

            _srno = (_currentPgNo - 1) * _pageSize;
        }
    }
}