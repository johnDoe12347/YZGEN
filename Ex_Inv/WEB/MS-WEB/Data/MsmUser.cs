using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_USERS")]
    public partial class MsmUser
    {
        [Key]
        [Column("USER_CD")]
        [StringLength(16)]
        public string UserCd { get; set; } = null!;
        [Column("PASSWORD")]
        [StringLength(16)]
        public string? Password { get; set; }
        [Column("USER_NM")]
        [StringLength(15)]
        public string? UserNm { get; set; }
        [Column("GROUP_CD")]
        [StringLength(5)]
        public string? GroupCd { get; set; }
        [Column("OPERATOR_CD")]
        [StringLength(5)]
        public string? OperatorCd { get; set; }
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
