using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MsmTerminalCommandService : IMsmTerminalCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MsmTerminalCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MsmTerminal msmTerminal)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetTerminalAsync(msmTerminal);

            if (result.sameDataExists)
                await UpdateAsync(result.currentTerminal, msmTerminal);
            else
                await CreateAsync(msmTerminal);
        }

        public async ValueTask DeleteAsync(IEnumerable<MsmTerminal> msmTerminals)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var terminal in msmTerminals)
                await DeleteAsync(terminal);
        }

        private async ValueTask DeleteAsync(MsmTerminal terminal)
        {
            var result = await TryGetTerminalAsync(terminal);

            if (result.sameDataExists)
            {
                result.currentTerminal.DeleteFlg = 1;
                result.currentTerminal.LastUpdatedByCd = terminal.LastUpdatedByCd;
                result.currentTerminal.UpdateDt = DateTime.Now;
                _context.Entry(result.currentTerminal).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
        }

        private async ValueTask<(bool sameDataExists, MsmTerminal? currentTerminal)> TryGetTerminalAsync(MsmTerminal terminal)
        {
            var targetTerminal = await _context.MsmTerminals.FindAsync(terminal.TerminalCd);
            return (targetTerminal is not null, targetTerminal);
        }

        private async ValueTask UpdateAsync(MsmTerminal currentMsmTerminal, MsmTerminal editedTerminal)
        {
            if (currentMsmTerminal.DeleteFlg == 1)
                currentMsmTerminal.DeleteFlg = 0;

            currentMsmTerminal.TerminalNmEng = editedTerminal.TerminalNmEng;
            currentMsmTerminal.TerminalNmJpn = editedTerminal.TerminalNmJpn;
            currentMsmTerminal.TerminalType = editedTerminal.TerminalType;
            currentMsmTerminal.OperatorCd = editedTerminal.OperatorCd;
            currentMsmTerminal.BondedAreaCd = editedTerminal.BondedAreaCd;
            currentMsmTerminal.OwnershipFlg = editedTerminal.OwnershipFlg;
            currentMsmTerminal.PortCode = editedTerminal.PortCode;
            currentMsmTerminal.IsInManagedArea = editedTerminal.IsInManagedArea;
            currentMsmTerminal.LastUpdatedByCd = editedTerminal.LastUpdatedByCd;
            currentMsmTerminal.UpdateDt = DateTime.Now;

            _context.Entry(currentMsmTerminal).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask CreateAsync(MsmTerminal msmTerminal)
        {
            msmTerminal.DeleteFlg = 0;
            msmTerminal.CreateDt = DateTime.Now;

            _context.Entry(msmTerminal).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }
    }
}
