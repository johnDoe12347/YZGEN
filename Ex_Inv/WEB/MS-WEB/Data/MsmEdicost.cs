using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_EDICOST")]
    public partial class MsmEdicost
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }
        [Column("COST_CODE")]
        [StringLength(8)]
        public string? CostCode { get; set; }
        [Column("PRICE")]
        public int? Price { get; set; }
        [Column("DESCRIPTION")]
        [StringLength(64)]
        public string? Description { get; set; }
        [Column("DOCUMENT_KIND")]
        public int? DocumentKind { get; set; }
        [Column("REPORT_KIND")]
        [StringLength(6)]
        public string? ReportKind { get; set; }
        [Column("CONTAINER_SIZE")]
        [StringLength(2)]
        public string? ContainerSize { get; set; }
        [Column("CONTAINER_TYPE")]
        [StringLength(4)]
        public string? ContainerType { get; set; }
        [Column("FREIGHTFORM_CD")]
        [StringLength(3)]
        public string? FreightformCd { get; set; }
        [Column("WD")]
        public bool? Wd { get; set; }
        [Column("IS_REEFER")]
        public bool? IsReefer { get; set; }
        [Column("INVENTORY_STATUS")]
        [StringLength(4)]
        public string? InventoryStatus { get; set; }
        [Column("DELIVERY")]
        [StringLength(5)]
        public string? Delivery { get; set; }
        [Column("ORIGINAL")]
        [StringLength(5)]
        public string? Original { get; set; }
        [Column("YARD")]
        [StringLength(5)]
        public string? Yard { get; set; }
        [Column("DESTINATION")]
        [StringLength(5)]
        public string? Destination { get; set; }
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
