using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmDamageCombinationQueryService
    {
        public ValueTask<List<MsmDamageCombination>> FetchAllAsync();
        public ValueTask<bool> HasSameDamageCombinationAsync(string damagePointCd, string damagePartsCd, string damageContentsCd);
        public ValueTask<bool> HasSameDamageCombinationAsync(string damagePointCd, string damagePartsCd, string damageContentsCd, DateTime? updateDt);
    }
}
