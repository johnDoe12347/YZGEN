using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmShippingLinesQueryService
    {
        public ValueTask<List<MsmShippingLine>> FetchAllAsync();
    }
}
