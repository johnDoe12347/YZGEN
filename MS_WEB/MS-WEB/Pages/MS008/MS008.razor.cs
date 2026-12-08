using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Data.Link;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Pages.MS001;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.AccessValidator;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;
using MudBlazor;

namespace MS_WEB.Pages.MS008
{
    public enum IcOlt
    {
        None,
        Ic,
        Olt,
    }

    public enum SaveMode
    {
        None,
        Bl,
        Container,
    }

    public partial class MS008 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS008;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmForwarderQueryService MsmForwarderQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IMsmDemurragePriceQueryService MsmDemurragePriceQueryService { get; set; } = null!;
        [Inject]
        public IMstInspectionQueryService MstInspectionQueryService { get; set; } = null!;
        [Inject]
        public IToscsvYardmapQueryService ToscsvYardmapQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerCommandService MstContainerCommandService { get; set; } = null!;
        [Inject]
        public IMstPermissionCommandService MstPermissionCommandService { get; set; } = null!;
        [Inject]
        public IBlImportPermissionSaveTransactionService BlPermissionSaveTransactionService { get; set; } = null!;
        [Inject]
        public IContainerImportPermissionSaveTransactionService ContainerPermissionSaveTransactionService { get; set; } = null!;
        [Inject]
        public IFtrTransactionService FtrTransactionService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        //[Inject]
        //public IJSRuntime JSRuntime { get; set; } = null!;
        [Inject]
        public ILogger<MS008> Logger { get; set; } = null!;
        [Parameter]
        public int BlId { get; set; } = 0;
        [Parameter]
        public int ContainerInfoId { get; set; } = 0;
        [Parameter]
        public EventCallback OnSave { get; set; }
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private const string PLACEHOLDER_COMBO = "選択してください";

        private SearchSettings _searchSettings = new();
        private string _containerNumberBackColor = DefaultColor.BackColor;
        private string _blNumberBackColor = DefaultColor.BackColor;
        private string _vesselCodeBackColor = DefaultColor.BackColor;
        private string _voyageNumberBackColor = DefaultColor.BackColor;
        private List<MsmVessel> _vessels = new();
        private List<MstBl> _bls = new();
        private List<MstContainer> _containers = new();
        private List<MstPermission> _permissions = new();
        private List<MstInspection> _inspections = new();
        private List<ImportPermittedBlContainer> _searchResults = new();
        private ImportPermittedBlContainer _editingBl = new();
        private List<ImportPermittedBlContainer> _importPermitedBlList = new();
        private ImportPermittedBlContainer? _selectedBl = null;
        private List<MsmCommon> _packageCodes = new();
        private IcOlt _selectsIcOlt = IcOlt.None;
        private string _forwarderCodeInput = "";
        private List<MsmForwarder> _forwarders = new();
        private ImportPermittedBlContainer _editingContainer = new();
        private List<ImportPermittedBlContainer> _importPermitedContainerList = new();
        private ImportPermittedBlContainer? _selectedContainer = null;
        private List<ToscsvYardmap> _containerLocationsList = new();
        private bool _isCheckedAllBl = false;
        private bool _isPermittedGateOut = false;
        private List<MsmContainer> _socContainerList = new();
        private string _destinationCodeInput = "";
        private List<MsmTerminal> _destinations = new();
        private string _returnPlaceCodeInput = "";
        private List<MsmTerminal> _returnPlaces = new();
        private bool _showsSaiScreenModal = false;
        private List<ContainerInfoIdListData> _containerInfoIdListData = new();
        private bool _showsManualGateOutPermissionModal = false;
        private bool _editedCheckDo = false;
        private List<ImportPermittedBlContainer> _manualGateOutPermissionContainerList = new();
        private bool _showsBlSplitModal = false;
        private bool _showsInspectionRegisterModel = false;
        private bool _showsFreetimeSettingsModal = false;
        private bool _showsContainerGateOutModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _showsAnotherUserErrorMessageModal = false;
        private bool _isSearching = false;
        private bool _isReLoading = false;
        private SaveMode _saveMode = SaveMode.None;
        private List<string> _errorMessages = new();
        private User _user = new();
        private bool _showsPassword = false;
        private string _userName = "";

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await CreateDisplayDataAsync();
                await SearchOnDisplayedAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask SetUserInfomationAsync()
        {
            var userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(userName);
        }

        private async ValueTask CreateDisplayDataAsync()
        {
            var msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_user.OperatorCode.Value);
            _vessels = await MsmVesselQueryService.FetchAllAsync();
            _searchSettings = new(MsmDemurragePriceQueryService, msmOperator, _vessels);
            _packageCodes = await MsmCommonQueryService.FetchPackageCdsAsync();
            _forwarders = await MsmForwarderQueryService.FetchForPermissionContainerAsync(_user.OperatorCode.Value);
            _containerLocationsList = await ToscsvYardmapQueryService.FetchYardContainer();

