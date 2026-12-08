using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using System.Reflection.Metadata;
using System.Text;
using MS_WEB.Shared;
using System.Linq.Dynamic.Core;
using Microsoft.AspNetCore.Components.Forms;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;
using MudBlazor;
using MS_WEB.Data.Link;
using Microsoft.AspNetCore.Components.Web;

namespace MS_WEB.Pages.MS017
{
    public partial class MS017 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS017;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IMstBookingQueryService MstBookingQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmPortQueryService MsmPortQueryService { get; set; } = null!;
        [Inject]
        public IMsmHsItemQueryService MsmHsItemQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortscheduleQueryService { get; set; } = null!;
        [Inject]
        public IMstContainerQueryService MstContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerQueryService MsmContainerQueryService { get; set; } = null!;
        [Inject]
        public IMsmImdgUnQueryService MsmImdgUnQueryService { get; set; } = null!;
        [Inject]
        public IMsmTerminalQueryService MsmTerminalQueryService { get; set; } = null!;
        [Inject]
        public IBookingSaveTransactionService BookingSaveTransactionService { get; set; } = null!;
        [Inject]
        public IMstPermissionQueryService MstPermissionQueryService { get; set; } = null!;
        [Inject]
        public IYotWorkResultQueryService YotWorkResultQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMsmContainerCommandService MsmContainerCommandService { get; set; } = null!;
        [Inject]
        public IToscsvYardmapQueryService ToscsvYardmapQueryService { get; set; } = null!;
        [Inject]
        public IMsmDrayQueryService MsmDrayQueryService { get; set; } = null!;
        [Inject]
        public IMsmNaccsTypeChangeQueryService MsmNaccsTypeChangeQueryService { get; set; } = null!;
        [Inject]
        public FileDownloader FileDownloader { get; set; } = null!;
        [Inject]
        public ILogger<MS017> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;

        private IMS017ExcelReader _excelReader = new MS017ExcelReader();
        private IMs017ExcelWriter _excelWriter = new Ms017ExcelWriter();

        [Parameter]
        public int PortscheduleId { get; set; } = 0;
        [Parameter]
        public int? BookingId { get; set; }
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        #region
        private List<MsmVessel> _msmVesselsList = new();
        private List<MsmShippingLine> _msmShippingLinesList = new();
        private List<MsmPort> _msmPortsList = new();
        private List<MsmCommon> _serviceTypesList = new();
        private List<MsmHsItem> _msmHsItemList = new();
        private List<MsmCommon> _packingStylesList = new();
        private List<MsmCommon> _containerSizesList = new();
        private List<MsmCommon> _containerTypesList = new();
        private List<MsmCommon> _containerHeightsList = new();
        private List<MsmCommon> _containerWeightsList = new();
        private List<MsmImdgUn> _imdgUnsList = new();
        private List<MsmCommon> _containerGradesList = new();
        private List<MsmCommon> _specialRemarkCdsList = new();
        private List<MsmCommon> _ventilationStatusList = new();
        private List<MsmCommon> _editValuePackageCd = new();
        private List<MsmTerminal> _msmTerminalsList = new();
        private List<MstContainer> _bookingContainerList = new();
        private List<ContainerOrder> _containerOrderList = new();
        private List<ContainerDetail> _containerDetailsList = new();
        private List<ContainerInformation> _containerInformationList = new List<ContainerInformation>();
        private List<ContainerInformation> _SelectedContainerInformationList = new List<ContainerInformation>();
        private List<ContainerInformation> _notPerfetchContainerInformationList = new List<ContainerInformation>();
        private List<ContainerOrder> _selectedContainerOrdersList = new();
        private List<ContainerDetail> _selectedContainerDetailsList = new();
        private List<ToscsvYardmap> _yardLocationList = new();
        private List<MsmDray> _drayList = new();
        private List<ContainerDetail> _targetBookingContainerList = new();
        private List<ContainerDetail> _tempTargetBookingContainerList = new();
        private List<string> _errorMessagesList = new();
        private List<string> _invalidFormatContainerNoList = new();
        private List<string> _notExitContainerNoList = new();

        private User _user = new();
        private MsmOperator _msmOperator = new();
        private MstPortschedule _mstPortschedule = new();
        private MstBooking _beforeMstBooking = new();
        private MsmVessel _selectedVessel = new();
        private MsmShippingLine _selectedShippingLine = new();
        private MsmPort _selectedPor = new();
        private MsmPort _selectedPol = new();
        private MsmPort _selectedPot = new();
        private MsmPort _selectedPod = new();
        private MsmPort _selectedFinalDestinationCd = new();
        private MsmHsItem _selectedHsItem = new();
        private MsmPort _selectedCarrierJp = new();
        private MsmCommon? _selectedPackage = new();
        private MsmTerminal _selectedTerminal = new();
        private MsmTerminal _chooseTerminal = new();

        private const int MAXINT_BOOKING_NO = 35;
        private const int MAXINT_FORWARDER_NM = 50;
        private const int MAXINT_FORWARDER_ADDRESS = 100;
        private const int MAXINT_CONSIGNEE_NM = 175;
        private const int MAXINT_REMARKS = 100;
        private const string COLORCODE_BLACK = "#000000";
        private const string COLORCODE_WHITE = "#ffffff";
        private const string PLACEHOLDER_COMBO = "選択してください";
        private const string PLACEHOLDER_SETTING_COMBO = "指定なし";
        private string _bookingNoBackColor = DefaultColor.BackColor;
        private string _shippingLineBackColor = DefaultColor.BackColor;
        private string _podBackColor = DefaultColor.BackColor;
        private string _forwarderNmBackColor = DefaultColor.BackColor;
        private string _forwarderAddressBackColor = DefaultColor.BackColor;
        private string _consigneeNmBackColor = DefaultColor.BackColor;
        private string _remarksBackColor = DefaultColor.BackColor;
        private string _porBackColor = DefaultColor.BackColor;
        private string _polBackColor = DefaultColor.BackColor;
        private string _potBackColor = DefaultColor.BackColor;
        private string _selectVentOpenRateBackColor = DefaultColor.BackColor;
        private string _selectAmountOfVentilationBackColor = DefaultColor.BackColor;
        private string _userName = "";
        private string _operatorCd = "";   //★
        private string _inputContainerNo;
        private string _inputContainerSize;
        private string _inputContainerType;
        private string _inputContainerNoBackColor;
        private string _inputContainerSizeBackColor;
        private string _inputContainerTypeBackColor;
        private string _editValueVoyageNo = "";
        private string _editValueBookingNo = "";
        private string _selectValueDsServiceCd = "";
        private string _selectValueLdServiceCd = "";
        private string _selectValuePackageCd = "";
        private string _editValueForwarderNm = "";
        private string _editValueForwarderAddress = "";
        private string _editValueShipperNm = "";
        private string _editValueRemarks = "";
        private string _editValueRemarksAdd = "";
        private string _editValueContainerRemarks = "";
        private string _selectValueContainerSize = "";
        private string _selectValueContainerType = "";
        private string _selectValueContainerHeight = "";
        private string _selectValueFreightformCd = "";
        private string _containerNo = "";
        private string _selectValueDangerImdg1 = "";
        private string _selectValueDangerImdg2 = "";
        private string _selectValueDangerImdg3 = "";
        private string _selectValueDangerImdg4 = "";
        private string _selectValueDangerImdg5 = "";
        private string _selectValueDangerImdg6 = "";
        private string _selectValueDangerImdg7 = "";
        private string _selectValueDangerImdg8 = "";
        private string _selectValueDangerImdg9 = "";
        private string _selectValueDangerImdg10 = "";
        private string _selectValueRankCd = "";
        private string _selectValueDangerUn1 = "";
        private string _selectValueDangerUn2 = "";
        private string _selectValueDangerUn3 = "";
        private string _selectValueDangerUn4 = "";
        private string _selectValueDangerUn5 = "";
        private string _selectValueDangerUn6 = "";
        private string _selectValueDangerUn7 = "";
        private string _selectValueDangerUn8 = "";
        private string _selectValueDangerUn9 = "";
        private string _selectValueDangerUn10 = "";
        private string _selectValueSpecialRemarksCd = "";
        private string _editValueSetReeferTemp = "";
        private string _editValueCarrierJp = "";
        private string _editValueMovement = "";
        private string _fileName = "";
        private string _editValueShipperAddress = "";
        private string _editValueConsigneeNm = "";
        private string _editValueConsigneeAddress = "";
        private string _editValueShippingEng = "";
        private string _editValueCargoWeightUnit = "";
        private string _selectValueInputContainerSize = "";
        private string _selectValueInputContainerType = "";
        private string? _editAmountOfVentilation;
        private string _selectValueStowReqCd = "";
        private string? _editValueCyOpenDt;
        private string? _editValueCyCutDt;
        private string _containerSizeBackColor = DefaultColor.BackColor;
        private string _containerTypeBackColor = DefaultColor.BackColor;
        private string _gateInDateBackColor = DefaultColor.BackColor;
        private string _gateInTimeBackColor = DefaultColor.BackColor;
        private string _gateInDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _gateInTimeTextColor = DefaultColor.DateEmptyTextColor;
        private string _editValuePickDtTextColor = DefaultColor.DateEmptyTextColor;
        private string _editValuePreEmplacementDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _selectGrossWeightBackColor = DefaultColor.BackColor;
        private string _quantityBackColor = DefaultColor.BackColor;
        private string _cargoWeightBackColor = DefaultColor.BackColor;
        private string _measurementBackColor = DefaultColor.BackColor;
        private string _inputSetReeferTempBackColor = DefaultColor.BackColor;
        private string _selectValueContainerNoBacking = "";

        private string _selectValueContainerNo
        {
            get => _selectValueContainerNoBacking;
            set
            {
                var upper = value?.ToUpperInvariant() ?? "";
                if (_selectValueContainerNoBacking != upper)
                {
                    _selectValueContainerNoBacking = upper;
                }
            }
        }

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _showsExportEmptyContainer = false;
        private bool _showsContainerCheckDigitErrorModal = false;
        private bool _showsRemoveContainerCheckModal = false;
        private bool _showsContainerSavedMessageModal = false;
        private bool? _selectValueCyoOrCyaFlg = false;
        private bool? _selectValueOnceLandFlg = false;
        private bool? _selectValueCoastalTransportFlg = false;
        private bool? _selectValuePrecool = false;
        private bool? _selectValueAsDryFlg = false;
        private bool _isCommodityNmJpnDisabled = false;
        private bool _exportEmptyContainerBtnDisabled = true;
        private bool _containerUpdateBtnDisabled = true;
        private bool _isExportEmptyContainerError = false;
        private bool _isContainerCheckDigitOnly = false;

        private int? _editValueOverTop;
        private int? _selectVentOpenRate;
        private int? _editValueOverLengthFront;
        private int? _editValueOverLengthAfter;
        private int? _editValueOverWideLeft;
        private int? _editValueOverWideRight;
        private int _editContainerCount = 0;
        private int? _selectValueSetReeferUnit;
        private int _stowReqCd = 0;
        private int? _editValueQuantity;
        private int? _ventilationOpeningDiv;

        private DateTime? _editValuePickDt;
        private DateTime? _editValuePreEmplacementDate;
        private DateTime? _gateInDateTime;
        private DateTime? _gateInDate;
        private DateTime? _gateInTime;

        private decimal? _selectGrossWeight;
        private decimal? _editValueCargoWeight;

        private ElementReference _focusErrorModalOkButton;
        #endregion

