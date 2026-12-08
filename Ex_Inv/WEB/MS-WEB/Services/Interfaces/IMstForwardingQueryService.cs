using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstForwardingQueryService
    {
        public ValueTask<MstForwarding> FetchByForwardingIdAsync(int forwardingId);
        public ValueTask<List<MstForwarding>> FetchByShippingCdForwardingDivForwardingDateAndOperatorCdAsync(string shippingCd, int forwardingDiv, DateTime forwardingDate, string operatorCd);
        public ValueTask<List<MstForwarding>> FetchByForwardingIdListAndOperatorCdAsync(List<string> forwardingIdList, string operatorCd);
        public ValueTask<MstForwarding> FetchByForwardingIdAndOperatorCdAsync(int forwardingId, string operatorCd);
        public ValueTask<List<MstForwarding>> FetchByForwardingNoAsync(string inputForwardingNo);
        public ValueTask<MstForwarding?> FetchOneByForwardingNoAsync(string forwardingNo);
    }
}
