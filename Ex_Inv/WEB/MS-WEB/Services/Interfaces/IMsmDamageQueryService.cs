using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmDamageQueryService
    {
        public ValueTask<List<MsmDamage>> FetchPartsAsync();
        public ValueTask<List<MsmDamage>> FetchContentsAsync();
        public ValueTask<List<MsmDamage>> FetchDamagePartsAsync();
        public ValueTask<List<MsmDamage>> FetchDamageContentsAsync();
        public ValueTask<bool> HasSameDamagePartsAsync(string damagePartsContentsCd);
        public ValueTask<bool> HasSameDamagePartsAsync(string damagePartsContentsCd, DateTime? updateDt);
        public ValueTask<bool> HasSameDamageContentsAsync(string damagePartsContentsCd);
        public ValueTask<bool> HasSameDamageContentsAsync(string damagePartsContentsCd, DateTime? updateDt);
    }
}
