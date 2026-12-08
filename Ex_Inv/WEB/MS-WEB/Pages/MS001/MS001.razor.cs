using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using MS_WEB.Data;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;
using MudBlazor;
using System.Text;

namespace MS_WEB.Pages.MS001
{
    public partial class MS001 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS001;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstBlCommandService MstBlCommandService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS001> Logger { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;

        [Parameter]
        public int PortScheduleId { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private IMs001ExcelReader _excelReader = new Ms001ExcelReader();

        private List<MstPortschedule> _mstPortSchedules = new();
        private List<MstContainer> _importMstContainers = new();
        private List<BlDataForGridView> _blDataList = new();
        private List<MsmVessel> _msmVessels = new();
        private List<MstBl> _bls = new();
        private List<ContainerDataForGridView> _containerDataList = new();
        private List<BlDataForGridView> _blDataForPopUpList = new();
        private List<BlDataForGridView> _selectBlDataForPopUpList = new();
        private List<FreeTimeBl> _freeTimeBlDataList = new();
        private List<BlListForCsv> _csvDataList = new();
        private HashSet<BlDataForGridView> _selectedBlList = new();
        private HashSet<ContainerDataForGridView> _selectedContainerList = new();
        private List<string> _errorMessages = new();

        private MstPortschedule _portSchedule = new();
        private MsmOperator _msmOperator = new();
        private MsmVessel? _selectedVessel = new();
        private ContainerTotalNumbers? _containerTotalNumber = new();
        private User _user = new();
        private BlListForCsv _csvHeader = new();

        private string _userName = "";
        private string _blNoBackColor = "";
        private string _vesselCdBackColor = "";
        private string _operatorCd;
        private string _blNo;
        private bool _showsDeleteConfirmationMessageModal = false;
        private bool _showsConfirmationSaveMessageModal = false;
        private bool _showsBlRegistrationModal = false;
        private bool _showsBlEditModal = false;
        private bool _showsImportPermissionModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _showsFreetimeSettingsModal = false;
        private bool _showsContainerInfoAttrModal = false;
        private bool _showsContainerInfoHistModal = false;
        private bool _isSearchProcess = false;
        private bool _showsBlFreeTimeListModel = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsDischargingListRegistrationModal = false;
        private bool _showsLoadingIcon = false;
        private bool _showsEmptyVanBlSplitModal = false;

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
        }

        private async Task BlInfoRegistScreenButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(BlInfoRegistScreenButton_OnClick));

