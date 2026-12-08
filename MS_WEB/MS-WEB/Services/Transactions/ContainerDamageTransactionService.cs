using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class ContainerDamageTransactionService : IContainerDamageTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public ContainerDamageTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MstContainerDamage mstContainerDamage, List<MstContainerDamageDetail> mstContainerDamageDetailList)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await SaveMstContainerDamage(mstContainerDamage);
                await SaveMstContainerDamageDetail(mstContainerDamageDetailList, mstContainerDamage.Id);
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async ValueTask UpdateAsync(MstContainerDamage mstContainerDamage, List<MstContainerDamageDetail> mstContainerDamageDetailList, MstContainerDamage mstOriginalContainerDamage)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await UpdateMstContainerDamage(mstOriginalContainerDamage);
                await SaveMstContainerDamage(mstContainerDamage);
                await SaveMstContainerDamageDetail(mstContainerDamageDetailList, mstContainerDamage.Id);
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask SaveMstContainerDamage(MstContainerDamage mstContainerDamage)
        {
            _context.Entry(mstContainerDamage).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask SaveMstContainerDamageDetail(List<MstContainerDamageDetail> mstContainerDamageDetailList, int containerDamageId)
        {
            foreach (var containerDamageDetial in mstContainerDamageDetailList)
            {
                containerDamageDetial.ContainerDamageId = containerDamageId;
                _context.Entry(containerDamageDetial).State = EntityState.Added;
            }

            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateMstContainerDamage(MstContainerDamage mstOriginalContainerDamage)
        {
            _context.Entry(mstOriginalContainerDamage).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async ValueTask UpdateForDeletedBookingContainer(MstContainerDamage mstContainerDamage, List<MstContainerDamageDetail> mstContainerDamageDetailList)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await UpdateMstContainerDamage(mstContainerDamage);
                await UpdateMstContainerDamageDetail(mstContainerDamageDetailList, mstContainerDamage.Id);
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask UpdateMstContainerDamageDetail(List<MstContainerDamageDetail> mstContainerDamageDetailList, int containerDamageId)
        {
            foreach (var containerDamageDetial in mstContainerDamageDetailList)
            {
                containerDamageDetial.ContainerDamageId = containerDamageId;
                _context.Entry(containerDamageDetial).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }
    }
}
