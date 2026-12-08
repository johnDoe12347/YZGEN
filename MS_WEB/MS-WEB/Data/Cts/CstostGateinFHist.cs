using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CstostGateinFHist
    {
        public long Seq { get; set; }
        public string? BerthId { get; set; }
        public string? GateLaneNo { get; set; }
        public string ContainerNo { get; set; } = null!;
        public string OrgnlContractorCd { get; set; } = null!;
        public string VesselownerId { get; set; } = null!;
        public string VesselId { get; set; } = null!;
        public string VoyNo { get; set; } = null!;
        public string Line { get; set; } = null!;
        public string BookingNo { get; set; } = null!;
        public string? PlaceOfReceipt { get; set; }
        public string? Pol { get; set; }
        public string Pod { get; set; } = null!;
        public string? PortOfFinalDestination { get; set; }
        public string? Pot { get; set; }
        public string? ContainerSize { get; set; }
        public string? ContainerType { get; set; }
        public string? ContainerHeight { get; set; }
        public string CargoTypeId { get; set; } = null!;
        public int? AsDry { get; set; }
        public string FreightStatusId { get; set; } = null!;
        public string GrossWeight { get; set; } = null!;
        public string? SetReeferTemp { get; set; }
        public int? Oh { get; set; }
        public int? Owl { get; set; }
        public int? Owr { get; set; }
        public int? Olf { get; set; }
        public int? Ola { get; set; }
        public string OperationkindCd { get; set; } = null!;
        public string ImportExportId { get; set; } = null!;
        public string AllocationFlag { get; set; } = null!;
        public string Location { get; set; } = null!;
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
