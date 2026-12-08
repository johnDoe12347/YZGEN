using MS_WEB.Data;
using MS_WEB.Pages.MS092;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmMenuAuthorityCommandService
    {
        public ValueTask SaveAsync(List<MsmMenuAuth> menuAuth);
        public ValueTask UpdateAsync(List<MsmMenuAuth> menuAuthList, List<MenuAuthorityDataForGridView> selectedMenuAuthorityList);
        public ValueTask DeleteAsync(List<MsmMenuAuth> menuAuthList);
    }
}
