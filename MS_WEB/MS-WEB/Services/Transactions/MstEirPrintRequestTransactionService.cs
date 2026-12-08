using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class MstEirPrintRequestTransactionService : IMstEirPrintRequestTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private readonly IMsmDamageTypesQueryService _msmDamageTypesQueryService;
        private AomiMsContext _context;

        public MstEirPrintRequestTransactionService(IDbContextFactory<AomiMsContext> factory, IMsmDamageTypesQueryService msmDamageTypesQueryService)
        {
            _factory = factory;
            _msmDamageTypesQueryService = msmDamageTypesQueryService;
        }

        public async ValueTask SaveEirPrintRequestAsync(MstEirPrintRequest mstEirPrintRequest)
        {
            _context = await _factory.CreateDbContextAsync();

            _context.Entry(mstEirPrintRequest).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        public async ValueTask SaveEirAndDamageDetailAsync(MstEir mstEir, List<MstContainerDamageDetail> containerDamageDetailsList)
        {
            await SaveMstEir(mstEir);
            await SaveMstEirDamage(containerDamageDetailsList, mstEir.Id);
        }

        private async ValueTask SaveMstEir(MstEir mstEir)
        {
            _context = await _factory.CreateDbContextAsync();

            _context.Entry(mstEir).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask SaveMstEirDamage(List<MstContainerDamageDetail> containerDamageDetailsList, int eirId)
        {
            _context = await _factory.CreateDbContextAsync();
            var damageTypesList = await _msmDamageTypesQueryService.FetchAllAsync();

            MstEirDamage eirDamage = null;

            foreach (var item in containerDamageDetailsList)
            {
                eirDamage = new MstEirDamage();

                var damageType = damageTypesList.FirstOrDefault(d => d.Id == item.DamageTypeId);

                eirDamage.EirId = eirId;
                eirDamage.DamageTypeCode = damageType?.Code;
                eirDamage.DamageLabel = item.Label;
                eirDamage.DamageSurfaceCode = item.DamageSurfaceCode;
                eirDamage.XCoordinate = item.XCoordinate;
                eirDamage.YCoordinate = item.YCoordinate;
                eirDamage.Remarks = item.Remarks;
                eirDamage.IsDeleted = false;
                eirDamage.CreatedUser = item.LastUpdatedByCd;
                eirDamage.CreatedDt = DateTime.Now;

                _context.Entry(eirDamage).State = EntityState.Added;
            }

            await _context.SaveChangesAsync();
        }
    }
}
