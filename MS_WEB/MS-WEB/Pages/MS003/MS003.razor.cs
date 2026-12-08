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

namespace MS_WEB.Pages.MS003
{
    public partial class MS003 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS003;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmPortQueryService MsmPortQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmHsItemQueryService MsmHsItemQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public IMstBlQueryService MstBlQueryService { get; set; } = null!;
        [Inject]
        public IBlSaveTransaction BlSaveTransaction { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public ILogger<MS003> Logger { get; set; } = null!;

        [Parameter]
        public int PortScheduleId { get; set; } = 0;
        [Parameter]
        public int BlId { get; set; } = 0;
        [Parameter]
        public EventCallback<int> OnSaved { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private string _userName = "";
        private User _user = new();
        private string _operatorCd;
        private bool _showsAttentionMessageModal = false;
        private bool _showsRemoveContainerCheckModal = false;
        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsContainerCheckDigitErrorModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _isCommodityNmJpnDisabled = false;
        private List<string> _errorMessages = new();
        private MstPortschedule _mstPortSchedule = new();
        private List<MsmVessel> _msmVessels = new();
        private MsmVessel _targetVessel = new();
        private List<MsmPort> _msmPorts = new();
        private List<MsmHsItem> _msmHsItems = new();
        private List<MsmShippingLine> _msmShippingLines = new();
        private MsmOperator _msmOperator = new();
        private List<MsmContainer> _msmContainers = new();
        private List<MsmCommon> _dsServiceCds = new();
        private List<MsmCommon> _packageCds = new();
        private List<MsmCommon> _containerSizes = new();
        private List<MsmCommon> _containerTypes = new();
        private MsmPort? _selectedPor = new();
        private MsmPort? _selectedPol = new();
        private MsmCommon? _selectedPackage = new();
        private MstBl _bl = new();
        private List<MstContainer> _editContainers = new();
        private MstContainer _newMstContainer = new();
        private MstContainer _selectedContainer = new();
        private CrudMode _crudMode = CrudMode.Read;

        private string _existingCommodityNmJpn = "";
        private string _ldServiceCd = "";
        private string _dsServiceCd = "";
        private string _editValueQuantityUnit = "";
        private string _shippingCdBackColor = DefaultColor.BackColor;
        private string _blNoBackColor = DefaultColor.BackColor;
        private string _porBackColor = DefaultColor.BackColor;
        private string _polBackColor = DefaultColor.BackColor;
        private string _potBackColor = DefaultColor.BackColor;
        private string _podBackColor = DefaultColor.BackColor;
        private string _finalDestinationCdBackColor = DefaultColor.BackColor;
        private string _shipperNmBackColor = DefaultColor.BackColor;
        private string _shipperAddrBackColor = DefaultColor.BackColor;
        private string _consigneeNmBackColor = DefaultColor.BackColor;
        private string _consigneeAddrBackColor = DefaultColor.BackColor;
        private string _notifyPartyNmBackColor = DefaultColor.BackColor;
        private string _notifyPartyAddrBackColor = DefaultColor.BackColor;
        private string _forwarderNmBackColor = DefaultColor.BackColor;
        private string _forwarderAddressBackColor = DefaultColor.BackColor;
        private string _hsCdBackColor = DefaultColor.BackColor;
        private string _quantityBackColor = DefaultColor.BackColor;
        private string _quantityUnitBackColor = DefaultColor.BackColor;
        private string _cargoWeightBackColor = DefaultColor.BackColor;
        private string _grossWeightBackColor = DefaultColor.BackColor;
        private string _measurementBackColor = DefaultColor.BackColor;
        private string _marksBackColor = DefaultColor.BackColor;
        private string _remarksBackColor = DefaultColor.BackColor;
        private string _containerNoBackColor = DefaultColor.BackColor;
        private string _containerSizeBackColor = DefaultColor.BackColor;
        private string _containerTypeBackColor = DefaultColor.BackColor;
        private string _seal1NoBackColor = DefaultColor.BackColor;
        private string _seal2NoBackColor = DefaultColor.BackColor;
        private string _seal3NoBackColor = DefaultColor.BackColor;
        private string _transportFromDateBackColor = DefaultColor.BackColor;
        private string _transportToDateBackColor = DefaultColor.BackColor;
        private string _transportFromDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _transportToDateTextColor = DefaultColor.DateEmptyTextColor;

        private Dictionary<string, string> serviceCodeMap = new()
        {
            { "51", "CY" },
            { "52", "CFS" },
            { "53", "DOOR" }
        };

        private bool IsCoastalTransport
        {
            get { return _bl.CoastalTransportFlg == 1; }
            set { _bl.CoastalTransportFlg = value ? 1 : 0; }
        }

        public enum FreightForm { F, E }

        protected override async Task OnInitializedAsync()
        {
            await SetUserInfomationAsync();
            await PageAccessValidator.ValidateAsync(_user, this);
            await InitializeAsync();
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        protected override async Task OnParametersSetAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnParametersSetAsync));

            try
            {
                _crudMode = CrudMode.Read;

                if (PortScheduleId <= 0)
                    return;
                _mstPortSchedule = await MstPortScheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
                _targetVessel = _msmVessels.SingleOrDefault(msmVessel => msmVessel.VesselCd == _mstPortSchedule.VesselCd);

                if (IsEditMode())
                {
                    _bl = await MstBlQueryService.FetchByBlIdAsync(BlId);
                    _existingCommodityNmJpn = _bl.CommodityNmJpn;
                    _editContainers = _bl.Containers;
                    _selectedPackage = _packageCds.FindByPackageCd(_bl.PackageCd);
                    _selectedPor = _msmPorts.FindByPortCd(_bl.Por);
                    _selectedPol = _msmPorts.FindByPortCd(_bl.Pol);
                    _editValueQuantityUnit = _bl.PackageCd ?? "";

                    if (_bl.TransportFrom != null)
                        _transportFromDateTextColor = DefaultColor.TextColor;

                    if (_bl.TransportTo != null)
                        _transportToDateTextColor = DefaultColor.TextColor;

                    if (_bl.ShippingCd is not null)
                        _shippingCdBackColor = _msmShippingLines.CreateBackColorAndTextColorForHtmlStyle(_bl.ShippingCd);

                    _ldServiceCd = serviceCodeMap.GetValueOrDefault(_bl.LdServiceCd ?? "");
                    _dsServiceCd = serviceCodeMap.GetValueOrDefault(_bl.DsServiceCd ?? "");
                }
                else
                {
                    //本船入港スケジュール情報の取得
                    _bl = new();
                    _bl.PortScheduleId = _mstPortSchedule.PortScheduleId;
                    _bl.VesselCd = _mstPortSchedule.VesselCd;
                    _bl.VesselNmJpn = _targetVessel.VesselNmJpn;
                    _bl.VoyageNo = _mstPortSchedule.ImpVoyageNo;
                    _bl.OperatorCd = _msmOperator.OperatorCd;
                    _bl.OperatorNmJpn = _msmOperator.OperatorNmJpn;
                }

                if (!string.IsNullOrWhiteSpace(_bl.HsCd))
                    _isCommodityNmJpnDisabled = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(OnParametersSetAsync));
        }

