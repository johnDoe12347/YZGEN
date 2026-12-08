using MS_WEB.Data;
using MS_WEB.Data.Cts;

namespace MS_WEB.Shared.Extensions
{
    public static class AcceptsReEntryGateIn
    {
        public static bool IsAcceptReEntryGateInAsync(CtstWorkSchedule? lastOperation, MstInspection inspection)
        {
            bool isValidOperation = lastOperation?.OperationkindCd == "CO"; // 検査搬出;
            if (!isValidOperation)
                return false;

            bool isTodayInspection = inspection?.InspectionDate?.Date == DateTime.Now.Date;
            if (!isTodayInspection)
                return false;

            if (!(inspection?.InspectionCd == "08" || inspection?.InspectionCd == "11"))
                return false;

            return true;
        }
    }
}
