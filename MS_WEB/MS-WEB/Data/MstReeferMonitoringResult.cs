using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MstReeferMonitoringResult
    {
        public int Id { get; set; }
        public int ContainerInfoId { get; set; }
        public int MonitoringTimingId { get; set; }
        public decimal Temperature { get; set; }
        public string TemperatureUnit { get; set; } = null!;
        public DateTime MonitoredAt { get; set; }
        public int DeleteFlg { get; set; }
        public string LastUpdatedByCd { get; set; } = null!;
        public DateTime CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public decimal? SettingTemperature { get; set; }
        public string SettingTemperatureUnit { get; set; } = null!;
    }
}
