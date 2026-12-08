using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CstostGateoutAccFHist
    {
        public long Seq { get; set; }
        public string BerthId { get; set; } = null!;
        public string? GateLaneNo { get; set; }
        public string ContainerNo { get; set; } = null!;
        public string OrgnlContractorCd { get; set; } = null!;
        public string VesselownerId { get; set; } = null!;
        public string VesselId { get; set; } = null!;
        public string VoyNo { get; set; } = null!;
        public string Line { get; set; } = null!;
        public string ReserveNo { get; set; } = null!;
        public string BookingNo { get; set; } = null!;
        public string BlNo { get; set; } = null!;
        public string PositioningNo { get; set; } = null!;
        public string? PlaceOfReceipt { get; set; }
        public string? Pol { get; set; }
        public string Pod { get; set; } = null!;
        public string? PortOfFinalDestination { get; set; }
        public string? FreightStatusId { get; set; }
        public string? GrossWeight { get; set; }
        public string? SetReeferTemp { get; set; }
        public string? PlacardNo { get; set; }
        public string OperationkindCd { get; set; } = null!;
        public string ImportExportId { get; set; } = null!;
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
