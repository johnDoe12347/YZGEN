using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.CommandServices
{
    public class MsmOperatorCommandService : IMsmOperatorCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MsmOperatorCommandService(
            IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MsmOperator msmOperator, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetOperatorAsync(msmOperator);
            if (result.sameDataExists)
                await UpdateAsync(result.currentMsmOperator, msmOperator, userName);
            else
                await CreateAsync(msmOperator, userName);
        }

        private async ValueTask CreateAsync(MsmOperator createdMsmOperator, string userName)
        {
            MsmOperator currentMsmOperator = new();
            currentMsmOperator.OperatorCd = createdMsmOperator.OperatorCd;
            currentMsmOperator.OperatorNmEng = createdMsmOperator.OperatorNmEng;
            currentMsmOperator.OperatorNmJpn = createdMsmOperator.OperatorNmJpn;
            currentMsmOperator.OperatorRnEng = createdMsmOperator.OperatorRnEng;
            currentMsmOperator.Address = createdMsmOperator.Address;
            currentMsmOperator.DeleteFlg = 0;
            currentMsmOperator.CreateDt = DateTime.Now;
            currentMsmOperator.LastUpdatedByCd = userName;


            _context.Entry(currentMsmOperator).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MsmOperator currentMsmOperator, MsmOperator editedMsmOperator, string userName)
        {
            currentMsmOperator.OperatorNmEng = editedMsmOperator.OperatorNmEng;
            currentMsmOperator.OperatorNmJpn = editedMsmOperator.OperatorNmJpn;
            currentMsmOperator.OperatorRnEng = editedMsmOperator.OperatorRnEng;
            currentMsmOperator.Address = editedMsmOperator.Address;
            currentMsmOperator.UpdateDt = DateTime.Now;
            currentMsmOperator.LastUpdatedByCd = userName;
            currentMsmOperator.DeleteFlg = 0;

            _context.Entry(currentMsmOperator).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmOperator? currentMsmOperator)> TryGetOperatorAsync(MsmOperator msmOperator)
        {
            var targetOperator = await _context.MsmOperators.FindAsync(msmOperator.OperatorCd);
            return (targetOperator is not null, targetOperator);
        }

        public async ValueTask DeleteAsync(List<MsmOperator> operatorList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var msmOperator in operatorList)
                await ExecuteDeleteAsync(msmOperator);
        }

        private async ValueTask DeleteAsync(MsmOperator msmOperator)
        {
            await ExecuteDeleteAsync(msmOperator);
        }

        private async ValueTask ExecuteDeleteAsync(MsmOperator msmOperator)
        {
            var result = await TryGetOperatorAsync(msmOperator);
            if (!result.sameDataExists)
                return;

            result.currentMsmOperator.DeleteFlg = 1;
            result.currentMsmOperator.LastUpdatedByCd = msmOperator.LastUpdatedByCd;
            result.currentMsmOperator.UpdateDt = DateTime.Now;

            _context.Entry(result.currentMsmOperator).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}