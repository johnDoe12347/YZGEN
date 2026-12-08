using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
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
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkScheduleQueryService YotWorkScheduleQueryService { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS042> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private List<MstPortschedule> _mstPortscheduleList = new();
        private List<MsmVessel> _msmVesselList = new();
        private List<VoyageDdl> _voyageDdlList = new();
        private List<MstContainer> _mstContainerList = new();
        private List<MsmCommon> _inspectionTypeList = new();
        private List<InspectionDataForGridView> _inspectionList = new();
        private List<MstInspection> _mstInspectionList = new();
        private List<MsmCommon> _msmCommonList = new();
        private List<MsmShippingLine> _msmShippingLineList = new();
        private List<MsmVessel> _msmVesselListForSearch = new();
        private List<MstPortschedule> _mstPortscheduleListForSearch = new();
        private List<MstBl> _mstBlList = new();
        private List<MstBooking> _mstBookingList = new();
        private List<InspectionDataForCsv> _inspectionDataForCsvList = new();
        private List<MstContainer> _containerDropdownList = new();
        private HashSet<InspectionDataForGridView> _selectedInspectionList = new();
        private List<string> _errorMessageList = new();
        private InspectionIdList _inspectionIdList = new();
        private InspectionDataForSearch _editedInspectionData = new();
        private MsmVessel? _selectedVessel = new();
        private User _user = new();
        private string _userName = "";
        private string _operatorCd;
        private bool _showsConfirmationModal = false;
        private bool _isSearchProcess = false;
        private bool _showInspectionRegisterModel = false;
        private bool _showInspectionEditModel = false;
        private bool _ShowsContainerInfoUpdateModal = false;
        private bool _ShowsContainerHistoryUpdateModal = false;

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
                _mstPortscheduleList = await MstPortScheduleQueryService.FetchByOperatorCdAsync(_operatorCd);
                var vesselCdList = _mstPortscheduleList.CreateVesselCdList();
                _msmVesselList = await MsmVesselQueryService.FetchByVesselCdListAsync(vesselCdList);
                _mstContainerList = await MstContainerQueryService.FetchAllAsync();
                _containerDropdownList = _mstContainerList.CreateContainerInfoList();
                _inspectionTypeList = await MsmCommonQueryService.FetchInspectionTypesAsync();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentMasterDataAsync));
        }

        private string CreateVoyageBackColorAndTextColorForHtmlStyle(string voyageNo)
        {
            var selectedVoyage = _voyageDdlList
                .FirstOrDefault(voyageDdl => voyageDdl.VoyageNo == voyageNo);

            var textColor = string.IsNullOrWhiteSpace(selectedVoyage?.TextColor) ? DefaultColor.TextColor : selectedVoyage.TextColor;
            var backColor = string.IsNullOrWhiteSpace(selectedVoyage?.BackColor) ? DefaultColor.BackColor : selectedVoyage.BackColor;
            return $"color: {textColor}; background-color: {backColor};";
        }

        private async Task SelectBoxVesselCd_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectBoxVesselCd_OnChangeAsync));
            try
            {
                if (e == null) return;

                _editedInspectionData.VesselCd = e.Value.ToString();

                var portScheduleVoyageList = await MstPortScheduleQueryService.FetchByVesselCdAndOperatorCdAsync(_editedInspectionData.VesselCd, _operatorCd);

                _voyageDdlList = portScheduleVoyageList.FindVoyageDdl();
                _selectedVessel = _msmVesselList.FindByVesselCd(_editedInspectionData.VesselCd);

                ClearInspectionList();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectBoxVesselCd_OnChangeAsync));
        }

        private async Task SelectBoxVoyage_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectBoxVoyage_OnChangeAsync));
            try
            {
                if (e == null) return;

                _editedInspectionData.VoyageNo = e.Value.ToString();

                ClearInspectionList();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectBoxVoyage_OnChangeAsync));
        }

        private async Task SelectBoxContainerNo_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectBoxContainerNo_OnChangeAsync));
            try
            {
                if (e == null) return;

                string[] inspectionIdList = e.Value.ToString().Split(',');

                if (inspectionIdList.Length > 0)
                {
                    _inspectionIdList.ContainerNo = inspectionIdList[0];
                    _inspectionIdList.ContainerSize = inspectionIdList[1];
                    _inspectionIdList.ContainerType = inspectionIdList[2];
                }
                _editedInspectionData.ContainerInfoIdList = _mstContainerList.FindByContainerNoContainerSizeAndContainerType(_inspectionIdList);

                ClearInspectionList();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectBoxContainerNo_OnChangeAsync));
        }

        private async Task SelectBoxInspectionCd_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SelectBoxInspectionCd_OnChangeAsync));
            try
            {
                if (e == null) return;

                _editedInspectionData.InspectionCd = e.Value.ToString();

                ClearInspectionList();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SelectBoxInspectionCd_OnChangeAsync));
        }

        private bool IsSelectingContainerNo()
        {
            return _editedInspectionData.ContainerInfoIdList?.Any() ?? false;
        }

        private void ClearInspectionList()
        {
            _inspectionList.Clear();
            _selectedInspectionList.Clear();
        }

        private async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SearchButton_OnClickAsync));
            try
            {
                if (_isSearchProcess) return;

                _isSearchProcess = true;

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
            Logger.WriteMethodFinished(_userName, nameof(SearchButton_OnClickAsync));
        }

        private async ValueTask LoadInspectionDataAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadInspectionDataAsync));
            try
            {
                var containerInfoIdList = _mstContainerList.CreateContainerInfoIdList();

                _mstInspectionList = await MstInspectionQueryService.FetchByOperatorCdAndInspectionDataAsync(_operatorCd, _editedInspectionData, containerInfoIdList);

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

                _mstBlList.Clear();
                foreach (var container in _mstContainerList)
                {
                    foreach (var bl in container.Bls)
                    {
                        if (_mstBlList.Any(x => x.BlId == bl.BlId))
                            continue;

                        _mstBlList.Add(bl);
                    }
                }

                var bookingIdList = _mstContainerList.CreateBookingIdList();
                _mstBookingList = await MstBookingQueryService.FetchByBookingIdListAsync(bookingIdList);
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadInspectionDataAsync));
        }

        private void CreateDisplayData()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateDisplayData));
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

                    if (mstContainer != null)
                    {
                        mstBl = mstContainer.Bls.FirstOrDefault();

                        if (mstBl != null)
                            msmShippingLineForBl = _msmShippingLineList.FindByShippingCd(mstBl.ShippingCd);

                        mstBooking = _mstBookingList.FindByBookingId(mstContainer.BookingId ?? 0);

                        if (mstBooking != null)
                            msmShippingLineForBooking = _msmShippingLineList.FindByShippingCd(mstBooking.ShippingCd);
                    }

                    var inspectionData = new InspectionDataForGridView(mstInspection, msmShippingLine, msmVessel, mstContainer, mstPortschedule, msmCommon, mstBl, mstBooking, msmShippingLineForBl, msmShippingLineForBooking);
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
            Logger.WriteMethodFinished(_userName, nameof(CreateDisplayData));
        }

        private async Task DeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DeleteButton_OnClickAsync));
            try
            {
                if (!IsSelectingInspections())
                {
                    _errorMessageList.Add("行が選択、または特定されていません。");
                    return;
                }

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(DeleteButton_OnClickAsync));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                var inspectionListToDelete = _selectedInspectionList
                    .Select(selectedInspection => selectedInspection.ConverToMstInspection())
                    .ToList();

                _errorMessageList.Clear();

                var mstInspectionListToDelete = await MstInspectionQueryService.FetchByInspectionListAsync(_operatorCd, inspectionListToDelete);

                if (inspectionListToDelete.Count != mstInspectionListToDelete.Count)
                {
                    _errorMessageList.Add("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
                    return;
                }

                foreach (var inspection in mstInspectionListToDelete)
                {
                    if (inspection.InspectionCompletionFlg == 1)
                    {
                        _errorMessageList.Add("検査完了のため、削除できません。");
                        return;
                    }

                    if (inspection.ContainerInfoId != null && await YotWorkScheduleQueryService.IsUsingSameContainerAsync(inspection.ContainerInfoId ?? 0))
                    {
                        _errorMessageList.Add("作業予定が存在するため、削除できません。");
                        return;
                    }
                }

                await MstInspectionCommandService.DeleteAsync(inspectionListToDelete);

                _selectedInspectionList.Clear();

                _showsConfirmationModal = false;

                await LoadInspectionDataAsync();

                CreateDisplayData();
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        private async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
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
            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async Task NavigateInspectionRegisterScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateInspectionRegisterScreen_OnClickAsync));
            try
            {
                _showInspectionRegisterModel = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NavigateInspectionRegisterScreen_OnClickAsync));
        }

        private async Task NavigateInspectionUpdateScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateInspectionUpdateScreen_OnClickAsync));
            try
            {
                await ValidateAsync();

                if (_errorMessageList.Any())
                    return;

                _showInspectionEditModel = true;
            }
            catch (Exception ex)
            {
                _errorMessageList.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NavigateInspectionUpdateScreen_OnClickAsync));
        }

        private async Task NavigateContainerInfoAttrRegisterScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateContainerInfoAttrRegisterScreen_OnClickAsync));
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
            Logger.WriteMethodFinished(_userName, nameof(NavigateContainerInfoAttrRegisterScreen_OnClickAsync));
        }

        private async Task NavigateContainerInfoHistoryScreen_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateContainerInfoHistoryScreen_OnClickAsync));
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
            Logger.WriteMethodFinished(_userName, nameof(NavigateContainerInfoHistoryScreen_OnClickAsync));
        }

        private async ValueTask ValidateAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateAsync));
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
            Logger.WriteMethodFinished(_userName, nameof(ValidateAsync));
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
            Logger.WriteMethodStarted(_userName, nameof(ExportCsv_OnClickAsync));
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
            Logger.WriteMethodFinished(_userName, nameof(ExportCsv_OnClickAsync));
        }

        private void CreateCsvData()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateCsvData));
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
            Logger.WriteMethodFinished(_userName, nameof(CreateCsvData));
        }

        private void CreateHeaderForCsv()
        {
            Logger.WriteMethodStarted(_userName, nameof(CreateHeaderForCsv));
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
            Logger.WriteMethodFinished(_userName, nameof(CreateHeaderForCsv));
        }

        private async Task DownloadCsvFileAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DownloadCsvFileAsync));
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
            Logger.WriteMethodFinished(_userName, nameof(DownloadCsvFileAsync));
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
            return _selectedInspectionList.Contains(inspectionData) ? ListStyle.Row.Selected : "";
        }
    }
}
