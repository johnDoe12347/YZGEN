using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS129
{
    public class FGForwardingInquireInfo
    {
        public FGForwardingInquireInfo() { }

        public FGForwardingInquireInfo(MstForwarding mstForwarding, MsmShippingLine msmShippingLine, MsmVessel msmVessel)
        {
            ForwardingId = mstForwarding.ForwardingId;
            OperatorCd = mstForwarding.OperatorCd;
            OperatorNmJpn = mstForwarding.OperatorNmJpn;
            VesselCd = mstForwarding.VesselCd;
            VesselNmJpn = mstForwarding.VesselNmJpn;
            VoyageNo = mstForwarding.VoyageNo;
            ForwardingNo = mstForwarding.ForwardingNo;
            ForwardingFrom = mstForwarding.ForwardingFrom;
            ForwardingDate = mstForwarding.ForwardingDate;
            ShippingCd = mstForwarding.ShippingCd;
            ShippingNmJpn = mstForwarding.ShippingNmJpn;
            Remarks = mstForwarding.Remarks;
            RemarksAdd = mstForwarding.RemarksAdd;
            TextColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.TextColor) ? DefaultColor.TextColor : msmShippingLine.TextColor;
            BackColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.BackColor) ? DefaultColor.BackColor : msmShippingLine.BackColor;
            TextColor = string.IsNullOrWhiteSpace(msmVessel?.TextColor) ? DefaultColor.TextColor : msmVessel.TextColor;
            BackColor = string.IsNullOrWhiteSpace(msmVessel?.BackColor) ? DefaultColor.BackColor : msmVessel.BackColor;
        }

        public int? ForwardingId { get; set; }
        public string OperatorCd { get; set; }
        public string OperatorNmJpn { get; set; }
        public string VesselCd { get; set; }
        public string VesselNmJpn { get; set; }
        public string VoyageNo { get; set; }
        public string ForwardingNo { get; set; }
        public string ForwardingFrom { get; set; }
        public DateTime? ForwardingDate { get; set; }
        public string ShippingCd { get; set; }
        public string ShippingNmJpn { get; set; }
        public string Remarks { get; set; }
        public string RemarksAdd { get; set; }
        public string TextColorShip { get; set; }
        public string BackColorShip { get; set; }
        public string TextColor { get; set; }
        public string BackColor { get; set; }
    }
}