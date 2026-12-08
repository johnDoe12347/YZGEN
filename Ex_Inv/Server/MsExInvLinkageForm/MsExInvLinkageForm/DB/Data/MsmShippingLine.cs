using System;
using System.Collections.Generic;
using System.Text;

namespace MsExInvLinkage
{
    internal class MsmShippingLine : DbTableBase
    {
        public string ShippingCd { get; set; }
        public string ShippingNmEng { get; set; }
        public string ShippingNmJpn { get; set; }
        public string NaccsCd { get; set; }
        public string BackColor { get; set; }
        public string TextColor { get; set; }
        public string AdminAddress { get; set; }
        public string NmOfRepresentative { get; set; }
        public string ParentCompany { get; set; }
        public int? DmFreetimeReckoningDateDivF { get; set; }
        public int? DmFreetimeNumberOfDaysF { get; set; }
        public int? DmNotHolidayFlgF { get; set; }
        public int? DmNotSaturdayFlgF { get; set; }
        public int? DmNotSundayFlgF { get; set; }
        public int? DmFreetimeReckoningDateDivR { get; set; }
        public int? DmFreetimeNumberOfDaysR { get; set; }
        public int? DmNotHolidayFlgR { get; set; }
        public int? DmNotSaturdayFlgR { get; set; }
        public int? DmNotSundayFlgR { get; set; }
        public int? DmFreetimeReckoningDateDivE { get; set; }
        public int? DmFreetimeNumberOfDaysE { get; set; }
        public int? DmNotHolidayFlgE { get; set; }
        public int? DmNotSaturdayFlgE { get; set; }
        public int? DmNotSundayFlgE { get; set; }
        public int? DtFreetimeReckoningDateDivF { get; set; }
        public int? DtFreetimeNumberOfDaysF { get; set; }
        public int? DtNotHolidayFlgF { get; set; }
        public int? DtNotSaturdayFlgF { get; set; }
        public int? DtNotSundayFlgF { get; set; }
        public int? DtFreetimeReckoningDateDivR { get; set; }
        public int? DtFreetimeNumberOfDaysR { get; set; }
        public int? DtNotHolidayFlgR { get; set; }
        public int? DtNotSaturdayFlgR { get; set; }
        public int? DtNotSundayFlgR { get; set; }
        public int? DtFreetimeReckoningDateDivE { get; set; }
        public int? DtFreetimeNumberOfDaysE { get; set; }
        public int? DtNotHolidayFlgE { get; set; }
        public int? DtNotSaturdayFlgE { get; set; }
        public int? DtNotSundayFlgE { get; set; }
        public bool? IsRequiredOutputEdiWithoutScacCode { get; set; }
        public bool? IsRequiredAutoCodecoSending { get; set; }
        public int? AutoCodecoSendingInterval { get; set; }
        public int? OutputCodecoFormat { get; set; }
        public bool? IsRequiredAutoCoarriSending { get; set; }
        public int? AutoCoarriSendingInterval { get; set; }
        public string DefaultReturnPlaceCd { get; set; }
        public int? DeleteFlg { get; set; }
        public string LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
