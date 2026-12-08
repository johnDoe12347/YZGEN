using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstDamageQueryService
    {
        public ValueTask<List<MstDamage>> FetchInByContainerInfoIdAsync(int containerInfoId);
        public ValueTask<MstDamage> FetchByContainerInfoIdAsync(int containerInfoId);
        public ValueTask<List<MstDamage>> FetchDamageContainerListByContainerInfoIdAsync(int containerInfoId);
        public ValueTask<bool> HasSameDamageAsync(int damageId, DateTime? updateDt);
        public ValueTask<List<MstDamage>> FetchByContainerInfoIdListAsync(List<int> containerInfoIdList);
        public ValueTask<List<MstDamage>> FetchAllAsync();
    }
}
