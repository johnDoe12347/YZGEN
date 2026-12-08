using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.Components.TableComponent;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;
using System.Text;

namespace MS_WEB.Pages.MS184
{
    public partial class MS184ContainerMode : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS184;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public ILogger<MS184ContainerMode> Logger { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IYotYardQueryService YotYardQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultCommandService YotWorkResultCommandService { get; set; } = null!;
        [Inject]
        public IMsmDetensionSettingQueryService MsmDetensionSettingQueryService { get; set; } = null!;
        [Inject]
        public IMsmHolidayQueryService MsmHolidayQueryService { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private static readonly string TextNoSelectItem = "指定なし";
        private User _user = new();

        private List<CustomColumn<WorkingContainer>> DisplayColumns { get; set; } = new();
        private List<MsmTerminal> _terminals = new();
        private List<MsmHoliday> _holidays = new();
        private List<WorkingContainer> _workingcontainers = new();
        private List<MsmVessel> _vessels = new();
        private List<CustomColumn<WorkingContainer>> _columns = new();
        private List<CustomColumn<WorkingContainer>> _dateColumns = new();
        private List<string> _errorMessages = new();
        private HashSet<WorkingContainer> _selectedContainers = new();

        private string _selectedInventoryStatusCodes = TextNoSelectItem;
        private string _selectedShippingCodes = TextNoSelectItem;
        private string _fromDateTextColor = DefaultColor.TextColor;
        private string _toDateTextColor = DefaultColor.TextColor;

        private bool _showsSelectShippingLineModal;
        private bool _showsSelectInventoryStatusModal;
        private bool _showsChangeDamageRankModal;
        private bool _showsSendedMessageModal;
        private bool _showDateColumn = true;
        private bool _showsLoadingIcon = false;

        private IMs184ExcelWriter _excelWriter = new Ms184ExcelWriter();

        private string _currentSelectedContainerCountLabel
            => $"選択中：{_selectedContainers.Count}/{_workingcontainers.Count}";


        #region 検索項目 STATUS定義
        private class InvStatusEnum
        {
            public static InvStatus OutOfManagement => new() { Code = "OM", DisplayName = "管理切れ" };

            public static IReadOnlyList<InvStatus> Filters => new List<InvStatus>()
            {
                OutOfManagement
            };

            public static bool IsMatches(string code, string invStatus)
            {
                // インベントリステータスの管理・管理切れの判定はShared内で定義する
                switch (code)
                {
                    case "OM":
                        if (InventoryStatus.IsOutOfManage(invStatus))
                            return true;

                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        private class InvStatus
        {
            public string Code { get; set; } = "";
            public string DisplayName { get; set; } = "";
        }
        #endregion

        #region 検索項目 抽出条件定義
        private class FilterEnum
        {
            public static Filter All => new() { Code = "All", DisplayName = "全て" };
            public static Filter Gate => new() { Code = "Gate", DisplayName = "ゲート" };
            public static Filter Vessel => new() { Code = "Vessel", DisplayName = "本船" };

            public static IReadOnlyList<Filter> Filters => new List<Filter>()
            {
                All,
                Gate,
                Vessel
            };

            public static bool IsMatches(string code, string operationCd)
            {
                //TODO: 作業種別の判定はShared内で定義する
                switch (code)
                {
                    case "Gate":
                        if (operationCd == "IO" ||
                            operationCd == "EO" ||
                            operationCd == "VO" ||
                            operationCd == "CO" ||
                            operationCd == "PO" ||
                            operationCd == "II" ||
                            operationCd == "EI" ||
                            operationCd == "VI" ||
                            operationCd == "CI" ||
                            operationCd == "PI"
                            ) return true;
                        break;
                    case "Vessel":
                        if (operationCd == "DS" ||
                            operationCd == "SD" ||
                            operationCd == "LD" ||
                            operationCd == "SL"
                            ) return true;
                        break;
                    default:
                        return true;
                }
                return false;
            }
        }

        private class Filter
        {
            public string Code { get; set; } = "";
            public string DisplayName { get; set; } = "";
        }
        #endregion

        #region 検索項目 画面入力値
        private class SearchSettings
        {
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
            public string Cy { get; set; } = "";
            public string Status { get; set; } = "";
            public List<InventoryStatus> InventoryStatuses { get; set; } = new();
            public string Shipping { get; set; } = "";
            public List<MsmShippingLine> ShippingLines { get; set; } = new();
            public string Container { get; set; } = "";
            public string FilterCode { get; set; } = FilterEnum.All.ToString();

            public bool MatchesSearchSetting(YotWorkResult work, List<MsmTerminal> terminals)
            {
                var terminal = terminals.Find(t => t.TerminalCd == this.Cy);

                //todo: 多分これではだめ。バース→ターミナル変換してから一致かける必要がある
                if (!string.IsNullOrEmpty(this.Cy) && Cy != work.BerthCd)
                    return false;

                if (!FilterEnum.IsMatches(FilterCode, work.OperationCd))
                    return false;

                if (InventoryStatuses.Any() && !InventoryStatuses.Any(x => work.InventoryStatusTo == x.Code))
                    return false;

                return true;
            }
            public bool MatchesSearchSetting(MstContainer container)
            {
                if (container == null)
                    return false;

                if (!string.IsNullOrEmpty(this.Container) && !container.ContainerNo.Contains(this.Container))
                    return false;

                if (ShippingLines.Any() && !ShippingLines.Any(x => container.ShippingCd == x.ShippingCd))
                    return false;

                return true;
            }

            public override string ToString()
            {
                return $"[Date:{FromDate}-{ToDate}][CY:{Cy}][Status:{Status}][Shipping:{Shipping}][Container:{Container}][Filter:{FilterCode}]";
            }
        }
        private SearchSettings _searchSettings = new();
        #endregion

        protected override async Task OnInitializedAsync()
        {
            var userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(userName);
            await PageAccessValidator.ValidateAsync(_user, this);

            //起動時に一度だけ取得するマスタ系データ
            await CreateInitialItemsAsync();
        }

        private async Task CreateInitialItemsAsync()
        {
            _searchSettings.FromDate = DateTime.Today.AddMonths(-3);
            _searchSettings.ToDate = DateTime.Today;

            _terminals = await MsmTerminalQueryService.FetchAllAsync();
            _holidays = await MsmHolidayQueryService.FetchAllAsync();
            _vessels = await MsmVesselQueryService.FetchAllAsync();
        }

        public void ShowSelectInventoryStatusModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                _showsSelectInventoryStatusModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        public void ShowSelectShippingLineModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                _showsSelectShippingLineModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        public async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                ShowLoadingIcon();

                if (string.IsNullOrWhiteSpace(_searchSettings.Container))
                {
                    ValidatePeriod();
                    await ReloadContainerListWithPeriodAsync();
                }
                else
                {
                    ValidateContainerNumber();
                    await ReloadContainerListWithContainerNumberAsync();
                }

                if (_workingcontainers.Count == 0)
                    throw new DataNotFoundException();
            }
            catch (TooManyDataException ex)
            {
                _workingcontainers.Clear();
                _errorMessages.Add(ex.Message);
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (DataNotFoundException ex)
            {
                _workingcontainers.Clear();
                _errorMessages.Add("検索条件と一致するコンテナが見つかりませんでした。");
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideLoadingIcon();
            }

            Logger.WriteMethodFinished(_user.Name, nameof(SearchButton_OnClickAsync));
        }

        public async Task UpdateButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(UpdateButton_OnClickAsync));

            try
            {
                // 選択された行があるかチェック
                if (!IsSelectingContainer()) return;

                _showsChangeDamageRankModal = true;
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(UpdateButton_OnClickAsync));
        }

        public async Task ExcelExportButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(ExcelExportButton_OnClickAsync));

