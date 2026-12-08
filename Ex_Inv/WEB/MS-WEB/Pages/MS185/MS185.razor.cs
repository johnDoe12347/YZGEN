using Microsoft.AspNetCore.Components;
using MS_WEB.Services.Interfaces;
using MS_WEB.Data;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared;
using System.Text;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.Exceptions;
using Csv;

namespace MS_WEB.Pages.MS185
{
    public partial class MS185 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS185;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmDetensionSettingsQueryService MsmDetensionSettingsQueryService { get; set; } = null!;
        [Inject]
        public IMsmEdiCostQueryService MsmEdiCostQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        [Inject]
        public IYotYardQueryService YotYardQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonChangeQueryService MsmCommonChangeQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMsmHolidayQueryService MsmHolidayQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS185> Logger { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private User _user = new();
        private SearchSettings _searchSettings = new();

        private List<MsmVessel> _msmVesselList = new();
        private List<MstPortschedule> _mstPortScheduleList = new();
        private List<MstPortschedule> _mstPortScheduleListForVesselCd = new();
        private List<MstPortschedule> _portScheduleList = new();
        private List<MsmCommonChange> _msmCommonChangeList = new();
        private List<EDIListForCsv> _ediListForCsv = new();
        private List<string> _errorMessageList = new();

        //初期表示はTerminal Chargeを☑
        private int _csvOutputMode = 1;
        private string _operatorCd = "";
        private string _userName = "";
        private string _vesselCdBackColor = "";
        private string _importVoyBackColor = "";
        private string _exportVoyBackColor = "";
        private string _periodFromDateBackColor = DefaultColor.BackColor;
        private string _periodToDateBackColor = DefaultColor.BackColor;
        private string _vendorCdBackColor = "";
        private string _invoiceIdBackColor = "";
        private string _invoiceDateBackColor = DefaultColor.BackColor;
        private string _invoiceCurrencyBackColor = "";
        private string _portTerminalDeportBackColor = "";
        private bool _isExtraWork = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
        }