            var terminals = await MsmTerminalQueryService.FetchForPermissionContainerAsync(_user.OperatorCode.Value);
            _destinations = terminals.Where(t => t.IsReturnPlace != true).ToList();
            _returnPlaces = terminals.Where(t => t.IsReturnPlace == true).ToList();
            _socContainerList = await MsmContainerQueryService.FetchSocContainersAsync();
        }

        private async ValueTask SearchOnDisplayedAsync()
        {
            if (BlId <= 0)
                return;

            try
            {
                StartSearching();

                if (await MstBlQueryService.FetchByBlIdAsync(BlId) is not MstBl bl || bl.BlNo is null || bl.PortScheduleId is not int portScheduleId || portScheduleId <= 0)
                    return;

                var portschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAsync(portScheduleId);
                await _searchSettings.UpdateAsync(portschedule);
                _searchSettings.BlNumber = bl.BlNo;
                _searchSettings.SetBlNumberPrefixSearchMode();

                await LoadBlContainersAsync();
                await SearchByBlNumberPrefixAsync();
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is DataNotFoundException)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                FinishSearching();
            }
        }

        private async ValueTask SearchContainerNumberButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            if (!_isSearching)
                await SearchContainerNumberAsync();

            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask SearchContainerNumberAsync()
        {
            try
            {
                await ReadyForContainerNumberSearchAsync();
                StartSearching();
                await LoadBlContainersAsync();
                await SearchByContainerNumberAsync();
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is DataNotFoundException)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                FinishSearching();
            }
        }

        private async ValueTask SearchBlNumberButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            if (!_isSearching)
                await SearchBlNumberAsync();

            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask SearchBlNumberAsync()
        {
            try
            {
                await ReadyForBlNumberPrefixSearchAsync();
                StartSearching();
                await LoadBlContainersAsync();
                await SearchByBlNumberPrefixAsync();
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is DataNotFoundException)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                FinishSearching();
            }
        }

        private async ValueTask SaiButton_ClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (_selectedBl is null)
                    return;

                _containerInfoIdListData.Clear();
                // TODO refact
                var bl = await MstBlQueryService.FetchByBlIdAsync(_selectedBl.BlId);
                var containerInfoIdList = bl?.Containers
                    .Select(x => x.ContainerInfoId)
                    .ToList()
                    ?? new();
                _containerInfoIdListData.Add(new ContainerInfoIdListData(_selectedBl.BlId, containerInfoIdList));
                OpenSaiModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void SaiModal_Close()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                CloseSaiModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void ManualGateOutPermissionButton_Click()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (_selectedBl is null)
                    return;

                var checkDo = true;
                _manualGateOutPermissionContainerList = GetContainerList(_selectedBl.BlNumber);
                foreach (var item in _manualGateOutPermissionContainerList)
                {
                    item.ClaimsGateOutPermission = item.IsForcedOut;
                    if (!item.IsPermittedDo)
                        checkDo = false;
                }

                _editedCheckDo = checkDo;
                OpenManualGateOutPermissionModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void ManualGateOutPermissionModal_OnClose()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                CloseManualGateOutPermissionModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask ExecuteManualGateOutPermissionButton_ClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                await PermitGateOutAsync();
                OpenSavedMessageModal();
                await ReloadAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                CloseManualGateOutPermissionModal();
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask PermitGateOutAsync()
        {
            foreach (var container in _manualGateOutPermissionContainerList)
            {
                var permission = container.ConvertToMstPermission();
                permission.DoDate ??= DateTime.Now;
                permission.DoPermitFlg = 1;
                if (permission.DoStateFlg == 0)
                    permission.DoStateFlg = 1;

                await MstPermissionCommandService.SaveImportGateOutPermissionAsync(permission);
            }
        }

        private void BlSplitButton_Click()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                OpenBlSplitModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask BlSplitModal_OnSaveAsync(int blId)
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                await OnSave!.InvokeAsync();
                _searchSettings.BlNumber = _editingBl.BlNumber;
                await ReadyForBlNumberPrefixSearchAsync();
                StartSearching();
                await LoadBlContainersAsync();
                await SearchByBlNumberPrefixAsync();
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is DataNotFoundException)
            {
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                FinishSearching();
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void BlSaveButton_Click()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                OpenSaveConfirmationModal(SaveMode.Bl);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void InspectionRegistButton_Click()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                OpenInspectionRegisterModel();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask InspectionRegisterModal_OnCloseAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                CloseInspectionRegisterModel();
                await ReloadAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void DeliveryEyeMark_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                _showsPassword = !_showsPassword;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask FreetimeExtensionButton_ClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (_editingContainer.FreeTimeTo is null || _editingContainer.ClaimsFreeTimeExtension is null)
                    return;

                await SaveExtendedFreeTimeAsync(_editingContainer);
                await SendFtrAsync(_editingContainer);
                OpenFreetimeSettingsModal();
                await ReloadAsync();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private async ValueTask SaveExtendedFreeTimeAsync(ImportPermittedBlContainer blContainer)
        {
            var container = blContainer.ConvertToMstContainer();
            await MstContainerCommandService.SaveExtendedFreeTimeAsync(container);

            var permission = blContainer.ConvertToMstPermission();
            await MstPermissionCommandService.SaveExtendedFreeTimeAsync(permission);
        }

        private async ValueTask SendFtrAsync(ImportPermittedBlContainer blContainer)
        {
            var container = blContainer.ConvertToMstContainer();

            List<MS001.FtrParamClass> ftrParamDataList = new()
            {
                new()
                {
                    ContainerNo = container.ContainerNo?.Length > 12 ? container.ContainerNo[..12] : container.ContainerNo ?? "",
                    FreetimeTo = container.ExtendedDemurrageFreeTimeEndDate.ToString("MM/dd"),
                }
            };

            var mstNaccsFtr = new MstNaccsFtr
            {
                ReqId = 0,//処理要求ID※DB_SEQ
                ReqGroupId = 1,//要求グループID※'1’（初期値）
                OperatorCd = _user.OperatorCode.Value,//港運会社コード※(ログインユーザーの元請コード)：IK,SK,SW,DK,NT
                NaccsCd = "FTR",//業務コード※'FTR’
                Mdc = "C",//処理識別※S：保税地域、船舶、航海番号単位・C：コンテナ番号単位・B：Ｂ／Ｌ番号単位
                CnrCount = ftrParamDataList.Count,//コンテナ本数
                LastUpdatedByCd = Id.Value,
                CreateDt = DateTime.Now,//作成日時※システム日時
                UpdateDt = DateTime.Now,//更新日時※システム日時
                NaccsSendDt = DateTime.Now,
            };

            //コンテナ情報テーブルに送受信状況を更新する。
            List<MstContainer> mstContainerList = new();
            mstContainerList.Add(await MstContainerQueryService.FetchByContainerInfoIdAsync(blContainer.ContainerInfoId));

            //Ｂ／Ｌテーブルに送受信状況を更新する。
            List<MstBl> mstBlList = new();
            mstBlList.Add(await MstBlQueryService.FetchByBlIdAsync(blContainer.BlId));

            await FtrTransactionService.SaveFtrAsync(mstNaccsFtr, ftrParamDataList, mstContainerList, mstBlList);
        }

        public void CompleteSavingExtendedFreeTimeMessageModal_Close()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                CloseFreetimeSettingsModal();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void DestinationButton_Click()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                OpenContainerGateOutModal();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void ContainerSaveButton_Click()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                ValidateDeliveryNo();
                OpenSaveConfirmationModal(SaveMode.Container);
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

        private void ValidateDeliveryNo()
        {
            if (string.IsNullOrWhiteSpace(_editingContainer.DeliveryNumber))
                return;

            if (!_editingContainer.DeliveryNumber.IsUpperCaseAndNumber())
            {
                var message = "「引渡番号」は半角英数字(大文字)で入力してください。";
                _errorMessages.Add(message);
                throw new InvalidOperationException(message);
            }
        }

        private void QuantityUnitSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                _editingBl.QuantityUnit = e.Value?.ToString() ?? "";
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

        private void ForwarderSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                var forwarder = _forwarders.FindByForwarderCode(_forwarderCodeInput);
                _editingBl.ForwarderCode = forwarder?.ForwarderCd ?? "";
                _editingBl.ForwarderName = forwarder?.ForwarderNmJpn ?? "";
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void DestinationSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                var terminal = _destinations.FindByTerminalCd(_destinationCodeInput);
                _editingContainer.DestinationCode = terminal?.TerminalCd ?? "";
                _editingContainer.DestinationName = terminal?.TerminalNmJpn ?? "";
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void ReturnPlaceSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                var terminal = _returnPlaces.FindByTerminalCd(_returnPlaceCodeInput);
                _editingContainer.ReturnPlaceCode = terminal?.TerminalCd ?? "";
                _editingContainer.ReturnPlaceName = terminal?.TerminalNmJpn ?? "";
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void IcOltRadioButton_SelectedOptionChanged(IcOlt icOlt)
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                Logger.WriteMethodFinished(_user.Name);
                if (icOlt == IcOlt.Ic)
                {
                    SelectIc();
                }
                else if (icOlt == IcOlt.Olt)
                {
                    SelectsOlt();
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
        }

        private void SelectIc()
        {
            _editingBl.SetImportForConsumption();
            _selectsIcOlt = IcOlt.Ic;
        }

        private void SelectsOlt()
        {
            _editingBl.SetOverLandTransport();
            _selectsIcOlt = IcOlt.Olt;
        }

        private void BlList_RowClick(DataGridRowClickEventArgs<ImportPermittedBlContainer> selectRow)
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (_editingBl.BlId == selectRow.Item.BlId)
                    return;

                SelectBl(selectRow.Item);

                SetContainerList(selectRow.Item.BlNumber);
                var container = _importPermitedContainerList.FirstOrDefault(bc => bc.ContainerNumber == _editingContainer.ContainerNumber)
                    ?? _importPermitedContainerList.FirstOrDefault(bc => bc.ContainerNumber == _searchSettings.ContainerNumber)
                    ?? _importPermitedContainerList.FirstOrDefault();
                SelectContainer(container);

                StateHasChanged();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void ContainerList_RowClick(DataGridRowClickEventArgs<ImportPermittedBlContainer> selectRow)
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (_editingContainer.ContainerInfoId == selectRow.Item.ContainerInfoId)
                    return;

                SelectContainer(selectRow.Item);

                SetBlList(selectRow.Item.ContainerNumber);
                var bl = _importPermitedBlList.FirstOrDefault(bc => bc.BlNumber.StartsWith(_searchSettings.BlNumber))
                    ?? _importPermitedBlList.FirstOrDefault();
                SelectBl(bl);

                StateHasChanged();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private static string GetNullableDateTimeTextColor(DateTime? dateTime) => dateTime is null ? DefaultColor.DisabledColor : DefaultColor.TextColor;

        private string GetIcPermissionNumberTextColor() => _editingBl.IsImportForConsumption() ? DefaultColor.TextColor : DefaultColor.DisabledColor;

        private string GetIcPermissionDateTextColor() => _editingBl.IsImportForConsumption() ? GetNullableDateTimeTextColor(_editingBl.IcPermissionDate) : DefaultColor.DisabledColor;

        private string GetOltPermissionNumberTextColor() => _editingBl.IsOverLandTransport() ? DefaultColor.TextColor : DefaultColor.DisabledColor;

        private string GetOltPermissionDateTextColor() => _editingBl.IsOverLandTransport() ? GetNullableDateTimeTextColor(_editingBl.OltPermissionDate) : DefaultColor.DisabledColor;

        private string GetOltPeriodFromTextColor() => _editingBl.IsOverLandTransport() ? GetNullableDateTimeTextColor(_editingBl.OltPeriodFrom) : _editingBl.IsImportForConsumption() ? GetNullableDateTimeTextColor(_editingBl.OltPeriodFrom) : DefaultColor.DisabledColor;

        private string GetOltPeriodToTextColor() => _editingBl.IsOverLandTransport() ? GetNullableDateTimeTextColor(_editingBl.OltPeriodTo) : _editingBl.IsImportForConsumption() ? GetNullableDateTimeTextColor(_editingBl.OltPeriodTo) : DefaultColor.DisabledColor;

        private string GetContainerNumberBackColor() => _containerNumberBackColor;

        private string GetBlNumberBackColor() => _blNumberBackColor;

        private string GetVesselCodeBackColor() => _vesselCodeBackColor;

        private string GetVoyageNumberBackColor() => _voyageNumberBackColor;

        private string GetForwarderStyle() => "width: 127px;";

        private string GetDestinationStyle() => "width: 127px;";

        private string GetReturnPlaceStyle() => "width: 127px;";

        private string GetSelectedBlRowStyle(ImportPermittedBlContainer item, int rowIndex) => _selectedBl == item ? ListStyle.Row.Selected : "";

        private string GetSelectedContainerRowStyle(ImportPermittedBlContainer item, int rowIndex) => _selectedContainer == item ? ListStyle.Row.Selected : "";

        private string? DisabledIf(bool condition) => condition ? "disabled" : null;

        private static string ListHeaderStyle(decimal widthRem)
        {
            var str = $"width: {widthRem}rem;";
            str += $" min-width: {widthRem}rem;";
            str += ListStyle.Column.Minimum;
            return str;
        }

        private static string ListTextStyle(decimal widthRem)
        {
            var str = $"width: {widthRem}rem;";
            str += "height: 20px;";
            str += ListStyle.Column.Minimum;
            str += ListStyle.Cell.TextLeft;
            str += "background-color: transparent;";
            str += "pointer-events: none;";
            return str;
        }

        private async ValueTask ReadyForContainerNumberSearchAsync()
        {
            ResetSearchSettingsBackColor();
            if (string.IsNullOrWhiteSpace(_searchSettings.ContainerNumber))
            {
                _containerNumberBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「コンテナ NO.」を入力してください。");
                throw new InvalidOperationException();
            }

            MstPortschedule? portschedule;
            if (_searchSettings.IsLackingVesselVoyage())
            {
                portschedule = await MstPortscheduleQueryService.FindByContainerNumberBetweenUsualEtaRangeAsync(_searchSettings.ContainerNumber);
                if (portschedule is null)
                {
                    string item = string.Format("過去3ヶ月の本船スケジュールを対象に検索した結果、{1}入力されたコンテナNO.&nbsp;[{0}]&nbsp;は見つかりませんでした。{1}更に遡って検索する場合は、 本船管理画面 から指定してください。", _searchSettings.ContainerNumber, "<br />");
                    _errorMessages.Add(item);
                    throw new DataNotFoundException();
                }

                await _searchSettings.UpdateAsync(portschedule);
            }
            else if (_searchSettings.IsChangedVesselVoyage())
            {
                portschedule = await SearchMstPortscheduleAsync();
                if (portschedule is null)
                {
                    _errorMessages.Add($"入力されたコンテナNO.&nbsp;[{_searchSettings.ContainerNumber}]&nbsp;は見つかりませんでした。");
                    throw new DataNotFoundException();
                }

                await _searchSettings.UpdateAsync(portschedule);
            }

            _searchSettings.SetContainerNumberSearchMode();
        }

        private async ValueTask ReadyForBlNumberPrefixSearchAsync()
        {
            ResetSearchSettingsBackColor();
            if (string.IsNullOrWhiteSpace(_searchSettings.BlNumber))
            {
                _blNumberBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「B/L NO.」を入力してください。");
                throw new InvalidOperationException();
            }

            MstPortschedule? portschedule;
            if (_searchSettings.IsLackingVesselVoyage())
            {
                portschedule = await MstPortscheduleQueryService.FindByBlNumberBetweenUsualEtaRangeAsync(_searchSettings.BlNumber);
                if (portschedule is null)
                {
                    string item = string.Format("過去3ヶ月の本船スケジュールを対象に検索した結果、{1}入力されたB/L NO.&nbsp;[{0}]&nbsp;は見つかりませんでした。{1}更に遡って検索する場合は、 本船管理画面 から指定してください。", _searchSettings.BlNumber, "<br />");
                    _errorMessages.Add(item);
                    throw new DataNotFoundException();
                }

                await _searchSettings.UpdateAsync(portschedule);
            }
            else if (_searchSettings.IsChangedVesselVoyage())
            {
                portschedule = await SearchMstPortscheduleAsync();
                if (portschedule is null)
                {
                    _errorMessages.Add($"入力されたB/L NO.&nbsp;[{_searchSettings.BlNumber}]&nbsp;は見つかりませんでした。");
                    throw new DataNotFoundException();
                }

                await _searchSettings.UpdateAsync(portschedule);
            }

            _searchSettings.SetBlNumberPrefixSearchMode();
        }

        private void ResetSearchSettingsBackColor()
        {
            _containerNumberBackColor = DefaultColor.BackColor;
            _blNumberBackColor = DefaultColor.BackColor;
            _vesselCodeBackColor = DefaultColor.BackColor;
            _voyageNumberBackColor = DefaultColor.BackColor;
        }

        private async ValueTask ReloadAsync()
        {
            try
            {
                StartReloading();
                await LoadBlContainersAsync();
                if (_searchSettings.IsContainerNumberSearchMode())
                {
                    await SearchByContainerNumberAsync();
                }
                else if (_searchSettings.IsBlNumberPrefixSearchMode())
                {
                    await SearchByBlNumberPrefixAsync();
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                FinishReloading();
            }
        }

        private async ValueTask LoadBlContainersAsync()
        {
            _selectsIcOlt = IcOlt.None;
            _bls = await MstBlQueryService.FetchByOperatorCdAndPortScheduleIdAsync(_user.OperatorCode.Value, _searchSettings.Portschedule.PortScheduleId);
            _containers = await MstContainerQueryService.FetchByOperatorCdAndPortScheduleIdAsync(_user.OperatorCode.Value, _searchSettings.Portschedule.PortScheduleId);
            var containerInfoIds = _containers.CreateContainerInfoIdList();
            var portscheduleIds = _containers.DistinctByPortScheduleId();
            var blIds = _bls.CreateBlIdList();
            _permissions = await MstPermissionQueryService.FetchImportPermissionListAsync(containerInfoIds, portscheduleIds, blIds);
            _inspections = await MstInspectionQueryService.FetchImportInspectionListAsync(containerInfoIds, portscheduleIds);
        }

        private async ValueTask SearchByContainerNumberAsync()
        {
            var blContainerList = new List<ImportPermittedBlContainer>();
            var bls = await MstBlQueryService.FetchContainerBlsAsync(_user, _searchSettings.Portschedule, _searchSettings.ContainerNumber);
            foreach (var bl in bls)
            {
                if (await MstBlQueryService.IncludeRelatedBlsAsync(_user, bl) is MstBl containerBl)
                {
                    foreach (var relatedContainer in containerBl.Containers)
                    {
                        var isSoc = _socContainerList.Has(relatedContainer.ContainerNo);
                        var permission = _permissions.Find(containerBl, relatedContainer);
                        var inspection = _inspections.Find(relatedContainer);
                        var location = GetContainerLocation(relatedContainer);
                        blContainerList.Add(new(_user, containerBl, relatedContainer, isSoc, permission, inspection, location));
                    }
                }
            }

            _searchResults = blContainerList;
            ShowContainerNumberSearchResults();
        }

        private void ShowContainerNumberSearchResults()
        {
            SetBlList(_searchSettings.ContainerNumber);
            var bl = _isReLoading
                ? _importPermitedBlList.FirstOrDefault(bc => bc.BlNumber.StartsWith(_editingBl.BlNumber))
                : _importPermitedBlList.FirstOrDefault();
            SelectBl(bl);

            SetContainerList(bl?.BlNumber);
            var container = _isReLoading
                ? _importPermitedContainerList.FirstOrDefault(bc => bc.ContainerNumber == _editingContainer.ContainerNumber)
                : _importPermitedContainerList.FirstOrDefault(bc => bc.ContainerNumber == _searchSettings.ContainerNumber)
                    ?? _importPermitedContainerList.FirstOrDefault();
            SelectContainer(container);

            StateHasChanged();
        }

        private async ValueTask SearchByBlNumberPrefixAsync()
        {
            var blContainerList = new List<ImportPermittedBlContainer>();
            var containers = await MstContainerQueryService.FetchBlContainersAsync(_user, _searchSettings.Portschedule, _searchSettings.BlNumber);
            foreach (var container in containers)
            {
                if (await MstContainerQueryService.IncludeRelatedContainersAsync(_user, container) is MstContainer blContainer)
                {
                    var inspection = _inspections.Find(blContainer);
                    var location = GetContainerLocation(blContainer);
                    foreach (var relatedBl in blContainer.Bls)
                    {
                        var isSoc = _socContainerList.Has(blContainer.ContainerNo);
                        var permission = _permissions.Find(relatedBl, blContainer);
                        blContainerList.Add(new(_user, relatedBl, blContainer, isSoc, permission, inspection, location));
                    }
                }
            }

            _searchResults = blContainerList;
            ShowBlNumberPrefixSearchResults();
        }

        private void ShowBlNumberPrefixSearchResults()
        {
            SetContainerList(_searchSettings.BlNumber);
            ImportPermittedBlContainer? container;
            if (_isReLoading)
            {
                container = _importPermitedContainerList.FirstOrDefault(bc => bc.ContainerNumber == _editingContainer.ContainerNumber);
            }
            else if (ContainerInfoId > 0)
            {
                container = _importPermitedContainerList.FirstOrDefault(bc => bc.ContainerInfoId == ContainerInfoId)
                    ?? _importPermitedContainerList.FirstOrDefault();
            }
            else
            {
                container = _importPermitedContainerList.FirstOrDefault();
            }

            SelectContainer(container);

            SetBlList(container?.ContainerNumber);
            var bl = _isReLoading
                ? _importPermitedBlList.FirstOrDefault(bc => bc.BlNumber.StartsWith(_editingBl.BlNumber))
                : _importPermitedBlList.FirstOrDefault(bc => bc.BlNumber.StartsWith(_searchSettings.BlNumber))
                    ?? _importPermitedBlList.FirstOrDefault();
            SelectBl(bl);

            StateHasChanged();
        }

        private async ValueTask<MstPortschedule?> SearchMstPortscheduleAsync()
        {
            var mstPortschedules = await MstPortscheduleQueryService.FetchByImportVesselInfoAsync(_searchSettings.VesselCode, _searchSettings.VoyageNumber);
            return mstPortschedules.LastOrDefault();
        }

        private List<ImportPermittedBlContainer> GetBlList(string containerNumber)
            => _searchResults
                .Where(bc => bc.ContainerNumber == containerNumber)
                .DistinctBy(bc => bc.BlNumber)
                .ToList();

        private List<ImportPermittedBlContainer> GetContainerList(string blNumber)
            => _searchResults
                .Where(bc => bc.BlNumber.StartsWith(blNumber))
                .DistinctBy(bc => bc.ContainerNumber)
                .ToList();

        private void SetBlList(string? containerNumber)
        {
            if (containerNumber is null)
                _importPermitedBlList.Clear();
            else
                _importPermitedBlList = GetBlList(containerNumber);
        }

        private void SelectBl(ImportPermittedBlContainer? bl)
        {
            _selectedBl = bl;
            _editingBl = bl?.Copy() ?? new();
            _forwarderCodeInput = _editingBl.ForwarderCode;
            if (_editingBl.IsOverLandTransport())
                SelectsOlt();
            else
                SelectIc();
        }

        private void SetContainerList(string? blNumber)
        {
            if (blNumber is null)
                _importPermitedBlList.Clear();
            else
                _importPermitedContainerList = GetContainerList(blNumber);
        }

        private void SelectContainer(ImportPermittedBlContainer? container)
        {
            _selectedContainer = container;
            bool permittedAllBl = IsPermittedAllBl(container);
            SetAllBlChecked(_selectedContainer, permittedAllBl);
            SetPermittedGateOutChecked(_selectedContainer, permittedAllBl);
            _editingContainer = container?.Copy() ?? new();
            _destinationCodeInput = _editingContainer.DestinationCode;
            _returnPlaceCodeInput = _editingContainer.ReturnPlaceCode;
            _editingContainer.GetDemurrageFee(_searchSettings.DemurragePrices);
        }

        private void SetAllBlChecked(ImportPermittedBlContainer? blContainer, bool permittedAllBl)
        {
            if (blContainer is null)
            {
                _isCheckedAllBl = false;
            }
            else if (blContainer.IsCompletedGateOut)
            {
                _isCheckedAllBl = true;
            }
            else if (!permittedAllBl)
            {
                _isCheckedAllBl = false;
            }
            else
            {
                _isCheckedAllBl = true;
            }
        }

        private void SetPermittedGateOutChecked(ImportPermittedBlContainer? blContainer, bool permittedAllBl)
        {
            if (blContainer is null)
            {
                _isPermittedGateOut = false;
            }
            else if (blContainer.IsCompletedGateOut)
            {
                _isPermittedGateOut = false;
            }
            else if (!IsPermittedReception(blContainer))
            {
                _isPermittedGateOut = false;
            }
            else if (!permittedAllBl)
            {
                _isPermittedGateOut = false;
            }
            else if (!IsPermittedContainer(blContainer))
            {
                _isPermittedGateOut = false;
            }
            else
            {
                _isPermittedGateOut = true;
            }
        }

        private bool IsPermittedReception(ImportPermittedBlContainer blContainer)
        {
            if (blContainer.IsForcedOut)
                return true;

            if (blContainer.IsPermittedReception)
                return true;

            return false;
        }

        private bool IsPermittedAllBl(ImportPermittedBlContainer? blContainer)
        {
            if (blContainer is null)
                return false;

            var container = blContainer.RawContainer;
            foreach (var containerBl in container.Bls)
            {
                var permission = _permissions.Find(containerBl, container);
                if (!IsPermittedAllBl(permission, blContainer))
                    return false;
            }

            return true;
        }

        private bool IsPermittedAllBl(MstPermission? permission, ImportPermittedBlContainer blContainer)
        {
            if (permission is null)
                return false;
            else if (permission.GateOutWhetherFlg == 1)
                return false;
            else if (!IsValidetedDoOrDor(permission))
                return false;
            return IsValidetedIcOrOlt(permission);
        }

        private bool IsValidetedDoOrDor(MstPermission permission)
        {
            return permission.DoPermitFlg == 1; ;
        }

        private static bool IsValidetedIcOrOlt(MstPermission permission)
        {
            if (permission.IcoltDiv == 0)
            {
                return !string.IsNullOrWhiteSpace(permission.IcoltPermissionNo)
                    && permission.IcoltPermissionDate is not null;
            }
            else if (permission.IcoltDiv == 1)
            {
                return !string.IsNullOrWhiteSpace(permission.IcoltPermissionNo)
                    && permission.IcoltPermissionDate is not null
                    && permission.IcoltPeriodFrom <= DateTime.Today && DateTime.Today <= permission.IcoltPeriodTo;
            }

            return false;
        }

        private bool IsPermittedContainer(ImportPermittedBlContainer? blContainer)
        {
            if (blContainer is null)
                return false;

            var permission = blContainer.RawPermission;
            if (permission is null)
                return false;

            if (permission.GateOutForbidFlg == 1)
                return false;

            if (permission.GateOutReceptDate is null && (permission.DemurrageTo ?? permission.FreetimeTo) < DateTime.Today)
                return false;

            return IsPermittedAllInspection(permission, blContainer.RawInspection);
        }

        private bool IsPermittedAllInspection(MstPermission permission, MstInspection? inspection)
        {
            if (inspection?.InspectionCd == "08" || inspection?.InspectionCd == "11")
            {
                return inspection?.InspectionDate != null;
            }
            else if (inspection != null && inspection.InspectionCd != "08" && inspection.InspectionCd != "11")
            {
                return inspection.InspectionDate != null && inspection.InspectionCompletionDate != null;
            }

            return true; // 検査無しは TRUE
        }

        private string? GetContainerLocation(MstContainer container)
        {
            if (container.ContainerSize is not string containerSize)
                return null;

            if (_containerLocationsList.FindByContainerNo(container.ContainerNo?.Trim()) is not ToscsvYardmap yardmap)
                return null;

            if (yardmap.Location?.Trim() is not string location)
                return null;

            var containerLocation = "";

            if (!string.IsNullOrWhiteSpace(location))
            {
                if (containerSize.Equals("20"))
                {
                    containerLocation = location.Substring(0, 2) + " " + location.Substring(2, 2) + "-" + location.Substring(4, 2) + "-" + location.Substring(6, 1);
                }
                else if (containerSize.Equals("40"))
                {
                    containerLocation = location.Substring(0, 2) + " " + location.Substring(2, 2) + "-"
                        + location.Substring(4, 2) + "/" + (Convert.ToInt32(location.Substring(4, 2)) + 1).ToString("00")
                        + "-" + location.Substring(6, 1);
                }
            }

            return containerLocation;
        }

        public async ValueTask YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                if (_saveMode == SaveMode.Bl)
                    await BlPermissionSaveTransactionService.ExecuteAsync(_editingBl);
                else if (_saveMode == SaveMode.Container)
                    await ContainerPermissionSaveTransactionService.ExecuteAsync(_editingContainer);

                OpenSavedMessageModal();
                await ReloadAsync();
            }
            catch (Exception ex) when (ex is DataNotFoundException || ex is InvalidOperationException)
            {
                _showsAnotherUserErrorMessageModal = true;
                ShowExpectedErrorMessageModal(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            finally
            {
                CloseSaveConfirmationModal();
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        public void CancelSaveButton_OnClick()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                CloseSaveConfirmationModal();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        public void SavedMessageModal_Close()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                CloseSavedMessageModal();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void ErrorMessageModal_OnClose()
        {
            Logger.WriteMethodStarted(_user.Name);

            try
            {
                CloseErrorMessageModal();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_user.Name);
        }

        private void ShowExpectedErrorMessageModal(Exception ex)
        {
            OpenErrorMessageModal();
            Logger.WriteExpectedExceptionOccured(ex);
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            OpenErrorMessageModal(ErrorMessage._unexpectedException);
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private void StartSearching() => _isSearching = true;
        private void FinishSearching() => _isSearching = false;

        private void StartReloading()
        {
            _isSearching = true;
            _isReLoading = true;
        }

        private void FinishReloading()
        {
            _isSearching = false;
            _isReLoading = false;
        }

        private void OpenSaiModal() => _showsSaiScreenModal = true;
        private void CloseSaiModal() => _showsSaiScreenModal = false;

        private void OpenSaveConfirmationModal(SaveMode saveMode)
        {
            _saveMode = saveMode;
            _showsConfirmationModal = true;
        }

        private void CloseSaveConfirmationModal() => _showsConfirmationModal = false;
        private void OpenSavedMessageModal() => _showsSavedMessageModal = true;

        private void CloseSavedMessageModal()
        {
            _saveMode = SaveMode.None;
            _showsSavedMessageModal = false;
        }

        private void OpenManualGateOutPermissionModal() => _showsManualGateOutPermissionModal = true;
        private void CloseManualGateOutPermissionModal() => _showsManualGateOutPermissionModal = false;
        private void OpenBlSplitModal() => _showsBlSplitModal = true;
        private void CloseBlSplitModal() => _showsBlSplitModal = false;
        private void OpenInspectionRegisterModel() => _showsInspectionRegisterModel = true;
        private void CloseInspectionRegisterModel() => _showsInspectionRegisterModel = false;
        private void OpenFreetimeSettingsModal() => _showsFreetimeSettingsModal = true;
        private void CloseFreetimeSettingsModal() => _showsFreetimeSettingsModal = false;
        private void OpenContainerGateOutModal() => _showsContainerGateOutModal = true;
        private void CloseContainerGateOutModal() => _showsContainerGateOutModal = false;

        private void OpenErrorMessageModal(params string[] messages)
        {
            if (messages.Any())
                _errorMessages.AddRange(messages);

            if (!_errorMessages.Any())
                return;

            _showsErrorMessageModal = true;
        }

        private void CloseErrorMessageModal()
        {
            _showsErrorMessageModal = false;
            _errorMessages.Clear();
        }

        private async Task ShowReturnEditModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                _showsErrorMessageModal = false;
                _showsConfirmationModal = false;
                _showsAnotherUserErrorMessageModal = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async Task ReloadModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_user.Name);
            try
            {
                await CreateDisplayDataAsync();
                await SearchOnDisplayedAsync();
                _showsAnotherUserErrorMessageModal = false;
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_user.Name);
        }

        private async Task DeliveryNo_OnInputAsync(ChangeEventArgs e)
        {
            try
            {
                var inputValue = e.Value?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(inputValue)) return;

                _editingContainer.DeliveryNumber = inputValue.ToUpperInvariant();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }
    }
}
