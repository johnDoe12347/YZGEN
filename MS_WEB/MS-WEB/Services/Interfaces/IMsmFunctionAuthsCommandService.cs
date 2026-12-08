using MS_WEB.Shared.User.FunctionAuthorities;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmFunctionAuthsCommandService
    {
        public ValueTask SaveAsync(FunctionAuthority userFunctionAuthority);
    }
}
