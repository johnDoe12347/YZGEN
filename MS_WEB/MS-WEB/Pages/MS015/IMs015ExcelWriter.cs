namespace MS_WEB.Pages.MS015
{
    public interface IMs015ExcelWriter
    {
        public ValueTask<Stream> ExcelWriter(List<BookingCountReport> bookingCountReportList, List<BookingCountReportForSpecialContainer> bookingCountReportForSpecialContainerList, string vesselCd, string vesselName, string expVoyageNo);
        public ValueTask<Stream> BondedLedgerExcelWriter(List<TotalBondedLedgerReport> bondedLedgerReportList, List<string> shippingCdCount, BondedLedgerReportHeader bondedLedgerReportHeader);
        public ValueTask<Stream> BookingContainerExcelWriter(List<BookingContainerReport> bookingContainerList, BookingContainerReportHeader bookingContainerHeader);
    }
}
