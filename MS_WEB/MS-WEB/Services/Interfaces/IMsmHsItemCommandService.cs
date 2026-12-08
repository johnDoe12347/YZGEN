using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmHsItemCommandService
    {
        public ValueTask SaveAsync(MsmHsItem msmHsItem);
        public ValueTask DeleteAsync(List<MsmHsItem> msmHsItemList);
    }
}
