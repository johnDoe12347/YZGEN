using MS_WEB.Pages.AppPageInterfaces;

namespace MS_WEB.Shared.Exceptions
{
    public class InvalidPageAccessException : Exception
    {
        public Data.User User { get; }
        public AppPageId AppPageID { get; }
        public InvalidPageAccessException(Data.User user, AppPageId appPageId)
        {
            User = user;
            AppPageID = appPageId;
        }

        public override string Message
            => $"User:[{User.Name}] accessed to Page:[{AppPageID}] with invalid authority";
    }
}
