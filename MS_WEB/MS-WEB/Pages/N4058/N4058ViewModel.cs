using MS_WEB.Data;
using MS_WEB.Data.Cts;

namespace MS_WEB.Pages.N4058
{
    public class N4058ViewModel
    {
        public N4058ViewModel() { }

        public N4058ViewModel(MstPortschedule mstPortschedule, MstBl mstBl, CtstWorkResult ctstWorkResult, MstPermission mstPermission, MsmVessel msmVessel)
        {
            BlNo = mstBl.BlNo;
            IcoltPermissionNo = mstPermission?.IcoltPermissionNo;
            Dtm = ctstWorkResult?.VehicleWorkEndToDt;
            Tim = ctstWorkResult?.VehicleWorkEndToDt;
            CallSign = mstPortschedule.CallSign;
            VesselNmEng = msmVessel.VesselNmEng?.Length > 35 ? msmVessel.VesselNmEng?.Substring(0, 35) : msmVessel.VesselNmEng;
            Eta = mstPortschedule.Eta;
            Pol = mstBl.Pol;
            FinalDestinationCd = mstBl.FinalDestinationCd;
            FinalDestinationNm = mstBl.FinalDestinationNm;
            ShipperNm = mstBl.ShipperNm;
            ShipperAddr = mstBl.ShipperAddr?.Length > 175 ? mstBl.ShipperAddr?.Substring(0, 175) : mstBl.ShipperAddr;
            ConsigneeNm = mstBl.ConsigneeNm;
            ConsigneeAddr = mstBl.ConsigneeAddr?.Length > 105 ? mstBl.ConsigneeAddr?.Substring(0, 105) : mstBl.ConsigneeAddr;
            CommodityNmEng = mstBl.CommodityNmEng?.Length > 70 ? mstBl.CommodityNmEng?.Substring(0, 70) : mstBl.CommodityNmEng;
            HsCd = mstBl.HsCd?.Length > 4 ? mstBl.HsCd?.Substring(0, 4) : mstBl.HsCd;
            MarkNo = mstBl.MarkNo;
            Quantity = mstBl.Quantity.HasValue ? mstBl.Quantity : 1;
            PackageCd = mstBl.PackageCd;
            GrossWeight = mstBl.GrossWeight;
            GrossWeightUnit = mstBl.GrossWeightUnit;
            CargoWeight = mstBl.CargoWeight;
            CargoWeightUnit = mstBl.CargoWeightUnit;
            Measurement = mstBl.Measurement;
            MeasurementUnit = mstBl.MeasurementUnit;
            TempDsFlg = string.IsNullOrEmpty(mstBl?.TempDsFlg) ? "28" : mstBl.TempDsFlg;
            Article = mstBl.Article;
        }

        public string BlNo { get; set; }
        public string Rsn { get; set; }
        public string? IcoltPermissionNo { get; set; }
        public DateTime? Dtm { get; set; }
        public DateTime? Tim { get; set; }
        public string? CallSign { get; set; }
        public string? VesselNmEng { get; set; }
        public string? Dpr { get; set; }
        public DateTime? Eta { get; set; }
        public string? Pol { get; set; }
        public string? FinalDestinationCd { get; set; }
        public string? FinalDestinationNm { get; set; }
        public string? Shs { get; set; }
        public string? ShipperNm { get; set; }
        public string? ShipperAddr { get; set; }
        public string? Sh1 { get; set; }
        public string? Sh2 { get; set; }
        public string? Sh3 { get; set; }
        public string? Sh4 { get; set; }
        public string? Shp { get; set; }
        public string? Shc { get; set; }
        public string? Sht { get; set; }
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
        public string PackageCd { get; set; }
        public decimal? GrossWeight { get; set; }
        public string GrossWeightUnit { get; set; }
        public decimal? CargoWeight { get; set; }
        public string? CargoWeightUnit { get; set; }
        public decimal? Measurement { get; set; }
        public string? MeasurementUnit { get; set; }
        public string? Org { get; set; }
        public string? TempDsFlg { get; set; }
        public string? Krs { get; set; }
        public string? Krd { get; set; }
        public string? Article { get; set; }
        public string? OperatorCd { get; set; }
        public int? CnrCount { get; set; }
        public List<ContainerInformation> ContainerInformationList { get; set; } = new();

        public MstNaccsSai ConvertToMstNaccsSAI()
        {
            return new MstNaccsSai
            {
                ReqGroupId = 1,
                OperatorCd = this.OperatorCd,
                NaccsCd = "SAI",
                Bln = this.BlNo,
                Rsn = this.Rsn,
                Olt = this.IcoltPermissionNo,
                Dtm = this.Dtm?.ToString("yyyyMMdd"),
                Tim = this.Tim?.ToString("HHmm"),
                Sen = this.CallSign,
                Snm = this.VesselNmEng,
                Dpr = this.Dpr,
                Idt = this.Eta?.ToString("yyyyMMdd"),
                Lpr = this.Pol,
                Dst = this.FinalDestinationCd,
                Dsn = this.FinalDestinationNm,
                Shs = this.Shs,
                Shn = this.ShipperNm,
                Sha = this.ShipperAddr,
                Sh1 = this.Sh1,
                Sh2 = this.Sh2,
                Sh3 = this.Sh3,
                Sh4 = this.Sh4,
                Shp = this.Shp,
                Shc = this.Shc,
                Sht = this.Sht,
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
                Aps = this.Quantity?.ToString(),
                Put = this.PackageCd,
                Gwt = this.GrossWeight.ToString(),
                Wut = this.GrossWeightUnit.ToString(),
                Nwt = this.CargoWeight.ToString(),
                Nwu = this.CargoWeightUnit,
                Vol = this.Measurement.ToString(),
                Vut = this.MeasurementUnit,
                Org = this.Org,
                Krr = this.TempDsFlg,
                Krs = this.Krs,
                Krd = this.Krd,
                Nte = this.Article,
                CnrCount = this.CnrCount,
                NaccsSendDt = DateTime.Now,
                LastUpdatedByCd = "SAI_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };
        }
    }
}
