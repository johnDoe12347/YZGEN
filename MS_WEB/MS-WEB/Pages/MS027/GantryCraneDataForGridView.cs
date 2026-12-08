using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS027
{
    public class GantryCraneDataForGridView
    {
        public int RowCount { get; set; }
        public int GantryCraneId { get; set; }
        public string GantryCraneCode { get; set; }
        public int? DepartureCraneBit { get; set; }
        public DateTime? WorkEndDateTime { get; set; }
        public string WorkEndDateTimeTextColor { get; set; } = DefaultColor.DateEmptyTextColor;
        public string WorkEndDateTimeBackColor { get; set; } = DefaultColor.BackColor;
        public DateTime? WorkStartDateTime { get; set; }
        public string WorkStartDateTimeTextColor { get; set; } = DefaultColor.DateEmptyTextColor;
        public string WorkStartDateTimeBackColor { get; set; } = DefaultColor.BackColor;
        public string DepartureCraneBitBackColor { get; set; } = DefaultColor.BackColor;

        public MstPortScheduleGantoryCrane ConvertToMstPortScheduleGantoryCrane()
        {
            return new MstPortScheduleGantoryCrane
            {
                MsmGantryCraneId = this.GantryCraneId,
                DepartureCraneBit = this.DepartureCraneBit,
                WorkStartDateTime = this.WorkStartDateTime,
                WorkEndDateTime = this.WorkEndDateTime
            };
        }
    }
}
