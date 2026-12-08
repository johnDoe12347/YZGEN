using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstContainerDamage
    {
        public int Id { get; set; }
        public string ContainerNo { get; set; } = null!;
        public int DamageLevelId { get; set; }
        public int DeleteFlg { get; set; }
        public string LastUpdatedByCd { get; set; } = null!;
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
    }
}
