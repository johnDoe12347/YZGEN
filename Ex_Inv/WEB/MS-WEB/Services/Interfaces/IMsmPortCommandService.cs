using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmPortCommandService
    {
        public ValueTask SaveAsync(MsmPort port);
        public ValueTask DeleteAsync(List<MsmPort> port);
    }
}
