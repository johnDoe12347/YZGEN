using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using System.Globalization;
using System.Text;

namespace MS_WEB.Pages.MS176
{
    public partial class MS176 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS176;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IYotYardQueryService YotYardQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IMstDamageQueryService MstDamageQueryService { get; set; } = null!;
        [Inject]
        public IMsmDetensionSettingQueryService MsmDetensionSettingQueryService { get; set; } = null!;
        [Inject]
        public IMsmHolidayQueryService MsmHolidayQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS176> Logger { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<MsmTerminal> _msmTerminalList = new();
        private List<InventoryListForCsv> _inventoryList = new();
        private List<ContainerInventoryListForCsv> _containerInventoryList = new();
        private List<MstContainer> _mstContainerList = new();
        private List<InventoryStatus> _inventoryStatusList = InventoryStatus.Items();
        private List<string> _errorMessageList = new();
        private List<YotYard> _yotYardList = new();
        private List<ReportOutputForIAL> _reportOutputForIALList = new();
        private List<ReportOutputForSTM> _reportOutputForSTMList = new();
        private List<ReportOutputForBookedVolume> _reportOutputForBookedVolumeList = new();
        private List<ReportOutputForWHL> _reportOutputForWHLList = new();
        private List<ReportOutputForYML> _reportOutputForYMLList = new();
        private List<MsmDetensionSetting> _msmDetensionSettingList = new();
        private List<MstDamage> _mstDamageList = new();
        private List<MsmHoliday> _msmHolidayList = new();
        private List<CurrentYearOfDate> _currentYearDateList = new List<CurrentYearOfDate>();
        private List<YotWorkResult> _yotWorkResultList = new List<YotWorkResult>();

        private User _user = new();
        private MsmShippingLine _msmShippingLine = new();

        private YearlyExportData _yearlyExportData = new();
        private IMs176ExcelWriter _excelWriter = new Ms176ExcelWriter();
        private IMs176ExcelReader _excelReader = new Ms176ExcelReader();

        private const string WORK_END_TIME = "08:00:00";

        private bool _isWorkEndDateToday = false;

        private string _userName = "";
        private string _operatorCd = "";
        private string _shippingCd = "";
        private string _shippingCdForReportOutput = "";
        private string _shippingCdForReportOutputBackColor = "";
        private string _statusCd = "";
        private string _damageRankMajorItem = "";
        private string _damageRankSmallItem = "";
        private string _terminalCd = "";
        private string _reportOutputFormat = "選択してください";
        private string _reportOutputFormatBackColor = "";
        private string _shippingNameEng = "";
        private string _cargoType = "";

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadCurrentMasterDataAsync();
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

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentMasterDataAsync));
            try
            {
                _mstContainerList = await MstContainerQueryService.FetchAllAsync();
                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();
                _msmTerminalList = await MsmTerminalQueryService.FetchByOperatorCdAsync(_operatorCd);
                _yotYardList = await YotYardQueryService.FetchYodYardAysnc();
                _msmDetensionSettingList = await MsmDetensionSettingQueryService.FetchAllAsync();
                _mstDamageList = await MstDamageQueryService.FetchAllAsync();
                _msmHolidayList = await MsmHolidayQueryService.FetchAllAsync();
                _yotWorkResultList = await YotWorkResultQueryService.FetchAllAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private async Task ExportCsv_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ExportCsv_OnClickAsync));
            try
            {
                await CreateCsvDataAsync();
                await DownloadCsvFileAsync(_inventoryList, "InventoryList.csv");
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ExportCsv_OnClickAsync));
        }

        private async ValueTask CreateCsvDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateCsvDataAsync));
            try
            {
                _inventoryList = new();

                await LoadInventoryDataAsync();

                CreateHeaderForCsv();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateCsvDataAsync));
        }

        private async ValueTask LoadInventoryDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadInventoryDataAsync));
            try
            {
                var msmCommonList = await MsmCommonQueryService.FetchContainerGradesAsync();

                _mstContainerList = await MstContainerQueryService.FetchByTerminalCdShippingCdRankCdAndInventoryStatusAsync(_terminalCd, _shippingCd, _damageRankMajorItem, _damageRankSmallItem, _statusCd);

                var importContainerList = new List<MstContainer>();
                var exportContainerList = new List<MstContainer>();
                var emptyContainerList = new List<MstContainer>();
                var yotYardListForImport = new List<YotYard>();
                var yotYardListForExport = new List<YotYard>();

                if (_cargoType == "" || _cargoType == "Import")
                {
                    var importPortscheduleIdList = await MstPortscheduleQueryService.FetchImportContainersAsync();
                    var blIdList = await MstBlQueryService.FetchByPortscheduleIdListAsync(importPortscheduleIdList);
                    importContainerList = _mstContainerList.FindImportContainerList(blIdList);
                    var containerInfoIdListForImport = importContainerList.CreateContainerInfoIdList();
                    yotYardListForImport = await YotYardQueryService.FetchByContainerInfoIdListAsync(containerInfoIdListForImport);
                }

                if (_cargoType == "" || _cargoType == "Export")
                {
                    var exportPortscheduleIdList = await MstPortscheduleQueryService.FetchExportContainersAsync();
                    var bookingIdList = await MstBookingQueryService.FetchByPortscheduleIdListAsync(exportPortscheduleIdList);
                    exportContainerList = _mstContainerList.FindExportContainerList(bookingIdList);
                    var containerInfoIdListForExport = exportContainerList.CreateContainerInfoIdList();
                    yotYardListForExport = await YotYardQueryService.FetchByContainerInfoIdListAsync(containerInfoIdListForExport);
                }

                if (_cargoType == "" || _cargoType == "Empty")
                    emptyContainerList = _mstContainerList.FindEmptyContainerList();

                if (emptyContainerList.Count > 0 || importContainerList.Count > 0 || exportContainerList.Count > 0)
                {
                    string shippingCd = string.Empty;
                    if (string.IsNullOrWhiteSpace(_shippingCd))
                        shippingCd = "ALL";
                    else
                        shippingCd = emptyContainerList.FirstOrDefault() != null ? emptyContainerList.FirstOrDefault().ShippingCd :
                        importContainerList.FirstOrDefault() != null ? importContainerList.FirstOrDefault().ShippingCd :
                        exportContainerList.FirstOrDefault() != null ? exportContainerList.FirstOrDefault().ShippingCd : string.Empty;

                    string operatorNm = emptyContainerList.FirstOrDefault() != null ? emptyContainerList.FirstOrDefault().OperatorNmJpn :
                        importContainerList.FirstOrDefault() != null ? importContainerList.FirstOrDefault().OperatorNmJpn :
                        exportContainerList.FirstOrDefault() != null ? exportContainerList.FirstOrDefault().OperatorNmJpn : string.Empty;

                    if (emptyContainerList.Count > 0)
                        _inventoryList = emptyContainerList.ConvertToEmptyInventoryListForCsv(shippingCd, operatorNm, msmCommonList);

                    if (importContainerList.Count > 0)
                        _inventoryList.AddRange(importContainerList.ConvertToImportInventoryListForCsv(shippingCd, operatorNm, _msmTerminalList, yotYardListForImport));

                    if (exportContainerList.Count > 0)
                        _inventoryList.AddRange(exportContainerList.ConvertToExportInventoryListForCsv(shippingCd, operatorNm, _msmTerminalList, yotYardListForExport));

                    _inventoryList.AddRange(emptyContainerList.ConvertToTotalInventoryListForCsv(shippingCd, operatorNm, importContainerList, exportContainerList));
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadInventoryDataAsync));
        }

        private void CreateHeaderForCsv()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateHeaderForCsv));
            try
            {
                _inventoryList.Insert(0, new InventoryListForCsv
                {
                    Now = "出力日",
                    ShippingCd = "船社",
                    OperatorNm = "OPERATOR",
                    LargeGroups = "コンテナ種別",
                    RankStatus = "ランク／ステータス／集計",
                    ContainerTypeDd20 = "20DD",
                    ContainerTypeRf20 = "20RF",
                    ContainerTypeOther20 = "20Other",
                    ContainerTypeDd40 = "40DD",
                    ContainerTypeDh40 = "40DH",
                    ContainerTypeRf40 = "40RF",
                    ContainerTypeRh40 = "40RH",
                    ContainerTypeOther40 = "40Other"
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateHeaderForCsv));
        }

        private async ValueTask DownloadCsvFileAsync<T>(IEnumerable<T> csvDataList, string fileName)
        {
            Logger.WriteMethodStarted(_userName, nameof(DownloadCsvFileAsync));
            try
            {
                using (MemoryStream memoryStream = new())
                {
                    using (StreamWriter fileStream = new(memoryStream, Encoding.UTF8))
                    {
                        foreach (var csvData in csvDataList)
                        {
                            var rowData = "";

                            foreach (var prop in csvData.GetType().GetProperties())
                            {
                                rowData = String.Concat(rowData, $"{prop.GetValue(csvData)},");
                            }

                            fileStream.WriteLine(rowData);
                        }

                        fileStream.Flush();
                        memoryStream.Position = 0;
                        await FileDownloader.DownloadAsync(memoryStream, fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DownloadCsvFileAsync));
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _errorMessageList.Clear();
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async Task ReportOutputFormatSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ReportOutputFormatSelectBox_OnChange));
            try
            {
                if (string.IsNullOrWhiteSpace(e.Value.ToString()))
                    return;

                _reportOutputFormat = e.Value.ToString();
                _msmShippingLine = _msmShippingLineList.FindByShippingCd(_reportOutputFormat);
                if (_msmShippingLine != null)
                    _shippingCdForReportOutput = _msmShippingLine.ShippingCd;
                else
                    _shippingCdForReportOutput = "";
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ReportOutputFormatSelectBox_OnChange));
        }

        private async Task ShippingCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ShippingCdSelectBox_OnChange));
            try
            {
                _shippingCdForReportOutput = e.Value.ToString();
                _msmShippingLine = new();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShippingCdSelectBox_OnChange));
        }

        private async Task ReportExcel_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ReportExcel_OnClickAsync));
            try
            {
                ValidateForReportOutput();

                if (_errorMessageList.Any()) return;

                if (_reportOutputFormat == "IAL")
                {
                    await PrepareDataForReportOutputForIAL();
                    await DownloadReportOutputForIAL();
                }
                else if (_reportOutputFormat == "STM")
                {
                    await PrepareDataForReportOutputForSTM();
                    await PrepareDataForBookedVolume();
                    await DownloadReportOutputForSTM();
                }
                else if (_reportOutputFormat == "WHL")
                {
                    await PrepareDataForReportOutputForWHL();
                    await PrepareDataForWHLYearly();
                    await DownloadReportOutputForWHL();
                }
                else if (_reportOutputFormat == "YML")
                {
                    await PrepareDataForReportOutputForYML();
                    await DownloadReportOutputForYML();
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ReportExcel_OnClickAsync));
        }

        private async ValueTask PrepareDataForBookedVolume()
        {
            Logger.WriteMethodStarted(_userName, nameof(ReportExcel_OnClickAsync));
            try
            {
                _reportOutputForBookedVolumeList.Clear();

                var mstPortsheduleList = await MstPortscheduleQueryService.FindByEtaDateBetweenAsync();

                foreach (var portSchedule in mstPortsheduleList)
                {
                    if (IsOverReportOutputForSTMListCount()) break;

                    var mstContainerListByPortSchedule = _mstContainerList.FindByShippingCdAndImporExpAndPortScheduleId(_shippingCdForReportOutput, portSchedule.PortScheduleId);

                    if (!mstContainerListByPortSchedule.Any()) continue;

                    var yotWorkResultList = await YotWorkResultQueryService.FetchByContainerInfoIdsAsync(mstContainerListByPortSchedule.Select(x => x.ContainerInfoId).ToList());
                    var mstContainerInfoIdList = yotWorkResultList.FindByOperationCd();
                    var mstContainerListInfo = mstContainerListByPortSchedule.FindContainerInfoIdListByExcept(mstContainerInfoIdList);
                    AddDailyContainerInventoryForBookedVolume(mstContainerListInfo, portSchedule);
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ReportExcel_OnClickAsync));
        }

        private async ValueTask PrepareDataForWHLYearly()
        {
            Logger.WriteMethodStarted(_userName, nameof(PrepareDataForWHLYearly));
            try
            {
                var reportOutputAttachmentFile = "WHL.xlsx";
                var templateFilePath = "wwwroot/template/";

                var templateAbsoluteFilePath = Path.Combine(templateFilePath, reportOutputAttachmentFile);

                var excelWorkbook = await _excelReader.ReadAll(templateAbsoluteFilePath);

                _currentYearDateList = await FindCurrentYearDateList();
                _yearlyExportData = await FindYearlyExportData();

                await _excelWriter.PrepareDataForWHLYearly(excelWorkbook, _currentYearDateList, _yearlyExportData, _isWorkEndDateToday);

                excelWorkbook = null;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PrepareDataForWHLYearly));
        }

        private async ValueTask<List<CurrentYearOfDate>> FindCurrentYearDateList()
        {
            Logger.WriteMethodStarted(_userName, nameof(FindCurrentYearDateList));
            try
            {
                int year = DateTime.Now.Year;
                DateTime startDate = new DateTime(year, 1, 1);
                DateTime endDate = new DateTime(year, 12, 31);

                var totalDayCount = 1 + endDate.Subtract(startDate).Days;

                var totalDateList = Enumerable.Range(0, totalDayCount)
                    .Select(offset => startDate.AddDays(offset))
                    .ToList();

                CurrentYearOfDate currentYearOfDate = null;

                foreach (var date in totalDateList)
                {
                    currentYearOfDate = new CurrentYearOfDate();
                    currentYearOfDate.date = date.Date.ToString("d-MMM", new CultureInfo("en-US"));

                    _currentYearDateList.Add(currentYearOfDate);

                    if (date.DayOfWeek.ToString() == "Sunday")
                    {
                        var currentYearOfSunday = new CurrentYearOfDate();
                        currentYearOfSunday.date = "SUM";

                        _currentYearDateList.Add(currentYearOfSunday);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            return _currentYearDateList;
            Logger.WriteMethodFinished(_userName, nameof(FindCurrentYearDateList));
        }

        private async ValueTask<YearlyExportData> FindYearlyExportData()
        {
            Logger.WriteMethodStarted(_userName, nameof(FindYearlyExportData));
            try
            {
                var Daily_Empty_Release_Dry_20 = 0;
                var Daily_Empty_Release_Dry_40 = 0;
                var Daily_Empty_Release_HQ_40 = 0;
                var Daily_Empty_Return_Dry_20 = 0;
                var Daily_Empty_Return_Dry_40 = 0;
                var Daily_Empty_Return_HQ_40 = 0;

                var yearlyExportDataList = _reportOutputForWHLList.TakeLast(3).ToList();

                var dailyEmptyReleaseList = yearlyExportDataList.Take(1).ToList();
                Daily_Empty_Release_Dry_20 = dailyEmptyReleaseList[0].Dry_20;
                Daily_Empty_Release_Dry_40 = dailyEmptyReleaseList[0].Dry_40;
                Daily_Empty_Release_HQ_40 = dailyEmptyReleaseList[0].HQ_40;

                foreach (var item in yearlyExportDataList.TakeLast(2).ToList())
                {
                    Daily_Empty_Return_Dry_20 += item.Dry_20;
                    Daily_Empty_Return_Dry_40 += item.Dry_40;
                    Daily_Empty_Return_HQ_40 += item.HQ_40;
                }
                _yearlyExportData = new YearlyExportData(Daily_Empty_Release_Dry_20, Daily_Empty_Release_Dry_40, Daily_Empty_Release_HQ_40,
                    Daily_Empty_Return_Dry_20, Daily_Empty_Return_Dry_40, Daily_Empty_Return_HQ_40);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            return _yearlyExportData;
            Logger.WriteMethodFinished(_userName, nameof(FindYearlyExportData));
        }

        private void AddDailyContainerInventoryForBookedVolume(List<MstContainer> mstContainerList, MstPortschedule mstPortschedule)
        {
            Logger.WriteMethodStarted(_userName, nameof(AddDailyContainerInventoryForBookedVolume));
            try
            {
                var isSameSizeTypeHeight = false;
                var dry_20_86 = 0;
                var hg_20_86 = 0;
                var fr_20_86 = 0;
                var ot_20_86 = 0;
                var rf_20_86 = 0;
                var tk_20_86 = 0;
                var soc_20_86 = 0;
                var dry_40_86 = 0;
                var fr_40_86 = 0;
                var hq_40_96 = 0;
                var ot_40_86 = 0;
                var rf_40_86 = 0;
                var rh_40_96 = 0;
                var ot_40_96 = 0;
                var soc_40_96 = 0;

                foreach (var container in mstContainerList)
                {
                    if (container.ContainerSize == "20" && container.ContainerType == "DC" && container.ContainerHeight == "86")
                    {
                        isSameSizeTypeHeight = true;
                        dry_20_86 += 1;
                    }
                    else if (container.ContainerSize == "20" && container.ContainerType == "FR" && container.ContainerHeight == "86")
                    {
                        isSameSizeTypeHeight = true;
                        fr_20_86 += 1;
                    }
                    else if (container.ContainerSize == "20" && container.ContainerType == "OT" && container.ContainerHeight == "86")
                    {
                        isSameSizeTypeHeight = true;
                        ot_20_86 += 1;
                    }
                    else if (container.ContainerSize == "20" && container.ContainerType == "RF" && container.ContainerHeight == "86")
                    {
                        isSameSizeTypeHeight = true;
                        rf_20_86 += 1;
                    }
                    else if (container.ContainerSize == "20" && container.ContainerType == "TK" && container.ContainerHeight == "86")
                    {
                        isSameSizeTypeHeight = true;
                        tk_20_86 += 1;
                    }
                    else if (container.ContainerSize == "40" && container.ContainerType == "DC" && container.ContainerHeight == "86")
                    {
                        isSameSizeTypeHeight = true;
                        dry_40_86 += 1;
                    }
                    else if (container.ContainerSize == "40" && container.ContainerType == "FR" && container.ContainerHeight == "86")
                    {
                        isSameSizeTypeHeight = true;
                        fr_40_86 += 1;
                    }
                    else if (container.ContainerSize == "40" && container.ContainerType == "HQ" && container.ContainerHeight == "96")
                    {
                        isSameSizeTypeHeight = true;
                        hq_40_96 += 1;
                    }
                    else if (container.ContainerSize == "40" && container.ContainerType == "OT" && container.ContainerHeight == "86")
                    {
                        isSameSizeTypeHeight = true;
                        ot_40_86 += 1;
                    }
                    else if (container.ContainerSize == "40" && container.ContainerType == "RF" && container.ContainerHeight == "86")
                    {
                        isSameSizeTypeHeight = true;
                        rf_40_86 += 1;
                    }
                    else if (container.ContainerSize == "40" && container.ContainerType == "RH" && container.ContainerHeight == "96")
                    {
                        isSameSizeTypeHeight = true;
                        rh_40_96 += 1;
                    }
                    else if (container.ContainerSize == "40" && container.ContainerType == "OT" && container.ContainerHeight == "96")
                    {
                        isSameSizeTypeHeight = true;
                        ot_40_96 += 1;
                    }
                }

                if (isSameSizeTypeHeight == false) return;

                _reportOutputForBookedVolumeList.Add(new ReportOutputForBookedVolume(mstPortschedule, dry_20_86, hg_20_86, fr_20_86, ot_20_86, rf_20_86, tk_20_86, soc_20_86, dry_40_86, fr_40_86,
                    hq_40_96, ot_40_86, rf_40_86, rh_40_96, ot_40_96, soc_40_96));
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AddDailyContainerInventoryForBookedVolume));
        }

        private bool IsOverReportOutputForSTMListCount()
        {
            return _reportOutputForBookedVolumeList?.Count(x => x is not null) >= 16;
        }

        private async ValueTask PrepareDataForReportOutputForIAL()
        {
            Logger.WriteMethodStarted(_userName, nameof(PrepareDataForReportOutputForIAL));
            try
            {
                _reportOutputForIALList.Clear();
                var mstContainerList = await MstContainerQueryService.FetchByShippingCdAsync(_shippingCdForReportOutput);

                var fvImportFullList = mstContainerList?.FindByInventoryStatus("IFDS");
                await AddDailyContainerInventoryForIAL(fvImportFullList);

                var fuImportFullOutList = mstContainerList?.FindByInventoryStatus("IFGO");
                await AddDailyContainerInventoryForIAL(fuImportFullOutList);

                var maa = mstContainerList?.FindByRankCd("SA");
                await AddDailyDryAndHighCubeContainerInventoryForIAL(maa);

                var mabForDryAndHighCube = mstContainerList?.FindByRankCd("SB");
                var mabForReeferOpenTopAndFlatRack = mstContainerList?.FindByRankCdNotLike("D");
                await AddDailyContainerInventoryForIAL(mabForDryAndHighCube, mabForReeferOpenTopAndFlatRack);

                var mac = mstContainerList?.FindByRankCd("SC");
                await AddDailyDryAndHighCubeContainerInventoryForIAL(mac);

                var mad = mstContainerList?.FindByRankCdNotStartWithAndNotLike("D", "SA", "SB", "SC");
                await AddDailyDryAndHighCubeContainerInventoryForIAL(mad);

                var repair = mstContainerList?.FindByRankCdLike("D");
                await AddDailyContainerInventoryForIAL(repair);

                var msEmptyOutput = mstContainerList?.FindByInventoryStatus("EEGO");
                await AddDailyContainerInventoryForIAL(msEmptyOutput);

                var flEmptyFullIn = mstContainerList?.FindByInventoryStatus("EFGI");
                await AddDailyContainerInventoryForIAL(flEmptyFullIn);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PrepareDataForReportOutputForIAL));
        }

        private async ValueTask AddDailyContainerInventoryForIAL(List<MstContainer> mstContainerList)
        {
            Logger.WriteMethodStarted(_userName, nameof(AddDailyContainerInventoryForIAL));
            try
            {
                var dry20 = 0;
                var dry40 = 0;
                var dry96 = 0;
                var reefer20 = 0;
                var reefer96 = 0;
                var openTop20 = 0;
                var openTop40 = 0;
                var flatRack20 = 0;
                var flatRack40 = 0;

                foreach (var container in mstContainerList)
                {
                    if (container.ContainerSize == "20" && container.ContainerType == "DC" && container.ContainerHeight == "86")
                        dry20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "DC" && container.ContainerHeight == "86")
                        dry40 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "HQ" && container.ContainerHeight == "96")
                        dry96 += 1;

                    else if (container.ContainerSize == "20" && container.ContainerType == "RF" && container.ContainerHeight == "86")
                        reefer20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "RH" && container.ContainerHeight == "96")
                        reefer96 += 1;

                    else if (container.ContainerSize == "20" && container.ContainerType == "OT" && container.ContainerHeight == "86")
                        openTop20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "OT" && container.ContainerHeight == "86")
                        openTop40 += 1;

                    else if (container.ContainerSize == "20" && container.ContainerType == "FR" && container.ContainerHeight == "86")
                        flatRack20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "FR" && container.ContainerHeight == "86")
                        flatRack40 += 1;
                }
                _reportOutputForIALList.Add(new ReportOutputForIAL(dry20, dry40, dry96, reefer20, reefer96, openTop20, openTop40, flatRack20, flatRack40));
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AddDailyContainerInventoryForIAL));
        }

        private async ValueTask AddDailyContainerInventoryForIAL(List<MstContainer> mstContainerList1, List<MstContainer> mstContainerList2)
        {
            Logger.WriteMethodStarted(_userName, nameof(AddDailyContainerInventoryForIAL));
            try
            {
                var dry20 = 0;
                var dry40 = 0;
                var dry96 = 0;
                var reefer20 = 0;
                var reefer96 = 0;
                var openTop20 = 0;
                var openTop40 = 0;
                var flatRack20 = 0;
                var flatRack40 = 0;

                foreach (var container in mstContainerList1)
                {
                    if (container.ContainerSize == "20" && container.ContainerType == "DC" && container.ContainerHeight == "86")
                        dry20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "DC" && container.ContainerHeight == "86")
                        dry40 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "HQ" && container.ContainerHeight == "96")
                        dry96 += 1;
                }

                foreach (var container in mstContainerList2)
                {
                    if (container.ContainerSize == "20" && container.ContainerType == "RF" && container.ContainerHeight == "86")
                        reefer20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "RH" && container.ContainerHeight == "96")
                        reefer96 += 1;

                    else if (container.ContainerSize == "20" && container.ContainerType == "OT" && container.ContainerHeight == "86")
                        openTop20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "OT" && container.ContainerHeight == "86")
                        openTop40 += 1;

                    else if (container.ContainerSize == "20" && container.ContainerType == "FR" && container.ContainerHeight == "86")
                        flatRack20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "FR" && container.ContainerHeight == "86")
                        flatRack40 += 1;
                }

                _reportOutputForIALList.Add(new ReportOutputForIAL(dry20, dry40, dry96, reefer20, reefer96, openTop20, openTop40, flatRack20, flatRack40));
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AddDailyContainerInventoryForIAL));
        }

        private async ValueTask AddDailyDryAndHighCubeContainerInventoryForIAL(List<MstContainer> mstContainerList)
        {
            Logger.WriteMethodStarted(_userName, nameof(AddDailyDryAndHighCubeContainerInventoryForIAL));
            try
            {
                var dry20 = 0;
                var dry40 = 0;
                var dry96 = 0;
                var reefer20 = 0;
                var reefer96 = 0;
                var openTop20 = 0;
                var openTop40 = 0;
                var flatRack20 = 0;
                var flatRack40 = 0;

                foreach (var container in mstContainerList)
                {
                    if (container.ContainerSize == "20" && container.ContainerType == "DC" && container.ContainerHeight == "86")
                        dry20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "DC" && container.ContainerHeight == "86")
                        dry40 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "HQ" && container.ContainerHeight == "96")
                        dry96 += 1;
                }
                _reportOutputForIALList.Add(new ReportOutputForIAL(dry20, dry40, dry96, reefer20, reefer96, openTop20, openTop40, flatRack20, flatRack40));
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AddDailyDryAndHighCubeContainerInventoryForIAL));
        }

        private async ValueTask DownloadReportOutputForIAL()
        {
            Logger.WriteMethodStarted(_userName, nameof(DownloadReportOutputForIAL));
            try
            {
                var reportOutputAttachmentFile = "IAL.xlsx";
                var templateFilePath = "wwwroot/template/";

                var templateAbsoluteFilePath = Path.Combine(templateFilePath, reportOutputAttachmentFile);

                var excelWorkbook = await _excelReader.ReadAll(templateAbsoluteFilePath);

                var exportStream = await _excelWriter.ReportOutputExcelWriterForIAL(excelWorkbook, _reportOutputForIALList);
                exportStream.Position = 0;

                await FileDownloader.DownloadAsync(exportStream, reportOutputAttachmentFile);

                excelWorkbook = null;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DownloadReportOutputForIAL));
        }

        private async ValueTask PrepareDataForReportOutputForSTM()
        {
            Logger.WriteMethodStarted(_userName, nameof(PrepareDataForReportOutputForSTM));
            try
            {
                _reportOutputForSTMList.Clear();
                var mstContainerList = await MstContainerQueryService.FetchByShippingCdAsync(_shippingCdForReportOutput);

                _shippingNameEng = _msmShippingLineList.FindShippingNmEngByShippingCd(_shippingCdForReportOutput);
                var RC2ContinerInfoIds = _yotYardList.FindByYardBlockId("RC2");
                var RC2List = mstContainerList.FindByContainerInfoIdList(RC2ContinerInfoIds);

                var importFullInDF = RC2List?.FindByInventoryStatus("IFDS");
                await AddDailyContainerInventoryForSTM(importFullInDF);

                var importFullOutFC = mstContainerList?.FindByInventoryStatus("IFGO");
                await AddDailyContainerInventoryForSTM(importFullOutFC);

                var mtyContainerInECDSouncd = mstContainerList?.FindByRankCdLike("S");
                await AddDailyContainerInventoryForSTM(mtyContainerInECDSouncd);

                var mtyContainerInECDDamaged = mstContainerList?.FindByRankCdLike("D");
                await AddDailyContainerInventoryForSTM(mtyContainerInECDDamaged);

                var mtyOutInShipperHand = mstContainerList?.FindByInventoryStatus("EEGO");
                await AddDailyContainerInventoryForSTM(mtyOutInShipperHand);

                var allContiner = RC2List?.FindByInventoryStatus("EFGI");
                await AddDailyContainerInventoryForSTM(allContiner);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PrepareDataForReportOutputForSTM));
        }

        private async ValueTask AddDailyContainerInventoryForSTM(List<MstContainer>? mstContainerList)
        {
            Logger.WriteMethodStarted(_userName, nameof(AddDailyContainerInventoryForSTM));
            try
            {
                var dry_20_86 = 0;
                var hg_20_86 = 0;
                var fr_20_86 = 0;
                var ot_20_86 = 0;
                var rf_20_86 = 0;
                var tk_20_86 = 0;
                var soc_20_86 = 0;
                var dry_40_86 = 0;
                var fr_40_86 = 0;
                var hq_40_96 = 0;
                var ot_40_86 = 0;
                var rf_40_86 = 0;
                var rh_40_96 = 0;
                var ot_40_96 = 0;
                var soc_40_96 = 0;

                foreach (var container in mstContainerList)
                {
                    if (container.ContainerSize == "20" && container.ContainerType == "DC" && container.ContainerHeight == "86" && container.IsSoc != true)
                        dry_20_86 += 1;

                    else if (container.ContainerSize == "20" && container.ContainerType == "FR" && container.ContainerHeight == "86" && container.IsSoc != true)
                        fr_20_86 += 1;

                    else if (container.ContainerSize == "20" && container.ContainerType == "OT" && container.ContainerHeight == "86" && container.IsSoc != true)
                        ot_20_86 += 1;

                    else if (container.ContainerSize == "20" && container.ContainerType == "RF" && container.ContainerHeight == "86" && container.IsSoc != true)
                        rf_20_86 += 1;

                    else if (container.ContainerSize == "20" && container.ContainerType == "TK" && container.ContainerHeight == "86" && container.IsSoc != true)
                        tk_20_86 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "DC" && container.ContainerHeight == "86" && container.IsSoc != true)
                        dry_40_86 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "FR" && container.ContainerHeight == "86" && container.IsSoc != true)
                        fr_40_86 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "HQ" && container.ContainerHeight == "96" && container.IsSoc != true)
                        hq_40_96 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "OT" && container.ContainerHeight == "86" && container.IsSoc != true)
                        ot_40_86 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "RF" && container.ContainerHeight == "86" && container.IsSoc != true)
                        rf_40_86 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "RH" && container.ContainerHeight == "96" && container.IsSoc != true)
                        rh_40_96 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "OT" && container.ContainerHeight == "96" && container.IsSoc != true)
                        ot_40_96 += 1;
                }

                _reportOutputForSTMList.Add(new ReportOutputForSTM(dry_20_86, hg_20_86, fr_20_86, ot_20_86, rf_20_86, tk_20_86, soc_20_86, dry_40_86, fr_40_86,
                    hq_40_96, ot_40_86, rf_40_86, rh_40_96, ot_40_96, soc_40_96));
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AddDailyContainerInventoryForSTM));
        }

        private async ValueTask DownloadReportOutputForSTM()
        {
            Logger.WriteMethodStarted(_userName, nameof(DownloadReportOutputForSTM));
            try
            {
                var reportOutputAttachmentFile = "STM.xlsx";
                var templateFilePath = "wwwroot/template/";

                var templateAbsoluteFilePath = Path.Combine(templateFilePath, reportOutputAttachmentFile);

                var excelWorkbook = await _excelReader.ReadAll(templateAbsoluteFilePath);

                var exportStream = await _excelWriter.ReportOutputExcelWriterForSTM(excelWorkbook, _reportOutputForSTMList, _reportOutputForBookedVolumeList, _shippingNameEng);
                exportStream.Position = 0;

                await FileDownloader.DownloadAsync(exportStream, reportOutputAttachmentFile);

                excelWorkbook = null;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DownloadReportOutputForSTM));
        }

        private async ValueTask PrepareDataForReportOutputForWHL()
        {
            Logger.WriteMethodStarted(_userName, nameof(PrepareDataForReportOutputForWHL));
            try
            {
                _reportOutputForWHLList.Clear();
                var mstContainerList = await MstContainerQueryService.FetchByShippingCdAsync(_shippingCdForReportOutput);

                var importFull = mstContainerList?.FindByInventoryStatus("IFDS");
                await AddDailyContainerInventoryForWHL(importFull);

                var importFullOut = mstContainerList?.FindByInventoryStatus("IFGO");
                await AddDailyContainerInventoryForWHL(importFullOut);

                var soundA = mstContainerList?.FindByRankCd("SA");
                await AddDailyDryAndHighCubeContainerInventoryForWHL(soundA);

                var soundB = mstContainerList?.FindByRankCd("SB");
                await AddDailyDryAndHighCubeContainerInventoryForWHL(soundB);

                var soundC1 = mstContainerList?.FindByRankCd("SC");
                await AddDailyDryAndHighCubeContainerInventoryForWHL(soundC1);

                var soundC2ForDryAndHighCube = mstContainerList?.FindByRankCdNotStartWithAndNotLike("D", "SA", "SB", "SC");
                var soundC2ForReeferOpenTopAndFlatRack = mstContainerList?.FindByRankCdNotLike("D");
                await AddDailyContainerInventoryForWHL(soundC2ForDryAndHighCube, soundC2ForReeferOpenTopAndFlatRack);

                var dlAfterRepair = mstContainerList?.FindByRankCdLike("D");
                await AddDailyContainerInventoryForWHL(dlAfterRepair);

                var msEmptyOutput = mstContainerList?.FindByInventoryStatus("EEGO");
                await AddDailyContainerInventoryForWHL(msEmptyOutput);

                var flEmptyFullIn = mstContainerList?.FindByInventoryStatus("EFGI");
                await AddDailyContainerInventoryForWHL(flEmptyFullIn);

                var workEndDate = CalculateWorkEndDate();

                var dailyEmptyRelease = mstContainerList?.FindByInventoryStatus("EEGO");
                var containerInfoIdListForDailyemptyrelease = await YotWorkResultQueryService.FetchByDailyEmptyRelease(workEndDate);
                dailyEmptyRelease = dailyEmptyRelease.FindByContainerInfoIdList(containerInfoIdListForDailyemptyrelease);
                await AddDailyContainerInventoryForWHL(dailyEmptyRelease);

                var dailyEmptyReturn = mstContainerList?.FindByInventoryStatus("IEGI");
                var containerInfoIdListFordailyEmptyReturnMA = await YotWorkResultQueryService.FetchByDailyEmptyReturn(workEndDate);
                var dailyEmptyReturnMA = dailyEmptyReturn.FindByContainerInfoIdList(containerInfoIdListFordailyEmptyReturnMA);
                await AddDailyContainerInventoryForWHL(dailyEmptyReturnMA);

                var containerInfoIdListFordailyEmptyReturnDL = await YotWorkResultQueryService.FetchByDailyEmptyReturn("D", workEndDate);
                var dailyEmptyReturnDL = dailyEmptyReturn.FindByContainerInfoIdList(containerInfoIdListFordailyEmptyReturnDL);
                await AddDailyContainerInventoryForWHL(dailyEmptyReturnDL);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PrepareDataForReportOutputForWHL));
        }

        private async ValueTask AddDailyContainerInventoryForWHL(List<MstContainer>? mstContainerList)
        {
            Logger.WriteMethodStarted(_userName, nameof(AddDailyContainerInventoryForWHL));
            try
            {
                var dry_20 = 0;
                var dry_40 = 0;
                var hq_40 = 0;
                var reefer_20 = 0;
                var reefer_40 = 0;
                var openTop_20 = 0;
                var openTop_40 = 0;
                var flatRack_20 = 0;
                var flatRack_40 = 0;

                foreach (var container in mstContainerList)
                {
                    if (container.ContainerSize == "20" && container.ContainerType == "DC" && container.ContainerHeight == "86")
                        dry_20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "DC" && container.ContainerHeight == "86")
                        dry_40 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "HQ" && container.ContainerHeight == "96")
                        hq_40 += 1;

                    else if (container.ContainerSize == "20" && container.ContainerType == "RF" && container.ContainerHeight == "86")
                        reefer_20 += 1;

                    else if (container.ContainerSize == "40" && (container.ContainerType == "RF" || container.ContainerType == "RH")
                        && (container.ContainerHeight == "86" || container.ContainerHeight == "96"))
                        reefer_40 += 1;

                    else if (container.ContainerSize == "20" && container.ContainerType == "OT" && container.ContainerHeight == "86")
                        openTop_20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "OT" && container.ContainerHeight == "86")
                        openTop_40 += 1;

                    else if (container.ContainerSize == "20" && container.ContainerType == "FR" && container.ContainerHeight == "86")
                        flatRack_20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "FR" && container.ContainerHeight == "86")
                        flatRack_40 += 1;
                }

                _reportOutputForWHLList.Add(new ReportOutputForWHL(dry_20, dry_40, hq_40, reefer_20, reefer_40, openTop_20, openTop_40, flatRack_20, flatRack_40));
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AddDailyContainerInventoryForWHL));
        }

        private async ValueTask AddDailyContainerInventoryForWHL(List<MstContainer>? mstContainerList1, List<MstContainer>? mstContainerList2)
        {
            Logger.WriteMethodStarted(_userName, nameof(AddDailyContainerInventoryForWHL));
            try
            {
                var dry_20 = 0;
                var dry_40 = 0;
                var hq_40 = 0;
                var reefer_20 = 0;
                var reefer_40 = 0;
                var openTop_20 = 0;
                var openTop_40 = 0;
                var flatRack_20 = 0;
                var flatRack_40 = 0;

                foreach (var container in mstContainerList1)
                {
                    if (container.ContainerSize == "20" && container.ContainerType == "DC" && container.ContainerHeight == "86")
                        dry_20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "DC" && container.ContainerHeight == "86")
                        dry_40 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "HQ" && container.ContainerHeight == "96")
                        hq_40 += 1;
                }

                foreach (var container in mstContainerList2)
                {
                    if (container.ContainerSize == "20" && container.ContainerType == "RF" && container.ContainerHeight == "86")
                        reefer_20 += 1;

                    else if (container.ContainerSize == "40" && (container.ContainerType == "RF" || container.ContainerType == "RH")
                        && (container.ContainerHeight == "86" || container.ContainerHeight == "96"))
                        reefer_40 += 1;

                    else if (container.ContainerSize == "20" && container.ContainerType == "OT" && container.ContainerHeight == "86")
                        openTop_20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "OT" && container.ContainerHeight == "86")
                        openTop_40 += 1;

                    else if (container.ContainerSize == "20" && container.ContainerType == "FR" && container.ContainerHeight == "86")
                        flatRack_20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "FR" && container.ContainerHeight == "86")
                        flatRack_40 += 1;
                }

                _reportOutputForWHLList.Add(new ReportOutputForWHL(dry_20, dry_40, hq_40, reefer_20, reefer_40, openTop_20, openTop_40, flatRack_20, flatRack_40));
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AddDailyContainerInventoryForWHL));
        }

        private async ValueTask AddDailyDryAndHighCubeContainerInventoryForWHL(List<MstContainer>? mstContainerList)
        {
            Logger.WriteMethodStarted(_userName, nameof(AddDailyDryAndHighCubeContainerInventoryForWHL));
            try
            {
                var dry_20 = 0;
                var dry_40 = 0;
                var hq_40 = 0;
                var reefer_20 = 0;
                var reefer_40 = 0;
                var openTop_20 = 0;
                var openTop_40 = 0;
                var flatRack_20 = 0;
                var flatRack_40 = 0;

                foreach (var container in mstContainerList)
                {
                    if (container.ContainerSize == "20" && container.ContainerType == "DC" && container.ContainerHeight == "86")
                        dry_20 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "DC" && container.ContainerHeight == "86")
                        dry_40 += 1;

                    else if (container.ContainerSize == "40" && container.ContainerType == "HQ" && container.ContainerHeight == "96")
                        hq_40 += 1;
                }

                _reportOutputForWHLList.Add(new ReportOutputForWHL(dry_20, dry_40, hq_40, reefer_20, reefer_40, openTop_20, openTop_40, flatRack_20, flatRack_40));
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AddDailyDryAndHighCubeContainerInventoryForWHL));
        }

        private async ValueTask DownloadReportOutputForWHL()
        {
            Logger.WriteMethodStarted(_userName, nameof(DownloadReportOutputForWHL));
            try
            {
                var reportOutputAttachmentFile = "WHL.xlsx";
                var templateFilePath = "wwwroot/template/";

                var templateAbsoluteFilePath = Path.Combine(templateFilePath, reportOutputAttachmentFile);

                var excelWorkbook = await _excelReader.ReadAll(templateAbsoluteFilePath);

                var exportStream = await _excelWriter.ReportOutputExcelWriterForWHL(excelWorkbook, _reportOutputForWHLList);
                exportStream.Position = 0;

                await FileDownloader.DownloadAsync(exportStream, reportOutputAttachmentFile);

                excelWorkbook = null;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DownloadReportOutputForWHL));
        }

        private async ValueTask PrepareDataForReportOutputForYML()
        {
            Logger.WriteMethodStarted(_userName, nameof(PrepareDataForReportOutputForYML));
            try
            {
                _reportOutputForYMLList.Clear();
                var mstContainerList = await MstContainerQueryService.FetchByShippingCdAsync(_shippingCdForReportOutput);
                var RC2ContinerInfoIds = _yotYardList.FindByYardBlockId("RC2");
                var RC2List = mstContainerList.FindByContainerInfoIdList(RC2ContinerInfoIds);
                var RC2ListForES = mstContainerList.FindListForES();
                var RC2ListForFC = mstContainerList.FindListForFC("RC2");
                await AddDailyContainerInventoryForYML(RC2List, RC2ListForFC, RC2ListForES);

                var RC4ContinerInfoIds = _yotYardList.FindByYardBlockId("RC4");
                var RC4List = mstContainerList.FindByContainerInfoIdList(RC4ContinerInfoIds);
                var RC4ListForFC = mstContainerList.FindListForFC("RC4");
                await AddDailyContainerInventoryForYML(RC4List, RC4ListForFC);

                var RC6ContinerInfoIds = _yotYardList.FindByYardBlockId("RC6");
                var RC6List = mstContainerList.FindByContainerInfoIdList(RC6ContinerInfoIds);
                var RC6ListForFC = mstContainerList.FindListForFC("RC6");
                await AddDailyContainerInventoryForYML(RC6List, RC6ListForFC);

                var C13ContinerInfoIds = _yotYardList.FindByYardBlockId("C13");
                var C13List = mstContainerList.FindByContainerInfoIdList(C13ContinerInfoIds);
                var C13ListForFC = mstContainerList.FindListForFC("C13");
                await AddDailyContainerInventoryForYML(C13ListForFC, C13ListForFC);

                var C16ContinerInfoIds = _yotYardList.FindByYardBlockId("C16");
                var C16List = mstContainerList.FindByContainerInfoIdList(C16ContinerInfoIds);
                var C16ListForFC = mstContainerList.FindListForFC("C16");

                var C17ContinerInfoIds = _yotYardList.FindByYardBlockId("C17");
                var C17List = mstContainerList.FindByContainerInfoIdList(C17ContinerInfoIds);
                var C17ListForFC = mstContainerList.FindListForFC("C17");

                var mstConatinerListForC167 = C16List.Concat(C17List).ToList();
                var FCListForC167 = C16ListForFC.Concat(C17ListForFC).ToList();
                await AddDailyContainerInventoryForYML(mstConatinerListForC167, FCListForC167);

                var C18ContinerInfoIds = _yotYardList.FindByYardBlockId("C18");
                var C18List = mstContainerList.FindByContainerInfoIdList(C18ContinerInfoIds);
                var C18ListForFC = mstContainerList.FindListForFC("C18");
                await AddDailyContainerInventoryForYML(C18List, C18ListForFC);

                var Y01ContinerInfoIds = _yotYardList.FindByYardBlockId("Y01");
                var Y01List = mstContainerList.FindByContainerInfoIdList(Y01ContinerInfoIds);
                var Y01ListForFC = mstContainerList.FindListForFC("Y01");
                await AddDailyContainerInventoryForYML(Y01List, Y01ListForFC);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PrepareDataForReportOutputForYML));
        }

        private async ValueTask AddDailyContainerInventoryForYML(List<MstContainer>? mstContainerList, List<MstContainer>? mstContainerListForIFGO = null, List<MstContainer>? mstContainerListForEEGO = null)
        {
            Logger.WriteMethodStarted(_userName, nameof(AddDailyContainerInventoryForYML));
            try
            {
                mstContainerList ??= new List<MstContainer>();
                mstContainerListForEEGO ??= new List<MstContainer>();
                mstContainerListForIFGO ??= new List<MstContainer>();

                List<ContainerSpecificationForMS176> containerSpecificationList = new List<ContainerSpecificationForMS176>();
                containerSpecificationList.Add(new ContainerSpecificationForMS176("20", "DC", "86"));
                containerSpecificationList.Add(new ContainerSpecificationForMS176("20", "RF", "86"));
                containerSpecificationList.Add(new ContainerSpecificationForMS176("20", "FR", "86"));
                containerSpecificationList.Add(new ContainerSpecificationForMS176("20", "OT", "86"));
                containerSpecificationList.Add(new ContainerSpecificationForMS176("20", "TK", "80"));
                containerSpecificationList.Add(new ContainerSpecificationForMS176("20", "TK", "86"));
                containerSpecificationList.Add(new ContainerSpecificationForMS176("40", "DC", "86"));
                containerSpecificationList.Add(new ContainerSpecificationForMS176("40", "HQ", "96"));
                containerSpecificationList.Add(new ContainerSpecificationForMS176("40", "RF", "86"));
                containerSpecificationList.Add(new ContainerSpecificationForMS176("40", "RH", "96"));
                containerSpecificationList.Add(new ContainerSpecificationForMS176("40", "FR", "86"));
                containerSpecificationList.Add(new ContainerSpecificationForMS176("40", "OT", "86"));

                var yotWorkResultList = await YotWorkResultQueryService.FetchByContainerInfoIdsAsync(mstContainerList.Select(x => x.ContainerInfoId).ToList());
                foreach (var containerSpec in containerSpecificationList)
                {
                    _reportOutputForYMLList.Add(new ReportOutputForYML(yotWorkResultList, mstContainerList, mstContainerListForIFGO, mstContainerListForEEGO, containerSpec));
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AddDailyContainerInventoryForYML));
        }

        private async ValueTask DownloadReportOutputForYML()
        {
            Logger.WriteMethodStarted(_userName, nameof(DownloadReportOutputForYML));
            try
            {
                var reportOutputAttachmentFile = "YML.xlsx";
                var templateFilePath = "wwwroot/template/";

                var templateAbsoluteFilePath = Path.Combine(templateFilePath, reportOutputAttachmentFile);

                var excelWorkbook = await _excelReader.ReadAll(templateAbsoluteFilePath);

                var exportStream = await _excelWriter.ReportOutputExcelWriterForYML(excelWorkbook, _reportOutputForYMLList);
                exportStream.Position = 0;

                await FileDownloader.DownloadAsync(exportStream, reportOutputAttachmentFile);

                excelWorkbook = null;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DownloadReportOutputForYML));
        }

        private void ValidateForReportOutput()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateForReportOutput));
            try
            {
                ResetInputErrorForReport();

                if (string.IsNullOrWhiteSpace(_shippingCdForReportOutput))
                {
                    _errorMessageList.Add("「船社」が選択されていません。");
                    _shippingCdForReportOutputBackColor = DefaultColor.ErrorColor;
                }

                if (_reportOutputFormat == "選択してください")
                {
                    _errorMessageList.Add("「レポート出力フォーマット」が選択されていません。");
                    _reportOutputFormatBackColor = DefaultColor.ErrorColor;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateForReportOutput));
        }

        private void ResetInputErrorForReport()
        {
            Logger.WriteMethodStarted(_userName, nameof(ResetInputErrorForReport));
            try
            {
                _shippingCdForReportOutputBackColor = DefaultColor.BackColor;
                _reportOutputFormatBackColor = DefaultColor.BackColor;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ResetInputErrorForReport));
        }

        private async ValueTask CreateReportExcelDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateReportExcelDataAsync));
            try
            {
                _containerInventoryList = new();

                await LoadContainerInventoryDataAsync();

                if (_errorMessageList.Any()) return;

                CreateContainerInventoryHeaderForExcel();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateReportExcelDataAsync));
        }

        private async ValueTask LoadContainerInventoryDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadContainerInventoryDataAsync));
            try
            {
                _mstContainerList = await MstContainerQueryService.FetchByTerminalCdShippingCdRankCdAndInventoryStatusAsync(_terminalCd, _shippingCd, _damageRankMajorItem, _damageRankSmallItem, _statusCd);

                if (!IsExitMstContainer())
                {
                    _errorMessageList.Add("コンテナリストが存在しません。");
                    return;
                }

                _shippingNameEng = string.IsNullOrEmpty(_shippingCd) ? "" : _msmShippingLineList.FindShippingNmEngByShippingCd(_shippingCd);

                var importContainerList = new List<MstContainer>();
                var exportContainerList = new List<MstContainer>();
                var emptyContainerList = new List<MstContainer>();
                var mstContainerList = new List<MstContainer>();

                if (_cargoType == "" || _cargoType == "Import")
                {
                    var importPortscheduleIdList = await MstPortscheduleQueryService.FetchImportContainersAsync();
                    var blIdList = await MstBlQueryService.FetchByPortscheduleIdListAsync(importPortscheduleIdList);
                    importContainerList = _mstContainerList.FindImportContainerList(blIdList);
                    mstContainerList.AddRange(importContainerList);
                }

                if (_cargoType == "" || _cargoType == "Export")
                {
                    var exportPortscheduleIdList = await MstPortscheduleQueryService.FetchExportContainersAsync();
                    var bookingIdList = await MstBookingQueryService.FetchByPortscheduleIdListAsync(exportPortscheduleIdList);
                    exportContainerList = _mstContainerList.FindExportContainerList(bookingIdList);
                    mstContainerList.AddRange(exportContainerList);
                }

                if (_cargoType == "" || _cargoType == "Empty")
                {
                    emptyContainerList = _mstContainerList.FindEmptyContainerList();
                    mstContainerList.AddRange(emptyContainerList);
                }

                int rowNo = 0;
                foreach (var container in mstContainerList)
                {
                    rowNo++;

                    var mstContainer = await MstContainerQueryService.FetchByContainerNoAsync(container.ContainerNo);
                    var yotWorkResultForIO = _yotWorkResultList.FindByOperationCdAndContainerInfoIdAsync("IO", mstContainer.ContainerInfoId);
                    var yotWorkResultForVI = _yotWorkResultList.FindByOperationCdAndContainerInfoIdAsync("VI", mstContainer.ContainerInfoId);
                    var yard = await YotYardQueryService.FetchByContainerInfoIdAsync(container.ContainerInfoId);
                    var mstDamage = _mstDamageList.FindByContainerInfoId(container.ContainerInfoId);

                    if (mstDamage == null)
                        mstDamage = new MstDamage();

                    var msmDetensionSettings = _msmDetensionSettingList.FindByShippingCdAndContainerSizeAndTypeAsync(_shippingCd, container.ContainerSize, container.ContainerType);
                    int? detentionOverDays = 0;

                    if (msmDetensionSettings != null && yotWorkResultForIO?.WorkEndDt != null)
                    {
                        if (yotWorkResultForVI?.WorkEndDt != null)
                            detentionOverDays = await FindDetensionOverDays(msmDetensionSettings, yotWorkResultForIO?.WorkEndDt, yotWorkResultForVI?.WorkEndDt);
                        else
                            detentionOverDays = await FindDetensionOverDays(msmDetensionSettings, yotWorkResultForIO?.WorkEndDt, DateTime.Now);
                    }

                    _containerInventoryList.Add(new ContainerInventoryListForCsv(rowNo, container, yotWorkResultForIO, yotWorkResultForVI, mstDamage, detentionOverDays, yard));
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadContainerInventoryDataAsync));
        }

        private async ValueTask<int?> FindDetensionOverDays(MsmDetensionSetting msmDetensionSetting, DateTime? startDate, DateTime? endDate)
        {
            Logger.WriteMethodStarted(_userName, nameof(FindDetensionOverDays));
            var detensionDays = 0;
            try
            {
                var totalDayCount = 0;

                if (msmDetensionSetting.FreetimeStartPointType != 2)
                    startDate = startDate.Value.AddDays(1);

                if (endDate.Value >= startDate.Value)
                    totalDayCount = 1 + endDate.Value.Subtract(startDate.Value).Days;

                var retensionDateList = Enumerable.Range(0, totalDayCount)
                    .Select(offset => startDate.Value.AddDays(offset).ToString("yyyy/MM/dd"))
                    .ToList();

                if (msmDetensionSetting.IsCountedIncludingPublicHolidays == false)
                {
                    var holidayDateList = _msmHolidayList.FindByStartDateAndEndDateAsync((DateTime)startDate, (DateTime)endDate);
                    retensionDateList = retensionDateList.Except(holidayDateList).ToList();
                }

                if (msmDetensionSetting.IsCountedIncludingSaturdays == false)
                {
                    var saturdayList = Enumerable.Range(0, totalDayCount)
                        .Select(offset => startDate.Value.AddDays(offset))
                        .Where(date => date.DayOfWeek == DayOfWeek.Saturday);

                    retensionDateList = retensionDateList.Except(saturdayList.Select(c => c.ToString("yyyy/MM/dd"))).ToList();
                }

                if (msmDetensionSetting.IsCountedIncludingSundays == false)
                {
                    var sundayList = Enumerable.Range(0, totalDayCount)
                        .Select(offset => startDate.Value.AddDays(offset))
                        .Where(date => date.DayOfWeek == DayOfWeek.Sunday);

                    retensionDateList = retensionDateList.Except(sundayList.Select(c => c.ToString("yyyy/MM/dd"))).ToList();
                }

                if (msmDetensionSetting.NumberOfFreetimeDays >= retensionDateList.Count())
                    detensionDays = 0;
                else
                    detensionDays = Convert.ToInt32(retensionDateList.Count() - msmDetensionSetting.NumberOfFreetimeDays);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FindDetensionOverDays));
            return detensionDays;
        }

        private void CreateContainerInventoryHeaderForExcel()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateContainerInventoryHeaderForExcel));
            try
            {
                _containerInventoryList.Insert(0, new ContainerInventoryListForCsv
                {
                    No = "No",
                    ContainerNo = "CONTAINER NO",
                    ContainerSize = "SZ",
                    ContainerType = "TP",
                    FullEmpty = "F/E",
                    OPE = "OPE",
                    ImpOrExp = "IMP/EXP",
                    BlNo = "B/L NO",
                    InventoryStatus = "INVENTORY STATUS",
                    StockPlace = "STOCK PLACE",
                    ReturnPlace = "RETURN PLACE",
                    OutDay = "OUT DAY",
                    InDay = "IN DAY",
                    DetentionOverDays = "DETENTION OVER DAYS",
                    SoundDamage = "SOUND/DAMAGE",
                    DamageRank = "DAMAGE RANK",
                    ReExportPeriod = "RE-EXPORT RERIOD"
                }); ;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CreateContainerInventoryHeaderForExcel));
        }

        private async ValueTask DownloadContainerInventoryListExcelFileAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DownloadContainerInventoryListExcelFileAsync));
            try
            {
                var exportStream = await _excelWriter.ExcelWriter(_containerInventoryList, _shippingNameEng);
                exportStream.Position = 0;
                var fileName = "Container Inventory List.xlsx";
                await FileDownloader.DownloadAsync(exportStream, fileName);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DownloadContainerInventoryListExcelFileAsync));
        }

        private bool IsExitMstContainer()
        {
            return _mstContainerList?.Any(x => x is not null) ?? false;
        }

        private async Task ListExcel_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ListExcel_OnClickAsync));
            try
            {
                await CreateReportExcelDataAsync();

                if (_errorMessageList.Any()) return;

                await DownloadContainerInventoryListExcelFileAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ListExcel_OnClickAsync));
        }

        private DateTime CalculateWorkEndDate()
        {
            Logger.WriteMethodStarted(_userName, nameof(CalculateWorkEndDate));
            DateTime workEndDate = new DateTime();
            try
            {
                var workEndTime = TimeSpan.Parse(WORK_END_TIME);
                var currentDateTime = DateTime.Now;

                if (currentDateTime > DateTime.Now.Date.Add(workEndTime))
                {
                    workEndDate = currentDateTime;
                    _isWorkEndDateToday = true;
                }
                else
                {
                    workEndDate = DateTime.Now.Date.AddMilliseconds(-1);
                    _isWorkEndDateToday = false;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CalculateWorkEndDate));
            return workEndDate;
        }
    }
}
