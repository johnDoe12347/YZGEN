using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using Radzen;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Shared;
using System.Text;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using MudBlazor;

namespace MS_WEB.Pages.MS025
{
    public partial class MS025 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS025;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        private enum InnerFlg
        {
            All = -1,
            OnDock = 0,
            Inner = 1,
            OffDock = 2
        }

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmBerthsQueryService MsmBerthsQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleCommandService MstPortScheduleCommandService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        ProtectedSessionStorage sessionStorage { get; set; }
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [Inject]
        public ScrollPositioner ScrollPositioner { get; set; } = null!;
        [Inject]
        public ILogger<MS025> Logger { get; set; } = null!;
        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;

        private const string COLORCODE_BLACK = "#000000";
        private const string COLORCODE_WHITE = "#ffffff";
        private const string MudFirstHeaderLastColumn = "text-align: center;border-top: 1px solid var(--mud-palette-table-lines);";
        private const string MudSecondHeaderLastRowSpan = "position: relative;margin-top: -17px;display: block;padding-bottom: 23px;";
        private const string _noVesselCodeSelected = "指定なし";

        private List<MstPortScheduleListForCsv> _csvMstPortScheduleDataList = new();
        private List<MstPortschedule> _portschedulelist = null!;
        private List<MsmVessel> _vessels = new();
        private List<PortscheduleListItem> _portscheduleListItems = new();
        private List<MsmBerth> _berths = new();
        private List<MsmOperator> _msmOperators = new();
        private List<MsmOperator> _msmOperatorListItems = new();
        private HashSet<PortscheduleListItem> _selectPortscheduleListItem = new();
        private List<string> _errorMessages = new();
        private List<int> _portscheduleIdList = new();
        private MstPortScheduleListForCsv _csvMstPortScheduleHeader = new();
        private MsmVessel _selectedVessel = new();
        private User _user = new();
        private string _userName = "";
        private string _operatorCd = "";
        private string _naccsCodeValue = "";
        private string _selectedDateTextColor = DefaultColor.TextColor;
        private int _selectValueInnerFlg = (int)InnerFlg.All;
        private int _editedPortScheduleId = 0;
        private bool _showsCreateModal = false;
        private bool _showsEditModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsDeletedMessageModal = false;
        private bool _showsStatusChangeModal = false;
        private bool _showsCooperativeShipOperationModal = false;
        private bool _standsByLoading = false;
        private DateTime? _selectedDate = DateTime.Today;
        private bool _isSearchProcess = false;
        private bool _showsLoadingIcon = false;
        private bool _showsDcaScreenModel = false;
        private bool _showsCclScreenModal = false;
        private bool _showsPidScreenModal = false;
        private bool _showsOvsScreenModal = false;
        private bool _isDisabled = false;

        private MudDataGrid<PortscheduleListItem> _portscheduleListItemForReordering;

        private string CurrentSelectedPortScheduleCountLabel
            => $"選択中：{_selectPortscheduleListItem.Count}/{ShowTable.Count}";

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadDisplayDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await AuthenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async ValueTask LoadDisplayDataAsync()
        {
            await LoadMasterDataAsync();
            SetInitialState();
            await SetPortscheduleListAsync();
            await InvokeAsync(StateHasChanged);
            await ScrollToPosition();
        }

        private async Task LoadMasterDataAsync()
        {
            await SetMasterBerthAsync();
            await SetMasterOperatorsAsync();
            await SetSearchVesselsAsync();
            await SetSearchOperatorItemsAsync();
        }

        private async Task SetMasterBerthAsync()
        {
            _berths = await MsmBerthsQueryService.FetchAllAsync();
        }

        private async Task SetSearchVesselsAsync()
        {
            var vessels = await MsmVesselQueryService.FetchAllAsync();
            _vessels = vessels.FindOrderByVesselCd();
        }

        private async Task SetSearchOperatorItemsAsync()
        {
            var operatorNmJpn = "全て";
            var operators = await MsmOperatorQueryService.FetchOperatorByOperatorCdAsync(_operatorCd);
            foreach (var msmOperator in operators)
            {
                if (User.CanQueryAcrossOperators(msmOperator.OperatorCd))
                    msmOperator.OperatorNmJpn = operatorNmJpn;
            }
            _msmOperatorListItems = operators;
        }

