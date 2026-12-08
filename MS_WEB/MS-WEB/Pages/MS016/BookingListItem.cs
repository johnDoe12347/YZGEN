using MS_WEB.Data;

namespace MS_WEB.Pages.MS016
{
    internal class BookingListItem : MstBooking
    {
        internal int? DisplayQuantity { get; set; }
        internal int? ContainerInfoId { get; set; }
        internal string? ContainerNo { get; set; }
        internal string? BackColorShip { get; set; }
        internal string? TextColorShip { get; set; }
    }
}
