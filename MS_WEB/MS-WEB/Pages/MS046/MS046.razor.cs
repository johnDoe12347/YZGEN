using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using ClosedXML.Excel;
using MS_WEB.Shared;
using MS_WEB.Data.Cts;

namespace MS_WEB.Pages.MS046
{
    public partial class MS046 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS046;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstReeferMonitoringResultQueryService MstReeferMonitoringResultQueryService { get; set; } = null!;
        [Inject]
        public ICtstWorkResultQueryService CtstWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS046> Logger { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;

        private User _user = new();
        private ReeferMoniteringForView _inputReeferMonitering = new();
        private string _containerNumberBackColor = DefaultColor.BackColor;
        private string _vesselCdBackColor = DefaultColor.BackColor;
        private string _importVoyageNoBackColor = DefaultColor.BackColor;
        private string _exportVoyageNoBackColor = DefaultColor.BackColor;
        private MstPortschedule _portScheduleItem = new();
        private List<MstContainer> _reeferContainerList = new();
        private List<MstReeferMonitoringResult> _reeferMonitoringList = new();
        private List<MstReeferMonitoringResult> _reeferMonitoringListForOneContainer = new();
        private HashSet<string> _importVoyageNo = new();
        private HashSet<string> _exportVoyageNo = new();
        private IMs046ExcelReader _excelReader = new Ms046ExcelReader();
        private IMs046ExcelWriter _excelWriter = new Ms046ExcelWriter();
        private ExportExcelInformation _exportExcelItem = new();
        private List<DateTime> _towWeekList = new();
        private List<string> _errorMessages = new();
        private bool _showsErrorMessageModal = false;
        private bool _showsLoadingIcon = false;
        private List<ExportExcelInformation> _exportExcelItemList = new();
        private List<MstContainer> _importReeferContainerList = new();
        private List<MstContainer> _exportReeferContainerList = new();
        private MstPortschedule _importPortScheduleItem = new();
        private MstPortschedule _exportPortScheduleItem = new();

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                await SetUserInfomationAsync();
                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            var userName = await AuthenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(userName);
        }

        private async ValueTask CreateDisplayDataAsync()
        {
            var mstPortSchedules = await MstPortscheduleQueryService.FetchAllAsync();

            foreach (var mstPortschedule in mstPortSchedules)
            {
                _importVoyageNo.Add(mstPortschedule.ImpVoyageNo);
                _exportVoyageNo.Add(mstPortschedule.ExpVoyageNo);
            }
        }

        private async Task SearchContainerNumberButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                await ContainerDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void ValidateContainerNumber()
        {
            if (!_inputReeferMonitering.ContainerNo.MatchesContainerNoFormat())
            {
                _containerNumberBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「コンテナNo.」は半角英数字（大文字を許可）14桁以下で入力してください。");
                throw new InvalidOperationException();
            }
        }

        private async ValueTask SerchReeferContainerInformationAsync()
        {
            //コンテナ番号で検索→MstContainerテーブルのCreateDtが最新のものを1件だけ取得
            var reeferContainerItem = await MstContainerQueryService.FetchReeferContainerAsync(_inputReeferMonitering.ContainerNo, _user.OperatorCode.Value);
            if (reeferContainerItem is not null)
            {
                _reeferContainerList.Add(reeferContainerItem);
                return;
            }

            _containerNumberBackColor = DefaultColor.ErrorColor;
            _errorMessages.Add("「コンテナNo」に一致するリーファーコンテナがありません。");
            _errorMessages.Add("正しい「コンテナNo」を入力してください。");
            throw new InvalidOperationException();
        }

        private async ValueTask SerchPortScheduleInformationByContainerAsync()
        {
            _portScheduleItem = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(_reeferContainerList.First().PortScheduleId.Value);
            if (_portScheduleItem is not null) return;

            _reeferContainerList = new();
            _containerNumberBackColor = DefaultColor.ErrorColor;
            _errorMessages.Add("「コンテナNo」に該当する本船がありません。");
            _errorMessages.Add("正しい「コンテナNo」を入力してください。");
            throw new InvalidOperationException();
        }

        private async Task SearchVesselButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                await VesselDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void ClearDataList()
        {
            _portScheduleItem = new();
            _importPortScheduleItem = new();
            _exportPortScheduleItem = new();
            _importReeferContainerList = new();
            _exportReeferContainerList = new();
        }

