using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS071
{
    public class DemurrageFreeTimeForGridView
    {
        public int Id { get; set; }
        public string? PresetName { get; set; }
        public string? RoutesCd { get; set; }
        public string ContainerType { get; set; } = null!;
        public int ApplicableLimitCount { get; set; }
        public int Days { get; set; }
        public int DeleteFlg { get; set; }
        public bool? CountsHolidays { get; set; }
        public bool? CountsSaturdays { get; set; }
        public bool? CountsSundays { get; set; }
        public DemurrageFreeTimeCulculationPoint? DemurrageFreeTimeCulculationPoint { get; set; }

        public DemurrageFreeTimeForGridView() { }

        public DemurrageFreeTimeForGridView(MsmDemurrageFreeTime demurrageFreeTime)
        {
            Id = demurrageFreeTime.Id;
            PresetName = demurrageFreeTime.PresetName;
            RoutesCd = demurrageFreeTime.RoutesCd;
            ContainerType = demurrageFreeTime.ContainerType;
            ApplicableLimitCount = demurrageFreeTime.ApplicableLimitCount;
            DemurrageFreeTimeCulculationPoint = DemurrageFreeTimeCulculationPoint.Items.FindByCalculationPointType(demurrageFreeTime.CalculationPointType);
            Days = demurrageFreeTime.Days;
            DeleteFlg = demurrageFreeTime.DeleteFlg;
            CountsHolidays = demurrageFreeTime.CountsHolidays.GetValueOrDefault();
            CountsSaturdays = demurrageFreeTime.CountsSaturdays.GetValueOrDefault();
            CountsSundays = demurrageFreeTime.CountsSundays.GetValueOrDefault();
        }

        public DemurrageFreeTimeForGridView Clone()
        {
            return new DemurrageFreeTimeForGridView
            {
                Id = this.Id,
                PresetName = this.PresetName,
                RoutesCd = this.RoutesCd,
                ContainerType = this.ContainerType,
                ApplicableLimitCount = this.ApplicableLimitCount,
                DemurrageFreeTimeCulculationPoint = this.DemurrageFreeTimeCulculationPoint,
                Days = this.Days,
                DeleteFlg = this.DeleteFlg,
                CountsHolidays = this.CountsHolidays,
                CountsSaturdays = this.CountsSaturdays,
                CountsSundays = this.CountsSundays
            };
        }

        public MsmDemurrageFreeTime ConvertToMsmDemurrageFreeTime()
        {
            return new MsmDemurrageFreeTime
            {
                Id = this.Id,
                PresetName = this.PresetName,
                RoutesCd = this.RoutesCd,
                ContainerType = this.ContainerType,
                ApplicableLimitCount = this.ApplicableLimitCount,
                CalculationPointType = this.DemurrageFreeTimeCulculationPoint == null ? 0 : DemurrageFreeTimeCulculationPoint.Type,
                Days = this.Days,
                DeleteFlg = this.DeleteFlg,
                CountsHolidays = this.CountsHolidays,
                CountsSaturdays = this.CountsSaturdays,
                CountsSundays = this.CountsSundays
            };
        }
    }
}
