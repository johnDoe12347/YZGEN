using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("YOT_YARD")]
    public partial class YotYard
    {
        [Key]
        [Column("YARD_ID")]
        public int YardId { get; set; }
        [Column("YARD_BLOCK_ID")]
        [StringLength(5)]
        public string? YardBlockId { get; set; }
        [Column("YARD_LANE_ID")]
        [StringLength(3)]
        public string? YardLaneId { get; set; }
        [Column("YARD_BAY_ID")]
        [StringLength(2)]
        public string? YardBayId { get; set; }
        [Column("YARD_ROW_ID")]
        [StringLength(2)]
        public string? YardRowId { get; set; }
        [Column("YARD_TIER_ID")]
        [StringLength(2)]
        public string? YardTierId { get; set; }
        [Column("AREA_DIV")]
        [StringLength(5)]
        public string? AreaDiv { get; set; }
        [Column("STACK_STATUS")]
        [StringLength(2)]
        public string? StackStatus { get; set; }
        [Column("CONTAINER_INFO_ID")]
        public int? ContainerInfoId { get; set; }
        [Column("CONTAINER_NO")]
        [StringLength(14)]
        public string? ContainerNo { get; set; }
        [Column("CONTAINER_SIZE")]
        [StringLength(2)]
        public string? ContainerSize { get; set; }
        [Column("CONTAINER_TYPE")]
        [StringLength(4)]
        public string? ContainerType { get; set; }
        [Column("FREIGHTFORM_CD")]
        [StringLength(3)]
        public string? FreightformCd { get; set; }
        [Column("DELETE_FLG")]
        public int? DeleteFlg { get; set; }
        [Column("LAST_UPDATED_BY_CD")]
        [StringLength(256)]
        public string? LastUpdatedByCd { get; set; }
        [Column("CREATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? CreateDt { get; set; }
        [Column("UPDATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? UpdateDt { get; set; }
        [Column("TERMINAL_CD")]
        [StringLength(5)]
        public string? TerminalCd { get; set; }
    }
}
