using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;
using MudBlazor;
using System.Text;

namespace MS_WEB.Pages.MS016
{
    public partial class MS016 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS016;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IBookingDeleteTransaction BookingDeleteTransaction { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [Inject]
        public ILogger<MS016> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;
        [Parameter]
        public int PortScheduleId { get; set; } = 0;

        private User _user;
        private MsmOperator _operator = new();
        private VGMOutputList _csvHeader = new();
        private SpecialContainerListOutput _csvSpecialContainerHeader = new();
        private List<MsmVessel> _vessels = new();
        private List<MstPortschedule> _mstPortSchedules = new();
        private MstPortschedule _selectPortSchedule = new();
        private VesselVoyageListItem _selectVesselVoyageListItem = new();
        private IEnumerable<MsmTerminal> _terminals = null!;
        private List<BookingListItem> _bookingListItems = new();
        private List<BookingListItem> _selectBookingListItem = new();
        private List<BookingContainerListItem> _selectBookingContainerListItem = new();
        private List<BookingContainerListItem> _bookingContainerListItems = new();
        private List<VGMOutputList> _csvDataList = new();
        private List<SpecialContainerListOutput> _csvSpecialContainerList = new();
        private List<MstContainer> _specialContainerList = new();
        private List<string> _errorMessages = new();
        private BookingContainerListItem _bookingContiner = new();

        private string _userName = "";
        private string _operatorCd;
        private string _containerInfos;
        private string? _inputBookingNo = "";
        private string _inputVesselCdBackColor = "";
        private string _inputBookingNoBackColor = "";
        private const string COLORCODE_BLACK = "#000000";
        private const string COLORCODE_WHITE = "#ffffff";
        private const string PLACEHOLDER_COMBO = "選択してください";
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _standsByLoading = false;
        private bool _showsBookingCreateModal = false;
        private bool _showsBookingEditModal = false;
        private bool _ShowsContainerInfoUpdateModal = false;
        private bool _ShowsContainerHistoryUpdateModal = false;
        private bool _showsLoadingListRegistrationModal = false;
        private bool _showsLoadingIcon = false;
        private bool _isSearchProcess = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadDisplayDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private string GetSelectedBookingListItemRowStyle(BookingListItem bookingListItem, int rowIndex)
        {
            return _selectBookingListItem.Contains(bookingListItem) ? ListStyle.Row.Selected : "";
        }

        private string GetSelectedBookingContainerListRowStyle(BookingContainerListItem bookingContainer, int rowIndex)
        {
            return _selectBookingContainerListItem.Contains(bookingContainer) ? ListStyle.Row.Selected : "";
        }

        private Func<BookingListItem, string> _shippingCdCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColorShip) ? DefaultColor.TextColor : x.TextColorShip;
            var backColor = string.IsNullOrWhiteSpace(x.BackColorShip) ? DefaultColor.BackColor : x.BackColorShip;

