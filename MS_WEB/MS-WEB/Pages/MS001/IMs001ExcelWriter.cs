using MS_WEB.Data;

namespace MS_WEB.Pages.MS001
{
    public interface IMs001ExcelWriter
    {
        public ValueTask<Stream> BondedLedgerExcelWriter(List<TotalBondedLedgerReport> bondedLedgerReportList,List<string> shippingCdCount, BondedLedgerReportHeader bondedLedgerReportHeader);
        public ValueTask<Stream> ExcelWriter(List<BLCountReport> bLCountReportList, List<BLCountReportForSpecialContainer> bLCountReportForSpecialContainerList, string vesselCd, string vesselName, string impVoyageNo);
        public ValueTask<Stream> FullContainerStorageExcelWriter(List<FullContainerStorage> fullContainerStorageList,FullContainerStorageReportHeader fullContainerHeader);
        public ValueTask<Stream> InspectionPlanListExcelWriter(List<InspectionPlan> planInspectionList, InspectionPlanHeader inspectionPlanHeader);
    }
}
