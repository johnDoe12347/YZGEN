using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS028
{
    public partial class BerthMapVessels : ComponentBase
    {
        [Inject]
        public ILogger<BerthMapVessels> Logger { get; set; } = null!;

        [Parameter]
        public List<MsmBit> Bits { get; set; } = new();
        [Parameter]
        public List<MsmBerth> Berths { get; set; } = new();
        [Parameter]
        public DateTime FirstDate { get; set; } = DateTime.Now.Date;
        [Parameter]
        public int DisplayDays { get; set; } = 7;

        [Parameter]
        public List<PortSchedule> Portschedules { get; set; } = new()
        {
            new()
        };

        [Parameter]
        public EventCallback OnAfterAdjusted { get; set; }
        [Parameter]
        public EventCallback<PortSchedule> OnPortScheduleSelected { get; set; }

        [Parameter]
        public EventCallback<PortSchedule> ShowEditPortschedule { get; set; }
        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private int _oneDayHeight = 193;
        private int _mapHeight = 0;
        private int _totalBerthLength = 0;

        private Dictionary<DateTime, List<PortSchedule>> _assignedSchedules = new();
        private Dictionary<DateTime, List<PortSchedule>> _unassignedSchedules = new();
        private List<ProximityAlert> _proximityAlerts = new();

        private string _userName = "";
        private int _selectedPortScheduleId = 0;

        protected override async Task OnInitializedAsync()
        {
            await SetUserInfomationAsync();
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
        }

        protected override void OnParametersSet()
        {
            SetMapWidth();
            SetMapHeight();
            SetVesselMapItems();
        }

        private async Task PortShedule_OnClickAsync(PortSchedule portSchedule)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                if (_selectedPortScheduleId != portSchedule.Id)
                {
                    await OnPortScheduleSelected.InvokeAsync(portSchedule);
                    _selectedPortScheduleId = portSchedule.Id;
                }
                else
                {
                    await OnPortScheduleSelected.InvokeAsync(null);
                    _selectedPortScheduleId = 0;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private void SetMapWidth()
        {
            _totalBerthLength = Berths?.Sum(x => x.Length) ?? 0;
        }

        private void SetMapHeight()
        {
            _mapHeight = _oneDayHeight * DisplayDays;
        }

        private void SetVesselMapItems()
        {
            _assignedSchedules = Portschedules
                .Where(x => x.IsAssigned)
                .OrderBy(x => x.MstPortschedule.Etb)
                .ThenBy(x => x.MstPortschedule.BitNo)
                .GroupBy(x => x.MstPortschedule.Etb.Value.Date)
                .ToDictionary(x => x.Key, x => x.ToList());

            _unassignedSchedules = Portschedules
                .Where(x => !x.IsAssigned)
                .OrderBy(x => x.MstPortschedule.Eta)
                .GroupBy(x => x.MstPortschedule.Eta.Value.Date)
                .ToDictionary(x => x.Key, x => x.ToList());

            SetProximityAlerts();
        }

        private void SetProximityAlerts()
        {
            var assignedScheduleList = _assignedSchedules.Values
                .SelectMany(x => x)
                .ToList();
            var proximityAlerts = new List<ProximityAlert>();
            foreach (var assignedSchedule in assignedScheduleList)
            {
                var parallelSchedules = assignedScheduleList
                    .Where(comparedSchedule =>
                        comparedSchedule.MstPortschedule.Etb <= assignedSchedule.MstPortschedule.Etb
                        && assignedSchedule.MstPortschedule.Etb < comparedSchedule.MstPortschedule.Etd)
                    .ToList();

                if (!parallelSchedules.Any())
                    continue;

                // 閾値より広げることが目的だがUI上は切り下げ表示するため、+1して閾値と同じ値の表示が出るようにする
                var proximityAlertDistance = 50 + 1;
                foreach (var parallelSchedule in parallelSchedules)
                {
                    var bowDistanceOfAssignedSchedule = CalculateBowPositionDistance(assignedSchedule);
                    var sternDistanceOfAssignedSchedule = CalculateSternPositionDistance(assignedSchedule);
                    var bowDistanceOfparallelSchedule = CalculateBowPositionDistance(parallelSchedule);
                    var sternDistanceOfparallelSchedule = CalculateSternPositionDistance(parallelSchedule);
                    var distanceList = new List<decimal>
                    {
                        bowDistanceOfAssignedSchedule,
                        sternDistanceOfAssignedSchedule,
                        bowDistanceOfparallelSchedule,
                        sternDistanceOfparallelSchedule
                    }
                    .OrderBy(x => x)
                    .ToList();

                    var distanceBetweenVessels = Math.Abs(distanceList[2] - distanceList[1]);
                    var parallelScheduleIsProximityAlertTarget = distanceBetweenVessels < proximityAlertDistance;
                    if (!parallelScheduleIsProximityAlertTarget)
                        continue;

                    var proximityAlert = new ProximityAlert();
                    proximityAlert.Top = _oneDayHeight * (assignedSchedule.MstPortschedule.Etb.Value - FirstDate).TotalDays;
                    proximityAlert.Length = distanceBetweenVessels;
                    if (assignedSchedule.IsBerthingOnRightSide && assignedSchedule.MstPortschedule.BitNo < parallelSchedule.MstPortschedule.BitNo)
                        proximityAlert.Left = bowDistanceOfAssignedSchedule;
                    else if (assignedSchedule.IsBerthingOnRightSide && parallelSchedule.MstPortschedule.BitNo < assignedSchedule.MstPortschedule.BitNo)
                        proximityAlert.Left = sternDistanceOfAssignedSchedule - distanceBetweenVessels;
                    else if (assignedSchedule.IsBerthingOnLeftSide && assignedSchedule.MstPortschedule.BitNo < parallelSchedule.MstPortschedule.BitNo)
                        proximityAlert.Left = sternDistanceOfAssignedSchedule;
                    else if (assignedSchedule.IsBerthingOnLeftSide && parallelSchedule.MstPortschedule.BitNo < assignedSchedule.MstPortschedule.BitNo)
                        proximityAlert.Left = bowDistanceOfAssignedSchedule - distanceBetweenVessels;

                    if (!proximityAlerts.Any(x => x == proximityAlert))
                        proximityAlerts.Add(proximityAlert);
                }
            }
            _proximityAlerts = proximityAlerts;
        }

        private decimal CalculateBridgeBitDistance(PortSchedule portSchedule)
        {
            var baseBridgeBit = Bits.Single(x => x.BitNo == portSchedule.MstPortschedule.BitNo);
            var detailBridgeBitDistance = baseBridgeBit.DistanceFromZero + portSchedule.BridgeBitAdjustmentDistance;
            return detailBridgeBitDistance;
        }

        private decimal CalculateBowPositionDistance(PortSchedule portSchedule)
        {
            var bridgeBitDistance = CalculateBridgeBitDistance(portSchedule);
            var bowToBridge = portSchedule.MsmVessel.BowToBridge.Value;

            if (portSchedule.IsBerthingOnRightSide)
                return bridgeBitDistance + bowToBridge;
            else if (portSchedule.IsBerthingOnLeftSide)
                return bridgeBitDistance - bowToBridge;
            else
                throw new InvalidDataException();
        }

        private decimal CalculateSternPositionDistance(PortSchedule portSchedule)
        {
            var bridgeBitDistance = CalculateBridgeBitDistance(portSchedule);
            var vesselLength = portSchedule.MsmVessel.Length.Value;
            var bowToBridge = portSchedule.MsmVessel.BowToBridge.Value;
            var sternToBridge = vesselLength - bowToBridge;

            if (portSchedule.IsBerthingOnRightSide)
                return bridgeBitDistance - sternToBridge;
            else if (portSchedule.IsBerthingOnLeftSide)
                return bridgeBitDistance + sternToBridge;
            else
                throw new InvalidDataException();
        }

        private string CalculateScheduleStyle(PortSchedule portschedule)
        {
            var style = "display:none;";
            try
            {
                var styles = new List<string>();

                var leftBit = Bits.Single(x => x.BitNo == portschedule.MstPortschedule.StartBit);
                var left = $"left: {leftBit.DistanceFromZero}px;";
                styles.Add(left);

                var rightBit = Bits.Single(x => x.BitNo == portschedule.MstPortschedule.EndBit);
                var width = $"width: {rightBit.DistanceFromZero - leftBit.DistanceFromZero}px;";
                styles.Add(width);

                var etbDaysFromFirstDay = (portschedule.MstPortschedule.Etb.Value - FirstDate).TotalDays;
                var top = $"top: {_oneDayHeight * etbDaysFromFirstDay}px;";
                styles.Add(top);

                var etdDaysFromEtb = (portschedule.MstPortschedule.Etd.Value - portschedule.MstPortschedule.Etb.Value).TotalDays;
                var height = $"height: {_oneDayHeight * etdDaysFromEtb}px;";
                styles.Add(height);

                if (portschedule.MstPortschedule.PortScheduleId == _selectedPortScheduleId)
                    styles.Add("z-index: 99;");

                style = string.Join(" ", styles);
            }
            catch (Exception ex)
            {
                style = "display:none;";
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            return style;
        }

        private string CalculateBridgeBitStyle(PortSchedule portschedule)
        {
            var style = "display:none;";
            try
            {
                var styles = new List<string>();

                var bowToBridge = portschedule.MsmVessel.BowToBridge;
                var centerAdjustment = 3;
                if (portschedule.IsBerthingOnRightSide)
                {
                    var vesselLength = portschedule.MsmVessel.Length;
                    var sternToBridge = vesselLength - bowToBridge;
                    var left = $"left:{sternToBridge - centerAdjustment}px;";
                    styles.Add(left);
                }
                else if (portschedule.IsBerthingOnLeftSide)
                {
                    var left = $"left:{bowToBridge - centerAdjustment}px;";
                    styles.Add(left);
                }
                else
                {
                    throw new InvalidDataException();
                }


                style = string.Join(" ", styles);
            }
            catch (Exception ex)
            {
                style = "display:none;";
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            return style;
        }

        private string CalculateVesselBerthingTimeStyle(PortSchedule portschedule)
        {
            var style = "display:none;";
            try
            {
                var styles = new List<string>();

                var vesselLength = portschedule.MsmVessel.Length;
                var width = $"width: {vesselLength}px;";
                var backgroundColor = $"background-color: lightcyan;";

                if (_selectedPortScheduleId == portschedule.Id)
                    backgroundColor = $"background-color: lightyellow;";

                styles.Add(width);
                styles.Add(backgroundColor);

                var leftBit = Bits.Single(x => x.BitNo == portschedule.MstPortschedule.StartBit);
                var bridgeBit = Bits.Single(x => x.BitNo == portschedule.MstPortschedule.BitNo);
                var bowToBridge = portschedule.MsmVessel.BowToBridge;

                var distanceFromLeftBitToBridge = bridgeBit.DistanceFromZero - leftBit.DistanceFromZero + portschedule.BridgeBitAdjustmentDistance;
                if (portschedule.IsBerthingOnRightSide)
                {
                    var sternToBridge = vesselLength - bowToBridge;
                    var sternPosition = distanceFromLeftBitToBridge - sternToBridge;
                    var left = $"left: {sternPosition}px;";
                    styles.Add(left);
                }
                else if (portschedule.IsBerthingOnLeftSide)
                {
                    var bowPosition = distanceFromLeftBitToBridge - bowToBridge;
                    var left = $"left: {bowPosition}px;";
                    styles.Add(left);
                }
                else
                {
                    throw new InvalidDataException();
                }

                style = string.Join(" ", styles);
            }
            catch (Exception ex)
            {
                style = "display:none;";
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            return style;
        }

        private string CalculateVesselStyle(PortSchedule portschedule)
        {
            var style = "display:none;";
            try
            {
                var styles = new List<string>();
                SetVesselColor();
                SetVesselBowShape();
                style = string.Join(" ", styles);

                void SetVesselColor()
                {
                    var vesselColor = portschedule?.MsmOperator?.VesselColor;
                    if (string.IsNullOrWhiteSpace(vesselColor))
                        vesselColor = DefaultColor.BackColor;
                    else
                        vesselColor = $"#{vesselColor}";
                    styles.Add($"background-color: {vesselColor};");
                }

                void SetVesselBowShape()
                {
                    if (portschedule.IsBerthingOnRightSide)
                        styles.Add("border-radius: 0px 16px 16px 0px");
                    else if (portschedule.IsBerthingOnLeftSide)
                        styles.Add("border-radius: 16px 0px 0px 16px");
                }
            }
            catch (Exception ex)
            {
                style = "display:none;";
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            return style;
        }

        private string CalculateStartBitRopeLength(PortSchedule portschedule)
        {
            var displayedStartBitRopeLength = "";

            try
            {
                var startBit = Bits.Single(x => x.BitNo == portschedule.MstPortschedule.StartBit);
                var bridgeBit = Bits.Single(x => x.BitNo == portschedule.MstPortschedule.BitNo);
                var vesselLength = portschedule.MsmVessel.Length.Value;
                var bowToBridge = portschedule.MsmVessel.BowToBridge.Value;

                var distanceFromStartBitToBridge = Math.Abs(startBit.DistanceFromZero - (bridgeBit.DistanceFromZero + portschedule.BridgeBitAdjustmentDistance));
                if (portschedule.IsBerthingOnRightSide)
                {
                    var sternToBridge = Math.Abs(vesselLength - bowToBridge);
                    var startBitRopeLength = Math.Abs(distanceFromStartBitToBridge - sternToBridge);
                    displayedStartBitRopeLength = $"{Math.Round(startBitRopeLength, MidpointRounding.AwayFromZero)}";
                }
                else if (portschedule.IsBerthingOnLeftSide)
                {
                    var startBitRopeLength = Math.Abs(distanceFromStartBitToBridge - bowToBridge);
                    displayedStartBitRopeLength = $"{Math.Round(startBitRopeLength, MidpointRounding.AwayFromZero)}";
                }
                else
                {
                    throw new InvalidDataException();
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            return displayedStartBitRopeLength;
        }

        private string CalculateEndBitRopeLength(PortSchedule portschedule)
        {
            var displayedEndBitRopeLength = "";

            try
            {
                var endBit = Bits.Single(x => x.BitNo == portschedule.MstPortschedule.EndBit);
                var bridgeBit = Bits.Single(x => x.BitNo == portschedule.MstPortschedule.BitNo);
                var vesselLength = portschedule.MsmVessel.Length.Value;
                var bowToBridge = portschedule.MsmVessel.BowToBridge.Value;

                var distanceFromEndBitToBridge = Math.Abs(endBit.DistanceFromZero - (bridgeBit.DistanceFromZero + portschedule.BridgeBitAdjustmentDistance));
                if (portschedule.IsBerthingOnRightSide)
                {
                    var endBitRopeLength = Math.Abs(distanceFromEndBitToBridge - bowToBridge);
                    displayedEndBitRopeLength = $"{Math.Round(endBitRopeLength, MidpointRounding.AwayFromZero)}";
                }
                else if (portschedule.IsBerthingOnLeftSide)
                {
                    var sternToBridge = Math.Abs(vesselLength - bowToBridge);
                    var endBitRopeLength = Math.Abs(distanceFromEndBitToBridge - sternToBridge);
                    displayedEndBitRopeLength = $"{Math.Round(endBitRopeLength, MidpointRounding.AwayFromZero)}";
                }
                else
                {
                    throw new InvalidDataException();
                }
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            return displayedEndBitRopeLength;
        }

        private async Task PortShedule_OnDblClickAsync(PortSchedule portSchedule)
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await ShowEditPortschedule.InvokeAsync(portSchedule);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private string CalculateScheduleInfoStyle(PortSchedule portschedule)
        {
            var style = "display:none;";
            try
            {
                var styles = new List<string>();
                var backgroundColor = $"background-color: lightcyan;";

                if (_selectedPortScheduleId == portschedule.Id)
                    backgroundColor = $"background-color: lightyellow;";

                styles.Add(backgroundColor);
                style = string.Join(" ", styles);
            }
            catch (Exception ex)
            {
                style = "display:none;";
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            return style;
        }
    }
}
