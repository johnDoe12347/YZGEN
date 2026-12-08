using MS_WEB.Data;

namespace MS_WEB.Pages.MS176
{
    public class ReportOutputForBookedVolume
    {
        public ReportOutputForBookedVolume(MstPortschedule mstPortschedule, int dry_20_86, int hg_20_86, int fr_20_86, int ot_20_86, int rf_20_86, int tk_20_86, int soc_20_86, int dry_40_86, int fr_40_86, int hq_40_96, int ot_40_86, int rf_40_86, int rh_40_96, int ot_40_96, int soc_40_96)
        {
            VesselCd = mstPortschedule.VesselCd + " " + mstPortschedule.ExpVoyageNo;
            ETA = mstPortschedule.Eta.Value.ToString("MM/dd");
            Dry_20_86 = dry_20_86;
            HG_20_86 = hg_20_86;
            FR_20_86 = fr_20_86;
            OT_20_86 = ot_20_86;
            RF_20_86 = rf_20_86;
            TK_20_86 = tk_20_86;
            SOC_20_86 = soc_20_86;
            Dry_40_86 = dry_40_86;
            FR_40_86 = fr_40_86;
            HQ_40_96 = hq_40_96;
            OT_40_86 = ot_40_86;
            RF_40_86 = rf_40_86;
            RH_40_96 = rh_40_96;
            OT_40_96 = ot_40_96;
            SOC_40_96 = soc_40_96;
        }

        public string VesselCd { get; set; }
        public string ETA { get; set; }
        public int Dry_20_86 { get; set; } = 0;
        public int HG_20_86 { get; set; } = 0;
        public int FR_20_86 { get; set; } = 0;
        public int OT_20_86 { get; set; } = 0;
        public int RF_20_86 { get; set; } = 0;
        public int TK_20_86 { get; set; } = 0;
        public int SOC_20_86 { get; set; } = 0;
        public int Dry_40_86 { get; set; } = 0;
        public int FR_40_86 { get; set; } = 0;
        public int HQ_40_96 { get; set; } = 0;
        public int OT_40_86 { get; set; } = 0;
        public int RF_40_86 { get; set; } = 0;
        public int RH_40_96 { get; set; } = 0;
        public int OT_40_96 { get; set; } = 0;
        public int SOC_40_96 { get; set; } = 0;
    }
}
