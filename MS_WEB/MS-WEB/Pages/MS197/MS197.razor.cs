using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;
using MudBlazor;

namespace MS_WEB.Pages.MS197
{
    public partial class MS197 : ComponentBase
    {
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS197> Logger { get; set; } = null!;
        [Inject]
        public IMstEirQueryService MstEirQueryService { get; set; } = null!;
        [Inject]
        public IMsmPrintersQueryService MsmPrintersQueryService { get; set; } = null!;
        [Inject]
        public IMstEirDamageQueryService MstEirDamageQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstEirPrintRequestTransactionService MstEirPrintRequestTransactionService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerDemagesQueryService MstContainerDemagesQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerDemageDetailsQueryService MstContainerDemageDetailsQueryService { get; set; } = null!;
        [Inject]
        ProtectedSessionStorage sessionStorage { get; set; }

        [Parameter]
        public string? ContainerNo { get; set; }
        [Parameter]
        public bool IsNewRecordAdd { get; set; } = false;
        [Parameter]
        public int GateInoutDiv { get; set; } = 1;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private HashSet<EirDataListItems> _selectedMstEirList = new();
        private List<EirDataListItems> _mstEirDataList = new();
        private List<MsmPrinter> _msmPrinterList = new();
        private List<MsmPrinter> _msmPrinterNoList = new();
        private List<MstEir> _mstEirList = new();
        private List<string> _errorMessages = new();

        private User _user = new();

        private string _userName = "";
        private string _operatorCd = "";
        private string _inputContainerNo = "";
        private string _inputContainerNoBackColor = DefaultColor.BackColor;
        private string _inputPrinterBackColor = DefaultColor.BackColor;
        private string _gateReceptDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _printerNo;
        private string _currentGate;

        private int _eirId = 0;

        private bool _showsErrorMessageModal = false;
        private bool _isDisabled = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsContainerDmgModal = false;
        private bool _showsLoadingIcon = false;
        private bool _isSearchBtnDisabled = false;

        private DateTime? _inputGateReceptDate;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SetUserInformationAsync();

                if (!string.IsNullOrWhiteSpace(ContainerNo))
                    _inputContainerNo = ContainerNo;

                _msmPrinterNoList = await MsmPrintersQueryService.FetchAllAsync();
                _isDisabled = true;

                if (IsNewRecordAdd)
                {
                    _msmPrinterList = _msmPrinterNoList.FindByBerthCdA1AndA2Async();
                    _isDisabled = false;
                }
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

        private async Task SearchBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ShowLoadingIcon();
                _isSearchBtnDisabled = true;

                ClearDisplayData();

                _inputContainerNo = _inputContainerNo.ToUpper();

