using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmContainer
    {
        public string ContainerNo { get; set; } = null!;
        public string? ContainerSizeCd { get; set; }
        public string? ContainerTypeCd { get; set; }
        public string? ContainerHeightCd { get; set; }
        public decimal? TareWeight { get; set; }
        public decimal? MaxGrossWeight { get; set; }
        public string? ContainerOwnershipCd { get; set; }
        public string? ContainerApplicableTreatyCd { get; set; }
        public string? VanningForm { get; set; }
        public DateTime? ContainerProductionDate { get; set; }
        public string? ShippingCd { get; set; }
        public int? MarukanFlg { get; set; }
        public bool? TankFrameFlg { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public int? ContainerDamageId { get; set; }
        public bool? IsSoc { get; set; }
    }
}
