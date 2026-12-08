using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_SHIPPING_LINES")]
    public partial class MsmShippingLine
    {
        [Key]
        [Column("SHIPPING_CD")]
        [StringLength(5)]
        public string ShippingCd { get; set; } = null!;
        [Column("SHIPPING_NM_ENG")]
        [StringLength(50)]
        public string? ShippingNmEng { get; set; }
        [Column("SHIPPING_NM_JPN")]
        [StringLength(50)]
        public string? ShippingNmJpn { get; set; }
        [Column("NACCS_CD")]
        [StringLength(8)]
        public string? NaccsCd { get; set; }
        [Column("BACK_COLOR")]
        [StringLength(7)]
        public string? BackColor { get; set; }
        [Column("TEXT_COLOR")]
        [StringLength(7)]
        public string? TextColor { get; set; }
        [Column("ADMIN_ADDRESS")]
        [StringLength(200)]
        public string? AdminAddress { get; set; }
        [Column("NM_OF_REPRESENTATIVE")]
        [StringLength(50)]
        public string? NmOfRepresentative { get; set; }
        [Column("PARENT_COMPANY")]
        [StringLength(50)]
        public string? ParentCompany { get; set; }
        [Column("DM_FREETIME_RECKONING_DATE_DIV_F")]
        public int? DmFreetimeReckoningDateDivF { get; set; }
        [Column("DM_FREETIME_NUMBER_OF_DAYS_F")]
        public int? DmFreetimeNumberOfDaysF { get; set; }
        [Column("DM_NOT_HOLIDAY_FLG_F")]
        public int? DmNotHolidayFlgF { get; set; }
        [Column("DM_NOT_SATURDAY_FLG_F")]
        public int? DmNotSaturdayFlgF { get; set; }
        [Column("DM_NOT_SUNDAY_FLG_F")]
        public int? DmNotSundayFlgF { get; set; }
        [Column("DM_FREETIME_RECKONING_DATE_DIV_R")]
        public int? DmFreetimeReckoningDateDivR { get; set; }
        [Column("DM_FREETIME_NUMBER_OF_DAYS_R")]
        public int? DmFreetimeNumberOfDaysR { get; set; }
        [Column("DM_NOT_HOLIDAY_FLG_R")]
        public int? DmNotHolidayFlgR { get; set; }
        [Column("DM_NOT_SATURDAY_FLG_R")]
        public int? DmNotSaturdayFlgR { get; set; }
        [Column("DM_NOT_SUNDAY_FLG_R")]
        public int? DmNotSundayFlgR { get; set; }
        [Column("DM_FREETIME_RECKONING_DATE_DIV_E")]
        public int? DmFreetimeReckoningDateDivE { get; set; }
        [Column("DM_FREETIME_NUMBER_OF_DAYS_E")]
        public int? DmFreetimeNumberOfDaysE { get; set; }
        [Column("DM_NOT_HOLIDAY_FLG_E")]
        public int? DmNotHolidayFlgE { get; set; }
        [Column("DM_NOT_SATURDAY_FLG_E")]
        public int? DmNotSaturdayFlgE { get; set; }
        [Column("DM_NOT_SUNDAY_FLG_E")]
        public int? DmNotSundayFlgE { get; set; }
        [Column("DT_FREETIME_RECKONING_DATE_DIV_F")]
        public int? DtFreetimeReckoningDateDivF { get; set; }
        [Column("DT_FREETIME_NUMBER_OF_DAYS_F")]
        public int? DtFreetimeNumberOfDaysF { get; set; }
        [Column("DT_NOT_HOLIDAY_FLG_F")]
        public int? DtNotHolidayFlgF { get; set; }
        [Column("DT_NOT_SATURDAY_FLG_F")]
        public int? DtNotSaturdayFlgF { get; set; }
        [Column("DT_NOT_SUNDAY_FLG_F")]
        public int? DtNotSundayFlgF { get; set; }
        [Column("DT_FREETIME_RECKONING_DATE_DIV_R")]
        public int? DtFreetimeReckoningDateDivR { get; set; }
        [Column("DT_FREETIME_NUMBER_OF_DAYS_R")]
        public int? DtFreetimeNumberOfDaysR { get; set; }
        [Column("DT_NOT_HOLIDAY_FLG_R")]
        public int? DtNotHolidayFlgR { get; set; }
        [Column("DT_NOT_SATURDAY_FLG_R")]
        public int? DtNotSaturdayFlgR { get; set; }
        [Column("DT_NOT_SUNDAY_FLG_R")]
        public int? DtNotSundayFlgR { get; set; }
        [Column("DT_FREETIME_RECKONING_DATE_DIV_E")]
        public int? DtFreetimeReckoningDateDivE { get; set; }
        [Column("DT_FREETIME_NUMBER_OF_DAYS_E")]
        public int? DtFreetimeNumberOfDaysE { get; set; }
        [Column("DT_NOT_HOLIDAY_FLG_E")]
        public int? DtNotHolidayFlgE { get; set; }
        [Column("DT_NOT_SATURDAY_FLG_E")]
        public int? DtNotSaturdayFlgE { get; set; }
        [Column("DT_NOT_SUNDAY_FLG_E")]
        public int? DtNotSundayFlgE { get; set; }
        [Column("IS_REQUIRED_OUTPUT_EDI_WITHOUT_SCAC_CODE")]
        public bool? IsRequiredOutputEdiWithoutScacCode { get; set; }
        [Column("IS_REQUIRED_AUTO_CODECO_SENDING")]
        public bool? IsRequiredAutoCodecoSending { get; set; }
        [Column("AUTO_CODECO_SENDING_INTERVAL")]
        public TimeSpan? AutoCodecoSendingInterval { get; set; }
        [Column("OUTPUT_CODECO_FORMAT")]
        public int? OutputCodecoFormat { get; set; }
        [Column("IS_REQUIRED_AUTO_COARRI_SENDING")]
        public bool? IsRequiredAutoCoarriSending { get; set; }
        [Column("AUTO_COARRI_SENDING_INTERVAL")]
        public TimeSpan? AutoCoarriSendingInterval { get; set; }
        [Column("DEFAULT_RETURN_PLACE_CD")]
        [StringLength(5)]
        public string? DefaultReturnPlaceCd { get; set; }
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
