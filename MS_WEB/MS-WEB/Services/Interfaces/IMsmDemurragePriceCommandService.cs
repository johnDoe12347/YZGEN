using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmDemurragePriceCommandService
    {
        public ValueTask SaveAsync(MsmDemurragePrice demurragePrice,string userName);
        public ValueTask DeleteAsync(MsmDemurragePrice demurragePrice,string userName);
    }
}
