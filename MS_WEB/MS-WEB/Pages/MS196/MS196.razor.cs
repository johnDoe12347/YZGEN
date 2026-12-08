using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared;
using MS_WEB.Shared.Extensions;
using MS_WEB.Data.Cts;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS196
{
    public partial class MS196 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS196;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorCdListQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public ICtstWorkResultQueryService CtstWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS196> Logger { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;

        private User _user = new();
        private ExportExcelData _exportExcelData = new();

        private List<string> _errorMessageList = new();
        private List<CtstWorkResult> _workResultsList = new();
        private List<MstContainer> _containerList = new();
        private List<MstBooking> _bookingList = new();
        private List<MsmVessel> _vesselList = new();

        private IMs196ExcelReader _excelReader = new Ms196ExcelReader();
        private IMs196ExcelWriter _excelWriter = new Ms196ExcelWriter();

        private bool _showsNotDataModal = false;
        private bool _isExecutingCsvOutput = false;
        private bool _isExecutingExcelOutput = false;
        private bool _isPreviewingExcelOutput = false;
        private bool _isPreviewVisible = false;

        private const string PLACEHOLDER_COMBO = "選択してください";
        private string _fromDateTextColor = DefaultColor.TextColor;
        private string _toDateTextColor = DefaultColor.TextColor;

        #region 出力項目定義
        private class OutputSettings
        {
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public DateTime? SelectedToDate { get; set; }
            public string FormattedDateTime => SelectedToDate.HasValue ? SelectedToDate.Value.ToString("yyyy/MM/dd") + " 23:59:59" : string.Empty;

            public string ShippingCd = "";
            public List<MsmShippingLine> ShippingLineList { get; set; } = new();
            public MsmShippingLine SelectedShippingLine { get; set; } = new();
            public string OperatorCd = "";
            public List<MsmOperator> OperatorList { get; set; } = new();
            public MsmOperator SelectedOperator { get; set; } = new();
            public bool IsSortShippingLine { get; set; } = false;
            public bool IsDischarge { get; set; } = false;
            public bool IsLoding { get; set; } = false;
            public bool IsCarryOutFull { get; set; } = false;
            public bool IsCarryInFull { get; set; } = false;
            public bool IsCarryOutEmpty { get; set; } = false;
            public bool IsCarryInEmpty { get; set; } = false;
            public bool IsShift { get; set; } = false;
            public bool IsCargoHanding { get; set; } = false;
        }
        private OutputSettings _outputSettings = new();
        #endregion

        #region 作業内容項目定義
        public class Operationkind
        {
            public static readonly string DISCHARGE = "DS";
            public static readonly string LODING = "LD";
            public static readonly string EXPORT_IN = "EI";
            public static readonly string EXPORT_OUT = "EO";
            public static readonly string IMPORT_IN = "II";
            public static readonly string IMPORT_OUT = "IO";
            public static readonly string VI = "VI";
            public static readonly string VO = "VO";
            public static readonly string RS = "RS";
            public static readonly string BS = "BS";
            public static readonly string SL = "SL";
            public static readonly string SD = "SD";
        }
        #endregion

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                var userName = await AuthenticationStateTask.GetUserNameAsync();
                _user = await UsersQueryService.FetchByUserName(userName);
                CreateInitialItemsAsync();
                await LoadMasterDataAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private void CreateInitialItemsAsync()
        {
            _outputSettings.FromDate = DateTime.Today;
            _outputSettings.ToDate = DateTime.Today.AddHours(23).AddMinutes(59).AddSeconds(59);
        }

        private async ValueTask LoadMasterDataAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                _outputSettings.OperatorList = await MsmOperatorCdListQueryService.FetchAllAsync();
                _outputSettings.ShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        internal void ShippingCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                if (e?.Value?.ToString() is not string value) return;
                _outputSettings.SelectedShippingLine = _outputSettings.ShippingLineList.SingleOrDefault(msmShippingLine => msmShippingLine.ShippingCd == value) ?? new();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async Task ExportExcelButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                ValidateForExport();

                if (_errorMessageList.Any()) return;

                ShowExcelOutputtingIcon();

                _exportExcelData = await GetWorkResultList();

                if (!_exportExcelData.WorkResults.Any())
                {
                    _showsNotDataModal = true;
                    StateHasChanged();
                    return;
                }

                await ExportExcelFile(_exportExcelData);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideExcelOutputtingIcon();
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async Task ExportCsvButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                ValidateForExport();

                if (_errorMessageList.Any()) return;

                ShowCsvOutputtingIcon();

                _exportExcelData = await GetWorkResultList();

                if (!_exportExcelData.WorkResults.Any())
                {
                    _showsNotDataModal = true;
                    StateHasChanged();
                    return;
                }

                await ExportCsvFileAsync(_exportExcelData);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideCsvOutputtingIcon();
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private void ValidateForExport()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                _errorMessageList.Clear();
                if (_outputSettings.FromDate > _outputSettings.ToDate.AddDays(1))
                    _errorMessageList.Add(" 期間の範囲指定が不正です。「期間(To)」は期間(From)以降を指定してください。");

                if (string.IsNullOrWhiteSpace(_outputSettings.OperatorCd))
                {
                    _errorMessageList.Add("「港運業者」が選択されていません。");
                    //_inputShippingCdBackColor = DefaultColor.ErrorColor;
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask<ExportExcelData> GetWorkResultList()
        {
            await GetWorkResutRelatedData();

            var response = new ExportExcelData(_workResultsList, _containerList, _vesselList, _bookingList);

            if (!_workResultsList.Any())
                return response;

            if (_outputSettings.SelectedShippingLine.ShippingCd != null)
            {
                if (response.WorkResults.Any())
                    response.WorkResults = response.WorkResults
                        .Where(x => x.ShippingCd == _outputSettings.SelectedShippingLine.ShippingCd)
                        .ToList();
                else
                    return response;
            }

            SetExportExcelData(response, response.WorkResults);
            return response;
        }

        /// <summary>
        /// 作業実績に関連するデータを取得
        /// </summary>
        private async ValueTask GetWorkResutRelatedData()
        {
            _containerList = new();
            _workResultsList = new();
            _vesselList = new();
            _bookingList = new();

            if (_outputSettings.OperatorCd == "OPE")
                _workResultsList = await CtstWorkResultQueryService.FetchBetweenByWorkEndDtAsync(_outputSettings.FromDate, _outputSettings.ToDate.AddDays(1));
            else
                _workResultsList = await CtstWorkResultQueryService.FetchBetweenByWorkEndDtAndTerminalOperatorIdAsync(_outputSettings.FromDate, _outputSettings.ToDate.AddDays(1), _outputSettings.OperatorCd);

            if (!_workResultsList.Any())
                return;

            // 選択した作業内容から_workResultsListを絞り込む
            _workResultsList = _workResultsList
                .Where(x => WorkResultMatchesOutputSettings(x))
                .ToList();

            bool WorkResultMatchesOutputSettings(CtstWorkResult workResult)
            {
                return (workResult.OperationkindCd?.Trim(), workResult.FreightStatusId?.Trim()) switch
                {
                    ("DS", _) => _outputSettings.IsDischarge,
                    ("LD", _) => _outputSettings.IsLoding,
                    ("II", "F") => _outputSettings.IsCarryInFull,
                    ("EI", "F") => _outputSettings.IsCarryInFull,
                    ("CI", "F") => _outputSettings.IsCarryInFull,
                    ("II", "E") => _outputSettings.IsCarryInEmpty,
                    ("EI", "E") => _outputSettings.IsCarryInEmpty,
                    ("CI", "E") => _outputSettings.IsCarryInEmpty,
                    ("VI", _) => _outputSettings.IsCarryInEmpty,
                    ("IO", "F") => _outputSettings.IsCarryOutFull,
                    ("EO", "F") => _outputSettings.IsCarryOutFull,
                    ("CO", "F") => _outputSettings.IsCarryOutFull,
                    ("IO", "E") => _outputSettings.IsCarryOutEmpty,
                    ("EO", "E") => _outputSettings.IsCarryOutEmpty,
                    ("CO", "E") => _outputSettings.IsCarryOutEmpty,
                    ("VO", _) => _outputSettings.IsCarryOutEmpty,
                    ("SL", _) => _outputSettings.IsShift,
                    ("SD", _) => _outputSettings.IsShift,
                    ("BS", _) => _outputSettings.IsCargoHanding,
                    ("RS", _) => _outputSettings.IsCargoHanding,
                    (_, _) => false
                };
            }

            // _workResultsListから他テーブルの取得条件となるデータを取り出す
            var containerNoList = _workResultsList
                .Where(x => x.ContainerNo != null)
                .Select(x => x.ContainerNo!.Trim())
                .ToList();

            var VesselIdList = _workResultsList
                .Where(x => x.VesselId != null)
                .Select(x => x.VesselId!.Trim())
                .Distinct()
                .ToList();

            var VoyageIdList = _workResultsList
                .Where(x =>
                    x.DsVoyageNo != null &&
                    x.LdVoyageNo != null)
                .Select(x => !string.IsNullOrWhiteSpace(x.DsVoyageNo) ? x.DsVoyageNo.Trim() : x.LdVoyageNo!.Trim())
                .Distinct()
                .ToList();

            _containerList = await MstContainerQueryService.FetchByContainerSerchListsAsync(containerNoList, VesselIdList, VoyageIdList);

            _vesselList = await MsmVesselQueryService.FetchByVesselCdListAsync(VesselIdList);

            // _containerListからMstBookingテーブルの取得条件となるbookingIdを取り出す
            var bookingIdList = _containerList
               .Select(x => x.BookingId)
               .Distinct()
               .ToList();

            _bookingList = await MstBookingQueryService.FetchByBookingIdListAsync(bookingIdList);
        }

        /// <summary>
        /// Excelへ出力するデータを作成
        /// </summary>
        private void SetExportExcelData(ExportExcelData response, List<ExportWorkResult> workResults)
        {
            var operatorObj = _outputSettings.OperatorList.FirstOrDefault(x => x.OperatorCd == _outputSettings.OperatorCd);
            response.OperatorCd = operatorObj.OperatorNmJpn.Trim();
            response.FromDate = _outputSettings.FromDate.ToString("yyyy/MM/dd");
            response.ToDate = _outputSettings.ToDate.ToString("yyyy/MM/dd");
            response.WorkResults = workResults
                .OrderBy(x => x.WorkCreationDt)
                .Select((x, index) =>
                {
                    x.RowNo = index + 1;
                    return x;
                })
                .ToList();

            if (_outputSettings.IsSortShippingLine)
                response.WorkResults = response.WorkResults
                    .OrderBy(x => x.ShippingCd)
                    .Select((x, index) =>
                    {
                        x.RowNo = index + 1;
                        return x;
                    })
                    .ToList();
        }

        private async ValueTask ExportExcelFile(ExportExcelData exportExcelData)
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                var exportFileName = "";
                var workRecordListFile = "作業実績リスト_workResultList.xlsx";

                var templateFilePath = "wwwroot/template/";

                var templateAbsoluteFilePath = Path.Combine(templateFilePath, workRecordListFile);
                exportFileName = workRecordListFile;

                var excelWorkbook = await _excelReader.ReadAll(templateAbsoluteFilePath);

                var exportStream = await _excelWriter.ExcelWriter(excelWorkbook, exportExcelData);
                exportStream.Position = 0;

                await FileDownloader.DownloadAsync(exportStream, exportFileName);

                excelWorkbook = null;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }


        private async ValueTask ExportCsvFileAsync(ExportExcelData exportExcelData)
        {
            var csvOutputter = new CsvOutputter<ExportWorkResult>(FileDownloader);
            await csvOutputter.OutputAsync(exportExcelData);
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                await Task.Run(() =>
                {
                    _showsNotDataModal = false;
                    _errorMessageList.Clear();
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private void ShowExcelOutputtingIcon()
            => _isExecutingExcelOutput = true;
        private void HideExcelOutputtingIcon()
            => _isExecutingExcelOutput = false;
        private void ShowCsvOutputtingIcon()
            => _isExecutingCsvOutput = true;
        private void HideCsvOutputtingIcon()
            => _isExecutingCsvOutput = false;
        private void ShowPreviewExcelOutputtingIcon()
            => _isPreviewingExcelOutput = true;
        private void HidePreviewExcelOutputtingIcon()
            => _isPreviewingExcelOutput = false;

        private async Task FromDate_OnChangeAsync(ChangeEventArgs e)
        {
            _fromDateTextColor = DefaultColor.DateEmptyTextColor;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _outputSettings.FromDate = Convert.ToDateTime(e.Value);
            _fromDateTextColor = DefaultColor.TextColor;
        }

        private async Task ToDate_OnChangeAsync(ChangeEventArgs e)
        {
            _toDateTextColor = DefaultColor.DateEmptyTextColor;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _outputSettings.ToDate = Convert.ToDateTime(e.Value);
            _toDateTextColor = DefaultColor.TextColor;
        }

        private async Task ShowPreview_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                _isPreviewVisible = false;
                _exportExcelData = new();

                ValidateForExport();
                if (_errorMessageList.Any()) return;

                ShowPreviewExcelOutputtingIcon();

                _exportExcelData = await GetWorkResultList();

                if (!_exportExcelData.WorkResults.Any())
                {
                    _showsNotDataModal = true;
                    StateHasChanged();
                    return;
                }

                _isPreviewVisible = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HidePreviewExcelOutputtingIcon();
            }
            Logger.WriteMethodFinished(_user.Name);
        }
    }
}