        public async Task FreightFormButton_OnChangeAsync(FreightForm freightForm)
        {
            Logger.WriteMethodStarted(_userName, nameof(FreightFormButton_OnChangeAsync));

            try
            {
                _bl.FreightformCd = freightForm.ToString();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(FreightFormButton_OnChangeAsync));
        }

        public void ShippingLineSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ShippingLineSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _bl.ShippingCd = e.Value.ToString();

                if (_bl.ShippingCd is not null)
                    _shippingCdBackColor = _msmShippingLines.CreateBackColorAndTextColorForHtmlStyle(_bl.ShippingCd);

                var selectedShippingLine = _msmShippingLines.FindByShippingCd(_bl.ShippingCd);
                if (selectedShippingLine != null) _bl.ShippingNmJpn = selectedShippingLine.ShippingNmJpn;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ShippingLineSelectBox_OnChange));
        }

        public void PorSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PorSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _bl.Por = e.Value.ToString();
                _selectedPor = _msmPorts.FindByPortCd(_bl.Por);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(PorSelectBox_OnChange));
        }

        public void PolSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PolSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _bl.Pol = e.Value.ToString();
                _selectedPol = _msmPorts.FindByPortCd(_bl.Pol);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(PolSelectBox_OnChange));
        }

        public void HsItemSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(HsItemSelectBox_OnChange));

            try
            {
                if (e == null)
                {
                    _isCommodityNmJpnDisabled = false;
                    return;
                }

                _bl.HsCd = e.Value.ToString();
                var selectedHsItem = _msmHsItems.FindByHsCd(_bl.HsCd);

                if (selectedHsItem != null)
                {
                    _bl.CommodityNmJpn = selectedHsItem.CommodityNmJpn;
                    _isCommodityNmJpnDisabled = true;
                }
                else
                {
                    _bl.CommodityNmJpn = "";
                    _isCommodityNmJpnDisabled = false;
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(HsItemSelectBox_OnChange));
        }

        public void QuantityUnitSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(QuantityUnitSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _bl.PackageCd = e.Value.ToString();
                _editValueQuantityUnit = e.Value.ToString();
                _selectedPackage = _packageCds.FindByPackageCd(_bl.PackageCd);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(QuantityUnitSelectBox_OnChange));
        }

        public async Task ContainerPlusButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerPlusButton_OnClickAsync));

            try
            {
                ValidateContainer();
                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                ValidateCheckDigit();
                await AddToContainerList();
            }
            catch (ArgumentException ex)
            {
                _showsContainerCheckDigitErrorModal = true;
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ContainerPlusButton_OnClickAsync));
        }

        public void ContainerMinusButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerMinusButton_OnClick));

            try
            {
                if (_selectedContainer != null)
                    _showsRemoveContainerCheckModal = true;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ContainerMinusButton_OnClick));
        }

        public async Task RemoveContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RemoveContainerButton_OnClickAsync));

            try
            {
                _editContainers.RemoveAll(mstContainer => mstContainer.ContainerNo == _selectedContainer.ContainerNo);
                await Task.Run(() => _showsRemoveContainerCheckModal = false);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(RemoveContainerButton_OnClickAsync));
        }

        public void ContainerListLine_RowClick(DataGridRowClickEventArgs<MstContainer> container)
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerListLine_RowClick));

            try
            {
                if (_selectedContainer.ContainerNo != container.Item.ContainerNo)
                    _selectedContainer = container.Item;
                else
                    _selectedContainer = new();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ContainerListLine_RowClick));
        }

        public async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));

            try
            {
                ValidateBl();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await Task.Run(() =>
                {
                    _showsConfirmationModal = true;
                    _crudMode = CrudMode.Create;
                });
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(SaveButton_OnClickAsync));
        }

        public async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));

            try
            {
                await SaveBlAndContainerAsync();

                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = true;
                });
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        public async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));

            try
            {
                await Task.Run(() =>
                {
                    _showsAttentionMessageModal = false;
                    _showsRemoveContainerCheckModal = false;
                    _showsConfirmationModal = false;
                    _showsErrorMessageModal = false;
                    _showsSavedMessageModal = false;
                });
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        public async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseSavedMessageModalButton_OnClickAsync));

            try
            {
                await Task.Run(() =>
                {
                    _showsAttentionMessageModal = false;
                    _showsRemoveContainerCheckModal = false;
                    _showsConfirmationModal = false;
                    _showsErrorMessageModal = false;
                    _showsSavedMessageModal = false;
                });
                await OnSaved!.InvokeAsync(BlId);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseSavedMessageModalButton_OnClickAsync));
        }

        public async ValueTask InitializeAsync()
        {
            _msmVessels = await MsmVesselQueryService.FetchAllAsync();
            _msmPorts = await MsmPortQueryService.FetchAllAsync();
            _msmHsItems = await MsmHsItemQueryService.FetchAllAsync();
            _msmShippingLines = await MsmShippingLineQueryService.FetchAllAsync();
            _msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_operatorCd);
            _dsServiceCds = await MsmCommonQueryService.FetchDsServiceCdsAsync();
            _packageCds = await MsmCommonQueryService.FetchPackageCdsAsync();
            _containerSizes = await MsmCommonQueryService.FetchContainerSizesAsync();
            _containerTypes = await MsmCommonQueryService.FetchContainerTypesAsync();
        }

        private bool IsEditMode()
        {
            return BlId > 0;
        }

        private void ValidateBl()
        {
            ResetBlAreaInputItemBackColor();
            _errorMessages.Clear();
            ValidateRequiredBlItems();
            ValidateOptionalBlItems();
        }

        private void ValidateRequiredBlItems()
        {
            if (string.IsNullOrWhiteSpace(_bl.ShippingCd))
            {
                _shippingCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「船社」を入力してください。");
            }

            if (string.IsNullOrWhiteSpace(_bl.BlNo))
            {
                _blNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「B/L No.」を入力してください。");
            }
            else if (!_bl.BlNo.MatchesBlNoFormat())
            {
                _blNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「B/L No.」は半角英数字（大文字、スペースを許可）35桁以下で入力してください。");
            }

            if (string.IsNullOrWhiteSpace(_bl.Pod))
            {
                _podBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「POD」を入力してください。");
            }
            else if (!_msmPorts.HasMsmPort(_bl.Pod))
            {
                _podBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「POD」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (string.IsNullOrWhiteSpace(_bl.FreightformCd))
            {
                _errorMessages.Add("実入輸入／空バン輸入が選択されていません。");
            }
        }

        private void ValidateOptionalBlItems()
        {
            if (!string.IsNullOrWhiteSpace(_bl.Por) && !_msmPorts.HasMsmPort(_bl.Por))
            {
                _porBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「荷受地」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!string.IsNullOrWhiteSpace(_bl.Pol) && !_msmPorts.HasMsmPort(_bl.Pol))
            {
                _polBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「POL」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!string.IsNullOrWhiteSpace(_bl.Pot) && !_msmPorts.HasMsmPort(_bl.Pot))
            {
                _potBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「T/S」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!string.IsNullOrWhiteSpace(_bl.FinalDestinationCd) && !_msmPorts.HasMsmPort(_bl.FinalDestinationCd))
            {
                _finalDestinationCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「仕向地」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!_bl.ShipperNm.MatchesShipperNmFormat())
            {
                _shipperNmBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「荷送人」は175文字以下で入力してください。");
            }

            if (!_bl.ShipperAddr.MatchesShipperAddrFormat())
            {
                _shipperAddrBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「荷送人住所」は200文字以下で入力してください。");
            }

            if (!_bl.ConsigneeNm.MatchesConsigneeNmFormat())
            {
                _consigneeNmBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「荷受人」は175文字以下で入力してください。");
            }

            if (!_bl.ConsigneeAddr.MatchesConsigneeAddrFormat())
            {
                _consigneeAddrBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「住所」は200文字以下で入力してください。");
            }

            if (!_bl.NotifyPartyNm.MatchesNotifyPartyNmFormat())
            {
                _notifyPartyNmBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「着荷通知先」は175文字以下で入力してください。");
            }

            if (!_bl.NotifyPartyAddr.MatchesNotifyPartyAddrFormat())
            {
                _notifyPartyAddrBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「着荷通知先住所」は200文字以下で入力してください。");
            }

            if (!_bl.ForwarderNm.MatchesForwarderNmFormat())
            {
                _forwarderNmBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「海貨名」は50文字以下で入力してください。");
            }

            if (!_bl.ForwarderAddress.MatchesForwarderAddressFormat())
            {
                _forwarderAddressBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「海貨連絡先」は100文字以下で入力してください。");
            }

            if (!_bl.Quantity.MatchesOptionalQuantityFormat())
            {
                _quantityBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「個数」は0以上999999999以下の整数(半角)で入力してください。");
            }

            //if (_bl.PackageCd == null)
            //{
            //    _packageCdBackColor = DefaultColor.ErrorColor;
            //    _errorMessages.Add("「単位」を選択してください。");
            //}

            if (_bl.CargoWeight != null && !_bl.CargoWeight.MatchesCargoWeight())
            {
                _cargoWeightBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「重量(C/W)」は0以上999999.999以下の整数(半角)で入力してください。");
            }

            if (_bl.Measurement != null && !_bl.Measurement.MatchesMeasurement())
            {
                _measurementBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「容積」は0以上999999.999以下の整数(半角)で入力してください。");
            }

            if (!_bl.MarkNo.MatchesMarkNoFormat())
            {
                _marksBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「記号番号」は半角英数字(大文字、スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)10桁以下で入力してください。");
            }

            if (!_bl.Remarks.MatchesRemarksFormat())
            {
                _remarksBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「リマーク」は100文字以下で入力してください。");
            }

            if (!_bl.GrossWeight.MatchesGrossWeightAndMeasurementFormat())
            {
                _grossWeightBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「総重量(G/W)」は1以上999999.999以下の整数(半角)で入力してください。");
            }
        }

        private void ValidateContainer()
        {
            ResetContainerAreaInputItemBackColor();
            _errorMessages.Clear();

            var sameContainerExists = _editContainers.Any(mstContainer => mstContainer.ContainerNo == _newMstContainer.ContainerNo);
            if (sameContainerExists)
            {
                _containerNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("既に同じコンテナNo．が存在します。");
                return;
            }

            if (!_newMstContainer.ContainerNo.MatchesContainerNoFormat())
            {
                _containerNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「コンテナNo.」は半角英数字（大文字を許可）14桁以下で入力してください。");
            }

            if (_newMstContainer.ContainerSize == null)
            {
                _containerSizeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「サイズ」を選択してください。");
            }

            if (_newMstContainer.ContainerType == null)
            {
                _containerTypeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「タイプ」を選択してください。");
            }

            //外部インベントリでは他港揚げデータの手入力が主で、シール番号はシステム上必須でもないので無効化
            //通常のMSとしては下記考慮は正しいためコメントアウトで残す
            //if (string.IsNullOrWhiteSpace(_newMstContainer.Seal1) && string.IsNullOrWhiteSpace(_newMstContainer.Seal2) && string.IsNullOrWhiteSpace(_newMstContainer.Seal3))
            //{
            //    _seal1NoBackColor = DefaultColor.ErrorColor;
            //    _errorMessages.Add("「Seal No.」は1つ以上入力する必要があります。");
            //}

            if (!_newMstContainer.Seal1.MatchesSealFormat())
            {
                _seal1NoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「SEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
            }

            if (!_newMstContainer.Seal2.MatchesSealFormat())
            {
                _seal2NoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「SEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
            }

            if (!_newMstContainer.Seal3.MatchesSealFormat())
            {
                _seal3NoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「SEAL」は半角英数字（大文字を許可）15桁以下で入力してください。");
            }
        }

        private void ValidateCheckDigit()
        {
            if (!_newMstContainer.ContainerNo.MatchesCheckDigitFormat())
                throw new ArgumentException();
        }

        private async ValueTask ContinueContainerRegistrationAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await AddToContainerList();
                StateHasChanged();
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask SaveBlAndContainerAsync()
        {
            _bl.LastUpdatedByCd = _userName;
            _bl.DsServiceCd = serviceCodeMap.FirstOrDefault(x => x.Value == _dsServiceCd).Key;
            _bl.LdServiceCd = serviceCodeMap.FirstOrDefault(x => x.Value == _ldServiceCd).Key;
            _bl.PackageCd = _editValueQuantityUnit;

            foreach (var container in _editContainers)
                container.LastUpdatedByCd = _userName;

            await BlSaveTransaction.MS003ExecuteAsync(_mstPortSchedule, _bl, _editContainers);
        }

        private async ValueTask AddToContainerList()
        {
            await AdjustInputContainerSizeAndTypeToMasterAsync();
            _editContainers.Add(_newMstContainer);
            ResetContainerAreaInputItem();
        }

        private async ValueTask AdjustInputContainerSizeAndTypeToMasterAsync()
        {
            var masterContainerData = await MsmContainerQueryService.FetchByContainerNoAsync(_newMstContainer);
            if (masterContainerData == null)
                return;

            _showsAttentionMessageModal = !(_newMstContainer.ContainerSize == masterContainerData.ContainerSizeCd
                && _newMstContainer.ContainerType == masterContainerData.ContainerTypeCd);

            _newMstContainer.ContainerSize = masterContainerData.ContainerSizeCd;
            _newMstContainer.ContainerType = masterContainerData.ContainerTypeCd;
        }

        private void ResetContainerAreaInputItem()
        {
            //sizeとtype以外は入力項目からクリアする
            _newMstContainer = _newMstContainer.Clone();
            _newMstContainer.ContainerNo = "";
            _newMstContainer.Seal1 = "";
            _newMstContainer.Seal2 = "";
            _newMstContainer.Seal3 = "";
        }

        private void ResetBlAreaInputItemBackColor()
        {
            _shippingCdBackColor = DefaultColor.BackColor;
            _blNoBackColor = DefaultColor.BackColor;
            _porBackColor = DefaultColor.BackColor;
            _polBackColor = DefaultColor.BackColor;
            _potBackColor = DefaultColor.BackColor;
            _podBackColor = DefaultColor.BackColor;
            _finalDestinationCdBackColor = DefaultColor.BackColor;
            _shipperNmBackColor = DefaultColor.BackColor;
            _shipperAddrBackColor = DefaultColor.BackColor;
            _consigneeNmBackColor = DefaultColor.BackColor;
            _consigneeAddrBackColor = DefaultColor.BackColor;
            _notifyPartyNmBackColor = DefaultColor.BackColor;
            _notifyPartyAddrBackColor = DefaultColor.BackColor;
            _forwarderNmBackColor = DefaultColor.BackColor;
            _forwarderAddressBackColor = DefaultColor.BackColor;
            _hsCdBackColor = DefaultColor.BackColor;
            _quantityBackColor = DefaultColor.BackColor;
            _quantityUnitBackColor = DefaultColor.BackColor;
            _cargoWeightBackColor = DefaultColor.BackColor;
            _grossWeightBackColor = DefaultColor.BackColor;
            _measurementBackColor = DefaultColor.BackColor;
            _marksBackColor = DefaultColor.BackColor;
            _remarksBackColor = DefaultColor.BackColor;
        }

        private void ResetContainerAreaInputItemBackColor()
        {
            _containerNoBackColor = DefaultColor.BackColor;
            _containerSizeBackColor = DefaultColor.BackColor;
            _containerTypeBackColor = DefaultColor.BackColor;
            _seal1NoBackColor = DefaultColor.BackColor;
            _seal2NoBackColor = DefaultColor.BackColor;
            _seal3NoBackColor = DefaultColor.BackColor;
        }

        private void ShowUnexpectedErrorMessageModal(Exception ex)
        {
            _errorMessages.Add("予期せぬ障害が発生しました。");
            _showsErrorMessageModal = true;
            Logger.WriteUnexpectedExceptionOccured(ex);
        }

        private string GetSelectedRowStyle(MstContainer container, int rowIndex)
        {
            return container == _selectedContainer ? ListStyle.Row.Selected : "";
        }

        private async Task DeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await CheckContainerExit(_mstPortSchedule, _editContainers);

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await Task.Run(() =>
                {
                    _showsConfirmationModal = true;
                    _crudMode = CrudMode.Delete;
                });
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CheckContainerExit(MstPortschedule mstPortSchedule, List<MstContainer> editContainers)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _errorMessages.Clear();

                var containerInfoIdList = _editContainers.CreateContainerInfoIdList();
                var isContainerExit = await MstContainerQueryService.FetchByPortscheduleIdAndContainerInfoIdsAndOperatorCdAsync(_mstPortSchedule, containerInfoIdList);

                if (isContainerExit)
                    _errorMessages.Add("コンテナ情報が存在するため、削除できません。");
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task YesForDeleteButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                await DeleteBlAndContainerAsync();

                await Task.Run(() =>
                {
                    _showsConfirmationModal = false;
                    _showsSavedMessageModal = true;
                });
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DeleteBlAndContainerAsync()
        {
            _bl.LastUpdatedByCd = _userName;

            foreach (var container in _editContainers)
                container.LastUpdatedByCd = _userName;

            await BlSaveTransaction.MS003DeleteAsync(_mstPortSchedule, _bl, _editContainers);
        }

        private async Task TransportFromDate_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _bl.TransportFrom = null;
                _transportFromDateBackColor = DefaultColor.BackColor;
                _transportFromDateTextColor = DefaultColor.DateEmptyTextColor;

                if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

                _errorMessages.Clear();

                DateTime tdyDate = DateTime.Now.Date;
                _bl.TransportFrom = Convert.ToDateTime(e.Value);
                _transportFromDateTextColor = DefaultColor.TextColor;

                if (tdyDate > _bl.TransportFrom)
                {
                    _errorMessages.Add("[運送開始予定日]は[システム年月日]以上でなければなりません。");
                    _transportFromDateBackColor = DefaultColor.ErrorColor;
                }

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task TransportFromTo_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _bl.TransportTo = null;
                _transportToDateBackColor = DefaultColor.BackColor;
                _transportToDateTextColor = DefaultColor.DateEmptyTextColor;

                if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

                _errorMessages.Clear();

                _bl.TransportTo = Convert.ToDateTime(e.Value);
                _transportToDateTextColor = DefaultColor.TextColor;

                if (_bl.TransportFrom > _bl.TransportTo)
                {
                    _errorMessages.Add("[運送期間終了予定日]は[運送期間開始予定日]以上でなければなりません。");
                    _transportToDateBackColor = DefaultColor.ErrorColor;
                }

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }
    }
}
