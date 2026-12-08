using MS_WEB.Data;

namespace MS_WEB.Pages.MS028
{
    public class PortSchedule
    {
        public PortSchedule()
        {

        }

        public PortSchedule(
            MstPortschedule mstPortschedule,
            MsmVessel msmVessel,
            MsmOperator msmOperator)
        {
            MstPortschedule = mstPortschedule;
            MsmVessel = msmVessel;
            MsmOperator = msmOperator;
        }

        public MstPortschedule MstPortschedule { get; set; } = new();
        public MsmVessel MsmVessel { get; set; } = new();
        public MsmOperator MsmOperator { get; set; } = new();

        public int Id
            => MstPortschedule.PortScheduleId;

        public bool IsBerthingOnRightSide
            => MstPortschedule.BerthingDirection == 0;

        public bool IsBerthingOnLeftSide
            => MstPortschedule.BerthingDirection == 1;

        public int BridgeBitAdjustmentDistance
            => MstPortschedule switch
            {
                { BitNo: var bitNo, BridgeBitMovingDirectionBit: var adjustmentBitNo } when adjustmentBitNo.HasValue && bitNo > adjustmentBitNo
                    => -MstPortschedule.BridgeBitMovingDistance.GetValueOrDefault(),
                { BitNo: var bitNo, BridgeBitMovingDirectionBit: var adjustmentBitNo } when adjustmentBitNo.HasValue && bitNo == adjustmentBitNo
                    => 0,
                { BitNo: var bitNo, BridgeBitMovingDirectionBit: var adjustmentBitNo } when adjustmentBitNo.HasValue && bitNo < adjustmentBitNo
                    => MstPortschedule.BridgeBitMovingDistance.GetValueOrDefault(),
                { BridgeBitMovingDirectionBit: var adjustmentBitNo } when !adjustmentBitNo.HasValue
                    => 0,
                { BitNo: _ }
                    => 0,
            };

        public bool IsAssigned
            => MstPortschedule.Etb.HasValue
            && MstPortschedule.Etd.HasValue
            && MstPortschedule.BitNo.GetValueOrDefault() > 1
            && MstPortschedule.BerthingDirection.HasValue;
    }
}
