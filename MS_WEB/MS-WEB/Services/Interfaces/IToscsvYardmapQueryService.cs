using MS_WEB.Data.Cts;
using MS_WEB.Data.Link;

namespace MS_WEB.Services.Interfaces
{
    public interface IToscsvYardmapQueryService
    {
        public ValueTask<List<ToscsvYardmap>> FetchYardContainer();
        public ValueTask<ToscsvYardmap> FindByContainerNo(string containerNo);
        public ValueTask<ToscsvYardmap> FindYardContainer(string containerNo);
    }
}
