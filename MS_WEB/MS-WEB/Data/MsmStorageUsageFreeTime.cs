using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmStorageUsageFreeTime
    {
        public int Id { get; set; }
        public string OperatorCode { get; set; } = null!;
        public string ShippingCode { get; set; } = null!;
        public string ContainerType { get; set; } = null!;
        public int Days { get; set; }
        public bool CountsSunday { get; set; }
        public bool CountsSaturday { get; set; }
        public bool CountsHoliday { get; set; }
        public bool IsDeleted { get; set; }
        public string CreateUser { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public string? UpdateUser { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
