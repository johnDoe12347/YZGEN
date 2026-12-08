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

namespace MS_WEB.Pages.MS004
{
    public partial class MS004 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS004;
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
        public ILogger<MS004> Logger { get; set; } = null!;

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
        private List<string> _errorMessages = new();
        private MstPortschedule _mstPortSchedule = new();
        private List<MsmVessel> _msmVessels = new();
        private MsmVessel _targetVessel = new();
        private List<MsmPort> _msmPorts = new();
        private List<MsmHsItem> _msmHsItems = new();
        private List<MsmShippingLine> _msmShippingLines = new();
        private MsmShippingLine _selectedShippingLine = new();
        private MsmOperator _msmOperator = new();
        private List<MsmContainer> _msmContainers = new();
        private List<MsmCommon> _dsServiceCds = new();
        private List<MsmCommon> _packageCds = new();
        private List<MsmCommon> _containerSizes = new();
        private List<MsmCommon> _containerTypes = new();
        private List<MstPortschedule> _mstPortschedules = new();
        private List<MstPortschedule> _mstPortScheduleList = new();
        private MsmPort? _selectedPor = new();
        private MsmPort? _selectedPol = new();
        private MsmPort? _selectedFinalDestination = new();
        private MsmCommon? _selectedPackage = new();
        private MstBl _bl = new();
        private List<MstContainer> _editContainers = new();
        private MstContainer _newMstContainer = new();
        private MstContainer _selectedContainer = new();
        private List<MstContainer> _removeContainers = new();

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
        private string _packageCdBackColor = DefaultColor.BackColor;
        private string _cargoWeightBackColor = DefaultColor.BackColor;
        private string _measurementBackColor = DefaultColor.BackColor;
        private string _markNoBackColor = DefaultColor.BackColor;
        private string _remarksBackColor = DefaultColor.BackColor;
        private string _containerNoBackColor = DefaultColor.BackColor;
        private string _containerSizeBackColor = DefaultColor.BackColor;
        private string _containerTypeBackColor = DefaultColor.BackColor;
        private string _seal1NoBackColor = DefaultColor.BackColor;
        private string _seal2NoBackColor = DefaultColor.BackColor;
        private string _seal3NoBackColor = DefaultColor.BackColor;
        private string _oldSecondVesselCd = string.Empty;
        private string _oldSecondVoyageNo = string.Empty;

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
                if (PortScheduleId <= 0)
                    return;
                _mstPortSchedule = await MstPortScheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
                _targetVessel = _msmVessels.SingleOrDefault(msmVessel => msmVessel.VesselCd == _mstPortSchedule?.VesselCd);

