using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_FUNCTION_AUTH")]
    public partial class MsmFunctionAuth
    {
        [Key]
        [Column("USER_CD")]
        [StringLength(256)]
        public string UserCd { get; set; } = null!;
        [Key]
        [Column("FUNCTION_CD")]
        public int FunctionCd { get; set; }
        [Key]
        [Column("AUTH_CD")]
        public int AuthCd { get; set; }
        [Column("DELETE_FLG")]
        public int? DeleteFlg { get; set; }
        [Column("LAST_UPDATED_BY_CD")]
        [StringLength(256)]
        public string? LastUpdatedByCd { get; set; }
        [Column("CREATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? CreateDt { get; set; }
        [Column("UPDATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? UpdateDt { get; set; }

        public MsmFunctionAuth Clone => (MsmFunctionAuth)MemberwiseClone();
    }
}