            try
            {
                if (!IsDisplayContainer()) return;
                await DownloadExcelFileAsync();
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(ExcelExportButton_OnClickAsync));
        }

        private async ValueTask DownloadExcelFileAsync()
        {
            var excel = new ContainerActivityExcel(_workingcontainers, _showDateColumn);
            var memoryStream = new MemoryStream();
            excel.SaveAs(memoryStream);
            memoryStream.Position = 0;

            var exportExcelFileName = "ContainerActivityList.xlsx";
            await FileDownloader.DownloadAsync(memoryStream, exportExcelFileName);
        }

        public async Task CsvExportButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(CsvExportButton_OnClickAsync));

            try
            {
                //出力データの有無チェック
                if (!IsDisplayContainer()) return;

                // CSV出力＆ダウンロード処理
                await DownloadActivityListAsync();
                await InvokeAsync(StateHasChanged);
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(CsvExportButton_OnClickAsync));
        }

        private async ValueTask DownloadActivityListAsync()
        {
            using var memoryStream = new MemoryStream();
            using var fileStream = new StreamWriter(memoryStream, Encoding.UTF8);

            StringBuilder header = new();
            header.Append("\"STATUS\"");
            header.Append(",\"コンテナNO\"");
            header.Append(",\"SZ\"");
            header.Append(",\"TP\"");
            header.Append(",\"F/E\"");
            header.Append(",\"本船\"");
            header.Append(",\"CALLSIGN\"");
            header.Append(",\"輸入VOY\"");
            header.Append(",\"輸出VOY\"");
            header.Append(",\"ETA\"");
            header.Append(",\"CY\"");
            header.Append(",\"港運業者\"");
            header.Append(",\"船社\"");
            header.Append(",\"B/L NO\"");
            header.Append(",\"BOOKING NO\"");
            if (_showDateColumn)
            {
                header.Append(",\"DATE_DS\"");
                header.Append(",\"CY日数\"");
                header.Append(",\"DATE_GO\"");
                header.Append(",\"返却先\"");
                header.Append(",\"搬入CY\"");
                header.Append(",\"DATE_GI\"");
                header.Append(",\"DT日数\"");
                header.Append(",\"DATE_LD\"");
                header.Append(",\"DATE_PI\"");
                header.Append(",\"DATE_PO\"");
                header.Append(",\"ランク\"");
            }
            fileStream.WriteLine(header.ToString());

            foreach (var container in _workingcontainers)
            {
                List<string> items = new();
                items.Add(container.InventoryStatusTo);
                items.Add(container.ContainerNo);
                items.Add(container.ContainerSize);
                items.Add(container.ContainerType);
                items.Add(container.FreightformCode);
                items.Add(container.VesselCode);
                items.Add(container.CallSign);
                items.Add(container.ImpVoyageNo);
                items.Add(container.ExpVoyageNo);
                items.Add(container.Eta.HasValue ? container.Eta.Value.ToString("yyyy/MM/dd") : "");
                items.Add(container.YardBlockId);
                items.Add(container.OperatorCode);
                items.Add(container.ShippingCode);
                items.Add(container.BlNo);
                items.Add(container.BookingNo);
                if (_showDateColumn)
                {
                    items.Add(container.WorkEndDateDs.HasValue ? container.WorkEndDateDs.Value.ToString("yyyy/MM/dd") : "");
                    items.Add(container.DaysInCy);
                    items.Add(container.WorkEndDateGo.HasValue ? container.WorkEndDateGo.Value.ToString("yyyy/MM/dd") : "");
                    items.Add(container.ReturnPlaceCode);
                    items.Add(container.ReceiptPlaceCode);
                    items.Add(container.WorkEndDateGi.HasValue ? container.WorkEndDateGi.Value.ToString("yyyy/MM/dd") : "");
                    items.Add(container.DaysOfDetention);
                    items.Add(container.WorkEndDateLd.HasValue ? container.WorkEndDateLd.Value.ToString("yyyy/MM/dd") : "");
                    items.Add(container.WorkEndDatePi.HasValue ? container.WorkEndDatePi.Value.ToString("yyyy/MM/dd") : "");
                    items.Add(container.WorkEndDatePo.HasValue ? container.WorkEndDatePo.Value.ToString("yyyy/MM/dd") : "");
                    items.Add(container.RankCode);
                }

                var line = "\"" + string.Join("\",\"", items) + "\"";

                fileStream.WriteLine(line);
            }
            fileStream.Flush();
            memoryStream.Position = 0;
            await FileDownloader.DownloadAsync(memoryStream, "ContainerActivity.csv");
        }

        public async Task DetentionExportButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                List<WorkingContainer> containers = new();
                foreach (var container in _workingcontainers.OrderByDescending(c => c.ContainerInfoId).ToList())
                {
                    if (string.IsNullOrWhiteSpace(container.BlNo))
                        continue;

                    if (container.WorkEndDateGi == null)
                        continue;

                    if (container.WorkEndDateGo == null)
                        continue;

                    if (containers.Any(c => c.ContainerNo == container.ContainerNo))
                        continue;

                    containers.Add(container);
                }

                containers = containers.OrderBy(c => c.ContainerNo).ToList();

                var fileName = "ディテンション管理リスト.xlsx";
                var stream = await _excelWriter.WriteAsync(containers);
                stream.Position = 0;

                await FileDownloader.DownloadAsync(stream, fileName);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);

        }

        public async Task SendButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(SendButton_OnClickAsync));

            try
            {
                // 選択された行があるかチェック
                if (!IsSelectingContainer()) return;

                // 手動送信要求フラグを立てる
                await SendRequestStatusAsync();

                // 選択行クリア
                _selectedContainers.Clear();

                // 登録完了メッセージ
                _showsSendedMessageModal = true;
            }
            catch (InvalidOperationException ex)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(SendButton_OnClickAsync));
        }

        private async ValueTask SendRequestStatusAsync()
        {
            foreach (var container in _selectedContainers)
            {
                await YotWorkResultCommandService.SaveIsRequestingSendingEdifactAsync(container.OrderId, true, _user.Name);
            }
        }

        private void ValidatePeriod()
        {
            if (_searchSettings.FromDate is null)
                _errorMessages.Add("「期間(From)」を選択してください。");

            if (_searchSettings.ToDate is null)
                _errorMessages.Add("「期間(To)」を選択してください。");

            if (_searchSettings.FromDate > _searchSettings.ToDate)
                _errorMessages.Add(" 期間の範囲指定が不正です。「期間(To)」は期間(From)以降を指定してください。");

            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private void ValidateContainerNumber()
        {
            if (!_searchSettings.Container.MatchesContainerNoFormat())
                _errorMessages.Add("「コンテナNo.」は半角英数字（大文字を許可）14桁以下で入力してください。");

            if (_errorMessages.Any())
                throw new InvalidOperationException();
        }

        private bool IsDisplayContainer()
        {
            if (_workingcontainers.Count >= 1)
                return true;

            _errorMessages.Add("表示コンテナがありません。");
            throw new InvalidOperationException();
        }

        private bool IsSelectingContainer()
        {
            if (_selectedContainers.Count >= 1)
                return true;

            _errorMessages.Add("行が選択されていません。");
            throw new InvalidOperationException();
        }

        private async Task CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(CloseErrorMessageModalButton_OnClick));
            try
            {
                _errorMessages.Clear();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(CloseErrorMessageModalButton_OnClick));
        }
        private async Task ReloadContainerListWithPeriodAsync()
        {
            _workingcontainers.Clear();
            _selectedContainers.Clear();

            _showDateColumn = string.IsNullOrWhiteSpace(_searchSettings.Container);
            DisplayColumns = _columns
                .Concat(_dateColumns)
                .ToList();

            var workResults = await YotWorkResultQueryService.FetchByWorkEndDtPeriodAsync(_searchSettings.FromDate.GetValueOrDefault(), _searchSettings.ToDate.GetValueOrDefault());
            if (workResults.Count == 0) return;

            await ShowDataAsync(workResults);
        }

        private async Task ReloadContainerListWithContainerNumberAsync()
        {
            _workingcontainers.Clear();
            _selectedContainers.Clear();
            var detensionSettings = await MsmDetensionSettingQueryService.FetchAllAsync();

            _showDateColumn = string.IsNullOrWhiteSpace(_searchSettings.Container);
            DisplayColumns = _columns
                .Concat(_dateColumns)
                .ToList();

            var workResults = await YotWorkResultQueryService.FetchByContainerNoOrderByWorkEndDtAsync(_searchSettings.Container);
            if (workResults.Count == 0) return;

            await ShowDataAsync(workResults);
        }

        private async Task ShowDataAsync(List<YotWorkResult> workResults)
        {
            List<WorkingContainer> workingcontainers = new();
            var detensionSettings = await MsmDetensionSettingQueryService.FetchAllAsync();
            foreach (var workResult in workResults)
            {
                //条件不一致のデータは除外
                if (!_searchSettings.MatchesSearchSetting(workResult, _terminals))
                    continue;

                var container = await MstContainerQueryService.FetchByContainerInfoIdAndOperatorCdAsync(workResult.ContainerInfoId.Value, _user.OperatorCode.Value);
                //条件不一致のデータは除外
                if (!_searchSettings.MatchesSearchSetting(container))
                    continue;

                MstPortschedule portschedule = new();
                if (container.PortScheduleId.HasValue)
                    portschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(container.PortScheduleId.Value, _user.OperatorCode.Value);

                MstBooking booking = new();
                if (container.BookingId.HasValue)
                    booking = await MstBookingQueryService.FetchByBookingIdAsync(container.BookingId.Value);

                var yard = await YotYardQueryService.FetchByContainerInfoIdAsync(container.ContainerInfoId);

                var detensionSetting = detensionSettings.Find(x =>
                    x.ShippingCd == container.ShippingCd &&
                    x.ContainerSize == container.ContainerSize &&
                    x.ContainerType == container.ContainerType);

                YotWorkResult workResultDs = null;
                YotWorkResult workResultGo = null;
                YotWorkResult workResultGi = null;
                YotWorkResult workResultLd = null;
                YotWorkResult workResultPi = null;
                YotWorkResult workResultPo = null;

                var relatedWorkResults = await YotWorkResultQueryService.FetchListByContainerInfoIdAsync(container.ContainerInfoId);
                if (relatedWorkResults == null || relatedWorkResults.Count == 0) continue;
                foreach (var wr in relatedWorkResults)
                {
                    switch (wr.OperationCd)
                    {
                        case "DS":
                            workResultDs = wr;
                            break;
                        case "LD":
                            workResultLd = wr;
                            break;
                        case "PI":
                            workResultPi = wr;
                            break;
                        case "PO":
                            workResultPo = wr;
                            break;
                        case "II":
                        case "EI":
                        case "CI":
                        case "VI":
                            workResultGi = wr;
                            break;
                        case "IO":
                        case "EO":
                        case "CO":
                        case "VO":
                            workResultGo = wr;
                            break;
                    }
                }

                var vessel = _vessels.FindByVesselCd(container.VesselCd);

                WorkingContainer workContainer = new(workResult, portschedule, container, yard,
                    workResultDs,
                    workResultGo,
                    workResultGi,
                    workResultLd,
                    workResultPi,
                    workResultPo,
                    booking, detensionSetting, _holidays, vessel);


                workingcontainers.Add(workContainer);

                if (workingcontainers.Count > 1000)
                    throw new TooManyDataException("表示データが1000件を超えます。期間を狭めて再度検索してください。");
            }

            _workingcontainers = workingcontainers.OrderBy(c => c.ContainerNo)
                .ToList();
        }

        private async Task ShowsChangeDamageRankModalChanged()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(ShowsChangeDamageRankModalChanged));
            try
            {
                // インベントリステータス変更の登録成功後の処理
                if (string.IsNullOrEmpty(_searchSettings.Container))
                {
                    ValidatePeriod();
                    await ReloadContainerListWithPeriodAsync();
                }
                else
                {
                    ValidateContainerNumber();
                    await ReloadContainerListWithContainerNumberAsync();
                }

            }
            catch (TooManyDataException ex)
            {
                _workingcontainers.Clear();
                _errorMessages.Add(ex.Message);
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(ShowsChangeDamageRankModalChanged));
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            Logger.WriteExpectedExceptionOccured(ex);
        }

        private void CloseSendedMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(CloseSendedMessageModalButton_OnClick));

            try
            {
                _showsSendedMessageModal = false;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_user.Name, nameof(CloseSendedMessageModalButton_OnClick));
        }

        private Func<WorkingContainer, string> InventoryStatusCellStyleFunc
            => GetStyleByInventoryStatus;

        private string GetStyleByInventoryStatus(WorkingContainer workingContainer)
        {
            var style = "";
            var inv = workingContainer?.InventoryStatusTo ?? "";
            if (InventoryStatus.IsImport(inv))
            {
                style += "background-color: #99ff66;";
            }
            else if (InventoryStatus.IsExport(inv))
            {
                style += "background-color: #ffccff;";
            }
            else
            {
                style += "background-color: #ffff00;";
            }

            return style;
        }

        private void ChangeSelectedInventoryStatusList(List<InventoryStatus>? inventoryStatusList)
        {
            if (inventoryStatusList is null)
                return;

            _searchSettings.InventoryStatuses = inventoryStatusList;
            if (_searchSettings.InventoryStatuses.Any())
                _selectedInventoryStatusCodes = string.Join(",", _searchSettings.InventoryStatuses.Select(x => x.Code));
            else
                _selectedInventoryStatusCodes = TextNoSelectItem;
        }

        private void ChangeSelectedShippingLineList(List<MsmShippingLine>? shippingLineList)
        {
            if (shippingLineList is null)
                return;

            _searchSettings.ShippingLines = shippingLineList;
            if (_searchSettings.ShippingLines.Any())
                _selectedShippingCodes = string.Join(",", _searchSettings.ShippingLines.Select(x => x.ShippingCd));
            else
                _selectedShippingCodes = TextNoSelectItem;
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private async Task FromDate_OnChangeAsync(ChangeEventArgs e)
        {
            _fromDateTextColor = DefaultColor.DateEmptyTextColor;
            _searchSettings.FromDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _searchSettings.FromDate = Convert.ToDateTime(e.Value);
            _fromDateTextColor = DefaultColor.TextColor;
        }

        private async Task ToDate_OnChangeAsync(ChangeEventArgs e)
        {
            _toDateTextColor = DefaultColor.DateEmptyTextColor;
            _searchSettings.ToDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _searchSettings.ToDate = Convert.ToDateTime(e.Value);
            _toDateTextColor = DefaultColor.TextColor;
        }
    }
}