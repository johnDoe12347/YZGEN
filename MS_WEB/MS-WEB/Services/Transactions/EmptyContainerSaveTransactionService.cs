using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class EmptyContainerSaveTransactionService : IEmptyContainerSaveTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public EmptyContainerSaveTransactionService(
            IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveEmptyContainerAsync(MstContainer mstContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            await SaveMstContainerAsync(mstContainer);
            await SavePermissionAsync(mstContainer);
        }

        public async ValueTask SaveMstContainerAsync(MstContainer mstContainer)
        {
            _context = await _factory.CreateDbContextAsync();
            _context.Entry(mstContainer).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        public async ValueTask SavePermissionAsync(MstContainer mstContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            MstPermission mstPermission = new MstPermission();
            mstPermission.ContainerInfoId = mstContainer.ContainerInfoId;
            mstPermission.ContainerNo = mstContainer.ContainerNo;
            mstPermission.GateInDate = DateTime.Now;
            mstPermission.DeleteFlg = 0;
            mstPermission.CreateDt = DateTime.Now;

            _context.Entry(mstPermission).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }
    }
}
