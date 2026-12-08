using MS_WEB.Data;
using MS_WEB.Data.Cts;

namespace MS_WEB.Services.Interfaces
{
    public interface ICtstWorkResultQueryService
    {
        public ValueTask<int> FetchByContainerNoAsync(List<string> containerNoList, string vesselCd, string expVoyage);
        /// <summary>
        /// 作業実績一覧を取得（日付期間、港運業者で指定）
        /// </summary>
        /// <param name="WorkEndFromDt">日付From</param>
        /// <param name="WorkEndToDate">日付To</param>
        /// <param name="TerminalOperatorId">港運業者</param>
        /// <returns></returns>
        public ValueTask<List<CtstWorkResult>> FetchBetweenByWorkEndDtAndTerminalOperatorIdAsync(DateTime? WorkEndFromDate, DateTime? WorkEndToDate, string TerminalOperatorId);

        /// <summary>
        /// 作業実績一覧を取得(日付のみで指定)
        /// </summary>
        /// <param name="WorkEndFromDt"></param>
        /// <param name="WorkEndToDate"></param>
        /// <returns></returns>
        public ValueTask<List<CtstWorkResult>> FetchBetweenByWorkEndDtAsync(DateTime? WorkEndFromDate, DateTime? WorkEndToDate);
        public ValueTask<CtstWorkResult> FetchExportContainerByContainerNoVesselCdAndExpVoyageNoAsync(string containerNo, string vesselCd, string expVoyage);
        public ValueTask<CtstWorkResult> FetchImportContainerByContainerNoVesselCdAndImpVoyageNoAsync(string containerNo, string vesselCd, string impVoyage);
        public ValueTask<List<CtstWorkResult>> FetchByContainerNoAsync(string containerNo);
        public ValueTask<CtstWorkResult> FetchByContainerNoAndSizAndTypeAsync(MstContainer container);
        public ValueTask<List<CtstWorkResult>> FetchOncelandShiftContainerByContainerNoAsync(List<string> containerNoList);
        public ValueTask<List<CtstWorkResult>> FetchOncelandShiftContainerByOperatorAsync(string operatorCode);
        public ValueTask<List<CtstWorkResult>> FetchByContainerNoContainerSizeAndContainerTypeAsync(MstContainer mstContainer);
        public ValueTask<CtstWorkResult> FetchByContainerNoAndDsVoyageAndOperationKindCdAsync(MstBl mstBl, string containerNo);
        public ValueTask<CtstWorkResult> FetchImportContainerByContainerNoVesselCdAndImpVoyageNoAndOperationkindCdAsync(string? containerNo, string? vesselCd, string? voyageNo);
        public ValueTask<CtstWorkResult?> FetchWorkResultExitsAsync(MstContainer container, MstPortschedule portschedule);
        public ValueTask<CtstWorkResult?> FetchEmptyVanWorkResultExitsAsync(MstContainer container);
        public ValueTask<List<CtstWorkResult>> FetchImportContainerGateOutResultsAsync(string vesselCd, string impVoyage);
        public ValueTask<List<CtstWorkResult>> FetchImportContainerGateOutResultsAsync(List<string> containerNoList, string vesselCd, string impVoyage);
        public ValueTask<List<CtstWorkResult>> FetchExportWorkResultListByVesselCdAndLdVoyageNoAsync(string vesselCd, string impVoyageNo);
    }
}
