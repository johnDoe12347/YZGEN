using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Services.Queries;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.Components.TableComponent;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;
using System.Text;

namespace MS_WEB.Pages.MS184
{
    public partial class MS184VesselMode : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS184;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public ILogger<MS184VesselMode> Logger { get; set; } = null!;
        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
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
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private static readonly string TextNoSelectItem = "指定なし";
        private User _user = new();
        private List<MsmVessel> _vessels = new();
        private List<MsmHoliday> _holidays = new();
        private List<MstPortschedule> _portschedules = new();
        private List<WorkingContainer> _workingcontainers = new();
        private HashSet<WorkingContainer> _selectedContainers = new();
        private List<CustomColumn<WorkingContainer>> _columns = new();

        private MsmVessel _selectedVessel = new();
        private int _selectPortScheduleIdImp;
        private int _selectPortScheduleIdExp;
        private List<MsmShippingLine> _selectedShippingLineList = new();
        private string _selectedShippingCodes = TextNoSelectItem;
        private string _inputBlNo = "";
        private string _inputBookingNo = "";

        private List<string> _errorMessages = new();
        private bool _showsSelectShippingLineModal;
        private bool _showsChangeDamageRankModal;
        private bool _showsSendedMessageModal;
        private bool _showsLoadingIcon = false;
        private IMs184ExcelWriter _excelWriter = new Ms184ExcelWriter();

