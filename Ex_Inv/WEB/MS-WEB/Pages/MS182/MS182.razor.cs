using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.Components.TableComponent;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS182
{
    public partial class MS182 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS182;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerCommandService MstContainerCommandService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultCommandService YotWorkResultCommandService { get; set; } = null!;
        [Inject]
        public IWorkManagementTransactionService WorkManagementTransactionService { get; set; } = null!;
        [Inject]
        public ILogger<MS182> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;
        [Parameter]
        public int PortScheduleId { get; set; }

        private User _user = new();
        private List<string> _errorMessageList = new();

        private List<MsmVessel> _vesselList = new();
        private List<MstPortschedule> _portscheduleList = new();
        private List<MsmShippingLine> _shippingLineList = new();
        private IMs182ExcelReader _excelReader = new Ms182ExcelReader();
        private Ms182ExcelContents excelContents = new();
        private MsmVessel? _selectedVessel;
        private string? _selectedImportVoyage;
        private string? _selectedExportVoyage;
        private string? _selectedShippindCd;
        private string? _selectedStatus;
        private string _editedBlNo = "";
        private string _editedBookingNo = "";
        private string _editedContainerNo = "";

        private List<StatusChangeContainer> _statusChangeContainerList = new();
        private HashSet<StatusChangeContainer> _selectedContainerList = new();
        private List<CustomColumn<StatusChangeContainer>> _columns = new();
        private bool _showsChangeInventoryStatusModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsContainerCheckDigitErrorModal = false;
        private bool _showsConfirmationModal = false;
        private List<string> _checkDigitErrorContainerNumbers = new();

        private string _vesselCodeBackColor = DefaultColor.BackColor;
        private string _blNoBackColor = DefaultColor.BackColor;
        private string _bookingNoBackColor = DefaultColor.BackColor;
        private string _containerNoBackColor = DefaultColor.BackColor;
        private string _importBackColor = DefaultColor.BackColor;
        private string _exportVoyageBackColor = DefaultColor.BackColor;


        private string _currentSelectedContainerCountLabel
            => $"選択中：{_selectedContainerList.Count}/{_statusChangeContainerList.Count}";

        private bool _showsLoadingIcon = false;


        #region event
        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await LoadCurrentMasterDataAsync();

                if (PortScheduleId > 0)
                    await SetDisplayDataAsync();

            }
            catch (Exception ex)
            {
                AddToErrorMessageList();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private void SelectVessel_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                if (e.Value is not string vesselCode)
                    return;

                ChangeSelectedVessel(vesselCode);

                _statusChangeContainerList.Clear();
                _selectedImportVoyage = null;
                _selectedExportVoyage = null;
            }
            catch (Exception ex)
            {
                AddToErrorMessageList();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private void SelectImportVoyage_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                if (e.Value is not string importVoyage)
                    return;

                ChangeSelectedImportVoyage(importVoyage);
            }
            catch (Exception ex)
            {
                AddToErrorMessageList();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private void SelectExportVoyage_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                if (e.Value is not string exportVoyage)
                    return;

                ChangeSelectedExportVoyage(exportVoyage);
            }
            catch (Exception ex)
            {
                AddToErrorMessageList();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                ShowLoadingIcon();
                _statusChangeContainerList.Clear();
                ClearSelectedContainerList();
                ValidateSearchSettings();
                await SearchStatusChangeContainersAsync();
            }
            catch (BadSearchForStatusChangeContainerException ex)
            {
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (DataNotFoundException ex)
            {
                _errorMessageList.Add("検索条件と一致するコンテナが見つかりませんでした。");
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                AddToErrorMessageList();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            finally
            {
                HideLoadingIcon();
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask ReadExcel_OnChangeAsync(InputFileChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                ClearSelectedContainerList();
                await ReadExcelAsync(e.File);
            }
            catch (ArgumentException ex)
            {
                _showsContainerCheckDigitErrorModal = true;
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (DataNotFoundException ex)
            {
                _errorMessageList.Add("読み込んだファイルと一致するコンテナが見つかりませんでした。");
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                AddToErrorMessageList();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private void ShowChangeInventoryStatusModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                if (!IsSelectingAnyContainer())
                    throw new InvalidOperationException();

                OpenChangeInventoryStatusModal();
            }
            catch (InvalidOperationException ex)
            {
                _errorMessageList.Add("コンテナを選択してください。");
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                AddToErrorMessageList();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask CommitChangeContainerDamageButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                if (!IsSelectingAnyContainer())
                    throw new InvalidOperationException();

                await SaveContainerDamageAsync();
                await LoadStatusChangeContainersAsync();
                OpenSavedMessageModal();
            }
            catch (InvalidOperationException ex)
            {
                _errorMessageList.Add("コンテナを選択してください。");
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                AddToErrorMessageList();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private void CloseSavedMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                CloseSavedMessageModal();
            }
            catch (Exception ex)
            {
                AddToErrorMessageList();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask ChangeInventoryStatus_OnSave()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                OpenSavedMessageModal();
                await LoadStatusChangeContainersAsync();
            }
            catch (Exception ex)
            {
                AddToErrorMessageList();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private void CloseErrorModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                CloseErrorModal();
            }
            catch (Exception ex)
            {
                AddToErrorMessageList();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }
        #endregion

        private async ValueTask SetUserInfomationAsync()
        {
            var userName = await AuthenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(userName);
        }

        private async ValueTask LoadCurrentMasterDataAsync()
        {
            _portscheduleList = await MstPortscheduleQueryService.FindByEtaDateUsualRangeAsync();
            var vesselCdList = _portscheduleList.CreateVesselCdList();
            _vesselList = await MsmVesselQueryService.FetchByVesselCdListAsync(vesselCdList);
            _vesselList = _vesselList.OrderBy(x => x.VesselCd).ToList();
            _shippingLineList = await MsmShippingLineQueryService.FetchAllAsync();
        }
        private async ValueTask SetDisplayDataAsync()
        {
            var portschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(PortScheduleId);
            if (portschedule is null) return;

            _selectedVessel = _vesselList.Find(v => v.VesselCd == portschedule.VesselCd);
            _selectedImportVoyage = portschedule.ImpVoyageNo;
            _selectedExportVoyage = portschedule.ExpVoyageNo;
        }

        private List<string?> SelectImpVoyageNos(List<MstPortschedule> portschedules)
        {
            return portschedules
                .Where(portschedule => !string.IsNullOrWhiteSpace(portschedule.ImpVoyageNo))
                .Where(portschedule => string.IsNullOrWhiteSpace(_selectedVessel?.VesselCd) || portschedule.VesselCd == _selectedVessel?.VesselCd)
                .Select(portschedule => portschedule.ImpVoyageNo)
                .Distinct()
                .OrderBy(impVoyageNo => impVoyageNo)
                .ToList();
        }

        private List<string?> SelectExpVoyageNos(List<MstPortschedule> portschedules)
        {
            return portschedules
                .Where(portschedule => !string.IsNullOrWhiteSpace(portschedule.ExpVoyageNo))
                .Where(portschedule => string.IsNullOrWhiteSpace(_selectedVessel?.VesselCd) || portschedule.VesselCd == _selectedVessel?.VesselCd)
                .Select(portschedule => portschedule.ExpVoyageNo)
                .Distinct()
                .OrderBy(expVoyageNo => expVoyageNo)
                .ToList();
        }
        private void ChangeSelectedVessel(string vesselCode)
        {
            _selectedVessel = _vesselList.Find(v => v.VesselCd == vesselCode);
        }

        private void ChangeSelectedImportVoyage(string importVoyage)
        {
            _selectedImportVoyage = _portscheduleList.Find(p => p.ImpVoyageNo == importVoyage)?.ImpVoyageNo;
        }

        private void ChangeSelectedExportVoyage(string exportVoyage)
        {
            _selectedExportVoyage = _portscheduleList.Find(p => p.ExpVoyageNo == exportVoyage)?.ExpVoyageNo;
        }

        private async ValueTask SearchStatusChangeContainersAsync()
        {
            if (_selectedVessel is not null)
            {
                var mstContainers = await SearchMstContainersAsync();
                await LoadContainerInfosAsync(mstContainers);
            }
            //BlNoのみで検索
            else if (!string.IsNullOrWhiteSpace(_editedBlNo) && string.IsNullOrWhiteSpace(_editedBookingNo))
            {
                await CreateStatusChangeContainersFromBl(_editedBlNo);
            }
            //BookingNoのみで検索
            else if (!string.IsNullOrWhiteSpace(_editedBookingNo) && string.IsNullOrWhiteSpace(_editedBlNo))
            {
                await CreateStatusChangeContainersFromBooking(_editedBookingNo);
            }
            //ContainerNoのみで検索
            else if (!string.IsNullOrWhiteSpace(_editedContainerNo))
            {
                await CreateStatusChangeContainersFromContainerNo(_editedContainerNo);
            }

            if (_statusChangeContainerList.Count == 0)
                throw new DataNotFoundException();
        }

        private void ValidateSearchSettings()
        {
            ResetInputItemBackColor();

            if (_selectedVessel is null
                && string.IsNullOrWhiteSpace(_editedBlNo)
                && string.IsNullOrWhiteSpace(_editedBookingNo)
                && string.IsNullOrWhiteSpace(_editedContainerNo))
            {
                _errorMessageList.Add("「本船」「B/L No.」「Booking No.」「コンテナNo.」のいずれかを入力してください。");
                _vesselCodeBackColor = DefaultColor.ErrorColor;
                _blNoBackColor = DefaultColor.ErrorColor;
                _bookingNoBackColor = DefaultColor.ErrorColor;
                _containerNoBackColor = DefaultColor.ErrorColor;
                throw new BadSearchForStatusChangeContainerException();
            }

            if (_selectedVessel is not null
                && string.IsNullOrWhiteSpace(_selectedImportVoyage)
                && string.IsNullOrWhiteSpace(_selectedExportVoyage))
            {
                _importBackColor = DefaultColor.ErrorColor;
                _exportVoyageBackColor = DefaultColor.ErrorColor;
                _errorMessageList.Add("「輸入VOY」、もしくは「輸出VOY」を選択してください。");
                throw new BadSearchForStatusChangeContainerException();
            }
        }

        private async ValueTask<List<MstContainer>> SearchMstContainersAsync()
        {
            List<MstPortschedule> portschedules = await SearchMstPortschedulesAsync();
            List<MstContainer> containers = new();

            foreach (var portschedule in portschedules)
                containers = await MstContainerQueryService.FetchByPortscheduleIdAndOperatorCdAsync(portschedule.PortScheduleId, _user.OperatorCode.Value);
            if (string.IsNullOrWhiteSpace(_selectedImportVoyage))
            {
                //輸入VOY指定が無い場合は輸入コンテナを省く
                containers.RemoveAll(x => x.ImpOrExp == 1);
            }
            if (string.IsNullOrWhiteSpace(_selectedExportVoyage))
            {
                //輸出VOY指定が無い場合は輸出コンテナを省く
                containers.RemoveAll(x => x.ImpOrExp == 2);
            }

            return containers;
        }

        private async ValueTask<List<MstPortschedule>> SearchMstPortschedulesAsync()
        {
            List<MstPortschedule> portschedules = await MstPortscheduleQueryService.FetchImpAndExpVoyageNoAsync(_selectedVessel.VesselCd);

            // 輸入VOY and 輸出VOY選択パターン
            if (!string.IsNullOrWhiteSpace(_selectedImportVoyage) && !string.IsNullOrWhiteSpace(_selectedExportVoyage))
            {
                portschedules = portschedules
                    .Where(portschedule => portschedule.ImpVoyageNo == _selectedImportVoyage
                    && portschedule.ExpVoyageNo == _selectedExportVoyage)
                    .ToList();

                if (!portschedules.Any()) throw new DataNotFoundException();
                return portschedules;
            }

            // 輸入VOY or 輸出VOY選択パターン
            if (!string.IsNullOrWhiteSpace(_selectedImportVoyage))
                portschedules = portschedules
               .Where(portschedule => portschedule.ImpVoyageNo == _selectedImportVoyage)
               .ToList();

            if (!string.IsNullOrWhiteSpace(_selectedExportVoyage))
                portschedules = portschedules
               .Where(portschedule => portschedule.ExpVoyageNo == _selectedExportVoyage)
               .ToList();

            if (!portschedules.Any()) throw new DataNotFoundException();
            return portschedules;
        }

        private async ValueTask LoadContainerInfosAsync(IEnumerable<MstContainer> mstContainers)
        {
            _statusChangeContainerList.Clear();

            //高速化用
            List<MstPortschedule> bufPss = new();
            List<MstBooking> bufBookings = new();

            foreach (MstContainer mstContainer in mstContainers.OrderBy(c => c.ImpOrExp).ThenBy(c => c.ContainerNo))
            {
                var portschedule = await GetPortscheduleAsync(bufPss, mstContainer);
                var bl = mstContainer.Bls.FirstOrDefault();
                var booking = await GetBookingAsync(bufBookings, mstContainer);
                var yotWorkResult = await GetYotWorkResultAsync(mstContainer);

                _statusChangeContainerList.Add(new StatusChangeContainer(mstContainer, portschedule, bl, booking, yotWorkResult));
            }

            _statusChangeContainerList = SearchByOptionItem(_statusChangeContainerList);
            _statusChangeContainerList = MakeStatusChangeContainersNoOrder(_statusChangeContainerList);
        }

        private async ValueTask<YotWorkResult> GetYotWorkResultAsync(MstContainer mstContainer)
        {
            return await YotWorkResultQueryService.FetchByContainerInfoIdOrderByOrderIdAsync(mstContainer.ContainerInfoId);
        }

        private async ValueTask<MstPortschedule> GetPortscheduleAsync(List<MstPortschedule> bufs, MstContainer mstContainer)
        {
            MstPortschedule ret = null;
            if (mstContainer.PortScheduleId is int portscheduleId)
            {
                ret = bufs.Find(x => x.PortScheduleId == portscheduleId);
                if (ret == null)
                {
                    ret = _portscheduleList.FindByPortScheduleId(portscheduleId);
                    if (ret != null) bufs.Add(ret);
                }
            }
            return ret;
        }

        private async ValueTask<MstBooking> GetBookingAsync(List<MstBooking> bufs, MstContainer mstContainer)
        {
            MstBooking ret = null;
            if (mstContainer.BookingId is int bookingId)
            {
                ret = bufs.Find(x => x.BookingId == bookingId);
                if (ret == null)
                {
                    ret = await MstBookingQueryService.FetchByBookingIdAsync(bookingId);
                    if (ret != null) bufs.Add(ret);
                }
            }
            return ret;

        }
        private async ValueTask CreateStatusChangeContainersFromBl(string blNo)
        {
            _statusChangeContainerList.Clear();

            var bl = await MstBlQueryService.FetchByBlNoAndOperatorCdAsync(blNo, _user.OperatorCode.Value);
            if (bl is null) throw new DataNotFoundException();

            var portschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync((int)bl.PortScheduleId, _user.OperatorCode.Value);
            if (portschedule is null) throw new DataNotFoundException();

            foreach (var container in bl.Containers)
            {
                MstBooking booking = new();

                if (container.BookingId is not null)
                    booking = await MstBookingQueryService.FetchByBookingIdAsync((int)container.BookingId);

                _statusChangeContainerList.Add(new StatusChangeContainer(container, portschedule, bl, booking));
            }

            _statusChangeContainerList = SearchByOptionItem(_statusChangeContainerList);
            _statusChangeContainerList = MakeStatusChangeContainersNoOrder(_statusChangeContainerList);
        }

        private async ValueTask CreateStatusChangeContainersFromBooking(string bookingNo)
        {
            _statusChangeContainerList.Clear();

            var booking = await MstBookingQueryService.FetchByBookingNoAndOperatorCdAsync(_editedBookingNo, _user.OperatorCode.Value);
            if (booking is null) throw new DataNotFoundException();

            var portschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync((int)booking.PortScheduleId, _user.OperatorCode.Value);
            if (portschedule is null) throw new DataNotFoundException();

            var Containers = await MstContainerQueryService.FetchByBookingIdAndOperatorCdAsync(booking.BookingId, _user.OperatorCode.Value);

            var yotworkResult = await YotWorkResultQueryService.FetchByContainerInfoIdOrderByWorkEndDateAsync(Containers.Select(m => m.ContainerNo).FirstOrDefault());
            if (yotworkResult is null) throw new DataNotFoundException();

            foreach (var container in Containers)
            {
                var bl = container.Bls.FirstOrDefault();
                _statusChangeContainerList.Add(new StatusChangeContainer(container, portschedule, bl, booking, yotworkResult));
            }

            _statusChangeContainerList = SearchByOptionItem(_statusChangeContainerList);
            _statusChangeContainerList = MakeStatusChangeContainersNoOrder(_statusChangeContainerList);
        }

        private async ValueTask CreateStatusChangeContainersFromContainerNo(string containerNo)
        {
            _statusChangeContainerList.Clear();
            YotWorkResult yotWorkResult = new();

            var container = await MstContainerQueryService.FetchContainerByContainerNoAndOperatorCdAsync(containerNo, _user.OperatorCode.Value);
            if (container is null) throw new DataNotFoundException();

            var portschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync((int)(container.PortScheduleId ?? 0), _user.OperatorCode.Value);
            if (portschedule is null) throw new DataNotFoundException();

            MstBl bl = new();
            if (container.Bls.Any())
                bl = container.Bls.First();

            MstBooking booking = new();
            if (container.BookingId is not null)
                booking = await MstBookingQueryService.FetchByBookingIdAsync((int)container.BookingId);

            if (container.InventoryStatus == "IMRV" || container.InventoryStatus == "VPRV" || container.InventoryStatus == "EXRV" || container.InventoryStatus == "EEVP")
            {
                _statusChangeContainerList.Add(new StatusChangeContainer(container, portschedule, bl, booking, yotWorkResult));
            }
            else
            {
                yotWorkResult = await YotWorkResultQueryService.FetchByContainerInfoIdOrderByWorkEndDateAsync(container.ContainerNo);
                container.InventoryStatus = yotWorkResult?.InventoryStatusTo;
                _statusChangeContainerList.Add(new StatusChangeContainer(container, portschedule, bl, booking, yotWorkResult));
            }

            _statusChangeContainerList = SearchByOptionItem(_statusChangeContainerList);
            _statusChangeContainerList = MakeStatusChangeContainersNoOrder(_statusChangeContainerList);
        }

        private List<StatusChangeContainer> SearchByOptionItem(List<StatusChangeContainer> containers)
        {
            if (!string.IsNullOrWhiteSpace(_selectedShippindCd))
                containers = containers.Where(c => c.MstContainer.ShippingCd == _selectedShippindCd).ToList();

            if (!string.IsNullOrWhiteSpace(_selectedStatus))
            {
                if (_selectedStatus == "1")
                { //管理内
                    containers = containers.Where(c => c.MstContainer.InventoryStatus != null && InventoryStatus.IsManage(c.MstContainer.InventoryStatus)).ToList();
                }
                else if (_selectedStatus == "2")
                { //管理外
                    containers = containers.Where(c => c.MstContainer.InventoryStatus != null && InventoryStatus.IsOutOfManage(c.MstContainer.InventoryStatus)).ToList();
                }
            }

            if (!string.IsNullOrWhiteSpace(_editedContainerNo))
                containers = containers.Where(c => c.MstContainer.ContainerNo == _editedContainerNo).ToList();

            if (!string.IsNullOrWhiteSpace(_editedBlNo))
                containers = containers.Where(c => c.MstBl?.BlNo == _editedBlNo).ToList();

            if (!string.IsNullOrWhiteSpace(_editedBookingNo))
                containers = containers.Where(c => c.MstBooking?.BookingNo == _editedBookingNo).ToList();

            if (!containers.Any())
                throw new DataNotFoundException();

            return containers;
        }

        private async ValueTask ReadExcelAsync(IBrowserFile file)
        {
            excelContents = new();
            excelContents = await _excelReader.ReadAll(file);
            ValidateCheckDigit();
            var mstContainers = await FetchMstContainersAsync(excelContents.Containers);
            await LoadContainerInfosAsync(mstContainers);
        }

        private async Task<List<MstContainer>> FetchMstContainersAsync(Container[] containers)
        {
            var containerNumbers = containers
                .Select(container => container.Number)
                .Distinct()
                .ToList();

            var mstContainers = await MstContainerQueryService.FetchByContainerNumbersAsync(containerNumbers);
            mstContainers = mstContainers.RemoveDuplicateContainer();

            foreach (var container in mstContainers)
            {
                if (containerNumbers.SingleOrDefault(number => number == container.ContainerNo) is null)
                {
                    throw new Exception();
                }
            }

            if (!mstContainers.Any()) throw new DataNotFoundException();
            return mstContainers.OrderBy(c => c.ImpOrExp).ThenBy(c => c.ContainerNo).ToList();
        }

        private void OpenChangeInventoryStatusModal()
        {
            _showsChangeInventoryStatusModal = true;
        }

        private async ValueTask SaveContainerDamageAsync()
        {
            await MstContainerCommandService.SaveRankCdAsync(_statusChangeContainerList, _user);
        }

        private async ValueTask LoadStatusChangeContainersAsync()
        {
            ClearSelectedContainerList();
            var containerInfoIds = _statusChangeContainerList.Select(c => c.MstContainer.ContainerInfoId.ToString());
            var mstContainers = await MstContainerQueryService.FetchByContainerInfoIdListAndOperatorCdAsync(containerInfoIds, _user.OperatorCode.Value);
            await LoadContainerInfosAsync(mstContainers);
        }

        private void AddToErrorMessageList()
        {
            _errorMessageList.Add("予期せぬ障害が発生しました。");
        }

        private void CloseErrorModal()
        {
            _errorMessageList.Clear();
        }

        private string VesselCodeStyle(MsmVessel? vessel)
        {
            if (vessel is null)
                return $"background-color: {_vesselCodeBackColor};";

            var textColor = $"color: {vessel.TextColor.OrDefaultTextColor()};";
            var backColor = $"background-color: {vessel.BackColor.OrDefaultBackColor()};";
            return string.Join(string.Empty, textColor, backColor);
        }

        private bool IsSelectingAnyContainer()
        {
            return _selectedContainerList.Any();
        }
        private bool IsSelectingOneContainer()
        {
            return _selectedContainerList.Count == 1;
        }

        private bool ShowsErrorModal()
        {
            return _errorMessageList.Any();
        }

        private void OpenSavedMessageModal()
        {
            _showsSavedMessageModal = true;
        }

        private void CloseSavedMessageModal()
        {
            _showsSavedMessageModal = false;
        }

        private void ClearSelectedContainerList()
        {
            _selectedContainerList.Clear();
        }

        private void ValidateCheckDigit()
        {
            _checkDigitErrorContainerNumbers = new();

            foreach (var container in excelContents.Containers)
            {
                try
                {
                    if (!container.Number.MatchesCheckDigitFormat())
                        _checkDigitErrorContainerNumbers.Add(container.Number);
                }
                catch (ArgumentException ex)
                {
                    _checkDigitErrorContainerNumbers.Add(container.Number);
                }
            }

            if (_checkDigitErrorContainerNumbers.Any())
                throw new ArgumentException();
        }

        private async ValueTask ContinueExcelLoadingAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                var mstContainers = await FetchMstContainersAsync(excelContents.Containers);
                await LoadContainerInfosAsync(mstContainers);
            }
            catch (DataNotFoundException ex)
            {
                _errorMessageList.Add("読み込んだファイルと一致するコンテナが見つかりませんでした。");
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                AddToErrorMessageList();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private void ShowConfirmationDeleteLatestWorkResultModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                if (!IsSelectingOneContainer())
                    throw new InvalidOperationException();

                OpenConfirmationDeleteLatestWorkResultModal();
            }
            catch (InvalidOperationException ex)
            {
                _errorMessageList.Add("コンテナを一件選択してください。");
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                AddToErrorMessageList();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private void OpenConfirmationDeleteLatestWorkResultModal()
        {
            _showsConfirmationModal = true;
        }
        private void CloseConfirmationDeleteLatestWorkResultModal()
        {
            _showsConfirmationModal = false;
        }
        private void CloseConfirmationModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                CloseConfirmationDeleteLatestWorkResultModal();
            }
            catch (Exception ex)
            {
                AddToErrorMessageList();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                await DeleteLatestWorkResultAsync();
                await LoadStatusChangeContainersAsync();

                OpenSavedMessageModal();
                CloseConfirmationDeleteLatestWorkResultModal();
            }
            catch (InvalidOperationException ex)
            {
                _errorMessageList.Add(ex.Message);
                CloseConfirmationDeleteLatestWorkResultModal();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                AddToErrorMessageList();
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask DeleteLatestWorkResultAsync()
        {

            var workResultList = await YotWorkResultQueryService.FetchListByContainerInfoIdAsync(_selectedContainerList.First().MstContainer.ContainerInfoId);

            if (workResultList.Count <= 1)
                throw new InvalidOperationException("作業実績が一件以下のコンテナは実績削除できません。");

            workResultList = workResultList.OrderByDescending(x => x.WorkEndDt).ToList();
            WorkManagementTransactionService.RemoveWorkAsync(_user.Name, workResultList.First().WorkScheduleId.Value);
            YotWorkResultCommandService.DeleteAsync(workResultList.First());
            workResultList.RemoveAt(0);

            if (!InventoryStatus.TryParse(workResultList.First().InventoryStatusTo, out var inventoryStatus))
                throw new InvalidOperationException("インベントリステータスが不正です。");

            await MstContainerCommandService.SaveInventoryStatusAsync(_selectedContainerList, inventoryStatus, _user);
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private List<StatusChangeContainer> MakeStatusChangeContainersNoOrder(List<StatusChangeContainer> statusChangeContainers)
        {
            return statusChangeContainers
             .OrderBy(s => s.MstContainer.ImpOrExp)
             .ThenBy(s => s.MstContainer.ContainerNo)
             .ToList();
        }

        private string SelectedInventoryStatus() => _selectedContainerList.FirstOrDefault()?.MstContainer.InventoryStatus;

        private void ResetInputItemBackColor()
        {
            _vesselCodeBackColor = DefaultColor.BackColor;
            _blNoBackColor = DefaultColor.BackColor;
            _bookingNoBackColor = DefaultColor.BackColor;
            _containerNoBackColor = DefaultColor.BackColor;
            _importBackColor = DefaultColor.BackColor;
            _exportVoyageBackColor = DefaultColor.BackColor;
        }
    }
}
