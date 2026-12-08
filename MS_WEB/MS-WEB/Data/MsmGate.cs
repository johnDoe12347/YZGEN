using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmGate
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public bool? IsDeleted { get; set; }
        public DateTime CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