            return $"color: {textColor}; background-color: {backColor};";
        };

        #region event
        private async Task BtnShowBookingInfoRegistScreen_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnShowBookingInfoRegistScreen_OnClickAsync));
            try
            {
                if (!VesselVoyage_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }
                _showsBookingCreateModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnShowBookingInfoRegistScreen_OnClickAsync));
        }

        private async Task BtnShowBookingInfoUpdateScreen_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnShowBookingInfoUpdateScreen_OnClickAsync));
            try
            {
                if (!VesselVoyage_IsSelected() || !BookingList_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }
                _showsBookingEditModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnShowBookingInfoUpdateScreen_OnClickAsync));
        }

        private async Task BtnShowContainerInfoAttrRegistScreen_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnShowContainerInfoAttrRegistScreen_OnClickAsync));
            try
            {
                if (!BookingContainerList_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                _ShowsContainerInfoUpdateModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnShowContainerInfoAttrRegistScreen_OnClickAsync));
        }

        private async Task BtnShowContainerInfoAttrUpdateScreen_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnShowContainerInfoAttrUpdateScreen_OnClickAsync));
            try
            {
                if (!BookingContainerList_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                if (_selectBookingContainerListItem.First().ContainerNo == null)
                {
                    _errorMessages.Add("「コンテナNo.」が指定されていません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                _ShowsContainerHistoryUpdateModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnShowContainerInfoAttrUpdateScreen_OnClickAsync));
        }

        private async Task BtnDownloadBookingList_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnDownloadBookingList_OnClickAsync));
            try
            {
                if (!VesselVoyage_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await DownloadBookingListAsync();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnDownloadBookingList_OnClickAsync));
        }

        private async Task BtnSpecialContainerList_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnSpecialContainerList_OnClickAsync));
            try
            {
                _errorMessages.Clear();

                if (!VesselVoyage_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await CreateSpecialContainerListAsync();
                if (!_specialContainerList.Any())
                {
                    _showsErrorMessageModal = true;
                    _errorMessages.Add("スペシャルコンテナの情報が存在しません。");
                    return;
                }

                await CreateSpecialContainerListForCsvAsync();
                CreateSpecialContainerListHeader();
                await DownloadSpecialContainerListAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnSpecialContainerList_OnClickAsync));
        }

        private void BtnLoadingListRegistScreen_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnLoadingListRegistScreen_OnClick));

            try
            {
                if (!VesselVoyage_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }
                _showsLoadingListRegistrationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(BtnLoadingListRegistScreen_OnClick));
        }

        private async ValueTask CreateSpecialContainerListAsync()
        {
            _specialContainerList.Clear();
            _specialContainerList = await MstContainerQueryService.FetchExportSpecialContainerAsync(PortScheduleId, _operatorCd);
        }

        private async ValueTask CreateSpecialContainerListForCsvAsync()
        {
            _csvSpecialContainerList.Clear();
            var mstPortSchedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
            var msmVessel = _vessels.Find(x => x.VesselCd == mstPortSchedule.VesselCd);

            if (msmVessel == null)
                msmVessel = new MsmVessel();

            foreach (var mstContainer in _specialContainerList)
            {
                var yotWorkResult = await YotWorkResultQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                var mstBooking = await MstBookingQueryService.FetchByBookingIdAsync(Convert.ToInt32(mstContainer.BookingId));
                var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(mstContainer.ContainerInfoId);
                var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstContainer.ShippingCd ?? "");

                if (yotWorkResult == null)
                    yotWorkResult = new YotWorkResult();

                if (mstBooking == null)
                    mstBooking = new MstBooking();

                if (mstPermission == null)
                    mstPermission = new MstPermission();

                var baseStatus = "E";
                var actualTimeofDepartureDate = "";
                var actualTimeofDepartureTime = "";
                var externalStowagePosition = "";
                var duplicateStowagePositionSequence = "";
                var externalYardLocation = "";
                var yardOutDate = "";
                var yardOutTime = "";
                var yardInDate = "";
                var yardInTime = "";
                var reDeliveryFlag = "";
                var yardOutXDate = "";
                var yardOutXTime = "";
                var inStackingYardCode = "";

                if (mstContainer.ImpOrExp == 1)
                    baseStatus = "I";

                if (mstContainer.ImpOrExp == 2)
                    baseStatus = "X";

                if (yotWorkResult.OperationCd == "DS")
                {
                    externalYardLocation = yotWorkResult.LocationTo;
                    yardInDate = yotWorkResult?.WorkEndDt?.ToString("yyyy/MM/dd") ?? "";
                    yardInTime = yotWorkResult?.WorkEndDt?.ToString("HH:m:ss") ?? "";
                }

                if (yotWorkResult.OperationCd == "LD")
                {
                    externalYardLocation = yotWorkResult.LocationFrom;
                    yardOutDate = yotWorkResult?.WorkEndDt?.ToString("yyyy/MM/dd") ?? "";
                    yardOutTime = yotWorkResult?.WorkEndDt?.ToString("HH:m:ss") ?? "";
                }

                if (!string.IsNullOrWhiteSpace(externalYardLocation))
                    inStackingYardCode = "RC2";

                var specialContainerListOutput = new SpecialContainerListOutput
                {
                    BaseStatus = baseStatus,
                    OutCycleVesselCode = msmVessel.VesselCd,
                    Callsign = msmVessel.CallSign ?? "",
                    TerminalVesselName = msmVessel.VesselNmJpn ?? "",
                    OutCycleVoyageNo = mstContainer.VoyageNo ?? "",
                    OutCycleCallingSequence = "0",
                    ActualTimeofDepartureDate = actualTimeofDepartureDate,
                    ActualTimeofDepartureTime = actualTimeofDepartureTime,
                    ContainerOperator = mstContainer.ShippingCd ?? "",
                    OperatorName = msmShippingLine?.ShippingNmEng ?? "",
                    StackingYardCode = mstContainer.YardLocation ?? "",
                    PlaceofReceipt = mstContainer.ReturnPlaceCd ?? "",
                    VesselDischargingPort1 = mstContainer.Pod ?? "",
                    PlaceofDelivery = mstContainer.Delivery ?? "",
                    ContainerNo = mstContainer.ContainerNo ?? "",
                    ContainerSize = mstContainer.ContainerSize ?? "",
                    ContainerType = mstContainer.ContainerType ?? "",
                    ContainerHeight = mstContainer.ContainerHeight ?? "",
                    FullEmpty = mstContainer.FreightformCd ?? "",
                    ContainerGrossWeight = mstContainer.GrossWeight.ToString() ?? "",
                    ContainerSealNo = mstContainer.Seal1 ?? "",
                    ExternalStowagePosition = externalStowagePosition ?? "",
                    DuplicateStowagePositionSequence = duplicateStowagePositionSequence,
                    ExternalYardLocation = externalYardLocation ?? "",
                    YardOutDate = yardOutDate,
                    YardOutTime = yardOutTime,
                    YardInDate = yardInDate,
                    YardInTime = yardInTime,
                    SetTemperature = GetSpecialContainerSetReeferTemp(mstContainer),
                    VentilationFlag = mstContainer.VentilatorOpeningDiv ?? "",
                    Imdg1 = mstContainer.DangerImdg1 ?? "",
                    Imdg2 = mstContainer.DangerImdg2 ?? "",
                    Imdg3 = mstContainer.DangerImdg3 ?? "",
                    UnNo1 = mstContainer.DangerUn1 ?? "",
                    UnNo2 = mstContainer.DangerUn2 ?? "",
                    UnNo3 = mstContainer.DangerUn3 ?? "",
                    OutofGaugeForward = mstContainer.OverLengthFront.ToString() ?? "",
                    OutofGaugeAfter = mstContainer.OverLengthAfter.ToString() ?? "",
                    OutofGaugeLeft = mstContainer.OverWideLeft.ToString() ?? "",
                    OutofGaugeRight = mstContainer.OverWideRight.ToString() ?? "",
                    OutofGaugeHeight = mstContainer.OverTop.ToString() ?? "",
                    ContainerRemarks = mstContainer.Remarks ?? "",
                    ReDeliveryFlag = reDeliveryFlag,
                    YardOutXDate = yardOutXDate,
                    YardOutXTime = yardOutXTime,
                    BookingNoMemo = mstBooking.BookingNo ?? "",
                    TsumiPermissionDate = mstPermission?.PermitDate?.ToString("yyyy/MM/dd") ?? "",
                    TsumiPermissionNo = mstPermission?.PermitNo ?? "",
                    LoadedDate = yotWorkResult?.WorkEndDt?.ToString("yyyy/MM/dd") ?? "",
                    LoadedDateTime = yotWorkResult?.WorkEndDt?.ToString("HH:m:ss") ?? "",
                    ShipperMemo = mstContainer.ShippingCd,
                    BookingRemark = mstBooking.Remarks ?? "",
                    InStackingYardCode = inStackingYardCode,
                    InStackingYardLocation = externalYardLocation ?? "",
                    SocFlg = mstContainer.IsSoc == true ? "Y" : "",
                    EmptyYardInDate = yotWorkResult?.WorkEndDt?.ToString("yyyy/MM/dd") ?? "",
                    EmptyYardInTime = yotWorkResult?.WorkEndDt?.ToString("HH:m:ss") ?? "",
                    Sd = !string.IsNullOrEmpty(mstContainer.RankCd) ? mstContainer.RankCd.Substring(0, 1) : "",
                };
                _csvSpecialContainerList.Add(specialContainerListOutput);
            }
        }

        private string GetSpecialContainerSetReeferTemp(MstContainer mstContainer)
        {
            //スペシャルコンテナリストの「Set Temperature」は、実入RFコンテナ(MstContainer.SetReeferTemp 値あり)のみ出力する
            if (mstContainer.IsFull() && !string.IsNullOrWhiteSpace(mstContainer.SetReeferTemp))
                return mstContainer.SetReeferTemp;

            return "";
        }

        private void CreateSpecialContainerListHeader()
        {
            _csvSpecialContainerHeader.BaseStatus = "Base Status";
            _csvSpecialContainerHeader.OutCycleVesselCode = "Out-Cycle Vessel Code";
            _csvSpecialContainerHeader.Callsign = "Callsign";
            _csvSpecialContainerHeader.TerminalVesselName = "Terminal Vessel Name";
            _csvSpecialContainerHeader.OutCycleVoyageNo = "Out-Cycle Voyage No";
            _csvSpecialContainerHeader.OutCycleCallingSequence = "Out-Cycle Calling Sequence";
            _csvSpecialContainerHeader.ActualTimeofDepartureDate = "Actual Time of Departure";
            _csvSpecialContainerHeader.ActualTimeofDepartureTime = "Actual Time of Departure(Time)";
            _csvSpecialContainerHeader.ContainerOperator = "Container Operator";
            _csvSpecialContainerHeader.OperatorName = "Operator Name";
            _csvSpecialContainerHeader.StackingYardCode = "Stacking Yard Code";
            _csvSpecialContainerHeader.PlaceofReceipt = "Place of Receipt";
            _csvSpecialContainerHeader.VesselDischargingPort1 = "Vessel Discharging Port-1";
            _csvSpecialContainerHeader.PlaceofDelivery = "Place of Delivery";
            _csvSpecialContainerHeader.ContainerNo = "Container No";
            _csvSpecialContainerHeader.ContainerSize = "Container Size";
            _csvSpecialContainerHeader.ContainerType = "Container Type";
            _csvSpecialContainerHeader.ContainerHeight = "Container Height";
            _csvSpecialContainerHeader.FullEmpty = "Full/Empty";
            _csvSpecialContainerHeader.ContainerGrossWeight = "Container Gross Weight";
            _csvSpecialContainerHeader.ContainerSealNo = "Container Seal No";
            _csvSpecialContainerHeader.ExternalStowagePosition = "External Stowage Position";
            _csvSpecialContainerHeader.DuplicateStowagePositionSequence = "Duplicate Stowage Position Sequence";
            _csvSpecialContainerHeader.ExternalYardLocation = "External Yard Location";
            _csvSpecialContainerHeader.YardOutDate = "Yard Out";
            _csvSpecialContainerHeader.YardOutTime = "Yard Out(Time)";
            _csvSpecialContainerHeader.YardInDate = "Yard-In";
            _csvSpecialContainerHeader.YardInTime = "Yard-In(Time)";
            _csvSpecialContainerHeader.SetTemperature = "Set Temperature";
            _csvSpecialContainerHeader.VentilationFlag = "Ventilation Flag";
            _csvSpecialContainerHeader.Imdg1 = "IMDG Class-1";
            _csvSpecialContainerHeader.Imdg2 = "IMDG Class-2";
            _csvSpecialContainerHeader.Imdg3 = "IMDG Class-3";
            _csvSpecialContainerHeader.UnNo1 = "UN No-1";
            _csvSpecialContainerHeader.UnNo2 = "UN No-2";
            _csvSpecialContainerHeader.UnNo3 = "UN No-3";
            _csvSpecialContainerHeader.OutofGaugeForward = "Out of Gauge(Forward)";
            _csvSpecialContainerHeader.OutofGaugeAfter = "Out of Gauge(After)";
            _csvSpecialContainerHeader.OutofGaugeLeft = "Out of Gauge(Left)";
            _csvSpecialContainerHeader.OutofGaugeRight = "Out of Gauge(Right)";
            _csvSpecialContainerHeader.OutofGaugeHeight = "Out of Gauge(Height)";
            _csvSpecialContainerHeader.ContainerRemarks = "Container Remarks";
            _csvSpecialContainerHeader.ReDeliveryFlag = "ReDelivery Flag";
            _csvSpecialContainerHeader.YardOutXDate = "Yard-Out(X)";
            _csvSpecialContainerHeader.YardOutXTime = "Yard-Out(X) Time";
            _csvSpecialContainerHeader.BookingNoMemo = "Booking No Memo";
            _csvSpecialContainerHeader.TsumiPermissionDate = "Tsumi Permission Date";
            _csvSpecialContainerHeader.TsumiPermissionNo = "Tsumi Permission No";
            _csvSpecialContainerHeader.LoadedDate = "Loaded Date";
            _csvSpecialContainerHeader.LoadedDateTime = "Loaded Date(Time)";
            _csvSpecialContainerHeader.ShipperMemo = "Shipper Memo";
            _csvSpecialContainerHeader.BookingRemark = "Booking Remark";
            _csvSpecialContainerHeader.InStackingYardCode = "In Stacking Yard Code";
            _csvSpecialContainerHeader.InStackingYardLocation = "In Stacking Yard Location";
            _csvSpecialContainerHeader.SocFlg = "SOC Flag";
            _csvSpecialContainerHeader.EmptyYardInDate = "Empty Yard In Date";
            _csvSpecialContainerHeader.EmptyYardInTime = "Empty Yard In Time";
            _csvSpecialContainerHeader.Sd = "SD";

            _csvSpecialContainerList.Insert(0, _csvSpecialContainerHeader);
        }

        private async ValueTask DownloadSpecialContainerListAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DownloadSpecialContainerListAsync));
            try
            {
                using var memoryStream = new MemoryStream();
                using var fileStream = new StreamWriter(memoryStream, Encoding.UTF8);

                foreach (var csvData in _csvSpecialContainerList)
                {
                    IEnumerable<string> values = csvData.GetType().GetProperties()
                        .Select(p => "\"" + p.GetValue(csvData)?.ToString() + "\"" ?? "");
                    fileStream.WriteLine(string.Join(',', values));
                }

                fileStream.Flush();
                memoryStream.Position = 0;

                var fileName = "スペシャルコンテナリスト.csv";
                await FileDownloader.DownloadAsync(memoryStream, fileName);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DownloadSpecialContainerListAsync));
        }

        private async Task BtnVgmOutput_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnVgmOutput_OnClickAsync));
            try
            {
                _csvDataList.Clear();

                if (!VesselVoyage_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                if (!_bookingListItems.Any())
                {
                    _errorMessages.Add("Booking情報が存在しません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                await CreateContainerListForCsvAsync();
                CreateHeaderForCsv();
                await DownloadCsvFileAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnVgmOutput_OnClickAsync));
        }

        private async ValueTask DownloadCsvFileAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DownloadCsvFileAsync));
            try
            {
                using (MemoryStream memoryStream = new())
                {
                    using (StreamWriter fileStream = new(memoryStream, Encoding.UTF8))
                    {
                        foreach (var csvData in _csvDataList)
                        {
                            IEnumerable<string> values = csvData.GetType().GetProperties()
                            .Select(p => "\"" + p.GetValue(csvData)?.ToString() + "\"" ?? "");
                            fileStream.WriteLine(string.Join(',', values));
                        }

                        fileStream.Flush();
                        memoryStream.Position = 0;

                        var fileName = "VGMList.csv";
                        await FileDownloader.DownloadAsync(memoryStream, fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DownloadCsvFileAsync));
        }

        private void CreateHeaderForCsv()
        {
            _csvHeader.ContainerNo = "コンテナNo.";
            _csvHeader.BookingNo = "Booking No.";
            _csvHeader.VGM_GrossWeight = "Verified Gross Mass";
            _csvHeader.KGS = "VGM Unit";

            _csvDataList.Insert(0, _csvHeader);
        }

        private async ValueTask CreateContainerListForCsvAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateContainerListForCsvAsync));
            try
            {
                foreach (var booking in _bookingListItems)
                {
                    var mstContainers = await MstContainerQueryService.FetchInManagementByBookingIdAsync(booking.BookingId);

                    foreach (var container in mstContainers)
                    {
                        VGMOutputList vgmData = new();
                        vgmData.ContainerNo = Convert.ToString(container.ContainerNo);
                        vgmData.BookingNo = Convert.ToString(booking.BookingNo);
                        vgmData.VGM_GrossWeight = !container.GrossWeight.HasValue ? "" : $"{container.GrossWeight}";
                        vgmData.KGS = "KGS";

                        _csvDataList.Add(vgmData);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateContainerListForCsvAsync));
        }

        private async Task VesselVoyageSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VesselVoyageSelectBox_OnChange));
            try
            {
                if (!int.TryParse(e?.Value?.ToString(), out int value))
                    return;

                PortScheduleId = value;
                await SelectPortScheduleAsync(value);
                ClearDisplayList();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(VesselVoyageSelectBox_OnChange));
        }

        private async Task BtnSearch_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (_isSearchProcess) return;
                _isSearchProcess = true;

                ShowLoadingIcon();

                ValidateSearchSettings();
                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                ClearDisplayList();
                await SearchBookingListAsync();
            }
            catch (DataNotFoundException ex)
            {
                ClearDisplayList();
                _errorMessages.Add(ErrorMessage._searchBookingNotFound);
                _showsErrorMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchProcess = false;
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async void BookingListItem_RowClickAsync(DataGridRowClickEventArgs<BookingListItem> selectedRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(BookingListItem_RowClickAsync));
            try
            {
                BookingListItem previousItem = _selectBookingListItem.FirstOrDefault();
                if (previousItem is not null && selectedRow.Item.Equals(previousItem))
                {
                    _selectBookingListItem = new();
                    _bookingContainerListItems = new();
                }
                else
                {
                    _selectBookingListItem.Clear();
                    _selectBookingListItem.Add(selectedRow.Item);
                    await SetContainerListAsync();
                }
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BookingListItem_RowClickAsync));
        }
        private async void BookingContainerListItem_RowClickAsync(DataGridRowClickEventArgs<BookingContainerListItem> selectedRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(BookingContainerListItem_RowClickAsync));
            try
            {
                BookingContainerListItem previousItem = _selectBookingContainerListItem.FirstOrDefault();
                if (previousItem is not null && selectedRow.Item.Equals(previousItem))
                {
                    _selectBookingContainerListItem = new();
                }
                else
                {
                    _bookingContiner = selectedRow.Item;
                    _selectBookingContainerListItem.Clear();
                    _selectBookingContainerListItem.Add(selectedRow.Item);
                }
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BookingContainerListItem_RowClickAsync));
        }
        private async Task BtnRemove_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnRemove_OnClickAsync));
            try
            {
                if (!BookingList_IsSelected())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                if (await YotWorkResultQueryService.ContainsBookingContainerWorkResults(_bookingContainerListItems, _operatorCd))
                {
                    _errorMessages.Add("既に作業実績があるため、削除できません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnRemove_OnClickAsync));
        }

        public async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                await BookingDeleteTransaction.ExecuteAsync(_selectBookingListItem.First(), _userName);
                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
                _standsByLoading = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        public async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                if (_standsByLoading)
                {
                    await ReloadDisplayDataAsync();
                }
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsErrorMessageModal = false;
                    _showsSavedMessageModal = false;
                    _standsByLoading = false;
                });
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }


        #endregion
        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await AuthenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private bool VesselVoyage_IsSelected()
        {
            _errorMessages.Clear();

            if (_selectPortSchedule.PortScheduleId == 0)
            {
                _inputVesselCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「本船」が選択されていません。");
                return false;
            }

            return true;
        }

        private bool BookingList_IsSelected()
        {
            _errorMessages.Clear();
            if (_selectBookingListItem.Any()) return true;

            _errorMessages.Add("「Booking」が選択されていません。");
            return false;
        }

        private bool BookingContainerList_IsSelected()
        {
            _errorMessages.Clear();
            if (_selectBookingContainerListItem.Any()) return true;

            _errorMessages.Add("「コンテナ」が選択されていません。");
            return false;
        }

        private async ValueTask SetBookingListAsync()
        {
            //Booking　No.のみで検索した場合
            if (!string.IsNullOrWhiteSpace(_inputBookingNo))
            {
                PortScheduleId = await FindPortScheduleIdByBookingNoAsync();
            }

            await SelectPortScheduleAsync(PortScheduleId);

            var bookings = new List<MstBooking>();

            if (!string.IsNullOrWhiteSpace(_inputBookingNo))
                bookings = await MstBookingQueryService.FetchByBookingNoAndOperatorCdsync(_inputBookingNo, _operatorCd);
            else if (PortScheduleId != 0)
                bookings = await MstBookingQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);

            _bookingListItems = new List<BookingListItem>();

            foreach (var mstBooking in bookings)
            {
                var mstContainers = _selectVesselVoyageListItem.Containers.FindByBookingId(mstBooking.BookingId);
                var msmShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstBooking.ShippingCd ?? "");

                var item = new BookingListItem
                {
                    PortScheduleId = mstBooking.PortScheduleId,
                    BookingId = mstBooking.BookingId,
                    BookingNo = mstBooking.BookingNo,
                    ConsigneeNm = mstBooking.ConsigneeNm,
                    Pot = mstBooking.Pot,
                    Pod = mstBooking.Pod,
                    Por = mstBooking.Por,
                    Pol = mstBooking.Pol,
                    FinalDestinationCd = mstBooking.FinalDestinationCd,
                    ForwarderNm = mstBooking.ForwarderNm,
                    CommodityNmJpn = mstBooking.CommodityNmJpn,
                    LdServiceCd = mstBooking.LdServiceCd,
                    DsServiceCd = mstBooking.DsServiceCd,
                    Remarks = mstBooking.Remarks,
                    ShippingCd = mstBooking.ShippingCd,
                    VesselCd = mstBooking.VesselCd,
                    VoyageNo = mstBooking.VoyageNo,
                    FreightformCd = mstBooking.FreightformCd,
                    UpdateDt = mstBooking.UpdateDt,
                    DisplayQuantity = mstContainers?.Count() ?? 0,
                    ContainerInfoId = mstContainers?.FirstOrDefault()?.ContainerInfoId,
                    ContainerNo = mstContainers?.FirstOrDefault()?.ContainerNo,
                    BackColorShip = msmShippingLine?.BackColor,
                    TextColorShip = msmShippingLine?.TextColor,
                };
                _bookingListItems.Add(item);
            }

            if (!string.IsNullOrWhiteSpace(_inputBookingNo))
            {
                var selectedBooking = _bookingListItems.SingleOrDefault(b => b.BookingNo == _inputBookingNo);
                if (selectedBooking is null) throw new DataNotFoundException();
                _selectBookingListItem.Add(selectedBooking);
            }

            _bookingListItems = _bookingListItems
                .OrderBy(b => b.ShippingCd)
                .ThenBy(b => b.BookingNo)
                .ToList();
        }

        private async ValueTask SetContainerListAsync()
        {
            _bookingContainerListItems = new List<BookingContainerListItem>();
            _selectBookingContainerListItem = new List<BookingContainerListItem>();

            if (_selectBookingListItem.Count == 0) return;
            var selectBooking = _selectBookingListItem.FirstOrDefault();
            var mstContainers = _selectVesselVoyageListItem.Containers.FindByBookingId(selectBooking.BookingId);

            foreach (var mstContainer in mstContainers)
            {
                var permission = await MstPermissionQueryService.FetchExportPermissionAsync(mstContainer);
                var yotWorkResults = await YotWorkResultQueryService.FetchYotWorkResultsByContainerInfoIdAsync(mstContainer.ContainerInfoId);

                var item = new BookingContainerListItem
                {
                    ContainerInfoId = mstContainer.ContainerInfoId,
                    ContainerNo = mstContainer.ContainerNo,
                    ContainerSize = mstContainer.ContainerSize,
                    ContainerType = mstContainer.ContainerType,
                    VanFlg = mstContainer.VanFlg.GetValueOrDefault() == 1,
                    YardLocation = mstContainer.YardLocation,
                    CarrierJp = mstContainer.CarrierJp,
                    Movement = mstContainer.Movement,
                    PreviousTerminalCd = yotWorkResults?.FirstOrDefault()?.PreviousTerminalCd,
                    Seal1 = mstContainer.Seal1,
                    BookingId = mstContainer.BookingId,
                    DangerImdgFlg = !string.IsNullOrWhiteSpace(mstContainer.DangerImdg1 + mstContainer.DangerImdg2),
                    CurrentReeferTempFlg = !string.IsNullOrWhiteSpace(mstContainer.CurrentReeferTemp),
                    DisplayGrossWeight = $"{(mstContainer.GrossWeight)}",
                    PickDt = permission?.PickDt?.ToString("yyyy/MM/dd") ?? "",
                    GateOutDate = yotWorkResults?.FirstOrDefault(t => t.OperationCd == OperationCode._vanOut)?.WorkEndDt?.ToString("yyyy/MM/dd") ?? "",
                    GateInDate = yotWorkResults?.FirstOrDefault(t => t.OperationCd == OperationCode._exportIn)?.WorkEndDt?.ToString("yyyy/MM/dd") ?? "",
                    PickupPlaceCdName = _terminals.FirstOrDefault(t => t.TerminalCd == mstContainer.PickupPlaceCd && t.TerminalType == 2)?.TerminalNmJpn,
                    ReturnPlaceCdName = _terminals.FirstOrDefault(t => t.TerminalCd == mstContainer.ReturnPlaceCd && t.TerminalType == 1)?.TerminalNmJpn,
                };
                _bookingContainerListItems.Add(item);
            }

            _bookingContainerListItems = _bookingContainerListItems
                .OrderBy(b => b.ShippingCd)
                .ThenBy(b => b.ContainerNo)
                .ToList();
        }

        private async ValueTask LoadDisplayDataAsync()
        {
            _operator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_operatorCd);
            _vessels = await MsmVesselQueryService.FetchAllAsync();
            _terminals = await MsmTerminalQueryService.FetchAllAsync();
            _mstPortSchedules = await CreatePortSchedulesAsync();
            _mstPortSchedules = _mstPortSchedules
                .OrderBy(p => p.VesselCd)
                .ThenBy(p => p.ExpVoyageNo)
                .ToList();

            if (PortScheduleId > 0)
            {
                _selectPortSchedule = _mstPortSchedules.Find(v => v.PortScheduleId == PortScheduleId);
                await SelectPortScheduleAsync(PortScheduleId);
            }
        }

        private async ValueTask SelectPortScheduleAsync(int portScheduleId)
        {
            _selectPortSchedule = _mstPortSchedules.Find(v => v.PortScheduleId == portScheduleId) ?? new();
            if (_selectPortSchedule != null)
            {
                var vessel = _vessels.Find(x => x.VesselCd == (_selectPortSchedule.VesselCd ?? ""));
                var blIdList = await MstBlQueryService.FetchBlIdListBySecondVesselCdAndSecondVoyageNoAsync(_selectPortSchedule.VesselCd, _selectPortSchedule.ExpVoyageNo);

                var bookingId = 0;

                if (!string.IsNullOrWhiteSpace(_inputBookingNo))
                    bookingId = await MstBookingQueryService.FetchByBookingIdDescAsync(_inputBookingNo);

                var containers = await MstContainerQueryService.FetchExportAndTranshipVesselAsync(_selectPortSchedule.PortScheduleId, _operatorCd, bookingId);

                _selectVesselVoyageListItem = new VesselVoyageListItem(_selectPortSchedule, vessel, _operator, containers);
            }
        }

        private async ValueTask<List<MstPortschedule>> CreatePortSchedulesAsync()
        {
            var portSchedules = await MstPortscheduleQueryService.FetchExportPortscheduleAsync(_operatorCd);
            portSchedules = portSchedules.FindByEtaFrontRear3MonthsBetween();

            portSchedules = portSchedules
                .OrderBy(p => p.VesselCd)
                .ThenBy(b => b.ExpVoyageNo)
                .ToList();

            return portSchedules;
        }

        private async ValueTask SearchBookingListAsync()
        {
            await SetBookingListAsync();

            if (_selectBookingListItem.Any())
                await SetContainerListAsync();

            if (!_bookingListItems.Any()) throw new DataNotFoundException();
        }

        private async ValueTask<int> FindPortScheduleIdByBookingNoAsync()
        {
            var bookings = await MstBookingQueryService.FetchByBookingNoAndOperatorCdsync(_inputBookingNo, _operatorCd);
            if (!bookings.Any()) throw new DataNotFoundException();

            var portScheduleIdList = bookings.FindPortscheduleIdList();
            var porstScheduleList = await MstPortscheduleQueryService.FetchByPortscheduleIdListAsync(portScheduleIdList);

            var currentDateTime = DateTime.Now;
            var mstPorstSchedule = porstScheduleList.FindFuturePortScheduleByEta(currentDateTime);

            if (mstPorstSchedule == null)
                mstPorstSchedule = porstScheduleList.FindPastPortScheduleByEta(currentDateTime);

            PortScheduleId = mstPorstSchedule.PortScheduleId;
            _selectPortSchedule = _mstPortSchedules.Find(v => v.PortScheduleId == PortScheduleId);

            return mstPorstSchedule.PortScheduleId;
        }

        private async ValueTask DownloadBookingListAsync()
        {
            var csvDataList = new List<CSVBookingList> { CSVBookingList.GenerateHeader, };
            var now = DateTime.Now.ToString("yyyy/MM/dd");
            var containers = _selectVesselVoyageListItem.Containers;

            foreach (var container in containers)
            {
                var booking = await MstBookingQueryService.FetchByBookingIdAsync(container.BookingId ?? 0);

                csvDataList.Add(new(
                    DownloadDate: now,
                    // TODO VesselNmJpnだと空欄が多いが、VesselCdでなくて良いか？
                    VesselNm: booking?.VesselNmJpn ?? "",
                    VoyageNo: booking?.VoyageNo ?? "",
                    Eta: _selectVesselVoyageListItem?.Eta == null ? "" : $"{_selectVesselVoyageListItem.Eta:yyyy/MM/dd}",
                    Etd: _selectVesselVoyageListItem?.Etd == null ? "" : $"{_selectVesselVoyageListItem.Etd:yyyy/MM/dd}",
                    CyCutDate: _selectVesselVoyageListItem?.CyCutDate == null ? "" : $"{_selectVesselVoyageListItem.CyCutDate:yyyy/MM/dd}",
                    ShippingCd: booking?.ShippingCd ?? "",
                    BookingNo: booking?.BookingNo ?? "",
                    FreightformCd: booking?.FreightformCd ?? "",
                    ConsigneeNm: booking?.ConsigneeNm ?? "",
                    CommodityNmJpn: booking?.CommodityNmJpn ?? "",
                    LdServiceCd: booking?.LdServiceCd ?? "",
                    ForwarderNm: booking?.ForwarderNm ?? "",
                    Por: booking?.Por ?? "",
                    Pol: booking?.Pol ?? "",
                    Pot: booking?.Pot ?? "",
                    Pod: booking?.Pod ?? "",
                    FinalDestinationCd: booking?.FinalDestinationCd ?? "",
                    Remarks: booking?.Remarks ?? "",
                    ContainerNo: container.ContainerNo ?? "",
                    ContainerSize: container.ContainerSize ?? "",
                    ContainerType: container.ContainerType ?? "",
                    ContainerHeight: container.ContainerHeight ?? ""
                ));
            }
            await DownloadCsvFileAsync(csvDataList, "BookingList.csv");
        }

        private async ValueTask DownloadCsvFileAsync(IEnumerable<CSVBookingList> csvDataList, string fileName)
        {
            using var memoryStream = new MemoryStream();
            using var fileStream = new StreamWriter(memoryStream, Encoding.UTF8);

            foreach (var csvData in csvDataList)
            {
                IEnumerable<string> values = csvData.GetType().GetProperties()
                    .Select(p => "\"" + p.GetValue(csvData)?.ToString() + "\"" ?? "");
                fileStream.WriteLine(string.Join(',', values));
            }

            fileStream.Flush();
            memoryStream.Position = 0;
            await FileDownloader.DownloadAsync(memoryStream, fileName);
        }

        private static string ShowVesselVoyage(MstPortschedule? item)
            => (item?.VesselCd is null || item.ExpVoyageNo is null) ? PLACEHOLDER_COMBO : item.VesselCd + " / " + item.ExpVoyageNo;

        private async ValueTask ReloadDisplayDataAsync()
        {
            await LoadDisplayDataAsync();
            await SearchBookingListAsync();
            await SetContainerListAsync();
            await InvokeAsync(StateHasChanged);
        }

        private void ClearDisplayList()
        {
            _bookingListItems = new();
            _selectBookingListItem = new();
            _bookingContainerListItems = new();
            _selectBookingListItem.Clear();
            _selectBookingContainerListItem.Clear();
        }

        private void ValidateSearchSettings()
        {
            _errorMessages.Clear();

            if (_selectPortSchedule.PortScheduleId == 0 && string.IsNullOrWhiteSpace(_inputBookingNo))
            {
                _inputVesselCdBackColor = DefaultColor.ErrorColor;
                _inputBookingNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「本船」を選択、もしくは[Booking No.]を入力してください。");
            }
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add(ErrorMessage._unexpectedException);
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private async Task EnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(EnterKey_OnKeyUpAsync));

            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                if (_isSearchProcess) return;
                _isSearchProcess = true;

                ShowLoadingIcon();

                ValidateSearchSettings();
                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                ClearDisplayList();
                await SearchBookingListAsync();

                if (_errorMessages.Any())
                    return;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchProcess = false;
            }
            Logger.WriteMethodFinished(_userName, nameof(EnterKey_OnKeyUpAsync));
        }
    }
}
