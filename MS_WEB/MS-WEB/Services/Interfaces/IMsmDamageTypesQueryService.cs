using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmDamageTypesQueryService
    {
        public ValueTask<List<MsmDamageType>> FetchAllAsync();
    }
}
