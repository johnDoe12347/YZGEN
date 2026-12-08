using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared;
using MS_WEB.Shared.Exceptions;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS028
{
    public partial class PortScherduleAdjuster : ComponentBase
    {
        [Inject]
        public ILogger<PortScherduleAdjuster> Logger { get; set; } = null!;
        [Inject]
        public IPortSchedulesCommandService PortSchedulesCommandService { get; set; } = null!;

        [Parameter]
        public PortSchedule PortSchedule { get; set; } = new();
        [Parameter]
        public List<MsmBit> Bits { get; set; } = new();
        [Parameter]
        public EventCallback OnAfterAdjusted { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState> authenticationStateTask { get; set; } = null!;

        private string _userName = "";
        private List<string> _errorMessages = new();

        protected override async Task OnInitializedAsync()
        {
            await SetUserInfomationAsync();
        }

        private async ValueTask SetUserInfomationAsync()
        {
            _userName = await authenticationStateTask.GetUserNameAsync();
        }

        private async Task MoveBridgeBit10metersToLeftButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await UpdateBridgeBitAsync(-10);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task MoveBridgeBit1metersToLeftButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await UpdateBridgeBitAsync(-1);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task MoveBridgeBit10metersToRightButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await UpdateBridgeBitAsync(10);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task MoveBridgeBit1metersToRightButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await UpdateBridgeBitAsync(1);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task MoveEtb60minuteEarlierButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await UpdateEtbAsync(-60);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task MoveEtb10minuteEarlierButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await UpdateEtbAsync(-10);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task MoveEtb60minuteLaterButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await UpdateEtbAsync(60);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task MoveEtb10minuteLaterButton_OnClickAsync()
        {
            Logger.WriteMethodStarted(_userName);

            try
            {
                await UpdateEtbAsync(10);
            }
            catch (Exception ex)
            {
                Logger.WriteUnexpectedExceptionOccured(ex);
            }

            Logger.WriteMethodFinished(_userName);
        }

        private async Task UpdateBridgeBitAsync(int distance)
        {
            await ValidateAsync();
            if (_errorMessages.Any()) return;

            if (PortSchedule.MstPortschedule.IsFixed.GetValueOrDefault())
                return;

            AdjustBridgeBit(distance);
            try
            {
                AdjustBitRopes();
            }
            catch (OutOfBitRangeException ex)
            {
                ShowErrorMessages(ex);
                return;
            }

            await PortSchedulesCommandService.SaveAsync(PortSchedule.MstPortschedule);
            await OnAfterAdjusted.InvokeAsync();
        }

        private void AdjustBridgeBit(int distance)
        {
            var currentDistance = CalculateBridgeBitDistance(PortSchedule);
            var adjustedDistance = currentDistance + distance;
            var bitDistanceList = Bits
                .Select(bit =>
                {
                    var distanceFromBridgeBit = Math.Abs(bit.DistanceFromZero - adjustedDistance);
                    return (distanceFromBridgeBit, bit);
                })
                .OrderBy(x => x.distanceFromBridgeBit)
                .ToList();
            var nearestBit = bitDistanceList.First();
            PortSchedule.MstPortschedule.BitNo = nearestBit.bit.BitNo;
            var bridgeBitNeedsAdjustment = nearestBit.distanceFromBridgeBit != 0;
            if (bridgeBitNeedsAdjustment)
            {
                var secondBit = bitDistanceList.Skip(1).First();
                PortSchedule.MstPortschedule.BridgeBitMovingDirectionBit = secondBit.bit.BitNo;
                PortSchedule.MstPortschedule.BridgeBitMovingDistance = nearestBit.distanceFromBridgeBit;
            }
            else
            {
                PortSchedule.MstPortschedule.BridgeBitMovingDirectionBit = null;
                PortSchedule.MstPortschedule.BridgeBitMovingDistance = null;
            }
        }

        private void AdjustBitRopes()
        {
            AdjustStartBitRope();
            AdjustEndBitRope();
        }

        private void AdjustStartBitRope()
        {
            var currentStartBitNo = PortSchedule.MstPortschedule.StartBit.Value;
            var currentStartBitRopeLength = CalculateStartBitRopeLength(currentStartBitNo);
            var minRopeLength = 15;
            if (currentStartBitRopeLength <= minRopeLength)
            {
                var adjustedBitNo = PortSchedule.MstPortschedule.StartBit - 1;
                var bitExists = Bits.Any(x => x.BitNo == adjustedBitNo.Value);
                if (!bitExists)
                    throw new OutOfBitRangeException();

                PortSchedule.MstPortschedule.StartBit = adjustedBitNo;
                return;
            }

            var nextBitNo = currentStartBitNo + 1;
            var nextBitRopeLength = CalculateStartBitRopeLength(nextBitNo);
            if (minRopeLength < nextBitRopeLength)
            {
                PortSchedule.MstPortschedule.StartBit = nextBitNo;
                return;
            }

        }

        private decimal CalculateStartBitRopeLength(int bitNo)
        {
            var adjustedDistance = CalculateBridgeBitDistance(PortSchedule);
            var startBit = Bits.Single(bit => bit.BitNo == bitNo);
            var startBitToBridge = Math.Abs(startBit.DistanceFromZero - adjustedDistance);
            var vesselLength = PortSchedule.MsmVessel.Length.Value;
            var bowToBridge = PortSchedule.MsmVessel.BowToBridge.Value;
            var sternToBridge = vesselLength - bowToBridge;

            var ropeLength = 0m;
            if (PortSchedule.IsBerthingOnRightSide)
                ropeLength = Math.Abs(startBitToBridge - sternToBridge);
            else if (PortSchedule.IsBerthingOnLeftSide)
                ropeLength = Math.Abs(startBitToBridge - bowToBridge);
            else
                throw new InvalidDataException();

            return ropeLength;
        }

        private void AdjustEndBitRope()
        {
            var currentEndBitNo = PortSchedule.MstPortschedule.EndBit.Value;
            var currentEndBitRopeLength = CalculateEndBitRopeLength(currentEndBitNo);
            var minRopeLength = 15;
            if (currentEndBitRopeLength <= minRopeLength)
            {
                var adjustedBitNo = PortSchedule.MstPortschedule.EndBit + 1;
                var bitExists = Bits.Any(x => x.BitNo == adjustedBitNo.Value);
                if (!bitExists)
                    throw new OutOfBitRangeException();

                PortSchedule.MstPortschedule.EndBit = adjustedBitNo;
                return;
            }

            var previousBitNo = currentEndBitNo - 1;
            var previousBitRopeLength = CalculateEndBitRopeLength(previousBitNo);
            if (minRopeLength < previousBitRopeLength)
            {
                PortSchedule.MstPortschedule.EndBit = previousBitNo;
                return;
            }
        }

        private decimal CalculateEndBitRopeLength(int bitNo)
        {
            var adjustedDistance = CalculateBridgeBitDistance(PortSchedule);
            var endBit = Bits.Single(bit => bit.BitNo == bitNo);
            var endBitToBridge = Math.Abs(endBit.DistanceFromZero - adjustedDistance);
            var vesselLength = PortSchedule.MsmVessel.Length.Value;
            var bowToBridge = PortSchedule.MsmVessel.BowToBridge.Value;
            var sternToBridge = vesselLength - bowToBridge;

            var ropeLength = 0m;
            if (PortSchedule.IsBerthingOnRightSide)
                ropeLength = Math.Abs(endBitToBridge - bowToBridge);
            else if (PortSchedule.IsBerthingOnLeftSide)
                ropeLength = Math.Abs(endBitToBridge - sternToBridge);
            else
                throw new InvalidDataException();

            return ropeLength;
        }

        private async Task UpdateEtbAsync(int minute)
        {
            await ValidateAsync();
            if (_errorMessages.Any()) return;

            if (PortSchedule.MstPortschedule.IsFixed.GetValueOrDefault())
                return;

            if (PortSchedule.MstPortschedule.Eta.HasValue)
                PortSchedule.MstPortschedule.Eta = PortSchedule.MstPortschedule.Eta.Value.AddMinutes(minute);

            if (PortSchedule.MstPortschedule.Etb.HasValue)
                PortSchedule.MstPortschedule.Etb = PortSchedule.MstPortschedule.Etb.Value.AddMinutes(minute);

            if (PortSchedule.MstPortschedule.WorkStartDt.HasValue)
                PortSchedule.MstPortschedule.WorkStartDt = PortSchedule.MstPortschedule.WorkStartDt.Value.AddMinutes(minute);

            if (PortSchedule.MstPortschedule.WorkEndDt.HasValue)
                PortSchedule.MstPortschedule.WorkEndDt = PortSchedule.MstPortschedule.WorkEndDt.Value.AddMinutes(minute);

            if (PortSchedule.MstPortschedule.Etd.HasValue)
                PortSchedule.MstPortschedule.Etd = PortSchedule.MstPortschedule.Etd.Value.AddMinutes(minute);

            if (PortSchedule.MstPortschedule.EstimatedTimeOfUnberthing.HasValue)
                PortSchedule.MstPortschedule.EstimatedTimeOfUnberthing = PortSchedule.MstPortschedule.EstimatedTimeOfUnberthing.Value.AddMinutes(minute);

            await PortSchedulesCommandService.SaveAsync(PortSchedule.MstPortschedule);
            await OnAfterAdjusted.InvokeAsync();

        }

        private int CalculateBridgeBitDistance(PortSchedule portSchedule)
        {
            var baseBridgeBit = Bits.Single(x => x.BitNo == portSchedule.MstPortschedule.BitNo);
            var detailBridgeBitDistance = baseBridgeBit.DistanceFromZero + portSchedule.BridgeBitAdjustmentDistance;
            return detailBridgeBitDistance;
        }

        private void ShowErrorMessages(Exception exception)
        {
            _errorMessages = new() { exception.Message };
        }

        private async Task HideErrorMessagesAsync()
        {
            _errorMessages.Clear();
            await OnAfterAdjusted.InvokeAsync();
        }

        private async ValueTask ValidateAsync()
        {
            _errorMessages.Clear();

            if (PortSchedule == null)
            {
                _errorMessages.Add(ErrorMessage._portScheduleSelectionRequired);
                return;
            }
        }
    }
}
