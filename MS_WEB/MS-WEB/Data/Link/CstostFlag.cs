using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Link
{
    public partial class CstostFlag
    {
        public long DbSeq { get; set; }
        public string TableName { get; set; } = null!;
        public int Flag { get; set; }
        public long Seq { get; set; }
        public DateTime UpdateDt { get; set; }
    }
}