                if (string.IsNullOrWhiteSpace(_inputContainerNo))
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._containerNoInputRequired);
                }
                else if (!_inputContainerNo.IsUpperCaseAndNumber())
                {
                    _inputContainerNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("「コンテナ番号」は半角英数字(大文字)で入力してください。");
                }

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;

                    return;
                }

                await LoadMstEirDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchBtnDisabled = false;
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask LoadMstEirDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (_inputGateReceptDate == null)
                    _mstEirList = await MstEirQueryService.FetchLatest10ByContainerNoAsync(_inputContainerNo);
                else
                    _mstEirList = await MstEirQueryService.FetchByContainerNoAndCreateDtAsync(_inputContainerNo, _inputGateReceptDate);

                if (_mstEirList.Count == 0) throw new DataNotFoundException();

                _mstEirDataList.Clear();

                foreach (var mstEir in _mstEirList)
                {
                    EirDataListItems eirDataListItems = new EirDataListItems(mstEir);

                    var mstEirDamageList = await MstEirDamageQueryService.FetchByEirIdAsync(mstEir.Id);
                    if (mstEirDamageList.Count > 0)
                        eirDataListItems.DamageFlag = true;

                    var mstPermission = new MstPermission();
                    if (mstEir.GateInoutDiv == 1)
                        mstPermission = await MstPermissionQueryService.FetchByContainerNoAndGateInReceptDateAsync(mstEir.ContainerNo, mstEir.GateInoutDt);
                    else if (mstEir.GateInoutDiv == 2)
                        mstPermission = await MstPermissionQueryService.FetchByContainerNoAndGateOutDateAsync(mstEir.ContainerNo, mstEir.GateInoutDt);

                    var mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(mstPermission?.ContainerInfoId ?? 0);

                    eirDataListItems.AsDryFlg = mstContainer?.AsDryFlg == 1 ? true : false;
                    eirDataListItems.Remarks = mstContainer?.Remarks;

                    _mstEirDataList.Add(eirDataListItems);
                }

                _selectedMstEirList.Add(_mstEirDataList.FirstOrDefault());

                await DisplayContainerBackColorAndPrintersAsync(_selectedMstEirList.FirstOrDefault());

                _isDisabled = false;
            }
            catch (DataNotFoundException)
            {
                _errorMessages.Add("EIRの印刷履歴はありません。");
                _showsErrorMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ClearDisplayData()
        {
            _errorMessages.Clear();
            _mstEirDataList.Clear();
            _selectedMstEirList.Clear();
            _inputContainerNoBackColor = DefaultColor.BackColor;
            _inputPrinterBackColor = DefaultColor.BackColor;
        }

        private async void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();
                _showsErrorMessageModal = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async void HandleDamageBtn_OnClickAsync(EirDataListItems eir)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _eirId = eir.EirId;
                _showsContainerDmgModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task GateReceptDate_OnChangeAsync(ChangeEventArgs e)
        {
            _gateReceptDateTextColor = DefaultColor.DateEmptyTextColor;
            _inputGateReceptDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _inputGateReceptDate = Convert.ToDateTime(e.Value);
            _gateReceptDateTextColor = DefaultColor.TextColor;
        }

        private async Task MstEirList_RowClickAsync(DataGridRowClickEventArgs<EirDataListItems> eir)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _selectedMstEirList.Clear();
                _selectedMstEirList.Add(eir.Item);

                await DisplayContainerBackColorAndPrintersAsync(eir.Item);

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task PrintBtn_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _inputPrinterBackColor = DefaultColor.BackColor;
                _errorMessages.Clear();

                if (string.IsNullOrWhiteSpace(_printerNo))
                {
                    _errorMessages.Add("プリンタが設定されていません。");
                    _inputPrinterBackColor = DefaultColor.ErrorColor;
                    _showsErrorMessageModal = true;
                    return;
                }

                if (IsNewRecordAdd)
                {
                    await CreateMstEirAndDamageDetailData(_inputContainerNo);
                    await LoadMstEirDataAsync();
                }

                var msmPrinter = _msmPrinterList.FindMsmPrinterByPrinterNoAsync(_printerNo);

                MstEirPrintRequest mstEirPrintRequest = new();
                mstEirPrintRequest.MsmPrinterId = msmPrinter.Id;
                mstEirPrintRequest.MstEirId = _selectedMstEirList.OrderByDescending(p => p.EirId).ToList().FirstOrDefault().EirId;
                await MstEirPrintRequestTransactionService.SaveEirPrintRequestAsync(mstEirPrintRequest);

                _showsSavedMessageModal = true;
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
                _showsSavedMessageModal = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private string GetSelectedEirDataListRowStyle(EirDataListItems eirData, int rowIndex)
        {
            return _selectedMstEirList.Contains(eirData) ? ListStyle.Row.Selected : "";
        }

        private string CurrentSelectedContainerCountLabel
           => $"{_selectedMstEirList.Count}/{_mstEirDataList.Count}";

        private async Task ChangeForPrinterNo(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (string.IsNullOrWhiteSpace(e.Value.ToString())) return;

                _printerNo = e.Value.ToString();

                await sessionStorage.SetAsync("PrinterNo" + _currentGate, _printerNo);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DisplayContainerBackColorAndPrintersAsync(EirDataListItems eirData)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                switch (eirData.ContainerSize)
                {
                    case "20":
                        _inputContainerNoBackColor = DefaultColor.ContainerSize20BackColor;
                        break;

                    case "40":
                        _inputContainerNoBackColor = DefaultColor.ContainerSize40BackColor;
                        break;

                    default:
                        _inputContainerNoBackColor = DefaultColor.BackColor;
                        break;
                }

                _msmPrinterList = _msmPrinterNoList.FindByBerthCdA1AndA2Async();

                if (string.IsNullOrWhiteSpace(_currentGate) || _currentGate != eirData.Gate)
                {
                    _currentGate = eirData.Gate;

                    var printerKey = "PrinterNo" + _currentGate;
                    var currentPrinterNo = await sessionStorage.GetAsync<string>(printerKey);

                    _printerNo = !string.IsNullOrWhiteSpace(currentPrinterNo.Value) ? currentPrinterNo.Value : _msmPrinterList?.Count == 1 ? _msmPrinterList?.FirstOrDefault()?.PrinterNo : "";
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ContainerNo_OnInputAsync(ChangeEventArgs e)
        {
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _inputContainerNo = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async ValueTask CreateMstEirAndDamageDetailData(string containerNo)
        {
            try
            {
                if (_selectedMstEirList?.FirstOrDefault() is not EirDataListItems beforeEirListItem)
                    return;

                if (_mstEirList.FirstOrDefault(e => e.Id == beforeEirListItem.EirId) is not MstEir beforeEir)
                    return;

                var mstPermission = new MstPermission();
                if (beforeEir.GateInoutDiv == 1)
                    mstPermission = await MstPermissionQueryService.FetchByContainerNoAndGateInReceptDateAsync(beforeEir.ContainerNo, beforeEir.GateInoutDt);
                else
                    mstPermission = await MstPermissionQueryService.FetchByContainerNoAndGateOutDateAsync(beforeEir.ContainerNo, beforeEir.GateInoutDt);

                var mstContainer = await MstContainerQueryService.FetchByContainerInfoIdAsync(mstPermission?.ContainerInfoId ?? 0);
                var msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(mstContainer.OperatorCd ?? _operatorCd);
                var mstPortSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(mstContainer.PortScheduleId, _operatorCd);
                var berthCd = FindBerthCd.GetBerthCdByContainerType(mstContainer?.ContainerType, mstPortSchedule);
                var gateUserCd = _operatorCd != "NA" ? berthCd : FindBerthCd.GetGateUserCd(_userName);

                var mstEir = new MstEir()
                {
                    ContainerNo = beforeEir.ContainerNo,
                    IsDeleted = false,
                    CreatedUser = _userName,
                    GateInoutDt = beforeEir.GateInoutDt,
                    CreatedDt = DateTime.Now,
                    FreightformCd = beforeEir.FreightformCd,
                    GateInoutDiv = beforeEir.GateInoutDiv,
                    PlacardNo = beforeEir.PlacardNo,
                    ReceptGateArea = gateUserCd,

                    OperatorNmJpn = msmOperator?.OperatorNmJpn ?? "",
                    ContainerSize = mstContainer.ContainerSize ?? "",
                    ContainerType = mstContainer.ContainerType ?? "",
                    ContainerHeight = mstContainer.ContainerHeight ?? "",
                    GrossWeight = mstContainer.GrossWeight,
                    ShippingCd = mstContainer.ShippingCd ?? "",
                    ShippingNmJpn = mstContainer.ShippingNmJpn ?? "",
                    Pod = mstContainer.Pod ?? "",
                    FinalDestinationCd = mstContainer.FinalDestinationCd ?? "",
                    PlaceOfArrivalNm = mstContainer.PlaceOfArrivalNm ?? "",
                    DrayNmJpn = mstContainer.DrayNmJpn ?? "",
                    Seal1 = !string.IsNullOrWhiteSpace(mstContainer.Reseal1) ? mstContainer.Reseal1.ToUpper() : !string.IsNullOrWhiteSpace(mstContainer.Seal1) ? mstContainer.Seal1.ToUpper() : "",
                    Seal2 = !string.IsNullOrWhiteSpace(mstContainer.Reseal2) ? mstContainer.Reseal2.ToUpper() : !string.IsNullOrWhiteSpace(mstContainer.Seal2) ? mstContainer.Seal2.ToUpper() : "",
                    Seal3 = !string.IsNullOrWhiteSpace(mstContainer.Reseal3) ? mstContainer.Reseal3.ToUpper() : !string.IsNullOrWhiteSpace(mstContainer.Seal3) ? mstContainer.Seal3.ToUpper() : "",
                    ReturnReplace = mstContainer.ReturnPreplace ?? "",
                    VentOpenRate = mstContainer.VentOpenRate.GetValueOrDefault(),
                    AmountOfVentilation = mstContainer.AmountOfVentilation ?? "",
                    SetReeferTemp = mstContainer.SetReeferTemp ?? "",
                    SetReeferUnitC = mstContainer.SetReeferUnit == 0 ? 1 : 0,
                    SetReeferUnitF = mstContainer.SetReeferUnit == 1 ? 1 : 0,
                    CurrentReeferTemp = mstContainer.CurrentReeferTemp ?? "",
                    CurrentReeferUnitC = mstContainer.CurrentReeferUnit == 0 ? 1 : 0,
                    CurrentReeferUnitF = mstContainer.CurrentReeferUnit == 1 ? 1 : 0,
                    VentilatorOpen = FindVentilatorStatus(mstContainer.VentOpenRate.GetValueOrDefault(), mstContainer.AmountOfVentilation, "OPEN"),
                    VentilatorClose = FindVentilatorStatus(mstContainer.VentOpenRate.GetValueOrDefault(), mstContainer.AmountOfVentilation, "CLOSE"),
                };

                if (mstContainer?.ImpOrExp == 1)
                {
                    var mstBl = mstContainer.Bls.FirstOrDefault(x => x.DeleteFlg == 0);

                    mstEir.CargoManagedNo = mstBl?.BlNo ?? "";
                    mstEir.CargoOwner = mstBl?.ShipperNm ?? "";
                    mstEir.VesselNmJpn = mstBl?.VesselNmJpn ?? "";
                    mstEir.VoyageNo = mstBl?.VoyageNo ?? "";
                }
                else if (mstContainer?.ImpOrExp == 2)
                {
                    var mstBooking = await MstBookingQueryService.FetchByBookingIdAndOperatorCdAsync(mstContainer.BookingId.GetValueOrDefault(), _operatorCd);

                    mstEir.CargoManagedNo = mstBooking?.BookingNo ?? "";
                    mstEir.CargoOwner = mstBooking?.ShipperNm ?? "";
                    mstEir.VesselNmJpn = mstBooking?.VesselNmJpn ?? "";
                    mstEir.VoyageNo = mstBooking?.VoyageNo ?? "";
                }
                else
                {
                    mstEir.CargoManagedNo = "";
                    mstEir.CargoOwner = "";
                    mstEir.VesselNmJpn = "";
                    mstEir.VoyageNo = "";
                }

                var containerDemageDetailsList = new List<MstContainerDamageDetail>();

                var containerDamage = await MstContainerDemagesQueryService.FetchByContainerNoAsync(mstEir.ContainerNo);

                if (containerDamage != null)
                    containerDemageDetailsList = await MstContainerDemageDetailsQueryService.FetchAllContainerListByContainerNoAsync(containerDamage.Id);

                await MstEirPrintRequestTransactionService.SaveEirAndDamageDetailAsync(mstEir, containerDemageDetailsList);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private int FindVentilatorStatus(int? ventOpenRate, string? amountOfVentilation, string status)
        {
            bool isVentOpenRateNull = !ventOpenRate.HasValue;
            bool isAmountNullOrEmpty = string.IsNullOrWhiteSpace(amountOfVentilation);

            if (isVentOpenRateNull && isAmountNullOrEmpty)
                return 0;

            int ventRate = ventOpenRate ?? 0;
            int amountOfVent = Convert.ToInt32(amountOfVentilation);

            if (status == "CLOSE" && (ventRate + amountOfVent == 0))
                return 1;

            if (status == "OPEN" && (ventRate + amountOfVent > 0))
                return 1;

            return 0;
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private string GetGridViewStyle => _mstEirDataList.Count > 5 ? "width : 1061px" : "";

        private string GetRemarksStyle => _mstEirDataList.Count > 5 ? "width: 199px;" : "width: 209px;";
    }
}
