using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_CONTAINERS")]
    public partial class MsmContainer
    {
        [Key]
        [Column("CONTAINER_NO")]
        [StringLength(14)]
        public string ContainerNo { get; set; } = null!;
        [Column("CONTAINER_SIZE_CD")]
        [StringLength(5)]
        public string? ContainerSizeCd { get; set; }
        [Column("CONTAINER_TYPE_CD")]
        [StringLength(5)]
        public string? ContainerTypeCd { get; set; }
        [Column("CONTAINER_HEIGHT_CD")]
        [StringLength(5)]
        public string? ContainerHeightCd { get; set; }
        [Column("TARE_WEIGHT")]
        [Precision(9, 3)]
        public decimal? TareWeight { get; set; }
        [Column("MAX_GROSS_WEIGHT")]
        [Precision(9, 3)]
        public decimal? MaxGrossWeight { get; set; }
        [Column("CONTAINER_OWNERSHIP_CD")]
        [StringLength(1)]
        public string? ContainerOwnershipCd { get; set; }
        [Column("CONTAINER_APPLICABLE_TREATY_CD")]
        [StringLength(1)]
        public string? ContainerApplicableTreatyCd { get; set; }
        [Column("VANNING_FORM")]
        [StringLength(2)]
        public string? VanningForm { get; set; }
        [Column("CONTAINER_PRODUCTION_DATE", TypeName = "timestamp without time zone")]
        public DateTime? ContainerProductionDate { get; set; }
        [Column("SHIPPING_CD")]
        [StringLength(5)]
        public string? ShippingCd { get; set; }
        [Column("MARUKAN_FLG")]
        public int? MarukanFlg { get; set; }
        [Column("DELETE_FLG")]
        public int? DeleteFlg { get; set; }
        [Column("LAST_UPDATED_BY_CD")]
        [StringLength(256)]
        public string? LastUpdatedByCd { get; set; }
        [Column("CREATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? CreateDt { get; set; }
        [Column("UPDATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? UpdateDt { get; set; }
    }
}