        private async ValueTask SetUserInfomationAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SetUserInfomationAsync));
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
            Logger.WriteMethodFinished(_userName, nameof(SetUserInfomationAsync));
        }

        private async ValueTask CreateDisplayDataAsync()
        {
            _portScheduleList = await MstPortscheduleQueryService.FetchAllAsync();
            _msmCommonChangeList = await MsmCommonChangeQueryService.FetchAllAsync();
            _msmVesselList = await MsmVesselQueryService.FetchAllAsync();

            var mstContainerList = await MstContainerQueryService.FetchAllByShippingCdAsync();
            var mstPortScheduleIdList = mstContainerList.DistinctByPortScheduleId();
            var mstPortScheduleListForVesselCd = await MstPortscheduleQueryService.FetchByPortscheduleIdListAsync(mstPortScheduleIdList);
            _mstPortScheduleListForVesselCd = mstPortScheduleListForVesselCd.OrderByVesselCd();

            _searchSettings.VendorCode = "JPSUI";
            _searchSettings.InvoiceDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-1);
            _searchSettings.InvoiceCurrency = "JPY";
            _searchSettings.PortTerminalDeport = "JPUKB";
        }

        private async Task VesselCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VesselCdSelectBox_OnChange));
            try
            {
                _mstPortScheduleList.Clear();
                _searchSettings.ImportVoy = "";
                _searchSettings.ExportVoy = "";

                if (e?.Value?.ToString() is not string value) return;

                _searchSettings.VesselCode = e.Value.ToString();
                _mstPortScheduleList = await MstPortscheduleQueryService.FetchImpAndExpVoyageNoAsync(e.Value.ToString());

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(VesselCdSelectBox_OnChange));
        }

        private void ImportVoyageSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ImportVoyageSelectBox_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;

                _searchSettings.ImportVoy = e.Value.ToString();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ImportVoyageSelectBox_OnChange));
        }

        private void ExportVoyageSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ExportVoyageSelectBox_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;

                _searchSettings.ExportVoy = e.Value.ToString();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ExportVoyageSelectBox_OnChange));
        }

        private void BillingStatementTypeRadioButton_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _csvOutputMode = Convert.ToInt32(e?.Value);

                if (_csvOutputMode != 1)
                    _isExtraWork = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task OutputCsvButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                ValidateSearchSettings();
                if (_errorMessageList.Any()) return;

                await CreatEdiListForCsvAsync();
                await DownloadCsvFileAsync();
            }
            catch (DataNotFoundException ex)
            {
                _errorMessageList.Add("出力対象のコンテナがありませんでした。");
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private void CloseModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _errorMessageList.Clear();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private void ValidateSearchSettings()
        {
            ResetInputError();

            //出力モードごとに選択条件が異なる
            if (IsTerminalChargeMode() || IsRefMonitoringMode() || IsTruckEmptyMode())
            {
                ValidateVesselCode();
                ValidateImportVoy();
                ValidateExportVoy();
            }

            if (IsPtiPcMode())
            {
                ValidateWorkEndDate();
            }

            if (IsStowageMode() || IsTruckFullMode())
            {
                ValidateVesselCode();
                ValidateImportVoy();
            }

            //出力モードに関係なく、必須選択
            ValidateRequiredItems();
        }

        private void ValidateVesselCode()
        {
            if (string.IsNullOrWhiteSpace(_searchSettings.VesselCode))
            {
                _vesselCdBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「本船」を入力、もしくは選択してください。");
            }
        }

        private void ValidateImportVoy()
        {
            if (string.IsNullOrWhiteSpace(_searchSettings.ImportVoy))
            {
                _importVoyBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「輸入VOY」を選択してください。");
            }
        }

        private void ValidateExportVoy()
        {
            if (string.IsNullOrWhiteSpace(_searchSettings.ExportVoy))
            {
                _exportVoyBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「輸出VOY」を選択してください。");
            }
        }

        private void ValidateWorkEndDate()
        {
            if (_searchSettings.PeriodFrom is null)
            {
                _periodFromDateBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「期間（From）」を選択してください。");
            }

            if (_searchSettings.PeriodTo is null)
            {
                _periodToDateBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「期間（To）」を選択してください。");
            }

            if (_searchSettings.PeriodFrom > _searchSettings.PeriodTo)
            {
                _periodToDateBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("期間の範囲指定が不正です。「期間(To)」は期間(From)以降を指定してください。");
            }
        }

        private void ValidateRequiredItems()
        {
            if (string.IsNullOrWhiteSpace(_searchSettings.VendorCode))
            {
                _vendorCdBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「Vendor Code」を入力してください。");
            }

            if (string.IsNullOrWhiteSpace(_searchSettings.InvoiceId))
            {
                _invoiceIdBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「Invoice ID」を入力してください。");
            }

            if (_searchSettings.InvoiceDate is null)
            {
                _invoiceDateBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「Invoice Date」を選択してください。");
            }

            if (string.IsNullOrWhiteSpace(_searchSettings.InvoiceCurrency))
            {
                _invoiceCurrencyBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「Invoice Currency」を入力してください。");
            }

            if (string.IsNullOrWhiteSpace(_searchSettings.PortTerminalDeport))
            {
                _portTerminalDeportBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「Port/Terminal/Deport」を入力してください。");
            }

            if (_csvOutputMode == 0)
                _errorMessageList.Add("「請求詳細」を選択してください。");
        }

        private void ResetInputError()
        {
            _vesselCdBackColor = DefaultColor.BackColor;
            _importVoyBackColor = DefaultColor.BackColor;
            _exportVoyBackColor = DefaultColor.BackColor;
            _periodFromDateBackColor = DefaultColor.BackColor;
            _periodToDateBackColor = DefaultColor.BackColor;
            _vendorCdBackColor = DefaultColor.BackColor;
            _invoiceIdBackColor = DefaultColor.BackColor;
            _invoiceDateBackColor = DefaultColor.BackColor;
            _invoiceCurrencyBackColor = DefaultColor.BackColor;
            _portTerminalDeportBackColor = DefaultColor.BackColor;
        }

        private async ValueTask CreatEdiListForCsvAsync()
        {
            _ediListForCsv = new();

            if (IsTerminalChargeMode())
                await CreateTerminalChargeModeEdiList();

            if (IsPtiPcMode())
                await CreatePtiPcModeEdiList();

            if (IsStowageMode())
                await CreateStowageModeEdiList();

            if (IsRefMonitoringMode())
                await CreateRefMonitoringModeEdiList();

            if (IsTruckFullMode())
                await CreateTruckFullModeEdiList();

            if (IsTruckEmptyMode())
                await CreateTruckEmptyModeEdiList();

            if (_ediListForCsv.Count == 0)
                throw new DataNotFoundException();

            if (!IsTerminalChargeMode())
                _ediListForCsv = _ediListForCsv.OrderBy(x => x.CostDescription).ToList();
        }

        private async ValueTask CreateTerminalChargeModeEdiList()
        {
            var containers = await SearchMstContainersAsync();
            if (!ExistsContainer(containers)) return;

            var msmEdiCost = await SearchMsmEdiCostsAsync();
            var quantity = 1;
            var isHoliday = false;

            if (_isExtraWork)
            {
                var eta = _mstPortScheduleListForVesselCd.FindEtaByVesselCdImpVoyageNoAndExpVoyageNo(_searchSettings.VesselCode, _searchSettings.ImportVoy, _searchSettings.ExportVoy);

                if (eta is not null)
                {
                    if (eta.Value.DayOfWeek.Equals(DayOfWeek.Sunday) || await MsmHolidayQueryService.FetchByEta(eta.Value.Date))
                    {
                        isHoliday = true;
                    }
                }
            }

            var ediHolidayList = new List<EDIListForCsv>();
            var msmEdiCostForHolidayList = new List<MsmEdicost>();

            if (isHoliday)
                msmEdiCostForHolidayList = msmEdiCost.FindEdiCostForHoliday();

            foreach (var container in containers)
            {
                var importNo = 1;
                var invoiceVoyage = "";
                MsmEdicost? ediCost = null;
                MsmEdicost? ediCostHoliday = null;
                YotWorkResult? gateInWorkResult = null;
                YotWorkResult? gateOutWorkResult = null;

                container.ContainerType = FindType(container.ContainerType);

                invoiceVoyage = FindInvoiceVoyage(container.PortScheduleId, container.ImpOrExp);
                var detensionSettings = await SearchMsmDetensionSettingsAsync(container.ContainerSize, container.ContainerType);

                //輸入コンテナ
                if (container.ImpOrExp == importNo)
                {
                    if (isHoliday)
                        ediCostHoliday = msmEdiCostForHolidayList.FindByTerminalChargeImportContainer(container, true);

                    ediCost = msmEdiCost.FindByTerminalChargeImportContainer(container, false);
                    gateInWorkResult = await YotWorkResultQueryService.FetchTerminalChargeModeImportContainerAsync(container.ContainerInfoId, _searchSettings.PeriodFrom, _searchSettings.PeriodTo);
                }
                //輸出コンテナ
                else
                {
                    if (isHoliday)
                        ediCostHoliday = msmEdiCostForHolidayList.FindByTerminalChargeExportContainer(container, true);

                    ediCost = msmEdiCost.FindByTerminalChargeExportContainer(container, false);
                    gateOutWorkResult = await YotWorkResultQueryService.FetchTerminalChargeModeExportContainerAsync(container.ContainerInfoId, _searchSettings.PeriodFrom, _searchSettings.PeriodTo);
                }

                if (gateInWorkResult is null && gateOutWorkResult is null) continue;
                var eDIListForCsv = new EDIListForCsv(_searchSettings, container, gateInWorkResult, gateOutWorkResult, detensionSettings, ediCost, quantity, invoiceVoyage);
                _ediListForCsv.Add(eDIListForCsv);

                if (isHoliday)
                {
                    var ediHoliday = new EDIListForCsv(_searchSettings, container, gateInWorkResult, gateOutWorkResult, detensionSettings, ediCostHoliday, quantity, invoiceVoyage);

                    var costCode = "V2A012";
                    ediHoliday.CostCode = string.IsNullOrEmpty(ediHoliday.CostCode) ? costCode : ediHoliday.CostCode;

                    ediHolidayList.Add(ediHoliday);
                }
            }

            _ediListForCsv = _ediListForCsv.OrderBy(x => x.CostDescription).ToList();

            if (ediHolidayList.Any())
                _ediListForCsv.AddRange(ediHolidayList);

            TotalSumUnitPrice(quantity);
        }

        private string FindType(string containerType)
        {
            Logger.WriteMethodStarted(_userName, nameof(FindType));
            try
            {
                var type = _msmCommonChangeList.FindByContainerType(containerType);
                if (type != null)
                    containerType = type.CommonCd;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FindType));
            return containerType;
        }

        private string FindInvoiceVoyage(int? PortScheduleId, int? importNo)
        {
            var invoiceVoyage = "";
            Logger.WriteMethodStarted(_userName, nameof(FindInvoiceVoyage));
            try
            {
                var voyageNo = "";
                var routeCd = "";
                var portSchedule = _portScheduleList.FindByPortScheduleId(Convert.ToInt32(PortScheduleId));

                if (!string.IsNullOrWhiteSpace(portSchedule?.RoutesCd))
                    routeCd = portSchedule.RoutesCd.Length > 3 ? portSchedule.RoutesCd.Substring(0, 3) : portSchedule.RoutesCd;

                if (importNo == 1)
                    voyageNo = !string.IsNullOrWhiteSpace(portSchedule?.OperatorImpVoyageNo) && portSchedule.OperatorImpVoyageNo.Length > 6 ? portSchedule.OperatorImpVoyageNo.Substring(0, 6) : portSchedule?.OperatorImpVoyageNo;
                else
                    voyageNo = !string.IsNullOrWhiteSpace(portSchedule?.OperatorExpVoyageNo) && portSchedule.OperatorExpVoyageNo.Length > 6 ? portSchedule.OperatorExpVoyageNo.Substring(0, 6) : portSchedule?.OperatorExpVoyageNo;

                invoiceVoyage = routeCd + "" + voyageNo;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FindInvoiceVoyage));
            return invoiceVoyage;
        }

        private async ValueTask CreatePtiPcModeEdiList()
        {
            //条件：指定期間内　VO、またはVIの作業実績
            var yotWorkResults = await YotWorkResultQueryService.FetchPtiPcModeContainerAsync((DateTime)_searchSettings.PeriodFrom, (DateTime)_searchSettings.PeriodTo, _searchSettings.VesselCode, _searchSettings.ImportVoy, _searchSettings.ExportVoy);

            var containers = await SearchMstContainersAsync(yotWorkResults);
            //空、PreCool or PTIコンテナに絞る
            containers = containers
                .EmptyContainer()
                .Where(container => container.IsPreCool() || container.IsPti())
                .ToList();

            if (!ExistsContainer(containers)) return;

            var msmEdiCost = await SearchMsmEdiCostsAsync();

            foreach (var container in containers)
            {
                var importNo = 1;
                var quantity = 1;
                var invoiceVoyage = "";
                YotWorkResult? gateInWorkResult = null;
                YotWorkResult? gateOutWorkResult = null;

                container.ContainerType = FindType(container.ContainerType);
                invoiceVoyage = FindInvoiceVoyage(container.PortScheduleId, container.ImpOrExp);
                var detensionSettings = await SearchMsmDetensionSettingsAsync(container.ContainerSize, container.ContainerType);

                //輸入コンテナ
                if (container.ImpOrExp == importNo)
                {
                    var results = yotWorkResults.Where(x => x.ContainerInfoId == container.ContainerInfoId).OrderByDescending(x => x.WorkEndDt).ToList();
                    gateInWorkResult = results.FirstOrDefault();
                }
                //輸出コンテナ
                else
                {
                    var results = yotWorkResults.FindAll(x => x.ContainerInfoId == container.ContainerInfoId).OrderByDescending(x => x.WorkEndDt).ToList();
                    gateOutWorkResult = results.FirstOrDefault();
                }

                var ediCost = msmEdiCost.FindByPtiPcModeContainer(container);
                var eDIListForCsv = new EDIListForCsv(_searchSettings, container, gateInWorkResult, gateOutWorkResult, detensionSettings, ediCost, quantity, invoiceVoyage);
                _ediListForCsv.Add(eDIListForCsv);
            }

            TotalSameCostCodeUnitPrice();
        }

        private async ValueTask CreateStowageModeEdiList()
        {
            var containers = await SearchMstContainersAsync();
            //輸入コンテナのみ
            containers.RemoveAll(x => x.ImpOrExp != 1);
            if (!ExistsContainer(containers)) return;

            var msmEdiCost = await SearchMsmEdiCostsAsync();

            containers.Sort((c1, c2) => c1.ContainerNo.CompareTo(c2.ContainerNo));
            foreach (var container in containers)
            {
                var importNo = 1;
                var invoiceVoyage = "";
                var quantity = 0;
                var ediCost = msmEdiCost.FindByStowageContainer(container);

                container.ContainerType = FindType(container.ContainerType);
                invoiceVoyage = FindInvoiceVoyage(container.PortScheduleId, container.ImpOrExp);
                var detensionSettings = await SearchMsmDetensionSettingsAsync(container.ContainerSize, container.ContainerType);

                var mstBls = container.Bls;
                int freeTimesDay = mstBls.Any() ? Convert.ToInt32(mstBls.Max(x => x.SpecialDemurrageFreetimeDays ?? 0)) : 0;

                //条件：DSとIOの作業実績があること
                var dsListDate = await FindFreeDayFromPermission(container.ContainerInfoId);
                var gateOutWorkResult = await YotWorkResultQueryService.FetchStowageModeImportOutContainerAsync(container.ContainerInfoId, _searchSettings.PeriodFrom, _searchSettings.PeriodTo);
                if (gateOutWorkResult is null) continue;

                var gateInWorkResult = await YotWorkResultQueryService.FetchStowageModeDischargeContainerAsync(container.ContainerInfoId, _searchSettings.PeriodFrom, _searchSettings.PeriodTo);

                if (dsListDate is not null && gateInWorkResult is not null)
                    gateInWorkResult.WorkEndDt = dsListDate?.Date;

                var gateOut = Convert.ToInt32(gateOutWorkResult?.WorkEndDt?.ToString("yyyyMMdd"));
                var gateIn = gateInWorkResult?.WorkEndDt?.Date != null ? Convert.ToInt32(gateInWorkResult?.WorkEndDt?.ToString("yyyyMMdd")) : 0;

                if (gateIn != 0)
                {
                    var gateOutDate = DateTime.ParseExact(gateOut.ToString(), "yyyyMMdd", null);
                    var gateInDate = DateTime.ParseExact(gateIn.ToString(), "yyyyMMdd", null);

                    quantity = (gateOutDate - gateInDate).Days;
                }

                var eDIListForCsv = new EDIListForCsv(_searchSettings, container, gateInWorkResult, gateOutWorkResult, detensionSettings, ediCost, quantity, invoiceVoyage);
                _ediListForCsv.Add(eDIListForCsv);
            }

            TotalSumInvoiceTotalAmount();
        }

        private async ValueTask<DateTime?> FindFreeDayFromPermission(int containerInfoId)
        {
            DateTime? dsListDate = null;
            var dateCount = 13;
            var addDateCount = 0;
            var count = 0;
            var isTrue = true;

            var permission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(containerInfoId);

            if (permission?.DsListDate != null)
            {
                while (isTrue)
                {
                    count++;

                    var addDate = permission.DsListDate.Value.AddDays(count);

                    if (!addDate.DayOfWeek.Equals(DayOfWeek.Saturday) && !addDate.DayOfWeek.Equals(DayOfWeek.Sunday) && !await MsmHolidayQueryService.FetchByDsListDate(addDate))
                    {
                        addDateCount++;
                        dsListDate = addDate;
                    }

                    if (addDateCount == dateCount)
                        isTrue = false;
                }

                dsListDate = dsListDate.Value.AddDays(1);
            }

            return dsListDate;
        }

        private async Task<DateTime?> FindWorkingDateGateIn(MstContainer container, int freeTimesDay, DateTime? dsDt)
        {
            DateTime workingDateGateIn = dsDt?.Date ?? DateTime.Now.Date;
            Logger.WriteMethodStarted(_userName, nameof(FindWorkingDateGateIn));
            try
            {
                var mstPermission = await MstPermissionQueryService.FetchByContainerInfoIdAsync(container.ContainerInfoId);

                if (mstPermission?.DsListDate != null)
                    workingDateGateIn = mstPermission.DsListDate.Value.AddDays(freeTimesDay).AddDays(1);

                var holidayList = await MsmHolidayQueryService.FetchByWorkingDateGateIn(workingDateGateIn);

                bool isHolidays = true;
                while (isHolidays)
                {
                    if (workingDateGateIn.DayOfWeek.Equals(DayOfWeek.Saturday))
                        workingDateGateIn = workingDateGateIn.AddDays(1);

                    if (workingDateGateIn.DayOfWeek.Equals(DayOfWeek.Sunday))
                        workingDateGateIn = workingDateGateIn.AddDays(1);

                    isHolidays = holidayList.FindHolidayDate(workingDateGateIn);

                    if (isHolidays)
                        workingDateGateIn = workingDateGateIn.AddDays(1);
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FindWorkingDateGateIn));
            return workingDateGateIn;
        }

        private async ValueTask CreateRefMonitoringModeEdiList()
        {
            var containers = await SearchMstContainersAsync();
            //実入り、Reeferコンテナに絞る
            containers = containers
                .FullContainer()
                .ReeferContainer()
                .ToList();

            if (!ExistsContainer(containers)) return;

            var msmEdiCost = await SearchMsmEdiCostsAsync();

            foreach (var container in containers)
            {
                var importNo = 1;
                var quantity = 0;
                var invoiceVoyage = "";
                MsmEdicost? ediCost = null;
                YotWorkResult? gateInWorkResult = null;
                YotWorkResult? gateOutWorkResult = null;

                container.ContainerType = FindType(container.ContainerType);
                invoiceVoyage = FindInvoiceVoyage(container.PortScheduleId, container.ImpOrExp);

                var detensionSettings = await SearchMsmDetensionSettingsAsync(container.ContainerSize, container.ContainerType);

                //輸入コンテナ
                if (container.ImpOrExp == importNo)
                {
                    ediCost = msmEdiCost.FindByRefMonitoringImportContainer(container);
                    gateInWorkResult = await YotWorkResultQueryService.FetchRefMonitoringModeImportOrExportContainerAsync(container.ContainerInfoId, _searchSettings.PeriodFrom, _searchSettings.PeriodTo, OperationCode._discharge);
                    gateOutWorkResult = await YotWorkResultQueryService.FetchRefMonitoringModeImportOrExportContainerAsync(container.ContainerInfoId, _searchSettings.PeriodFrom, _searchSettings.PeriodTo, OperationCode._importOut);
                }
                //輸出コンテナ
                else
                {
                    ediCost = msmEdiCost.FindByRefMonitoringExportContainer(container);
                    gateInWorkResult = await YotWorkResultQueryService.FetchRefMonitoringModeImportOrExportContainerAsync(container.ContainerInfoId, _searchSettings.PeriodFrom, _searchSettings.PeriodTo, OperationCode._exportIn);
                    gateOutWorkResult = await YotWorkResultQueryService.FetchRefMonitoringModeImportOrExportContainerAsync(container.ContainerInfoId, _searchSettings.PeriodFrom, _searchSettings.PeriodTo, OperationCode._loading);
                }

                if (gateOutWorkResult is null) continue;

                var gateOut = gateOutWorkResult?.WorkEndDt?.Date;
                var gateIn = gateInWorkResult?.WorkEndDt?.Date;
                quantity = (gateOut - gateIn).Value.Days + 1;

                var eDIListForCsv = new EDIListForCsv(_searchSettings, container, gateInWorkResult, gateOutWorkResult, detensionSettings, ediCost, quantity, invoiceVoyage);
                _ediListForCsv.Add(eDIListForCsv);
            }

            TotalSameCostCodeUnitPrice();
        }

        private async ValueTask CreateTruckFullModeEdiList()
        {
            var containers = await SearchMstContainersAsync();
            //POD＝JPUKB && DELIVERY＝JPOSA or JPNKOのコンテナに絞る
            var pod = "JPUKB";
            var delivery1 = "JPOSA";
            var delivery2 = "JPNKO";
            var quantity = 1;

            containers = containers
            .FindByPod(pod)
            .Where(container => container.Delivery == delivery1 || container.Delivery == delivery2)
            .ToList();

            if (!ExistsContainer(containers)) return;

            var msmEdiCost = await SearchMsmEdiCostsAsync();

            foreach (var container in containers)
            {
                var importNo = 1;
                var invoiceVoyage = "";

                container.ContainerType = FindType(container.ContainerType);
                invoiceVoyage = FindInvoiceVoyage(container.PortScheduleId, container.ImpOrExp);
                var detensionSettings = await SearchMsmDetensionSettingsAsync(container.ContainerSize, container.ContainerType);

                //条件：DSとIOの作業実績があること
                var gateInWorkResult = await YotWorkResultQueryService.FetchTruckFullModeDischargeContainerAsync(container.ContainerInfoId, _searchSettings.PeriodFrom, _searchSettings.PeriodTo);
                var gateOutWorkResult = await YotWorkResultQueryService.FetchTruckFullModeImportContainerAsync(container.ContainerInfoId, _searchSettings.PeriodFrom, _searchSettings.PeriodTo);
                if (gateInWorkResult is null || gateOutWorkResult is null) continue;

                var ediCost = msmEdiCost.FindByTruckFullImportContainer(container, gateOutWorkResult?.BerthCd);
                var eDIListForCsv = new EDIListForCsv(_searchSettings, container, gateInWorkResult, gateOutWorkResult, detensionSettings, ediCost, quantity, invoiceVoyage);
                _ediListForCsv.Add(eDIListForCsv);
            }

            TotalSameCostCodeUnitPrice();
        }

        private async ValueTask CreateTruckEmptyModeEdiList()
        {
            var containers = await SearchMstContainersAsync();
            //空、TRANSPORTATION_DESTINATIONありコンテナに絞る
            var ownershipTerminals = await MsmTerminalQueryService.FetchOwnershipTerminalsAsync();
            containers = containers
                .EmptyContainer()
                .OverlandContainer()
                .ToList();

            if (!ExistsContainer(containers)) return;

            var msmEdiCost = await SearchMsmEdiCostsAsync();

            foreach (var container in containers)
            {
                var importContainerDestination = "RC2";
                var quantity = 1;
                var invoiceVoyage = "";
                //var yotYard = await SearchYotYardAsync(container.ContainerInfoId);
                MsmEdicost? ediCost = null;
                YotWorkResult? gateInWorkResult = null;
                YotWorkResult? gateOutWorkResult = null;

                container.ContainerType = FindType(container.ContainerType);
                invoiceVoyage = FindInvoiceVoyage(container.PortScheduleId, container.ImpOrExp);
                var detensionSettings = await SearchMsmDetensionSettingsAsync(container.ContainerSize, container.ContainerType);

                //輸入コンテナ(TransportationDestination = RC2のみ)
                if (container.ImpOrExp == 1 && container.TransportationDestination == importContainerDestination)
                {
                    gateInWorkResult = await YotWorkResultQueryService.FetchTruckEmptyModeImportContainerAsync(container.ContainerInfoId, _searchSettings.PeriodFrom, _searchSettings.PeriodTo);
                    ediCost = msmEdiCost.FindByTruckEmptyImportContainer(container, gateInWorkResult?.BerthCd);
                }
                //Redmine＃2788より修正
                //輸出コンテナ(TransportationDestination = 自社ターミナルのみ) >> 輸出コンテナ(TransportationDestination == 自社ターミナルのみ)
                else if (container.ImpOrExp == 2 && ownershipTerminals.MatchesTerminalCode(container.TransportationDestination))
                {
                    gateOutWorkResult = await YotWorkResultQueryService.FetchTruckEmptyModeExportContainerAsync(container.ContainerInfoId, _searchSettings.PeriodFrom, _searchSettings.PeriodTo);
                    ediCost = msmEdiCost.FindByTruckEmptyExportContainer(container, container.TransportationDestination);
                }

                if (gateInWorkResult is null && gateOutWorkResult is null) continue;
                var eDIListForCsv = new EDIListForCsv(_searchSettings, container, gateInWorkResult, gateOutWorkResult, detensionSettings, ediCost, quantity, invoiceVoyage);
                _ediListForCsv.Add(eDIListForCsv);
            }

            TotalSameCostCodeUnitPrice();
        }

        private async Task<MsmDetensionSetting?> SearchMsmDetensionSettingsAsync(string containerSize, string containerType)
        {
            return await MsmDetensionSettingsQueryService.FetchByShippingCode(_searchSettings.ShippingCode, containerSize, containerType);
        }

        private async Task<List<MsmEdicost>> SearchMsmEdiCostsAsync()
        {
            return await MsmEdiCostQueryService.FetchByDocumentKind(_csvOutputMode);
        }

        private async Task<YotYard> SearchYotYardAsync(int containerInfoId)
        {
            return await YotYardQueryService.FetchByContainerInfoIdAsync(containerInfoId);
        }

        private async Task<List<MstContainer>> SearchMstContainersAsync()
        {
            var portschedules = await MstPortscheduleQueryService.FetchByVesselInfoAsync(_searchSettings.VesselCode!, _searchSettings.ImportVoy, _searchSettings.ExportVoy);

            List<MstContainer> containers = new();
            foreach (var portschedule in portschedules)
            {
                var mstContainers = await MstContainerQueryService.FetchByPortscheduleIdAndOperatorCdAsync(portschedule.PortScheduleId, _operatorCd);
                containers.AddRange(mstContainers);
            }

            return containers.FindByShippingCode(_searchSettings.ShippingCode);
        }

        private async Task<List<MstContainer>> SearchMstContainersAsync(List<YotWorkResult> yotWorkResults)
        {
            var containerInfoIds = yotWorkResults.FindContainerInfoIdList();
            var containers = await MstContainerQueryService.FetchByContainerInfoIdAsync(containerInfoIds);
            return containers.FindByShippingCode(_searchSettings.ShippingCode);
        }

        private async Task<int> SearchImportContainerQuantityAsync(int? blId)
        {
            var bl = await MstBlQueryService.FetchByBlIdAsync(Convert.ToInt32(blId));
            return Convert.ToInt32(bl?.Quantity);
        }

        private async Task<int> SearchExportContainerQuantityAsync(int? bookingId)
        {
            var booking = await MstBookingQueryService.FetchByBookingIdAsync(Convert.ToInt32(bookingId));
            return Convert.ToInt32(booking?.Quantity);
        }

        private void TotalSameCostCodeUnitPrice()
        {
            //InvoiceTotalAmountnoの計算式：同一MsmEdiCost.CostCodeの本数×Price

            foreach (var costCodeGroup in _ediListForCsv.GroupBy(x => x.CostCode))
            {
                var totalPrice = costCodeGroup.Sum(x => Convert.ToInt32(x.UnitPrice));

                foreach (var container in costCodeGroup)
                    container.InvoiceTotalAmount = totalPrice.ToString();
            }
        }

        private void TotalSumUnitPrice(int quantity)
        {
            //InvoiceTotalAmountnoの計算式：同一MsmEdiCost.CostCodeの本数×Price
            var totalPrice = 0;
            foreach (var costCodeGroup in _ediListForCsv)
            {
                totalPrice += Convert.ToInt32(costCodeGroup.UnitPrice);

                foreach (var container in _ediListForCsv)
                    container.InvoiceTotalAmount = (totalPrice * quantity).ToString();
            }
        }

        private void TotalSumInvoiceTotalAmount()
        {
            //InvoiceTotalAmountnoの計算式：Quantity×Price
            foreach (var container in _ediListForCsv)
            {
                var totalPrice = 0;
                totalPrice += Convert.ToInt32(container.UnitPrice);
                var quantity = !string.IsNullOrWhiteSpace(container.Quantity) ? Convert.ToInt32(container.Quantity) : 0;
                container.InvoiceTotalAmount = (totalPrice * quantity).ToString();
            }
        }

        //出力モード Terminal Charge
        private bool IsTerminalChargeMode()
        {
            return _csvOutputMode == 1;
        }

        //出力モード PTI/PC
        private bool IsPtiPcMode()
        {
            return _csvOutputMode == 2;
        }

        //出力モード Stowage
        private bool IsStowageMode()
        {
            return _csvOutputMode == 3;
        }

        //出力モード RefMonitoring
        private bool IsRefMonitoringMode()
        {
            return _csvOutputMode == 4;
        }

        //出力モード Truck(Full)
        private bool IsTruckFullMode()
        {
            return _csvOutputMode == 5;
        }

        //出力モード Truck(Empty)
        private bool IsTruckEmptyMode()
        {
            return _csvOutputMode == 6;
        }

        private bool ExistsContainer(List<MstContainer> mstContainers)
        {
            return (mstContainers.Count != 0);
        }

        private async ValueTask DownloadCsvFileAsync()
        {
            var rows = new List<string[]>();
            rows = ConvertToStringList();

            var csv = CsvWriter.WriteToText(EDIListForCsvHeader.Header, rows);

            using var memoryStream = new MemoryStream();
            using var fileStream = new StreamWriter(memoryStream, Encoding.UTF8);

            fileStream.Write(csv);
            fileStream.Flush();
            memoryStream.Position = 0;

            var fileName = string.Empty;

            switch (_csvOutputMode)
            {
                case 1:
                    fileName = "Terminal Charge";
                    break;
                case 2:
                    fileName = "PTI_PC";
                    break;
                case 3:
                    fileName = "Stowage";
                    break;
                case 4:
                    fileName = "REF Monitoring";
                    break;
                case 5:
                    fileName = "Truck(Full)";
                    break;
                case 6:
                    fileName = "Truck(Empty)";
                    break;
            }

            fileName = fileName + ".csv";

            await FileDownloader.DownloadAsync(memoryStream, fileName);
        }

        private List<string[]> ConvertToStringListForTerminalCharges()
        {
            var ediList = new List<string[]>();

            foreach (var csvData in _ediListForCsv)
            {
                string combinedData = $"{csvData.WorkingDateGateIn}{csvData.GateOut}";
                ediList.Add(new[] {
                    csvData.VendorCd,
                    csvData.InvoiceId,
                    csvData.InvoiceDate,
                    csvData.DueDate,
                    csvData.InvoiceCurrency,
                    csvData.InvoiceTotalAmount,
                    csvData.CostCode,
                    csvData.CostDescription,
                    csvData.PortTerminalDeport,
                    csvData.PlaceTo,
                    combinedData,
                    string.Empty,
                    csvData.FreeDay,
                    csvData.Quantity,
                    csvData.UnitPrice,
                    csvData.ContainerNo,
                    csvData.ContainerSize,
                    csvData.ContainerType,
                    csvData.FullEmpty,
                    csvData.OW,
                    csvData.DG,
                    csvData.InvoiceVoyage});
            }

            return ediList;
        }

        private List<string[]> ConvertToStringList()
        {
            var ediList = new List<string[]>();

            foreach (var csvData in _ediListForCsv)
            {
                ediList.Add(new[] {
                    csvData.VendorCd,
                    csvData.InvoiceId,
                    csvData.InvoiceDate,
                    csvData.DueDate,
                    csvData.InvoiceCurrency,
                    csvData.InvoiceTotalAmount,
                    csvData.CostCode,
                    csvData.CostDescription,
                    csvData.PortTerminalDeport,
                    csvData.PlaceTo,
                    csvData.WorkingDateGateIn,
                    csvData.GateOut,
                    csvData.FreeDay,
                    csvData.Quantity,
                    csvData.UnitPrice,
                    csvData.ContainerNo,
                    csvData.ContainerSize,
                    csvData.ContainerType,
                    csvData.FullEmpty,
                    csvData.OW,
                    csvData.DG,
                    csvData.InvoiceVoyage});
            }

            return ediList;
        }

        public async Task CheckExtraWork_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(CheckExtraWork_OnChange));
            try
            {
                if ((bool)e.Value)
                    _isExtraWork = true;
                else
                    _isExtraWork = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CheckExtraWork_OnChange));
        }
    }
}

