using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmDamageType
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string? EnglishName { get; set; }
    }
}
