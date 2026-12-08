using MS_WEB.Data;

namespace MS_WEB.Pages.MS015
{
    public class BookingContainerListItem : MstContainer
    {
        public bool? DangerImdgFlg { get; set; }
        public bool? CurrentReeferTempFlg { get; set; }
        public bool? IsVan { get; set; }
        public string? ShippingCd { get; set; }
        public string? PickDt { get; set; }
        public string? PickupPlaceCdName { get; set; }
        public string? ReturnPlaceCdName { get; set; }
        public string? GateOutPlanDate { get; set; }
        public string? GateInDate { get; set; }
        public decimal? DisplayGrossWeight { get; set; }
        public string? BookingNo { get; set; }
        public string? ConsigneeNm { get; set; }
        public string? ForwarderCd { get; set; }
        public string? NaccsProcessFlgBackColor { get; set; }
        public string? BackColorShip { get; set; }
        public string? TextColorShip { get; set; }
        public bool? HasManagementRights  { get; set; }
        public bool? IsDangerous  { get; set; }
        public string? SetReeferTempUnit { get; set; }
        public string DangerImdg1 { get; set; }
        public string DangerImdg2 { get; set; }
        public string DangerImdg3 { get; set; }
        public string DangerImdg4 { get; set; }
        public string DangerImdg5 { get; set; }
        public string DangerUn1 { get; set; }
        public string DangerUn2 { get; set; }
        public string DangerUn3 { get; set; }
        public string DangerUn4 { get; set; }
        public string DangerUn5 { get; set; }
        public string CommodityNmJpn { get; set; }
        public string Pol { get; set; }
        public string Pod { get; set; }
        public string FinalDestinationCd { get; set; }
        public string GateOutReceptDate { get; set; }
        public bool? EpPermitFlg { get; set; }
        public string GateInReceptDate { get; set; }
        public string LdListDate { get; set; }
        public string LdListNo { get; set; }
        public string? NaccsErrorCd { get; set; }
        public string? InspectionNm { get; set; }
        public DateTime? InspectionDate { get; set; }
        public int? Quantity { get; set; }
        public string PackageCd { get; set; }
        public string ImpVoyageNo { get; set; }
        public string Remarks { get; set; }
    }
}
