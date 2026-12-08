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
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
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
        public FileDownloader FileDownloader { get; set; } = null!;
        [Inject]
        public ILogger<MS025> Logger { get; set; } = null!;
        [Inject]
        public NavigationManager NavigationManager { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;

        private const string COLORCODE_BLACK = "#000000";
        private const string COLORCODE_WHITE = "#ffffff";
        private const string MudFirstHeaderLastColumn = "text-align: center;border-right: 1px solid var(--mud-palette-table-lines);";
        private const string MudSecondHeaderLastRowSpan = "position: relative;margin-top: -18px;display: block;padding-bottom: 24px;";
        private const string _noVesselCodeSelected = "指定なし";

        private List<MstPortschedule> _portschedulelist = null!;
        private List<MsmVessel> _vessels = new();
        private List<PortscheduleListItem> _portscheduleListItems = new();
        private List<MsmCommon> _msmCommonList = new();
        private HashSet<PortscheduleListItem> _selectPortscheduleListItem = new();
        private List<string> _errorMessages = new();
        private MsmVessel _selectedVessel = new();
        private User _user = new();
        private string _userName = "";
        private string _operatorCd = "";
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
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
        }

        private async ValueTask SetUserInfomationAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SetUserInfomationAsync));
            try
            {
                _userName = await AuthenticationStateTask.GetUserNameAsync();
                _user = await UsersQueryService.FetchByUserName(_userName);
                _operatorCd = _user.OperatorCode.Value;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SetUserInfomationAsync));
        }

        private async ValueTask LoadDisplayDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadDisplayDataAsync));
            try
            {
                var vessels = await MsmVesselQueryService.FetchAllAsync();
                _vessels = vessels.FindOrderByVesselCd();
                _msmCommonList = await MsmCommonQueryService.FetchBerthCdsAsync();
                _portscheduleListItems = await SetPortscheduleListAsync();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadDisplayDataAsync));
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
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnShowVesselRegistScreen_OnClick));
        }

        internal void BtnShowVesselUpdateScreen_OnClick(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnShowVesselUpdateScreen_OnClick));
            try
            {
                if (!SelectedSingleRow(_selectPortscheduleListItem.Count))
                {
                    _showsErrorMessageModal = true;
                    return;
                }
                _editedPortScheduleId = _selectPortscheduleListItem.Single().PortScheduleId;
                _showsEditModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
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
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }
        internal async Task BtnShowPortScheduleList_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnShowPortScheduleList_OnClickAsync));
            try
            {
                _portscheduleListItems = await SetPortscheduleListAsync();
                await DownloadPortscheduleListAsync();

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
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
                Logger.WriteUnexpectedExceptionOccured(ex);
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
                Logger.WriteUnexpectedExceptionOccured(ex);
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
                NavigationManager.NavigateTo($"/016/{portScheduleId}");
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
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
                NavigationManager.NavigateTo($"/020/{portScheduleId}");
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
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
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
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
                Logger.WriteUnexpectedExceptionOccured(ex);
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
                Logger.WriteUnexpectedExceptionOccured(ex);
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

                _portscheduleListItems = await SetPortscheduleListAsync();

                if (!HasSearchedData())
                {
                    _errorMessages.Add(ErrorMessage._searchPortScheduleNotFound);
                    _showsErrorMessageModal = true;
                    return;
                }

                await InvokeAsync(StateHasChanged);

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

            Logger.WriteMethodFinished(_userName, nameof(BtnSearch_OnClickAsync));
        }
        internal void BtnRemove_OnClick(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnRemove_OnClick));
            try
            {
                if (!SelectedAnyRow(_selectPortscheduleListItem.Count))
                {
                    _showsErrorMessageModal = true;
                    return;
                }
                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnRemove_OnClick));
        }

        private async ValueTask FetchPortscheduleListAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                _portscheduleListItems = await SetPortscheduleListAsync();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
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
                    _portscheduleListItems = await SetPortscheduleListAsync();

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
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }
        public async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                if (!SelectedAnyRow(_selectPortscheduleListItem.Count))
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                var portscheduleIds = _selectPortscheduleListItem.Select(p => p.PortScheduleId).ToList();
                if ((await MstBlQueryService.FetchByOperatorCdAndPortScheduleIdsAsync(_operatorCd, portscheduleIds)).Any())
                    _errorMessages.Add("B/L情報が存在するため削除できません。");
                if ((await MstBookingQueryService.FetchByOperatorCdAndPortScheduleIdsAsync(_operatorCd, portscheduleIds)).Any())
                    _errorMessages.Add("Booking情報が存在するため削除できません。");
                if (!string.IsNullOrEmpty(_portscheduleListItems.First().Status))
                    _errorMessages.Add("完了していた本船でしたため、削除できません。");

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
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        #region private method
        private async ValueTask<List<PortscheduleListItem>> SetPortscheduleListAsync()
        {
            var returnList = new List<PortscheduleListItem>();

            _portschedulelist = await MstPortScheduleQueryService.GetPortschedulesAsync(_selectedVessel.VesselCd, _selectedDate, _operatorCd);

            _selectPortscheduleListItem.Clear();

            foreach (var mstPortschedule in _portschedulelist.Where(p => true).OrderBy(p => p.Eta).ThenBy(p => p.VesselCd))
            {
                var msmCommon = _msmCommonList.FindByBerthCd(mstPortschedule.BerthCd);
                var containerList = await MstContainerQueryService.FetchByPortscheduleIdAndOperatorCdAsync(mstPortschedule.PortScheduleId, _operatorCd);
                var importContainer = containerList.Where(x => x.ImpOrExp == 1).ToList();
                var exportContainer = containerList.Where(x => x.ImpOrExp == 2).ToList();

                var vessel = _vessels.FindByVesselCd(mstPortschedule.VesselCd);

                var item = new PortscheduleListItem
                {
                    PortScheduleId = mstPortschedule.PortScheduleId,
                    WorkFinishDate = mstPortschedule.WorkFinishDate,
                    OperatorCd = mstPortschedule.OperatorCd,
                    VesselCd = mstPortschedule.VesselCd,
                    CallSign = vessel?.CallSign,
                    ImpVoyageNo = mstPortschedule.ImpVoyageNo,
                    TextColorImp = mstPortschedule.TextColorImp,
                    BackColorImp = mstPortschedule.BackColorImp,
                    ExpVoyageNo = mstPortschedule.ExpVoyageNo,
                    TextColorExp = mstPortschedule.TextColorExp,
                    BackColorExp = mstPortschedule.BackColorExp,
                    Eta = mstPortschedule.Eta,
                    BerthCd = msmCommon == null ? null : msmCommon.Value1,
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
                    OperatorImpVoyageNo = mstPortschedule.OperatorImpVoyageNo,
                    OperatorExpVoyageNo = mstPortschedule.OperatorExpVoyageNo
                };
                returnList.Add(item);
            }
            return returnList;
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
                    DownloadDate: now,
                    Period: $"{beginDate} ～ {endDate}",
                    Status: item.Status_Csv,
                    OperatorCd: item.OperatorCd ?? "",
                    VesselCd: item.VesselCd ?? "",
                    CallSign: item.CallSign ?? "",
                    ImpVoyageNo: item.ImpVoyageNo ?? "",
                    ExpVoyageNo: item.ExpVoyageNo ?? "",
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

        private string GetSelectedRowStyle(PortscheduleListItem importContainer, int rowIndex)
        {
            return _selectPortscheduleListItem.Contains(importContainer) ? ListStyle.Row.Selected : "";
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
    }
}
