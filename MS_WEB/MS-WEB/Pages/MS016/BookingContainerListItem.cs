using MS_WEB.Data;

namespace MS_WEB.Pages.MS016
{
    internal class BookingContainerListItem : MstContainer
    {
        internal bool? DangerImdgFlg { get; set; }
        internal bool? CurrentReeferTempFlg { get; set; }
        internal bool? VanFlg { get;set; }
        internal string? PickDt { get; set; }
        internal string? PickupPlaceCdName { get; set; }
        internal string? ReturnPlaceCdName { get; set; }
        internal string? GateOutPlanDate { get; set; }
        internal string? GateInDate { get; set; }
        internal string? DisplayGrossWeight { get; set; }
        internal string? PreviousTerminalCd { get; set; }
    }
}
