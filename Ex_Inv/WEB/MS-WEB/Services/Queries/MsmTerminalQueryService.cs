using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmTerminalQueryService : IMsmTerminalQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmTerminalQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmTerminal>> FetchAllAsync()
        {
            return await _context.MsmTerminals
                .AsNoTracking()
                .Where(msmTerminal => msmTerminal.DeleteFlg == 0)
                .OrderBy(msmTerminal => msmTerminal.TerminalCd)
                .ToListAsync();
        }

        public async ValueTask<List<MsmTerminal>> FetchByOperatorCdAsync(string operatorCd)
        {
            var ownerShipFlg = 1;
            return await _context.MsmTerminals
                .AsNoTracking()
                .Where(msmOperator =>
                    msmOperator.DeleteFlg == 0
                    && msmOperator.OperatorCd == operatorCd
                    && msmOperator.OwnershipFlg == ownerShipFlg)
                .ToListAsync();
        }

        public async ValueTask<List<MsmTerminal>> FetchAllTerminalsAsync()
        {
            return await _context.MsmTerminals
                .AsNoTracking()
                .Where(msmTerminal => msmTerminal.DeleteFlg == 0)
                .OrderBy(msmTerminal => msmTerminal.TerminalCd)
                .ToListAsync();
        }

        public async ValueTask<MsmTerminal?> FetchByTerminalCdAsync(string terminalCd)
        {
            return await _context.MsmTerminals
                .AsNoTracking()
                .SingleOrDefaultAsync(msmTerminal =>
                    msmTerminal.DeleteFlg == 0
                    && msmTerminal.TerminalCd == terminalCd);
        }

        public async ValueTask<bool> HasSameTerminalCdAlreadyExist(string terminalCd)
        {
            return await _context.MsmTerminals
                .AsNoTracking()
                .AnyAsync(msmTerminal =>
                    msmTerminal.DeleteFlg == 0
                    && msmTerminal.TerminalCd == terminalCd);
        }

        public async ValueTask<List<MsmTerminal>> FetchOwnershipTerminalsAsync()
        {
            //※自社ターミナル条件 MSM_TERMINALS.OWNERSHIP_FLG = 1
            return await _context.MsmTerminals
                .AsNoTracking()
                .Where(msmTerminal => 
                    msmTerminal.DeleteFlg == 0
                    && msmTerminal.OwnershipFlg == 1)
                .ToListAsync();
        }

        public async ValueTask<List<string>> FetchTerminalCdByIsInManageAreaAsync()
        {
            return await _context.MsmTerminals
                .AsNoTracking()
                .Where(msmTerminal =>
                    msmTerminal.DeleteFlg == 0
                    && msmTerminal.IsInManagedArea == true)
                .Select(msmTerminal => msmTerminal.TerminalCd)
                .ToListAsync();
        }
    }
}