using MS_WEB.Data;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS137
{
    public class FgForwardingContainer
    {
        public FgForwardingContainer() { }

        public FgForwardingContainer(MstContainer mstContainer, MstForwarding mstForwading, MstPermission mstPermission,
            MstDamage mstDamage, YotEir yotEir, MsmShippingLine msmShippingLine, MsmVessel msmVessel, MsmTerminal msmTerminal)
        {
            ForwardingId = mstForwading.ForwardingId;
            OperatorCd = mstForwading.OperatorCd;
            OperatorNmJpn = mstForwading.OperatorNmJpn;
            ShippingCd = mstForwading.ShippingCd;
            ShippingNmJpn = mstForwading.ShippingNmJpn;
            VesselCd = mstForwading.VesselCd;
            VesselNmJpn = mstForwading.VesselNmJpn;
            ForwardingNo = mstForwading.ForwardingNo;

            if (msmTerminal != null)
                ForwardingTo = msmTerminal.TerminalNmJpn;
            else
                ForwardingTo = mstForwading.ForwardingTo;

            ForwardingDate = mstForwading.ForwardingDate;
            FreightformCd = mstContainer.FreightformCd;
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerNo = mstContainer.ContainerNo;
            ContainerSize = mstContainer.ContainerSize;
            ContainerType = mstContainer.ContainerType;
            ContainerHeight = mstContainer.ContainerHeight;
            Remarks = mstForwading.Remarks;
            ReceptionDt = mstPermission.ReceptionDt?.ToString("yyyy/MM/dd HH:mm") ?? "";
            VoyageNo = mstForwading.VoyageNo;
            RemarksAdd = mstForwading.RemarksAdd;
            DamageCleanDiv = mstDamage.DamageCleanDiv;
            DamageCleanDivName = MswCode.DamageClearDiv.GetName(DamageCleanDiv);
            GateRemark = mstContainer.GateRemark;
            CarrierJp = mstContainer.CarrierJp;
            OverTop = mstContainer.OverTop;
            OverWideLeft = mstContainer.OverWideLeft;
            OverWideRight = mstContainer.OverWideRight;
            OverLengthFront = mstContainer.OverLengthFront;
            OverLengthAfter = mstContainer.OverLengthAfter;
            UserNm = yotEir.UserNm;
            TextColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.TextColor) ? DefaultColor.TextColor : msmShippingLine.TextColor;
            BackColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.BackColor) ? DefaultColor.BackColor : msmShippingLine.BackColor;
            TextColor = string.IsNullOrWhiteSpace(msmVessel?.TextColor) ? DefaultColor.TextColor : msmVessel.TextColor;
            BackColor = string.IsNullOrWhiteSpace(msmVessel?.BackColor) ? DefaultColor.BackColor : msmVessel.BackColor;
        }

        public int? ForwardingId { get; set; }
        public string OperatorCd { get; set; }
        public string OperatorNmJpn { get; set; }
        public string ShippingCd { get; set; }
        public string ShippingNmJpn { get; set; }
        public string VesselCd { get; set; }
        public string VesselNmJpn { get; set; }
        public string ForwardingNo { get; set; }
        public string ForwardingTo { get; set; }
        public DateTime? ForwardingDate { get; set; }
        public string FreightformCd { get; set; }
        public int? ContainerInfoId { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public string Remarks { get; set; }
        public string ReceptionDt { get; set; }
        public string VoyageNo { get; set; }
        public string RemarksAdd { get; set; }
        public string ContainerNo { get; set; }
        public int? DamageCleanDiv { get; set; }
        public string DamageCleanDivName { get; set; }
        public string GateRemark { get; set; }
        public string CarrierJp { get; set; }
        public int? OverTop { get; set; }
        public int? OverWideLeft { get; set; }
        public int? OverWideRight { get; set; }
        public int? OverLengthFront { get; set; }
        public int? OverLengthAfter { get; set; }
        public string UserNm { get; set; }
        public string TextColorShip { get; set; }
        public string BackColorShip { get; set; }
        public string TextColor { get; set; }
        public string BackColor { get; set; }
        public string LastUpdatedByCd { get; set; }
    }
}