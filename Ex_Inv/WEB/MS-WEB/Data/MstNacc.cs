using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MST_NACCS")]
    public partial class MstNacc
    {
        [Key]
        [Column("NACCS_ID")]
        public int NaccsId { get; set; }
        [Column("NACCS_TYPE")]
        public int? NaccsType { get; set; }
        [Column("NACCS_FOLDER")]
        [StringLength(10)]
        public string? NaccsFolder { get; set; }
        [Column("NACCS_SEND_FILE")]
        [StringLength(256)]
        public string? NaccsSendFile { get; set; }
        [Column("NACCS_RECEIVE_FILE")]
        [StringLength(256)]
        public string? NaccsReceiveFile { get; set; }
        [Column("NACCS_ERROR_CD")]
        [StringLength(75)]
        public string? NaccsErrorCd { get; set; }
        [Column("MESSAGE")]
        [StringLength(256)]
        public string? Message { get; set; }
        [Column("SENDREQUEST_FLAG")]
        public int? SendrequestFlag { get; set; }
        [Column("PORT_SCHEDULE_ID")]
        public int? PortScheduleId { get; set; }
        [Column("CONTAINER_INFO_ID")]
        public int? ContainerInfoId { get; set; }
        [Column("CONTAINER_NO")]
        [StringLength(14)]
        public string? ContainerNo { get; set; }
        [Column("BL_ID")]
        public int? BlId { get; set; }
        [Column("BL_NO")]
        [StringLength(35)]
        public string? BlNo { get; set; }
        [Column("BOOKING_ID")]
        public int? BookingId { get; set; }
        [Column("BOOKING_NO")]
        [StringLength(35)]
        public string? BookingNo { get; set; }
        [Column("SHIPPING_CD")]
        [StringLength(5)]
        public string? ShippingCd { get; set; }
        [Column("WORK_SCHEDULE_ID")]
        public int? WorkScheduleId { get; set; }
        [Column("PROCESS_TIME", TypeName = "timestamp without time zone")]
        public DateTime? ProcessTime { get; set; }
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
