namespace MS_WEB.Pages.MS176
{
    public class ReportOutputForIAL
    {
        public ReportOutputForIAL(int dry20, int dry40, int dry96, int reefer20, int reefer96, int openTop20, int openTop40, int flatRack20, int flatRack40)
        {
            Dry20 = dry20;
            Dry40 = dry40;
            Dry96 = dry96;
            Reefer20 = reefer20;
            Reefer96 = reefer96;
            OpenTop20 = openTop20;
            OpenTop40 = openTop40;
            FlatRack20 = flatRack20;
            FlatRack40 = flatRack40;
        }

        public int Dry20 { get; set; } = 0;
        public int Dry40 { get; set; } = 0;
        public int Dry96 { get; set; } = 0;
        public int Reefer20 { get; set; } = 0;
        public int Reefer96 { get; set; } = 0;
        public int OpenTop20 { get; set; } = 0;
        public int OpenTop40 { get; set; } = 0;
        public int FlatRack20 { get; set; } = 0;
        public int FlatRack40 { get; set; } = 0;
    }
}
