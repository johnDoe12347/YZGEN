using MS_WEB.Data;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS137
{
    public class FgImportContainer
    {
        public FgImportContainer(MstContainer mstContainer, MstBl mstBl, MstPortschedule mstPortSchedule, MstDamage mstDamage, YotWorkResult yotWorkResult,
            YotEir yotEir, MstPermission mstPermission, MsmCommon msmCommon, MsmShippingLine msmShippingLine, MsmVessel msmVessel)
        {
            BlId = mstBl.BlId;
            OperatorCd = mstBl.OperatorCd;
            OperatorNmJpn = mstBl.OperatorNmJpn;
            ShippingCd = mstBl.ShippingCd;
            ShippingNmJpn = mstBl.ShippingNmJpn;
            VesselCd = mstBl.VesselCd;
            VesselNmJpn = mstBl.VesselNmJpn;
            ConsigneeNm = mstBl.ConsigneeNm;
            BlNo = mstBl.BlNo;
            Movement = mstContainer.Movement;
            FreightformCd = mstBl.FreightformCd;
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerSize = mstContainer.ContainerSize;
            ContainerType = mstContainer.ContainerType;
            ContainerHeight = mstContainer.ContainerHeight;
            GrossWeight = mstContainer.GrossWeight;
            SetReeferTemp = mstContainer.SetReeferTemp;
            SetReeferUnit = mstContainer.SetReeferUnit;
            VentilatorOpeningDiv = mstContainer.VentilatorOpeningDiv;
            AmountOfVentilation = !string.IsNullOrEmpty(VentilatorOpeningDiv) ? msmCommon.Value2 : mstContainer.AmountOfVentilation;
            Remarks = mstBl.Remarks;
            ReceptionDt = mstPermission.ReceptionDt;
            VoyageNo = mstBl.VoyageNo;
            RoutesCd = mstPortSchedule.RoutesCd;
            ReturnPreplace = mstContainer.ReturnPreplace;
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
            ChartTakeoff = mstContainer.ChartTakeoff;
            RemarksAdd = mstBl.RemarksAdd;
            ContainerNo = mstContainer.ContainerNo;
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
            UserNm = yotEir.UserNm;
            TextColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.TextColor) ? DefaultColor.TextColor : msmShippingLine.TextColor;
            BackColorShip = string.IsNullOrWhiteSpace(msmShippingLine?.BackColor) ? DefaultColor.BackColor : msmShippingLine.BackColor;
            TextColor = string.IsNullOrWhiteSpace(msmVessel?.TextColor) ? DefaultColor.TextColor : msmVessel.TextColor;
            BackColor = string.IsNullOrWhiteSpace(msmVessel?.BackColor) ? DefaultColor.BackColor : msmVessel.BackColor;
            TextColorVoy = string.IsNullOrWhiteSpace(mstPortSchedule?.TextColorImp) ? DefaultColor.TextColor : mstPortSchedule.TextColorImp;
            BackColorVoy = string.IsNullOrWhiteSpace(mstPortSchedule?.BackColorImp) ? DefaultColor.BackColor : mstPortSchedule.BackColorImp;
        }

        public FgImportContainer() { }

        public int? BlId { get; set; }
        public string OperatorCd { get; set; }
        public string OperatorNmJpn { get; set; }
        public string ShippingCd { get; set; }
        public string ShippingNmJpn { get; set; }
        public string VesselCd { get; set; }
        public string VesselNmJpn { get; set; }
        public string ConsigneeNm { get; set; }
        public string BlNo { get; set; }
        public string Movement { get; set; }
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
        public int? AsDryFlg { get; set; }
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
        public int? ChartTakeoff { get; set; }
        public string RemarksAdd { get; set; }
        public string ContainerNo { get; set; }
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
        public string LastUpdatedByCd { get; set; }
    }
}
