using MS_WEB.Data;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS129
{
    public class FGInspectionContainer
    {
        public FGInspectionContainer() { }

        public FGInspectionContainer(string userName, MstContainer mstContainer, MstInspection mstInspection, MstBooking mstBooking, MstBl mstBl, MstPortschedule mstPortSchedule, MstDamage mstDamage, YotEir yotEir, MsmCommon msmCommon, MsmShippingLine msmShippingLine, MsmVessel msmVessel)
        {
            OperatorCd = mstInspection.OperatorCd;
            OperatorNmJpn = mstInspection.OperatorNmJpn;
            ImpOrExp = mstContainer.ImpOrExp;
            VesselCd = mstInspection.VesselCd;
            VesselNmJpn = mstInspection.VesselNmJpn;
            VoyageNo = mstInspection.VoyageNo;
            RoutesCd = mstPortSchedule.RoutesCd;
            SpecialRemarksCd = mstContainer.SpecialRemarksCd;
            CommodityNmJpn = (mstBl != null ? mstBl.CommodityNmJpn : mstBooking.CommodityNmJpn);
            PackageCd = mstContainer.PackageCd;
            Por = (mstBl != null ? mstBl.Por : mstBooking.Por);
            Pol = mstContainer.Pol;
            Pod = mstContainer.Pod;
            FinalDestinationCd = mstContainer.FinalDestinationCd;
            ShippingCd = mstInspection.ShippingCd;
            ShippingNmJpn = mstInspection.ShippingNmJpn;
            ConsigneeNm = (mstBl != null  ? mstBl.ConsigneeNm : mstBooking.ConsigneeNm);
            Remarks = mstContainer.Remarks;
            RemarksAdd = (mstBl != null ? mstBl.RemarksAdd : mstBooking.RemarksAdd);
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerNo = mstContainer.ContainerNo;
            ContainerSize = mstContainer.ContainerSize;
            ContainerType = mstContainer.ContainerType;
            ContainerHeight = mstContainer.ContainerHeight;
            AsDryFlg = mstContainer.AsDryFlg;
            GrossWeight = mstContainer.GrossWeight;
            SetReeferTemp = mstContainer.SetReeferTemp;
            SetReeferUnit = mstContainer.SetReeferUnit;
            CarrierJp = mstContainer.CarrierJp;
            DamageCleanDiv = mstDamage.DamageCleanDiv;
            DamageCleanDivName = MswCode.DamageClearDiv.GetName(mstDamage.DamageCleanDiv);
            GateRemark = mstContainer.GateRemark;
            Seal1 = mstContainer.Seal1;
            Seal2 = mstContainer.Seal2;
            Seal3 = mstContainer.Seal3;
            Reseal1 = mstContainer.Reseal1;
            Reseal2 = mstContainer.Reseal2;
            Reseal3 = mstContainer.Reseal3;
            VentilatorOpeningDiv = mstContainer.VentilatorOpeningDiv;
            AmountOfVentilation = !string.IsNullOrEmpty(mstContainer.VentilatorOpeningDiv)
                                        ? msmCommon.Value2
                                        : mstContainer.AmountOfVentilation;
            ContinuationInspectionFlg = mstInspection.ContinuationInspectionFlg;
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
            UserNm = userName;
            YardLocation = yotEir.YardLocation;
            TextColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.TextColor) ? DefaultColor.TextColor : msmShippingLine.TextColor;
            BackColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.BackColor) ? DefaultColor.BackColor : msmShippingLine.BackColor;
            TextColor = string.IsNullOrWhiteSpace(msmVessel?.TextColor) ? DefaultColor.TextColor : msmVessel.TextColor;
            BackColor = string.IsNullOrWhiteSpace(msmVessel?.BackColor) ? DefaultColor.BackColor : msmVessel.BackColor;
            TextColorVoy = mstContainer.ImpOrExp == 1 ? mstPortSchedule.TextColorImp : mstContainer.ImpOrExp == 2 ? mstPortSchedule.TextColorExp : DefaultColor.TextColor;
            BackColorVoy = mstContainer.ImpOrExp == 1 ? mstPortSchedule.BackColorImp : mstContainer.ImpOrExp == 2 ? mstPortSchedule.BackColorExp : DefaultColor.BackColor;
        }

        public string OperatorCd { get; set; }
        public string OperatorNmJpn { get; set; }
        public int? ImpOrExp { get; set; }
        public string VesselCd { get; set; }
        public string VesselNmJpn { get; set; }
        public string VoyageNo { get; set; }
        public string RoutesCd { get; set; }
        public string SpecialRemarksCd { get; set; }
        public string CommodityNmJpn { get; set; }
        public string PackageCd { get; set; }
        public string Por { get; set; }
        public string Pol { get; set; }
        public string Pod { get; set; }
        public string FinalDestinationCd { get; set; }
        public string ShippingCd { get; set; }
        public string ShippingNmJpn { get; set; }
        public string ConsigneeNm { get; set; }
        public string Remarks { get; set; }
        public string RemarksAdd { get; set; }
        public int? ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public int? AsDryFlg { get; set; }
        public decimal? GrossWeight { get; set; }
        public string SetReeferTemp { get; set; }
        public int? SetReeferUnit { get; set; }
        public string CarrierJp { get; set; }
        public int? DamageCleanDiv { get; set; }
        public string DamageCleanDivName { get; set; }
        public string GateRemark { get; set; }
        public string Seal1 { get; set; }
        public string Seal2 { get; set; }
        public string Seal3 { get; set; }
        public string Reseal1 { get; set; }
        public string Reseal2 { get; set; }
        public string Reseal3 { get; set; }
        public string VentilatorOpeningDiv { get; set; }
        public string AmountOfVentilation { get; set; }
        public int? ContinuationInspectionFlg { get; set; }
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
        public string UserNm { get; set; }
        public string YardLocation { get; set; }
        public string TextColorShip { get; set; }
        public string BackColorShip { get; set; }
        public string TextColor { get; set; }
        public string BackColor { get; set; }
        public string TextColorVoy { get; set; }
        public string BackColorVoy { get; set; }
        public string LastUpdatedByCd { get; set; }
    }
}
