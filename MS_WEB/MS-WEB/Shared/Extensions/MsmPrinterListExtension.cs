using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmPrinterListExtension
    {
        public static List<MsmPrinter> FindByPrinterNoAsync(this List<MsmPrinter> msmPrinterList, string berthId)
        {
            return msmPrinterList
                .Where(p => p.PlacementLocation == berthId
                    && p.IsDeleted == false)
                .OrderBy(p => Convert.ToInt32(p.PrinterNo))
                .ToList();
        }

        public static List<MsmPrinter> FindByBerthCdA1AndA2Async(this List<MsmPrinter> msmPrinterList)
        {
            string berthId1 = "A1";
            string berthId2 = "A2";
            return msmPrinterList
                .Where(p => (p.PlacementLocation == berthId1 || p.PlacementLocation == berthId2)
                    && p.IsDeleted == false)
                .OrderBy(p => Convert.ToInt32(p.PrinterNo))
                .ToList();
        }

        public static MsmPrinter FindMsmPrinterByPrinterNoAsync(this List<MsmPrinter> msmPrinterList, string printerNo)
        {
            return msmPrinterList
                .Where(p => p.PrinterNo == printerNo
                    && p.IsDeleted == false)
                .FirstOrDefault();
        }
    }
}