            try
            {
                if (!ValidateSelectedPortSchedule())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _showsBlRegistrationModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(BlInfoRegistScreenButton_OnClick));
        }

        private async Task BlInfoUpdateScreenButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(BlInfoUpdateScreenButton_OnClick));

            try
            {
                if (!ValidateSelectedSingleBl())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _showsBlEditModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(BlInfoUpdateScreenButton_OnClick));
        }

        private async Task ImportPermitSettingsScreenButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(ImportPermitSettingsScreenButton_OnClick));

            try
            {
                if (!ValidateSelectedSingleBl())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _showsImportPermissionModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ImportPermitSettingsScreenButton_OnClick));
        }

        private async Task NavigateContainerInfoAttrRegistScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateContainerInfoAttrRegistScreenButton_OnClickAsync));

            try
            {
                if (!ValidateSelectedSingleContainer())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _showsContainerInfoAttrModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(NavigateContainerInfoAttrRegistScreenButton_OnClickAsync));
        }

        private async Task NavigateContainerInfoHistScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateContainerInfoHistScreenButton_OnClickAsync));

            try
            {
                if (!ValidateSelectedSingleContainer())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _showsContainerInfoHistModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(NavigateContainerInfoHistScreenButton_OnClickAsync));
        }

        private async Task NavigateFreetimeSettingsScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateFreetimeSettingsScreenButton_OnClickAsync));

            try
            {
                if (!ValidateSelectedSingleBl())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _showsFreetimeSettingsModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(NavigateFreetimeSettingsScreenButton_OnClickAsync));
        }

        private async Task FreeTimeListScreenButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(FreeTimeListScreenButton_OnClick));

            try
            {
                if (!IsExistingBl())
                {
                    _errorMessages.Add(ErrorMessage._blSelectionRequired);
                    OpenErrorMessageModal();
                    return;
                }

                _freeTimeBlDataList.Clear();
                _showsBlFreeTimeListModel = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(FreeTimeListScreenButton_OnClick));
        }

        private async Task NavigateDownloadBlListButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateDownloadBlListButton_OnClickAsync));

            try
            {
                if (!ValidateSelectedPortSchedule())
                {
                    OpenErrorMessageModal();
                    return;
                }

                await DownloadBlListAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(NavigateDownloadBlListButton_OnClickAsync));
        }

        private async Task NavigateDischargingListRegistScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateDischargingListRegistScreenButton_OnClickAsync));

            try
            {
                if (!ValidateSelectedPortSchedule())
                {
                    OpenErrorMessageModal();
                    return;
                }
                _showsDischargingListRegistrationModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(NavigateDischargingListRegistScreenButton_OnClickAsync));
        }

        private async Task NavigateEmptyVanBlSplitScreenButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(NavigateEmptyVanBlSplitScreenButton_OnClickAsync));

            try
            {
                if (!ValidateSelectedSingleBlForBlSplit())
                {
                    _showsErrorMessageModal = true;
                    return;
                }
                _showsEmptyVanBlSplitModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(NavigateEmptyVanBlSplitScreenButton_OnClickAsync));
        }

        private async Task VesselSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VesselSelectBox_OnChangeAsync));

            try
            {
                if (e == null) return;

                _blNo = "";

                var str = e.Value.ToString();
                PortScheduleId = int.Parse(str);

                ClearDataForDisplay();
                await CreateDisplayDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(VesselSelectBox_OnChangeAsync));
        }

        private async Task SearchButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SearchButton_OnClickAsync));

            try
            {
                if (_isSearchProcess) return;
                _isSearchProcess = true;
                ShowLoadingIcon();

                ClearDataForDisplay();

                _blNoBackColor = DefaultColor.BackColor;
                _vesselCdBackColor = DefaultColor.BackColor;

                if (!string.IsNullOrWhiteSpace(_blNo))
                    await LoadDataByBlNoAsync();
                else
                    await CreateContainerTotalNumberAsync();

                if (_errorMessages.Any())
                {
                    OpenErrorMessageModal();
                    return;
                }

                if (PortScheduleId == 0)
                {
                    _vesselCdBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add("[本船]を選択、もしくは[B/L No.]を入力してください。");
                    OpenErrorMessageModal();
                    return;
                }

                await LoadTableDataAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchProcess = false;
            }

            Logger.WriteMethodFinished(_userName, nameof(SearchButton_OnClickAsync));
        }

        private async Task BlListLine_OnChangedAsync(DataGridRowClickEventArgs<BlDataForGridView> bl)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (_selectedBlList.Any(b => b.BlId == bl.Item.BlId))
                    _selectedBlList.Clear();
                else
                {
                    _selectedBlList.Clear();
                    _selectedBlList.Add(bl.Item);
                }

                _selectedContainerList.Clear();
                await CreateContainerListAsync();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task ContainerListLine_OnChangedAsync(DataGridRowClickEventArgs<ContainerDataForGridView> container)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _selectedContainerList.Clear();
                _selectedContainerList.Add(container.Item);
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task DeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(DeleteButton_OnClickAsync));

            try
            {
                if (!IsSelectingBl())
                {
                    _errorMessages.Add(ErrorMessage._blSelectionRequired);
                    OpenErrorMessageModal();
                    return;
                }

                //コンテナが存在する場合はBl削除不可
                foreach (var bl in _selectedBlList)
                {
                    if (bl.ContainerTotal > 0)
                    {
                        _errorMessages.Add("コンテナ情報が存在するため、削除できません。");
                        OpenErrorMessageModal();
                        return;
                    }
                }

                OpenDeleteConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(DeleteButton_OnClickAsync));
        }

        private async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));

            try
            {
                await DeleteBlAsync();
                CloseDeleteConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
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
                    _showsConfirmationSaveMessageModal = false;
                    _showsErrorMessageModal = false;
                });
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private void CloseDeleteConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                CloseDeleteConfirmationModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                CloseErrorMessageModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async ValueTask CreateDisplayDataAsync()
        {
            _msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_operatorCd);
            _mstPortSchedules = await CreatePortSchedulesAsync();
            _msmVessels = await MsmVesselQueryService.FetchAllAsync();

            if (PortScheduleId > 0)
            {
                _portSchedule = await MstPortScheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
                await CreateContainerTotalNumberAsync();
            }
        }

        private async ValueTask<List<MstPortschedule>> CreatePortSchedulesAsync()
        {
            var portSchedules = await MstPortScheduleQueryService.FetchImportPortscheduleAsync(_operatorCd);
            portSchedules = portSchedules.FindByEtaFrontRear3MonthsBetween();

            portSchedules = portSchedules
                .OrderBy(p => p.VesselCd)
                .ThenBy(b => b.ImpVoyageNo)
                .ToList();

            return portSchedules;
        }

        private async ValueTask CreateContainerTotalNumberAsync()
        {
            if (!string.IsNullOrWhiteSpace(_blNo))
            {
                var blId = await MstBlQueryService.FetchBlIdByBlNoAndOperatorCdAsync(_blNo, _operatorCd);
                _importMstContainers = await MstContainerQueryService.FetchByPortscheduleIdAndBlIdAndOperatorCdAsync(PortScheduleId, _operatorCd, blId);
            }
            else
            {
                _importMstContainers = await MstContainerQueryService.FetchByPortscheduleIdAndBlIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
            }

            _containerTotalNumber.Full20 = _importMstContainers.TotalFull20SizeContainer();
            _containerTotalNumber.Empty20 = _importMstContainers.TotalEmpty20SizeContainer();
            _containerTotalNumber.Full40 = _importMstContainers.TotalFull40SizeContainer();
            _containerTotalNumber.Empty40 = _importMstContainers.TotalEmpty40SizeContainer();
            _containerTotalNumber.FullTTL = _importMstContainers.TotalFullContainer();
            _containerTotalNumber.EmptyTTL = _importMstContainers.TotalEmptyContainer();
            _containerTotalNumber.GTTL = _importMstContainers.Count();
            _containerTotalNumber.TSTTL = _importMstContainers.TotalTranshipContainer();
        }

        private async Task CreateBlListAsync()
        {
            _blDataList.Clear();
            foreach (var mstBl in _bls.OrderBy(x => x.ShippingCd).ThenBy(x => x.BlNo))
            {
                var blShippingLine = await MsmShippingLineQueryService.FetchByShippingCdAsync(mstBl.ShippingCd);
                var blContainers = mstBl.Containers;
                var bl = new BlDataForGridView(mstBl, blContainers, blShippingLine);
                _blDataList.Add(bl);
            }
        }

        private async ValueTask CreateContainerListAsync()
        {
            _containerDataList.Clear();

            foreach (var selectedBl in _selectedBlList)
            {
                var targetContainers = selectedBl.Containers;
                if (!targetContainers.Any()) continue;

                foreach (var targetContainer in targetContainers.OrderBy(x => x.ContainerNo))
                {
                    var permission = await MstPermissionQueryService.FetchImportPermissionAsync(selectedBl.Bl, targetContainer);
                    var yotWorkResults = await YotWorkResultQueryService.FetchYotWorkResultsByContainerInfoIdAsync(targetContainer.ContainerInfoId);
                    var yotWorkResultIo = yotWorkResults?.Where(y => y.OperationCd == OperationCode._importOut).FirstOrDefault();
                    var yotWorkResultVi = yotWorkResults?.Where(y => y.OperationCd == OperationCode._vanIn).FirstOrDefault();
                    var container = new ContainerDataForGridView(targetContainer, permission, yotWorkResultIo, yotWorkResultVi);
                    _containerDataList.Add(container);
                }
            }
        }

        private async ValueTask DeleteBlAsync()
        {
            List<MstBl> targetBls = new();

            foreach (var bl in _selectedBlList)
            {
                targetBls.Add(_bls.SingleOrDefault(mstBl => mstBl.BlId == bl.BlId));
            }

            await MstBlCommandService.DeleteAsync(targetBls);

            await ReloadForChangedBl(0);
        }

        private bool IsSelectingSingleBl()
        {
            return _selectedBlList?.Count(x => x is not null) == 1;
        }

        private bool IsSelectingSingleContainer()
        {
            return _containerDataList.Count > 1;
        }

        private bool IsSelectingBl()
        {
            return _selectedBlList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingContainer()
        {
            return _selectedContainerList?.Any(x => x is not null) ?? false;
        }

        private bool IsSelectingMultipleContainer()
        {
            return _selectedContainerList.Count > 1;
        }

        private bool ValidateSelectedSingleBl()
        {
            if (!IsSelectingBl())
            {
                _errorMessages.Add(ErrorMessage._blSelectionRequired);
                return false;
            }

            if (!IsSelectingSingleBl())
            {
                _errorMessages.Add(ErrorMessage._notEditableMultipleData);
                return false;
            }

            return true;
        }

        private bool ValidateSelectedSingleBlForBlSplit()
        {
            if (!IsSelectingBl())
            {
                _errorMessages.Add(ErrorMessage._blSelectionRequired);
                return false;
            }

            if (!IsSelectingSingleBl())
            {
                _errorMessages.Add(ErrorMessage._notEditableMultipleDataForBlSplit);
                return false;
            }

            if (!IsSelectingSingleContainer())
            {
                _errorMessages.Add(ErrorMessage._multipleContainerSelectionRequired);
                return false;
            }

            return true;
        }

        private bool ValidateSelectedPortSchedule()
        {
            if (_portSchedule.VesselCd == null)
            {
                _errorMessages.Add(ErrorMessage._portScheduleSelectionRequired);
                return false;
            }

            return true;
        }

        private bool ValidateSelectedSingleContainer()
        {
            if (!IsSelectingContainer())
            {
                _errorMessages.Add(ErrorMessage._containerSelectionRequired);
                return false;
            }

            if (IsSelectingMultipleContainer())
            {
                _errorMessages.Add(ErrorMessage._notEditableMultipleData);
                return false;
            }

            return true;
        }

        private void ClearDataForDisplay()
        {
            _selectedBlList.Clear();
            _bls.Clear();
            _blDataList.Clear();
            _containerDataList.Clear();
            _selectedContainerList = new();
        }

        private async Task EnterKey_OnKeyUpAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(EnterKey_OnKeyUpAsync));

            try
            {
                if (e.Code != "Enter" && e.Code != "NumpadEnter") return;

                if (_isSearchProcess) return;

                _isSearchProcess = true;
                ShowLoadingIcon();

                ClearDataForDisplay();

                _blNoBackColor = DefaultColor.BackColor;

                if (string.IsNullOrWhiteSpace(_blNo))
                {
                    _blNoBackColor = DefaultColor.ErrorColor;
                    _errorMessages.Add(ErrorMessage._blNoInputRequired);
                    OpenErrorMessageModal();
                    return;
                }

                await LoadDataByBlNoAsync();

                if (_errorMessages.Any())
                {
                    OpenErrorMessageModal();
                    return;
                }

                await LoadTableDataAsync();
                _isSearchProcess = false;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                HideLoadingIcon();
                _isSearchProcess = false;
            }

            Logger.WriteMethodFinished(_userName, nameof(EnterKey_OnKeyUpAsync));
        }

        private async ValueTask LoadDataByBlNoAsync()
        {
            var mstBlList = await MstBlQueryService.FetchMstBlListByBlNoAndOperatorCdAsync(_blNo, _operatorCd);

            if (!mstBlList.Any())
            {
                _blNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add(ErrorMessage._searchBlNotFound);
                return;
            }

            var portScheduleIdList = mstBlList.FindPortscheduleIdList();

            var mstPorstScheduleList = await MstPortScheduleQueryService.FetchByPortscheduleIdListAsync(portScheduleIdList);

            if (!mstPorstScheduleList.Any())
            {
                _blNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add(ErrorMessage._searchBlNotFound);
                return;
            }

            var currentDateTime = DateTime.Now;

            var mstPorstSchedule = mstPorstScheduleList.FindFuturePortScheduleByEta(currentDateTime);

            if (mstPorstSchedule == null)
                mstPorstSchedule = mstPorstScheduleList.FindPastPortScheduleByEta(currentDateTime);

            PortScheduleId = mstPorstSchedule.PortScheduleId;

            await CreateDisplayDataAsync();
        }

        private async ValueTask LoadTableDataAsync()
        {
            if (!string.IsNullOrWhiteSpace(_blNo))
                _bls = await MstBlQueryService.FetchByOperatorCdAndBlNoAsync(_operatorCd, _blNo);
            else if (PortScheduleId != 0)
                _bls = await MstBlQueryService.FetchByOperatorCdAndPortScheduleIdAsync(_operatorCd, PortScheduleId);

            await CreateBlListAsync();

            //[B/LNo.]で検索した場合は、コンテナリストも表示する
            if (_blDataList.Any() && !string.IsNullOrWhiteSpace(_blNo))
            {
                var targetBl = _blDataList.SingleOrDefault(b => b.BlNo == _blNo);
                if (targetBl is null) return;
                _selectedBlList.Add(targetBl);
                await CreateContainerListAsync();
            }
        }

        private async Task ReadExcel_OnChangeAsync(InputFileChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ReadExcel_OnChangeAsync));
            try
            {
                _freeTimeBlDataList.Clear();

                await ReadExcelAsync(e.File);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ReadExcel_OnChangeAsync));
        }

        private async ValueTask ReadExcelAsync(IBrowserFile file)
        {
            Logger.WriteMethodStarted(_userName, nameof(ReadExcelAsync));
            try
            {
                _freeTimeBlDataList = await _excelReader.ReadAll(file);

                if (!_freeTimeBlDataList.Any())
                {
                    _errorMessages.Add("ファイル内にフリータイム情報が存在しませんでした。");
                    OpenErrorMessageModal();
                    return;
                }
            }
            catch (FileFormatException ex)
            {
                _errorMessages.Add(ex.Message);
                ShowExpectedErrorMessageModal(ex);
            }
            catch (InvalidDataException ex)
            {
                _errorMessages.Add(ex.Message);
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ReadExcelAsync));
        }

        private async Task ShowRegisterModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ShowRegisterModalButton_OnClickAsync));
            try
            {
                ValidationBlDataFromFile();

                if (_errorMessages.Any())
                {
                    OpenErrorMessageModal();
                    return;
                }

                _showsConfirmationSaveMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShowRegisterModalButton_OnClickAsync));
        }

        private void ValidationBlDataFromFile()
        {
            var blNoList = _freeTimeBlDataList
                .Select(b => b.BlNo)
                .ToList();

            var freeTimeBlList = _blDataList
                .Where(b => blNoList.Contains(b.BlNo))
                .ToList();

            if (_freeTimeBlDataList.Count() != freeTimeBlList.Count())
                _errorMessages.Add("対象外のBL情報が存在しています。");
        }

        private bool IsExistingBlInformation()
        {
            return _freeTimeBlDataList?.Any(x => x is not null) ?? false;
        }

        private async Task SaveConfirmButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveConfirmButton_OnClickAsync));

            try
            {
                var BlToUpdateList = new List<MstBl>();

                foreach (var inputBl in _freeTimeBlDataList)
                {
                    foreach (var blData in _blDataList.Where(w => w.BlNo == inputBl.BlNo))
                    {
                        blData.SpecialDemurrageFreeTimeDays = inputBl.SpecialDemurrageFreeTimeDays;

                        var blToUpdate = new MstBl();
                        blToUpdate.BlId = blData.BlId;
                        blToUpdate.SpecialDemurrageFreetimeDays = blData.SpecialDemurrageFreeTimeDays;
                        blToUpdate.LastUpdatedByCd = _userName;

                        BlToUpdateList.Add(blToUpdate);
                    }
                }

                await MstBlCommandService.UpdateFreeTimeAsync(BlToUpdateList);

                _showsConfirmationSaveMessageModal = false;
                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(SaveConfirmButton_OnClickAsync));
        }

        private bool IsExistingBl()
        {
            return _blDataList?.Any(x => x is not null) ?? false;
        }

        private void CloseSavedMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                CloseSavedMessageModal();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseFreeTimeModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await Task.Run(() =>
                {
                    _showsBlFreeTimeListModel = false;
                    _showsConfirmationSaveMessageModal = false;
                    _showsSavedMessageModal = false;
                });
            }
            catch (Exception ex)
            {
                _isSearchProcess = false;
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseFreeTimeModalButton_OnClickAsync));
        }

        private async ValueTask DownloadBlListAsync()
        {
            _csvDataList.Clear();

            await CreateBlListForCsvAsync();
            CreateHeaderForCsv();
            await DownloadCsvFileAsync();
        }

        private async ValueTask CreateBlListForCsvAsync()
        {
            var targetContainers = await MstContainerQueryService.FetchImportContainerAsync((int)PortScheduleId, _operatorCd);
            targetContainers.OrderBy(container => container.ShippingCd)
                            .ThenBy(container => container.ContainerNo);

            foreach (var container in targetContainers)
            {
                var targetBl = container.Bls.FirstOrDefault();
                var yotWorkResult = await YotWorkResultQueryService.FetchByContainerInfoIdAsync(container.ContainerInfoId);

                var emplacementEntryDate = "";
                var gateOutDate = "";
                if (yotWorkResult != null)
                {
                    if (yotWorkResult.OperationCd == "DS")
                        emplacementEntryDate = yotWorkResult.WorkEndDt.Value.ToString("yyyy/MM/dd");

                    if (yotWorkResult.OperationCd == "IO")
                        gateOutDate = yotWorkResult.WorkEndDt.Value.ToString("yyyy/MM/dd");
                }

                BlListForCsv blData = new();

                blData.Now = DateTime.Now.ToString("yyyy/MM/dd");
                blData.VesselNm = targetBl.VesselNmJpn ?? "";
                blData.VoyageNo = targetBl.VoyageNo ?? "";
                blData.ShippingCd = targetBl.ShippingCd ?? "";
                blData.BlNo = targetBl.BlNo ?? "";
                blData.ConsigneeNm = targetBl.ConsigneeNm ?? "";
                blData.CommodityNmJpn = targetBl.CommodityNmJpn ?? "";
                blData.ForwarderNm = targetBl.ForwarderNm ?? "";
                blData.Pol = targetBl.Pol ?? "";
                blData.Remarks = targetBl.Remarks ?? "";
                blData.ContainerNo = container.ContainerNo ?? "";
                blData.ContainerSize = container.ContainerSize ?? "";
                blData.ContainerType = container.ContainerType ?? "";
                blData.ContainerHeight = container.ContainerHeight ?? "";
                blData.GrossWeight = !container.GrossWeight.HasValue ? "" : container.GrossWeight.ToString();
                blData.YardLocation = container.YardLocation ?? "";
                blData.EmplacementEntryDate = emplacementEntryDate;
                blData.GateOutDate = gateOutDate;
                blData.Seal1 = container.Seal1 ?? "";
                blData.Seal2 = container.Seal2 ?? "";
                blData.Seal3 = container.Seal3 ?? "";
                blData.Reseal1 = container.Reseal1 ?? "";
                blData.Reseal2 = container.Reseal2 ?? "";
                blData.Reseal3 = container.Reseal3 ?? "";
                blData.DangerImdg1 = container.DangerImdg1 ?? "";
                blData.DangerUn1 = container.DangerUn1 ?? "";
                blData.DangerImdg2 = container.DangerImdg2 ?? "";
                blData.DangerUn2 = container.DangerUn2 ?? "";
                blData.DangerImdg3 = container.DangerImdg3 ?? "";
                blData.DangerUn3 = container.DangerUn3 ?? "";
                blData.DangerImdg4 = container.DangerImdg4 ?? "";
                blData.DangerUn4 = container.DangerUn4 ?? "";
                blData.DangerImdg5 = container.DangerImdg5 ?? "";
                blData.DangerUn5 = container.DangerUn5 ?? "";

                _csvDataList.Add(blData);
            }
        }

        private void CreateHeaderForCsv()
        {
            _csvHeader.Now = "出力日";
            _csvHeader.VesselNm = "本船名";
            _csvHeader.VoyageNo = "VOY";
            _csvHeader.ShippingCd = "船社";
            _csvHeader.BlNo = "B/L No.";
            _csvHeader.ConsigneeNm = "荷主名";
            _csvHeader.CommodityNmJpn = "品名";
            _csvHeader.ForwarderNm = "海貨業者";
            _csvHeader.Pol = "POL";
            _csvHeader.Remarks = "Remarks";
            _csvHeader.ContainerNo = "コンテナNo.";
            _csvHeader.ContainerSize = "SZ";
            _csvHeader.ContainerType = "TP";
            _csvHeader.ContainerHeight = "高さ";
            _csvHeader.GrossWeight = "重量";
            _csvHeader.YardLocation = "LOC";
            _csvHeader.EmplacementEntryDate = "搬入登録日";
            _csvHeader.GateOutDate = "搬出日";
            _csvHeader.Seal1 = "Seal NO1";
            _csvHeader.Seal2 = "Seal NO2";
            _csvHeader.Seal3 = "Seal NO3";
            _csvHeader.Reseal1 = "Reseal NO1";
            _csvHeader.Reseal2 = "Reseal NO2";
            _csvHeader.Reseal3 = "Reseal NO3";
            _csvHeader.DangerImdg1 = "IMDG1";
            _csvHeader.DangerUn1 = "UN1";
            _csvHeader.DangerImdg2 = "IMDG2";
            _csvHeader.DangerUn2 = "UN2";
            _csvHeader.DangerImdg3 = "IMDG3";
            _csvHeader.DangerUn3 = "UN3";
            _csvHeader.DangerImdg4 = "IMDG4";
            _csvHeader.DangerUn4 = "UN4";
            _csvHeader.DangerImdg5 = "IMDG5";
            _csvHeader.DangerUn5 = "UN5";

            _csvDataList.Insert(0, _csvHeader);
        }

        private async ValueTask DownloadCsvFileAsync()
        {
            using (MemoryStream memoryStream = new())
            {
                using (StreamWriter fileStream = new(memoryStream, Encoding.UTF8))
                {
                    foreach (var csvData in _csvDataList)
                    {
                        IEnumerable<string> values = csvData.GetType().GetProperties()
                            .Select(p => "\"" + p.GetValue(csvData)?.ToString() + "\"" ?? "");
                        fileStream.WriteLine(string.Join(',', values));
                    }

                    fileStream.Flush();
                    memoryStream.Position = 0;
                    var fileName = "BLList.csv";
                    await FileDownloader.DownloadAsync(memoryStream, fileName);
                }
            }
        }

        private async Task ReloadForChangedBl(int blId)
        {
            Logger.WriteMethodStarted(_user.Name, nameof(ReloadForChangedBl));
            try
            {
                await Task.Run(() =>
                {
                    _showsBlRegistrationModal = false;
                    _showsBlEditModal = false;
                    _showsImportPermissionModal = false;
                    _showsFreetimeSettingsModal = false;
                    _showsEmptyVanBlSplitModal = false;
                });

                //コンテナ数の増減を画面に反映
                await CreateContainerTotalNumberAsync();

                await SearchButton_OnClickAsync();

                await CreateContainerListAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(ReloadForChangedBl));
        }

        private async Task ReloadForChangedContainer(int containerInfoId)
        {
            Logger.WriteMethodStarted(_user.Name, nameof(ReloadForChangedContainer));
            try
            {
                await Task.Run(() =>
                {
                    _showsContainerInfoAttrModal = false;
                });

                //コンテナ数の増減を画面に反映
                await CreateContainerTotalNumberAsync();

                await SearchButton_OnClickAsync();

                await CreateContainerListAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_user.Name, nameof(ReloadForChangedContainer));
        }

        private void OpenDeleteConfirmationModal()
        {
            _showsDeleteConfirmationMessageModal = true;
        }

        private void CloseDeleteConfirmationModal()
        {
            _showsDeleteConfirmationMessageModal = false;
        }

        private void CloseSavedMessageModal()
        {
            _showsSavedMessageModal = false;
        }

        private void OpenErrorMessageModal()
        {
            _showsErrorMessageModal = true;
        }

        private void CloseErrorMessageModal()
        {
            _errorMessages = new();
            _showsErrorMessageModal = false;
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            OpenErrorMessageModal();
            Logger.WriteExpectedExceptionOccured(ex);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add(ErrorMessage._unexpectedException);
            OpenErrorMessageModal();
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private void ShowLoadingIcon() => _showsLoadingIcon = true;

        private void HideLoadingIcon() => _showsLoadingIcon = false;

        private string CurrentSelectedBlCountLabel
           => $"選択中：{_selectedBlList.Count}/{_blDataList.Count}";

        private string CurrentSelectedContainerCountLabel
           => $"選択中：{_selectedContainerList.Count}/{_containerDataList.Count}";

        private string GetSelectedBlRowStyle(BlDataForGridView blData, int rowIndex)
        {
            return _selectedBlList.Contains(blData) ? ListStyle.Row.Selected : "";
        }

        private string GetSelectedContainerRowStyle(ContainerDataForGridView containerData, int rowIndex)
        {
            return _selectedContainerList.Contains(containerData) ? ListStyle.Row.Selected : "";
        }

        private Func<BlDataForGridView, string> _shippingCdCellStyleFunc => x =>
        {
            var textColor = string.IsNullOrWhiteSpace(x.TextColorShip) ? DefaultColor.TextColor : x.TextColorShip;
            var backColor = string.IsNullOrWhiteSpace(x.BackColorShip) ? DefaultColor.BackColor : x.BackColorShip;

            return $"color: {textColor}; background-color: {backColor};";
        };
    }
}
