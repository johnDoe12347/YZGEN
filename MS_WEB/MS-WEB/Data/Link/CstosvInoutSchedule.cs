using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Link
{
    public partial class CstosvInoutSchedule
    {
        public string? InoutClassNm { get; set; }
        public DateTime? InoutScheduleDt { get; set; }
        public string? OrgnlContractorCd { get; set; }
        public string? VesselownerId { get; set; }
        public string? ContainerSize { get; set; }
        public string? ContainerType { get; set; }
        public string? RankCd { get; set; }
        public int? InoutCount { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
