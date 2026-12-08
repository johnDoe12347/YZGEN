using MS_WEB.Data;

namespace MS_WEB.Pages.N4050
{
    public class CybContainerBL
    {
        public CybContainerBL() { }

        public CybContainerBL(MstBl mstBl, MstPermission permission, MstPortschedule portschedule)
        {
            BLN = mstBl.BlNo;
            IcoltPermissionNo = permission.IcoltPermissionNo;
            CallSign = portschedule.CallSign;
            VesselNmEng = mstBl.VesselNmEng;
            Pod = mstBl.Pod;
            Pol = mstBl.Pol;
            TempAsFlag = mstBl.SetTemperature;
            ConsigneeNm = mstBl.ConsigneeNm;
            ConsigneeAddr = mstBl.ConsigneeAddr;
            CommodityNmEng = mstBl.CommodityNmEng;
            HsCd = mstBl.HsCd;
            MarkNo = mstBl.MarkNo;
            GrossWeight = mstBl.GrossWeight;
            GrossWeightUnit = mstBl.GrossWeightUnit;
            Measurement = mstBl.Measurement;
            MeasurementUnit = mstBl.MeasurementUnit;
            DangerImdg1 = mstBl.DangerImdg1;
            Quantity = mstBl?.Quantity != null ? mstBl?.Quantity : 1;
            PackageCd = mstBl.PackageCd != null ? mstBl?.PackageCd : "NE△";
            Eta = portschedule.Eta;
        }

        public string BLN { get; set; }
        public string CallSign { get; set; }
        public string VesselNmEng { get; set; }
        public string Pod { get; set; }
        public string Pol { get; set; }
        public string TempAsFlag { get; set; }
        public string ConsigneeNm { get; set; }
        public string ConsigneeAddr { get; set; }
        public string CommodityNmEng { get; set; }
        public string HsCd { get; set; }
        public string MarkNo { get; set; }
        public decimal? GrossWeight { get; set; }
        public string GrossWeightUnit { get; set; }
        public decimal? Measurement { get; set; }
        public string MeasurementUnit { get; set; }
        public string DangerImdg1 { get; set; }
        public int? Quantity { get; set; }
        public string PackageCd { get; set; }
        public string IcoltPermissionNo { get; set; }
        public DateTime? Eta { get; set; }
    }
}
