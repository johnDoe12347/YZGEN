using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CstostBookingDetailHist
    {
        public long Seq { get; set; }
        public string BookingNo { get; set; } = null!;
        public string LdVoyageNo { get; set; } = null!;
        public string VesselId { get; set; } = null!;
        public string VesselownerId { get; set; } = null!;
        public string OrgnlContractorCd { get; set; } = null!;
        public string ContainerSize { get; set; } = null!;
        public string ContainerType { get; set; } = null!;
        public string? CargoTypeId { get; set; }
        public string ReturnToCy { get; set; } = null!;
        public int SizetypeCount { get; set; }
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
