using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_PORTS")]
    public partial class MsmPort
    {
        [Key]
        [Column("PORT_CD")]
        [StringLength(5)]
        public string PortCd { get; set; } = null!;
        [Column("PORT_NM")]
        [StringLength(15)]
        public string? PortNm { get; set; }
        [Column("UN_LOCODE")]
        [StringLength(5)]
        public string? UnLocode { get; set; }
        [Column("BACK_COLOR")]
        [StringLength(7)]
        public string? BackColor { get; set; }
        [Column("TEXT_COLOR")]
        [StringLength(7)]
        public string? TextColor { get; set; }
        [Column("PORT_OF_CALL_FLG")]
        public int? PortOfCallFlg { get; set; }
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
