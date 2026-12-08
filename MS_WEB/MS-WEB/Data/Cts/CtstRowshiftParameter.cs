using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    public partial class CtstRowshiftParameter
    {
        public string ContainerType { get; set; } = null!;
        public string FreightStatusId { get; set; } = null!;
        public DateTime? UpdateDt { get; set; }
    }
}
