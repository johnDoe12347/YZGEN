using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS092;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MsmMenuAuthorityCommandService : IMsmMenuAuthorityCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;
        private readonly IMsmMenuAuthorityQueryService _msmMenuAuthorityQueryService;

        public MsmMenuAuthorityCommandService(IDbContextFactory<MSWeb01Context> factory, IMsmMenuAuthorityQueryService msmMenuAuthorityQueryService)
        {
            _factory = factory;
            _msmMenuAuthorityQueryService = msmMenuAuthorityQueryService;
        }

        public async ValueTask SaveAsync(List<MsmMenuAuth> menuAuthList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var menuAuth in menuAuthList)
            {
                var result = await TryGetMenuAuthAsync(menuAuth);

                if (result.sameDataExists)
                {

                    result.currentmenuAuth.LastUpdatedByCd = menuAuth.LastUpdatedByCd;
                    result.currentmenuAuth.DeleteFlg = menuAuth.DeleteFlg;
                    result.currentmenuAuth.UpdateDt = DateTime.Now;

                    _context.Entry(result.currentmenuAuth).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }
                else
                {
                    MsmMenuAuth menuAuthToSave = new MsmMenuAuth();
                    menuAuthToSave.SpecifyKind = menuAuth.SpecifyKind;
                    menuAuthToSave.UseCd = menuAuth.UseCd;
                    menuAuthToSave.MenuCd = menuAuth.MenuCd;
                    menuAuthToSave.LastUpdatedByCd = menuAuth.LastUpdatedByCd;
                    menuAuthToSave.DeleteFlg = menuAuth.DeleteFlg;
                    menuAuthToSave.CreateDt = DateTime.Now;

                    _context.Entry(menuAuthToSave).State = EntityState.Added;
                    await _context.SaveChangesAsync();
                }
            }
        }

        public async ValueTask UpdateAsync(List<MsmMenuAuth> menuAuthList, List<MenuAuthorityDataForGridView> selectedMenuAuthorityList)
        {
            _context = await _factory.CreateDbContextAsync();

            await ValidateAsync(selectedMenuAuthorityList, menuAuthList);
            List<MsmMenuAuth> _msmMenuAuthToRemoveList = await _context.MsmMenuAuths
                .Where(msmMenuAuth =>
                    msmMenuAuth.DeleteFlg == 0
                    && msmMenuAuth.SpecifyKind == menuAuthList[0].SpecifyKind
                    && msmMenuAuth.UseCd == menuAuthList[0].UseCd)
                .ToListAsync();

            _context.MsmMenuAuths.RemoveRange(_msmMenuAuthToRemoveList);
            await _context.SaveChangesAsync();

            foreach (var menuAuth in menuAuthList)
            {
                MsmMenuAuth menuAuthToSave = new MsmMenuAuth();
                menuAuthToSave.SpecifyKind = menuAuth.SpecifyKind;
                menuAuthToSave.UseCd = menuAuth.UseCd;
                menuAuthToSave.MenuCd = menuAuth.MenuCd;
                menuAuthToSave.LastUpdatedByCd = menuAuth.LastUpdatedByCd;
                menuAuthToSave.DeleteFlg = menuAuth.DeleteFlg;
                menuAuthToSave.CreateDt = DateTime.Now;
                menuAuthToSave.UpdateDt = DateTime.Now;

                _context.Entry(menuAuthToSave).State = EntityState.Added;
                await _context.SaveChangesAsync();
            }
        }

        private async ValueTask<(bool sameDataExists, MsmMenuAuth? currentmenuAuth)> TryGetMenuAuthAsync(MsmMenuAuth menuAuth)
        {
            var targetMenuAuth = await _context.MsmMenuAuths
                .SingleOrDefaultAsync(msmMenuAuth =>
                    msmMenuAuth.SpecifyKind == menuAuth.SpecifyKind
                    && msmMenuAuth.UseCd == menuAuth.UseCd
                    && msmMenuAuth.MenuCd == menuAuth.MenuCd);

            return (targetMenuAuth is not null, targetMenuAuth);
        }

        public async ValueTask DeleteAsync(List<MsmMenuAuth> menuAuthList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var menuAuth in menuAuthList)
            {
                await DeleteAsync(menuAuth);
            }
        }

        private async ValueTask DeleteAsync(MsmMenuAuth menuAuth)
        {
            var result = await TryGetMenuAuthDeleteAsync(menuAuth);

            if (result.sameDataExists)
            {
                result.currentmenuAuth.DeleteFlg = 1;
                result.currentmenuAuth.LastUpdatedByCd = menuAuth.LastUpdatedByCd;
                result.currentmenuAuth.UpdateDt = DateTime.Now;

                _context.Entry(result.currentmenuAuth).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
        }

        private async ValueTask<(bool sameDataExists, MsmMenuAuth? currentmenuAuth)> TryGetMenuAuthDeleteAsync(MsmMenuAuth menuAuth)
        {
            var targetMenuAuth = await _context.MsmMenuAuths
                .SingleOrDefaultAsync(msmMenuAuth =>
                    msmMenuAuth.DeleteFlg == 0
                    && msmMenuAuth.SpecifyKind == menuAuth.SpecifyKind
                    && msmMenuAuth.UseCd == menuAuth.UseCd
                    && msmMenuAuth.MenuCd == menuAuth.MenuCd
                    && msmMenuAuth.UpdateDt == menuAuth.UpdateDt);

            return (targetMenuAuth is not null, targetMenuAuth);
        }

        private async ValueTask ValidateAsync(List<MenuAuthorityDataForGridView> selectedMenuAuthorityList, List<MsmMenuAuth> msmMenuAuthList)
        {
            if (!await _msmMenuAuthorityQueryService.HasSameMenuAuthAsync(selectedMenuAuthorityList.First().SpecifyKind, selectedMenuAuthorityList.First().UseCd))
                throw new InvalidOperationException("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
            else if (!await _msmMenuAuthorityQueryService.HasSameMenuAuthAsync(selectedMenuAuthorityList.First().SpecifyKind, selectedMenuAuthorityList.First().UseCd, selectedMenuAuthorityList.First().MenuCd))
                throw new InvalidOperationException("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");

            foreach (var msmMenuAuth in msmMenuAuthList)
            {
                if (msmMenuAuth.UpdateDt != null && !await _msmMenuAuthorityQueryService.HasSameMenuAuthAsync(selectedMenuAuthorityList.First().SpecifyKind, selectedMenuAuthorityList.First().UseCd, msmMenuAuth.MenuCd, msmMenuAuth.UpdateDt))
                    throw new InvalidOperationException("他のユーザにデータを更新された可能性があります。最新データを再取得してください。");
            }
        }
    }
}
