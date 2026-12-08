using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstEirDamageQueryService
    {
        public ValueTask<List<MstEirDamage>> FetchByEirIdAsync(int eirId);
    }
}
