using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmContainerCommandService
    {
        public ValueTask SaveAsync(MsmContainer msmContainer);
        public ValueTask MS179SaveAsync(MsmContainer msmContainer);
        public ValueTask DeleteAsync(List<MsmContainer> containerList);
    }
}
