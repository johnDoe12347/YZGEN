using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CstostBookingHist
    {
        public long Seq { get; set; }
        public string BookingNo { get; set; } = null!;
        public string LdVoyageNo { get; set; } = null!;
        public string VesselId { get; set; } = null!;
        public string VesselOwnerId { get; set; } = null!;
        public DateTime CycutDt { get; set; }
        public string OrgnlContractorCd { get; set; } = null!;
        public string FreightStatusId { get; set; } = null!;
        public string? ShipperNm { get; set; }
        public string? ForwardingAgentId { get; set; }
        public string Pot { get; set; } = null!;
        public string Pod { get; set; } = null!;
        public string? PodNm { get; set; }
        public DateTime? ClosingCfsDt { get; set; }
        public string? BookingRemarks1 { get; set; }
        public string? BookingRemarks2 { get; set; }
        public string? AdministratorId { get; set; }
        public string? AdministratorNm { get; set; }
        public string? UpdateBookingNo { get; set; }
        public string? UpdateLdVoyageNo { get; set; }
        public string? UpdateVesselId { get; set; }
        public string? UpdateVesselownerId { get; set; }
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
