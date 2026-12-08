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
using MS_WEB.Shared.Exceptions;

namespace MS_WEB.Pages.MS019
{
    public partial class MS019 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS019;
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
        public ILogger<MS019> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; } = null!;

        private IMs019ExcelReader _excelReader = new Ms019ExcelReader();

        [Parameter]
        public int PortscheduleId { get; set; } = 0;
        [Parameter]
        public int? BookingId { get; set; }
        [Parameter]
        public EventCallback OnAfterSaved { get; set; }

        #region
        private List<MsmVessel> _msmVessels = new();
        private List<MsmShippingLine> _msmShippingLines = new();
        private List<MsmPort> _msmPorts = new();
        private List<MsmCommon> _serviceTypes = new();
        private List<MsmHsItem> _msmHsItems = new();
        private List<MsmCommon> _packingStyles = new();
        private List<MsmCommon> _containerSizes = new();
        private List<MsmCommon> _containerTypes = new();
        private List<MsmCommon> _containerHeights = new();
        private List<MsmCommon> _containerWeights = new();
        private List<MsmContainer> _msmContainers = new();
        private List<MsmImdgUn> _imdgUns = new();
        private List<MsmCommon> _containerGrades = new();
        private List<MsmCommon> _specialRemarkCds = new();
        private List<MsmCommon> _ventilationStatus = new();
        private List<MsmTerminal> _msmTerminals = new();
        private List<MstContainer> _bookingContainerList = new();
        private List<ContainerOrder> _containerOrderList = new();
        private List<ContainerDetail> _containerDetailsList = new();
        private List<ContainerInformation> _exportEmptyContainers = new();
        private List<ContainerInformation> _selectedExportEmptyContainers = new();
        private List<MstPortschedule> _mstPortschedules = new();
        private List<MstPortschedule> _mstPortScheduleList = new();
        private List<string> _errorMessages = new();
        private List<string> _containerList = new();
        private List<ContainerOrder> _selectedContainerOrders = new();
        private List<ContainerDetail> _selectedContainerDetails = new();

        private User _user;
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

        private const int MAXINT_BOOKING_NO = 35;
        private const int MAXINT_FORWARDER_NM = 50;
        private const int MAXINT_FORWARDER_ADDRESS = 100;
        private const int MAXINT_CONSIGNEE_NM = 50;
        private const int MAXINT_REMARKS = 100;
        private const string COLORCODE_BLACK = "#000000";
        private const string COLORCODE_WHITE = "#ffffff";
        private const string PLACEHOLDER_COMBO = "選択してください";
        private string _bookingNoBackColor = DefaultColor.BackColor;
        private string _shippingLineBackColor = DefaultColor.BackColor;
        private string _podBackColor = DefaultColor.BackColor;
        private string _finalDestinationCdBackColor = DefaultColor.BackColor;
        private string _forwarderNmBackColor = DefaultColor.BackColor;
        private string _forwarderAddressBackColor = DefaultColor.BackColor;
        private string _consigneeNmBackColor = DefaultColor.BackColor;
        private string _remarksBackColor = DefaultColor.BackColor;
        private string _porBackColor = DefaultColor.BackColor;
        private string _polBackColor = DefaultColor.BackColor;
        private string _potBackColor = DefaultColor.BackColor;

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
        private string _selectValueFreightformCd = "";
        private string _selectValueDsServiceCd = "";
        private string _selectValueLdServiceCd = "";
        private string _selectValuePackageCd = "";
        private string _editValueForwarderNm = "";
        private string _editValueForwarderAddress = "";
        private string _editValueConsigneeNm = "";
        private string _editValueRemarks = "";
        private string _selectValueContainerSize = "";
        private string _selectValueContainerType = "";
        private string _selectVentOpenRateBackColor;
        private string _containerNo = "";
        private string _containerSize = "";
        private string _containerType = "";
        private string _selectValueContainerNo = "";
        private string _selectValueDangerImdg1 = "";
        private string _selectValueDangerImdg2 = "";
        private string _selectValueDangerImdg3 = "";
        private string _selectValueDangerImdg4 = "";
        private string _selectValueDangerImdg5 = "";
        private string _selectValueRankCd = "";
        private string _selectValueDangerUn1 = "";
        private string _selectValueDangerUn2 = "";
        private string _selectValueDangerUn3 = "";
        private string _selectValueDangerUn4 = "";
        private string _selectValueDangerUn5 = "";
        private string _selectValueSpecialRemarksCd = "";
        private string _editAmountOfVentilation = "";
        private string _editValueSetTemperature = "";
        private string _editValueCarrierJp = "";
        private string _selectValuePickupPlace = "";
        private string _selectValueReceiptPlace = "";
        private string _editValueMovement = "";
        private string _containerSizeBackColor = DefaultColor.BackColor;
        private string _containerTypeBackColor = DefaultColor.BackColor;
        private string _gateInDateBackColor = DefaultColor.BackColor;

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _showsExportEmptyContainer = false;
        private bool _showsContainerCheckDigitErrorModal = false;

        private int _selectValueIsDummy = 0;
        private int _selectValueCyoOrCyaFlg = 0;
        private int _selectValueOnceLandFlg = 0;
        private int _selectValueCoastalTransportFlg = 0;
        private int _selectVentOpenRate = 0;
        private int _selectValueCurrentReeferUnit = 0;
        private int _selectValuePrecool = 0;
        private int _selectValueAsDryFlg = 0;
        private int _editValueOverTop = 0;
        private int _editValueOverLengthFront = 0;
        private int _editValueOverLengthAfter = 0;
        private int _editValueOverWideLeft = 0;
        private int _editValueOverWideRight = 0;
        private int _editContainerCount = 0;

        private DateTime? _editValuePickDt;
        private DateTime? _editValuePreEmplacementDate;
        private DateTime? _gateInDateTime;
        private DateTime? _gateInDate;
        private DateTime? _gateInTime;

        private decimal? _selectGrossWeight;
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
                _errorMessages.Add("予期せぬ障害が発生しました。");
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
                _selectedVessel = _msmVessels.SingleOrDefault(msmVessel => msmVessel.VesselCd == value) ?? new();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(VesselCdSelectBox_OnChange));
        }

        internal void ShippingCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ShippingCdSelectBox_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;
                _selectedShippingLine = _msmShippingLines.SingleOrDefault(msmShippingLine => msmShippingLine.ShippingCd == value) ?? new();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ShippingCdSelectBox_OnChange));
        }

        internal void FreightformCdRadio_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(FreightformCdRadio_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;
                _selectValueFreightformCd = value;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FreightformCdRadio_OnChange));
        }

        public void IsDummyCheckbox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(IsDummyCheckbox_OnChange));
            try
            {
                _selectValueIsDummy = (bool?)e?.Value == true ? 1 : 0;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(IsDummyCheckbox_OnChange));
        }

        internal void PorSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PorSelectBox_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;

                _selectedPor = _msmPorts.SingleOrDefault(msmPort => msmPort.PortCd == value) ?? new();

                if (String.IsNullOrWhiteSpace(_selectedPor.PortCd))
                    _selectedPor.PortCd = value;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PorSelectBox_OnChange));
        }

        public void CyoOrCyaFlgCheckbox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(CyoOrCyaFlgCheckbox_OnChange));
            try
            {
                _selectValueCyoOrCyaFlg = (bool?)e?.Value == true ? 1 : 0;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CyoOrCyaFlgCheckbox_OnChange));
        }

        public void OnceLandFlgCheckbox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(OnceLandFlgCheckbox_OnChange));
            try
            {
                _selectValueOnceLandFlg = (bool?)e?.Value == true ? 1 : 0;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(OnceLandFlgCheckbox_OnChange));
        }

        public void CoastalTransportFlgCheckbox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(CoastalTransportFlgCheckbox_OnChange));
            try
            {
                _selectValueCoastalTransportFlg = (bool?)e?.Value == true ? 1 : 0;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CoastalTransportFlgCheckbox_OnChange));
        }

        internal void PolSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PolSelectBox_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;
                _selectedPol = _msmPorts.SingleOrDefault(msmPort => msmPort.PortCd == value) ?? new();

                if (String.IsNullOrWhiteSpace(_selectedPol.PortCd))
                    _selectedPol.PortCd = value;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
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
                _selectedPot = _msmPorts.SingleOrDefault(msmPort => msmPort.PortCd == value) ?? new();

                if (String.IsNullOrWhiteSpace(_selectedPot.PortCd))
                    _selectedPot.PortCd = value;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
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
                _selectedPod = _msmPorts.SingleOrDefault(msmPort => msmPort.PortCd == value) ?? new();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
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
                _selectedFinalDestinationCd = _msmPorts.SingleOrDefault(msmPort => msmPort.PortCd == value) ?? new();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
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
                _selectedHsItem = _msmHsItems.SingleOrDefault(msmHsItem => msmHsItem.HsCd == value) ?? new();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(HsCdSelectBox_OnChange));
        }

        public async void SecondVesselCdSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(SecondVesselCdSelectBox_OnChange));

            try
            {
                if (e == null) return;

                if (e.Value.ToString() == "指定なし")
                    _beforeMstBooking.SecondVesselCd = string.Empty;
                else
                    _beforeMstBooking.SecondVesselCd = e.Value.ToString();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(SecondVesselCdSelectBox_OnChange));
        }

        public string ShowNoData()
        {
            return "指定なし";
        }

        private void ContainerOrdersTable_RowClick(DataGridRowClickEventArgs<ContainerOrder> selectRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerOrdersTable_RowClick));
            try
            {
                ContainerOrder previousItem = _selectedContainerOrders.FirstOrDefault();

                if (selectRow.Item != null && selectRow.Item.Equals(previousItem))
                {
                    _selectedContainerOrders.Clear();
                }
                else
                {
                    _selectedContainerOrders.Clear();
                    _selectedContainerOrders.Add(selectRow.Item);
                }

                _selectValueContainerSize = selectRow.Item.ContainerSize;
                _selectValueContainerType = selectRow.Item.ContainerType;
                _editContainerCount = selectRow.Item.Count;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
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
                ValidateContainerOrder();
                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                var containerFoundIndex = _containerOrderList.FindIndex(x => x.ContainerSize == _selectValueContainerSize && x.ContainerType == _selectValueContainerType);

                if (containerFoundIndex >= 0)
                {
                    _editContainerCount = _editContainerCount + _containerOrderList[containerFoundIndex].Count;

                    _containerOrderList[containerFoundIndex].Count += _editContainerCount;
                }
                else
                {
                    var containerOder = new ContainerOrder();
                    containerOder.ContainerSize = _selectValueContainerSize;
                    containerOder.ContainerType = _selectValueContainerType;
                    containerOder.Count = _editContainerCount;
                    _containerOrderList.Add(containerOder);
                }

                DisplayOrder();

                for (int i = 0; i < _editContainerCount; i++)
                {
                    _containerDetailsList.Add(new ContainerDetail
                    {
                        ContainerSize = _selectValueContainerSize,
                        ContainerType = _selectValueContainerType,
                    });
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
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

        internal void CurrentReeferUnitRadio_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(CurrentReeferUnitRadio_OnChange));
            try
            {
                if (e?.Value == EnumCurrentReeferUnit.C.ToString())
                    _selectValueCurrentReeferUnit = 0;
                else
                    _selectValueCurrentReeferUnit = 1;

            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(CurrentReeferUnitRadio_OnChange));
        }

        public void PrecoolCheckbox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PrecoolCheckbox_OnChange));
            try
            {
                _selectValuePrecool = (bool?)e?.Value == true ? 1 : 0;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(PrecoolCheckbox_OnChange));
        }

        public void AsDryFlgCheckbox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(AsDryFlgCheckbox_OnChange));
            try
            {
                _selectValueAsDryFlg = (bool?)e?.Value == true ? 1 : 0;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AsDryFlgCheckbox_OnChange));
        }

        public async Task BtnOK_OnClickAsync(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnOK_OnClickAsync));
            try
            {
                if (_containerDetailsList.SingleOrDefault(c => c.Editing) is not ContainerDetail editContainerDetail) return;

                string[] containers = _selectValueContainerNo.Split(' ');

                var containerNoIndex = 0;
                var containerSizeIndex = 1;
                var containerTypeIndex = 2;

                if (containers.Length > 1)
                {
                    _containerNo = containers[containerNoIndex].Trim().ToString();
                    _containerSize = containers[containerSizeIndex].Trim().ToString();
                    _containerType = containers[containerTypeIndex].Trim().ToString();
                }
                else
                {
                    _containerNo = _selectValueContainerNo;
                    _containerSize = "";
                    _containerType = "";
                }

                var sameContainer = _selectedContainerDetails.Any(c => c.ContainerNo == _containerNo);

                if (!sameContainer)
                {
                    var hasContainer = _containerDetailsList.Any(c => c.ContainerNo == _containerNo);

                    if (hasContainer)
                    {
                        _showsErrorMessageModal = true;
                        _errorMessages.Add("同じコンテナNoが存在します。");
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
                    _errorMessages.Add("同じコンテナNoが別Bookingに存在します。");
                    Logger.WriteMethodFinished(_userName, nameof(BtnOK_OnClickAsync));
                    return;
                }

                if (!string.IsNullOrWhiteSpace(_containerSize) && !string.IsNullOrWhiteSpace(_containerType))
                {
                    var isSameSizeTypeExist = _selectedContainerDetails.Any(c => c.ContainerSize == _containerSize && c.ContainerType == _containerType);
                    if (!isSameSizeTypeExist)
                    {
                        _showsErrorMessageModal = true;
                        _errorMessages.Add("サイズまたはタイプがコンテナマスタの情報と違います。");
                        Logger.WriteMethodFinished(_userName, nameof(BtnOK_OnClickAsync));
                        return;
                    }
                }

                var minVentOpenRate = 0;
                var maxVentOpenRate = 100;
                if (_selectVentOpenRate < minVentOpenRate || _selectVentOpenRate > maxVentOpenRate)
                {
                    _showsErrorMessageModal = true;
                    _errorMessages.Add("ベンチレーションは整数の値（0～100）で入力してください。");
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
                ModifyEditBookingDetail(editContainerDetail, _containerNo);
                await InvokeAsync(StateHasChanged);
            }
            catch (ArgumentException ex)
            {
                _showsContainerCheckDigitErrorModal = true;
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnOK_OnClickAsync));
        }

        private void ContinueContainerRegistration()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                //輸出空コンテナ取り込み子画面(リストに反映) or Booking画面(既存データを編集)か
                switch (_showsExportEmptyContainer)
                {
                    case true:
                        AddContainerDetailsList();
                        CloseExportEmptyContainerModal();
                        break;

                    case false:
                        var editContainerDetail = _containerDetailsList.SingleOrDefault(c => c.Editing);
                        if (editContainerDetail is null) return;
                        ModifyEditBookingDetail(editContainerDetail, _containerNo);
                        break;
                }

                StateHasChanged();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(AsDryFlgCheckbox_OnChange));
        }

        internal void BtnClear_OnClick(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnClear_OnClick));
            try
            {
                if (_selectedContainerDetails.Any())
                    ClearBookingDetail(_selectedContainerDetails.First());
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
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
                containerDetail.ContainerNo = "";
                containerDetail.VanFlg = 0;
                containerDetail.RankCd = "";
                containerDetail.SpecialRemarksCd = "";
                containerDetail.DangerImdg1 = "";
                containerDetail.DangerImdg2 = "";
                containerDetail.DangerImdg3 = "";
                containerDetail.DangerImdg4 = "";
                containerDetail.DangerImdg5 = "";
                containerDetail.DangerUn1 = "";
                containerDetail.DangerUn2 = "";
                containerDetail.DangerUn3 = "";
                containerDetail.DangerUn4 = "";
                containerDetail.DangerUn5 = "";
                containerDetail.CurrentReeferTemp = "";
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
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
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
                if (_containerDetailsList.SingleOrDefault(c => c.Editing) is not ContainerDetail editContainerDetail) return;
                if (await ExistsWorkResultAsync(editContainerDetail))
                {
                    _showsErrorMessageModal = true;
                    Logger.WriteMethodFinished(_userName, nameof(BtnMinus_OnClickAsync));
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
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnMinus_OnClickAsync));
        }

        private async Task BtnExportEmptyContainer_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnExportEmptyContainer_OnClickAsync));
            try
            {
                ClearContainerInfo();
                _showsExportEmptyContainer = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(BtnExportEmptyContainer_OnClickAsync));
        }

        private void ContainerDetailsTable_RowClick(DataGridRowClickEventArgs<ContainerDetail> selectRow)
        {
            Logger.WriteMethodStarted(_userName, nameof(ContainerDetailsTable_RowClick));
            try
            {
                ContainerDetail previousItem = _selectedContainerDetails.FirstOrDefault();

                if (selectRow.Item != null && selectRow.Item.Equals(previousItem))
                {
                    _selectedContainerDetails.Clear();
                }
                else
                {
                    _selectedContainerDetails.Clear();
                    _selectedContainerDetails.Add(selectRow.Item);
                }

                _containerDetailsList.ForEach(c => c.Editing = false);
                selectRow.Item.Editing = true;
                _selectValueContainerSize = selectRow.Item.ContainerSize;
                _selectValueContainerType = selectRow.Item.ContainerType;
                _editContainerCount = _containerOrderList
                    .FirstOrDefault(o =>
                        o.ContainerSize == _selectValueContainerSize
                        && o.ContainerType == _selectValueContainerType)
                    ?.Count ?? 0;
                LoadEditBookingDetail(selectRow.Item);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ContainerDetailsTable_RowClick));
        }

        public void BtnSave_OnClick(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BtnSave_OnClick));
            try
            {
                ValidateBooking();

                if (_errorMessages.Any())
                {
                    _showsErrorMessageModal = true;
                    return;
                }

                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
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
                if (_errorMessages.Any())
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
                    _errorMessages.Add("入港予定IDが取得できませんでした。");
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
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        public void CloseConfirmationModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _showsConfirmationModal = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add(ErrorMessage._unexpectedException);
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        public async Task CloseSavedMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await InitializeAsync();
                _showsSavedMessageModal = false;
                await OnAfterSaved.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add(ErrorMessage._unexpectedException);
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        public void CloseErrorMessageModalButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                _showsErrorMessageModal = false;
                _errorMessages.Clear();
            }
            catch (Exception ex)
            {
                _errorMessages.Add(ErrorMessage._unexpectedException);
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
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
                _msmVessels = await MsmVesselQueryService.FetchAllAsync();
                _msmShippingLines = await MsmShippingLineQueryService.FetchAllAsync();
                _msmPorts = await MsmPortQueryService.FetchByPortOfCallFlgAsync();
                _serviceTypes = await MsmCommonQueryService.FetchDsServiceCdsAsync();
                _msmHsItems = await MsmHsItemQueryService.FetchAllAsync();
                _packingStyles = await MsmCommonQueryService.FetchPackageCdsAsync();
                _containerSizes = await MsmCommonQueryService.FetchContainerSizesAsync();
                _containerTypes = await MsmCommonQueryService.FetchContainerTypesAsync();
                _containerHeights = await MsmCommonQueryService.FetchContainerHeightsAsync();
                _containerWeights = await MsmCommonQueryService.FetchTareAndMaxGrossWeightsAsync();
                _msmContainers = await MsmContainerQueryService.FetchAllAsync();
                _imdgUns = await MsmImdgUnQueryService.FetchAllAsync();
                _containerGrades = await MsmCommonQueryService.FetchContainerGradesAsync();
                _specialRemarkCds = await MsmCommonQueryService.FetchSpecialRemarkCdsAsync();
                _ventilationStatus = await MsmCommonQueryService.FetchVentilationStatusAsync();
                _msmTerminals = await MsmTerminalQueryService.FetchAllAsync();
                _mstPortScheduleList = await MstPortscheduleQueryService.FetchPortScheduleAsync();
                _mstPortschedules = _mstPortScheduleList.DistinctBy(x => x.VesselCd).ToList();

                var portSchdedule = new MstPortschedule()
                {
                    VesselCd = "指定なし",
                };

                _mstPortschedules.Insert(0, portSchdedule);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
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
                _selectedVessel = _msmVessels.SingleOrDefault(msmVessel => msmVessel.VesselCd == _mstPortschedule?.VesselCd) ?? new();
                _editValueVoyageNo = _mstPortschedule?.ExpVoyageNo ?? "";

                if (IsEditMode())
                    await LoadCurrentBookingAsync();
                else
                    SetNewBooking();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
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

                _selectedShippingLine = _msmShippingLines.SingleOrDefault(msmShippingLine => msmShippingLine.ShippingCd == _beforeMstBooking.ShippingCd) ?? new();
                _editValueBookingNo = _beforeMstBooking.BookingNo ?? "";
                _selectValueFreightformCd = _beforeMstBooking.FreightformCd ?? EnumFreightformCd.E.ToString();
                _selectValueIsDummy = _beforeMstBooking.IsDummy ?? false ? 1 : 0;
                _selectedPor = _msmPorts.SingleOrDefault(msmPort => msmPort.PortCd == _beforeMstBooking.Por) ?? new();
                _selectValueCyoOrCyaFlg = _beforeMstBooking.CyoOrCyaFlg ?? 1;
                _selectValueOnceLandFlg = _beforeMstBooking.OnceLandFlg ?? 0;
                _selectValueCoastalTransportFlg = _beforeMstBooking.CoastalTransportFlg ?? 0;
                _selectedPol = _msmPorts.SingleOrDefault(msmPort => msmPort.PortCd == _beforeMstBooking.Pol) ?? new();
                _selectedPot = _msmPorts.SingleOrDefault(msmPort => msmPort.PortCd == _beforeMstBooking.Pot) ?? new();
                _selectedPod = _msmPorts.SingleOrDefault(msmPort => msmPort.PortCd == _beforeMstBooking.Pod) ?? new();
                _selectedFinalDestinationCd = _msmPorts.SingleOrDefault(msmPort => msmPort.PortCd == _beforeMstBooking.FinalDestinationCd) ?? new();
                _selectValueDsServiceCd = _beforeMstBooking.DsServiceCd ?? "";
                _selectValueLdServiceCd = _beforeMstBooking.LdServiceCd ?? "";
                _selectedHsItem = _msmHsItems.SingleOrDefault(msmHsItem => msmHsItem.HsCd == _beforeMstBooking.HsCd) ?? new();
                _selectValuePackageCd = _beforeMstBooking.PackageCd ?? "";
                _editValueForwarderNm = _beforeMstBooking.ForwarderNm ?? "";
                _editValueForwarderAddress = _beforeMstBooking.ForwarderAddress ?? "";
                _editValueConsigneeNm = _beforeMstBooking.ConsigneeNm ?? "";
                _editValueRemarks = _beforeMstBooking.Remarks ?? "";
                _selectValueReceiptPlace = _beforeMstBooking.ReceiptPlaceCd ?? "";
                _editValueSetTemperature = _beforeMstBooking.SetTemperature ?? "";

                if (_beforeMstBooking.TemperatureUnit == "F")
                    _selectValueCurrentReeferUnit = 1;

                _selectValueContainerSize = _containerSizes
                    .OrderBy(c => c.CommonCd)
                    .FirstOrDefault(c => !string.IsNullOrWhiteSpace(c.CommonCd))?.CommonCd
                    ?? "";
                _selectValueContainerType = _containerTypes
                    .OrderBy(c => c.CommonCd)
                    .FirstOrDefault(c => !string.IsNullOrWhiteSpace(c.CommonCd))?.CommonCd
                    ?? "";
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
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
                var mstPermissions = await MstPermissionQueryService.FetchAllMstPermissionAsync();
                _msmTerminals = await MsmTerminalQueryService.FetchAllAsync();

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
                            Count = 1,
                        });
                    }
                    _containerDetailsList.Add(new ContainerDetail
                    {
                        ContainerInfoId = bookingContainer.ContainerInfoId,
                        ContainerSize = bookingContainer.ContainerSize,
                        ContainerType = bookingContainer.ContainerType,
                        ContainerNo = bookingContainer.ContainerNo,
                        DangerImdg1 = bookingContainer.DangerImdg1,
                        DangerImdg2 = bookingContainer.DangerImdg2,
                        DangerImdg3 = bookingContainer.DangerImdg3,
                        DangerImdg4 = bookingContainer.DangerImdg4,
                        DangerImdg5 = bookingContainer.DangerImdg5,
                        RankCd = bookingContainer.RankCd,
                        DangerUn1 = bookingContainer.DangerUn1,
                        DangerUn2 = bookingContainer.DangerUn2,
                        DangerUn3 = bookingContainer.DangerUn3,
                        DangerUn4 = bookingContainer.DangerUn4,
                        DangerUn5 = bookingContainer.DangerUn5,
                        SpecialRemarksCd = bookingContainer.SpecialRemarksCd,
                        VentOpenRate = bookingContainer.VentOpenRate,
                        AmountOfVentilation = bookingContainer.AmountOfVentilation,
                        CurrentReeferTemp = bookingContainer.CurrentReeferTemp,
                        CurrentReeferUnit = bookingContainer.CurrentReeferUnit,
                        Precool = bookingContainer.Precool,
                        AsDryFlg = bookingContainer.AsDryFlg,
                        OverTop = bookingContainer.OverTop,
                        OverLengthFront = bookingContainer.OverLengthFront,
                        OverLengthAfter = bookingContainer.OverLengthAfter,
                        OverWideLeft = bookingContainer.OverWideLeft,
                        OverWideRight = bookingContainer.OverWideRight,
                        CarrierJp = bookingContainer.CarrierJp,
                        ReturnPlaceCd = bookingContainer.ReturnPlaceCd,
                        ReturnPlaceNm = _msmTerminals.FirstOrDefault(t => t.TerminalCd == bookingContainer.ReturnPlaceCd)
                            ?.TerminalNmJpn,
                        PickupPlaceCd = bookingContainer.PickupPlaceCd,
                        PickupPlaceNm = _msmTerminals.FirstOrDefault(t => t.TerminalCd == bookingContainer.PickupPlaceCd)
                            ?.TerminalNmJpn,
                        Movement = bookingContainer.Movement,
                        PreEmplacementDate = bookingContainer.PreEmplacementDate,
                        VanFlg = bookingContainer.VanFlg,
                        PickDt = mstPermissions.FirstOrDefault(p => p.DeleteFlg == 0 && p.ContainerInfoId == bookingContainer.ContainerInfoId)
                            ?.PickDt,
                        CreateDt = bookingContainer.CreateDt,
                        UpdateDt = bookingContainer.UpdateDt,
                        GrossWeight = Convert.ToInt32(bookingContainer.GrossWeight),
                        GateInDate = mstPermissions.FirstOrDefault(p => p.DeleteFlg == 0 && p.ContainerInfoId == bookingContainer.ContainerInfoId)
                            ?.GateInDate,
                        GateInTime = mstPermissions.FirstOrDefault(p => p.DeleteFlg == 0 && p.ContainerInfoId == bookingContainer.ContainerInfoId)
                            ?.GateInDate
                    });
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(FetchBookingContainersAsync));
        }

        private void ModifyEditBookingDetail(ContainerDetail containerDetail, string containerNo)
        {
            Logger.WriteMethodStarted(_userName, nameof(ModifyEditBookingDetail));
            try
            {
                if (string.IsNullOrWhiteSpace(containerNo))
                    containerDetail.VanFlg = 0;
                else if (containerDetail.ContainerNo != containerNo)
                    containerDetail.VanFlg = 1;

                containerDetail.ContainerNo = containerNo;
                containerDetail.DangerImdg1 = _selectValueDangerImdg1;
                containerDetail.DangerImdg2 = _selectValueDangerImdg2;
                containerDetail.DangerImdg3 = _selectValueDangerImdg3;
                containerDetail.DangerImdg4 = _selectValueDangerImdg4;
                containerDetail.DangerImdg5 = _selectValueDangerImdg5;
                containerDetail.RankCd = _selectValueRankCd;
                containerDetail.DangerUn1 = _selectValueDangerUn1;
                containerDetail.DangerUn2 = _selectValueDangerUn2;
                containerDetail.DangerUn3 = _selectValueDangerUn3;
                containerDetail.DangerUn4 = _selectValueDangerUn4;
                containerDetail.DangerUn5 = _selectValueDangerUn5;
                containerDetail.SpecialRemarksCd = _selectValueSpecialRemarksCd;
                containerDetail.VentOpenRate = _selectVentOpenRate;
                containerDetail.AmountOfVentilation = _editAmountOfVentilation;
                containerDetail.GrossWeight = _selectGrossWeight;
                containerDetail.CurrentReeferTemp = _editValueSetTemperature;
                containerDetail.CurrentReeferUnit = _selectValueCurrentReeferUnit;
                containerDetail.Precool = _selectValuePrecool;
                containerDetail.AsDryFlg = _selectValueAsDryFlg;
                containerDetail.OverTop = _editValueOverTop;
                containerDetail.OverLengthFront = _editValueOverLengthFront;
                containerDetail.OverLengthAfter = _editValueOverLengthAfter;
                containerDetail.OverWideLeft = _editValueOverWideLeft;
                containerDetail.OverWideRight = _editValueOverWideRight;
                containerDetail.PickDt = _editValuePickDt;
                containerDetail.CarrierJp = _editValueCarrierJp;
                containerDetail.PickupPlaceCd = _selectValuePickupPlace;
                containerDetail.PickupPlaceNm = _msmTerminals.
                    FirstOrDefault(t =>
                        t.TerminalType == 2
                        && t.TerminalCd == _selectValuePickupPlace)
                    ?.TerminalNmJpn;
                containerDetail.ReturnPlaceNm = _msmTerminals.
                    FirstOrDefault(t =>
                        t.TerminalType == 1
                        && t.TerminalCd == _selectValueReceiptPlace)
                    ?.TerminalNmJpn;
                containerDetail.ReturnPlaceCd = _selectValueReceiptPlace;
                containerDetail.Movement = _editValueMovement;
                containerDetail.PreEmplacementDate = _editValuePreEmplacementDate;
                containerDetail.GateInDate = _gateInDate;
                containerDetail.GateInTime = _gateInTime;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ModifyEditBookingDetail));
        }

        private void LoadEditBookingDetail(ContainerDetail containerDetail)
        {
            Logger.WriteMethodStarted(_userName, nameof(LoadEditBookingDetail));
            try
            {
                _selectValueContainerNo = containerDetail.ContainerNo ?? "";
                _selectValueDangerImdg1 = containerDetail.DangerImdg1 ?? "";
                _selectValueDangerImdg2 = containerDetail.DangerImdg2 ?? "";
                _selectValueDangerImdg3 = containerDetail.DangerImdg3 ?? "";
                _selectValueDangerImdg4 = containerDetail.DangerImdg4 ?? "";
                _selectValueDangerImdg5 = containerDetail.DangerImdg5 ?? "";
                _selectValueRankCd = containerDetail.RankCd ?? "";
                _selectValueDangerUn1 = containerDetail.DangerUn1 ?? "";
                _selectValueDangerUn2 = containerDetail.DangerUn2 ?? "";
                _selectValueDangerUn3 = containerDetail.DangerUn3 ?? "";
                _selectValueDangerUn4 = containerDetail.DangerUn4 ?? "";
                _selectValueDangerUn5 = containerDetail.DangerUn5 ?? "";
                _selectValueSpecialRemarksCd = containerDetail.SpecialRemarksCd ?? "";
                _selectVentOpenRate = Convert.ToInt32(containerDetail.VentOpenRate);
                _editAmountOfVentilation = containerDetail.AmountOfVentilation ?? "";
                _selectValuePrecool = containerDetail.Precool ?? 0;
                _selectValueAsDryFlg = containerDetail.AsDryFlg ?? 0;
                _editValueOverTop = containerDetail.OverTop ?? 0;
                _editValueOverLengthFront = containerDetail.OverLengthFront ?? 0;
                _editValueOverLengthAfter = containerDetail.OverLengthAfter ?? 0;
                _editValueOverWideLeft = containerDetail.OverWideLeft ?? 0;
                _editValueOverWideRight = containerDetail.OverWideRight ?? 0;
                _editValuePickDt = containerDetail.PickDt;
                _editValueCarrierJp = containerDetail.CarrierJp ?? "";
                _selectValuePickupPlace = containerDetail.PickupPlaceCd ?? "";
                _editValueMovement = containerDetail.Movement ?? "";
                _editValuePreEmplacementDate = containerDetail.PreEmplacementDate;
                _selectGrossWeight = containerDetail.GrossWeight;
                _gateInDate = containerDetail.GateInDate;
                _gateInTime = containerDetail.GateInTime;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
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
                    _errorMessages.Add("既に作業実績があるため、編集できません。");
                    return true;
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
                return false;
            }
            Logger.WriteMethodFinished(_userName, nameof(ExistsWorkResultAsync));
            return false;
        }

        private void ValidateBooking()
        {
            _errorMessages.Clear();
            ResetBookingInputItemBackColor();
            ValidateBookingRequiredItems();
            ValidateBookingItems();
        }

        private void ValidateBookingRequiredItems()
        {
            if (!_editValueBookingNo.MatchesBookingNoFormat())
            {
                _bookingNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add(ErrorMessageOfAlphaNumeric("Booking No.", MAXINT_BOOKING_NO));
            }

            if (!_selectedShippingLine.ShippingCd.MatchesShippingCdFormat())
            {
                _shippingLineBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add(ErrorMessageOfSelectBox("船社"));
            }

            if (String.IsNullOrWhiteSpace(_selectedPol.PortCd) || !_msmPorts.HasMsmPort(_selectedPol.PortCd))
            {
                _polBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「POL」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (String.IsNullOrWhiteSpace(_selectedPod.PortCd) || !_msmPorts.HasMsmPort(_selectedPod.PortCd))
            {
                _podBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「POD」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (String.IsNullOrWhiteSpace(_selectedFinalDestinationCd.PortCd) || !_msmPorts.HasMsmPort(_selectedFinalDestinationCd.PortCd))
            {
                _finalDestinationCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「仕向地」はPORTマスタに登録されているPORTコードを入力してください。");
            }
        }

        private void ValidateBookingItems()
        {

            if (!String.IsNullOrWhiteSpace(_selectedPor.PortCd) && !_msmPorts.HasMsmPort(_selectedPor.PortCd))
            {
                _porBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「荷受地」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!String.IsNullOrWhiteSpace(_selectedPot.PortCd) && !_msmPorts.HasMsmPort(_selectedPot.PortCd))
            {
                _potBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「T/S」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!_editValueForwarderNm.MatchesForwarderNmFormat())
            {
                _forwarderNmBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add(ErrorMessageOfString("海貨", MAXINT_FORWARDER_NM));
            }

            if (!_editValueForwarderAddress.MatchesForwarderAddressFormat())
            {
                _forwarderAddressBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add(ErrorMessageOfString("海貨連絡先", MAXINT_FORWARDER_ADDRESS));
            }
;
            if (!_editValueConsigneeNm.MatchesConsigneeNmFormat())
            {
                _consigneeNmBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add(ErrorMessageOfString("荷主", MAXINT_CONSIGNEE_NM));
            }

            if (!_editValueRemarks.MatchesRemarksFormat())
            {
                _remarksBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add(ErrorMessageOfString("Remarks", MAXINT_REMARKS));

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
                    var doubleContainer = mstContainer.FirstOrDefault(c => c.DeleteFlg == 0
                    && c.PortScheduleId == _mstPortschedule.PortScheduleId
                    && c.ContainerInfoId != item.ContainerInfoId
                    && c.ContainerNo == item.ContainerNo
                    );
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
                    _errorMessages.Add($"同一本船でコンテナ番号\r\n{containers}は既に使用されています。");
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ValidateContainerNoDuplication));
        }

        private async ValueTask<int?> SaveBookingChangesAsync()
        {
            int? bookingId = 0;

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
                ConsigneeNm = _editValueConsigneeNm,
                HsCd = _selectedHsItem.HsCd,
                CommodityNmJpn = _selectedHsItem.CommodityNmJpn,
                PackageCd = _selectValuePackageCd,
                DsServiceCd = _selectValueDsServiceCd,
                LdServiceCd = _selectValueLdServiceCd,
                ForwarderNm = _editValueForwarderNm,
                ForwarderAddress = _editValueForwarderAddress,
                FreightformCd = _selectValueFreightformCd,
                CyoOrCyaFlg = _selectValueCyoOrCyaFlg,
                OnceLandFlg = _selectValueOnceLandFlg,
                CoastalTransportFlg = _selectValueCoastalTransportFlg,
                Remarks = _editValueRemarks,
                IsDummy = _selectValueIsDummy == 1,
                ReceiptPlaceCd = _selectValueReceiptPlace,
                SetTemperature = _editValueSetTemperature,
                TemperatureUnit = _selectValueCurrentReeferUnit.ToString(),
                SecondVesselCd = _beforeMstBooking.SecondVesselCd
            };

            var containerChanges = new ContainerChanges
            {
                _operatorCd = _operatorCd,
                _containerDetailsList = _containerDetailsList,
                _containerHeights = _containerHeights,
                _containerWeights = _containerWeights,
                _selectedShippingLine = _selectedShippingLine,
                _editValueBookingNo = _editValueBookingNo,
                _editValueVoyageNo = _editValueVoyageNo,
                _msmOperator = _msmOperator,
                _msmTerminals = _msmTerminals,
                _mstPortschedule = _mstPortschedule,
                _selectedHsItem = _selectedHsItem,
                _selectedVessel = _selectedVessel,
                _selectValueFreightformCd = _selectValueFreightformCd,
                _selectValuePackageCd = _selectValuePackageCd,
                _selectVentOpenRate = _selectVentOpenRate,
                _selectAmountOfVentilation = _editAmountOfVentilation,
                _selectGrossWeight = _selectGrossWeight
            };

            //bookingId = await BookingSaveTransactionService.BookingInformationAsync(mstBooking, containerChanges, _userName);
            bookingId = await BookingSaveTransactionService.ExecuteAsync(mstBooking, containerChanges._containerDetailsList, _userName);

            return bookingId;
        }

        private static bool ValidateAlphaNumeric(string target, int maxLength, bool required = false)
            => ValidateString(target, maxLength, required) && target.IsAlphanumeric();

        private static bool ValidateString(string target, int maxLength, bool required = false)
            => (required ? 1 : 0) <= target.Length && target.Length <= maxLength;

        private static string ErrorMessageOfSelectBox(string itemName)
            => $"「{itemName}」を選択してください。";

        private static string ErrorMessageOfAlphaNumeric(string itemName, int maxLength)
            => $"「{itemName}」は半角英数字(大文字)(スペース、改行、記号「!\"#%&'()*+,-./:;<=>?@」を許可){maxLength}文字以下で入力してください。";

        private static string ErrorMessageOfString(string itemName, int maxLength)
            => $"「{itemName}」は{maxLength}文字以下で入力してください。";

        private void CloseExportEmptyContainerModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                ResetExportEmptyContainerInputItemBackColor();
                ClearContainerInfo();
                ClearExportEmptyContainers();

                if (_selectedContainerDetails.Any())
                {
                    _gateInDate = _selectedContainerDetails.First().GateInDate == null ? null : Convert.ToDateTime(_selectedContainerDetails.First().GateInDate);
                    _gateInTime = _selectedContainerDetails.First().GateInTime == null ? null : Convert.ToDateTime(_selectedContainerDetails.First().GateInTime);
                }

                _showsExportEmptyContainer = false;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private void ClearContainerInfo()
        {
            _inputContainerNo = "";
            _inputContainerSize = PLACEHOLDER_COMBO;
            _inputContainerType = PLACEHOLDER_COMBO;
            _gateInDateTime = null;
        }

        private void EditButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName, nameof(EditButton_OnClick));

            try
            {
                ValidateEditExportEmptyContainer();
                EditExportEmptyContainer();
            }
            catch (UserOperationException ex)
            {
                _showsErrorMessageModal = true;
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(EditButton_OnClick));
        }

        private void ValidateEditExportEmptyContainer()
        {
            ResetExportEmptyContainerInputItemBackColor();

            if (!IsSelectingMultipleExportEmptyContainer() && string.IsNullOrWhiteSpace(_inputContainerNo))
            {
                _errorMessages.Add("「コンテナNo.」を選択してください。");
                _inputContainerNoBackColor = DefaultColor.ErrorColor;
            }

            if (string.IsNullOrWhiteSpace(_inputContainerSize))
            {
                _errorMessages.Add("「SZ」を選択してください。");
                _inputContainerSizeBackColor = DefaultColor.ErrorColor;
            }

            if (string.IsNullOrWhiteSpace(_inputContainerType))
            {
                _errorMessages.Add("「TP」を選択してください。");
                _inputContainerTypeBackColor = DefaultColor.ErrorColor;
            }

            if (_errorMessages.Any())
                throw new UserOperationException();
        }

        private void ResetExportEmptyContainerInputItemBackColor()
        {
            _inputContainerNoBackColor = DefaultColor.BackColor;
            _inputContainerSizeBackColor = DefaultColor.BackColor;
            _inputContainerTypeBackColor = DefaultColor.BackColor;
            _gateInDateBackColor = DefaultColor.BackColor;
        }

        private async Task RemoveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(RemoveButton_OnClickAsync));
            try
            {
                await Task.Run(() =>
                {
                    if (IsSelectingContainerInformation())
                        _selectedExportEmptyContainers.ForEach(item => _exportEmptyContainers.Remove(item));

                    ClearContainerInfo();
                    _selectedExportEmptyContainers = new();
                });
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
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
                ContainerInformation previousItem = _selectedExportEmptyContainers.FirstOrDefault();
                if (containerInformation.Item != null && containerInformation.Item.Equals(previousItem))
                {
                    _selectedExportEmptyContainers.Clear();
                }
                else
                {
                    _selectedExportEmptyContainers.Clear();
                    _selectedExportEmptyContainers.Add(containerInformation.Item);
                }

                if (IsSelectingContainerInformation())
                {
                    _inputContainerNo = _selectedExportEmptyContainers.First().ContainerNo;
                    _inputContainerSize = _selectedExportEmptyContainers.First().ContainerSize;
                    _inputContainerType = _selectedExportEmptyContainers.First().ContainerType;
                    _gateInDate = string.IsNullOrEmpty(_selectedExportEmptyContainers.First().GateInDate) ? null : Convert.ToDateTime(_selectedExportEmptyContainers.First().GateInDate);
                    _gateInTime = string.IsNullOrEmpty(_selectedExportEmptyContainers.First().GateInTime) ? null : Convert.ToDateTime(_selectedExportEmptyContainers.First().GateInTime);
                    _gateInDateTime = _gateInDate + _gateInTime?.TimeOfDay; ;
                }
                else
                {
                    ClearContainerInfo();
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(ContainerInformation_RowClick));
        }

        private bool IsSelectingContainerInformation()
        {
            return _selectedExportEmptyContainers?.Any(x => x is not null) ?? false;
        }

        private async Task ReadExcel_OnChangeAsync(InputFileChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ReadExcel_OnChangeAsync));

            try
            {
                ClearContainerInfo();
                ClearExportEmptyContainers();
                var excelContainers = await ReadExcelAsync(e.File);
                CreateExportEmptyContainers(excelContainers);
            }
            catch (FileFormatException ex)
            {
                _errorMessages.Add(ex.Message);
                _showsErrorMessageModal = true;
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (InvalidDataException ex)
            {
                _errorMessages.Add(ex.Message);
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            catch (DataNotFoundException ex)
            {
                _showsErrorMessageModal = true;
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (UserOperationException ex)
            {
                _showsErrorMessageModal = true;
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ReadExcel_OnChangeAsync));
        }

        private async ValueTask<List<ContainerInformation>> ReadExcelAsync(IBrowserFile file)
        {
            var containers = await _excelReader.ReadAll(file);

            if (!containers.Any())
            {
                _errorMessages.Add("コンテナ情報が設定されていません。");
                throw new DataNotFoundException();
            }

            return containers;
        }

        private void AddToContainerDetailListButton_OnClick()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                ValidateExportEmptyContainer();
                ValidatMsmContainer();
                ValidateCheckDigit(_exportEmptyContainers);
                AddContainerDetailsList();
                CloseExportEmptyContainerModal();
            }
            catch (UserOperationException ex)
            {
                _showsErrorMessageModal = true;
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (ArgumentException ex)
            {
                _showsContainerCheckDigitErrorModal = true;
                Logger.WriteExpectedExceptionOccured(ex);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private void ValidateExportEmptyContainer()
        {
            foreach (var container in _exportEmptyContainers)
            {
                if (string.IsNullOrWhiteSpace(container.ContainerSize) || string.IsNullOrWhiteSpace(container.ContainerType))
                    _errorMessages.Add($"{container.ContainerNo}");
            }

            if (_errorMessages.Any())
            {
                _errorMessages.Insert(0, "下記コンテナの内容に不備があります。サイズもしくは、タイプを選択してください。");
                throw new UserOperationException();
            }
        }

        private void ValidatMsmContainer()
        {
            foreach (var container in _exportEmptyContainers)
            {
                var msmContainer = _msmContainers.FindByContainerNo(container.ContainerNo);

                if (msmContainer is not null
                     && (msmContainer?.ContainerSizeCd?.ToString() != container.ContainerSize || msmContainer?.ContainerTypeCd?.ToString() != container.ContainerType))
                {
                    _errorMessages.Add($"{container.ContainerNo}");
                }
            }

            if (_errorMessages.Any())
            {
                _errorMessages.Insert(0, "下記コンテナのサイズとタイプがマスタ情報と一致しません。");
                throw new UserOperationException();
            }
        }

        private void AddContainerOrderListAndCount(ContainerInformation container)
        {
            Logger.WriteMethodStarted(_userName, nameof(AddContainerOrderListAndCount));
            try
            {
                var index = _containerOrderList.FindIndex(x => x.ContainerType == container.ContainerType && x.ContainerSize == container.ContainerSize);

                if (index >= 0)
                {
                    _containerOrderList[index].Count++;
                }
                else
                {
                    var containerOder = new ContainerOrder();
                    containerOder.ContainerSize = container.ContainerSize;
                    containerOder.ContainerType = container.ContainerType;
                    containerOder.Count = 1;
                    _containerOrderList.Add(containerOder);
                }
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(AddContainerOrderListAndCount));
        }

        private void ValidateContainerOrder()
        {
            _errorMessages.Clear();
            ResetContainerOrderInputItemBackColor();

            if (string.IsNullOrWhiteSpace(_selectValueContainerSize))
            {
                _containerSizeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「サイズ」を選択してください。");
            }

            if (string.IsNullOrWhiteSpace(_selectValueContainerType))
            {
                _containerTypeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「タイプ」を選択してください。");
            }
        }

        private void ResetContainerOrderInputItemBackColor()
        {
            _containerSizeBackColor = DefaultColor.BackColor;
            _containerTypeBackColor = DefaultColor.BackColor;
        }

        private void ResetBookingInputItemBackColor()
        {
            _bookingNoBackColor = DefaultColor.BackColor;
            _shippingLineBackColor = DefaultColor.BackColor;
            _podBackColor = DefaultColor.BackColor;
            _finalDestinationCdBackColor = DefaultColor.BackColor;
            _forwarderNmBackColor = DefaultColor.BackColor;
            _forwarderAddressBackColor = DefaultColor.BackColor;
            _consigneeNmBackColor = DefaultColor.BackColor;
            _remarksBackColor = DefaultColor.BackColor;
            _porBackColor = DefaultColor.BackColor;
            _polBackColor = DefaultColor.BackColor;
            _potBackColor = DefaultColor.BackColor;
        }

        private void AddContainerDetailsList()
        {
            foreach (var exportEmptyContainer in _exportEmptyContainers)
            {
                //Bookingコンテナリストに既に存在する場合は搬入日時のみ更新
                var sameContainer = _containerDetailsList.SingleOrDefault(c => c.ContainerNo == exportEmptyContainer.ContainerNo);

                if (sameContainer is not null)
                {
                    sameContainer.GateInDate = String.IsNullOrWhiteSpace(exportEmptyContainer.GateInDate) ? null : DateTime.Parse(exportEmptyContainer.GateInDate);
                    sameContainer.GateInTime = String.IsNullOrWhiteSpace(exportEmptyContainer.GateInTime) ? null : DateTime.Parse(exportEmptyContainer.GateInTime);
                    continue;
                }

                ContainerDetail containerDetail = new();
                containerDetail.ContainerNo = exportEmptyContainer.ContainerNo;
                containerDetail.ContainerSize = exportEmptyContainer.ContainerSize;
                containerDetail.ContainerType = exportEmptyContainer.ContainerType;
                containerDetail.GateInDate = String.IsNullOrWhiteSpace(exportEmptyContainer.GateInDate) ? null : DateTime.Parse(exportEmptyContainer.GateInDate);
                containerDetail.GateInTime = String.IsNullOrWhiteSpace(exportEmptyContainer.GateInTime) ? null : DateTime.Parse(exportEmptyContainer.GateInTime);

                _containerDetailsList.Add(containerDetail);
                AddContainerOrderListAndCount(exportEmptyContainer);

                if (_selectValueContainerSize == exportEmptyContainer.ContainerSize && _selectValueContainerType == exportEmptyContainer.ContainerType)
                {
                    var totalContainerCount = _editContainerCount + 1;
                    _editContainerCount = totalContainerCount;
                }
            }
        }

        private void CloseExportEmptyContainerModal()
        {
            DisplayOrder();
            ClearContainerInfo();
            ClearExportEmptyContainers();
            _selectedContainerDetails = new();
            LoadEditBookingDetail(new ContainerDetail());
            _showsExportEmptyContainer = false;
        }

        private void ValidateCheckDigit(string containerNo)
        {
            if (!containerNo.MatchesCheckDigitFormat())
                throw new ArgumentException();
        }

        private void ValidateCheckDigit(List<ContainerInformation> containerInformationList)
        {
            foreach (var containerInformation in containerInformationList)
                ValidateCheckDigit(containerInformation.ContainerNo);
        }

        private void EditExportEmptyContainer()
        {
            foreach (var container in _selectedExportEmptyContainers)
            {
                if (!IsSelectingMultipleExportEmptyContainer())
                    container.ContainerNo = _inputContainerNo;

                container.ContainerSize = _inputContainerSize;
                container.ContainerType = _inputContainerType;
                container.GateInDate = _gateInDateTime is null ? null : _gateInDateTime.Value.ToString("yyyy/MM/dd");
                container.GateInTime = _gateInDateTime is null ? null : _gateInDateTime.Value.ToString("HH:mm");
            }
        }

        private bool IsSelectingMultipleExportEmptyContainer()
        {
            if (_selectedExportEmptyContainers.Count() > 1)
                return true;

            return false;
        }

        public string SetShippingLineSelectBoxColor()
        {
            var shippingLineBackColor = $"background-color: {_shippingLineBackColor};";

            if (_selectedShippingLine.ShippingCd is not null)
                shippingLineBackColor = _msmShippingLines.CreateBackColorAndTextColorForHtmlStyle(_selectedShippingLine.ShippingCd);

            return shippingLineBackColor;
        }

        private string GetSelectedExportEmptyContainerRowStyle(ContainerInformation containerInformation, int rowIndex)
        {
            return _selectedExportEmptyContainers.Contains(containerInformation) ? ListStyle.Row.Selected : "";
        }

        private string GetSelectedContainerDetailRowStyle(ContainerDetail containerDetail, int rowIndex)
        {
            return _selectedContainerDetails.Contains(containerDetail) ? ListStyle.Row.Selected : "";
        }

        private string GetSelectedContainerOrderRowStyle(ContainerOrder containerOrder, int rowIndex)
        {
            return _selectedContainerOrders.Contains(containerOrder) ? ListStyle.Row.Selected : "";
        }

        private void ClearExportEmptyContainers()
        {
            _exportEmptyContainers = new();
            _selectedExportEmptyContainers = new();
        }

        private void CreateExportEmptyContainers(List<ContainerInformation> containerInformations)
        {
            List<string> mismatchContainerNos = new();

            foreach (var containerInformation in containerInformations)
            {
                ContainerInformation exportEmptyContainer = new();
                var msmContainer = _msmContainers.FindByContainerNo(containerInformation.ContainerNo);

                //マスタ情報とサイズ・タイプが一致しない場合は追加しない
                if (msmContainer is not null
                    && (!string.IsNullOrWhiteSpace(containerInformation.ContainerSize) || !string.IsNullOrWhiteSpace(containerInformation.ContainerType))
                    && (msmContainer?.ContainerSizeCd?.ToString() != containerInformation.ContainerSize
                    || msmContainer?.ContainerTypeCd?.ToString() != containerInformation.ContainerType))
                {
                    mismatchContainerNos.Add(containerInformation.ContainerNo);
                    continue;
                }

                exportEmptyContainer.ContainerSize = msmContainer?.ContainerSizeCd ?? "";
                exportEmptyContainer.ContainerType = msmContainer?.ContainerTypeCd ?? "";
                exportEmptyContainer.ContainerNo = containerInformation.ContainerNo;
                exportEmptyContainer.GateInDate = containerInformation.GateInDate;
                exportEmptyContainer.GateInTime = containerInformation.GateInTime;
                _exportEmptyContainers.Add(exportEmptyContainer);
            }

            if (mismatchContainerNos.Any())
            {
                foreach (var containerNo in mismatchContainerNos) _errorMessages.Add($"{containerNo}");
                _errorMessages.Insert(0, "下記コンテナはマスタ情報と一致しないため、取り込めませんでした。");
                throw new UserOperationException();
            }
        }
    }
}