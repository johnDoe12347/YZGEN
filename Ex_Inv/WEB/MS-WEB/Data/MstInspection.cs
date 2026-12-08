using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MST_INSPECTION")]
    public partial class MstInspection
    {
        [Key]
        [Column("INSPECTION_ID")]
        public int InspectionId { get; set; }
        [Column("PORT_SCHEDULE_ID")]
        public int? PortScheduleId { get; set; }
        [Column("CONTAINER_INFO_ID")]
        public int? ContainerInfoId { get; set; }
        [Column("OPERATOR_CD")]
        [StringLength(5)]
        public string? OperatorCd { get; set; }
        [Column("OPERATOR_NM_JPN")]
        [StringLength(50)]
        public string? OperatorNmJpn { get; set; }
        [Column("SHIPPING_CD")]
        [StringLength(5)]
        public string? ShippingCd { get; set; }
        [Column("SHIPPING_NM_JPN")]
        [StringLength(50)]
        public string? ShippingNmJpn { get; set; }
        [Column("VESSEL_CD")]
        [StringLength(5)]
        public string? VesselCd { get; set; }
        [Column("VESSEL_NM_JPN")]
        [StringLength(50)]
        public string? VesselNmJpn { get; set; }
        [Column("IMP_OR_EXP")]
        public int? ImpOrExp { get; set; }
        [Column("VOYAGE_NO")]
        [StringLength(11)]
        public string? VoyageNo { get; set; }
        [Column("INSPECTION_CD")]
        [StringLength(5)]
        public string? InspectionCd { get; set; }
        [Column("INSPECTION_NM")]
        [StringLength(50)]
        public string? InspectionNm { get; set; }
        [Column("INSPECTION_CONTENTS_DIV")]
        public int? InspectionContentsDiv { get; set; }
        [Column("WITHOUT_RETURN_FLG")]
        public int? WithoutReturnFlg { get; set; }
        [Column("INSPECTION_COMPLETION_FLG")]
        public int? InspectionCompletionFlg { get; set; }
        [Column("INSPECTION_DATE", TypeName = "timestamp without time zone")]
        public DateTime? InspectionDate { get; set; }
        [Column("INSPECTION_START_DT", TypeName = "timestamp without time zone")]
        public DateTime? InspectionStartDt { get; set; }
        [Column("INSPECTION_COMPLETION_DATE", TypeName = "timestamp without time zone")]
        public DateTime? InspectionCompletionDate { get; set; }
        [Column("INSPECTION_END_DT", TypeName = "timestamp without time zone")]
        public DateTime? InspectionEndDt { get; set; }
        [Column("SAMPLE_PERMIT_NO")]
        [StringLength(8)]
        public string? SamplePermitNo { get; set; }
        [Column("CONTINUATION_INSPECTION_FLG")]
        public int? ContinuationInspectionFlg { get; set; }
        [Column("REMARKS")]
        [StringLength(100)]
        public string? Remarks { get; set; }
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
