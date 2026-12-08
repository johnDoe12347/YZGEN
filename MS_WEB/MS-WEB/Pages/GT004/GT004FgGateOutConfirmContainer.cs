using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;
using MS_WEB.Shared;

namespace MS_WEB.Pages.GT004
{
    public class GT004FgGateOutConfirmContainer
    {
        public GT004FgGateOutConfirmContainer() { }

        public GT004FgGateOutConfirmContainer(MstContainer mstContainer, MstBooking mstBooking, MstPortschedule mstPortSchedule, MstDamage mstDamage, YotWorkResult yotWorkResult,
             YotEir yotEir, MstPermission mstPermission, MsmCommon msmCommon, MsmShippingLine msmShippingLine, MsmVessel msmVessel, MstBl mstBl)
        {
            BookingId = mstBooking.BookingId;
            OperatorCd = mstBooking.OperatorCd;
            OperatorNmJpn = mstBooking.OperatorNmJpn;
            Eta = mstPortSchedule.Eta?.ToString("yyyy/MM/dd");
            ShippingCd = mstBooking.ShippingCd;
            ShippingNmJpn = mstBooking.ShippingNmJpn;
            Pot = mstContainer.Pot;
            Pol = mstContainer.Pol;
            Pod = mstContainer.Pod;
            FinalDestinationCd = mstContainer.FinalDestinationCd;
            VesselCd = mstBooking.VesselCd;
            VesselNmJpn = mstBooking.VesselNmJpn;
            ConsigneeNm = mstBooking.ConsigneeNm;
            BLNo = mstBl.BlNo;
            BookingNo = mstBooking.BookingNo;
            Movement = mstContainer.Movement;
            CommodityNmJpn = mstBooking.CommodityNmJpn;
            PackageCd = mstBooking.PackageCd;
            FreightformCd = mstBooking.FreightformCd;
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerSize = mstContainer.ContainerSize;
            ContainerType = mstContainer.ContainerType;
            ContainerHeight = mstContainer.ContainerHeight;
            GrossWeight = mstContainer.GrossWeight;
            SetReeferTemp = mstContainer.SetReeferTemp;
            SetReeferUnit = mstContainer.SetReeferUnit;
            VentilatorOpeningDiv = mstContainer.VentilatorOpeningDiv.GetValueOrDefault() == 0 ? "%" : mstContainer.VentilatorOpeningDiv.GetValueOrDefault() == 1 ? "CMH" : "";
            AmountOfVentilation = GetAmountOfVentilation(VentilatorOpeningDiv, mstContainer);
            Remarks = mstBooking.Remarks;
            ReceptionDt = mstPermission.ReceptionDt;
            VoyageNo = mstBooking.VoyageNo;
            RoutesCd = mstPortSchedule.RoutesCd;
            ReturnPreplace = mstContainer.ReturnPreplace;
            DangerImdg1 = mstContainer.DangerImdg1;
            DangerImdg2 = mstContainer.DangerImdg2;
            DangerImdg3 = mstContainer.DangerImdg3;
            DangerImdg4 = mstContainer.DangerImdg4;
            DangerImdg5 = mstContainer.DangerImdg5;
            DangerUn1 = mstContainer.DangerUn1;
            DangerUn2 = mstContainer.DangerUn2;
            DangerUn3 = mstContainer.DangerUn3;
            DangerUn4 = mstContainer.DangerUn4;
            DangerUn5 = mstContainer.DangerUn5;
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
            Reseal1 = mstContainer.Reseal1;
            Reseal2 = mstContainer.Reseal2;
            Reseal3 = mstContainer.Reseal3;
            OverTop = mstContainer.OverTop;
            OverWideLeft = mstContainer.OverWideLeft;
            OverWideRight = mstContainer.OverWideRight;
            OverLengthFront = mstContainer.OverLengthFront;
            OverLengthAfter = mstContainer.OverLengthAfter;
            PlacardNo = yotWorkResult.PlacardNo;
            Address = yotWorkResult.LocationFrom;
            UserNm = yotEir.UserNm;
            TextColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.TextColor) ? DefaultColor.TextColor : msmShippingLine.TextColor;
            BackColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.BackColor) ? DefaultColor.BackColor : msmShippingLine.BackColor;
            TextColor = string.IsNullOrWhiteSpace(msmVessel?.TextColor) ? DefaultColor.TextColor : msmVessel.TextColor;
            BackColor = string.IsNullOrWhiteSpace(msmVessel?.BackColor) ? DefaultColor.BackColor : msmVessel.BackColor;
            TextColorVoy = string.IsNullOrWhiteSpace(mstPortSchedule?.TextColorExp) ? DefaultColor.TextColor : mstPortSchedule.TextColorExp;
            BackColorVoy = string.IsNullOrWhiteSpace(mstPortSchedule?.BackColorExp) ? DefaultColor.BackColor : mstPortSchedule.BackColorExp;
        }

        private string? GetAmountOfVentilation(string? ventilatorOpeningDiv, MstContainer container)
        {
            var amountOfVentilation = "";

            if (ventilatorOpeningDiv == "%")
                amountOfVentilation = container.VentOpenRate.ToString();
            else if (ventilatorOpeningDiv == "CMH")
                amountOfVentilation = container.AmountOfVentilation;

            return amountOfVentilation;
        }

        public int? BookingId { get; set; }
        public string OperatorCd { get; set; }
        public string OperatorNmJpn { get; set; }
        public string Eta { get; set; }
        public string ShippingCd { get; set; }
        public string ShippingNmJpn { get; set; }
        public string Pot { get; set; }
        public string Pol { get; set; }
        public string Pod { get; set; }
        public string FinalDestinationCd { get; set; }
        public string VesselCd { get; set; }
        public string VesselNmJpn { get; set; }
        public string ConsigneeNm { get; set; }
        public string BLNo { get; set; }
        public string BookingNo { get; set; }
        public string Movement { get; set; }
        public string CommodityNmJpn { get; set; }
        public string PackageCd { get; set; }
        public string FreightformCd { get; set; }
        public int? ContainerInfoId { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public decimal? GrossWeight { get; set; }
        public string SetReeferTemp { get; set; }
        public int? SetReeferUnit { get; set; }
        public string VentilatorOpeningDiv { get; set; }
        public string AmountOfVentilation { get; set; }
        public string Remarks { get; set; }
        public DateTime? ReceptionDt { get; set; }
        public string VoyageNo { get; set; }
        public string RoutesCd { get; set; }
        public string ReturnPreplace { get; set; }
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
        public string Reseal1 { get; set; }
        public string Reseal2 { get; set; }
        public string Reseal3 { get; set; }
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
        public string? PlacardNo { get; set; }
        public string Address { get; set; }
        public string? LastUpdatedByCd { get; set; }
    }
}
