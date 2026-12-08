using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmEdicost
    {
        public int Id { get; set; }
        public string? CostCode { get; set; }
        public int? Price { get; set; }
        public string? Description { get; set; }
        public int? DocumentKind { get; set; }
        public string? ReportKind { get; set; }
        public string? ContainerSize { get; set; }
        public string? ContainerType { get; set; }
        public string? FreightformCd { get; set; }
        public bool? Wd { get; set; }
        public bool? IsReefer { get; set; }
        public string? InventoryStatus { get; set; }
        public string? Delivery { get; set; }
        public string? Original { get; set; }
        public string? Yard { get; set; }
        public string? Destination { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
