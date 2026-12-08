using MS_WEB.Pages.AppPageInterfaces;

namespace MS_WEB.Shared.AccessValidator
{
    public interface IPageAccessValidator
    {
        public ValueTask ValidateAsync(Data.User user, IAppPage appPage);
    }
}
