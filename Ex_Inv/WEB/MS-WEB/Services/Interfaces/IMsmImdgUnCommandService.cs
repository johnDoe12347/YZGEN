using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmImdgUnCommandService
    {
        public ValueTask SaveAsync(MsmImdgUn imdgUn);

        public ValueTask DeleteAsync(List<MsmImdgUn> imdgUnList);
    }
}
