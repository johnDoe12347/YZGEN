using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.N2025
{
    public partial class N2025 : ComponentBase
    {
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmNaccsTypeChangeQueryService MsmNaccsTypeChangeQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public ICycTransactionService CycTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<N2025> Logger { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int PortScheduleId { get; set; }
        [Parameter]
        public List<int> ContainerInfoIdList { get; set; } = new();
        [Parameter]
        public EventCallback CancelButtonCallBack { get; set; }

        private List<MstContainer> _mstContainerList = new();
        private List<string> _errorMessages = new();

        private User _user = new();
        private MstPortschedule _mstPortschedule = new();
        private CycImportInformation _cycImportInformation = new();
        private ContainerInformation _firstContainerInfo = new();
        private ContainerInformation _secondContainerInfo = new();

        private string _userName = "";
        private string _operatorCd;
        private string _firstContainerIndex = "";
        private string _secondContainerIndex = "";
        private string _exportDateTime = "";
        private string _isDisplayName = "非表示 ▲";
        private string _inputManualApprovedBackColor;
        private string _govermentOfficeBackColor = DefaultColor.BackgroundColor;
        private string _containerNumberBackColor = DefaultColor.BackgroundColor;
        private int _totalPage = 0;
        private int _currentPage = 0;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showPrevious = false;
        private bool _showFirst = false;
        private bool _showNext = true;
        private bool _showLast = true;
        private bool _isDisableItem = false;
        private bool _isShow = false;
        private bool _manualApprovedDisable = false;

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

        private async Task ShowHideContainerInfoList_OnClickAsync()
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

        private async Task GotoFirstPage_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPage = 1;

                if (_cycImportInformation.ContainerInformationList.Count > 1)
                {
                    _firstContainerInfo = _cycImportInformation.ContainerInformationList[0];
                    _secondContainerInfo = _cycImportInformation.ContainerInformationList[1];
                }
                else if (_cycImportInformation.ContainerInformationList.Count == 1)
                {
                    _firstContainerInfo = _cycImportInformation.ContainerInformationList[0];
                    _secondContainerInfo = new();
                }

                _firstContainerIndex = "01";
                _secondContainerIndex = "02";

                DisablePaganationButton();

            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task GotoPreviousPage_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPage = (Convert.ToInt32(_firstContainerIndex) / 2) + 1;

                if (_currentPage < 2)
                    return;

                _currentPage = _currentPage - 1;

                var index = _currentPage * 2;

                if (_cycImportInformation.ContainerInformationList.Count > 1)
                {
                    _firstContainerInfo = _cycImportInformation.ContainerInformationList[index - 2];
                    _secondContainerInfo = _cycImportInformation.ContainerInformationList[index - 1];
                }

                _firstContainerIndex = (index - 1).ToString("00");
                _secondContainerIndex = index.ToString("00");

                DisablePaganationButton();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task GotoNextPage_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPage = (Convert.ToInt32(_firstContainerIndex) / 2) + 1;

                if (_currentPage >= _totalPage)
                    return;

                _currentPage = _currentPage + 1;

                if (_currentPage == _totalPage)
                {
                    await GotoLastPage_OnClickAsync();
                    return;
                }

                var index = _currentPage * 2;

                if (_cycImportInformation.ContainerInformationList.Count > 1)
                {
                    _firstContainerInfo = _cycImportInformation.ContainerInformationList[index - 2];
                    _secondContainerInfo = _cycImportInformation.ContainerInformationList[index - 1];
                }

                _firstContainerIndex = (index - 1).ToString("00");
                _secondContainerIndex = index.ToString("00");

                DisablePaganationButton();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task GotoLastPage_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _currentPage = _totalPage;

                var index = _currentPage * 2;

                if (_cycImportInformation.ContainerInformationList.Count == index)
                {
                    _firstContainerInfo = _cycImportInformation.ContainerInformationList[index - 2];
                    _secondContainerInfo = _cycImportInformation.ContainerInformationList[index - 1];
                }
                else
                {
                    _firstContainerInfo = _cycImportInformation.ContainerInformationList.Last();
                    _secondContainerInfo = new();
                }

                _firstContainerIndex = (index - 1).ToString("00");
                _secondContainerIndex = index.ToString("00");

                DisablePaganationButton();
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
                ResetInputErrors();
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

        public async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var naccsCyc = _cycImportInformation.ConvertToMstNaccsCyc();
                var naccsContainerList = _cycImportInformation.ContainerInformationList
                    .Select(container => container.ConvertToMstNaccsContainer(_operatorCd))
                    .ToList();

                var bookingList = await MstBookingQueryService.FetchByBookingIdListAsync(_mstContainerList.CreateBookingIdList());
                await CycTransactionService.SaveCycImportInformationAsync(naccsCyc, naccsContainerList, _mstContainerList, bookingList);

                _isDisableItem = true;
                _showsSavedMessageModal = true;

                _exportDateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        public async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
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

        private async ValueTask LoadDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _mstPortschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);

                _cycImportInformation.CallSign = _mstPortschedule?.CallSign;
                _cycImportInformation.ExpVoyageNo = _mstPortschedule?.ExpVoyageNo?.Length > 10 ? _mstPortschedule.ExpVoyageNo.Substring(0, 10) : _mstPortschedule.ExpVoyageNo;
                _cycImportInformation.OperatorCd = _operatorCd;

                _mstContainerList = await MstContainerQueryService.FetchByContainerInfoIdListAndOperatorCdAsync(ContainerInfoIdList, _operatorCd);

                foreach (var container in _mstContainerList)
                {
                    var msmNaccsTypeChange = await MsmNaccsTypeChangeQueryService.FetchByContainerSizeContainerTypeAndContainerHeightAsync(container.ContainerSize, container.ContainerType, container.ContainerHeight);
                    var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(container.ContainerNo);

                    var containerInfo = new ContainerInformation(container, msmNaccsTypeChange, msmContainer);
                    _cycImportInformation.ContainerInformationList.Add(containerInfo);
                }

                if (_cycImportInformation.ContainerInformationList.Any())
                    _totalPage = (_cycImportInformation.ContainerInformationList.Count / 2) + (_cycImportInformation.ContainerInformationList.Count % 2);

                await GotoFirstPage_OnClickAsync();

                if (_cycImportInformation.ContainerInformationList.Any(c => c.FreightformCd == "4"))
                    _manualApprovedDisable = true;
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
                var oneStr = "1";
                var fiveStr = "5";

                if (string.IsNullOrWhiteSpace(_cycImportInformation.Knd))
                {
                    _govermentOfficeBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("必須項目[処理区分＊]が入力されていません。");
                }
                else if (_cycImportInformation.Knd != oneStr && _cycImportInformation.Knd != fiveStr)
                {
                    _govermentOfficeBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("[処理区分＊]は「１」または「５」を入力してください。");
                }

                if (!string.IsNullOrWhiteSpace(_cycImportInformation.Man) && _cycImportInformation.Man != oneStr)
                {
                    _inputManualApprovedBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("マニュアル輸出許可済貨物の場合は「1」を設定してください。");
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }
        private void ResetInputErrors()
        {
            _inputManualApprovedBackColor = DefaultColor.BackColor;
            _govermentOfficeBackColor = DefaultColor.BackgroundColor;
            _containerNumberBackColor = DefaultColor.BackgroundColor;
            _errorMessages.Clear();
        }

        private void DisablePaganationButton()
        {
            if (_totalPage == 1)
            {
                _showPrevious = false;
                _showFirst = false;
                _showNext = false;
                _showLast = false;
            }
            else if (_currentPage == 1)
            {
                _showPrevious = false;
                _showFirst = false;
                _showNext = true;
                _showLast = true;
            }
            else if (_currentPage == _totalPage)
            {
                _showPrevious = true;
                _showFirst = true;
                _showNext = false;
                _showLast = false;
            }
            else
            {
                _showPrevious = true;
                _showFirst = true;
                _showNext = true;
                _showLast = true;
            }
        }
    }
}
