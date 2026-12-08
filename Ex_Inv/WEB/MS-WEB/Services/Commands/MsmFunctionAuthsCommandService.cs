using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.User.FunctionAuthorities;

namespace MS_WEB.Services.Commands
{
    public class MsmFunctionAuthsCommandService : IMsmFunctionAuthsCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MsmFunctionAuthsCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(FunctionAuthority userFunctionAuthority)
        {
            _context = await _factory.CreateDbContextAsync();
            //var result = await TryGetMsmFunctionAuthAsync(userFunctionAuthority);

            //if (result.sameDataExists)
            //    await UpdateAsync(result.msmFunctionAuth, userFunctionAuthority);
            //else
            //    await CreateAsync(userFunctionAuthority);
        }

        public async ValueTask CreateAsync(MsmFunctionAuth msmFunctionAuth)
        {
            await _context.SaveChangesAsync();
        }

        public async ValueTask UpdateAsync(MsmFunctionAuth currentMsmFunctionAuth, FunctionAuthority editedFunctionAuthority)
        {

        }

        //private async ValueTask<(bool sameDataExists, MsmFunctionAuth? msmFunctionAuth)> TryGetMsmFunctionAuthAsync(FunctionAuthority userFunctionAuthority)
        //{
        //    //var targetFunctionAuth = await _context.MsmFunctionAuths
        //    //    .SingleOrDefaultAsync(msmFunctionAuth =>
        //    //        msmFunctionAuth.UserCd == userFunctionAuthority.UserCode
        //    //        && msmFunctionAuth.FunctionCd == userFunctionAuthority.FunctionCode);

        //    //return (targetFunctionAuth is not null, targetFunctionAuth);
        //}
    }
}
