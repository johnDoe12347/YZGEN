using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 本船プランステータス
    /// </summary>
    public partial class CtscVesselWorkSt
    {
        public string VesselPlanSts { get; set; } = null!;
        public string? VesselPlanStsNm { get; set; }
        public string? Comments { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
