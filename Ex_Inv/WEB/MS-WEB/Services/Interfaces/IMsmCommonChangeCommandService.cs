using MS_WEB.Data;
using MS_WEB.Shared;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmCommonChangeCommandService
    {
        public ValueTask SaveAsync(MsmCommonChange commonChange);
        public ValueTask DeleteAsync(List<MsmCommonChange> commonChangeList);
    }
}
