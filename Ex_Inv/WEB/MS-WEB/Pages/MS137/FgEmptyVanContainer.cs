using MS_WEB.Data;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS137
{
    public class FgEmptyVanContainer
    {
        public FgEmptyVanContainer(MstContainer mstContainer, MstBooking mstBooking, MstPortschedule mstPortSchedule, MstDamage mstDamage, YotWorkResult yotWorkResult,
            YotEir yotEir, MstPermission mstPermission, MsmCommon msmCommon, MsmShippingLine msmShippingLine, MsmVessel msmVessel)
        {
            BookingId = mstBooking.BookingId;
            OperatorCd = mstBooking.OperatorCd;
            OperatorNmJpn = mstBooking.OperatorNmJpn;
            ShippingCd = mstBooking.ShippingCd;
            ShippingNmJpn = mstBooking.ShippingNmJpn;
            VesselCd = mstBooking.VesselCd;
            VesselNmJpn = mstBooking.VesselNmJpn;
            ConsigneeNm = mstBooking.ConsigneeNm;
            BookingNo = mstBooking.BookingNo;
            Movement = mstContainer.Movement;
            CommodityNmJpn = mstBooking.CommodityNmJpn;
            PackageCd = mstBooking.PackageCd;
            FreightformCd = mstBooking.FreightformCd;
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerSize = mstContainer.ContainerSize;
            ContainerType = mstContainer.ContainerType;
            ContainerHeight = mstContainer.ContainerHeight;
            SetReeferTemp = mstContainer.SetReeferTemp;
            SetReeferUnit = mstContainer.SetReeferUnit;
            VentilatorOpeningDiv = mstContainer.VentilatorOpeningDiv;
            AmountOfVentilation = !string.IsNullOrEmpty(VentilatorOpeningDiv) ? msmCommon.Value2 : mstContainer.AmountOfVentilation;
            Remarks = mstBooking.Remarks;
            ReceptionDt = mstPermission.ReceptionDt;
            VoyageNo = mstBooking.VoyageNo;
            RoutesCd = mstPortSchedule.RoutesCd;
            LdCy = mstContainer.LdCy;
            AsDryFlg = mstContainer.AsDryFlg;
            Precool = mstContainer.Precool;
            RemarksAdd = mstBooking.RemarksAdd;
            ContainerNo = mstContainer.ContainerNo;
            RankCd = mstContainer.RankCd;
            DamageCleanDiv = mstDamage.DamageCleanDiv;
            DamageCleanDivName = MswCode.DamageClearDiv.GetName(DamageCleanDiv);
            GateRemark = mstContainer.GateRemark;
            CarrierJp = mstContainer.CarrierJp;
            Seal1 = mstContainer.Seal1;
            Seal2 = mstContainer.Seal2;
            Seal3 = mstContainer.Seal3;
            OverTop = mstContainer.OverTop;
            OverWideLeft = mstContainer.OverWideLeft;
            OverWideRight = mstContainer.OverWideRight;
            OverLengthFront = mstContainer.OverLengthFront;
            OverLengthAfter = mstContainer.OverLengthAfter;
            PlacardNo = yotWorkResult.PlacardNo;
            UserNm = yotEir.UserNm;
            TextColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.TextColor) ? DefaultColor.TextColor : msmShippingLine.TextColor;
            BackColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.BackColor) ? DefaultColor.BackColor : msmShippingLine.BackColor;
            TextColor = string.IsNullOrWhiteSpace(msmVessel?.TextColor) ? DefaultColor.TextColor : msmVessel.TextColor;
            BackColor = string.IsNullOrWhiteSpace(msmVessel?.BackColor) ? DefaultColor.BackColor : msmVessel.BackColor;
            TextColorVoy = string.IsNullOrWhiteSpace(mstPortSchedule?.TextColorExp) ? DefaultColor.TextColor : mstPortSchedule.TextColorExp;
            BackColorVoy = string.IsNullOrWhiteSpace(mstPortSchedule?.BackColorExp) ? DefaultColor.BackColor : mstPortSchedule.BackColorExp;
        }

        public FgEmptyVanContainer() { }

        public int? BookingId { get; set; }
        public string OperatorCd { get; set; }
        public string OperatorNmJpn { get; set; }
        public string ShippingCd { get; set; }
        public string ShippingNmJpn { get; set; }
        public string VesselCd { get; set; }
        public string VesselNmJpn { get; set; }
        public string ConsigneeNm { get; set; }
        public string BookingNo { get; set; }
        public string Movement { get; set; }
        public string CommodityNmJpn { get; set; }
        public string PackageCd { get; set; }
        public string FreightformCd { get; set; }
        public int? ContainerInfoId { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public string SetReeferTemp { get; set; }
        public int? SetReeferUnit { get; set; }
        public string VentilatorOpeningDiv { get; set; }
        public string AmountOfVentilation { get; set; }
        public string Remarks { get; set; }
        public DateTime? ReceptionDt { get; set; }
        public string VoyageNo { get; set; }
        public string RoutesCd { get; set; }
        public string LdCy { get; set; }
        public int? AsDryFlg { get; set; }
        public int? Precool { get; set; }
        public string RemarksAdd { get; set; }
        public string ContainerNo { get; set; }
        public string RankCd { get; set; }
        public int? DamageCleanDiv { get; set; }
        public string DamageCleanDivName { get; set; }
        public string GateRemark { get; set; }
        public string CarrierJp { get; set; }
        public string Seal1 { get; set; }
        public string Seal2 { get; set; }
        public string Seal3 { get; set; }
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
        public string TextColorVoy { get; set; }
        public string BackColorVoy { get; set; }
        public int? PlacardNo { get; set; }
        public string LastUpdatedByCd { get; set; }
    }
}
