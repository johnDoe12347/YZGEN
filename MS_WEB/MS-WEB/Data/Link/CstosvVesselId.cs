using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Link
{
    public partial class CstosvVesselId
    {
        public string VesselId { get; set; } = null!;
        public string VesselNm { get; set; } = null!;
        public string CallSign { get; set; } = null!;
        public DateTime? UpdateDt { get; set; }
    }
}
