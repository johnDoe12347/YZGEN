using MS_WEB.Data;
using MS_WEB.Data.Cts;

namespace MS_WEB.Pages.N4051
{
    public class N4051DataGridView
    {
        public N4051DataGridView() { }

        public N4051DataGridView(MstPortschedule mstPortschedule, MstBl mstBl, MstPermission mstPermission, MsmVessel msmVessel, CtstWorkResult ctstWorkResult)
        {
            BlNo = mstBl?.BlNo;
            IcoltPermissionNo = mstPermission?.IcoltPermissionNo;
            Dtm = ctstWorkResult?.VehicleWorkEndToDt;
            Tim = ctstWorkResult?.VehicleWorkEndToDt;
            CallSign = string.IsNullOrEmpty(mstPortschedule?.CallSign) ? "9999" : mstPortschedule?.CallSign;
            VesselNmEng = msmVessel?.VesselNmEng?.Length > 35 ? msmVessel.VesselNmEng.Substring(0, 35) : msmVessel?.VesselNmEng;
            TempDsFlg = "28";
            Pod = mstBl?.Pod;
            Eta = mstPortschedule?.Eta;
            Pol = mstBl?.Pol;
            ConsigneeNm = mstBl?.ConsigneeNm;
            ConsigneeAddr = mstBl?.ConsigneeAddr?.Length > 105 ? mstBl.ConsigneeAddr.Substring(0, 105) : mstBl?.ConsigneeAddr;
            CommodityNmEng = mstBl?.CommodityNmEng?.Length > 70 ? mstBl?.CommodityNmEng.Substring(0, 70) : mstBl?.CommodityNmEng;
            HsCd = mstBl?.HsCd?.Length > 4 ? mstBl?.HsCd.Substring(0, 4) : mstBl?.HsCd;
            MarkNo = mstBl?.MarkNo;
            Quantity = mstBl?.Quantity;
            PackageCd = mstBl?.PackageCd;
            GrossWeight = mstBl?.GrossWeight;
            GrossWeightUnit = mstBl?.GrossWeightUnit;
            Measurement = mstBl?.Measurement;
            MeasurementUnit = mstBl?.MeasurementUnit;
            DangerImdg1 = mstBl?.DangerImdg1;
        }

        public string? BlNo { get; set; }
        public string? IcoltPermissionNo { get; set; }
        public DateTime? Dtm { get; set; }
        public DateTime? Tim { get; set; }
        public string? CallSign { get; set; }
        public string? VesselNmEng { get; set; }
        public string? TempDsFlg { get; set; }
        public string? Pod { get; set; }
        public DateTime? Eta { get; set; }
        public string? Pol { get; set; }
        public string? Cns { get; set; }
        public string? ConsigneeNm { get; set; }
        public string? ConsigneeAddr { get; set; }
        public string? Cn1 { get; set; }
        public string? Cn2 { get; set; }
        public string? Cn3 { get; set; }
        public string? Cn4 { get; set; }
        public string? Cnp { get; set; }
        public string? Cnc { get; set; }
        public string? Ctl { get; set; }
        public string? CommodityNmEng { get; set; }
        public string? HsCd { get; set; }
        public string? MarkNo { get; set; }
        public int? Quantity { get; set; }
        public string? PackageCd { get; set; }
        public decimal? GrossWeight { get; set; }
        public string? GrossWeightUnit { get; set; }
        public decimal? Measurement { get; set; }
        public string? MeasurementUnit { get; set; }
        public string? Org { get; set; }
        public string? DangerImdg1 { get; set; }
        public string? OperatorCd { get; set; }
        public int? CnrCount { get; set; }
        public List<ContainerInformation> ContainerInformationList { get; set; } = new();

        public MstNaccsCyd ConvertToMstNaccsCyd(int containerCount)
        {
            return new MstNaccsCyd
            {
                ReqGroupId = 1,
                OperatorCd = this.OperatorCd,
                NaccsCd = "CYD",
                Bln = this.BlNo,
                Olt = this.IcoltPermissionNo,
                Dtm = this.Dtm?.ToString("yyyyMMdd"),
                Tim = this.Tim?.ToString("HHmm"),
                Sen = this.CallSign,
                Snm = this.VesselNmEng,
                Krr = this.TempDsFlg,
                Dpr = this.Pod,
                Idt = this.Eta?.ToString("yyyyMMdd"),
                Lpr = this.Pol,
                Cns = this.Cns,
                Cnn = this.ConsigneeNm,
                Cna = this.ConsigneeAddr,
                Cn1 = this.Cn1,
                Cn2 = this.Cn2,
                Cn3 = this.Cn3,
                Cn4 = this.Cn4,
                Cnp = this.Cnp,
                Cnc = this.Cnc,
                Ctl = this.Ctl,
                Cmd = this.CommodityNmEng,
                Hsn = this.HsCd,
                Mrk = this.MarkNo,
                Aps = this.Quantity.ToString(),
                Put = this.PackageCd,
                Gwt = this.GrossWeight.ToString(),
                Wut = this.GrossWeightUnit,
                Vol = this.Measurement.ToString(),
                Vut = this.MeasurementUnit,
                Org = this.Org,
                Spc = this.DangerImdg1,
                CnrCount = containerCount,
                LastUpdatedByCd = "CYD_UI",
                NaccsSendDt = DateTime.Now,
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };

        }
    }
}
