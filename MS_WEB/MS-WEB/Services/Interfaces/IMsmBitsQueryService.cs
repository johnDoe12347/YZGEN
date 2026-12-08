using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmBitsQueryService
    {
        public ValueTask<List<MsmBit>> FetchAllAsync();
    }
}
