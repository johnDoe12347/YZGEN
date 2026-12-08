using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Link
{
    public partial class CstosvVesselowner
    {
        public string VesselownerId { get; set; } = null!;
        public string VesselownerNm { get; set; } = null!;
        public string ScacCd { get; set; } = null!;
        public string OrgnlContractorCd { get; set; } = null!;
        public DateTime? UpdateDt { get; set; }
    }
}
