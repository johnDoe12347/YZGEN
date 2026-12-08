using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;
using MS_WEB.Shared.User.Groups;
using Group = MS_WEB.Shared.User.Groups.Group;

namespace MS_WEB.Services.Queries
{
    public class MsmMenuAuthorityQueryService : IMsmMenuAuthorityQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmMenuAuthorityQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmMenuAuth>> FetchAllAsync()
        {
            return await _context.MsmMenuAuths
                .AsNoTracking()
                .Where(msmMenuAuth => msmMenuAuth.DeleteFlg == 0)
                .OrderBy(msmMenuAuth => msmMenuAuth.MenuCd)
                .ToListAsync();
        }

        public async ValueTask<MsmMenuAuth?> FetchPersonalMenuAuthorityAsync(User user, string pageName)
        {
            return await _context.MsmMenuAuths
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.SpecifyKind == 2
                    && x.UseCd == user.Name
                    && x.MenuCd == pageName
                    && x.DeleteFlg == 0);
        }

        public async ValueTask<MsmMenuAuth?> FetchGroupMenuAuthorityAsync(Group group, string pageName)
        {
            return await _context.MsmMenuAuths
                .AsNoTracking()
                .SingleOrDefaultAsync(x =>
                    x.SpecifyKind == 1
                    && x.UseCd == group.Code
                    && x.MenuCd == pageName
                    && x.DeleteFlg == 0);
        }

        public async ValueTask<bool> HasSameMenuAuthAsync(int specifyKind, string useCd)
        {
            return await _context.MsmMenuAuths
                .AnyAsync(msmMenuAuth =>
                    msmMenuAuth.DeleteFlg == 0
                    && msmMenuAuth.SpecifyKind == specifyKind
                    && msmMenuAuth.UseCd == useCd);
        }

        public async ValueTask<bool> HasSameMenuAuthAsync(int specifyKind, string useCd, string menuCd)
        {
            return await _context.MsmMenuAuths
                .AnyAsync(msmMenuAuth =>
                    msmMenuAuth.DeleteFlg == 0
                    && msmMenuAuth.SpecifyKind == specifyKind
                    && msmMenuAuth.UseCd == useCd
                    && msmMenuAuth.MenuCd == menuCd);
        }

        public async ValueTask<bool> HasSameMenuAuthAsync(int specifyKind, string useCd, string menuCd, DateTime? updateTd)
        {
            return await _context.MsmMenuAuths
                .AnyAsync(msmMenuAuth =>
                    msmMenuAuth.DeleteFlg == 0
                    && msmMenuAuth.SpecifyKind == specifyKind
                    && msmMenuAuth.UseCd == useCd
                    && msmMenuAuth.MenuCd == menuCd
                    && msmMenuAuth.UpdateDt == updateTd);
        }
    }
}
