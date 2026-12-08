using MS_WEB.Data;
using MS_WEB.Shared;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmCommonCommandService
    {
        public ValueTask SaveAsync(MsmCommon common);
        public ValueTask DeleteAsync(List<MsmCommon> commonList);
    }
}
