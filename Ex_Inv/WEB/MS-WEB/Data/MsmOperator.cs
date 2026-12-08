using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_OPERATOR")]
    public partial class MsmOperator
    {
        [Key]
        [Column("OPERATOR_CD")]
        [StringLength(5)]
        public string OperatorCd { get; set; } = null!;
        [Column("OPERATOR_NM_ENG")]
        [StringLength(50)]
        public string? OperatorNmEng { get; set; }
        [Column("OPERATOR_NM_JPN")]
        [StringLength(50)]
        public string? OperatorNmJpn { get; set; }
        [Column("OPERATOR_RN_ENG")]
        [StringLength(20)]
        public string? OperatorRnEng { get; set; }
        [Column("ADDRESS")]
        [StringLength(200)]
        public string? Address { get; set; }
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
