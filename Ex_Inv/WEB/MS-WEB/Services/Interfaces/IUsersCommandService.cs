using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IUsersCommandService
    {
        public ValueTask SaveAsync(User user, User executingUser);
        public ValueTask DeleteAsync(User user);

    }
}
