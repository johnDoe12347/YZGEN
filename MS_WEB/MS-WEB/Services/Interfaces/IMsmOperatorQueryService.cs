using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmOperatorQueryService
    {
        public ValueTask<List<MsmOperator>> FetchAllAsync();
        public ValueTask<List<MsmOperator>> FetchOperatorByOperatorCdAsync(string operatorCd);
        public ValueTask<MsmOperator> FetchByOperatorCdAsync(string operatorCd);
        public ValueTask<bool> HasSameOperatorAsync(string operatorCd);
    }
}