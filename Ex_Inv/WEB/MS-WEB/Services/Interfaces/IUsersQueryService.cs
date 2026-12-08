using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IUsersQueryService
    {
        public ValueTask<List<User>> FetchAllAsync();
        public ValueTask<User> FetchByUserName(string userName);

    }
}
