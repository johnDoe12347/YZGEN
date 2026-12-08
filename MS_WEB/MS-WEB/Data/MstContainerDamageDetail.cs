using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstContainerDamageDetail
    {
        public int Id { get; set; }
        public int ContainerDamageId { get; set; }
        public int DamageTypeId { get; set; }
        public string DamageSurfaceCode { get; set; } = null!;
        public decimal XCoordinate { get; set; }
        public decimal YCoordinate { get; set; }
        public string Label { get; set; } = null!;
        public string Remarks { get; set; } = null!;
        public int DeleteFlg { get; set; }
        public string LastUpdatedByCd { get; set; } = null!;
        public DateTime CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
