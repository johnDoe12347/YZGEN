using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS133
{
    public class ForwardingDataForGridView
    {
        public ForwardingDataForGridView() { }

        public ForwardingDataForGridView(MstForwarding mstForwarding, MsmShippingLine msmShippingLine, MsmVessel msmVessel)
        {
            ForwardingId = mstForwarding.ForwardingId;
            ForwardingNo = mstForwarding.ForwardingNo;
            OperatorCd = mstForwarding.OperatorCd;
            OperatorNmJpn = mstForwarding.OperatorNmJpn;
            ShippingCd = mstForwarding.ShippingCd;
            ShippingNmJpn = mstForwarding.ShippingNmJpn;
            VesselCd = mstForwarding.VesselCd;
            VesselNmJpn = mstForwarding.VesselNmJpn;
            VoyageNo = mstForwarding.VoyageNo;
            ForwardingTo = mstForwarding.ForwardingTo;
            ForwardingDate = mstForwarding.ForwardingDate;
            FowardingRemarks = mstForwarding.Remarks;
            ForwardingRemarksAdd = mstForwarding.RemarksAdd;
            TextColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.TextColor) ? DefaultColor.TextColor : msmShippingLine.TextColor;
            BackColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.BackColor) ? DefaultColor.BackColor : msmShippingLine.BackColor;
            TextColor = string.IsNullOrWhiteSpace(msmVessel?.TextColor) ? DefaultColor.TextColor : msmVessel.TextColor;
            BackColor = string.IsNullOrWhiteSpace(msmVessel?.BackColor) ? DefaultColor.BackColor : msmVessel.BackColor;
        }

        public int? ForwardingId { get; set; }
        public string ForwardingNo { get; set; }
        public string OperatorCd { get; set; }
        public string OperatorNmJpn { get; set; }
        public string ShippingCd { get; set; }
        public string ShippingNmJpn { get; set; }
        public string VesselCd { get; set; }
        public string VesselNmJpn { get; set; }
        public string VoyageNo { get; set; }
        public string ForwardingTo { get; set; }
        public DateTime? ForwardingDate { get; set; }
        public string FowardingRemarks { get; set; }
        public string ForwardingRemarksAdd { get; set; }
        public string TextColorShip { get; set; }
        public string BackColorShip { get; set; }
        public string TextColor { get; set; }
        public string BackColor { get; set; }
        public int ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public int? GateOutWhetherFlg { get; set; } = 0;
        public string WorkIssuedDt { get; set; }
        public string? PlacardNo { get; set; }
        public string ContainerRemarks { get; set; }
        public string CarrierJp { get; set; }
        public int? OverTop { get; set; }
        public int? OverWideLeft { get; set; }
        public int? OverWideRight { get; set; }
        public int? OverLengthFront { get; set; }
        public int? OverLengthAfter { get; set; }
        public string UserNm { get; set; }
        public string LocationTo { get; set; }
        public int NumberOfPlacard { get; set; } = 2;
        public string LastUpdatedByCd { get; set; }

        public MstContainer ConvertToMstContainer()
        {
            return new MstContainer
            {
                ContainerInfoId = this.ContainerInfoId,
                ContainerNo = this.ContainerNo,
                ContainerSize = this.ContainerSize,
                ContainerType = this.ContainerType,
                ContainerHeight = this.ContainerHeight,
                Remarks = this.ContainerRemarks,
                CarrierJp = this.CarrierJp,
                LastUpdatedByCd = this.LastUpdatedByCd
            };
        }
    }
}
