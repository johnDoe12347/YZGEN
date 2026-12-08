using MS_WEB.Data;

namespace MS_WEB.Pages.MS017
{
    public class BookingContainerChanges
    {
        public int? BookingId { get; set; }
        public string OperatorCd { get; set; }
        public string SelectValuePackageCd { get; set; } = "";
        public string EditValueBookingNo { get; set; } = "";
        public int? SelectVentilationOpeningDiv { get; set; }
        public string EditValueVoyageNo { get; set; }
        public string SelectValueFreightformCd { get; set; }
        public decimal? SelectGrossWeight { get; set; }
        public string? Pol { get; set; }
        public string? Pod { get; set; }
        public string? Pot { get; set; }
        public string? FinalDestinationCd { get; set; }
        public MsmOperator MsmOperator { get; set; }
        public MsmVessel SelectedVessel { get; set; }
        public MstPortschedule MstPortschedule { get; set; } = new();
        public MsmHsItem SelectedHsItem { get; set; } = new();
        public MsmShippingLine SelectedShippingLine { get; set; }
        public List<ContainerDetail> ContainerDetailsList { get; set; }
        public List<MsmCommon> ContainerHeightList { get; set; }
        public List<MsmCommon> ContainerWeightList { get; set; }
        public List<MsmTerminal> MsmTerminalList { get; set; }
        public string? Remarks { get; set; }
        public DateTime? CyCutDate { get; set; }
    }
}
