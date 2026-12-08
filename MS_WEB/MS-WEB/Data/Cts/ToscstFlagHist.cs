using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class ToscstFlagHist
    {
        public long DbSeq { get; set; }
        public string TableName { get; set; } = null!;
        public int Flag { get; set; }
        public int Seq { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
