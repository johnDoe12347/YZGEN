using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using MudBlazor;
using System.Text;

namespace MS_WEB.Pages.MS042
{
    public partial class MS042 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS042;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstInspectionQueryService MstInspectionQueryService { get; set; } = null!;
        [Inject]
        public IMstInspectionCommandService MstInspectionCommandService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkScheduleQueryService YotWorkScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS042> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MstContainer> _mstContainerList = new();
        private List<InspectionDataForGridView> _inspectionList = new();
        private List<MstInspection> _mstInspectionList = new();
        private List<MsmCommon> _msmCommonList = new();
        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<MsmVessel> _msmVesselListForSearch = new();
        private List<MstPortschedule> _mstPortscheduleListForSearch = new();
        private List<MstBooking> _mstBookingList = new();
        private List<InspectionDataForCsv> _inspectionDataForCsvList = new();
        private List<MstPermission> _mstPermissionList = new();
        private List<MstInspectionListForCsv> _csvMstInspectionDataList = new();
        private HashSet<InspectionDataForGridView> _selectedInspectionList = new();
        private List<string> _errorMessageList = new();
        private List<string> _undeleteableContainerList = new();
        private User _user = new();
        private MstInspectionListForCsv _csvMstInspectionHeader = new();
        private string _userName = "";
        private string _operatorCd;
        private bool _showsDeleteConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _isSearchProcess = false;
        private bool _showInspectionRegisterModel = false;
        private bool _showInspectionEditModel = false;
        private bool _ShowsContainerInfoUpdateModal = false;
        private bool _ShowsContainerHistoryUpdateModal = false;
        private bool _showsLoadingIcon = false;
        private bool _isDisableItem = true;
        private DateTime _inspectionDate = DateTime.Now.Date;
        private int deletedItemCount;

        private MudDataGrid<InspectionDataForGridView> _inspectionDataForReordering;

