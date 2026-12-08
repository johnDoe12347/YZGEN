using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Pages.AppPageInterfaces;
using MS_WEB.Shared.AccessValidator;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace MS_WEB.Pages.MS027
{
    public partial class MS027 : ComponentBase, IAppPage
    {
        public AppPageId Id => AppPageId.MS027;
        public FunctionCode FunctionCode => FunctionCode.Ms;

        [Inject]
        public IPageAccessValidator PageAccessValidator { get; set; } = null!;
        [Inject]
        public IMsmVesselQueryService MsmVesselQueryService { get; set; } = null!;
        [Inject]
        public IMsmRouteQueryService MsmRouteQueryService { get; set; } = null!;
        [Inject]
        public IMsmPortQueryService MsmPortQueryService { get; set; } = null!;
        [Inject]
        public IMsmOperatorQueryService MsmOperatorQueryService { get; set; } = null!;
        [Inject]
        public IYotYardQueryService YotYardQueryService { get; set; } = null!;
        [Inject]
        public IMsmCommonQueryService MsmCommonQueryService { get; set; } = null!;
        [Inject]
        public IMstPortscheduleQueryService MstPortScheduleQueryService { get; set; } = null!;
        [Inject]
        public IPortScheduleSaveTransactionService PortScheduleSaveTransactionService { get; set; } = null!;
        [Inject]
        public IMsmShippingLineQueryService MsmShippingLineQueryService { get; set; } = null!;
        [Inject]
        public IMsmGantryCraneQueryService MsmGantryCraneQueryService { get; set; } = null!;
        [Inject]
        public IMsmBitsQueryService MsmBitsQueryService { get; set; } = null!;
        [Inject]
        public IMstPortScheduleGantoryCraneQueryService MstPortScheduleGantoryCraneQueryService { get; set; } = null!;
        [Inject]
        public IUsersQueryService UsersQueryService { get; set; } = null!;
        [Inject]
        public IMsmBerthsQueryService MsmBerthsQueryService { get; set; } = null!;
        [Inject]
        ProtectedSessionStorage sessionStorage { get; set; }
        [Inject]
        public ILogger<MS027> Logger { get; set; } = null!;
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;
        [Parameter]
        public int? PortScheduleId { get; set; }
        [Parameter]
        public EventCallback OnSaved { get; set; }
        [Parameter]
        public EventCallback CloseCreateModal { get; set; }

        private List<MsmVessel> _msmVessels = new();
        private List<MsmShippingLine> _msmShippingLines = new();
        private List<MsmRoute> _msmRoutes = new();
        private List<MsmRoute> _iniMsmRoutes = new();
        private List<MsmPort> _msmPorts = new();
        private List<MsmBerth> _berthCds = new();
        private List<MsmCommon> _bitNumbers = new();
        private List<MsmCommon> _gcNumbers = new();
        private List<MsmCommon> _podBranchNumbers = new();
        private List<MsmGantryCrane> _msmGantryCranes = new();
        private List<MsmBit> _msmBits = new();
        private List<MsmBit> _startBits = new();
        private List<MsmBit> _endBits = new();
        private List<MsmBit> _movingDirectionBits = new();
        private List<MsmBit> _bridgeBits = new();
        private List<MsmBit> _departureCraneBits = new();
        private List<GantryCraneDataForGridView> _gantryCranes = new();
        private List<MstPortScheduleGantoryCrane> _mstPortScheduleGantoryCranes = new();
        private List<string> _errorMessages = new();
        private List<string> _yardBlockIds = new();

        private User _user = new();
        private MstPortschedule _portSchedule = new();
        private MsmOperator _msmOperator = new();
        private MsmVessel? _selectedVessel = new();
        private MsmShippingLine? _selectedShippingLine = new();
        private MsmPort? _selectedPortOfCall = new();
        private MsmRoute? _selectedRoute = new();
        private MsmPort? _selectedPriorPort = new();
        private MsmPort? _selectedNextPort = new();

        private string _userName = "";
        private string _operatorCd;
        private string _vesselCdBackColor = DefaultColor.BackColor;
        private string _impVoyageNoBackColor = DefaultColor.BackColor;
        private string _expVoyageNoBackColor = DefaultColor.BackColor;
        private string _portOfCallCdBackColor = DefaultColor.BackColor;
        private string _priorPortCdBackColor = DefaultColor.BackColor;
        private string _nextPortCdBackColor = DefaultColor.BackColor;
        private string _etdBackColor = DefaultColor.BackColor;
        private string _etaBackColor = DefaultColor.BackColor;
        private string toDayDate = "";
        private string _workStartDtTextColor = DefaultColor.DateEmptyTextColor;
        private string _workEndDtTextColor = DefaultColor.DateEmptyTextColor;
        private string _cyCutDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _cyOpenDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _etaTextColor = DefaultColor.DateEmptyTextColor;
        private string _etbTextColor = DefaultColor.DateEmptyTextColor;
        private string _etdTextColor = DefaultColor.DateEmptyTextColor;
        private string _atbTextColor = DefaultColor.DateEmptyTextColor;
        private string _reeferCyOpenDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _estimatedTimeOfClearanceTextColor = DefaultColor.DateEmptyTextColor;
        private string _actualTimeOfClearanceTextColor = DefaultColor.DateEmptyTextColor;
        private string _estimatedTimeOfUnberthingTextColor = DefaultColor.DateEmptyTextColor;
        private string _actualTimeOfUnberthingTextColor = DefaultColor.DateEmptyTextColor;
        private string _signalDateTimeTextColor = DefaultColor.DateEmptyTextColor;
        private string _hazardCyOpenDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _workFinishDateTextColor = DefaultColor.DateEmptyTextColor;
        private string _podBranchNoBackColor = DefaultColor.BackColor;
        private string _startBitBackColor = DefaultColor.BackColor;
        private string _endBitBackColor = DefaultColor.BackColor;
        private string _bitNoBackColor = DefaultColor.BackColor;
        private string _bridgeBitMovingDirectionBitBackColor = DefaultColor.BackColor;
        private string _bridgeBitMovingDistanceBackColor = DefaultColor.BackColor;
        private string _berthingDirectionBackColor = DefaultColor.BackColor;
        private string _signalDateTimeBackColor = DefaultColor.BackColor;
        private string _etbBackColor = DefaultColor.BackColor;
        private string _atbBackColor = DefaultColor.BackColor;
        private string _workStartDtBackColor = DefaultColor.BackColor;
        private string _workEndDtBackColor = DefaultColor.BackColor;
        private string _estimatedTimeOfUnberthingBackColor = DefaultColor.BackColor;
        private string _actualTimeOfUnberthingBackColor = DefaultColor.BackColor;
        private string _workFinishDateBackColor = DefaultColor.BackColor;
        private int? _selectedValueReeferGateId;
        private int? _selectedValueNormalGateId;

        private bool _showsConfirmationModal = false;
        private bool _showsSavedMessageModal = false;
        private bool _showsErrorMessageModal = false;
        private bool _showsCancelModal = false;
        private bool _hiddenDkVoyDiv = true;

        private int _rowCount = 0;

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

        public void VesselSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(VesselSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _selectedRoute = new MsmRoute();
                _portSchedule.RoutesCd = string.Empty;

                _portSchedule.VesselCd = e.Value.ToString();
                _selectedVessel = _msmVessels.FindByVesselCd(_portSchedule.VesselCd);
                _selectedShippingLine = _msmShippingLines.FindByShippingCd(_selectedVessel.ShippingCd);
                _msmRoutes = _iniMsmRoutes.FindByShippingCd(_selectedShippingLine.ShippingCd);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(VesselSelectBox_OnChange));
        }

        public void ShippingSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(ShippingSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _selectedRoute = new MsmRoute();
                _portSchedule.RoutesCd = string.Empty;

                var selectedShippingCd = e.Value.ToString();
                _selectedShippingLine = _msmShippingLines.FindByShippingCd(selectedShippingCd);
                _msmRoutes = _iniMsmRoutes.FindByShippingCd(selectedShippingCd);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(ShippingSelectBox_OnChange));
        }

        public void PortOfCallSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PortOfCallSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _portSchedule.PortOfCallCd = e.Value.ToString();
                _selectedPortOfCall = _msmPorts.FindByPortCd(_portSchedule.PortOfCallCd);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(PortOfCallSelectBox_OnChange));
        }

        public void RouteSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(RouteSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _portSchedule.RoutesCd = e.Value.ToString();
                _selectedRoute = _msmRoutes.FindByRoutesCd(_portSchedule.RoutesCd);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(RouteSelectBox_OnChange));
        }

        public void PriorPortSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(PriorPortSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _portSchedule.PriorPortCd = e.Value.ToString();
                _selectedPriorPort = _msmPorts.FindByPortCd(_portSchedule.PriorPortCd);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(PriorPortSelectBox_OnChange));
        }

        public void NextPortSelectBox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(NextPortSelectBox_OnChange));

            try
            {
                if (e == null) return;

                _portSchedule.NextPortCd = e.Value.ToString();
                _selectedNextPort = _msmPorts.FindByPortCd(_portSchedule.NextPortCd);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(NextPortSelectBox_OnChange));
        }

        public void InnerFlgCheckbox_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(InnerFlgCheckbox_OnChange));

            try
            {
                if ((bool)e.Value)
                {
                    _portSchedule.InnerFlg = 1;
                }
                else
                {
                    _portSchedule.InnerFlg = 0;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(InnerFlgCheckbox_OnChange));
        }

        public async Task SaveButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(SaveButton_OnClickAsync));

            try
            {
                _errorMessages.Clear();
                await ValidateAsync();
                if (_errorMessages.Any()) _showsErrorMessageModal = true;
                _showsConfirmationModal = true;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(SaveButton_OnClickAsync));
        }

        public async Task YesButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(YesButton_OnClickAsync));

            try
            {
                _portSchedule.IsCanceled = _portSchedule.IsCanceled.GetValueOrDefault();
                _portSchedule.IsFixed = _portSchedule.IsFixed.GetValueOrDefault();
                _portSchedule.GateIsFixed = _portSchedule.GateIsFixed.GetValueOrDefault();

                if (!IsEditMode())
                    _portSchedule.OperatorCd = _operatorCd;

                _portSchedule.CallSign = _selectedVessel.CallSign;
                _portSchedule.ShippingCd = _selectedShippingLine.ShippingCd;
                _portSchedule.NormalGateId = _selectedValueNormalGateId;
                _portSchedule.ReeferGateId = _selectedValueReeferGateId;
                _portSchedule.LastUpdatedByCd = _userName;

                if (_portSchedule.GateIsFixed == true && !_portSchedule.FixedGateTime.HasValue)
                    _portSchedule.FixedGateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0, 0);

                if (_portSchedule.BridgeBitMovingDistance != null && _portSchedule.BridgeBitMovingDistance != 0)
                    _portSchedule.BridgeBitMovingDistanceUnit = "m";
                else
                    _portSchedule.BridgeBitMovingDistanceUnit = "";

                var gantryCraneListToSave = _gantryCranes
                    .Where(g => !string.IsNullOrWhiteSpace(g.GantryCraneCode))
                    .Select(g => g.ConvertToMstPortScheduleGantoryCrane())
                    .ToList();

                await PortScheduleSaveTransactionService.SaveAsync(_portSchedule, gantryCraneListToSave);

                _showsConfirmationModal = false;
                _showsSavedMessageModal = true;
                await OnSaved.InvokeAsync();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(YesButton_OnClickAsync));
        }

        public async Task CloseModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));

            try
            {
                await Task.Run(async () =>
                {
                    _showsConfirmationModal = false;
                    _showsErrorMessageModal = false;
                    _showsSavedMessageModal = false;
                    _showsCancelModal = false;
                });
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        private async ValueTask InitializeAsync()
        {
            toDayDate = DateTime.Now.ToString("yyyy/MM/dd hh:mm");
            var msmVessels = await MsmVesselQueryService.FetchAllAsync();
            _msmVessels = msmVessels.FindOrderByVesselCd();

            _msmShippingLines = await MsmShippingLineQueryService.FetchAllAsync();
            _msmRoutes = await MsmRouteQueryService.FetchAllAsync();
            _iniMsmRoutes = _msmRoutes;
            _msmPorts = await MsmPortQueryService.FetchByPortOfCallFlgAsync();
            _msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_operatorCd);
            _yardBlockIds = await YotYardQueryService.FetchAllAsync();
            _berthCds = await MsmBerthsQueryService.FetchAllAsync();
            _bitNumbers = await MsmCommonQueryService.FetchBitNumbersAsync();
            _podBranchNumbers = await MsmCommonQueryService.FetchPodBranchNumbersAsync();
            _gcNumbers = await MsmCommonQueryService.FetchGcNumbersAsync();
            _msmGantryCranes = await MsmGantryCraneQueryService.FetchAllAsync();
            _msmGantryCranes = _msmGantryCranes
                .OrderBy(x => x.Code)
                .ToList();
            _msmBits = await MsmBitsQueryService.FetchAllAsync();
            _startBits = _msmBits;
            _endBits = _msmBits;
            _bridgeBits = _msmBits;
            _movingDirectionBits = _msmBits;
            _departureCraneBits = _msmBits;

            _gantryCranes.Add(new GantryCraneDataForGridView());
            _gantryCranes.First().RowCount = _rowCount;
            _rowCount = _rowCount + 1;
            _hiddenDkVoyDiv = _operatorCd != "DK";

            if (!IsEditMode())
            {
                _portSchedule.IsOffDock = false;
                _portSchedule.IsCanceled = false;
                _portSchedule.IsFixed = false;
                _portSchedule.GateIsFixed = false;
                _portSchedule.Eta = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0, 0);
                _portSchedule.Etb = _portSchedule.Eta + TimeSpan.FromMinutes(30);
                _portSchedule.WorkStartDt = _portSchedule.Etb + TimeSpan.FromMinutes(30);
                _selectedValueReeferGateId = _msmOperator.DefaultTerminalGateId;
            }
            else
            {
                _portSchedule = await MstPortScheduleQueryService.FetchByPortScheduleIdAndOperatorCdAsync((int)PortScheduleId, _operatorCd);

                if (_portSchedule.OperatorCd != null)
                    _msmOperator = await MsmOperatorQueryService.FetchByOperatorCdAsync(_portSchedule.OperatorCd);

                if (_portSchedule.VesselCd != null)
                    _selectedVessel = _msmVessels.FindByVesselCd(_portSchedule.VesselCd);

                if (_portSchedule.ShippingCd != null)
                {
                    _selectedShippingLine = _msmShippingLines.FindByShippingCd(_portSchedule.ShippingCd);
                    _msmRoutes = _iniMsmRoutes.FindByShippingCd(_portSchedule.ShippingCd);
                }

                if (_portSchedule.PortOfCallCd != null)
                    _selectedPortOfCall = _msmPorts.FindByPortCd(_portSchedule.PortOfCallCd);

                if (_portSchedule.RoutesCd != null)
                    _selectedRoute = _msmRoutes.FindByRoutesCd(_portSchedule.RoutesCd);

                if (_portSchedule.PriorPortCd != null)
                    _selectedPriorPort = _msmPorts.FindByPortCd(_portSchedule.PriorPortCd);

                if (_portSchedule.NextPortCd != null)
                    _selectedNextPort = _msmPorts.FindByPortCd(_portSchedule.NextPortCd);

                _selectedValueNormalGateId = _portSchedule.NormalGateId;
                _selectedValueReeferGateId = _portSchedule.ReeferGateId ?? _msmOperator.DefaultTerminalGateId;

                _mstPortScheduleGantoryCranes = await MstPortScheduleGantoryCraneQueryService.FetchByPortScheduleIdAsync(_portSchedule.PortScheduleId);

                _gantryCranes = _mstPortScheduleGantoryCranes
                    .Select((crane, index) => new GantryCraneDataForGridView
                    {
                        RowCount = index,
                        GantryCraneId = crane.MsmGantryCraneId,
                        GantryCraneCode = _msmGantryCranes.First(x => x.Id == crane.MsmGantryCraneId).Code,
                        DepartureCraneBit = crane.DepartureCraneBit,
                        WorkStartDateTime = crane.WorkStartDateTime,
                        WorkEndDateTime = crane.WorkEndDateTime,
                        WorkStartDateTimeTextColor = crane.WorkStartDateTime == default ? DefaultColor.DateEmptyTextColor : string.Empty,
                        WorkEndDateTimeTextColor = crane.WorkEndDateTime == default ? DefaultColor.DateEmptyTextColor : string.Empty
                    })
                    .ToList();
            }

            if (_mstPortScheduleGantoryCranes.Count > 0)
                _rowCount = _mstPortScheduleGantoryCranes.Count;

            SetDateTextColor();
        }

        private bool IsEditMode()
        {
            return PortScheduleId.GetValueOrDefault() > 0;
        }

        private async ValueTask ValidateAsync()
        {
            _errorMessages.Clear();
            ResetInputErrors();

            await ValidateRequiredInputsAsync();
            if (_errorMessages.Any())
                return;

            ValidateOptionalInputs();
        }

        private async Task ValidateRequiredInputsAsync()
        {
            if (!_portSchedule.VesselCd.MatchesVesselCdFormat())
            {
                _errorMessages.Add("「本船」を選択してください。");
                _vesselCdBackColor = DefaultColor.ErrorColor;
            }

            if (!_portSchedule.ImpVoyageNo.MatchesVoyageNoFormat())
            {
                _errorMessages.Add("「輸入VOY」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)11文字以下で入力してください。");
                _impVoyageNoBackColor = DefaultColor.ErrorColor;
            }

            if (!_portSchedule.ExpVoyageNo.MatchesVoyageNoFormat())
            {
                _errorMessages.Add("「輸出VOY」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)11文字以下で入力してください。");
                _expVoyageNoBackColor = DefaultColor.ErrorColor;
            }

            if (!IsEditMode())
            {
                if (await MstPortScheduleQueryService.ContainsSameVesselCdOfImpVoyageNoAsync(_portSchedule.VesselCd, _portSchedule.ImpVoyageNo))
                    _errorMessages.Add("既に同じ本船、輸入VOYが登録されています。");

                if (await MstPortScheduleQueryService.ContainsSameVesselCdOfExpVoyageNoAsync(_portSchedule.VesselCd, _portSchedule.ExpVoyageNo))
                    _errorMessages.Add("既に同じ本船、輸出VOYが登録されています。");
            }

            if (!_portSchedule.Eta.HasValue)
            {
                _etaBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「ETA」を入力してください。");
            }
        }

        private void ValidateOptionalInputs()
        {
            if (!string.IsNullOrWhiteSpace(_portSchedule.PortOfCallCd) && !_msmPorts.HasMsmPort(_portSchedule.PortOfCallCd))
            {
                _portOfCallCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「寄港地」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!string.IsNullOrWhiteSpace(_portSchedule.PriorPortCd) && !_msmPorts.HasMsmPort(_portSchedule.PriorPortCd))
            {
                _priorPortCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「前港」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!string.IsNullOrWhiteSpace(_portSchedule.NextPortCd) && !_msmPorts.HasMsmPort(_portSchedule.NextPortCd))
            {
                _nextPortCdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「次港」はPORTマスタに登録されているPORTコードを入力してください。");
            }

            if (!_portSchedule.PodBranchNo.MatchesPodBranchNo())
            {
                _podBranchNoBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「船卸港枝番」は5文字以下で入力してください。");
            }

            if (_portSchedule.SignalDateTime.HasValue && _portSchedule.SignalDateTime < _portSchedule.Eta)
            {
                _signalDateTimeBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「信号時間」は「ETA」以降で入力してください。");
            }

            if (_portSchedule.Etb.HasValue && _portSchedule.Etb < _portSchedule.Eta)
            {
                _etbBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「着岸時間(予定)」は「ETA」以降で入力してください。");
            }

            if (_portSchedule.Atb.HasValue && _portSchedule.Atb < _portSchedule.Eta)
            {
                _atbBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「着岸時間(実績)」は「ETA」以降で入力してください。");
            }

            if (_portSchedule.WorkStartDt.HasValue && _portSchedule.WorkStartDt < _portSchedule.Etb)
            {
                _workStartDtBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「荷役開始時間」は「着岸時間(予定)」以降で入力してください。");
            }

            if (_portSchedule.WorkEndDt.HasValue && _portSchedule.WorkEndDt <= _portSchedule.WorkStartDt)
            {
                _workEndDtBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「荷役完了時間」は「荷役開始時間」より後の日時で入力してください。");
            }

            if (_portSchedule.Etd <= _portSchedule.Eta)
            {
                _etdBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「ETD」は「ETA」より後の日時で入力してください。");
            }

            if (_portSchedule.EstimatedTimeOfUnberthing.HasValue && _portSchedule.EstimatedTimeOfUnberthing < _portSchedule.Etd)
            {
                _estimatedTimeOfUnberthingBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「離岸時間(予定)」は「ETD」以降で入力してください。");
            }

            if (_portSchedule.ActualTimeOfUnberthing.HasValue && _portSchedule.ActualTimeOfUnberthing < _portSchedule.Etd)
            {
                _actualTimeOfUnberthingBackColor = DefaultColor.ErrorColor;
                _errorMessages.Add("「離岸時間(実績)」は「ETD」以降で入力してください。");
            }

            int minBitNo = _msmBits.Min(x => x.BitNo);
            int maxBitNo = _msmBits.Max(x => x.BitNo);

            switch (_portSchedule.StartBit.HasValue, _portSchedule.EndBit.HasValue, _portSchedule.BitNo.HasValue)
            {
                case (true, true, true):
                    if (!(minBitNo <= _portSchedule.StartBit && _portSchedule.StartBit <= maxBitNo))
                    {
                        _startBitBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add($"「付位置(開始)」は{minBitNo}～{maxBitNo}の範囲で入力してください。");
                    }

                    if (!(minBitNo <= _portSchedule.EndBit && _portSchedule.EndBit <= maxBitNo))
                    {
                        _endBitBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add($"「付位置(終了)」は{minBitNo}～{maxBitNo}の範囲で入力してください。");
                    }

                    if (!(_portSchedule.StartBit <= _portSchedule.BitNo && _portSchedule.BitNo <= _portSchedule.EndBit))
                    {
                        _bitNoBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add("「BRIDGE(基準)」は「付位置(開始)」以上「付位置(終了)」以下で入力してください。");
                    }
                    break;

                case (false, true, true):
                case (true, false, true):
                case (true, true, false):
                case (true, false, false):
                case (false, true, false):
                case (false, false, true):
                    _errorMessages.Add("「付位置(開始/終了)」および「BRIDGE(基準)」のいずれかが入力されていません。すべて入力してください。");
                    _startBitBackColor = DefaultColor.ErrorColor;
                    _endBitBackColor = DefaultColor.ErrorColor;
                    _bitNoBackColor = DefaultColor.ErrorColor;
                    break;

                case (false, false, false):
                    break;
            }

            switch (_portSchedule.BridgeBitMovingDirectionBit.HasValue, _portSchedule.BridgeBitMovingDistance.HasValue)
            {
                case (true, true):
                    if (_portSchedule.BitNo == _portSchedule.BridgeBitMovingDirectionBit)
                    {
                        _bridgeBitMovingDirectionBitBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add("「BRIDGE(調整)」のBITは「BRIDGE(基準)」と異なるBITを指定してください。");
                    }
                    else if (!(_portSchedule.BitNo - 1 <= _portSchedule.BridgeBitMovingDirectionBit && _portSchedule.BridgeBitMovingDirectionBit <= _portSchedule.BitNo + 1))
                    {
                        _bridgeBitMovingDirectionBitBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add("「BRIDGE(調整)」のBITは「BRIDGE(基準)」の±1以内で入力してください。");
                    }
                    else if (!(minBitNo <= _portSchedule.BridgeBitMovingDirectionBit && _portSchedule.BridgeBitMovingDirectionBit <= maxBitNo))
                    {
                        _bridgeBitMovingDirectionBitBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add($"「BRIDGE(調整)」のBITは{minBitNo}～{maxBitNo}の範囲で入力してください。");
                    }

                    var maxBitInterval = _msmBits.Max(x => x.DistanceFromPreviousBit);
                    if (!(1 <= _portSchedule.BridgeBitMovingDistance && _portSchedule.BridgeBitMovingDistance <= maxBitInterval))
                    {
                        _bridgeBitMovingDistanceBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add($"「BRIDGE(調整)」の距離は1～{maxBitInterval}の範囲で入力してください。");
                    }
                    break;

                case (false, true):
                case (true, false):
                    _errorMessages.Add("「BRIDGE(調整)」がすべて入力されていません。すべて入力してください。");
                    _bridgeBitMovingDirectionBitBackColor = DefaultColor.ErrorColor;
                    _bridgeBitMovingDistanceBackColor = DefaultColor.ErrorColor;
                    break;

                case (false, false):
                    break;
            }

            foreach (var gantryCrane in _gantryCranes)
            {
                if (!string.IsNullOrWhiteSpace(gantryCrane.GantryCraneCode))
                {
                    if (gantryCrane.WorkStartDateTime.HasValue && gantryCrane.WorkStartDateTime < _portSchedule.Etb)
                    {
                        gantryCrane.WorkStartDateTimeBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add($"G/C NO：{gantryCrane.GantryCraneCode}の「作業開始日時」が「着岸時間(予定)」より前の日時で入力されています。「着岸時間(予定)」以降で入力してください。");
                    }

                    if (gantryCrane.WorkEndDateTime.HasValue && gantryCrane.WorkEndDateTime <= gantryCrane.WorkStartDateTime)
                    {
                        gantryCrane.WorkEndDateTimeBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add($"G/C NO：{gantryCrane.GantryCraneCode}の「作業終了日時」が「作業開始日時」以前で入力されています。「作業開始日時」より後の日時で入力してください。");
                    }

                    if (gantryCrane.DepartureCraneBit.HasValue && minBitNo <= gantryCrane.DepartureCraneBit && gantryCrane.DepartureCraneBit <= maxBitNo)
                    {
                        gantryCrane.DepartureCraneBitBackColor = DefaultColor.ErrorColor;
                        _errorMessages.Add($"G/C NO：{gantryCrane.GantryCraneCode}の「出港位置」は{minBitNo}～{maxBitNo}の範囲で入力してください。");
                    }
                }
            }

            if (!_portSchedule.Remarks.MatchesRemarksFormat())
                _errorMessages.Add("「Remarks」は100文字以下で入力してください。");
        }

        private void ResetInputErrors()
        {
            _vesselCdBackColor = DefaultColor.BackColor;
            _impVoyageNoBackColor = DefaultColor.BackColor;
            _expVoyageNoBackColor = DefaultColor.BackColor;
            _portOfCallCdBackColor = DefaultColor.BackColor;
            _priorPortCdBackColor = DefaultColor.BackColor;
            _nextPortCdBackColor = DefaultColor.BackColor;
            _podBranchNoBackColor = DefaultColor.BackColor;
            _etaBackColor = DefaultColor.BackColor;
            _startBitBackColor = DefaultColor.BackColor;
            _endBitBackColor = DefaultColor.BackColor;
            _bitNoBackColor = DefaultColor.BackColor;
            _bridgeBitMovingDirectionBitBackColor = DefaultColor.BackColor;
            _bridgeBitMovingDistanceBackColor = DefaultColor.BackColor;
            _berthingDirectionBackColor = DefaultColor.BackColor;
            _etdBackColor = DefaultColor.BackColor;
            _signalDateTimeBackColor = DefaultColor.BackColor;
            _etbBackColor = DefaultColor.BackColor;
            _atbBackColor = DefaultColor.BackColor;
            _workStartDtBackColor = DefaultColor.BackColor;
            _workEndDtBackColor = DefaultColor.BackColor;
            _estimatedTimeOfUnberthingBackColor = DefaultColor.BackColor;
            _actualTimeOfUnberthingBackColor = DefaultColor.BackColor;
            _workFinishDateBackColor = DefaultColor.BackColor;

            foreach (var gantryCrane in _gantryCranes)
            {
                gantryCrane.DepartureCraneBitBackColor = DefaultColor.BackColor;
                gantryCrane.WorkStartDateTimeBackColor = DefaultColor.BackColor;
                gantryCrane.WorkEndDateTimeBackColor = DefaultColor.BackColor;
            }
        }

        private string SetVesselCodeColor()
        {
            if (String.IsNullOrWhiteSpace(_portSchedule.VesselCd))
                return $"background-color:{_vesselCdBackColor};";

            var vesselColor = _msmVessels.GetSelectedVesselColor(_portSchedule.VesselCd);
            return vesselColor;
        }

        private string SetShippingCodeColor()
        {
            var shippingColor = _msmShippingLines.CreateBackColorAndTextColorForHtmlStyle(_selectedShippingLine.ShippingCd);
            return shippingColor;
        }

        private async Task AddRowCount(EventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(AddRowCount));

            try
            {
                _gantryCranes.Add(new GantryCraneDataForGridView());
                _gantryCranes.Last().RowCount = _rowCount;
                _rowCount = _rowCount + 1;
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(AddRowCount));
        }

        private async Task RemoveRowCount(EventArgs e, int rowCount)
        {
            Logger.WriteMethodStarted(_userName, nameof(RemoveRowCount));

            try
            {
                _gantryCranes = _gantryCranes
                    .Where(g => g.RowCount != rowCount)
                    .ToList();
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                _showsErrorMessageModal = true;
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(RemoveRowCount));
        }

        private void SetDateTextColor()
        {
            if (_portSchedule.WorkStartDt != null)
                _workStartDtTextColor = DefaultColor.TextColor;

            if (_portSchedule.WorkEndDt != null)
                _workEndDtTextColor = DefaultColor.TextColor;

            if (_portSchedule.CyCutDate != null)
                _cyCutDateTextColor = DefaultColor.TextColor;

            if (_portSchedule.CyOpenDate != null)
                _cyOpenDateTextColor = DefaultColor.TextColor;

            if (_portSchedule.Eta != null)
                _etaTextColor = DefaultColor.TextColor;

            if (_portSchedule.Etb != null)
                _etbTextColor = DefaultColor.TextColor;

            if (_portSchedule.Etd != null)
                _etdTextColor = DefaultColor.TextColor;

            if (_portSchedule.Atb != null)
                _atbTextColor = DefaultColor.TextColor;

            if (_portSchedule.ReeferCyOpenDate != null)
                _reeferCyOpenDateTextColor = DefaultColor.TextColor;

            if (_portSchedule.EstimatedTimeOfClearance != null)
                _estimatedTimeOfClearanceTextColor = DefaultColor.TextColor;

            if (_portSchedule.ActualTimeOfClearance != null)
                _actualTimeOfClearanceTextColor = DefaultColor.TextColor;

            if (_portSchedule.EstimatedTimeOfUnberthing != null)
                _estimatedTimeOfUnberthingTextColor = DefaultColor.TextColor;

            if (_portSchedule.ActualTimeOfUnberthing != null)
                _actualTimeOfUnberthingTextColor = DefaultColor.TextColor;

            if (_portSchedule.SignalDateTime != null)
                _signalDateTimeTextColor = DefaultColor.TextColor;

            if (_portSchedule.HazardCyOpenDate != null)
                _hazardCyOpenDateTextColor = DefaultColor.TextColor;

            if (_portSchedule.WorkFinishDate != null)
                _workFinishDateTextColor = DefaultColor.TextColor;
        }

        private async Task EstimatedTimeOfClearance_OnChangeAsync(ChangeEventArgs e)
        {
            _estimatedTimeOfClearanceTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.EstimatedTimeOfClearance = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.EstimatedTimeOfClearance = Convert.ToDateTime(e.Value);
            _estimatedTimeOfClearanceTextColor = DefaultColor.TextColor;
        }

        private async Task ActualTimeOfClearance_OnChangeAsync(ChangeEventArgs e)
        {
            _actualTimeOfClearanceTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.ActualTimeOfClearance = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.ActualTimeOfClearance = Convert.ToDateTime(e.Value);
            _actualTimeOfClearanceTextColor = DefaultColor.TextColor;
        }

        private async Task SignalDateTime_OnChangeAsync(ChangeEventArgs e)
        {
            _signalDateTimeTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.SignalDateTime = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.SignalDateTime = Convert.ToDateTime(e.Value);
            _signalDateTimeTextColor = DefaultColor.TextColor;
        }

        private async Task Eta_OnChangeAsync(ChangeEventArgs e)
        {
            _etaTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.Eta = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.Eta = Convert.ToDateTime(e.Value);
            _etaTextColor = DefaultColor.TextColor;
            _etaBackColor = DefaultColor.BackColor;
        }

        private async Task Etb_OnChangeAsync(ChangeEventArgs e)
        {
            _etbTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.Etb = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.Etb = Convert.ToDateTime(e.Value);
            _etbTextColor = DefaultColor.TextColor;
        }

        private async Task CyOpenDate_OnChangeAsync(ChangeEventArgs e)
        {
            _cyOpenDateTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.CyOpenDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.CyOpenDate = Convert.ToDateTime(e.Value);
            _cyOpenDateTextColor = DefaultColor.TextColor;
        }

        private async Task Atb_OnChangeAsync(ChangeEventArgs e)
        {
            _atbTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.Atb = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.Atb = Convert.ToDateTime(e.Value);
            _atbTextColor = DefaultColor.TextColor;
        }

        private async Task ReeferCyOpenDate_OnChangeAsync(ChangeEventArgs e)
        {
            _reeferCyOpenDateTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.ReeferCyOpenDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.ReeferCyOpenDate = Convert.ToDateTime(e.Value);
            _reeferCyOpenDateTextColor = DefaultColor.TextColor;
        }

        private async Task WorkStartDt_OnChangeAsync(ChangeEventArgs e)
        {
            _workStartDtTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.WorkStartDt = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.WorkStartDt = Convert.ToDateTime(e.Value);
            _workStartDtTextColor = DefaultColor.TextColor;
        }

        private async Task HazardCyOpenDate_OnChangeAsync(ChangeEventArgs e)
        {
            _hazardCyOpenDateTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.HazardCyOpenDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.HazardCyOpenDate = Convert.ToDateTime(e.Value);
            _hazardCyOpenDateTextColor = DefaultColor.TextColor;
        }

        private async Task WorkEndDt_OnChangeAsync(ChangeEventArgs e)
        {
            _workEndDtTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.WorkEndDt = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.WorkEndDt = Convert.ToDateTime(e.Value);
            _workEndDtTextColor = DefaultColor.TextColor;
        }

        private async Task CyCutDate_OnChangeAsync(ChangeEventArgs e)
        {
            _cyCutDateTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.CyCutDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.CyCutDate = Convert.ToDateTime(e.Value);
            _cyCutDateTextColor = DefaultColor.TextColor;
        }

        private async Task Etd_OnChangeAsync(ChangeEventArgs e)
        {
            _etdTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.Etd = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.Etd = Convert.ToDateTime(e.Value);
            _etdTextColor = DefaultColor.TextColor;
            _etdBackColor = DefaultColor.BackColor;
        }

        private async Task WorkFinishDate_OnChangeAsync(ChangeEventArgs e)
        {
            _workFinishDateTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.WorkFinishDate = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.WorkFinishDate = Convert.ToDateTime(e.Value);
            _workFinishDateTextColor = DefaultColor.TextColor;
        }

        private async Task EstimatedTimeOfUnberthing_OnChangeAsync(ChangeEventArgs e)
        {
            _estimatedTimeOfUnberthingTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.EstimatedTimeOfUnberthing = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.EstimatedTimeOfUnberthing = Convert.ToDateTime(e.Value);
            _estimatedTimeOfUnberthingTextColor = DefaultColor.TextColor;
        }

        private async Task ActualTimeOfUnberthing_OnChangeAsync(ChangeEventArgs e)
        {
            _actualTimeOfUnberthingTextColor = DefaultColor.DateEmptyTextColor;
            _portSchedule.ActualTimeOfUnberthing = null;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            _portSchedule.ActualTimeOfUnberthing = Convert.ToDateTime(e.Value);
            _actualTimeOfUnberthingTextColor = DefaultColor.TextColor;
        }

        private async Task WorkStartDtSelVal_OnChangeAsync(ChangeEventArgs e, int rowCount)
        {
            var gantryCrange = _gantryCranes.First(g => g.RowCount == rowCount);

            gantryCrange.WorkStartDateTimeTextColor = DefaultColor.DateEmptyTextColor;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            gantryCrange.WorkStartDateTimeTextColor = DefaultColor.TextColor;
            gantryCrange.WorkStartDateTime = DateTime.Parse(e.Value.ToString());
        }

        private async Task WorkEndDtSelVal_OnChangeAsync(ChangeEventArgs e, int rowCount)
        {
            var gantryCrange = _gantryCranes.First(g => g.RowCount == rowCount);
            gantryCrange.WorkEndDateTimeTextColor = DefaultColor.DateEmptyTextColor;

            if (string.IsNullOrWhiteSpace(e.Value?.ToString())) return;

            gantryCrange.WorkEndDateTimeTextColor = DefaultColor.TextColor;
            gantryCrange.WorkEndDateTime = DateTime.Parse(e.Value.ToString());
        }

        private async Task CloseSaveMessageModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                _showsSavedMessageModal = false;
                _showsCancelModal = false;

                var portSchedule = await MstPortScheduleQueryService.FetchByVesselCdAndVoyageNoAsync(_portSchedule.VesselCd, _portSchedule.ImpVoyageNo, _portSchedule.ExpVoyageNo, _operatorCd);

                if (portSchedule != null)
                    PortScheduleId = portSchedule.PortScheduleId;

                await sessionStorage.SetAsync("PortScheduleId", PortScheduleId);

                await CloseCreateModal.InvokeAsync();
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task GantryCode_OnChangeAsync(ChangeEventArgs e, int rowCount)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (string.IsNullOrWhiteSpace(e.Value.ToString())) return;

                var gantryCrange = _gantryCranes.First(g => g.RowCount == rowCount);
                gantryCrange.GantryCraneId = Convert.ToInt32(e.Value);
                gantryCrange.GantryCraneCode = _msmGantryCranes.FindById(gantryCrange.GantryCraneId);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BitNo_OnChangeAsync(ChangeEventArgs e, int rowCount)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                var gantryCrane = _gantryCranes.First(g => g.RowCount == rowCount);
                gantryCrane.DepartureCraneBit = Convert.ToInt32(e.Value);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName);
        }

        public void NormalGateIdRadio_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(NormalGateIdRadio_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;
                _selectedValueNormalGateId = string.IsNullOrEmpty(value) ? null : Convert.ToInt32(value);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NormalGateIdRadio_OnChange));
        }

        public void ReeferGateIdRadio_OnChange(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(NormalGateIdRadio_OnChange));
            try
            {
                if (e?.Value?.ToString() is not string value) return;
                _selectedValueReeferGateId = string.IsNullOrEmpty(value) ? null : Convert.ToInt32(value);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
                Logger.WriteUnexpectedExceptionOccured(ex);
            }
            Logger.WriteMethodFinished(_userName, nameof(NormalGateIdRadio_OnChange));
        }

        public async void SetDefaultRadioButton()
        {
            _selectedValueNormalGateId = 0;
            _selectedValueReeferGateId = _msmOperator.DefaultTerminalGateId;
        }

        public async void SetClearRadioButton()
        {
            _selectedValueNormalGateId = 0;
            _selectedValueReeferGateId = 0;
        }

        public async Task CancelModalButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName, nameof(CloseModalButton_OnClickAsync));

            try
            {
                await Task.Run(async () =>
                {
                    _showsCancelModal = true;
                });
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(CloseModalButton_OnClickAsync));
        }

        public async Task BerthingDirectionSelectBox_OnChangeAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName, nameof(BerthingDirectionSelectBox_OnChangeAsync));

            try
            {
                if (e == null) return;

                _portSchedule.BerthingDirection = Convert.ToInt32(e.Value);
                _berthingDirectionBackColor = DefaultColor.BackColor;
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName, nameof(BerthingDirectionSelectBox_OnChangeAsync));
        }

        private async Task StartBit_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e == null) return;

                var inputValue = e.Value?.ToString();

                if (!string.IsNullOrWhiteSpace(inputValue))
                {
                    _startBits = _msmBits
                        .Where(x => x.BitNo.ToString().StartsWith(inputValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                else
                {
                    _startBits = _msmBits;
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task EndBit_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e == null) return;

                var inputValue = e.Value?.ToString();

                if (!string.IsNullOrWhiteSpace(inputValue))
                {
                    _endBits = _msmBits
                        .Where(x => x.BitNo.ToString().StartsWith(inputValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                else
                {
                    _endBits = _msmBits;
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task BridgeBit_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e == null) return;

                var inputValue = e.Value?.ToString();

                if (!string.IsNullOrWhiteSpace(inputValue))
                {
                    _bridgeBits = _msmBits
                        .Where(x => x.BitNo.ToString().StartsWith(inputValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                else
                {
                    _bridgeBits = _msmBits;
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task MovingDirectionBit_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e == null) return;

                var inputValue = e.Value?.ToString();

                if (!string.IsNullOrWhiteSpace(inputValue))
                {
                    _movingDirectionBits = _msmBits
                        .Where(x => x.BitNo.ToString().StartsWith(inputValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                else
                {
                    _movingDirectionBits = _msmBits;
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
            }
            Logger.WriteMethodFinished(_userName);
        }

        private async Task DepartureCraneBit_OnInputAsync(ChangeEventArgs e)
        {
            Logger.WriteMethodStarted(_userName);
            try
            {
                if (e == null) return;

                var inputValue = e.Value?.ToString();

                if (!string.IsNullOrWhiteSpace(inputValue))
                {
                    _departureCraneBits = _msmBits
                        .Where(x => x.BitNo.ToString().StartsWith(inputValue, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                else
                {
                    _departureCraneBits = _msmBits;
                }

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _errorMessages.Add("予期せぬ障害が発生しました。");
            }
            Logger.WriteMethodFinished(_userName);
        }
    }
}
