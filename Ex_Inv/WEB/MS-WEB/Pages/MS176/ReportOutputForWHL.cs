namespace MS_WEB.Pages.MS176
{
    public class ReportOutputForWHL
    {
        public ReportOutputForWHL(int dry_20, int dry_40, int hq_40, int reefer_20, int reefer_40, int openTop_20, int openTop_40, int flatRack_20, int flatRack_40)
        {
            Dry_20 = dry_20;
            Dry_40 = dry_40;
            HQ_40 = hq_40;
            Reefer_20 = reefer_20;
            Reefer_40 = reefer_40;
            OpenTop_20 = openTop_20;
            OpenTop_40 = openTop_40;
            FlatRack_20 = flatRack_20;
            FlatRack_40 = flatRack_40;
        }

        public int Dry_20 { get; set; } = 0;
        public int Dry_40 { get; set; } = 0;
        public int HQ_40 { get; set; } = 0;
        public int Reefer_20 { get; set; } = 0;
        public int Reefer_40 { get; set; } = 0;
        public int OpenTop_20 { get; set; } = 0;
        public int OpenTop_40 { get; set; } = 0;
        public int FlatRack_20 { get; set; } = 0;
        public int FlatRack_40 { get; set; } = 0;
    }

    public class YearlyExportData
    {
        public YearlyExportData() { }

        public YearlyExportData(int daily_Empty_Release_Dry_20, int daily_Empty_Release_Dry_40, int daily_Empty_Release_HQ_40, int daily_Empty_Return_Dry_20, int daily_Empty_Return_Dry_40, int daily_Empty_Return_HQ_40)
        {
            Daily_Empty_Release_Dry_20 = daily_Empty_Release_Dry_20;
            Daily_Empty_Release_Dry_40 = daily_Empty_Release_Dry_40;
            Daily_Empty_Release_HQ_40 = daily_Empty_Release_HQ_40;
            Daily_Empty_Return_Dry_20 = daily_Empty_Return_Dry_20;
            Daily_Empty_Return_Dry_40 = daily_Empty_Return_Dry_40;
            Daily_Empty_Return_HQ_40 = daily_Empty_Return_HQ_40;
        }

        public int Daily_Empty_Release_Dry_20 { get; set; } = 0;
        public int Daily_Empty_Release_Dry_40 { get; set; } = 0;
        public int Daily_Empty_Release_HQ_40 { get; set; } = 0;
        public int Daily_Empty_Return_Dry_20 { get; set; } = 0;
        public int Daily_Empty_Return_Dry_40 { get; set; } = 0;
        public int Daily_Empty_Return_HQ_40 { get; set; } = 0;
    }

    public class CurrentYearOfDate
    {
        public string date { get; set; }
    }
}