        private string _currentSelectedContainerCountLabel
            => $"選択中：{_selectedContainers.Count}/{_workingcontainers.Count}";

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_user.Name, nameof(OnInitializedAsync));

            try
            {
                var userName = await authenticationStateTask.GetUserNameAsync();
                _user = await UsersQueryService.FetchByUserName(userName);
                await PageAccessValidator.ValidateAsync(_user, this);

                //TODO 表示用の仮データ
                await CreateInitialItemsAsync();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(OnInitializedAsync));
        }

        private async Task CreateInitialItemsAsync()
        {
            _portschedules = await MstPortscheduleQueryService.FetchAllAsync();
            var vessels = await MsmVesselQueryService.FetchAllAsync();

            //不要な本船は表示しない
            vessels.RemoveAll(v => !_portschedules.Any(p => p.VesselCd == v.VesselCd));
            _vessels = vessels.OrderBy(x => x.VesselCd).ToList();

            _holidays = await MsmHolidayQueryService.FetchAllAsync();
        }

        public async Task VesselSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_user.Name, nameof(VesselSelectBox_OnChangeAsync));

            try
            {
                if (e == null) return;

                var vesselCd = e.Value.ToString();
                if (vesselCd == _selectedVessel?.VesselCd) return;

                _selectedVessel = _vessels.FindByVesselCd(vesselCd);
                _selectPortScheduleIdImp = 0;
                _selectPortScheduleIdExp = 0;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(VesselSelectBox_OnChangeAsync));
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
            Logger.WriteMethodStarted(_user.Name, nameof(SearchButton_OnClickAsync));

            try
            {
                ShowLoadingIcon();

                // 入力項目チェック
                if (!ValidateRequiredItems()) return;

                // 再読み込み
                await ReloadContainerList();

                if (_workingcontainers.Count == 0)
                    throw new DataNotFoundException();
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
            header.Append("\"STATUS\",");
            header.Append("\"コンテナNO\",");
            header.Append("\"SZ\",");
            header.Append("\"TP\",");
            header.Append("\"F/E\",");
            header.Append("\"本船\",");
            header.Append("\"CALLSIGN\",");
            header.Append("\"輸入VOY\",");
            header.Append("\"輸出VOY\",");
            header.Append("\"ETA\",");
            header.Append("\"CY\",");
            header.Append("\"港運業者\",");
            header.Append("\"船社\",");
            header.Append("\"B/L NO\",");
            header.Append("\"BOOKING NO\",");
            header.Append("\"DATE_DS\",");
            header.Append("\"CY日数\",");
            header.Append("\"DATE_GO\",");
            header.Append("\"返却先\",");
            header.Append("\"搬入CY\",");
            header.Append("\"DATE_GI\",");
            header.Append("\"DT日数\",");
            header.Append("\"DATE_LD\",");
            header.Append("\"DATE_PI\",");
            header.Append("\"DATE_PO\",");
            header.Append("\"ランク\"");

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
            foreach (var container in _workingcontainers)
            {
                await YotWorkResultCommandService.SaveIsRequestingSendingEdifactAsync(container.OrderId, true, _user.Name);
            }
        }

        private bool ValidateRequiredItems()
        {
            if (_selectedVessel?.VesselCd == null)
                _errorMessages.Add("「本船」を選択してください。");

            if (_selectPortScheduleIdImp == 0 && _selectPortScheduleIdExp == 0)
            {
                _errorMessages.Add("「輸入VOY」、もしくは「輸出VOY」を選択してください。");
            }
            else if (_selectPortScheduleIdImp > 0 && _selectPortScheduleIdExp > 0 &&
                _selectPortScheduleIdImp != _selectPortScheduleIdExp)
            {
                _errorMessages.Add("「輸入VOY」、「輸出VOY」は異なる本船です。");
            }

            if (!string.IsNullOrWhiteSpace(_inputBlNo) && !_inputBlNo.MatchesBlNoFormat())
                _errorMessages.Add("「B/L NO」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)35文字以下で入力してください。");

            if (!string.IsNullOrWhiteSpace(_inputBookingNo) && !_inputBookingNo.MatchesBookingNoFormat())
                _errorMessages.Add("「BOOKING NO」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)35文字以下で入力してください。");

            if (_errorMessages.Any())
                throw new InvalidOperationException();

            return true;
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
            if (_selectedContainers.Count < 1)
            {
                _errorMessages.Add("「コンテナ」が選択されていません。");
                throw new InvalidOperationException();
            }

            foreach (var w in _selectedContainers)
            {
                if (w.OrderId == 0)
                {
                    _errorMessages.Add("送信対象の本船作業が存在しないコンテナが含まれています。");
                    throw new InvalidOperationException();
                }
            }

            return true;

        }

        private void ContainerListLine_OnClick(WorkingContainer container)
        {
            //NavigationManager.NavigateTo($"/184ContainerMode");
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            Logger.WriteExpectedExceptionOccured(ex);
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

        private async Task ReloadContainerList()
        {
            _workingcontainers.Clear();
            _selectedContainers.Clear();

            var detensionSettings = await MsmDetensionSettingQueryService.FetchAllAsync();

            var selectPortScheduleId = _selectPortScheduleIdImp > 0 ? _selectPortScheduleIdImp : _selectPortScheduleIdExp;
            var portschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(selectPortScheduleId);
            if (portschedule == null)
            {
                _errorMessages.Add("データを取得できませんでした。");
                // todo: 異常系処理 データが取得できなかった場合の挙動は他画面と合わせる
                return;
            }

            var containers = await MstContainerQueryService.FetchByPortscheduleIdAndOperatorCdAsync(selectPortScheduleId, _user.OperatorCode.Value);
            if (containers.Count == 0)
            {
                return;
            }

            var bookings = await MstBookingQueryService.FetchByPortScheduleIdAndOperatorCdAsync(selectPortScheduleId, _user.OperatorCode.Value);

            var yards = await YotYardQueryService.FetchByContainerInfoIdListAsync(containers.ConvertAll(c => c.ContainerInfoId).ToList());

            //表示用データ作成
            List<WorkingContainer> workingcontainers = new();
            foreach (var container in containers)
            {
                if (_selectedShippingLineList.Any() && !_selectedShippingLineList.Any(x => container.ShippingCd == x.ShippingCd))
                    continue;

                if (container.ImpOrExp == 1)
                {
                    if (_selectPortScheduleIdImp == 0)
                    {
                        //輸入コンテナは不要
                        continue;
                    }
                    else if (container.Bls.Count == 0)
                    {
                        continue;
                    }
                }
                else if (container.ImpOrExp == 2)
                {
                    if (_selectPortScheduleIdExp == 0)
                    {
                        //輸出コンテナは不要
                        continue;
                    }
                    else if (container.BookingId is null)
                    {
                        continue;
                    }
                }

                var workResults = await YotWorkResultQueryService.FetchListByContainerInfoIdAsync(container.ContainerInfoId);
                if (workResults == null || workResults.Count == 0) continue;

                var bl = container.Bls.FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(_inputBlNo))
                {
                    if (bl == null || bl.BlNo != _inputBlNo) continue;
                }

                var booking = bookings.FindByBookingId(container.BookingId.GetValueOrDefault());
                if (!string.IsNullOrWhiteSpace(_inputBookingNo))
                {
                    if (booking == null || booking.BookingNo != _inputBookingNo) continue;
                }

                var yard = yards.Find(x => x.ContainerInfoId == container.ContainerInfoId);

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
                foreach (var workResult in workResults)
                {
                    switch (workResult.OperationCd)
                    {
                        case "DS":
                            workResultDs = workResult;
                            break;
                        case "LD":
                            workResultLd = workResult;
                            break;
                        case "PI":
                            workResultPi = workResult;
                            break;
                        case "PO":
                            workResultPo = workResult;
                            break;
                        case "II":
                        case "EI":
                        case "CI":
                        case "VI":
                            workResultGi = workResult;
                            break;
                        case "IO":
                        case "EO":
                        case "CO":
                        case "VO":
                            workResultGo = workResult;
                            break;
                    }
                }

                foreach (var workResult in workResults)
                {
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
                }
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
                // 入力項目チェック
                if (!ValidateRequiredItems()) return;

                // 再読み込み
                await ReloadContainerList();

            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(ShowsChangeDamageRankModalChanged));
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

        private void ChangeSelectedShippingLineList(List<MsmShippingLine>? shippingLineList)
        {
            if (shippingLineList is null)
                return;

            _selectedShippingLineList = shippingLineList;
            if (_selectedShippingLineList.Any())
                _selectedShippingCodes = string.Join(",", _selectedShippingLineList.Select(x => x.ShippingCd));
            else
                _selectedShippingCodes = TextNoSelectItem;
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

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

    }
}
