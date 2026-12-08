using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.N2027
{
    public partial class N2027 : ComponentBase
    {
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<N2027> Logger { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMsmNaccsTypeChangeQueryService MsmNaccsTypeChangeQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public IClrTransactionService ClrTransactionService { get; set; } = null!;
        [Inject]
        public IMsmBerthsQueryService MsmBerthsQueryService { get; set; } = null!;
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
        private List<string> _containerNoList = new();
        private List<string> _containerNosWithOneLandOrCostalTransportFlg = new();
        private List<string> _containerNosWithUnMatchListNo = new();
        private List<string> _containerNosWithoutLdListNo = new();
        private List<string> _containerNosWithoutLdListNoAndOneLandOrCostalTransportFlg = new();

        private User _user = new();
        private N2027DataGridView _n2027DataGridView = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _isDisplayName = "非表示 ▲";
        private string _exportDateTime = "";
        private string _loadingDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _submissionNumberBackColor = DefaultColor.BackColor;
        private string _loadingDateBackColor = DefaultColor.BackColor;
        private string _callSignBackColor = DefaultColor.BackColor;
        private string _vesselNameBackColor = DefaultColor.DisabledColor;
        private string _portCdBackColor = DefaultColor.BackColor;
        private string _expVoyageNoBackColor = DefaultColor.BackColor;
        private string _berthCdBackColor = DefaultColor.BackColor;
        private string _ovrBackColor = DefaultColor.BackColor;

        private const string PROCESS_ONE = "A";//現在未対応であるため、非活性
        private const string PROCESS_TWO = "B";
        private const string PROCESS_THREE = "C";
        private const string PROCESS_DIVISION_ONE = "A-未";//現在未対応であるため、非活性
        private const string PROCESS_DIVISION_TWO = "A-E";//現在未対応であるため、非活性
        private const string PROCESS_DIVISION_THREE = "B-9";
        private const string PROCESS_DIVISION_FOUR = "B-2";//現在未対応であるため、非活性
        private const string PROCESS_DIVISION_FIVE = "B-3";//現在未対応であるため、非活性
        private const string PROCESS_DIVISION_SIX = "B-E1";//現在未対応であるため、非活性
        private const string PROCESS_DIVISION_SEVEN = "B-E2";
        private const string PROCESS_DIVISION_EIGHT = "C-未";//現在未対応であるため、非活性
        private const string PROCESS_DIVISION_NINE = "C-E1";
        private const string PROCESS_DIVISION_TEN = "C-E2";//現在未対応であるため、非活性

        private bool _isShow = false;
        private bool _isDisableItem = false;
        private bool _isDisableVesselName = true;
        private bool _isSendBtnDisable = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showNext = false;
        private bool _showLast = false;
        private bool _showPrevious = false;
        private bool _showFirst = false;

        private int _currentPgNo = 1;
        private int _totalPgCnt = 1;
        private int _pageSize = 1;
        private int _srno = 0;

        private string _lblsrno => (_srno + 1).ToString("D4");
        private string? DisabledIf(bool condition) => condition ? "disabled" : null;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInfomationAsync();
                await CreateDisplayData();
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

        private async Task LoadingTime_OnChangeAsync(ChangeEventArgs e)
        {
            _loadingDateTextColor = DefaultColor.DateEmptyTextColor;
            _n2027DataGridView.WorkEndDt = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _n2027DataGridView.WorkEndDt = Convert.ToDateTime(e.Value);
            _loadingDateTextColor = DefaultColor.TextColor;
        }

        private async ValueTask CreateDisplayData()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (PortScheduleId > 0)
                {
                    var mstPortschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
                    _mstContainerList = await MstContainerQueryService.FetchByContainerInfoIdListAndOperatorCdAsync(ContainerInfoIdList, _operatorCd);
                    var berthName = await FindBerthNameAsync(mstPortschedule.BerthCd);
                    _n2027DataGridView = new N2027DataGridView(mstPortschedule, berthName);
                    _n2027DataGridView.CnrCount = _mstContainerList?.Count;
                    _n2027DataGridView.ListNo = string.IsNullOrWhiteSpace(_mstContainerList?.FirstOrDefault()?.ListNo) ? null : _mstContainerList?.FirstOrDefault()?.ListNo;

                    foreach (var mstContainer in _mstContainerList)
                    {
                        var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(mstContainer.ContainerNo);
                        var mstBooking = await MstBookingQueryService.FetchByBookingIdAndOperatorCdAsync(mstContainer.BookingId ?? 0, _operatorCd);
                        var msmNaccsTypeChange = await MsmNaccsTypeChangeQueryService.FetchByContainerSizeContainerTypeAndContainerHeightAsync(mstContainer.ContainerSize, mstContainer.ContainerType, mstContainer.ContainerHeight);
                        var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstContainer.ShippingCd);
                        var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAndPortscheduleIdAsync(mstContainer.ContainerInfoId, PortScheduleId);

                        var containerInformation = new ContainerInformation(msmContainer, mstContainer, msmNaccsTypeChange, mstBooking, msmShippingLine);

                        _containerNoList.Add(mstContainer.ContainerNo);

                        if (mstBooking.OnceLandFlg.GetValueOrDefault() == 1 || mstBooking.CoastalTransportFlg.GetValueOrDefault() == 1)
                            _containerNosWithOneLandOrCostalTransportFlg.Add(mstContainer.ContainerNo);

                        if (string.IsNullOrWhiteSpace(mstPermission.LdListNo))
                        {
                            _containerNosWithoutLdListNo.Add(mstContainer.ContainerNo);
                            if (mstBooking.OnceLandFlg.GetValueOrDefault() != 1 && mstBooking.CoastalTransportFlg.GetValueOrDefault() != 1)
                                _containerNosWithoutLdListNoAndOneLandOrCostalTransportFlg.Add(mstContainer.ContainerNo);
                        }
                        else
                        {
                            _n2027DataGridView.LdListNo = mstPermission?.LdListNo;
                        }

                        var contianerListNo = string.IsNullOrWhiteSpace(mstContainer.ListNo) ? null : mstContainer.ListNo;

                        if (contianerListNo != _n2027DataGridView.ListNo)
                            _containerNosWithUnMatchListNo.Add(mstContainer.ContainerNo);

                        _n2027DataGridView.ContainerInformationList.Add(containerInformation);
                    }

                    if (_containerNosWithUnMatchListNo.Count > 0)
                    {
                        _errorMessages.Add($"「List No」違いコンテナが含まれています。<br>[{string.Join("、<br>", _containerNosWithUnMatchListNo.Take(10))}]");
                        _isSendBtnDisable = true;
                    }

                    _pageSize = 5;
                    _totalPgCnt = (_mstContainerList.Count + _pageSize - 1) / _pageSize;
                    _totalPgCnt = _totalPgCnt == 0 ? 1 : _totalPgCnt;

                    var BlankRecords = Enumerable.Range(_n2027DataGridView.ContainerInformationList.Count, (_totalPgCnt * _pageSize) - _n2027DataGridView.ContainerInformationList.Count)
                        .Select(i => new ContainerInformation())
                        .ToList();
                    _n2027DataGridView.ContainerInformationList.AddRange(BlankRecords);

                    if (_n2027DataGridView.WorkEndDt != null)
                        _loadingDateTextColor = DefaultColor.TextColor;

                    if (_n2027DataGridView.CallSign == "9999")
                    {
                        _isDisableVesselName = false;
                        _vesselNameBackColor = DefaultColor.BackColor;
                    }

                    SetPageBtnEnable();
                }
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

        private void Validate()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                ResetInputItemBackColor();

                if (string.IsNullOrWhiteSpace(_n2027DataGridView.Lfd))
                {
                    _errorMessages.Add("必須項目[積コンテナ・船積区分]が選択されていません。");
                }

                if (string.IsNullOrWhiteSpace(_n2027DataGridView.Knd))
                {
                    _errorMessages.Add("必須項目[処理区分]が選択されていません。");
                }

                switch (_n2027DataGridView.ProcessingDivision)
                {
                    //現在未対応であるため、非活性
                    //case PROCESS_DIVISION_ONE:
                    //    ValidateWorkEndDt("A-未");
                    //    ValidateCallSignAndPortCdAndExpVoyageNo("A-未");
                    //    ValidateBerthCd("A-未");
                    //    ValidateOvr();
                    //    ValidateContainersAreRequired("A-未");
                    //    ValidateRegistrationNotRequiredWithOneLandOrCostalTransportFlg("A-未");
                    //    break;

                    //現在未対応であるため、非活性
                    //case PROCESS_DIVISION_TWO:
                    //    ValidateWorkEndDt("A-E");
                    //    ValidateCallSignAndPortCdAndExpVoyageNo("A-E");
                    //    ValidateBerthCd("A-E");
                    //    ValidateOvr();
                    //    ValidateContainersAreRequired("A-E");
                    //    ValidateRegistrationNotRequiredWithOneLandOrCostalTransportFlg("A-E");
                    //    break;

                    case PROCESS_DIVISION_THREE:
                        ValidateCallSignAndPortCdAndExpVoyageNo("B-9");
                        ValidateContainersAreRequired("B-9");
                        ValidatContainerWithOneLandOrCostalTransportFlg("B-9");
                        ValidateRegistrationNotRequired("B-9");
                        break;

                    //現在未対応であるため、非活性
                    //case PROCESS_DIVISION_FOUR:
                    //    ValidateInputLdListNo("B-2");
                    //    ValidateLdListNo();
                    //    ValidateContainersAreRequired("B-2");
                    //    ValidatContainerWithOneLandOrCostalTransportFlg("B-2");
                    //    ValidateRegistrationNotRequired("B-2");
                    //    break;

                    //現在未対応であるため、非活性
                    //case PROCESS_DIVISION_FIVE:
                    //    ValidateInputLdListNo("B-3");
                    //    ValidateLdListNo();
                    //    ValidateContainersAreRequired("B-3");
                    //    ValidatContainerWithOneLandOrCostalTransportFlg("B-3");
                    //    ValidateRegistrationNotRequired("B-3");
                    //    break;

                    //現在未対応であるため、非活性
                    //case PROCESS_DIVISION_SIX:
                    //    ValidateCallSignAndPortCdAndExpVoyageNo("B-E");
                    //    ValidateOvr();
                    //    ValidateContainersAreRequired("B-E");
                    //    ValidatContainerWithOneLandOrCostalTransportFlg("B-E");
                    //    ValidateRegistrationNotRequired("B-E");
                    //    break;

                    case PROCESS_DIVISION_SEVEN:
                        ValidateInputLdListNo("B-E");
                        ValidateOvr();
                        ValidateContainersAreNotRequired("B-E");
                        break;

                    //現在未対応であるため、非活性
                    //case PROCESS_DIVISION_EIGHT:
                    //    ValidateLdListNoWithoutOnceLandFlgAndCostalTransport();
                    //    ValidateWorkEndDt("C-未");
                    //    ValidateCallSignAndPortCdAndExpVoyageNo("C-未");
                    //    ValidateContainersAreRequired("C-未");
                    //    ValidateRegistrationNotRequiredWithOneLandOrCostalTransportFlg("C-未");
                    //    break;

                    case PROCESS_DIVISION_NINE:
                        ValidateLdListNoWithoutOnceLandFlgAndCostalTransport();
                        ValidateWorkEndDt("C-E");
                        ValidateCallSignAndPortCdAndExpVoyageNo("C-E");
                        ValidateContainersAreRequired("C-E");
                        ValidateRegistrationNotRequiredWithOneLandOrCostalTransportFlg("C-E");
                        break;

                        //現在未対応であるため、非活性
                        //case PROCESS_DIVISION_TEN:
                        //    ValidateWorkEndDt("C-E");
                        //    ValidateCallSignAndPortCdAndExpVoyageNo("C-E");
                        //    ValidateContainersAreNotRequired("C-E");
                        //    break;
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ValidateCallSignAndPortCdAndExpVoyageNo(string processingDivisionCode)
        {
            if (string.IsNullOrWhiteSpace(_n2027DataGridView.CallSign))
            {
                _errorMessages.Add(string.Format("業務区分 [{0}] では「船積予定船舶コード」の指定が必要です。", processingDivisionCode));
                _callSignBackColor = DefaultColor.ErrorColor;
            }
            else
            {
                if (_n2027DataGridView.CallSign == "9999" && string.IsNullOrWhiteSpace(_n2027DataGridView.VesselName))
                {
                    _errorMessages.Add("NACCS未登録の船舶の場合、積載予定船舶コード [9999]について「積載予定船舶名」の入力が必要です。");
                    _vesselNameBackColor = DefaultColor.ErrorColor;
                }
            }

            if (string.IsNullOrWhiteSpace(_n2027DataGridView.PortCd))
            {
                _errorMessages.Add(string.Format("業務区分 [{0}] では「積出港」の指定が必要です。", processingDivisionCode));
                _portCdBackColor = DefaultColor.ErrorColor;
            }

            if (string.IsNullOrWhiteSpace(_n2027DataGridView.ExpVoyageNo))
            {
                _errorMessages.Add(string.Format("業務区分 [{0}] では「航海番号」の指定が必要です。", processingDivisionCode));
                _expVoyageNoBackColor = DefaultColor.ErrorColor;
            }
        }

        private void ValidateContainersAreRequired(string processingDivisionCode)
        {
            if (_mstContainerList.Count == 0)
                _errorMessages.Add(string.Format("業務区分 [{0}] では「コンテナ番号」の指定が必要です。", processingDivisionCode));
        }

        private void ValidateContainersAreNotRequired(string processingDivisionCode)
        {
            if (_mstContainerList.Count > 0)
                _errorMessages.Add($"業務区分 [{processingDivisionCode}] では「コンテナ番号」の指定は不要です。<br>[{string.Join("、<br>", _containerNoList.Take(10))}]");
        }

        private void ValidatContainerWithOneLandOrCostalTransportFlg(string processingDivisionCode)
        {
            if (_containerNosWithOneLandOrCostalTransportFlg.Count > 0)
                _errorMessages.Add($"業務区分 [{processingDivisionCode}] では「仮陸揚／沿岸輸送」のコンテナの指定は不要です。<br>[{string.Join("、<br>", _containerNosWithOneLandOrCostalTransportFlg.Take(10))}]");
        }

        private void ValidateWorkEndDt(string processingDivisionCode)
        {
            var lastYearDate = DateTime.Now.AddYears(-1);
            if (_n2027DataGridView.WorkEndDt == null || _n2027DataGridView.WorkEndDt < lastYearDate)
            {
                _errorMessages.Add(string.Format("業務区分 [{0}] では「船積年月日」の指定が必要です。", processingDivisionCode));
                _loadingDateBackColor = DefaultColor.ErrorColor;
            }
        }

        //現在未対応であるため、非活性
        //private void ValidateBerthCd(string processingDivisionCode)
        //{
        //    if (string.IsNullOrWhiteSpace(_n2027DataGridView.BerthName))
        //    {
        //        _errorMessages.Add(string.Format("業務区分[{0}] では「バースコード」の指定が必要です。", processingDivisionCode));
        //        _berthCdBackColor = DefaultColor.ErrorColor;
        //    }
        //}

        private void ValidateInputLdListNo(string processingDivisionCode)
        {
            if (string.IsNullOrWhiteSpace(_n2027DataGridView.LdListNo))
            {
                _errorMessages.Add(string.Format("業務区分 [{0}] では「提出番号」の指定が必要です。", processingDivisionCode));
                _submissionNumberBackColor = DefaultColor.ErrorColor;
            }
        }

        //現在未対応であるため、非活性
        //private void ValidateLdListNo()
        //{
        //    if (_containerNosWithoutLdListNo.Count > 0)
        //    {
        //        _errorMessages.Add($"「積コンテナリスト許可番号」が取得されていないコンテナが含まれています。<br>[{string.Join("、<br>", _containerNosWithoutLdListNo.Take(10))}]");
        //        _submissionNumberBackColor = DefaultColor.ErrorColor;
        //    }
        //}

        private void ValidateLdListNoWithoutOnceLandFlgAndCostalTransport()
        {
            if (_containerNosWithoutLdListNoAndOneLandOrCostalTransportFlg.Count > 0)
                _errorMessages.Add($"「積コンテナリスト許可番号」が取得されていないコンテナが含まれています。<br>[{string.Join("、<br>", _containerNosWithoutLdListNoAndOneLandOrCostalTransportFlg.Take(10))}]");
        }

        private void ValidateRegistrationNotRequiredWithOneLandOrCostalTransportFlg(string processingDivisionCode)
        {
            if (_containerNosWithOneLandOrCostalTransportFlg.Count > 0)
            {
                var containerNoList = new List<string>();
                foreach (var containerNo in _containerNosWithOneLandOrCostalTransportFlg)
                {
                    var container = _n2027DataGridView.ContainerInformationList
                        .FirstOrDefault(containerInfo => containerInfo.ContainerNo == containerNo);

                    if (string.IsNullOrWhiteSpace(container?.RegistrationNotRequired))
                        containerNoList.Add(containerNo);
                }

                if (containerNoList.Count > 0)
                    _errorMessages.Add($"業務区分 [{processingDivisionCode}] では「積コンテナ情報登録不要表示」に該当するコンテナについて入力が必要です。<br>Ｔ：仮陸揚／Ｘ：沿岸輸送、容器通関等<br>[{string.Join("、<br>", containerNoList.Take(10))}]");
            }
        }

        private void ValidateRegistrationNotRequired(string processingDivisionCode)
        {
            var containerNoList = new List<string>();
            foreach (var containerInfo in _n2027DataGridView.ContainerInformationList)
            {
                if (!string.IsNullOrWhiteSpace(containerInfo?.RegistrationNotRequired))
                    containerNoList.Add(containerInfo.ContainerNo);
            }

            if (containerNoList.Count > 0)
                _errorMessages.Add($"業務区分 [{processingDivisionCode}] では「積コンテナ情報登録不要表示」に該当するコンテナは選択できません。<br>[{string.Join("、<br>", containerNoList.Take(10))}]");
        }

        private void ValidateOvr()
        {
            if (!string.IsNullOrWhiteSpace(_n2027DataGridView.Ovr))
            {
                if (_n2027DataGridView.Ovr != "A" && _n2027DataGridView.Ovr != "B")
                {
                    _errorMessages.Add("「時間外執務要請識別」は[A]または[B]を入力してください。");
                    _ovrBackColor = DefaultColor.ErrorColor;
                }
            }
        }

        private void ResetInputItemBackColor()
        {
            _submissionNumberBackColor = DefaultColor.BackColor;
            _loadingDateBackColor = DefaultColor.BackColor;
            _callSignBackColor = DefaultColor.BackColor;
            _vesselNameBackColor = _n2027DataGridView.CallSign == "9999" ? DefaultColor.BackColor : DefaultColor.DisabledColor;
            _portCdBackColor = DefaultColor.BackColor;
            _expVoyageNoBackColor = DefaultColor.BackColor;
            _berthCdBackColor = DefaultColor.BackColor;
            _ovrBackColor = DefaultColor.BackColor;
        }

        private void SetDisableBackColor()
        {
            _submissionNumberBackColor = DefaultColor.DisabledColor;
            _loadingDateBackColor = DefaultColor.DisabledColor;
            _callSignBackColor = DefaultColor.DisabledColor;
            _vesselNameBackColor = DefaultColor.DisabledColor;
            _portCdBackColor = DefaultColor.DisabledColor;
            _expVoyageNoBackColor = DefaultColor.DisabledColor;
            _berthCdBackColor = DefaultColor.DisabledColor;
            _ovrBackColor = DefaultColor.DisabledColor;
        }

        public async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await CancelButtonCallBack.InvokeAsync();
                _showsConfirmationModal = false;
                _showsSavedMessageModal = false;
                _errorMessages.Clear();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void CloseConfirmationModalButton_OnClick()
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
                    _showsConfirmationModal = false;
                    _errorMessages.Clear();
                    _showsSavedMessageModal = false;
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

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (_n2027DataGridView.ProcessingDivision == PROCESS_DIVISION_SEVEN || _n2027DataGridView.ProcessingDivision == PROCESS_DIVISION_TEN)
                {
                    List<MstPermission> mstPermission = await MstPermissionQueryService.FetchByPortScheduleIdAndLdListNoAsync(PortScheduleId, _n2027DataGridView.LdListNo);

                    var mstContinerInfoIdList = mstPermission.Select(c => c?.ContainerInfoId).Where(id => id.HasValue).Select(id => id.Value).ToList();

                    var mstContainer = await MstContainerQueryService.FetchByContainerInfoIdListAndOperatorCdAsync(mstContinerInfoIdList, _operatorCd);

                    var naccsClr = _n2027DataGridView.ConvertToMstNaccsClr(_operatorCd);
                    PrepareDataForSave(ref naccsClr);
                    await ClrTransactionService.SaveClrAsync(naccsClr, mstContainer);
                }
                else
                {
                    var naccsContainerList = _n2027DataGridView.ContainerInformationList
                   .Where(container => !string.IsNullOrWhiteSpace(container.ContainerNo))
                   .Select(container => container.ConvertToMstNaccsContainer(_operatorCd))
                   .ToList();

                    var naccsClr = _n2027DataGridView.ConvertToMstNaccsClr(_operatorCd);
                    PrepareDataForSave(ref naccsClr, ref naccsContainerList);

                    await ClrTransactionService.SaveClrAsync(naccsClr, naccsContainerList, _mstContainerList);
                }

                _isSendBtnDisable = true;
                _isDisableItem = true;
                _isDisableVesselName = true;
                _showsSavedMessageModal = true;
                SetDisableBackColor();
                _exportDateTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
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

        public async Task CallSign_OnchangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _n2027DataGridView.CallSign = e.Value?.ToString();
                if (_n2027DataGridView.CallSign == "9999")
                {
                    _isDisableVesselName = false;
                    _vesselNameBackColor = DefaultColor.BackColor;
                }
                else
                {
                    _isDisableVesselName = true;
                    _vesselNameBackColor = DefaultColor.DisabledColor;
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

        public async Task ProcessRadioBtn_OnchangeAsync(string processCode)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                switch (processCode)
                {
                    //現在未対応であるため、非活性
                    //case PROCESS_ONE:
                    //        _n2027DataGridView.Lfd = PROCESS_ONE;
                    //        await NotDisplayCargoConvention();
                    //    break;

                    case PROCESS_TWO:
                        _n2027DataGridView.Lfd = PROCESS_TWO;
                        _n2027DataGridView.ProcessingDivision = "";
                        await NotDisplayCargoConvention();
                        break;

                    case PROCESS_THREE:
                        _n2027DataGridView.Lfd = PROCESS_THREE;
                        _n2027DataGridView.ProcessingDivision = PROCESS_DIVISION_NINE;
                        _n2027DataGridView.Knd = "E";
                        await DisplayCargoConvention();
                        break;

                    default:
                        _n2027DataGridView.Lfd = "";
                        break;
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        public async Task ProcessDivisionRadioBtn_OnchangeAsync(string processDivisionCode)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                switch (processDivisionCode)
                {
                    //現在未対応であるため、非活性
                    //case PROCESS_DIVISION_ONE:
                    //        _n2027DataGridView.Lfd = PROCESS_ONE;
                    //        _n2027DataGridView.ProcessingDivision = PROCESS_DIVISION_ONE;
                    //        _n2027DataGridView.Knd = "未";
                    //        await DisplayCargoConvention();
                    //    break;

                    //現在未対応であるため、非活性
                    //case PROCESS_DIVISION_TWO:
                    //        _n2027DataGridView.Lfd = PROCESS_ONE;
                    //        _n2027DataGridView.ProcessingDivision = PROCESS_DIVISION_TWO;
                    //        _n2027DataGridView.Knd = "E";
                    //        await DisplayCargoConvention();
                    //    break;

                    case PROCESS_DIVISION_THREE:
                        _n2027DataGridView.Lfd = PROCESS_TWO;
                        _n2027DataGridView.ProcessingDivision = PROCESS_DIVISION_THREE;
                        _n2027DataGridView.Knd = "9";
                        await NotDisplayCargoConvention();
                        break;

                    //現在未対応であるため、非活性
                    //case PROCESS_DIVISION_FOUR:
                    //        _n2027DataGridView.Lfd = PROCESS_TWO;
                    //        _n2027DataGridView.ProcessingDivision = PROCESS_DIVISION_FOUR;
                    //        _n2027DataGridView.Knd = "2";
                    //        await NotDisplayCargoConvention();
                    //    break;

                    //現在未対応であるため、非活性
                    //case PROCESS_DIVISION_FIVE:
                    //        _n2027DataGridView.Lfd = PROCESS_TWO;
                    //        _n2027DataGridView.ProcessingDivision = PROCESS_DIVISION_FIVE;
                    //        _n2027DataGridView.Knd = "3";
                    //        await NotDisplayCargoConvention();
                    //    break;

                    //現在未対応であるため、非活性
                    //case PROCESS_DIVISION_SIX:
                    //        _n2027DataGridView.Lfd = PROCESS_TWO;
                    //        _n2027DataGridView.ProcessingDivision = PROCESS_DIVISION_SIX;
                    //        _n2027DataGridView.Knd = "E";
                    //        await NotDisplayCargoConvention();
                    //    break;

                    case PROCESS_DIVISION_SEVEN:
                        _n2027DataGridView.Lfd = PROCESS_TWO;
                        _n2027DataGridView.ProcessingDivision = PROCESS_DIVISION_SEVEN;
                        _n2027DataGridView.Knd = "E";
                        await NotDisplayCargoConvention();
                        break;

                    //現在未対応であるため、非活性
                    //case PROCESS_DIVISION_EIGHT:
                    //        _n2027DataGridView.Lfd = PROCESS_THREE;
                    //        _n2027DataGridView.ProcessingDivision = PROCESS_DIVISION_EIGHT;
                    //        _n2027DataGridView.Knd = "未";
                    //        await DisplayCargoConvention();
                    //    break;

                    case PROCESS_DIVISION_NINE:
                        _n2027DataGridView.Lfd = PROCESS_THREE;
                        _n2027DataGridView.ProcessingDivision = PROCESS_DIVISION_NINE;
                        _n2027DataGridView.Knd = "E";
                        await DisplayCargoConvention();
                        break;

                    //現在未対応であるため、非活性
                    //case PROCESS_DIVISION_TEN:
                    //        _n2027DataGridView.Lfd = PROCESS_THREE;
                    //        _n2027DataGridView.ProcessingDivision = PROCESS_DIVISION_TEN;
                    //        _n2027DataGridView.Knd = "E";
                    //        await NotDisplayCargoConvention();
                    //    break;

                    default:
                        _n2027DataGridView.ProcessingDivision = "";
                        _n2027DataGridView.Knd = "";
                        await NotDisplayCargoConvention();
                        break;
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask<string?> FindBerthNameAsync(string berthCd)
        {
            var msmBerth = await MsmBerthsQueryService.FetchByNameAsync(berthCd);
            var berthName = msmBerth?.NaccsName?.Length > 5 ? msmBerth?.NaccsName?.Substring(0, 5) : msmBerth?.NaccsName;
            return berthName;
        }

        private async Task DisplayCargoConvention()
        {
            foreach (var containerInfo in _n2027DataGridView.ContainerInformationList)
            {
                if (!string.IsNullOrWhiteSpace(containerInfo.ContainerNo))
                    containerInfo.CargoConvention = "B";
            }

            await InvokeAsync(StateHasChanged);
        }

        private async Task NotDisplayCargoConvention()
        {
            foreach (var containerInfo in _n2027DataGridView.ContainerInformationList)
            {
                containerInfo.CargoConvention = "";
            }

            await InvokeAsync(StateHasChanged);
        }

        private void PrepareDataForSave(ref MstNaccsClr naccsClr)
        {
            switch (_n2027DataGridView.ProcessingDivision)
            {
                case PROCESS_DIVISION_SEVEN:
                    ClearCdtForSave(ref naccsClr);
                    ClearOtherDataForSave(ref naccsClr);
                    break;

                    //現在未対応であるため、非活性
                    //case PROCESS_DIVISION_TEN:
                    //    ClearLnoForSave(ref naccsClr);
                    //    ClearOvrForSave(ref naccsClr);
                    //    break;

            }
        }

        private void PrepareDataForSave(ref MstNaccsClr naccsClr, ref List<MstNaccsContainer> mstNaccsContainersList)
        {
            switch (_n2027DataGridView.ProcessingDivision)
            {
                //現在未対応であるため、非活性
                //case PROCESS_DIVISION_ONE:
                //    ClearKndForSave(ref naccsClr);
                //    ClearLnoForSave(ref naccsClr);
                //    break;

                //現在未対応であるため、非活性
                //case PROCESS_DIVISION_TWO:
                //    ClearLnoForSave(ref naccsClr);
                //    break;

                case PROCESS_DIVISION_THREE:
                    ClearLnoForSave(ref naccsClr);
                    ClearCdtForSave(ref naccsClr);
                    ClearOvrForSave(ref naccsClr);
                    ClearContainerDataForSaveOne(ref mstNaccsContainersList);
                    break;

                //現在未対応であるため、非活性
                //case PROCESS_DIVISION_FOUR:
                //    ClearCdtForSave(ref naccsClr);
                //    ClearOtherDataForSave(ref naccsClr);
                //    ClearOvrForSave(ref naccsClr);
                //    ClearContainerDataForSaveTwo(ref mstNaccsContainersList);
                //    break;

                //現在未対応であるため、非活性
                //case PROCESS_DIVISION_FIVE:
                //    ClearCdtForSave(ref naccsClr);
                //    ClearOtherDataForSave(ref naccsClr);
                //    ClearOvrForSave(ref naccsClr);
                //    ClearContainerDataForSaveOne(ref mstNaccsContainersList);
                //    ClearContainerDataForSaveThree(ref mstNaccsContainersList);
                //    break;

                //現在未対応であるため、非活性
                //case PROCESS_DIVISION_SIX:
                //    ClearLnoForSave(ref naccsClr);
                //    ClearCdtForSave(ref naccsClr);
                //    ClearContainerDataForSaveOne(ref mstNaccsContainersList);
                //    break;

                //現在未対応であるため、非活性
                //case PROCESS_DIVISION_EIGHT:
                //    ClearKndForSave(ref naccsClr);
                //    ClearLnoForSave(ref naccsClr);
                //    ClearOvrForSave(ref naccsClr);
                //    ClearContainerDataForSaveThree(ref mstNaccsContainersList);
                //    break;

                case PROCESS_DIVISION_NINE:
                    ClearLnoForSave(ref naccsClr);
                    ClearOvrForSave(ref naccsClr);
                    ClearContainerDataForSaveThree(ref mstNaccsContainersList);
                    break;

            }
        }

        //現在未対応であるため、非活性
        //private void ClearKndForSave(ref MstNaccsClr mstNaccsClr)
        //{
        //    mstNaccsClr.Knd = "";
        //}

        private void ClearLnoForSave(ref MstNaccsClr mstNaccsClr)
        {
            mstNaccsClr.Lno = null;
        }

        private void ClearCdtForSave(ref MstNaccsClr mstNaccsClr)
        {
            mstNaccsClr.Cdt = null;
        }

        private void ClearOvrForSave(ref MstNaccsClr mstNaccsClr)
        {
            mstNaccsClr.Ovr = null;
        }

        private void ClearOtherDataForSave(ref MstNaccsClr mstNaccsClr)
        {
            mstNaccsClr.Sen = null;
            mstNaccsClr.Sna = null;
            mstNaccsClr.Lpr = null;
            mstNaccsClr.Voy = null;
            mstNaccsClr.Brt = null;
        }

        private void ClearContainerDataForSaveOne(ref List<MstNaccsContainer> mstNaccsContainersList)
        {
            foreach (var containerInfo in mstNaccsContainersList)
            {
                containerInfo.Blk = null;
                containerInfo.Nol = null;
            }
        }

        //現在未対応であるため、非活性
        //private void ClearContainerDataForSaveTwo(ref List<MstNaccsContainer> mstNaccsContainersList)
        //{
        //    foreach (var containerInfo in mstNaccsContainersList)
        //    {
        //        containerInfo.Blk = null;
        //        containerInfo.Nol = null;
        //        containerInfo.Cmd = null;
        //    }
        //}

        private void ClearContainerDataForSaveThree(ref List<MstNaccsContainer> mstNaccsContainersList)
        {
            foreach (var containerInfo in mstNaccsContainersList)
            {
                containerInfo.Efg = null;
                containerInfo.Siz = null;
                containerInfo.Typ = null;
                containerInfo.Jpn = null;
                containerInfo.Cmd = null;
            }
        }
    }
}
