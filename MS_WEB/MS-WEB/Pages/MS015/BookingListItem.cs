using MS_WEB.Data;

namespace MS_WEB.Pages.MS015
{
    public class BookingListItem : MstBooking
    {
        public int? DisplayQuantity { get; set; }
        public int? DeliveredQuantity { get; set; }
        public int? NotYetDeliveredQuantity { get; set; }
        public int? UnassignedQuantity { get; set; }
        public int? ContainerInfoId { get; set; }
        internal string? ContainerNo { get; set; }
        internal string? BackColorShip { get; set; }
        internal string? TextColorShip { get; set; }
    }
}
