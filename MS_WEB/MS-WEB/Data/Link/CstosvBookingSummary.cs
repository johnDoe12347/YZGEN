using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Link
{
    public partial class CstosvBookingSummary
    {
        public string VesselId { get; set; } = null!;
        public string LdVoyageNo { get; set; } = null!;
        public string BookingNo { get; set; } = null!;
        public string Pod { get; set; } = null!;
        public string OndockFlg { get; set; } = null!;
        public string VoyageNo { get; set; } = null!;
        public string ContainerSize { get; set; } = null!;
        public string? ContainerType { get; set; }
        public string CargoTypeId { get; set; } = null!;
        public int SizetypeCount { get; set; }
        public string FreightStatusId { get; set; } = null!;
        public DateTime? UpdateDt { get; set; }
    }
}
