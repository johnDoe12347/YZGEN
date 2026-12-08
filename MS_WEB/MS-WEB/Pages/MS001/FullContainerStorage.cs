using MS_WEB.Data;

namespace MS_WEB.Pages.MS001
{
    public class FullContainerStorage
    {
        public FullContainerStorage(MsmVessel vessel, MstPortschedule? portschedule, List<FullContainerInfo> fullContainerInfos)
        {
            VesselName = $"VESSEL :{vessel.VesselNmJpn}   VOY No: {portschedule?.ImpVoyageNo ?? ""}";
            FullContainerInfoList = fullContainerInfos;
            (TotalOverDaysOf20Ft, TotalOverDaysOf40Ft, TotalOverDays) = FindOverDaysBySize(fullContainerInfos);
        }

        private (int for20Ft, int for40Ft, string? label) FindOverDaysBySize(List<FullContainerInfo> fullContainerInfos)
        {
            int total20 = 0;
            int total40 = 0;

            foreach (var item in fullContainerInfos)
            {
                if (!int.TryParse(item.OverDays, out int overDays))
                    continue;

                string? size = item.SizeTypeHeight?.Split('/') is { Length: > 0 } parts ? parts[0] : "";

                if (size == "20")
                    total20 += overDays;
                else if (size == "40")
                    total40 += overDays;
            }

            string label = $"20FT: {total20}     40FT: {total40}";
            return (total20, total40, label);
        }

        public string? VesselName { get; set; }
        public string? TotalOverDays { get; set; }
        public int TotalOverDaysOf20Ft { get; set; }
        public int TotalOverDaysOf40Ft { get; set; }
        public List<FullContainerInfo> FullContainerInfoList { get; set; }
    }

    public class FullContainerInfo
    {
        public FullContainerInfo() { }

        public FullContainerInfo(MstContainer container, MstPermission permission, DateTime? freeTime, DateTime billingFrom, DateTime billingTo)
        {
            SetDirectedFreeTime(freeTime != null);
            var terminalEntryDate = container.TerminalEntryDate;
            var outDate = permission.GateOutDate;

            ContainerNo = container.ContainerNo;
            SizeTypeHeight = $"{container.ContainerSize}/{container.ContainerType}/{container.ContainerHeight}";
            TerminalEntryDate = terminalEntryDate?.ToString("yyyy/MM/dd");
            FreeTime = freeTime?.ToString("yyyy/MM/dd");
            OutDate = outDate?.ToString("yyyy/MM/dd");
            OverDays = FindOverDays(freeTime, outDate, billingFrom, billingTo);
        }

        private string? FindOverDays(DateTime? freetime, DateTime? outDate, DateTime billingFrom, DateTime billingTo)
        {
            if (freetime == null || billingTo <= freetime)
                return "";

            if (outDate != null && (outDate <= freetime || (outDate < billingFrom)))
                return "";

            var start = freetime < billingFrom ? billingFrom.AddDays(-1) : freetime;
            int maxDays = (billingTo - start).Value.Days;
            if (outDate == null || billingTo <= outDate)
                return maxDays.ToString();

            int outputDays = (outDate - start).Value.Days;
            if (outputDays > 0)
                return outputDays.ToString();
            else
                return "";
        }

        private bool _isDirectedFreeTime;
        public bool IsDirectedFreeTime() => _isDirectedFreeTime;
        public void SetDirectedFreeTime(bool isDirectedFreeTime) => _isDirectedFreeTime = isDirectedFreeTime;
        public string? ContainerNo { get; set; }
        public string? SizeTypeHeight { get; set; }
        public string? TerminalEntryDate { get; set; }
        public string? FreeTime { get; set; }
        public string? OutDate { get; set; }
        public string? OverDays { get; set; }
    }

    public class FullContainerStorageReportHeader
    {
        public string? HeaderName { get; set; } = "Full Container Storage (import)";
        public string? ShippingName { get; set; }
        public string? Type { get; set; }
        public string? OutputDate { get; set; }
    }
}
