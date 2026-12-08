using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class ToscstVanChgHist
    {
        public long Seq { get; set; }
        public string StatusCd { get; set; } = null!;
        public string ReturnId { get; set; } = null!;
        public string? RankCd { get; set; }
        public string? Location { get; set; }
        public string OrgnlContractorCd { get; set; } = null!;
        public string VesselownerId { get; set; } = null!;
        public string ContainerSize { get; set; } = null!;
        public string ContainerType { get; set; } = null!;
        public string ContainerHeight { get; set; } = null!;
        public string? ContainerNo { get; set; }
        public string? PlacardNo { get; set; }
        public string? ReturnedLocation { get; set; }
        public string NewPickupId { get; set; } = null!;
        public string? PickupType { get; set; }
        public string? RankCdNew { get; set; }
        public string? ContainerNoNew { get; set; }
        public string? PlacardNoNew { get; set; }
        public string? LocationNew { get; set; }
        public int RecordStatus { get; set; }
        public int ErrorCnt { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
