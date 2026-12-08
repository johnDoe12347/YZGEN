using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_TERMINALS")]
    public partial class MsmTerminal
    {
        [Key]
        [Column("TERMINAL_CD")]
        [StringLength(5)]
        public string TerminalCd { get; set; } = null!;
        [Column("TERMINAL_NM_ENG")]
        [StringLength(50)]
        public string? TerminalNmEng { get; set; }
        [Column("TERMINAL_NM_JPN")]
        [StringLength(50)]
        public string? TerminalNmJpn { get; set; }
        [Column("TERMINAL_TYPE")]
        public int? TerminalType { get; set; }
        [Column("OPERATOR_CD")]
        [StringLength(5)]
        public string? OperatorCd { get; set; }
        [Column("BONDED_AREA_CD")]
        [StringLength(5)]
        public string? BondedAreaCd { get; set; }
        [Column("OWNERSHIP_FLG")]
        public int? OwnershipFlg { get; set; }
        [Column("DELETE_FLG")]
        public int? DeleteFlg { get; set; }
        [Column("LAST_UPDATED_BY_CD")]
        [StringLength(256)]
        public string? LastUpdatedByCd { get; set; }
        [Column("CREATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? CreateDt { get; set; }
        [Column("UPDATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? UpdateDt { get; set; }
        [Column("PORT_CODE")]
        [StringLength(5)]
        public string? PortCode { get; set; }
        [Column("IS_IN_MANAGED_AREA")]
        public bool? IsInManagedArea { get; set; }
    }
}