        protected override async Task OnInitializedAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(OnInitializedAsync));
            try
            {
                await SetUserInfomationAsync();
                await PageAccessValidator.ValidateAsync(_user, this);
                await InitializeAsync();
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnInitializedAsync));
        }

        #region event
        internal async void VesselCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VesselCdSelectBox_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;
                _selectedVessel = _msmVesselsList.FindByVesselCd(value);
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(VesselCdSelectBox_OnChange));
        }

        private async Task GateInDate_OnChangeAsync(ChangeEventArgs e)
        {
            _gateInDateTextColor = DefaultColor.DateEmptyTextColor;
            _gateInDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _gateInDate = Convert.ToDateTime(e.Value);
            _gateInDateTextColor = DefaultColor.TextColor;
        }

        private async Task GateInTime_OnChangeAsync(ChangeEventArgs e)
        {
            _gateInTimeTextColor = DefaultColor.DateEmptyTextColor;
            _gateInTime = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _gateInTime = Convert.ToDateTime(e.Value);
            _gateInTimeTextColor = DefaultColor.TextColor;
        }

        private async Task PickDate_OnChangeAsync(ChangeEventArgs e)
        {
            _editValuePickDtTextColor = DefaultColor.DateEmptyTextColor;
            _editValuePickDt = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _editValuePickDt = Convert.ToDateTime(e.Value);
            _editValuePickDtTextColor = DefaultColor.TextColor;
        }

        private async Task PreEmplacementDate_OnChangeAsync(ChangeEventArgs e)
        {
            _editValuePreEmplacementDateTextColor = DefaultColor.DateEmptyTextColor;
            _editValuePreEmplacementDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _editValuePreEmplacementDate = Convert.ToDateTime(e.Value);
            _editValuePreEmplacementDateTextColor = DefaultColor.TextColor;
        }

        internal void ShippingCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ShippingCdSelectBox_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;
                _selectedShippingLine = _msmShippingLinesList.FindByShippingCd(value);

                if (string.IsNullOrWhiteSpace(_selectedShippingLine.ShippingCd))
                    _selectedShippingLine.ShippingCd = value;
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShippingCdSelectBox_OnChange));
        }

        internal void PorSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PorSelectBox_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;

                _selectedPor = _msmPortsList.FindByPortCd(value);

                if (string.IsNullOrWhiteSpace(_selectedPor.PortCd))
                    _selectedPor.PortCd = value;
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PorSelectBox_OnChange));
        }

        internal void PolSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PolSelectBox_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;
                _selectedPol = _msmPortsList.FindByPortCd(value);

                if (string.IsNullOrWhiteSpace(_selectedPol.PortCd))
                    _selectedPol.PortCd = value;
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PolSelectBox_OnChange));
        }

        internal void PotSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PotSelectBox_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;
                _selectedPot = _msmPortsList.FindByPortCd(value);

                if (string.IsNullOrWhiteSpace(_selectedPot.PortCd))
                    _selectedPot.PortCd = value;
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PotSelectBox_OnChange));
        }

        internal void PodSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PodSelectBox_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;
                var portCd = value.ToUpper();

                _selectedPod = _msmPortsList.FindByPortCd(portCd);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PodSelectBox_OnChange));
        }

        internal void FinalDestinationCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(FinalDestinationCdSelectBox_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;
                var portCd = value.ToUpper();

                _selectedFinalDestinationCd = _msmPortsList.FindByPortCd(portCd);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FinalDestinationCdSelectBox_OnChange));
        }

        internal void HsCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(HsCdSelectBox_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;
                _selectedHsItem = _msmHsItemList.FindByHsCd(value) ?? new();

                if (!string.IsNullOrWhiteSpace(_selectedHsItem.HsCd))
                    _isCommodityNmJpnDisabled = true;
                else
                    _isCommodityNmJpnDisabled = false;
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(HsCdSelectBox_OnChange));
        }

        internal void CarrierJpSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PodSelectBox_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;
                _selectedCarrierJp = _msmPortsList.FindByPortCd(value);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PodSelectBox_OnChange));
        }

        private void ContainerOrdersTable_RowClick(DataGridRowClickEventArgs<ContainerOrder> selectRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerOrdersTable_RowClick));
            try
            {
                ContainerOrder previousItem = _selectedContainerOrdersList.FirstOrDefault();

                if (selectRow.Item != null && selectRow.Item.Equals(previousItem))
                {
                    _selectedContainerOrdersList.Clear();
                }
                else
                {
                    _selectedContainerOrdersList.Clear();
                    _selectedContainerOrdersList.Add(selectRow.Item);
                }

                _selectValueInputContainerSize = selectRow.Item.ContainerSize;
                _selectValueInputContainerType = selectRow.Item.ContainerType;
                _selectValueContainerSize = selectRow.Item.ContainerSize;
                _selectValueContainerType = selectRow.Item.ContainerType;
                _editContainerCount = selectRow.Item.Count;
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ContainerOrdersTable_RowClick));
        }

        internal async void BtnPlus_OnClick(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnPlus_OnClick));
            try
            {
                if (_editContainerCount < 0) return;

                ValidatePlusContainer();
                if (_errorMessagesList.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                var containerFoundIndex = _containerOrderList.FindIndex(x => x.ContainerSize == _selectValueInputContainerSize && x.ContainerType == _selectValueInputContainerType);

                if (containerFoundIndex >= 0)
                {
                    _containerOrderList[containerFoundIndex].ContainerSize = _selectValueInputContainerSize;
                    _containerOrderList[containerFoundIndex].ContainerType = _selectValueInputContainerType;
                    _containerOrderList[containerFoundIndex].RankCd = _selectValueRankCd;
                    _containerOrderList[containerFoundIndex].Src = _selectValueSpecialRemarksCd;
                    _containerOrderList[containerFoundIndex].Count += _editContainerCount;
                }
                else
                {
                    var containerOder = new ContainerOrder();
                    containerOder.ContainerSize = _selectValueInputContainerSize;
                    containerOder.ContainerType = _selectValueInputContainerType;
                    containerOder.RankCd = _selectValueRankCd;
                    containerOder.Src = _selectValueSpecialRemarksCd;
                    containerOder.Count = _editContainerCount;
                    _containerOrderList.Add(containerOder);
                }

                DisplayOrder();

                for (int i = 0; i < _editContainerCount; i++)
                {
                    _containerDetailsList.Add(new ContainerDetail
                    {
                        ContainerSize = _selectValueInputContainerSize,
                        ContainerType = _selectValueInputContainerType,
                        RankCd = _selectValueRankCd,
                        SpecialRemarksCd = _selectValueSpecialRemarksCd,
                        FreightformCd = _selectValueFreightformCd,
                        //PickDt = _editValuePickDt,
                        //PickupPlaceCd = _selectedTerminal?.TerminalCd,
                        //PickupPlaceNm = _selectedTerminal?.TerminalNmJpn,
                        //AsDryFlg = Convert.ToInt32(_selectValueAsDryFlg),
                        //Movement = _editValueMovement,
                        //ReturnPlaceCd = _chooseTerminal?.TerminalCd,
                        //ReturnPlaceNm = _chooseTerminal?.TerminalNmJpn,
                        //PreEmplacementDate = _editValuePreEmplacementDate,
                    });
                }
                DisplayContainerOrder();

                _editContainerCount = 0;
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnPlus_OnClick));
        }

        private void DisplayOrder()
        {
            _containerOrderList = _containerOrderList.OrderBy(x => x.ContainerSize)
                     .ThenBy(x => x.ContainerType)
                     .ToList();
        }

        private async Task BtnOK_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnOK_OnClickAsync));
            try
            {
                _selectGrossWeightBackColor = DefaultColor.BackColor;
                _selectVentOpenRateBackColor = DefaultColor.BackColor;
                _selectAmountOfVentilationBackColor = DefaultColor.BackColor;
                _inputSetReeferTempBackColor = DefaultColor.BackColor;

                if (_containerDetailsList.SingleOrDefault(c => c.Editing) is not ContainerDetail editContainerDetail) return;

                if (!_selectValueContainerNo.MatchesContainerNoFormat())
                {
                    _showsErrorMessageModal = true;
                    _errorMessagesList.Add("「コンテナNO」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)14文字以下で設定してください。");
                    Logger.WriteMethodFinished(_userName, nameof(BtnOK_OnClickAsync));
                    return;
                }

                if (!_selectGrossWeight.MatchesGrossWeightFormat())
                {
                    _selectGrossWeightBackColor = DefaultColor.ErrorColor;
                    _errorMessagesList.Add("「G/W」は0以上99999.999以下の整数(半角)で入力してください。");
                    _showsErrorMessageModal = true;
                    return;
                }

                if (!_editValueSetReeferTemp.MatchesReeferTempFormat())
                {
                    _errorMessagesList.Add("「設定温度」は-99.9以上99.9以下の数値(半角、小数点以下第1位まで)で入力してください。");
                    _inputSetReeferTempBackColor = DefaultColor.ErrorColor;
                    _showsErrorMessageModal = true;
                    return;
                }

                if (_selectVentOpenRate.HasValue && !string.IsNullOrEmpty(_editAmountOfVentilation))
                {
                    _selectVentOpenRateBackColor = DefaultColor.ErrorColor;
                    _selectAmountOfVentilationBackColor = DefaultColor.ErrorColor;
                    _errorMessagesList.Add("「開度」と「換気量」はどちらか一方のみを入力してください。");
                    _showsErrorMessageModal = true;
                    return;
                }

                if (!_selectVentOpenRate.MatchesVentOpenRateFormat())
                {
                    _errorMessagesList.Add("「開度」は0以上100以下の数値(半角、小数点以下第1位まで)で入力してください。");
                    _selectVentOpenRateBackColor = DefaultColor.ErrorColor;
                    _showsErrorMessageModal = true;
                    return;
                }

                if (!_editAmountOfVentilation.MatchesAmountOfVentilationFormat())
                {
                    _errorMessagesList.Add("「換気量」は0以上9999以下の整数(半角)で入力してください。");
                    _selectAmountOfVentilationBackColor = DefaultColor.ErrorColor;
                    _showsErrorMessageModal = true;
                    return;
                }

                _containerNo = _selectValueContainerNo;

                var sameContainer = _selectedContainerDetailsList.Any(c => c.ContainerNo == _containerNo);

                if (!sameContainer)
                {
                    var hasContainer = _containerDetailsList.Any(c => c.ContainerNo == _containerNo);

                    if (hasContainer)
                    {
                        _showsErrorMessageModal = true;
                        _errorMessagesList.Add("同じコンテナNoが存在します。");
                        Logger.WriteMethodFinished(_userName, nameof(BtnOK_OnClickAsync));
                        return;
                    }
                }

                var sameVesselList = await MstContainerQueryService.FetchExportVesselAsync(PortscheduleId, _user.OperatorCode.Value);
                sameVesselList.RemoveAll(x => x.ContainerNo != _containerNo);
                sameVesselList.RemoveAll(x => x.BookingId == BookingId && x.ContainerNo == _containerNo);
                if (sameVesselList.Count > 0)
                {
                    _showsErrorMessageModal = true;
                    _errorMessagesList.Add("同じコンテナNoが別Bookingに存在します。");
                    Logger.WriteMethodFinished(_userName, nameof(BtnOK_OnClickAsync));
                    return;
                }

                var minVentOpenRate = 0;
                var maxVentOpenRate = 100;
                if (_selectVentOpenRate < minVentOpenRate || _selectVentOpenRate > maxVentOpenRate)
                {
                    _showsErrorMessageModal = true;
                    _errorMessagesList.Add("ベンチレーションは整数の値（0～100）で入力してください。");
                    Logger.WriteMethodFinished(_userName, nameof(BtnOK_OnClickAsync));
                    return;
                }

                if (await ExistsWorkResultAsync(editContainerDetail))
                {
                    _showsErrorMessageModal = true;
                    Logger.WriteMethodFinished(_userName, nameof(BtnOK_OnClickAsync));
                    return;
                }

                ValidateCheckDigit(_containerNo);
                await ValidateContainerAsync(editContainerDetail, _containerNo);

                if (_errorMessagesList.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                await ModifyEditBookingDetail(editContainerDetail, _containerNo);
                DisplayContainerOrder();
                DisplayContainerCount();
                await InvokeAsync(StateHasChanged);
            }
            catch (ArgumentException ex)
            {
                _showsContainerCheckDigitErrorModal = true;
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnOK_OnClickAsync));
        }

        private void DisplayContainerOrder()
        {
            _containerDetailsList = _containerDetailsList
                .OrderBy(x => x.VanInSeqNumber == null)
                .ToList();

            var seqAndContainerExistList = _containerDetailsList
                .Where(c => !string.IsNullOrWhiteSpace(c.VanInSeq))
                .OrderBy(x => x.VanInSeqNumber)
                .ToList();

            var notSeqAndContainerExistList = _containerDetailsList
                .Where(c => string.IsNullOrWhiteSpace(c.VanInSeq) && !string.IsNullOrWhiteSpace(c.ContainerNo))
                .OrderBy(x => x.ContainerSize)
                .ThenBy(x => x.ContainerType)
                .ToList();

            var notContainerExistList = _containerDetailsList
                .Where(c => string.IsNullOrWhiteSpace(c.VanInSeq) && string.IsNullOrWhiteSpace(c.ContainerNo))
                .OrderBy(x => x.ContainerSize)
                .ThenBy(x => x.ContainerType)
                .ToList();

            _containerDetailsList = seqAndContainerExistList
                .Concat(notSeqAndContainerExistList)
                .Concat(notContainerExistList)
                .ToList();
        }

        private async Task ContinueContainerRegistrationAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(ContinueContainerRegistrationAsync));

            try
            {
                //コンテナ番号手入力した場合
                if (_isContainerCheckDigitOnly)
                {
                    _isContainerCheckDigitOnly = false;

                    var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(_selectValueContainerNo);

                    if (msmContainer is not null)
                    {
                        _selectValueContainerSize = msmContainer.ContainerSizeCd;
                        _selectValueContainerType = msmContainer.ContainerTypeCd;
                        _selectValueContainerHeight = msmContainer.ContainerHeightCd;
                    }

                    await InvokeAsync(StateHasChanged);
                    return;
                }

                //輸出空コンテナ取り込み子画面(リストに反映) or Booking画面(既存データを編集)か
                switch (_showsExportEmptyContainer)
                {
                    case true:
                        await AddContainerDetailsList();
                        CloseExportEmptyContainerModal();
                        break;

                    case false:
                        var editContainerDetail = _containerDetailsList.SingleOrDefault(c => c.Editing);
                        if (editContainerDetail is null) return;
                        await ValidateContainerAsync(editContainerDetail, _containerNo);

                        if (_errorMessagesList.Any())
                        {
                            _showsErrorMessageModal = true;
                            return;
                        }

                        ModifyEditBookingDetail(editContainerDetail, _containerNo);
                        break;
                }

                if (!_errorMessagesList.Any())
                    await RegisterMsmContainersAsync();

                _invalidFormatContainerNoList = new List<string>();
                StateHasChanged();
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ContinueContainerRegistrationAsync));
        }

        internal void BtnClear_OnClick(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnClear_OnClick));
            try
            {
                if (_selectedContainerDetailsList.Any())
                    ClearBookingDetail(_selectedContainerDetailsList.First());
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnClear_OnClick));
        }

        private void ClearBookingDetail(ContainerDetail containerDetail)
        {
            Logger.WriteMethodStarted(_userName, nameof(ClearBookingDetail));
            try
            {
                containerDetail.ContainerNo = null;
                containerDetail.VanFlg = 0;
                containerDetail.RankCd = "";
                containerDetail.SpecialRemarksCd = "";
                containerDetail.DangerImdg1 = "";
                containerDetail.DangerImdg2 = "";
                containerDetail.DangerImdg3 = "";
                containerDetail.DangerImdg4 = "";
                containerDetail.DangerImdg5 = "";
                containerDetail.DangerImdg6 = "";
                containerDetail.DangerImdg7 = "";
                containerDetail.DangerImdg8 = "";
                containerDetail.DangerImdg9 = "";
                containerDetail.DangerImdg10 = "";
                containerDetail.DangerUn1 = "";
                containerDetail.DangerUn2 = "";
                containerDetail.DangerUn3 = "";
                containerDetail.DangerUn4 = "";
                containerDetail.DangerUn5 = "";
                containerDetail.DangerUn6 = "";
                containerDetail.DangerUn7 = "";
                containerDetail.DangerUn8 = "";
                containerDetail.DangerUn9 = "";
                containerDetail.DangerUn10 = "";
                containerDetail.SetReeferTemp = "";
                containerDetail.Precool = 0;
                containerDetail.AsDryFlg = 0;
                containerDetail.OverTop = 0;
                containerDetail.OverLengthFront = 0;
                containerDetail.OverLengthAfter = 0;
                containerDetail.OverWideLeft = 0;
                containerDetail.OverWideRight = 0;
                containerDetail.PickDt = null;
                containerDetail.PickupPlaceNm = "";
                containerDetail.CarrierJp = "";
                containerDetail.Movement = "";
                containerDetail.ReturnPlaceNm = "";
                containerDetail.PreEmplacementDate = null;
                containerDetail.GateInDate = null;
                containerDetail.GateInTime = null;
                containerDetail.Remarks = "";

                DisplayContainerCount();
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodStarted(_userName, nameof(ClearBookingDetail));
        }

        internal async void BtnMinus_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnMinus_OnClickAsync));
            try
            {
                if (_selectedContainerDetailsList.Any())
                    _showsRemoveContainerCheckModal = true;
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnMinus_OnClickAsync));
        }

        public async Task RemoveContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _showsRemoveContainerCheckModal = false;

                if (_containerDetailsList.SingleOrDefault(c => c.Editing) is not ContainerDetail editContainerDetail) return;
                if (await ExistsWorkResultAsync(editContainerDetail))
                {
                    _showsErrorMessageModal = true;
                    Logger.WriteMethodFinished(_userName);
                    return;
                }
                if (_containerOrderList.FirstOrDefault(o => o.ContainerSize == editContainerDetail.ContainerSize && o.ContainerType == editContainerDetail.ContainerType) is ContainerOrder containerOrder)
                {
                    containerOrder.Count--;

                    if (containerOrder.Count == 0)
                        _containerOrderList.Remove(containerOrder);

                    if (_selectValueContainerSize == containerOrder.ContainerSize && _selectValueContainerType == containerOrder.ContainerType)
                    {
                        _editContainerCount = containerOrder.Count;
                    }
                }
                _containerDetailsList.Remove(editContainerDetail);
                DisplayContainerCount();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task BtnExportEmptyContainer_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnExportEmptyContainer_OnClickAsync));
            try
            {
                ClearContainerInfo();
                _showsExportEmptyContainer = true;
                _fileName = "";
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnExportEmptyContainer_OnClickAsync));
        }

        private async Task ContainerDetailsTable_RowClickAsync(DataGridRowClickEventArgs<ContainerDetail> selectRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerDetailsTable_RowClickAsync));
            try
            {
                ContainerDetail previousItem = _selectedContainerDetailsList.FirstOrDefault();
                _containerDetailsList.All(container => { container.Editing = false; return true; });

                if (selectRow.Item != null && selectRow.Item.Equals(previousItem))
                {
                    _selectedContainerDetailsList.Clear();
                }
                else
                {
                    _selectedContainerDetailsList.Clear();
                    selectRow.Item.Editing = true;
                    _selectedContainerDetailsList.Add(selectRow.Item);
                }

                _selectValueContainerSize = selectRow.Item.ContainerSize;
                _selectValueContainerType = selectRow.Item.ContainerType;

                _editContainerCount = _containerOrderList
                    .FirstOrDefault(o =>
                        o.ContainerSize == _selectValueContainerSize
                        && o.ContainerType == _selectValueContainerType)
                    ?.Count ?? 0;
                _gateInTimeTextColor = DefaultColor.DateEmptyTextColor;
                _gateInDateTextColor = DefaultColor.DateEmptyTextColor;
                _editValuePickDtTextColor = DefaultColor.DateEmptyTextColor;
                _editValuePreEmplacementDateTextColor = DefaultColor.DateEmptyTextColor;
                LoadEditBookingDetail(selectRow.Item);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ContainerDetailsTable_RowClickAsync));
        }

        public void FreightformCdRadio_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(FreightformCdRadio_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;
                _selectValueFreightformCd = value;
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FreightformCdRadio_OnChange));
        }

        public void CurrentReeferUnitRadio_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(CurrentReeferUnitRadio_OnChange));
            try
            {
                if (e?.Value == EnumCurrentReeferUnit.C.ToString())
                    _selectValueSetReeferUnit = 0;
                else
                    _selectValueSetReeferUnit = 1;

            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CurrentReeferUnitRadio_OnChange));
        }

        public void BtnSave_OnClick(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnSave_OnClick));
            try
            {
                ValidateBooking();

                if (_errorMessagesList.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnSave_OnClick));
        }

        public async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));
            try
            {
                _showsConfirmationModal = false;

                ValidateContainerNoDuplication();
                if (_errorMessagesList.Any())
                {
                    _showsErrorMessageModal = true;
                    Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
                    return;
                }
                if ((_beforeMstBooking.PortScheduleId ?? PortscheduleId) is int portscheduleId)
                {
                    _mstPortschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(portscheduleId, _operatorCd);
                }
                if (_mstPortschedule == null)
                {
                    _errorMessagesList.Add("入港予定IDが取得できませんでした。");
                    _showsErrorMessageModal = true;
                    Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
                    return;
                }

                var bookingId = await SaveBookingChangesAsync();
                BookingId ??= bookingId;

                _showsSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        public void CloseConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseConfirmationModalButton_OnClick));

            try
            {
                _showsConfirmationModal = false;
                _showsRemoveContainerCheckModal = false;
                _fileName = "";
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add(ErrorMessage._unexpectedException);
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseConfirmationModalButton_OnClick));
        }

        public async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseSavedMessageModalButton_OnClickAsync));

            try
            {
                await InitializeAsync();
                _showsSavedMessageModal = false;
                await OnAfterSaved.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add(ErrorMessage._unexpectedException);
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseSavedMessageModalButton_OnClickAsync));
        }

        public void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseErrorMessageModalButton_OnClick));

            try
            {
                _showsErrorMessageModal = false;
                _isExportEmptyContainerError = false;
                _errorMessagesList.Clear();
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add(ErrorMessage._unexpectedException);
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodStarted(_userName, nameof(CloseErrorMessageModalButton_OnClick));
        }
        #endregion

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await AuthenticationStateTask.GetUserNameAsync();
            _user = await UsersQueryService.FetchByUserName(_userName);
            _operatorCd = _user.OperatorCode.Value;
        }

        private async ValueTask InitializeAsync()
        {
            _msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_operatorCd);
            await LoadMasterData();
            await LoadEditBookingAsync();
        }

        private bool IsEditMode() => BookingId.GetValueOrDefault() > 0;

        private async ValueTask LoadMasterData()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadMasterData));
            try
            {
                _msmVesselsList = await MsmVesselQueryService.FetchAllAsync();
                _msmShippingLinesList = await MsmShippingLineQueryService.FetchAllAsync();
                _msmPortsList = await MsmPortQueryService.FetchAllAsync();
                _serviceTypesList = await MsmCommonQueryService.FetchDsServiceCdsAsync();
                _msmHsItemList = await MsmHsItemQueryService.FetchAllAsync();
                _packingStylesList = await MsmCommonQueryService.FetchPackageCdsAsync();
                _containerSizesList = await MsmCommonQueryService.FetchContainerSizesAsync();
                _containerTypesList = await MsmCommonQueryService.FetchContainerTypesAsync();
                _containerHeightsList = await MsmCommonQueryService.FetchContainerHeightsAsync();
                _containerWeightsList = await MsmCommonQueryService.FetchTareAndMaxGrossWeightsAsync();
                _imdgUnsList = await MsmImdgUnQueryService.FetchAllAsync();
                _containerGradesList = await MsmCommonQueryService.FetchContainerGradesAsync();
                _specialRemarkCdsList = await MsmCommonQueryService.FetchSpecialRemarkCdsAsync();
                _ventilationStatusList = await MsmCommonQueryService.FetchVentilationStatusAsync();
                _msmTerminalsList = await MsmTerminalQueryService.FetchForPermissionContainerAsync(_operatorCd);
                _yardLocationList = await ToscsvYardmapQueryService.FetchYardContainer();
                _drayList = await MsmDrayQueryService.FetchAllAsync(_operatorCd);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadMasterData));
        }

        private async ValueTask LoadEditBookingAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadEditBookingAsync));
            try
            {
                _mstPortschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(PortscheduleId, _operatorCd);
                _selectedVessel = _msmVesselsList.FindByVesselCd(_mstPortschedule?.VesselCd);
                _editValueVoyageNo = _mstPortschedule?.ExpVoyageNo ?? "";
                _editValueCyOpenDt = _mstPortschedule?.CyOpenDate?.ToString("yyyy/MM/dd");
                _editValueCyCutDt = _mstPortschedule?.CyCutDate?.ToString("yyyy/MM/dd");

                if (IsEditMode())
                {
                    _exportEmptyContainerBtnDisabled = false;
                    _containerUpdateBtnDisabled = false;
                    await LoadCurrentBookingAsync();
                }
                else
                {
                    SetNewBooking();
                }
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadEditBookingAsync));
        }

        private void SetNewBooking()
        {
            _beforeMstBooking = new()
            {
                PortScheduleId = PortscheduleId,
                OperatorCd = _operatorCd,
            };
        }

        private async ValueTask LoadCurrentBookingAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadCurrentBookingAsync));
            try
            {
                _beforeMstBooking = await MstBookingQueryService
                .FetchByBookingCdAndOperatorCdAsync(BookingId.Value, _operatorCd)
                ?? new()
                {
                    PortScheduleId = PortscheduleId,
                    OperatorCd = _operatorCd,
                };
                await FetchBookingContainersAsync(BookingId.Value);

                _selectedShippingLine = _msmShippingLinesList.FindByShippingCd(_beforeMstBooking.ShippingCd);
                _editValueBookingNo = _beforeMstBooking.BookingNo ?? "";
                _selectValueFreightformCd = _beforeMstBooking.FreightformCd ?? EnumFreightformCd.E.ToString();
                _selectedPor = _msmPortsList.FindByPortCd(_beforeMstBooking.Por);
                _selectValueCyoOrCyaFlg = _beforeMstBooking.CyoOrCyaFlg.GetValueOrDefault() == 1;
                _selectValueOnceLandFlg = _beforeMstBooking.OnceLandFlg.GetValueOrDefault() == 1;
                _selectValueCoastalTransportFlg = _beforeMstBooking.CoastalTransportFlg.GetValueOrDefault() == 1;
                _selectedPol = _msmPortsList.FindByPortCd(_beforeMstBooking.Pol);
                _selectedPot = _msmPortsList.FindByPortCd(_beforeMstBooking.Pot);
                _selectedPod = _msmPortsList.FindByPortCd(_beforeMstBooking.Pod);
                _selectedFinalDestinationCd = _msmPortsList.FindByPortCd(_beforeMstBooking.FinalDestinationCd);
                _selectValueDsServiceCd = _beforeMstBooking.DsServiceCd ?? "";
                _selectValueLdServiceCd = _beforeMstBooking.LdServiceCd ?? "";
                _selectedHsItem = _msmHsItemList.FindByHsCd(_beforeMstBooking.HsCd) ?? new();
                _selectValuePackageCd = _beforeMstBooking.PackageCd ?? "";
                _selectedPackage = _packingStylesList.FindByPackageCd(_beforeMstBooking.PackageCd);
                _editValueForwarderNm = _beforeMstBooking.ForwarderNm ?? "";
                _editValueForwarderAddress = _beforeMstBooking.ForwarderAddress ?? "";
                _editValueShipperNm = _beforeMstBooking.ShipperNm ?? "";
                _editValueRemarks = _beforeMstBooking.Remarks ?? "";
                _editValueRemarksAdd = _beforeMstBooking.RemarksAdd ?? "";
                _editValueShipperAddress = _beforeMstBooking.ShipperAddr ?? "";
                _editValueConsigneeNm = _beforeMstBooking.ConsigneeNm ?? "";
                _editValueConsigneeAddress = _beforeMstBooking.ConsigneeAddr ?? "";
                _editValueQuantity = _beforeMstBooking.Quantity;
                _editValueCargoWeight = _beforeMstBooking.CargoWeight;
                _editValueCargoWeightUnit = _beforeMstBooking.CargoWeightUnit ?? "";
                _editValueShippingEng = _beforeMstBooking.ShippingNmEng ?? "";

                if (!string.IsNullOrWhiteSpace(_selectedHsItem.HsCd))
                {
                    _isCommodityNmJpnDisabled = true;
                }
                else
                {
                    _selectedHsItem.HsCd = _beforeMstBooking.HsCd;
                    _selectedHsItem.CommodityNmJpn = _beforeMstBooking.CommodityNmJpn;
                }
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadCurrentBookingAsync));
        }

        private async ValueTask FetchBookingContainersAsync(int bookingId)
        {
            Logger.WriteMethodStarted(_userName, nameof(FetchBookingContainersAsync));
            try
            {
                _bookingContainerList = await MstContainerQueryService.FetchByBookingIdAndOperatorCdAsync(bookingId, _operatorCd);

                var containerInfoIdList = _bookingContainerList.CreateContainerInfoIdList();
                var mstPermissions = await MstPermissionQueryService.FetchByContainerInfoIdListAsync(containerInfoIdList);

                _containerOrderList.Clear();
                _containerDetailsList.Clear();
                foreach (var bookingContainer in _bookingContainerList)
                {
                    if (bookingContainer.ContainerSize == null || bookingContainer.ContainerType == null) continue;

                    if (_containerOrderList.Any(o => o.ContainerSize == bookingContainer.ContainerSize && o.ContainerType == bookingContainer.ContainerType))
                    {
                        _containerOrderList.First(o => o.ContainerSize == bookingContainer.ContainerSize && o.ContainerType == bookingContainer.ContainerType)
                            .Count++;
                    }
                    else
                    {
                        _containerOrderList.Add(new ContainerOrder
                        {
                            ContainerSize = bookingContainer.ContainerSize,
                            ContainerType = bookingContainer.ContainerType,
                            RankCd = bookingContainer.RankCd,
                            Src = bookingContainer.SpecialRemarksCd,
                            Count = 1,
                        });
                    }

                    var yardLocation = await DetermineYardLocation(bookingContainer.ContainerSize, bookingContainer.ContainerNo);

                    _containerDetailsList.Add(new ContainerDetail
                    {
                        ContainerInfoId = bookingContainer.ContainerInfoId,
                        ContainerSize = bookingContainer.ContainerSize,
                        ContainerType = bookingContainer.ContainerType,
                        ContainerHeight = bookingContainer.ContainerHeight,
                        ContainerNo = bookingContainer.ContainerNo,
                        DangerImdg1 = bookingContainer.DangerImdg1,
                        DangerImdg2 = bookingContainer.DangerImdg2,
                        DangerImdg3 = bookingContainer.DangerImdg3,
                        DangerImdg4 = bookingContainer.DangerImdg4,
                        DangerImdg5 = bookingContainer.DangerImdg5,
                        DangerImdg6 = bookingContainer.DangerImdg6,
                        DangerImdg7 = bookingContainer.DangerImdg7,
                        DangerImdg8 = bookingContainer.DangerImdg8,
                        DangerImdg9 = bookingContainer.DangerImdg9,
                        DangerImdg10 = bookingContainer.DangerImdg10,
                        RankCd = bookingContainer.RankCd,
                        DangerUn1 = bookingContainer.DangerUn1,
                        DangerUn2 = bookingContainer.DangerUn2,
                        DangerUn3 = bookingContainer.DangerUn3,
                        DangerUn4 = bookingContainer.DangerUn4,
                        DangerUn5 = bookingContainer.DangerUn5,
                        DangerUn6 = bookingContainer.DangerUn6,
                        DangerUn7 = bookingContainer.DangerUn7,
                        DangerUn8 = bookingContainer.DangerUn8,
                        DangerUn9 = bookingContainer.DangerUn9,
                        DangerUn10 = bookingContainer.DangerUn10,
                        SpecialRemarksCd = bookingContainer.SpecialRemarksCd,
                        VentilatorOpeningDiv = bookingContainer.VentilatorOpeningDiv,
                        VentOpenRate = bookingContainer.VentOpenRate,
                        AmountOfVentilation = bookingContainer.AmountOfVentilation,
                        SetReeferTemp = bookingContainer.SetReeferTemp,
                        SetReeferUnit = bookingContainer.SetReeferUnit,
                        Precool = bookingContainer.Precool,
                        AsDryFlg = bookingContainer.AsDryFlg,
                        OverTop = bookingContainer.OverTop,
                        OverLengthFront = bookingContainer.OverLengthFront,
                        OverLengthAfter = bookingContainer.OverLengthAfter,
                        OverWideLeft = bookingContainer.OverWideLeft,
                        OverWideRight = bookingContainer.OverWideRight,
                        CarrierJp = bookingContainer.CarrierJp,
                        ReturnPlaceCd = bookingContainer.ReturnPlaceCd,
                        ReturnPlaceNm = _msmTerminalsList.FindTerminalNmJpnByTerminalCd(bookingContainer.ReturnPlaceCd),
                        PickupPlaceCd = bookingContainer.PickupPlaceCd,
                        PickupPlaceNm = _msmTerminalsList.FindTerminalNmJpnByTerminalCd(bookingContainer.PickupPlaceCd),
                        Movement = bookingContainer.Movement,
                        PreEmplacementDate = bookingContainer.PreEmplacementDate,
                        VanFlg = bookingContainer.VanFlg,
                        PickDt = mstPermissions.FindPickDtByContainerInfoId(bookingContainer.ContainerInfoId),
                        CreateDt = bookingContainer.CreateDt,
                        UpdateDt = bookingContainer.UpdateDt,
                        GrossWeight = bookingContainer.GrossWeight,
                        GateInDate = mstPermissions.FindGateInDateTimeByContainerInfoId(bookingContainer.ContainerInfoId),
                        GateInTime = mstPermissions.FindGateInDateTimeByContainerInfoId(bookingContainer.ContainerInfoId),
                        StowReqCd = Convert.ToInt32(bookingContainer.StowReqCd),
                        StowReqName = GetStowReqName(bookingContainer.StowReqCd),
                        FreightformCd = bookingContainer.FreightformCd,
                        YardLocation = yardLocation,
                        Remarks = bookingContainer.Remarks,
                        VanInSeq = bookingContainer.VanIsSeq != 0 ? bookingContainer.VanIsSeq.ToString() : ""
                    });
                    DisplayContainerCount();
                    DisplayContainerOrder();
                }
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FetchBookingContainersAsync));
        }

        private async ValueTask ModifyEditBookingDetail(ContainerDetail containerDetail, string containerNo)
        {
            try
            {
                var yardLocation = await DetermineYardLocation(containerDetail.ContainerSize, containerNo);

                if (string.IsNullOrWhiteSpace(containerNo))
                    containerDetail.VanFlg = 0;
                else if (containerDetail.ContainerNo != containerNo)
                    containerDetail.VanFlg = 1;

                containerDetail.ContainerNo = containerNo;
                containerDetail.ContainerHeight = _selectValueContainerHeight;
                containerDetail.DangerImdg1 = _selectValueDangerImdg1;
                containerDetail.DangerImdg2 = _selectValueDangerImdg2;
                containerDetail.DangerImdg3 = _selectValueDangerImdg3;
                containerDetail.DangerImdg4 = _selectValueDangerImdg4;
                containerDetail.DangerImdg5 = _selectValueDangerImdg5;
                containerDetail.DangerImdg6 = _selectValueDangerImdg6;
                containerDetail.DangerImdg7 = _selectValueDangerImdg7;
                containerDetail.DangerImdg8 = _selectValueDangerImdg8;
                containerDetail.DangerImdg9 = _selectValueDangerImdg9;
                containerDetail.DangerImdg10 = _selectValueDangerImdg10;
                containerDetail.RankCd = _selectValueRankCd;
                containerDetail.DangerUn1 = _selectValueDangerUn1;
                containerDetail.DangerUn2 = _selectValueDangerUn2;
                containerDetail.DangerUn3 = _selectValueDangerUn3;
                containerDetail.DangerUn4 = _selectValueDangerUn4;
                containerDetail.DangerUn5 = _selectValueDangerUn5;
                containerDetail.DangerUn6 = _selectValueDangerUn6;
                containerDetail.DangerUn7 = _selectValueDangerUn7;
                containerDetail.DangerUn8 = _selectValueDangerUn8;
                containerDetail.DangerUn9 = _selectValueDangerUn9;
                containerDetail.DangerUn10 = _selectValueDangerUn10;
                containerDetail.SpecialRemarksCd = _selectValueSpecialRemarksCd;
                containerDetail.VentOpenRate = _selectVentOpenRate;
                containerDetail.AmountOfVentilation = _editAmountOfVentilation;
                containerDetail.GrossWeight = _selectGrossWeight;
                containerDetail.SetReeferTemp = _editValueSetReeferTemp;
                containerDetail.SetReeferUnit = _selectValueSetReeferUnit;
                containerDetail.Precool = _selectValuePrecool ?? false ? 1 : 0;
                containerDetail.AsDryFlg = _selectValueAsDryFlg ?? false ? 1 : 0;
                containerDetail.OverTop = _editValueOverTop;
                containerDetail.OverLengthFront = _editValueOverLengthFront;
                containerDetail.OverLengthAfter = _editValueOverLengthAfter;
                containerDetail.OverWideLeft = _editValueOverWideLeft;
                containerDetail.OverWideRight = _editValueOverWideRight;
                containerDetail.Remarks = _editValueContainerRemarks;
                containerDetail.PickDt = _editValuePickDt;
                containerDetail.CarrierJp = _editValueCarrierJp;
                containerDetail.PickupPlaceCd = _selectedTerminal?.TerminalCd;
                containerDetail.PickupPlaceNm = _msmTerminalsList.FindTerminalNmJpnByTerminalCd(_selectedTerminal?.TerminalCd);
                containerDetail.ReturnPlaceCd = _chooseTerminal?.TerminalCd;
                containerDetail.ReturnPlaceNm = _msmTerminalsList.FindTerminalNmJpnByTerminalCd(_chooseTerminal?.TerminalCd);
                containerDetail.Movement = _editValueMovement;
                containerDetail.PreEmplacementDate = _editValuePreEmplacementDate;
                containerDetail.GateInDate = _gateInDate;
                containerDetail.GateInTime = _gateInTime;
                containerDetail.StowReqCd = _stowReqCd == null ? 0 : Convert.ToInt32(_stowReqCd);
                containerDetail.StowReqName = GetStowReqName(containerDetail.StowReqCd);
                containerDetail.FreightformCd = _selectValueFreightformCd;
                containerDetail.YardLocation = yardLocation;
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
        }

        private async ValueTask<string> DetermineYardLocation(string containerSize, string containerNo)
        {
            var containerLocation = _yardLocationList.FindByContainerNo(containerNo);
            return FormatLocationForDisplay(containerSize, containerLocation?.Location?.Trim() ?? "");
        }

        private string GetStowReqName(int? stowReqCd)
        {
            var stowReqName = "";

            if (stowReqCd == 1)
                stowReqName = "UD";
            else if (stowReqCd == 2)
                stowReqName = "OD";

            return stowReqName;
        }

        private void LoadEditBookingDetail(ContainerDetail containerDetail)
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadEditBookingDetail));
            try
            {
                _selectValueContainerNo = containerDetail.ContainerNo ?? "";
                _selectValueContainerHeight = containerDetail.ContainerHeight ?? "";
                _selectValueDangerImdg1 = containerDetail.DangerImdg1 ?? "";
                _selectValueDangerImdg2 = containerDetail.DangerImdg2 ?? "";
                _selectValueDangerImdg3 = containerDetail.DangerImdg3 ?? "";
                _selectValueDangerImdg4 = containerDetail.DangerImdg4 ?? "";
                _selectValueDangerImdg5 = containerDetail.DangerImdg5 ?? "";
                _selectValueDangerImdg6 = containerDetail.DangerImdg6 ?? "";
                _selectValueDangerImdg7 = containerDetail.DangerImdg7 ?? "";
                _selectValueDangerImdg8 = containerDetail.DangerImdg8 ?? "";
                _selectValueDangerImdg9 = containerDetail.DangerImdg9 ?? "";
                _selectValueDangerImdg10 = containerDetail.DangerImdg10 ?? "";
                _selectValueDangerUn1 = containerDetail.DangerUn1 ?? "";
                _selectValueDangerUn2 = containerDetail.DangerUn2 ?? "";
                _selectValueDangerUn3 = containerDetail.DangerUn3 ?? "";
                _selectValueDangerUn4 = containerDetail.DangerUn4 ?? "";
                _selectValueDangerUn5 = containerDetail.DangerUn5 ?? "";
                _selectValueDangerUn6 = containerDetail.DangerUn6 ?? "";
                _selectValueDangerUn7 = containerDetail.DangerUn7 ?? "";
                _selectValueDangerUn8 = containerDetail.DangerUn8 ?? "";
                _selectValueDangerUn9 = containerDetail.DangerUn9 ?? "";
                _selectValueDangerUn10 = containerDetail.DangerUn10 ?? "";
                _selectVentOpenRate = containerDetail.VentOpenRate;
                _editAmountOfVentilation = containerDetail.AmountOfVentilation;
                _editValueSetReeferTemp = containerDetail.SetReeferTemp ?? "";
                _selectValueSetReeferUnit = containerDetail.SetReeferUnit ?? 0;
                _selectValuePrecool = containerDetail.Precool.GetValueOrDefault() == 1;
                _selectValueAsDryFlg = containerDetail.AsDryFlg.GetValueOrDefault() == 1;
                _editValueOverTop = containerDetail.OverTop;
                _editValueOverLengthFront = containerDetail.OverLengthFront;
                _editValueOverLengthAfter = containerDetail.OverLengthAfter;
                _editValueOverWideLeft = containerDetail.OverWideLeft;
                _editValueOverWideRight = containerDetail.OverWideRight;
                _editValuePickDt = containerDetail.PickDt;
                _editValueCarrierJp = containerDetail.CarrierJp ?? "";
                _editValueMovement = containerDetail.Movement ?? "";
                _editValuePreEmplacementDate = containerDetail.PreEmplacementDate;
                _selectGrossWeight = containerDetail.GrossWeight;
                _gateInDate = containerDetail.GateInDate;
                _gateInTime = containerDetail.GateInTime;
                _editValueContainerRemarks = containerDetail.Remarks ?? "";
                _selectedTerminal.TerminalCd = containerDetail?.PickupPlaceCd;
                _selectedTerminal.TerminalNmJpn = containerDetail?.PickupPlaceNm;
                _chooseTerminal.TerminalCd = containerDetail?.ReturnPlaceCd;
                _chooseTerminal.TerminalNmJpn = containerDetail?.ReturnPlaceNm;
                _stowReqCd = containerDetail.StowReqCd;
                _selectValueStowReqCd = GetStowReqName(containerDetail.StowReqCd);

                if (_gateInDate != null)
                    _gateInDateTextColor = DefaultColor.TextColor;

                if (_gateInTime != null)
                    _gateInTimeTextColor = DefaultColor.TextColor;

                if (_editValuePickDt != null)
                    _editValuePickDtTextColor = DefaultColor.TextColor;

                if (_editValuePreEmplacementDate != null)
                    _editValuePreEmplacementDateTextColor = DefaultColor.TextColor;
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(LoadEditBookingDetail));
        }

        private async ValueTask<bool> ExistsWorkResultAsync(ContainerDetail containerDetail)
        {
            Logger.WriteMethodStarted(_userName, nameof(ExistsWorkResultAsync));
            try
            {
                var yotResult = await YotWorkResultQueryService.FetchListByContainerInfoIdAsync(containerDetail.ContainerInfoId);
                if (yotResult.Any(r => r.DeleteFlg == 0 && r.OperationCd == _operatorCd))
                {
                    _errorMessagesList.Add("既に作業実績があるため、編集できません。");
                    return true;
                }
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
                return false;
            }
            Logger.WriteMethodFinished(_userName, nameof(ExistsWorkResultAsync));
            return false;
        }

        private void ValidateBooking()
        {
            _errorMessagesList.Clear();
            ResetBookingInputItemBackColor();
            ValidateBookingRequiredItems();
            ValidateBookingItems();
        }

        private void ValidateBookingRequiredItems()
        {
            _editValueBookingNo = _editValueBookingNo.ToUpper();

            if (!_editValueBookingNo.MatchesBookingNoFormat())
            {
                _bookingNoBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add(ErrorMessageOfUppercaseAlphanumericSpace("Booking No.", MAXINT_BOOKING_NO));
            }

            if (!_selectedShippingLine.ShippingCd.MatchesShippingCdFormat())
            {
                _shippingLineBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add(ErrorMessageOfSelectBox("船社"));
            }

            if (string.IsNullOrWhiteSpace(_selectedPol.PortCd) || !_msmPortsList.HasMsmPort(_selectedPol.PortCd))
            {
                _polBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add("「POL」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (string.IsNullOrWhiteSpace(_selectedPod.PortCd) || !_msmPortsList.HasMsmPort(_selectedPod.PortCd))
            {
                _podBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add("「POD」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (string.IsNullOrWhiteSpace(_selectValueFreightformCd))
            {
                _errorMessagesList.Add("「F/E」が選択されていません。");
            }
        }

        private void ValidateBookingItems()
        {

            if (!string.IsNullOrWhiteSpace(_selectedPor.PortCd) && !_msmPortsList.HasMsmPort(_selectedPor.PortCd))
            {
                _porBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add("「荷受地」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!string.IsNullOrWhiteSpace(_selectedPot.PortCd) && !_msmPortsList.HasMsmPort(_selectedPot.PortCd))
            {
                _potBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add("「T/S」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!_editValueForwarderNm.MatchesForwarderNmFormat())
            {
                _forwarderNmBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add(ErrorMessageOfString("海貨", MAXINT_FORWARDER_NM));
            }

            if (!_editValueForwarderAddress.MatchesForwarderAddressFormat())
            {
                _forwarderAddressBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add(ErrorMessageOfString("海貨連絡先", MAXINT_FORWARDER_ADDRESS));
            }
;
            if (!_editValueShipperNm.MatchesShipperNmFormat())
            {
                _consigneeNmBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add(ErrorMessageOfString("荷送人", MAXINT_CONSIGNEE_NM));
            }

            if (!_editValueRemarks.MatchesRemarksFormat())
            {
                _remarksBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add(ErrorMessageOfString("Remarks", MAXINT_REMARKS));
            }

            if (!_editValueQuantity.MatchesOptionalQuantityFormat())
            {
                _quantityBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add("「個数」は0以上9999999999以下の整数(半角)で入力してください。");
            }

            if (!_editValueCargoWeight.MatchesCargoWeightFormat())
            {
                _cargoWeightBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add("「重量(C/W)」は1以上999999以下の整数(半角)で入力してください。");
            }

            if (!_beforeMstBooking.Measurement.MatchesMeasurementFormat())
            {
                _measurementBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add("「容積」は0以上99999以下の整数(半角)で入力してください。");
            }
        }

        /// <summary>
        /// 同一本船内でのコンテナ番号重複チェック
        /// </summary>
        private async void ValidateContainerNoDuplication()
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateContainerNoDuplication));
            try
            {
                if (!_containerDetailsList.Any()) return;

                var mstContainer = await MstContainerQueryService.FetchByBookingIdAndOperatorCdAsync(_beforeMstBooking.BookingId, _operatorCd);
                if (false == mstContainer.Any()) return;

                var errorContainers = new List<MstContainer>();
                foreach (var item in _containerDetailsList.Where(e => !string.IsNullOrWhiteSpace(e.ContainerNo)))
                {
                    var doubleContainer = mstContainer.FindByPortScheduleIdAndContainerInfoAndContainerNo(_mstPortschedule.PortScheduleId, item.ContainerInfoId, item.ContainerNo);
                    if (doubleContainer != default(MstContainer))
                    {
                        errorContainers.Add(doubleContainer);
                    }
                }
                if (errorContainers.Any())
                {
                    var containers = new StringBuilder()
                        .AppendJoin("\r\n", errorContainers.Select(c => c.ContainerNo))
                        .ToString();
                    _errorMessagesList.Add($"同一本船でコンテナ番号\r\n{containers}は既に使用されています。");
                }
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateContainerNoDuplication));
        }

        private async ValueTask<int?> SaveBookingChangesAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveBookingChangesAsync));
            int? bookingId = 0;
            try
            {
                var mstBooking = new MstBooking
                {
                    OperatorCd = _operatorCd,
                    BookingId = _beforeMstBooking.BookingId,
                    OperatorNmJpn = _msmOperator.OperatorNmJpn,
                    PortScheduleId = _mstPortschedule.PortScheduleId,
                    VesselCd = _selectedVessel.VesselCd,
                    VesselNmJpn = _selectedVessel.VesselNmJpn,
                    VoyageNo = _editValueVoyageNo,
                    BookingNo = _editValueBookingNo,
                    ShippingCd = _selectedShippingLine.ShippingCd,
                    ShippingNmJpn = _selectedShippingLine.ShippingNmJpn,
                    Por = _selectedPor.PortCd,
                    Pot = _selectedPot.PortCd,
                    Pol = _selectedPol.PortCd,
                    Pod = _selectedPod.PortCd,
                    FinalDestinationCd = _selectedFinalDestinationCd.PortCd,
                    ShipperNm = _editValueShipperNm,
                    HsCd = _selectedHsItem.HsCd,
                    CommodityNmJpn = _selectedHsItem.CommodityNmJpn,
                    PackageCd = _editValueCargoWeightUnit,
                    Measurement = _beforeMstBooking.Measurement,
                    MeasurementUnit = _beforeMstBooking.MeasurementUnit,
                    DsServiceCd = _selectValueDsServiceCd,
                    LdServiceCd = _selectValueLdServiceCd,
                    ForwarderNm = _editValueForwarderNm,
                    ForwarderAddress = _editValueForwarderAddress,
                    FreightformCd = _selectValueFreightformCd,
                    CyoOrCyaFlg = _selectValueCyoOrCyaFlg ?? false ? 1 : 0,
                    OnceLandFlg = _selectValueOnceLandFlg ?? false ? 1 : 0,
                    CoastalTransportFlg = _selectValueCoastalTransportFlg ?? false ? 1 : 0,
                    Remarks = _editValueRemarks,
                    RemarksAdd = _editValueRemarksAdd,
                    ShipperAddr = _editValueShipperAddress,
                    ConsigneeNm = _editValueConsigneeNm,
                    ConsigneeAddr = _editValueConsigneeAddress,
                    Quantity = _editValueQuantity,
                    CargoWeight = _editValueCargoWeight,
                    CargoWeightUnit = _editValueCargoWeightUnit,
                    ShippingNmEng = _editValueShippingEng,
                    DrayCd = _beforeMstBooking.DrayCd,
                    DrayNmJpn = _beforeMstBooking.DrayNmJpn
                };

                var bookingContainerChanges = new BookingContainerChanges
                {
                    OperatorCd = _operatorCd,
                    ContainerDetailsList = _containerDetailsList,
                    ContainerHeightList = _containerHeightsList,
                    ContainerWeightList = _containerWeightsList,
                    SelectedShippingLine = _selectedShippingLine,
                    EditValueBookingNo = _editValueBookingNo,
                    EditValueVoyageNo = _editValueVoyageNo,
                    MsmOperator = _msmOperator,
                    MsmTerminalList = _msmTerminalsList,
                    MstPortschedule = _mstPortschedule,
                    SelectedHsItem = _selectedHsItem,
                    SelectedVessel = _selectedVessel,
                    SelectValueFreightformCd = _selectValueFreightformCd,
                    SelectValuePackageCd = _selectValuePackageCd,
                    SelectVentilationOpeningDiv = _ventilationOpeningDiv,
                    SelectGrossWeight = _selectGrossWeight,
                    Pol = _selectedPol.PortCd,
                    Pod = _selectedPod.PortCd,
                    Pot = _selectedPot.PortCd,
                    FinalDestinationCd = _selectedFinalDestinationCd.PortCd,
                };

                bookingId = await BookingSaveTransactionService.MS017BookingInformationAsync(mstBooking, bookingContainerChanges, _userName);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(SaveBookingChangesAsync));
            return bookingId;
        }

        private static string ErrorMessageOfSelectBox(string itemName)
            => $"「{itemName}」を選択してください。";

        private static string ErrorMessageOfUppercaseAlphanumericSpace(string itemName, int maxLength)
            => $"「{itemName}」は半角英数字（大文字、スペースを許可）{maxLength}文字以下で入力してください。";

        private static string ErrorMessageOfString(string itemName, int maxLength)
            => $"「{itemName}」は{maxLength}文字以下で入力してください。";

        private async Task CancelButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CancelButton_OnClickAsync));
            try
            {
                ResetExportEmptyContainerInputItemBackColor();
                ClearContainerInfo();
                ClearContainerInformationList();

                if (_selectedContainerDetailsList.Any())
                {
                    _gateInDate = _selectedContainerDetailsList.First().GateInDate == null ? null : Convert.ToDateTime(_selectedContainerDetailsList.First().GateInDate);
                    _gateInTime = _selectedContainerDetailsList.First().GateInTime == null ? null : Convert.ToDateTime(_selectedContainerDetailsList.First().GateInTime);
                }

                if (_gateInDate != null)
                    _gateInDateTextColor = DefaultColor.TextColor;

                if (_gateInTime != null)
                    _gateInTimeTextColor = DefaultColor.TextColor;

                _showsExportEmptyContainer = false;
                _fileName = "";
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CancelButton_OnClickAsync));
        }

        private void ClearContainerInfo()
        {
            _inputContainerNo = "";
            _inputContainerSize = PLACEHOLDER_COMBO;
            _inputContainerType = PLACEHOLDER_COMBO;
            _gateInDate = null;
            _gateInTime = null;
            _gateInDateTextColor = DefaultColor.DateEmptyTextColor;
            _gateInTimeTextColor = DefaultColor.DateEmptyTextColor;
        }

        private void ClearContainerInformationList()
        {
            _containerInformationList = new();
            _SelectedContainerInformationList = new();
        }

        private void EditButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(EditButton_OnClick));

            try
            {
                ValidateExportEmptyContainer();
                if (_errorMessagesList.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                EditExportEmptyContainer();
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(EditButton_OnClick));
        }

        private void ValidateExportEmptyContainer()
        {
            _errorMessagesList.Clear();
            ResetExportEmptyContainerInputItemBackColor();

            if (!IsSelectingMultipleExportEmptyContainer() && string.IsNullOrWhiteSpace(_inputContainerNo))
            {
                _errorMessagesList.Add("「コンテナNo.」を選択してください。");
                _inputContainerNoBackColor = DefaultColor.ErrorColor;
            }

            if (string.IsNullOrWhiteSpace(_inputContainerSize))
            {
                _errorMessagesList.Add("「SZ」を選択してください。");
                _inputContainerSizeBackColor = DefaultColor.ErrorColor;
            }

            if (string.IsNullOrWhiteSpace(_inputContainerType))
            {
                _errorMessagesList.Add("「TP」を選択してください。");
                _inputContainerTypeBackColor = DefaultColor.ErrorColor;
            }

            if (_gateInDate == null && _gateInTime != null)
            {
                _errorMessagesList.Add("「搬入日」を入力してください。");
                _gateInDateBackColor = DefaultColor.ErrorColor;
            }
        }

        private void ResetExportEmptyContainerInputItemBackColor()
        {
            _inputContainerNoBackColor = DefaultColor.BackColor;
            _inputContainerSizeBackColor = DefaultColor.BackColor;
            _inputContainerTypeBackColor = DefaultColor.BackColor;
            _gateInDateBackColor = DefaultColor.BackColor;
            _gateInTimeBackColor = DefaultColor.BackColor;
        }

        private async Task RemoveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RemoveButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    if (IsSelectingContainerInformation())
                        _SelectedContainerInformationList.ForEach(item => _containerInformationList.Remove(item));

                    ClearContainerInfo();
                    _SelectedContainerInformationList = new();
                });
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(RemoveButton_OnClickAsync));
        }

        private void ContainerInformation_RowClick(DataGridRowClickEventArgs<ContainerInformation> containerInformation)
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerInformation_RowClick));
            try
            {
                ContainerInformation previousItem = _SelectedContainerInformationList.FirstOrDefault();
                if (containerInformation.Item != null && containerInformation.Item.Equals(previousItem))
                {
                    _SelectedContainerInformationList.Clear();
                }
                else
                {
                    _SelectedContainerInformationList.Clear();
                    _SelectedContainerInformationList.Add(containerInformation.Item);
                }

                if (IsSelectingContainerInformation())
                {
                    _inputContainerNo = _SelectedContainerInformationList.First().ContainerNo;
                    _inputContainerSize = _SelectedContainerInformationList.First().ContainerSize;
                    _inputContainerType = _SelectedContainerInformationList.First().ContainerType;
                    _gateInDate = string.IsNullOrEmpty(_SelectedContainerInformationList.First().GateInDate) ? null : Convert.ToDateTime(_SelectedContainerInformationList.First().GateInDate);
                    _gateInTime = string.IsNullOrEmpty(_SelectedContainerInformationList.First().GateInTime) ? null : Convert.ToDateTime(_SelectedContainerInformationList.First().GateInTime);
                    _gateInDateTime = _gateInDate + _gateInTime?.TimeOfDay;
                }
                else
                {
                    ClearContainerInfo();
                }
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ContainerInformation_RowClick));
        }

        private bool IsSelectingContainerInformation()
        {
            return _SelectedContainerInformationList?.Any(x => x is not null) ?? false;
        }

        private async Task ReadExcel_OnChangeAsync(InputFileChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ReadExcel_OnChangeAsync));
            try
            {
                _containerInformationList = new();
                _SelectedContainerInformationList = new();
                _errorMessagesList.Clear();
                _notExitContainerNoList.Clear();

                await ReadExcelAsync(e.File);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ReadExcel_OnChangeAsync));
        }

        private async ValueTask ReadExcelAsync(IBrowserFile file)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _targetBookingContainerList = _containerDetailsList.FindAll(c => c.FreightformCd == "E" && string.IsNullOrWhiteSpace(c.ContainerNo)).ToList();
                _tempTargetBookingContainerList = new List<ContainerDetail>(_targetBookingContainerList);

                var containerInformationList = await _excelReader.ReadAll(file);

                if (!containerInformationList.Any())
                {
                    _errorMessagesList.Add("コンテナ情報が設定されていません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                var fileName = file.Name;
                _fileName = fileName;

                foreach (var item in containerInformationList)
                {
                    var containerInfo = await BuildContainerInformationAsync(item);
                    _containerInformationList.Add(containerInfo);
                }
            }
            catch (FileFormatException ex)
            {
                _errorMessagesList.Add(ex.Message);
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            catch (InvalidDataException ex)
            {
                _errorMessagesList.Add(ex.Message);
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task<ContainerInformation> BuildContainerInformationAsync(ContainerInformation item)
        {
            var containerSize = item.ContainerSize;
            var containerType = item.ContainerType;

            if (string.IsNullOrWhiteSpace(containerSize) && string.IsNullOrWhiteSpace(containerType))
            {
                var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(item.ContainerNo);
                if (msmContainer != null)
                {
                    containerSize = msmContainer.ContainerSizeCd;
                    containerType = msmContainer.ContainerTypeCd;
                }
            }

            bool containerIsExist = _containerDetailsList.Select(c => c.ContainerNo).ToList().Contains(item.ContainerNo);

            var matchedBooking = _tempTargetBookingContainerList
                .FirstOrDefault(x =>
                    x.ContainerSize == containerSize &&
                    x.ContainerType == containerType);

            if (matchedBooking == null || containerIsExist)
                _notExitContainerNoList.Add(item.ContainerNo);
            else
                _tempTargetBookingContainerList.Remove(matchedBooking);

            return new ContainerInformation
            {
                ContainerNo = item.ContainerNo,
                ContainerSize = containerSize,
                ContainerType = containerType,
                GateInDate = item.GateInDate,
                GateInTime = item.GateInTime
            };
        }

        private async Task RegisterButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RegisterButton_OnClickAsync));
            try
            {
                _invalidFormatContainerNoList = new();
                await ValidateContainerInformation(_containerInformationList);
                if (_errorMessagesList.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                CheckExportEmptyContainerCount();
                if (_errorMessagesList.Any())
                {
                    _showsErrorMessageModal = true;
                    await FocusOkButtonForErrorModalAsync();
                    return;
                }

                ValidateCheckDigit(_containerInformationList);
                if (_invalidFormatContainerNoList.Any())
                {
                    _showsContainerCheckDigitErrorModal = true;
                }
                else
                {
                    await AddContainerDetailsList();
                    CloseExportEmptyContainerModal();
                    await RegisterMsmContainersAsync();
                }
            }
            catch (ArgumentException ex)
            {
                _showsContainerCheckDigitErrorModal = true;
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(RegisterButton_OnClickAsync));
        }

        private void CheckExportEmptyContainerCount()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _isExportEmptyContainerError = false;

                var sameContainerInfoCount = _containerInformationList.Where(c => _containerDetailsList.Select(x => x.ContainerNo).ToList().Contains(c.ContainerNo)).Count();

                var extraContainerInfo = _containerInformationList
                        .GroupBy(c => new { c.ContainerSize, c.ContainerType })
                        .Select(g => new
                        {
                            g.Key.ContainerSize,
                            g.Key.ContainerType,
                            RequiredCount = g.Count() - sameContainerInfoCount,
                            AvailableCount = _targetBookingContainerList.Where(c => string.IsNullOrWhiteSpace(c.VanInSeq))
                                .Count(x => x.ContainerSize == g.Key.ContainerSize && x.ContainerType == g.Key.ContainerType)
                        })
                        .FirstOrDefault(x => x.AvailableCount < x.RequiredCount);

                if (sameContainerInfoCount == _containerInformationList.Count())
                {
                    _isExportEmptyContainerError = true;

                    _errorMessagesList.Add($@"既に割付けられたコンテナが含まれています。<br>" + "コンテナの順番を変更する場合はBooking枠から削除後に実行してください。取り込みを実行しますか。");
                    return;
                }
                else if (extraContainerInfo != null)
                {
                    _isExportEmptyContainerError = true;
                    var missingCount = extraContainerInfo.RequiredCount - extraContainerInfo.AvailableCount;
                    _errorMessagesList.Add(
                            $"サイズ[{extraContainerInfo.ContainerSize}]タイプ[{extraContainerInfo.ContainerType}]のBooking枠が[{missingCount}]本足りません。取り込みを実行しますか。");
                    return;
                }
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask ValidateContainerInformation(List<ContainerInformation> containerInformationList)
        {
            Logger.WriteMethodStarted(_userName, nameof(ValidateContainerInformation));
            try
            {
                _notPerfetchContainerInformationList.Clear();

                _notPerfetchContainerInformationList = _containerInformationList.Where(s => string.IsNullOrWhiteSpace(s.ContainerNo) ||
                    string.IsNullOrWhiteSpace(s.ContainerType) || string.IsNullOrWhiteSpace(s.ContainerSize)).ToList();

                if (!IsExitContainerInformation())
                {
                    _errorMessagesList.Add("コンテナ情報が設定されていません。");
                    return;
                }

                foreach (var containerInfo in _notPerfetchContainerInformationList)
                {
                    if (string.IsNullOrWhiteSpace(containerInfo.ContainerNo))
                        _errorMessagesList.Add("「コンテナNo.」が入力されていません。");

                    if (string.IsNullOrWhiteSpace(containerInfo.ContainerSize))
                        _errorMessagesList.Add("「SZ」が選択されていません。");

                    if (string.IsNullOrWhiteSpace(containerInfo.ContainerType))
                        _errorMessagesList.Add("「TP」が選択されていません。");
                }
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateContainerInformation));
        }

        private bool IsExitContainerInformation()
        {
            return _containerInformationList?.Any(x => x is not null) ?? false;
        }

        private void ValidatePlusContainer()
        {
            _errorMessagesList.Clear();
            ResetInputItemBackColor();

            if (string.IsNullOrWhiteSpace(_selectValueInputContainerSize))
            {
                _containerSizeBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add("「サイズ」を選択してください。");
            }

            if (string.IsNullOrWhiteSpace(_selectValueInputContainerType))
            {
                _containerTypeBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add("「タイプ」を選択してください。");
            }
        }

        private void ResetInputItemBackColor()
        {
            _containerSizeBackColor = DefaultColor.BackColor;
            _containerTypeBackColor = DefaultColor.BackColor;
        }

        private void ResetBookingInputItemBackColor()
        {
            _bookingNoBackColor = DefaultColor.BackColor;
            _shippingLineBackColor = DefaultColor.BackColor;
            _podBackColor = DefaultColor.BackColor;
            _forwarderNmBackColor = DefaultColor.BackColor;
            _forwarderAddressBackColor = DefaultColor.BackColor;
            _consigneeNmBackColor = DefaultColor.BackColor;
            _remarksBackColor = DefaultColor.BackColor;
            _porBackColor = DefaultColor.BackColor;
            _polBackColor = DefaultColor.BackColor;
            _potBackColor = DefaultColor.BackColor;
            _quantityBackColor = DefaultColor.BackColor;
            _cargoWeightBackColor = DefaultColor.BackColor;
            _measurementBackColor = DefaultColor.BackColor;
        }

        private async ValueTask AddContainerDetailsList()
        {
            foreach (var container in _containerInformationList)
            {
                if (_notExitContainerNoList.Contains(container.ContainerNo))
                    continue;

                if (_containerDetailsList.Any(c => c.ContainerNo == container.ContainerNo && c.ContainerSize == container.ContainerSize && c.ContainerType == container.ContainerType))
                {
                    _showsErrorMessageModal = true;
                    _errorMessagesList.Add("同じコンテナNoが存在します。");
                    Logger.WriteMethodFinished(_userName);
                    await FocusOkButtonForErrorModalAsync();
                    return;
                }

                var nextSeq = _containerDetailsList
                   .Where(x => !string.IsNullOrWhiteSpace(x.VanInSeq))
                   .Select(x => Convert.ToInt32(x.VanInSeq))
                   .DefaultIfEmpty(0)
                   .Max() + 1;

                // Parse GateInDateTime
                var (gateInDateTime, gateInTimeParsed) = ParseGateInDateTime(container.GateInDate, container.GateInTime);

                var existingData = _containerDetailsList.FirstOrDefault(c =>
                    string.IsNullOrWhiteSpace(c.ContainerNo) &&
                    c.ContainerSize == container.ContainerSize &&
                    c.ContainerType == container.ContainerType &&
                    c.FreightformCd == "E");
                

                if (existingData != null && !string.IsNullOrWhiteSpace(container.ContainerNo))
                {
                    if (string.IsNullOrWhiteSpace(existingData.VanInSeq))
                        existingData.VanInSeq = nextSeq.ToString();

                    existingData.ContainerNo = container.ContainerNo;
                    existingData.GateInDate = gateInDateTime;
                    existingData.GateInTime = gateInTimeParsed;
                }
                else
                {
                    var containerDetail = new ContainerDetail
                    {
                        VanInSeq = nextSeq.ToString(),
                        ContainerNo = container.ContainerNo,
                        ContainerSize = container.ContainerSize,
                        ContainerType = container.ContainerType,
                        FreightformCd = "E",
                        GateInDate = gateInDateTime,
                        GateInTime = gateInTimeParsed
                    };
                    _containerDetailsList.Add(containerDetail);
                }

                if (_selectValueContainerSize == container.ContainerSize &&
                    _selectValueContainerType == container.ContainerType)
                {
                    _editContainerCount++;
                }
            }

            DisplayContainerCount();
            DisplayContainerOrder();
        }

        private (DateTime? gateInDateTime, DateTime? gateInTimeParsed) ParseGateInDateTime(string dateStr, string timeStr)
        {
            DateTime? gateInDateTime = null;
            DateTime? gateInTimeParsed = null;

            if (DateTime.TryParse(dateStr, out var date) &&
                TimeSpan.TryParse(timeStr, out var time))
            {
                gateInDateTime = date + time;

                if (DateTime.TryParse(timeStr, out var parsedTime))
                {
                    gateInTimeParsed = parsedTime;
                }
            }

            return (gateInDateTime, gateInTimeParsed);
        }


        private void CloseExportEmptyContainerModal()
        {
            DisplayOrder();
            ClearContainerInfo();
            ClearContainerInformationList();
            _selectedContainerDetailsList = new();
            LoadEditBookingDetail(new ContainerDetail());
            _fileName = "";
        }

        private void ValidateCheckDigit(string containerNo, bool isSaveContainerNo = false)
        {
            try
            {
                if (!containerNo.MatchesCheckDigitFormat())
                {
                    if (isSaveContainerNo)
                        _invalidFormatContainerNoList.Add(containerNo);
                    else
                        throw new ArgumentException();
                }
            }
            catch (ArgumentException ex)
            {
                if (isSaveContainerNo)
                    _invalidFormatContainerNoList.Add(containerNo);
                else
                    throw new ArgumentException();
            }
        }

        private async ValueTask ValidateContainerAsync(ContainerDetail editContainerDetail, string containerNo)
        {
            _errorMessagesList.Clear();

            var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(containerNo);
            if (msmContainer is null)
            {
                _errorMessagesList.Add(string.Format("コンテナ番号 [{0}]はシステムに登録されていません。", containerNo));
                return;
            }

            if (msmContainer.ContainerSizeCd != editContainerDetail.ContainerSize || msmContainer.ContainerTypeCd != editContainerDetail.ContainerType)
            {
                _errorMessagesList.Add("サイズまたはタイプがコンテナマスタの情報と違います。");
                return;
            }
        }

        private void ValidateCheckDigit(List<ContainerInformation> containerInformationList)
        {
            foreach (var containerInformation in containerInformationList)
                ValidateCheckDigit(containerInformation.ContainerNo, true);
        }

        private void EditExportEmptyContainer()
        {
            foreach (var container in _SelectedContainerInformationList)
            {
                if (!IsSelectingMultipleExportEmptyContainer())
                    container.ContainerNo = _inputContainerNo;

                container.ContainerSize = _inputContainerSize;
                container.ContainerType = _inputContainerType;
                container.GateInDate = _gateInDateTime is null ? "" : _gateInDateTime.Value.ToString("yyyy/MM/dd");
                container.GateInTime = _gateInDateTime is null ? "00:00" : _gateInDateTime.Value.ToString("HH:mm");
            }
        }

        private bool IsSelectingMultipleExportEmptyContainer()
        {
            if (_SelectedContainerInformationList.Count() > 1)
                return true;

            return false;
        }

        public string SetShippingLineSelectBoxColor()
        {
            var shippingLineBackColor = $"background-color: {_shippingLineBackColor};";

            if (_selectedShippingLine.ShippingCd is not null)
                shippingLineBackColor = _msmShippingLinesList.CreateBackColorAndTextColorForHtmlStyle(_selectedShippingLine.ShippingCd);

            return shippingLineBackColor;
        }

        private string GetSelectedContainerInformationRowStyle(ContainerInformation containerInformation, int rowIndex)
        {
            if (_SelectedContainerInformationList.Contains(containerInformation))
            {
                return ListStyle.Row.Selected;
            }

            if (_notExitContainerNoList.Contains(containerInformation.ContainerNo))
            {
                return ListStyle.Row.NotExitBookingContainerSelected;
            }
            return "";
        }

        private string GetSelectedContainerDetailRowStyle(ContainerDetail containerDetail, int rowIndex)
        {
            return _selectedContainerDetailsList.Contains(containerDetail) ? ListStyle.Row.Selected : "";
        }

        private string GetSelectedContainerOrderRowStyle(ContainerOrder containerOrder, int rowIndex)
        {
            return _selectedContainerOrdersList.Contains(containerOrder) ? ListStyle.Row.Selected : "";
        }

        private async ValueTask RegisterMsmContainersAsync()
        {
            var containerType = "";
            Logger.WriteMethodStarted(_userName);
            try
            {
                foreach (var containerInfo in _containerDetailsList)
                {
                    containerType = containerInfo.ContainerType;
                    var naccsTypeChange = await MsmNaccsTypeChangeQueryService.FetchByContainerSizeAndContainerTypeAsync(containerInfo.ContainerSize, containerType);

                    var containerToSave = new MsmContainer
                    {
                        ContainerNo = containerInfo.ContainerNo,
                        ContainerSizeCd = containerInfo.ContainerSize,
                        ContainerTypeCd = containerInfo.ContainerType,
                        ContainerHeightCd = naccsTypeChange?.AomiContainerHeightCd
                    };

                    if (!string.IsNullOrWhiteSpace(containerToSave.ContainerNo))
                        await MsmContainerCommandService.SaveAsync(containerToSave);
                }
                _showsExportEmptyContainer = false;
            }
            catch (Exception)
            {
                _errorMessagesList.Add(string.Format("新規タンクコンテナのタイプ[ {0} ]については、高さが不明のためマスターの自動登録ができません。", containerType));
                _showsErrorMessageModal = true;
                _containerDetailsList.Clear();
                _containerOrderList.Clear();
                await FocusOkButtonForErrorModalAsync();
            }
            Logger.WriteMethodFinished(_userName);
        }

        public void PackageSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PackageSelectBox_OnChange));
            try
            {
                if (e == null) return;

                _beforeMstBooking.PackageCd = e.Value.ToString();
                _editValueCargoWeightUnit = e.Value.ToString();
                _selectedPackage = _packingStylesList.FindByPackageCd(_beforeMstBooking.PackageCd);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PackageSelectBox_OnChange));
        }

        public async Task DrayCd_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _beforeMstBooking.DrayNmJpn = "";

                if (string.IsNullOrWhiteSpace(e?.Value.ToString())) return;

                _beforeMstBooking.DrayCd = e?.Value.ToString();
                _beforeMstBooking.DrayNmJpn = _drayList.FindByDrayCd(_beforeMstBooking.DrayCd);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        public void TerminalCd_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _selectedTerminal.TerminalNmJpn = "";

                if (string.IsNullOrWhiteSpace(e?.Value.ToString())) return;

                _selectedTerminal.TerminalCd = e.Value.ToString();
                _selectedTerminal.TerminalNmJpn = _msmTerminalsList.FindTerminalNmJpnByTerminalCd(_selectedTerminal.TerminalCd);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        internal void ReturnPlaceSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ReturnPlaceSelectBox_OnChange));
            try
            {
                _chooseTerminal.TerminalNmJpn = "";

                if (string.IsNullOrWhiteSpace(e?.Value.ToString())) return;

                _chooseTerminal.TerminalCd = e.Value.ToString();
                _chooseTerminal.TerminalNmJpn = _msmTerminalsList.FindTerminalNmJpnByTerminalCd(_chooseTerminal.TerminalCd);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        public async Task ContainerNo_OnKeydownAsync(KeyboardEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _selectValueContainerHeight = "";

                if (e.Code != "Enter" && e.Code != "NumpadEnter" && e.Code != "Tab") return;

                ValidateCheckDigit(_selectValueContainerNo);

                var msmContainer = await MsmContainerQueryService.FetchByContainerNoAsync(_selectValueContainerNo);

                if (msmContainer is not null)
                {
                    _selectValueContainerSize = msmContainer.ContainerSizeCd;
                    _selectValueContainerType = msmContainer.ContainerTypeCd;
                    _selectValueContainerHeight = msmContainer.ContainerHeightCd;
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (ArgumentException ex)
            {
                _containerNo = _selectValueContainerNo;
                _isContainerCheckDigitOnly = true;
                _showsContainerCheckDigitErrorModal = true;
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private string FormatLocationForDisplay(string containerSize, string location)
        {
            var containerLocation = "";

            if (!string.IsNullOrWhiteSpace(location))
            {
                if (containerSize.Equals("20"))
                {
                    containerLocation = location.Substring(0, 2) + " " + location.Substring(2, 2) + "-" + location.Substring(4, 2) + "/\u00A0\u00A0-" +
                        location.Substring(6, 1);
                }
                else if (containerSize.Equals("40"))
                {
                    containerLocation = location.Substring(0, 2) + " " + location.Substring(2, 2) + "-" + location.Substring(4, 2) + "/" +
                        (Convert.ToInt32(location.Substring(4, 2)) + 1).ToString("00") + "-" + location.Substring(6, 1);
                }
            }

            return containerLocation;
        }

        private async Task StowReqCd_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _selectValueStowReqCd = "";
                _stowReqCd = 0;

                if (string.IsNullOrWhiteSpace(e?.Value.ToString())) return;

                _selectValueStowReqCd = e.Value.ToString();

                if (_selectValueStowReqCd == "指定")
                    _stowReqCd = 0;
                else if (_selectValueStowReqCd == "UD")
                    _stowReqCd = 1;
                else if (_selectValueStowReqCd == "OD")
                    _stowReqCd = 2;

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task FocusOkButtonForErrorModalAsync()
        {
            await Task.Delay(500);
            StateHasChanged();
            await _focusErrorModalOkButton.FocusAsync();
        }

        private async Task BookingNo_OnKeyupAsync(KeyboardEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_editValueBookingNo)) return;
            _editValueBookingNo = _editValueBookingNo.ToUpperInvariant();

            await InvokeAsync(StateHasChanged);
        }

        private void DisplayContainerCount()
        {
            foreach (ContainerOrder containerOrder in _containerOrderList)
            {
                containerOrder.ContainerCount = _containerDetailsList?.FindAll(c => !string.IsNullOrWhiteSpace(c.ContainerNo) && c.ContainerSize == containerOrder.ContainerSize && c.ContainerType == containerOrder.ContainerType).Count ?? 0;
            }
        }

        private async Task BtnMinus_OnClick(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (_editContainerCount < 0) return;

                ValidateMinusContainer();
                if (_errorMessagesList.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                var containerFoundIndex = _containerOrderList.FindIndex(x => x.ContainerSize == _selectValueInputContainerSize && x.ContainerType == _selectValueInputContainerType);

                if (containerFoundIndex >= 0 && _containerOrderList[containerFoundIndex].ContainerCount == 0)
                    _containerOrderList.RemoveAt(containerFoundIndex);
                else if (containerFoundIndex >= 0)
                    _containerOrderList[containerFoundIndex].Count = _containerOrderList[containerFoundIndex].ContainerCount;

                DisplayOrder();

                _containerDetailsList.RemoveAll(x => string.IsNullOrWhiteSpace(x.ContainerNo) && x.ContainerSize == _selectValueInputContainerSize && x.ContainerType == _selectValueInputContainerType);

                _editContainerCount = 0;

            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ValidateMinusContainer()
        {
            _errorMessagesList.Clear();
            ResetInputItemBackColor();

            if (string.IsNullOrWhiteSpace(_selectValueInputContainerSize) || string.IsNullOrWhiteSpace(_selectValueInputContainerType))
            {
                _containerTypeBackColor = DefaultColor.ErrorColor;
                _containerSizeBackColor = DefaultColor.ErrorColor;
                _errorMessagesList.Add("「Booking Order」リストを選択してください。");
            }
        }

        private async Task BtnContainerUpdate_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsConfirmationModal = false;

                ValidateContainerNoDuplication();
                if (_errorMessagesList.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                if ((_beforeMstBooking.PortScheduleId ?? PortscheduleId) is int portscheduleId)
                {
                    _mstPortschedule = await MstPortscheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync(portscheduleId, _operatorCd);
                }

                if (_mstPortschedule == null)
                {
                    _errorMessagesList.Add("入港予定IDが取得できませんでした。");
                    _showsErrorMessageModal = true;
                    return;
                }

                await SaveBookingContainerChangesAsync();

                _showsContainerSavedMessageModal = true;
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task CloseContainerSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await InitializeAsync();
                _showsContainerSavedMessageModal = false;
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add(ErrorMessage._unexpectedException);
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodStarted(_userName);
        }

        private async ValueTask SaveBookingContainerChangesAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var bookingContainerChanges = new BookingContainerChanges
                {
                    BookingId = _beforeMstBooking.BookingId,
                    OperatorCd = _operatorCd,
                    ContainerDetailsList = _containerDetailsList,
                    ContainerHeightList = _containerHeightsList,
                    ContainerWeightList = _containerWeightsList,
                    SelectedShippingLine = _selectedShippingLine,
                    EditValueBookingNo = _editValueBookingNo,
                    EditValueVoyageNo = _editValueVoyageNo,
                    MsmOperator = _msmOperator,
                    MsmTerminalList = _msmTerminalsList,
                    MstPortschedule = _mstPortschedule,
                    SelectedHsItem = _selectedHsItem,
                    SelectedVessel = _selectedVessel,
                    SelectValueFreightformCd = _selectValueFreightformCd,
                    SelectValuePackageCd = _selectValuePackageCd,
                    SelectVentilationOpeningDiv = _ventilationOpeningDiv,
                    SelectGrossWeight = _selectGrossWeight,
                    Pol = _selectedPol.PortCd,
                    Pod = _selectedPod.PortCd,
                    Pot = _selectedPot.PortCd,
                    FinalDestinationCd = _selectedFinalDestinationCd.PortCd,
                };

                await BookingSaveTransactionService.MS017BookingContainerInformationAsync(bookingContainerChanges, _userName);
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        public async Task AddExportEmptyContainerButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _isExportEmptyContainerError = false;
                _showsErrorMessageModal = false;
                _errorMessagesList.Clear();

                await AddContainerDetailsList();
                CloseExportEmptyContainerModal();

                if (!_errorMessagesList.Any())
                    await RegisterMsmContainersAsync();
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add(ErrorMessage._unexpectedException);
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodStarted(_userName);
        }

        private void BtnAllClear_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (_containerDetailsList.Any())
                {
                    _containerDetailsList.ForEach(x =>
                    {
                        if (!string.IsNullOrWhiteSpace(x.VanInSeq) && string.IsNullOrWhiteSpace(x.YardLocation))
                        {
                            x.VanInSeq = "";
                            ClearBookingDetail(x);
                        }
                    });

                    DisplayContainerOrder();
                }
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BtnContainerDetailsListDownload_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (!_containerDetailsList.Any())
                {
                    _errorMessagesList.Add("コンテナ リストが存在しません。");
                    _showsErrorMessageModal = true;
                    return;
                }

                await DownloadContainerDetailsListReportFileAsync();
            }
            catch (Exception ex)
            {
                _errorMessagesList.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async ValueTask DownloadContainerDetailsListReportFileAsync()
        {
            DisplayContainerOrder();
            var exportStream = await _excelWriter.ExcelWriter(_containerDetailsList);
            using var fileStream = new StreamWriter(exportStream, Encoding.UTF8);

            fileStream.Flush();
            exportStream.Position = 0;
            var fileName = $"ContainerDetailList.xlsx";
            await FileDownloader.DownloadAsync(exportStream, fileName);
        }
    }
}