        private async Task SetMasterOperatorsAsync()
        {
            var operators = await MsmOperatorQueryService.FetchOperatorByOperatorCdAsync(_operatorCd);
            _msmOperators = operators;
        }

        private void SetInitialState()
        {
            _isDisabled = _user.CannotQueryAcrossOperators();
        }

        internal async Task DisplayOperatorName_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(DisplayScope_OnChangeAsync));
            try
            {
                if (e.Value != null)
                    _operatorCd = e.Value.ToString();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DisplayScope_OnChangeAsync));
        }

        internal void BtnShowVesselRegistScreen_OnClick(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnShowVesselRegistScreen_OnClick));
            try
            {
                _showsCreateModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnShowVesselRegistScreen_OnClick));
        }

        internal void BtnShowVesselUpdateScreen_OnClick(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnShowVesselUpdateScreen_OnClick));
            try
            {
                _editedPortScheduleId = _selectPortscheduleListItem.Single().PortScheduleId;
                _showsEditModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnShowVesselUpdateScreen_OnClick));
        }
        internal void BtnShowCooperativeShipOperationScreen_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (!SelectedSingleRow(_selectPortscheduleListItem.Count))
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                _showsCooperativeShipOperationModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }
        internal async Task BtnShowPortScheduleList_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnShowPortScheduleList_OnClickAsync));
            try
            {
                await SetPortscheduleListAsync();
                await DownloadPortscheduleListAsync();

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnShowPortScheduleList_OnClickAsync));
        }
        internal void BtnShowBLListScreen_OnClick(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnShowBLListScreen_OnClick));
            try
            {
                if (!SelectedSingleRow(_selectPortscheduleListItem.Count))
                {
                    _showsErrorMessageModal = true;
                    return;
                }
                int portScheduleId = _selectPortscheduleListItem.Single().PortScheduleId;
                NavigationManager.NavigateTo($"/001/{portScheduleId}");
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnShowBLListScreen_OnClick));
        }
        internal void BtnShowBLProgressScreen_OnClick(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnShowBLProgressScreen_OnClick));
            try
            {
                if (!SelectedSingleRow(_selectPortscheduleListItem.Count))
                {
                    _showsErrorMessageModal = true;
                    return;
                }
                int portScheduleId = _selectPortscheduleListItem.Single().PortScheduleId;
                NavigationManager.NavigateTo($"/005/{portScheduleId}");
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnShowBLProgressScreen_OnClick));
        }
        internal void BtnShowBookingListScreen_OnClick(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnShowBookingListScreen_OnClick));
            try
            {
                if (!SelectedSingleRow(_selectPortscheduleListItem.Count))
                {
                    _showsErrorMessageModal = true;
                    return;
                }
                int portScheduleId = _selectPortscheduleListItem.Single().PortScheduleId;
                NavigationManager.NavigateTo($"/015/{portScheduleId}");
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnShowBookingListScreen_OnClick));
        }
        internal void BtnShowBookingProgressScreen_OnClick(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnShowBookingProgressScreen_OnClick));
            try
            {
                if (!SelectedSingleRow(_selectPortscheduleListItem.Count))
                {
                    _showsErrorMessageModal = true;
                    return;
                }
                int portScheduleId = _selectPortscheduleListItem.Single().PortScheduleId;
                NavigationManager.NavigateTo($"/018/{portScheduleId}");
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnShowBookingProgressScreen_OnClick));
        }

        internal void BtnShowStatusChangeScreen_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnShowStatusChangeScreen_OnClick));

            try
            {
                if (!SelectedSingleRow(_selectPortscheduleListItem.Count))
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                int portScheduleId = _selectPortscheduleListItem.Single().PortScheduleId;
                NavigationManager.NavigateTo($"/182/{portScheduleId}");
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(BtnShowStatusChangeScreen_OnClick));
        }

        internal async Task DisplayScope_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(DisplayScope_OnChangeAsync));
            try
            {
                _selectValueInnerFlg = int.TryParse(e?.Value?.ToString(), out var value) ? value : (int)InnerFlg.All;

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DisplayScope_OnChangeAsync));
        }
        internal void VesselSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VesselSelectBox_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;

                if (value == _noVesselCodeSelected)
                    _selectedVessel.VesselCd = string.Empty;

                _selectedVessel = _vessels.FirstOrDefault(v => v.VesselCd == value) ?? new();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(VesselSelectBox_OnChange));
        }
        internal async Task BtnSearch_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnSearch_OnClickAsync));
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;
                ShowLoadingIcon();

                await SetPortscheduleListAsync();

                if (!HasSearchedData())
                {
                    _errorMessages.Add(ErrorMessage._searchPortScheduleNotFound);
                    _showsErrorMessageModal = true;
                    return;
                }

                await InvokeAsync(StateHasChanged);
                await ScrollToPosition();

                if (_errorMessages.Any())
                    return;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchProcess = false;
            }

            Logger.WriteMethodFinished(_userName, nameof(BtnSearch_OnClickAsync));
        }

        private async Task ScrollToPosition()
        {
            if (_selectedDate == null)
                return;

            var etaStr = ShowTable.Where(x => x.Eta >= _selectedDate)
                .OrderBy(x => x.Eta)
                .Select(x => x.EtaStr)
                .FirstOrDefault();
            if (string.IsNullOrWhiteSpace(etaStr))
                return;

            await ScrollPositioner.ScrollToPortScheduleRowByEta(etaStr);
        }

        internal void BtnRemove_OnClick(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnRemove_OnClick));
            try
            {
                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnRemove_OnClick));
        }

        private async ValueTask FetchPortscheduleListAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                await SetPortscheduleListAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        public async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                if (_standsByLoading)
                {
                    await SetPortscheduleListAsync();
                    await InvokeAsync(StateHasChanged);
                }

                await Task.Run(() =>
                {
                    _errorMessages.Clear();
                    _showsConfirmationModal = false;
                    _showsErrorMessageModal = false;
                    _showsDeletedMessageModal = false;
                    _standsByLoading = false;
                });
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }
        public async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                _errorMessages.Clear();
                if (!SelectedAnyRow(_selectPortscheduleListItem.Count))
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                var portscheduleIds = _selectPortscheduleListItem.Select(p => p.PortScheduleId).ToList();
                var blPortschedules = await MstBlQueryService.FetchByOperatorCdAndPortScheduleIdsAsync(_operatorCd, portscheduleIds);
                var bookingPortschedules = await MstBookingQueryService.FetchByOperatorCdAndPortScheduleIdsAsync(_operatorCd, portscheduleIds);

                var finishedPortschedules = _selectPortscheduleListItem
                    .Where(portschedule => !string.IsNullOrEmpty(portschedule.Status))
                    .Select(portschedule => portschedule.VesselCd)
                    .ToList();

                var cancelledPortschedules = _selectPortscheduleListItem
                    .Where(portschedule => portschedule.IsCanceled == true)
                    .Select(portschedule => portschedule.VesselCd)
                    .ToList();

                if (finishedPortschedules.Any())
                    _errorMessages.Add($"選択した本船 [{string.Join("、", finishedPortschedules)}] は削除できません。本船完了の実績があります。");

                if (blPortschedules.Any() || bookingPortschedules.Any())
                {
                    var vesselCds = new List<string>();
                    vesselCds.AddRange(blPortschedules?.FindVesselCdList());
                    vesselCds.AddRange(bookingPortschedules?.FindVesselCdList());
                    vesselCds = vesselCds.Distinct().ToList();

                    _errorMessages.Add($"選択した本船 [{string.Join("、", vesselCds)}] は削除できません。貨物情報が登録されています。");
                }

                if (cancelledPortschedules.Any())
                    _errorMessages.Add($"選択した本船 [{string.Join("、", cancelledPortschedules)}] は削除できません。抜港フラグが設定されています。");

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await MstPortScheduleCommandService.DeleteAsync(_selectPortscheduleListItem, _userName);
                _showsConfirmationModal = false;
                _showsDeletedMessageModal = true;
                _standsByLoading = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        #region private method
        private async ValueTask SetPortscheduleListAsync()
        {
            _selectPortscheduleListItem.Clear();
            _portschedulelist = await MstPortScheduleQueryService.GetPortschedulesAsync(_selectedVessel.VesselCd, _selectedDate, _operatorCd);
            _portscheduleListItems = await CreatePortscheduleListItemsAsync();
        }

        private async Task<List<PortscheduleListItem>> CreatePortscheduleListItemsAsync()
        {
            var returnList = new List<PortscheduleListItem>();
            var sourceSchedules = _portschedulelist
                .OrderBy(p => p.Eta)
                .ThenBy(p => p.VesselCd)
                .ToArray();

            foreach (var mstPortschedule in sourceSchedules)
            {
                var berth = _berths.FindByBerthCode(mstPortschedule.BerthCd);
                var containerList = await MstContainerQueryService.FetchScheduleSummary(mstPortschedule.PortScheduleId);
                var importContainer = containerList.Where(x => x.ImpOrExp == 1).ToList();
                var exportContainer = containerList.Where(x => x.ImpOrExp == 2).ToList();
                var vessel = _vessels.FindByVesselCd(mstPortschedule.VesselCd);
                var operatorNmJpn = _msmOperators.FindOperatorNmJpnByOperatorCd(mstPortschedule.OperatorCd);

                var item = new PortscheduleListItem
                {
                    PortScheduleId = mstPortschedule.PortScheduleId,
                    WorkFinishDate = mstPortschedule.WorkFinishDate,
                    OperatorNmJpn = operatorNmJpn,
                    VesselCd = mstPortschedule.VesselCd,
                    VesselName = !string.IsNullOrWhiteSpace(vessel.VesselNmEng) ? vessel.VesselNmEng : vessel.VesselNmJpn,
                    CallSign = vessel?.CallSign,
                    ImpVoyageNo = mstPortschedule.ImpVoyageNo,
                    TextColorImp = mstPortschedule.TextColorImp,
                    BackColorImp = mstPortschedule.BackColorImp,
                    ExpVoyageNo = mstPortschedule.ExpVoyageNo,
                    TextColorExp = mstPortschedule.TextColorExp,
                    BackColorExp = mstPortschedule.BackColorExp,
                    RoutesCd = mstPortschedule.RoutesCd,
                    Eta = mstPortschedule.Eta,
                    BerthCd = berth?.Name,
                    WorkStartDt = mstPortschedule.WorkStartDt,
                    WorkEndDt = mstPortschedule.WorkEndDt,
                    Etd = mstPortschedule.Etd,
                    YardBlockId = mstPortschedule.YardBlockId,
                    Remarks = mstPortschedule.Remarks,
                    UpdateDt = mstPortschedule.UpdateDt,
                    InnerFlg = mstPortschedule.InnerFlg,
                    ImportContainers = importContainer,
                    ExportContainers = exportContainer,
                    TextColorVessel = vessel?.TextColor,
                    BackColorVessel = vessel?.BackColor,
                    IsOffDock = mstPortschedule.IsOffDock,
                    IsCanceled = mstPortschedule.IsCanceled,
                    CyOpenDate = mstPortschedule.CyOpenDate,
                    ReeferCyOpenDate = mstPortschedule.ReeferCyOpenDate,
                    HazardCyOpenDate = mstPortschedule.HazardCyOpenDate
                };
                returnList.Add(item);
            }

            return returnList;
        }

        private void ShowUnexpectedErrorModal(Exception ex)
        {
            _errorMessages.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private async ValueTask DownloadPortscheduleListAsync()
        {
            var csvDataList = new List<CSVPortscheduleList> { CSVPortscheduleList.GenerateHeader, };
            var now = DateTime.Now.ToString("yyyy/MM/dd");
            var beginDate = _selectedDate?.AddDays(-14).ToString("yyyy/MM/dd") ?? string.Empty;
            var endDate = _selectedDate?.AddDays(14).ToString("yyyy/MM/dd") ?? string.Empty;
            foreach (var item in _portscheduleListItems)
            {
                csvDataList.Add(new(
                    Status: item.Status_Csv,
                    OperatorCd: item.OperatorCd ?? "",
                    VesselCd: item.VesselCd ?? "",
                    CallSign: item.CallSign ?? "",
                    ImpVoyageNo: item.ImpVoyageNo ?? "",
                    ExpVoyageNo: item.ExpVoyageNo ?? "",
                    Route: item.RoutesCd ?? "",
                    Eta: item.EtaStr_Csv,
                    BerthCd: item.BerthCd ?? "",
                    Etd: item.EtdStr_Csv,
                    Imp40e: item.Imp40e.ToString(),
                    Imp40f: item.Imp40f.ToString(),
                    Imp20e: item.Imp20e.ToString(),
                    Imp20f: item.Imp20f.ToString(),
                    Exp40e: item.Exp40e.ToString(),
                    Exp40f: item.Exp40f.ToString(),
                    Exp20e: item.Exp20e.ToString(),
                    Exp20f: item.Exp20f.ToString(),
                    Total: item.Total.ToString(),
                    Remarks: item.Remarks ?? ""
                ));
            }
            await DownloadCsvFileAsync(csvDataList, "PortscheduleList.csv");
        }

        private async ValueTask DownloadCsvFileAsync(IEnumerable<CSVPortscheduleList> csvDataList, string fileName)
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

        private bool SelectedAnyRow(int rowCount)
        {
            if (rowCount < 1)
            {
                _errorMessages.Add(ErrorMessage._portScheduleSelectionRequired);
                _showsErrorMessageModal = true;
                return false;
            }
            return true;
        }
        private bool SelectedSingleRow(int rowCount)
        {
            if (!SelectedAnyRow(rowCount))
                return false;

            if (rowCount > 1)
            {
                _errorMessages.Add(ErrorMessage._notEditableMultipleData);
                return false;
            }
            return true;
        }
        private List<PortscheduleListItem> ShowTable
        {
            get
            {
                var schedules = _selectValueInnerFlg switch
                {
                    (int)InnerFlg.OnDock => _portscheduleListItems.Where(schedule => schedule.IsOffDock != true),
                    (int)InnerFlg.OffDock => _portscheduleListItems.Where(schedule => schedule.IsOffDock == true),
                    (int)InnerFlg.Inner => _portscheduleListItems.Where(schedule => schedule.InnerFlg == 1),
                    _ => _portscheduleListItems,
                };

                return schedules.ToList();
            }
        }
        #endregion

        private bool HasSearchedData()
        {
            return ShowTable?.Any(x => x is not null) ?? false;
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private string GetSelectedRowStyle(PortscheduleListItem mstPortschedule, int rowIndex)
        {
            if (_selectPortscheduleListItem.Contains(mstPortschedule))
            {
                mstPortschedule.BackColorVessel = ListStyle.Row.Selected;
                mstPortschedule.BackColorImp = ListStyle.Row.Selected;
                mstPortschedule.BackColorExp = ListStyle.Row.Selected;
                return ListStyle.Row.Selected;
            }
            else
            {
                var portSchedule = _portschedulelist
                    .SingleOrDefault(item => item.PortScheduleId == mstPortschedule.PortScheduleId);
                var vessel = _vessels.SingleOrDefault(item => item.VesselCd == mstPortschedule.VesselCd);
                mstPortschedule.BackColorVessel = vessel?.BackColor;
                mstPortschedule.BackColorExp = portSchedule?.BackColorExp;
                mstPortschedule.BackColorImp = portSchedule?.BackColorImp;
                return "";
            }
        }

        private Func<PortscheduleListItem, string> _vesselCdCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColorVessel) ? DefaultColor.TextColor : x.TextColorVessel;
            var backColor = string.IsNullOrWhiteSpace(x.BackColorVessel) ? DefaultColor.BackColor : x.BackColorVessel;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private Func<PortscheduleListItem, string> _impVoyageNoCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColorImp) ? DefaultColor.TextColor : x.TextColorImp;
            var backColor = string.IsNullOrWhiteSpace(x.BackColorImp) ? DefaultColor.BackColor : x.BackColorImp;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private Func<PortscheduleListItem, string> _expVoyageNoCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColorExp) ? DefaultColor.TextColor : x.TextColorExp;
            var backColor = string.IsNullOrWhiteSpace(x.BackColorExp) ? DefaultColor.BackColor : x.BackColorExp;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private async Task NaccsCodeSelectBox_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                OpenNaccsModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void OpenNaccsModal()
        {
            _errorMessages.Clear();

            if (string.IsNullOrWhiteSpace(_naccsCodeValue))
            {
                _errorMessages.Add("「NACCS」が選択されていません。");
                _showsErrorMessageModal = true;
                return;
            }

            switch (_naccsCodeValue)
            {
                case "CCL":
                    OpenCclModal();
                    break;

                case "DCA":
                    OpenDcaModal();
                    break;

                case "PID":
                    OpenPidModal();
                    break;

                case "OVS":
                    OpenOvsModal();
                    break;
            }
        }
        private void OpenOvsModal()
        {
            if (!_selectPortscheduleListItem.Any())
            {
                _errorMessages.Add(ErrorMessage._portScheduleSelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }

            if (_selectPortscheduleListItem.Count() > 1)
            {
                _errorMessages.Add("選択できる[本船] は 1 隻です。");
                _showsErrorMessageModal = true;
                return;
            }
            _showsOvsScreenModal = true;
        }
        private void OpenDcaModal()
        {
            if (!_selectPortscheduleListItem.Any())
            {
                _errorMessages.Add(ErrorMessage._portScheduleSelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }

            var maxPortscheduleCount = 5;

            if (_selectPortscheduleListItem.Count > maxPortscheduleCount)
            {
                _errorMessages.Add("選択できる[本船] は最大 5 隻までです。");
                _showsErrorMessageModal = true;
                return;
            }

            _portscheduleIdList = _selectPortscheduleListItem.Select(c => Convert.ToInt32(c.PortScheduleId)).ToList();
            _showsDcaScreenModel = true;
        }

        private void OpenCclModal()
        {
            if (!_selectPortscheduleListItem.Any())
            {
                _errorMessages.Add(ErrorMessage._portScheduleSelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }

            if (_selectPortscheduleListItem.Count() > 1)
            {
                _errorMessages.Add(ErrorMessage._singlePortScheduleSelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }

            _showsCclScreenModal = true;
        }

        private void OpenPidModal()
        {
            if (!_selectPortscheduleListItem.Any())
            {
                _errorMessages.Add(ErrorMessage._portScheduleSelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }

            if (_selectPortscheduleListItem.Count() > 1)
            {
                _errorMessages.Add(ErrorMessage._singlePortScheduleSelectionRequired);
                _showsErrorMessageModal = true;
                return;
            }

            _showsPidScreenModal = true;
        }

        private void CancelButtonCallBack()
        {
            _showsDcaScreenModel = false;
            _showsCclScreenModal = false;
            _showsPidScreenModal = false;
            _showsOvsScreenModal = false;
        }

        private async Task SelectedDate_OnChangeAsync(ChangeEventArgs e)
        {
            _selectedDateTextColor = DefaultColor.DateEmptyTextColor;
            _selectedDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _selectedDate = Convert.ToDateTime(e.Value);
            _selectedDateTextColor = DefaultColor.TextColor;
        }

        private async ValueTask CloseCreateModal()
        {
            var portScheduleId = await sessionStorage.GetAsync<int>("PortScheduleId");
            _editedPortScheduleId = Convert.ToInt32(portScheduleId.Value);

            _showsEditModal = false;
            _showsCreateModal = false;
        }

        private async Task TriggerPortScheduleColoumnsPanelBtn_OnClickAsync()
        {
            if (_portscheduleListItemForReordering != null)
                _portscheduleListItemForReordering.ShowColumnsPanel();
        }

        private async Task NavigateDownloadMstPortscheduleButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await DownloadMstPortscheduleListAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DownloadMstPortscheduleListAsync()
        {
            _csvMstPortScheduleDataList.Clear();

            var sortedFilteredData = _portscheduleListItemForReordering.FilteredItems.ToList();

            await CreateMstPortScheduleDataListForCsvAsync(sortedFilteredData);

            var fileName = string.Format("本船リスト_{0}.csv", DateTime.Now.ToString("yyyyMMddHHmmss"));

            await using var memoryStream = new MemoryStream();
            await using var fileStream = new StreamWriter(memoryStream, Encoding.UTF8);

            var columnHeaders = GetCsvHeaders();
            fileStream.WriteLine(columnHeaders);

            foreach (var csvData in _csvMstPortScheduleDataList)
            {
                IEnumerable<string> values = csvData.GetType().GetProperties()
                    .Select(p => "\"" + p.GetValue(csvData)?.ToString() + "\"" ?? "");
                fileStream.WriteLine(string.Join(',', values));
            }

            await fileStream.FlushAsync();
            memoryStream.Position = 0;

            await FileDownloader.DownloadAsync(memoryStream, fileName);
        }

        private async ValueTask CreateMstPortScheduleDataListForCsvAsync(List<PortscheduleListItem> portscheduleListItems)
        {
            foreach (var mstPortScheduleDataForGridView in portscheduleListItems)
            {
                MstPortScheduleListForCsv mstPortScheduleData = new();

                mstPortScheduleData.IsFinished = mstPortScheduleDataForGridView.IsFinished.ToString() ?? "";
                mstPortScheduleData.OperatorNmJpn = mstPortScheduleDataForGridView.OperatorNmJpn?.Trim() ?? "";
                mstPortScheduleData.VesselCd = mstPortScheduleDataForGridView.VesselCd ?? "";
                mstPortScheduleData.VesselName = mstPortScheduleDataForGridView.VesselName ?? "";
                mstPortScheduleData.CallSign = mstPortScheduleDataForGridView.CallSign ?? "";
                mstPortScheduleData.ImpVoyageNo = mstPortScheduleDataForGridView.ImpVoyageNo ?? "";
                mstPortScheduleData.ExpVoyageNo = mstPortScheduleDataForGridView.ExpVoyageNo ?? "";
                mstPortScheduleData.RoutesCd = mstPortScheduleDataForGridView.RoutesCd ?? "";
                mstPortScheduleData.OperatorImpVoyageNo = mstPortScheduleDataForGridView.OperatorImpVoyageNo ?? "";
                mstPortScheduleData.OperatorExpVoyageNo = mstPortScheduleDataForGridView.OperatorExpVoyageNo ?? "";
                mstPortScheduleData.EtaStr = mstPortScheduleDataForGridView.EtaStr_Csv ?? "";
                mstPortScheduleData.EtdStr = mstPortScheduleDataForGridView.EtdStr_Csv ?? "";
                mstPortScheduleData.YardBlockId = mstPortScheduleDataForGridView.YardBlockId ?? "";
                mstPortScheduleData.Imp40e = mstPortScheduleDataForGridView.Imp40e;
                mstPortScheduleData.Imp40f = mstPortScheduleDataForGridView.Imp40f;
                mstPortScheduleData.Imp20e = mstPortScheduleDataForGridView.Imp20e;
                mstPortScheduleData.Imp20f = mstPortScheduleDataForGridView.Imp20f;
                mstPortScheduleData.Exp40e = mstPortScheduleDataForGridView.Exp40e;
                mstPortScheduleData.Exp40f = mstPortScheduleDataForGridView.Exp40f;
                mstPortScheduleData.Exp20e = mstPortScheduleDataForGridView.Exp20e;
                mstPortScheduleData.Exp20f = mstPortScheduleDataForGridView.Exp20f;
                mstPortScheduleData.Total = mstPortScheduleDataForGridView.Total;
                mstPortScheduleData.Remarks = mstPortScheduleDataForGridView.Remarks?.Trim() ?? "";

                _csvMstPortScheduleDataList.Add(mstPortScheduleData);
            }
        }

        private string GetCsvHeaders()
        {
            return string.Join(",", _portscheduleListItemForReordering.RenderedColumns
                  .Where(col => !string.IsNullOrWhiteSpace(col.Title))
                  .Select(col => col.Title));
        }
    }
}