                if (IsEditMode())
                {
                    _bl = await MstBlQueryService.FetchByBlIdAsync(BlId);
                    _bl.CargoWeight = _bl.CargoWeight is null ? null : (int)_bl.CargoWeight;
                    _editContainers = _bl.Containers;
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

                _oldSecondVesselCd = _bl.SecondVesselCd;
                _oldSecondVoyageNo = _bl.SecondVoyageNo;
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
                _selectedShippingLine = _msmShippingLines.FindByShippingCd(_bl.ShippingCd);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ShippingLineSelectBox_OnChange));
        }

        public string SetShippingLineSelectBoxColor()
        {
            var shippingBackColor = $"background-color: {_shippingCdBackColor};";

            if (_bl.ShippingCd is not null)
                shippingBackColor = _msmShippingLines.CreateBackColorAndTextColorForHtmlStyle(_bl.ShippingCd);

            return shippingBackColor;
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

        public void FinalDestinationSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(FinalDestinationSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _bl.FinalDestinationCd = e.Value.ToString();
                _selectedFinalDestination = _msmPorts.FindByPortCd(_bl.FinalDestinationCd);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(FinalDestinationSelectBox_OnChange));
        }

        public void HsItemSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(HsItemSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _bl.HsCd = e.Value.ToString();
                var selectedHsItem = _msmHsItems.FindByHsCd(_bl.HsCd);
                if (selectedHsItem != null) _bl.CommodityNmJpn = selectedHsItem.CommodityNmJpn;
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(HsItemSelectBox_OnChange));
        }

        public void PackageSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PackageSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _bl.PackageCd = e.Value.ToString();
                _selectedPackage = _packageCds.FindByPackageCd(_bl.PackageCd);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(PackageSelectBox_OnChange));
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

                await Task.Run(() => _showsConfirmationModal = true);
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
                await OnSaved!.InvokeAsync(BlId);
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        public async ValueTask InitializeAsync()
        {
            _msmVessels = await MsmVesselQueryService.FetchAllAsync();
            _msmPorts = await MsmPortQueryService.FetchByPortOfCallFlgAsync();
            _msmHsItems = await MsmHsItemQueryService.FetchAllAsync();
            _msmShippingLines = await MsmShippingLineQueryService.FetchAllAsync();
            _msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_operatorCd);
            _msmContainers = await MsmContainerQueryService.FetchAllAsync();
            _dsServiceCds = await MsmCommonQueryService.FetchDsServiceCdsAsync();
            _packageCds = await MsmCommonQueryService.FetchPackageCdsAsync();
            _containerSizes = await MsmCommonQueryService.FetchContainerSizesAsync();
            _containerTypes = await MsmCommonQueryService.FetchContainerTypesAsync();
            _mstPortScheduleList = await MstPortScheduleQueryService.FetchPortScheduleAsync();
            _mstPortschedules = _mstPortScheduleList.DistinctBy(x => x.VesselCd).ToList();

            var portSchdedule = new MstPortschedule()
            {
                VesselCd = "指定なし",
            };

            _mstPortschedules.Insert(0, portSchdedule);

            await LoadEditBlAsync();
        }

        private bool IsEditMode()
        {
            return BlId > 0;
        }

        private void ValidateBl()
        {
            ResetBlAreaInputItemBackColor();
            _errorMessages.Clear();

            if (_bl.ShippingCd == null)
            {
                _shippingCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「船社」を選択してください。");
            }

            if (!_bl.BlNo.MatchesBlNoFormat())
            {
                _blNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「B/L No.」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)35文字以下で入力してください。");
            }

            if (!String.IsNullOrWhiteSpace(_bl.Por) && !_msmPorts.HasMsmPort(_bl.Por))
            {
                _porBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「荷受地」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (String.IsNullOrWhiteSpace(_bl.Pol) || !_msmPorts.HasMsmPort(_bl.Pol))
            {
                _polBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「POL」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!String.IsNullOrWhiteSpace(_bl.Pot) && !_msmPorts.HasMsmPort(_bl.Pot))
            {
                _potBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「T/S」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (String.IsNullOrWhiteSpace(_bl.Pod) || !_msmPorts.HasMsmPort(_bl.Pod))
            {
                _podBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「POD」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!String.IsNullOrWhiteSpace(_bl.FinalDestinationCd) && !_msmPorts.HasMsmPort(_bl.FinalDestinationCd))
            {
                _finalDestinationCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「仕向地」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!_bl.ShipperNm.MatchesShipperNmFormat())
            {
                _shipperNmBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「荷送人」は50文字以下で入力してください。");
            }

            if (!_bl.ShipperAddr.MatchesShipperAddrFormat())
            {
                _shipperAddrBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「荷送人住所」は175文字以下で入力してください。");
            }

            if (!_bl.ConsigneeNm.MatchesConsigneeNmFormat())
            {
                _consigneeNmBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「荷受人」は50文字以下で入力してください。");
            }

            if (!_bl.ConsigneeAddr.MatchesConsigneeAddrFormat())
            {
                _consigneeAddrBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「住所」は175文字以下で入力してください。");
            }

            if (!_bl.NotifyPartyNm.MatchesNotifyPartyNmFormat())
            {
                _notifyPartyNmBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「着荷通知先」は50文字以下で入力してください。");
            }

            if (!_bl.NotifyPartyAddr.MatchesNotifyPartyAddrFormat())
            {
                _notifyPartyAddrBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「着荷通知先住所」は175文字以下で入力してください。");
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

            if (!_bl.Quantity.MatchesQuantityFormat())
            {
                _quantityBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「個数」は0以上9999999999以下の整数(半角)で入力してください。");
            }

            //if (_bl.PackageCd == null)
            //{
            //    _packageCdBackColor = DefaultColor.ErrorColor;
            //    _errorMessages.Add("「単位」を選択してください。");
            //}

            if (!_bl.CargoWeight.MatchesCargoWeightFormat())
            {
                _cargoWeightBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「重量(C/W)」は1以上999999以下の整数(半角)で入力してください。");
            }

            if (!_bl.Measurement.MatchesMeasurementFormat())
            {
                _measurementBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「容積」は0以上99999以下の整数(半角)で入力してください。");
            }

            if (!_bl.MarkNo.MatchesMarkNoFormat())
            {
                _markNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「記号番号」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)10文字以下で入力してください。");
            }

            if (!_bl.Remarks.MatchesRemarksFormat())
            {
                _remarksBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「リマーク」は100文字以下で入力してください。");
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
                _errorMessages.Add(" 「コンテナNo.」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)14文字以下で入力してください。");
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
                _errorMessages.Add("「Seal No.」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");
            }

            if (!_newMstContainer.Seal2.MatchesSealFormat())
            {
                _seal2NoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「Seal No.」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");
            }

            if (!_newMstContainer.Seal3.MatchesSealFormat())
            {
                _seal3NoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「Seal No.」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可)15文字以下で入力してください。");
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

            foreach (var container in _editContainers)
                container.LastUpdatedByCd = _userName;

            await BlSaveTransaction.ExecuteAsync(_mstPortSchedule, _bl, _editContainers, _oldSecondVesselCd, _oldSecondVoyageNo);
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
            _packageCdBackColor = DefaultColor.BackColor;
            _cargoWeightBackColor = DefaultColor.BackColor;
            _measurementBackColor = DefaultColor.BackColor;
            _markNoBackColor = DefaultColor.BackColor;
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

        public async void SecondVesselCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SecondVesselCdSelectBox_OnChange));

            try
            {
                if (e == null) return;

                if (e.Value.ToString() == "指定なし")
                {
                    _bl.SecondVesselCd = string.Empty;
                    _bl.SecondVoyageNo = string.Empty;
                }
                else
                {
                    _bl.SecondVesselCd = e.Value.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowUnexpectedErrorMessageModal(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(SecondVesselCdSelectBox_OnChange));
        }

        public string ShowNoData()
        {
            return "指定なし";
        }

        private List<MstPortschedule> SelectSecondVoyageNos(List<MstPortschedule> mstPortScheduleList)
        {
            return mstPortScheduleList.FindBySecondVesselCd(_bl.SecondVesselCd);
        }

        private bool IsAllFreightFormE()
        {
            return _editContainers.All(container => container.FreightformCd == "E");
        }

        private async ValueTask LoadEditBlAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadEditBlAsync));
            try
            {
                _mstPortSchedule = await MstPortScheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortScheduleId, _operatorCd);
                _targetVessel = _msmVessels.SingleOrDefault(msmVessel => msmVessel.VesselCd == _mstPortSchedule?.VesselCd) ?? new();

                if (IsEditMode())
                    await LoadCurrentBlAsync();
                else
                    SetNewBl();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadEditBlAsync));
        }

        private void SetNewBl()
        {
            _bl = new()
            {
                PortScheduleId = PortScheduleId,
                OperatorCd = _operatorCd,
            };
        }

        private async ValueTask LoadCurrentBlAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentBlAsync));
            try
            {
                _bl = await MstBlQueryService.FetchByBlIdAndOperatorAsync(BlId, _operatorCd)
                ?? new()
                {
                    PortScheduleId = PortScheduleId,
                    OperatorCd = _operatorCd,
                };

                _selectedShippingLine = _msmShippingLines.SingleOrDefault(msmShippingLine => msmShippingLine.ShippingCd == _bl.ShippingCd) ?? new();
                _selectedPor = _msmPorts.SingleOrDefault(msmPort => msmPort.PortCd == _bl.Por) ?? new();
                _selectedPol = _msmPorts.SingleOrDefault(msmPort => msmPort.PortCd == _bl.Pol) ?? new();
                _selectedFinalDestination = _msmPorts.SingleOrDefault(msmPort => msmPort.PortCd == _bl.FinalDestinationCd) ?? new();
                _selectedPackage = _packageCds.SingleOrDefault(msmCommon => msmCommon.CommonCd == _bl.PackageCd) ?? new();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentBlAsync));
        }
    }
}