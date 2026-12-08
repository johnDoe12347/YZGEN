using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstShippingChangeCntr
    {
        public int ShippingChangeId { get; set; }
        public int ContainerInfoId { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
