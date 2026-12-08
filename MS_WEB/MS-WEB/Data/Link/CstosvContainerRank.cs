using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Link
{
    public partial class CstosvContainerRank
    {
        public string RankCd { get; set; } = null!;
        public string RankNm { get; set; } = null!;
        public string VesselownerId { get; set; } = null!;
        public string OrgnlContractorCd { get; set; } = null!;
        public DateTime? UpdateDt { get; set; }
    }
}
