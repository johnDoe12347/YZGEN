using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmRouteCommandService
    {
        public ValueTask SaveAsync(MsmRoute route);
        public ValueTask DeleteAsync(List<MsmRoute> route);
    }
}
