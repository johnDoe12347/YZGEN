using MS_WEB.Data;

namespace MS_WEB.Pages.MS025
{
    public class PortscheduleListItem : MstPortschedule
    {
        private IEnumerable<MstContainer>? exportContainers;
        private IEnumerable<MstContainer>? importContainers;

        public string? TextColorVessel { get; set; }
        public string? BackColorVessel { get; set; }
        public string Status => WorkFinishDate?.ToString("MM/dd") ?? string.Empty;
        public string Status_Csv => WorkFinishDate != null ? "完了" : string.Empty;
        public string EtaStr => Eta?.ToString("MM/dd HH:mm") ?? string.Empty;
        public string EtaStr_Csv => Eta?.ToString("yyyy/MM/dd HH:mm") ?? string.Empty;
        public string EtdStr => Etd?.ToString("MM/dd HH:mm") ?? string.Empty;
        public string EtdStr_Csv => Etd?.ToString("yyyy/MM/dd HH:mm") ?? string.Empty;
        public string CyOpenDateStr => CyOpenDate?.ToString("MM/dd HH:mm") ?? string.Empty;
        public string ReeferCyOpenDateStr => ReeferCyOpenDate?.ToString("MM/dd HH:mm") ?? string.Empty;
        public string HazardCyOpenDateStr => HazardCyOpenDate?.ToString("MM/dd HH:mm") ?? string.Empty;
        public int Imp40e { get; private set; }
        public int Imp40f { get; private set; }
        public int Imp20e { get; private set; }
        public int Imp20f { get; private set; }
        public int Exp40e { get; private set; }
        public int Exp40f { get; private set; }
        public int Exp20e { get; private set; }
        public int Exp20f { get; private set; }
        public int Total { get; private set; } = 0;
        public bool? IsOffDock { get; set; }
        public string? VesselName { get; set; }
        public string? OperatorNmJpn { get; set; }
        public bool IsFinished => WorkFinishDate != null;

        public IEnumerable<MstContainer>? ExportContainers
        {
            get => exportContainers;
            set
            {
                exportContainers = value;
                Exp40e = 0;
                Exp40f = 0;
                Exp20e = 0;
                Exp20f = 0;

                if (value == null) return;

                foreach (var item in value)
                {
                    Total++;

                    if (item.ContainerSize == "40")
                    {
                        if (item.FreightformCd == "E")
                            Exp40e++;
                        else//item.GrossWeight!=null
                            Exp40f++;
                    }
                    else//item.ContainerSize=="20"
                    {
                        if (item.FreightformCd == "E")
                            Exp20e++;
                        else//item.GrossWeight!=null
                            Exp20f++;
                    }
                }
            }
        }

        public IEnumerable<MstContainer>? ImportContainers
        {
            get => importContainers;
            set
            {
                importContainers = value;
                Imp40e = 0;
                Imp40f = 0;
                Imp20e = 0;
                Imp20f = 0;

                if (value == null) return;

                foreach (var item in value)
                {
                    Total++;

                    if (item.ContainerSize == "40")
                    {
                        if (item.FreightformCd == "E")
                            Imp40e++;
                        else//item.GrossWeight!=null
                            Imp40f++;
                    }
                    else//item.ContainerSize=="20"
                    {
                        if (item.FreightformCd == "E")
                            Imp20e++;
                        else//item.GrossWeight!=null
                            Imp20f++;
                    }
                }
            }
        }
    }
}
