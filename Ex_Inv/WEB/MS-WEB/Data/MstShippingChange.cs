using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MST_SHIPPING_CHANGE")]
    public partial class MstShippingChange
    {
        [Key]
        [Column("SHIPPING_CHANGE_ID")]
        public int ShippingChangeId { get; set; }
        [Column("ORG_SHIPPING_CD")]
        [StringLength(5)]
        public string? OrgShippingCd { get; set; }
        [Column("ORG_SHIPPING_NM")]
        [StringLength(50)]
        public string? OrgShippingNm { get; set; }
        [Column("ORG_ADDRESS")]
        [StringLength(200)]
        public string? OrgAddress { get; set; }
        [Column("ORG_NM_OF_REPRESENTATIVE")]
        [StringLength(50)]
        public string? OrgNmOfRepresentative { get; set; }
        [Column("NEW_SHIPPING_CD")]
        [StringLength(5)]
        public string? NewShippingCd { get; set; }
        [Column("NEW_SHIPPING_NM")]
        [StringLength(50)]
        public string? NewShippingNm { get; set; }
        [Column("NEW_ADDRESS")]
        [StringLength(200)]
        public string? NewAddress { get; set; }
        [Column("NEW_NM_OF_REPRESENTATIVE")]
        [StringLength(50)]
        public string? NewNmOfRepresentative { get; set; }
        [Column("PRINTING_DT", TypeName = "timestamp without time zone")]
        public DateTime? PrintingDt { get; set; }
        [Column("PRINTING_USER_CD")]
        [StringLength(256)]
        public string? PrintingUserCd { get; set; }
        [Column("NOTICE_NO")]
        [StringLength(20)]
        public string? NoticeNo { get; set; }
        [Column("FINISHED_FLG")]
        public int? FinishedFlg { get; set; }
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
