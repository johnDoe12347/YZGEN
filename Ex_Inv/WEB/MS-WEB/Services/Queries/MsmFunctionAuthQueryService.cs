using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using System.Security.Cryptography.X509Certificates;

namespace MS_WEB.Services.Queries
{
    public class MsmFunctionAuthQueryService : IMsmFunctionAuthQueryService
    {
        private readonly MSWeb01Context _context;
        public MsmFunctionAuthQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmFunctionAuth>> FetchByUserNameAsync(string userName)
        {
            return _context.MsmFunctionAuths
                .Where(x =>
                    x.UserCd == userName
                    && x.DeleteFlg == 0)
                .ToList();
        }
    }
}
