using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmNaccsTypeChange
    {
        public int ChangeId { get; set; }
        public string? AomiContainerSizeCd { get; set; }
        public string? AomiContainerTypeCd { get; set; }
        public string? AomiContainerHeightCd { get; set; }
        public string? NaccsContainerSizeCd { get; set; }
        public string? NaccsContainerTypeCd { get; set; }
        public string? NaccsContainerHeightCd { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