        private int InspectionId { get; set; } = 0;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName);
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
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            Logger.WriteMethodStarted(_userName);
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
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await SearchButton_OnClickAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ClearInspectionList()
        {
            _inspectionList.Clear();
            _selectedInspectionList.Clear();
        }

        private async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;

                ShowLoadingIcon();

                await Task.Run(async () =>
                {
                    await LoadInspectionDataAsync();

                    CreateDisplayData();
                });

                if (_errorMessageList.Any())
                    return;

                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchProcess = false;
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask LoadInspectionDataAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _mstInspectionList = await MstInspectionQueryService.FetchByOperatorCdAndInspectionDataAsync(_operatorCd, _inspectionDate);

                var containerInfoIdList = _mstInspectionList.CreateContainerInfoIdList();

                _mstContainerList = await MstContainerQueryService.FetchByContainerInfoIdListAsync(containerInfoIdList);
                _mstPermissionList = await MstPermissionQueryService.FetchByContainerInfoIdListAsync(containerInfoIdList);

                if (_mstInspectionList == null || _mstInspectionList.Count == 0)
                {
                    _errorMessageList.Add("データを取得できませんでした。");
                    return;
                }

                var inspectionContentsDivList = _mstInspectionList.CreateInspectionContentsDivList();
                _msmCommonList = await MsmCommonQueryService.FetchInspectionContentsByInspectionContentsDivListAsync(inspectionContentsDivList);

                _msmShippingLineList = await MsmShippingLineQueryService.FetchAllAsync();

                var vesselCdList = _mstInspectionList.CreateVesselCdList();
                _msmVesselListForSearch = await MsmVesselQueryService.FetchByVesselCdListAsync(vesselCdList);

                var portscheduleIdList = _mstInspectionList.CreatePortscheduleIdList();
                _mstPortscheduleListForSearch = await MstPortScheduleQueryService.FetchByPortscheduleIdListAsync(portscheduleIdList);

                var bookingIdList = _mstContainerList.CreateBookingIdList();
                _mstBookingList = await MstBookingQueryService.FetchByBookingIdListAsync(bookingIdList);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void CreateDisplayData()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                ClearInspectionList();

                foreach (var mstInspection in _mstInspectionList)
                {
                    var mstContainer = mstInspection.ContainerInfoId.HasValue ? _mstContainerList.FindByContainerInfoId(mstInspection.ContainerInfoId ?? 0) : null;

                    if (mstContainer == null)
                        mstContainer = new MstContainer();

                    var msmCommon = _msmCommonList.FindByInspectionContentsDiv(mstInspection.InspectionContentsDiv.ToString());

                    var msmShippingLine = _msmShippingLineList.FindByShippingCd(mstInspection.ShippingCd);

                    var msmVessel = _msmVesselListForSearch.FindByVesselCd(mstInspection.VesselCd) ?? new MsmVessel();
                    var mstPortschedule = _mstPortscheduleListForSearch.FindByPortscheduleId(mstInspection.PortScheduleId ?? 0) ?? new MstPortschedule();

                    MstBl mstBl = null;
                    MstBooking mstBooking = null;
                    MsmShippingLine msmShippingLineForBl = null;
                    MsmShippingLine msmShippingLineForBooking = null;
                    MstPermission mstPermission = null;

                    if (mstContainer != null)
                    {
                        mstBl = mstContainer.Bls.FirstOrDefault();

                        if (mstBl != null)
                            msmShippingLineForBl = _msmShippingLineList.FindByShippingCd(mstBl.ShippingCd);

                        mstBooking = _mstBookingList.FindByBookingId(mstContainer.BookingId ?? 0);

                        if (mstBooking != null)
                            msmShippingLineForBooking = _msmShippingLineList.FindByShippingCd(mstBooking.ShippingCd);

                        mstPermission = _mstPermissionList.FindByContainerInfoId(mstContainer.ContainerInfoId);

                        if (mstPermission == null)
                            mstPermission = new();
                    }

                    var inspectionData = new InspectionDataForGridView(mstInspection, msmShippingLine, msmVessel, mstContainer, mstPortschedule, msmCommon, mstBl, mstBooking, msmShippingLineForBl, msmShippingLineForBooking, mstPermission);
                    _inspectionList.Add(inspectionData);
                }

                _inspectionList = _inspectionList
                    .OrderBy(inspection => inspection.InspectionDate)
                    .ThenBy(inspection => inspection.InspectionStartDt)
                    .ThenBy(inspection => inspection.ShippingCd)
                    .ThenBy(inspection => inspection.ContainerNo)
                    .ToList();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await Task.Run(() =>
                {
                    _showsDeleteConfirmationModal = false;
                    _showsSavedMessageModal = false;
                    _errorMessageList.Clear();
                    _isSearchProcess = false;
                });
            }
            catch (Exception ex)
            {
                _isSearchProcess = false;
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task NavigateInspectionRegisterScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showInspectionRegisterModel = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task NavigateInspectionEditScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                InspectionId = _selectedInspectionList.FirstOrDefault().InspectionId;
                _showInspectionEditModel = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CancelButtonCallBack()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await LoadCurrentMasterDataAsync();
                _showInspectionRegisterModel = false;
                _showInspectionEditModel = false;

                if (InspectionId != 0)
                    _selectedInspectionList = _inspectionList.Where(x => x.InspectionId == InspectionId).ToHashSet();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task NavigateContainerInfoAttrRegisterScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await ValidateAsync();

                if (_errorMessageList.Any())
                    return;

                _ShowsContainerInfoUpdateModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task NavigateContainerInfoHistoryScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await ValidateAsync();

                if (_errorMessageList.Any())
                    return;

                _ShowsContainerHistoryUpdateModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!IsSelectingInspections())
                    _errorMessageList.Add("行が選択または指定されていません。");
                else if (!IsSelectingOneInspection())
                    _errorMessageList.Add("複数行を同時に編集することはできません。");
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private bool IsSelectingInspections()
        {
            return _selectedInspectionList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingOneInspection()
        {
            return _selectedInspectionList?.Count(x => x is not null) == 1;
        }

        private async Task ExportCsv_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await LoadInspectionDataAsync();

                CreateCsvData();

                await DownloadCsvFileAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void CreateCsvData()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _inspectionDataForCsvList = new();

                foreach (var mstInspection in _mstInspectionList)
                {
                    var mstContainer = mstInspection.ContainerInfoId.HasValue ? _mstContainerList.FindByContainerInfoId(mstInspection.ContainerInfoId ?? 0) : null;

                    if (mstContainer == null)
                        mstContainer = new MstContainer();

                    var msmCommon = _msmCommonList.FindByInspectionContentsDiv(mstInspection.InspectionContentsDiv.ToString());

                    var msmShippingLine = _msmShippingLineList.FindByShippingCd(mstInspection.ShippingCd);

                    MstBl mstBl = null;
                    MstBooking mstBooking = null;
                    MsmShippingLine msmShippingLineForBl = null;
                    MsmShippingLine msmShippingLineForBooking = null;

                    if (mstContainer != null)
                    {
                        mstBl = mstContainer.Bls.FirstOrDefault();

                        if (mstBl != null)
                            msmShippingLineForBl = _msmShippingLineList.FindByShippingCd(mstBl.ShippingCd);

                        mstBooking = _mstBookingList.FindByBookingId(mstContainer.BookingId ?? 0);

                        if (mstBooking != null)
                            msmShippingLineForBooking = _msmShippingLineList.FindByShippingCd(mstBooking.ShippingCd);
                    }

                    var inspectionData = new InspectionDataForCsv(mstInspection, msmShippingLine, mstContainer, msmCommon, mstBl, mstBooking, msmShippingLineForBl, msmShippingLineForBooking);
                    _inspectionDataForCsvList.Add(inspectionData);
                }

                _inspectionDataForCsvList = _inspectionDataForCsvList
                    .OrderBy(inspection => inspection.InspectionDate)
                    .ThenBy(inspection => inspection.InspectionStartDt)
                    .ThenBy(inspection => inspection.ShippingCd)
                    .ThenBy(inspection => inspection.ContainerNo)
                    .ToList();

                CreateHeaderForCsv();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void CreateHeaderForCsv()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _inspectionDataForCsvList.Insert(0, new InspectionDataForCsv
                {
                    Now = "出力日",
                    ShippingCd = "船社",
                    VesselCd = "本船",
                    VoyageNo = "VOY",
                    OperatorCd = "港運業者",
                    ContainerNo = "コンテナNO",
                    ContainerSize = "SZ",
                    ContainerType = "TP",
                    InspectionCd = "検査コード",
                    InspectionNm = "検査名",
                    InspectionContentsDiv = "検査内容",
                    WithoutReturnFlg = "返却無",
                    InspectionDate = "検査日",
                    InspectionCompletionDate = "検査完了日",
                    InspectionStartDt = "検査開始",
                    InspectionEndDt = "検査終了",
                    HsCd = "品名",
                    BlNoBookingNo = "BL/Booking",
                    Seal1 = "Seal NO1",
                    Seal2 = "Seal NO2",
                    Seal3 = "Seal NO3",
                    Reseal1 = "Reseal NO1",
                    Reseal2 = "Reseal NO2",
                    Reseal3 = "Reseal NO3",
                    SamplePermitNo = "見本持出許可番号",
                    InspectionCompletionFlg = "検査完了",
                    ContinuationInspectionFlg = "継続検査",
                    NaccsCd = "NACCS",
                    Remarks = "Remarks"
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task DownloadCsvFileAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                using (MemoryStream memoryStream = new())
                {
                    using (StreamWriter fileStream = new(memoryStream, Encoding.UTF8))
                    {
                        foreach (var csvData in _inspectionDataForCsvList)
                        {
                            var rowData = "";

                            foreach (var prop in csvData.GetType().GetProperties())
                            {
                                rowData = string.Concat(rowData, $"{prop.GetValue(csvData)},");
                            }

                            fileStream.WriteLine(rowData);
                        }

                        fileStream.Flush();
                        memoryStream.Position = 0;
                        var fileName = "InspectionList.csv";
                        await FileDownloader.DownloadAsync(memoryStream, fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task ShowDeleteConfirmationButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowDeleteConfirmationButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsDeleteConfirmationModal = true;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowDeleteConfirmationButton_OnClickAsync));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                await DeleteValidateAsync();

                var _selectedListToDelete = new List<MstInspection>();

                if (_undeleteableContainerList.Any())
                {
                    _errorMessageList.Add($"選択したコンテナ［{string.Join("、", _undeleteableContainerList)}］は削除できません。検査完了の実績があります。");
                }
                else
                {
                    foreach (var item in _selectedInspectionList)
                    {
                        var mstItem = _mstInspectionList.FirstOrDefault(m => m.InspectionId == item.InspectionId);
                        if (mstItem != null)
                            _selectedListToDelete.Add(mstItem);
                    }

                    if (_selectedListToDelete.Any())
                    {
                        await MstInspectionCommandService.DeleteAsync(_selectedListToDelete);
                        deletedItemCount = _selectedListToDelete.Count;
                        _showsSavedMessageModal = true;
                    }
                }
                _showsDeleteConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private async ValueTask DeleteValidateAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _undeleteableContainerList.Clear();

                foreach (var item in _selectedInspectionList)
                {
                    if (item.Status == "完了")
                        _undeleteableContainerList.Add(item.ContainerNo);
                }
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task NoButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NoButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsDeleteConfirmationModal = false;
                });
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NoButton_OnClickAsync));
        }

        private async Task ReloadPageButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await OnInitializedAsync();
                await Task.Run(() =>
                {
                    _showsSavedMessageModal = false;
                    _errorMessageList.Clear();
                    _isSearchProcess = false;
                });
            }
            catch (Exception ex)
            {
                _isSearchProcess = false;
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task TriggerInspectionColoumnsPanelBtn_OnClickAsync()
        {
            if (_inspectionDataForReordering != null)
                _inspectionDataForReordering.ShowColumnsPanel();
        }

        private string CurrentSelectedInspectionCountLabel
            => $"選択中：{_selectedInspectionList.Count}/{_inspectionList.Count}";

        private Func<InspectionDataForGridView, string> _shippingCdCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.ShippingLineTextColor) ? DefaultColor.TextColor : x.ShippingLineTextColor;
            var backColor = string.IsNullOrWhiteSpace(x.ShippingLineBackColor) ? DefaultColor.BackColor : x.ShippingLineBackColor;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private Func<InspectionDataForGridView, string> _vesselCdCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColor) ? DefaultColor.TextColor : x.TextColor;
            var backColor = string.IsNullOrWhiteSpace(x.BackColor) ? DefaultColor.BackColor : x.BackColor;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private Func<InspectionDataForGridView, string> _voyageNoCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.VoyageTextColor) ? DefaultColor.TextColor : x.VoyageTextColor;
            var backColor = string.IsNullOrWhiteSpace(x.VoyageBackColor) ? DefaultColor.BackColor : x.VoyageBackColor;

            return $"color: {textColor}; background-color: {backColor};";
        };

        private string GetSelectedRowStyle(InspectionDataForGridView inspectionData, int rowIndex)
        {
            if (_selectedInspectionList.Contains(inspectionData))
            {
                inspectionData.BackColor = ListStyle.Row.Selected;
                inspectionData.ShippingLineBackColor = ListStyle.Row.Selected;
                inspectionData.VoyageBackColor = ListStyle.Row.Selected;
                return ListStyle.Row.Selected;
            }
            else
            {
                var shippingLine = _msmShippingLineList.SingleOrDefault(item => item.ShippingCd == inspectionData.ShippingCd);
                var msmVessel = _msmVesselListForSearch.SingleOrDefault(item => item.VesselCd == inspectionData.VesselCd);
                var mstInspection = _mstInspectionList.SingleOrDefault(item => item.InspectionId == inspectionData.InspectionId);
                var mstPortSchedule = _mstPortscheduleListForSearch.SingleOrDefault(item => item.PortScheduleId == mstInspection.PortScheduleId);
                inspectionData.ShippingLineBackColor = shippingLine?.BackColor;
                inspectionData.BackColor = msmVessel?.BackColor;
                inspectionData.VoyageBackColor = mstInspection?.ImpOrExp == 1 ? mstPortSchedule?.BackColorImp : mstInspection?.ImpOrExp == 2 ? mstPortSchedule?.BackColorExp : DefaultColor.BackColor;
                return "";
            }
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private async Task NavigateDownloadMstInspectionButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await DownloadMstInspectionListAsync();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DownloadMstInspectionListAsync()
        {
            _csvMstInspectionDataList.Clear();
            await CreateMstInspectionDataListForCsvAsync();

            var sortedFilteredData = _inspectionDataForReordering.FilteredItems.ToList();

            string fileName = string.Format("検査コンテナリスト_{0}.csv", DateTime.Now.ToString("yyyyMMddHHmmss"));

            await using var memoryStream = new MemoryStream();
            await using var fileStream = new StreamWriter(memoryStream, Encoding.UTF8);

            var columnHeaders = GetCsvHeaders();
            fileStream.WriteLine(columnHeaders);

            foreach (var row in sortedFilteredData.Select(GetCsvRow))
            {
                fileStream.WriteLine(row);
            }

            await fileStream.FlushAsync();
            memoryStream.Position = 0;

            await FileDownloader.DownloadAsync(memoryStream, fileName);
        }

        private string GetCsvHeaders()
        {
            return string.Join(",", _inspectionDataForReordering.RenderedColumns
                .Where(col => !string.IsNullOrWhiteSpace(col.Title))
                .Select(col => col.Title));
        }

        private string GetCsvRow(InspectionDataForGridView mstInspection)
        {
            var rowValues = _inspectionDataForReordering.RenderedColumns
                 .Skip(1)
                .Select(col =>
                {
                    var fieldName = col.PropertyName;
                    if (string.IsNullOrEmpty(fieldName)) return "";

                    var propertyInfo = typeof(InspectionDataForGridView).GetProperty(fieldName);
                    if (propertyInfo == null) return "";
                  
                    var value = propertyInfo.GetValue(mstInspection)?.ToString() ?? "";
                    if (fieldName.ToLower() == "reportedflg")
                    {
                        if (string.IsNullOrEmpty(value) || value == "0")
                            value = "FALSE";
                        else
                            value = "TRUE";

                    }

                    return EscapeCsvValue(value);
                });

            return string.Join(",", rowValues);
        }
        
        private string EscapeCsvValue(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";

            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            {
                value = value.Replace("\"", "\"\"");
                return $"\"{value}\"";
            }

            return value;
        }

        private async ValueTask CreateMstInspectionDataListForCsvAsync()
        {
            foreach (var mstInspectionDataForGridView in _inspectionList)
            {
                MstInspectionListForCsv mstInspectionData = new();

                mstInspectionData.Status = mstInspectionDataForGridView.Status ?? "";
                mstInspectionData.GateOutForbidFlg = mstInspectionDataForGridView.GateOutForbidFlg.ToString() ?? "";
                mstInspectionData.ShippingCd = mstInspectionDataForGridView.ShippingCd ?? "";
                mstInspectionData.VesselCd = mstInspectionDataForGridView.VesselCd ?? "";
                mstInspectionData.VoyageNo = mstInspectionDataForGridView.VoyageNo ?? "";
                mstInspectionData.OperatorCd = mstInspectionDataForGridView.OperatorCd ?? "";
                mstInspectionData.ContainerNo = mstInspectionDataForGridView.ContainerNo ?? "";
                mstInspectionData.ContainerSize = mstInspectionDataForGridView.ContainerSize ?? "";
                mstInspectionData.ContainerType = mstInspectionDataForGridView.ContainerType ?? "";
                mstInspectionData.InspectionCd = mstInspectionDataForGridView.InspectionCd ?? "";
                mstInspectionData.InspectionNm = mstInspectionDataForGridView.InspectionNm ?? "";
                mstInspectionData.InspectionContentsLabel = mstInspectionDataForGridView.InspectionContentsLabel ?? "";
                mstInspectionData.IsNotReturn = mstInspectionDataForGridView.IsNotReturn.ToString() ?? "";
                mstInspectionData.InspectionDate = mstInspectionDataForGridView.InspectionDate ?? "";
                mstInspectionData.InspectionCompletionDate = mstInspectionDataForGridView.InspectionCompletionDate ?? "";
                mstInspectionData.InspectionStartDt = mstInspectionDataForGridView.InspectionStartDt ?? "";
                mstInspectionData.InspectionEndDt = mstInspectionDataForGridView.InspectionEndDt ?? "";
                mstInspectionData.HsCd = mstInspectionDataForGridView.HsCd ?? "";
                mstInspectionData.BlNo = mstInspectionDataForGridView.BlNo ?? "";
                mstInspectionData.BookingNo = mstInspectionDataForGridView.BookingNo ?? "";
                mstInspectionData.Seal1 = mstInspectionDataForGridView.Seal1 ?? "";
                mstInspectionData.Seal2 = mstInspectionDataForGridView.Seal2 ?? "";
                mstInspectionData.Seal3 = mstInspectionDataForGridView.Seal3 ?? "";
                mstInspectionData.Reseal1 = mstInspectionDataForGridView.Reseal1 ?? "";
                mstInspectionData.Reseal2 = mstInspectionDataForGridView.Reseal2 ?? "";
                mstInspectionData.Reseal3 = mstInspectionDataForGridView.Reseal3 ?? "";
                mstInspectionData.SamplePermitNo = mstInspectionDataForGridView.SamplePermitNo ?? "";
                mstInspectionData.TakeOutStartDate = mstInspectionDataForGridView.TakeOutStartDate ?? "";
                mstInspectionData.TakeOutEndDate = mstInspectionDataForGridView.TakeOutEndDate ?? "";
                mstInspectionData.IsContinuationInspection = mstInspectionDataForGridView.IsContinuationInspection.ToString() ?? "";
                mstInspectionData.ReportedFlg = mstInspectionDataForGridView.ReportedFlg == 1 ? "True" : "False";
                mstInspectionData.NaccsCd = mstInspectionDataForGridView.NaccsCd ?? "";
                mstInspectionData.Remarks = mstInspectionDataForGridView.Remarks ?? "";

                _csvMstInspectionDataList.Add(mstInspectionData);
            }
        }
    }
}
