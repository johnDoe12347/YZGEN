using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS001
{
    public class VesselListItems
    {
        public VesselListItems(MstPortschedule item)
        {
            VesselCd = item?.VesselCd;
            ImpVoyage = item?.ImpVoyageNo;
            Eta = item?.Eta.ToString("MM/dd HH:mm");
        }

        public string? VesselCd { get; set; }
        public string? ImpVoyage { get; set; }
        public string? Eta { get; set; }
    }
}
