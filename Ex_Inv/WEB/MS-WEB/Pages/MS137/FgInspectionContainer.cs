using MS_WEB.Data;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS137
{
    public class FgInspectionContainer
    {
        public FgInspectionContainer() { }

        public FgInspectionContainer(string _userName, MstContainer mstContainer, MstInspection mstInspection, MstBooking mstBooking, MstPermission mstPermission, MsmCommon msmCommon, MstBl mstBl, MstPortschedule mstPortSchedule, MstDamage mstDamage, YotEir yotEir, MsmShippingLine msmShippingLine, MsmVessel msmVessel)
        {
            OperatorCd = mstInspection.OperatorCd;
            OperatorNmJpn = mstInspection.OperatorNmJpn;
            ShippingCd = mstInspection.ShippingCd;
            ShippingNmJpn = mstInspection.ShippingNmJpn;
            VesselCd = mstInspection.VesselCd;
            VesselNmJpn = mstInspection.VesselNmJpn;
            ConsigneeNm = mstBl != null ? mstBl.ConsigneeNm : mstBooking.ConsigneeNm;
            FreightformCd = mstContainer.FreightformCd;
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerNo = mstContainer.ContainerNo;
            ContainerSize = mstContainer.ContainerSize;
            ContainerType = mstContainer.ContainerType;
            ContainerHeight = mstContainer.ContainerHeight;
            GrossWeight = mstContainer.GrossWeight;
            SetReeferTemp = mstContainer.SetReeferTemp;
            SetReeferUnit = mstContainer.SetReeferUnit;
            VentilatorOpeningDiv = mstContainer.VentilatorOpeningDiv;
            AmountOfVentilation = mstContainer.AmountOfVentilation;
            VentilationStatus = msmCommon.Value2;
            Remarks = mstContainer.Remarks;
            ReceptionDt = mstPermission.ReceptionDt;
            ImpOrExp = mstContainer.ImpOrExp;
            VoyageNo = mstInspection.VoyageNo;
            RoutesCd = mstPortSchedule.RoutesCd;
            AsDryFlg = mstContainer.AsDryFlg;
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
            RemarksAdd = (mstBl != null ? mstBl.RemarksAdd : mstBooking.RemarksAdd);
            DamageCleanDiv = mstDamage.DamageCleanDiv;
            GateRemark = mstContainer.GateRemark;
            CarrierJp = mstContainer.CarrierJp;
            Seal1 = mstContainer.Seal1;
            Seal2 = mstContainer.Seal2;
            Seal3 = mstContainer.Seal3;
            Reseal1 = mstContainer.Reseal1;
            Reseal2 = mstContainer.Reseal2;
            Reseal3 = mstContainer.Reseal3;
            HandOverSealNo1 = mstContainer.HandOverSealNo1;
            HandOverSealNo2 = mstContainer.HandOverSealNo2;
            HandOverSealNo3 = mstContainer.HandOverSealNo3;
            UserNm = _userName;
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
        public string GateRemark { get; set; }
        public string Seal1 { get; set; }
        public string Seal2 { get; set; }
        public string Seal3 { get; set; }
        public string Reseal1 { get; set; }
        public string Reseal2 { get; set; }
        public string Reseal3 { get; set; }
        public string VentilatorOpeningDiv { get; set; }
        public string VentilationStatus { get; set; }
        public string AmountOfVentilation { get; set; }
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
        public string TextColorShip { get; set; }
        public string BackColorShip { get; set; }
        public string TextColor { get; set; }
        public string BackColor { get; set; }
        public string TextColorVoy { get; set; }
        public string BackColorVoy { get; set; }
        public string FreightformCd { get; set; }
        public DateTime? ReceptionDt { get; set; }
        public string HandOverSealNo1 { get; set; }
        public string HandOverSealNo2 { get; set; }
        public string HandOverSealNo3 { get; set; }
        public string LastUpdatedByCd { get; set; }
    }
}