        private void ValidatePortScheduler()
        {
            if (!_inputReeferMonitering.VesselCd.MatchesVesselCodeFormat())
            {
                _vesselCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「本船」は半角英数字(大文字)5文字以下で入力してください。");
            }
            if (!string.IsNullOrWhiteSpace(_inputReeferMonitering.ImportVoyageNo) && !_inputReeferMonitering.ImportVoyageNo.MatchesVoyageNumberFormat())
            {
                _importVoyageNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「揚VOY」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)11文字以内で入力してください。");
            }
            if (!string.IsNullOrWhiteSpace(_inputReeferMonitering.ExportVoyageNo) && !_inputReeferMonitering.ExportVoyageNo.MatchesVoyageNumberFormat())
            {
                _exportVoyageNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「積VOY」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)11文字以内で入力してください。");
            }
            if (string.IsNullOrWhiteSpace(_inputReeferMonitering.ImportVoyageNo) && string.IsNullOrWhiteSpace(_inputReeferMonitering.ExportVoyageNo))
            {
                _importVoyageNoBackColor = DefaultColor.ErrorColor;
                _exportVoyageNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("揚VOY/積VOYのいずれか、または両方を入力してください");
            }
            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private async ValueTask SerchPortScheduleInformationAsync()
        {
            List<MstPortschedule> mstPortschedule = null;

            if (!string.IsNullOrWhiteSpace(_inputReeferMonitering.VesselCd))
                mstPortschedule = await MstPortscheduleQueryService.FetchByVesselCdAndOperatorCdAsync(_inputReeferMonitering.VesselCd, _user.OperatorCode.Value);

            if (mstPortschedule is not null && !string.IsNullOrWhiteSpace(_inputReeferMonitering.ImportVoyageNo))
                _importPortScheduleItem = mstPortschedule.Where(p => p.ImpVoyageNo == _inputReeferMonitering.ImportVoyageNo).FirstOrDefault() ?? new();

            if (mstPortschedule is not null && !string.IsNullOrWhiteSpace(_inputReeferMonitering.ExportVoyageNo))
                _exportPortScheduleItem = mstPortschedule.Where(p => p.ExpVoyageNo == _inputReeferMonitering.ExportVoyageNo).FirstOrDefault() ?? new();

            _portScheduleItem = _importPortScheduleItem.VesselCd != null ? _importPortScheduleItem : _exportPortScheduleItem;

            if (_portScheduleItem.VesselCd != null) return;

            _vesselCdBackColor = DefaultColor.ErrorColor;
            _importVoyageNoBackColor = DefaultColor.ErrorColor;
            _exportVoyageNoBackColor = DefaultColor.ErrorColor;
            _errorMessages.Add("「本船」・「揚VOY」・「積VOY」に該当する情報がありません。");
            _errorMessages.Add("正しい「「本船」・「揚VOY」・「積VOY」を入力してください。");
            throw new InvalidOperationException();
        }

        private async ValueTask SerchReeferContainersAsync()
        {
            _reeferContainerList = new();
            List<MstContainer>? containerList = new();

            if (!string.IsNullOrWhiteSpace(_inputReeferMonitering.ImportVoyageNo))
            {
                containerList = await MstContainerQueryService.FetchReeferContainersByPortScheduleIdAsync(_importPortScheduleItem.PortScheduleId);
                _importReeferContainerList = containerList.Where(c => c.Bls.Count > 0).ToList();
            }

            if (!string.IsNullOrWhiteSpace(_inputReeferMonitering.ExportVoyageNo))
            {
                containerList = await MstContainerQueryService.FetchReeferContainersByPortScheduleIdAsync(_exportPortScheduleItem.PortScheduleId);
                _exportReeferContainerList = containerList.Where(c => c.BookingId != null).ToList();
            }

            _reeferContainerList = _importReeferContainerList.Count != 0 ? _importReeferContainerList : _exportReeferContainerList;
            _portScheduleItem = _reeferContainerList.Equals(_exportReeferContainerList) ? _exportPortScheduleItem : _importPortScheduleItem;

            if (_reeferContainerList.Count != 0) return;

            _vesselCdBackColor = DefaultColor.ErrorColor;
            _importVoyageNoBackColor = DefaultColor.ErrorColor;
            _exportVoyageNoBackColor = DefaultColor.ErrorColor;
            _errorMessages.Add("「本船」・「揚VOY」・「積VOY」に該当するリーファーコンテナがありません。");
            _errorMessages.Add("正しい「「本船」・「揚VOY」・「積VOY」を入力してください。");
            throw new InvalidOperationException();
        }

        private void ResetErrors()
        {
            _containerNumberBackColor = DefaultColor.BackColor;
            _vesselCdBackColor = DefaultColor.BackColor;
            _importVoyageNoBackColor = DefaultColor.BackColor;
            _exportVoyageNoBackColor = DefaultColor.BackColor;
        }

        private async Task ExportExcelFileButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (!HasContainerInput() && !HasVesselInput())
                {
                    _containerNumberBackColor = DefaultColor.ErrorColor;
                    _vesselCdBackColor = DefaultColor.ErrorColor;
                    _importVoyageNoBackColor = DefaultColor.ErrorColor;
                    _exportVoyageNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("コンテナNo/本船のいずれか、または両方を入力してください");
                    throw new InvalidOperationException();
                }

                if (HasContainerInput())
                {
                    await ContainerDataAsync();
                    await ExcelDownloadAsync();
                }

                if (HasVesselInput())
                {
                    await VesselDataAsync();
                    await ExcelDownloadAsync();

                    if (HasBothImportAndExportInput() && _portScheduleItem.Equals(_importPortScheduleItem) && _reeferContainerList.Equals(_importReeferContainerList))
                    {
                        _portScheduleItem = _exportPortScheduleItem;
                        _reeferContainerList = _exportReeferContainerList;
                        await ExcelDownloadAsync();
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private XLWorkbook ConnectExcelFile(string fileName, string templateFilePath)
        {
            var templateAbsoluteFilePath = Path.Combine(templateFilePath, fileName);
            return _excelReader.ReadAll(templateAbsoluteFilePath);
        }

        private Stream WriteToExcelFile(XLWorkbook excelWorkbook)
        {
            var exportStream = _excelWriter.ExcelWriter(excelWorkbook, _exportExcelItemList);
            exportStream.Position = 0;
            return exportStream;
        }

        private async ValueTask CreateExportExcelDataAsync()
        {
            await CreateExportExcelListAsync();
            CreateExportExcelItem();
        }

        private async ValueTask CreateExportExcelListAsync()
        {
            _exportExcelItem = new();
            _towWeekList = new();
            _reeferMonitoringList = new();

            var containerNoList = _reeferContainerList.Select(x => x.ContainerNo).ToList();
            var onceLandShiftContainerList = await CtstWorkResultQueryService.FetchOncelandShiftContainerByContainerNoAsync(containerNoList);

            var containerInfoIdList = _reeferContainerList.Select(x => x.ContainerInfoId).ToList();
            _reeferMonitoringList = await MstReeferMonitoringResultQueryService.FetchByContainerInfoIdAsync(containerInfoIdList);

            CreateTowWeekList();

            foreach (var reeferContainerItem in _reeferContainerList)
            {
                ContainerInformation containerItem = new();

                containerItem.OnceLandShift = GetOnceLandShiftContainer(reeferContainerItem, onceLandShiftContainerList);
                containerItem.ContainerInfoId = reeferContainerItem.ContainerInfoId;
                containerItem.OperatorCd = reeferContainerItem.OperatorCd;
                containerItem.ContainerNo = reeferContainerItem.ContainerNo;
                containerItem.ContainerSize = reeferContainerItem.ContainerSize;
                containerItem.ContainerType = reeferContainerItem.ContainerType;
                containerItem.Ventilation = GetVentilationItem(reeferContainerItem);
                containerItem.SetTemperature = reeferContainerItem.SetReeferTemp;
                containerItem.ReeferUnit = GetReeferTemperatureUnit(reeferContainerItem);
                CreateReeferMonitoringInformation(reeferContainerItem, containerItem);
                CreateDailyMonitoringRecordList(containerItem);

                _exportExcelItem.ContainerList.Add(containerItem);
            }
        }

        private void CreateTowWeekList()
        {
            if (_reeferMonitoringList.Count == 0)
                return;

            var importReeferContainerList = _reeferContainerList.FindImportContainer();

            //印刷設定が共通方式かつ輸入(揚げ)コンテナであり、プラグインした日より本船出港日が後の場合→プラグインの日付を削除する
            if (IsCommonMethod() && importReeferContainerList.Count != 0)
                DeletePurginDate(importReeferContainerList);

            //2週間分を表示(複数ある場合：モニタリング開始日が一番古いものから2週間分を表示)
            _reeferMonitoringList.Sort((a, b) => a.MonitoredAt.CompareTo(b.MonitoredAt));
            var startDate = _reeferMonitoringList.First().MonitoredAt;

            for (int i = 0; i < 14; i++)
            {
                var monitoringDate = startDate.AddDays(i).Date;
                _towWeekList.Add(monitoringDate);
            }
        }

        private bool IsCommonMethod() =>
            _inputReeferMonitering.MonitoringTimeValue == MonitoringTimeSettingRange.CommonMethod.Value;

        private void DeletePurginDate(List<MstContainer> importReeferContainerList)
        {
            var importReeferContainerInforIdList = importReeferContainerList.Select(x => x.ContainerInfoId).ToList();
            var reeferMonitoringForImpContainerList = _reeferMonitoringList.Where(x => importReeferContainerInforIdList.Contains(x.ContainerInfoId)).ToList();

            foreach (var reeferMonitoringForImpContainerItem in reeferMonitoringForImpContainerList)
            {
                var pulugInValue = 1;
                if (reeferMonitoringForImpContainerItem.MonitoringTimingId == pulugInValue
                    && _portScheduleItem.Etd > reeferMonitoringForImpContainerItem.MonitoredAt)
                    _reeferMonitoringList.RemoveAll(x => x.Id == reeferMonitoringForImpContainerItem.Id);
            }
        }

        private string? GetOnceLandShiftContainer(MstContainer reeferContainerItem, List<CtstWorkResult> onceLandShiftContainerList)
        {
            if (onceLandShiftContainerList.Count == 0)
                return null;

            foreach (var onceLandShiftContainerItem in onceLandShiftContainerList)
            {
                if (onceLandShiftContainerItem.ContainerNo.Trim() == reeferContainerItem.ContainerNo)
                    return "〇";
            }

            return null;
        }

        private string GetVentilationItem(MstContainer reeferContainerItem)
        {
            var openRate = 0;
            var amountOfVentilation = 1;

            if (reeferContainerItem.VentilatorOpeningDiv == openRate)
                return reeferContainerItem.VentOpenRate.HasValue ? $"{reeferContainerItem.VentOpenRate.Value.ToString()}%" : "CLOSE";
            else if (reeferContainerItem.VentilatorOpeningDiv == amountOfVentilation)
                return reeferContainerItem.AmountOfVentilation != null ? $"{reeferContainerItem.AmountOfVentilation}CMH" : "CLOSE";
            else if (reeferContainerItem.VentilatorOpeningDiv == null)
                return "CLOSE";

            return null;
        }

        private string? GetReeferTemperatureUnit(MstContainer reeferContainerItem)
        {
            var celsius = 0;
            var fahrenheit = 1;

            if (reeferContainerItem.SetReeferUnit == celsius)
                return "℃";
            else if (reeferContainerItem.SetReeferUnit == fahrenheit)
                return "℉";

            return null;
        }

        private void CreateReeferMonitoringInformation(MstContainer reeferContainerItem, ContainerInformation containerItem)
        {
            if (_reeferMonitoringList.Count == 0)
                return;

            _reeferMonitoringListForOneContainer = _reeferMonitoringList.Where(x => x.ContainerInfoId == reeferContainerItem.ContainerInfoId).ToList();

            if (_reeferMonitoringListForOneContainer.Count == 0)
                return;

            containerItem.StartDate = _reeferMonitoringListForOneContainer.First().MonitoredAt;
            containerItem.RecTemperature = _reeferMonitoringListForOneContainer.First().Temperature + _reeferMonitoringListForOneContainer.First().TemperatureUnit;

            var result = CalculatePulgOutRecord();
            containerItem.EndDate = result.endDate;
            containerItem.EndTemperature = result.endTemperature;
            containerItem.MeasurementDays = result.measurementDays;
        }

        private (DateTime? endDate, string? endTemperature, int measurementDays) CalculatePulgOutRecord()
        {
            var plugOut = 3;
            DateTime? endDate = null;
            string? endTemperature = null;
            int measurementDays = new();
            string? endTemperatureUnit = _reeferMonitoringListForOneContainer.Last().TemperatureUnit;

            var HasPlgOut = _reeferMonitoringListForOneContainer.Any(x => x.MonitoringTimingId == plugOut);
            if (HasPlgOut)
            {
                //測定終了日(プラグアウト)のデータがある場合：[measurementDays]は「測定開始日」から「測定終了日」までの日数を表示
                endDate = _reeferMonitoringListForOneContainer.Last().MonitoredAt;
                endTemperature = _reeferMonitoringListForOneContainer.Last().Temperature + endTemperatureUnit;
                measurementDays = (endDate.Value.Date - _reeferMonitoringListForOneContainer.First().MonitoredAt.Date).Days + 1;
                return (endDate, endTemperature, measurementDays);
            }
            else
            {
                //測定終了日(プラグアウト)のデータがない場合：「測定開始日」から「印刷日」までの日数を表示
                measurementDays = (DateTime.Today.Date - _reeferMonitoringListForOneContainer.First().MonitoredAt.Date).Days + 1;
                return (endDate, endTemperature, measurementDays);
            }
        }

        private void CreateDailyMonitoringRecordList(ContainerInformation containerItem)
        {
            foreach (var date in _towWeekList)
            {
                DailyMonitoringInformation dailyItem = new();
                AddDailyTemperatureRecord(date, dailyItem);
                containerItem.DailyMonitoringList.Add(dailyItem);
            }
        }

        private void AddDailyTemperatureRecord(DateTime monitoringDate, DailyMonitoringInformation dailyItem)
        {
            dailyItem.MeasurementDate = monitoringDate;

            var reeferMonitoringListOfSameDate = _reeferMonitoringListForOneContainer.Where(x => x.MonitoredAt.Date == monitoringDate.Date).ToList();
            if (reeferMonitoringListOfSameDate.Count == 0)
                return;

            //出力対象温度：各時間枠の最後のMonitoredAtを表示
            foreach (var reeferMonitoringItem in reeferMonitoringListOfSameDate)
            {
                if (reeferMonitoringItem.MonitoredAt.ToString("tt") == "午前")
                    dailyItem.AmTemperature = reeferMonitoringItem.Temperature + reeferMonitoringItem.TemperatureUnit;
                if (reeferMonitoringItem.MonitoredAt.ToString("tt") == "午後")
                    dailyItem.PmTemperature = reeferMonitoringItem.Temperature + reeferMonitoringItem.TemperatureUnit;
            }
        }

        private void CreateExportExcelItem()
        {
            _exportExcelItemList.Clear();

            var shippingList = _reeferContainerList
                                .Select(c => new { c.ShippingCd, c.ShippingNmJpn })
                                .DistinctBy(c => c.ShippingCd)
                                .ToList();

            foreach (var shipping in shippingList)
            {
                ExportExcelInformation exportExcelInformation = new();

                var reeferContainerList = _reeferContainerList.Where(c => c.ShippingCd == shipping.ShippingCd).ToList();
                var containerInfoIdList = reeferContainerList.Select(c => c.ContainerInfoId).ToList();

                exportExcelInformation.ContainerList = _exportExcelItem.ContainerList.Where(c => containerInfoIdList.Contains(c.ContainerInfoId)).ToList();

                exportExcelInformation.LoginUserCd = _user.OperatorCode.Value;
                exportExcelInformation.ImpOrExp = GetContainerKind();
                exportExcelInformation.VesselCd = _portScheduleItem.VesselCd;
                exportExcelInformation.Voyage = GetVoyageNo();
                exportExcelInformation.ShippingCd = shipping.ShippingCd;
                exportExcelInformation.ShippingNmJpn = shipping.ShippingNmJpn;
                exportExcelInformation.Eta = _portScheduleItem.Eta.Value;
                exportExcelInformation.TotalContainersOf20ftContainer = reeferContainerList.Total20SizeContainer();
                exportExcelInformation.TotalContainersOf40ftContainer = reeferContainerList.Total40SizeContainer();
                exportExcelInformation.TotalDaysOf20ftContainer = TotalDaysOf20ftContaier(exportExcelInformation.ContainerList);
                exportExcelInformation.TotalDaysOf40ftContainer = TotalDaysOf40ftContaier(exportExcelInformation.ContainerList);

                _exportExcelItemList.Add(exportExcelInformation);
            }
        }

        private string GetContainerKind()
        {
            var importContainerList = _reeferContainerList.FindImportContainer();
            var exportContainerList = _reeferContainerList.FindExportContainer();

            if (importContainerList.Count != 0 && exportContainerList.Count != 0)
                return "DISCHARGE/LOADING";
            else if (importContainerList.Count != 0)
                return "DISCHARGE";
            else if (exportContainerList.Count != 0)
                return "LOADING";

            return "";
        }

        private string GetVoyageNo()
        {
            var importContainerList = _reeferContainerList.FindImportContainer();
            var exportContainerList = _reeferContainerList.FindExportContainer();

            if (importContainerList.Count != 0 && exportContainerList.Count != 0)
                return $"{importContainerList.First().VoyageNo}/{exportContainerList.First().VoyageNo}";
            else if (importContainerList.Count != 0)
                return importContainerList.First().VoyageNo;
            else if (exportContainerList.Count != 0)
                return exportContainerList.First().VoyageNo;

            return "";
        }

        private int TotalDaysOf20ftContaier(List<ContainerInformation> reeferContainerItem)
        {
            var containerSizeOf20ft = "20";

            return reeferContainerItem.Where(x => x.ContainerSize == containerSizeOf20ft)
                .Select(x => x.MeasurementDays).Sum();
        }

        private int TotalDaysOf40ftContaier(List<ContainerInformation> reeferContainerItem)
        {
            var containerSizeOf40ft = "40";

            return reeferContainerItem.Where(x => x.ContainerSize == containerSizeOf40ft)
                .Select(x => x.MeasurementDays).Sum();
        }

        private void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                _errorMessages.Clear();
                _showsErrorMessageModal = false;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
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

        private bool HasPortScheduleItem()
        {
            if (_portScheduleItem != null)
                return _portScheduleItem.VesselCd == null;

            return true;
        }

        private void ShowLoadingIcon()
        {
            _showsLoadingIcon = true;
        }

        private void HideLoadingIcon()
        {
            _showsLoadingIcon = false;
        }

        private async Task ExcelDownloadAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (_portScheduleItem.VesselCd == null || _reeferContainerList.Count == 0)
                    return;

                var fileName = "ReeferContainerMonitoringReport.xlsx";
                var templateFilePath = "wwwroot/template/";

                var excelWorkbook = ConnectExcelFile(fileName, templateFilePath);
                await CreateExportExcelDataAsync();
                var exportStream = WriteToExcelFile(excelWorkbook);

                if (_reeferContainerList.Equals(_importReeferContainerList))
                    fileName = "ReeferContainerMonitoringReport(DS).xlsx";
                else
                    fileName = "ReeferContainerMonitoringReport(LD).xlsx";

                await FileDownloader.DownloadAsync(exportStream, fileName);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private bool HasContainerInput()
        {
            if (!string.IsNullOrWhiteSpace(_inputReeferMonitering.ContainerNo))
                return true;

            return false;
        }

        private async ValueTask ContainerDataAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                ResetErrors();

                _reeferContainerList = new();
                _portScheduleItem = new();
                ShowLoadingIcon();

                ValidateContainerNumber();
                await SerchReeferContainerInformationAsync();
                await SerchPortScheduleInformationByContainerAsync();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                HideLoadingIcon();
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private bool HasVesselInput()
        {
            if (!string.IsNullOrWhiteSpace(_inputReeferMonitering.VesselCd) && (!string.IsNullOrWhiteSpace(_inputReeferMonitering.ImportVoyageNo) || !string.IsNullOrWhiteSpace(_inputReeferMonitering.ExportVoyageNo)))
                return true;

            return false;
        }

        private bool HasBothImportAndExportInput()
        {
            if (!string.IsNullOrWhiteSpace(_inputReeferMonitering.ImportVoyageNo) && !string.IsNullOrWhiteSpace(_inputReeferMonitering.ExportVoyageNo))
                return true;

            return false;
        }

        private async ValueTask VesselDataAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                ResetErrors();
                ClearDataList();
                ShowLoadingIcon();

                ValidatePortScheduler();
                await SerchPortScheduleInformationAsync();
                await SerchReeferContainersAsync();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                HideLoadingIcon();
            }
            Logger.WriteMethodFinished(_user.Name);
        }
    }
}
