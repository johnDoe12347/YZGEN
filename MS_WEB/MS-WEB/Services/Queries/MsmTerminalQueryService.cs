using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmTerminalQueryService : IMsmTerminalQueryService
    {
        private readonly AomiMsContext _context;

        public MsmTerminalQueryService(AomiMsContext context)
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

        public async ValueTask<List<MsmTerminal>> FetchForPermissionContainerAsync(string operatorCd)
        {
            var terminals = _context.MsmTerminals
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0);

            if (User.CannotQueryAcrossOperators(operatorCd))
                terminals = terminals.Where(terminal => terminal.OperatorCd == operatorCd);

            return await terminals.ToListAsync();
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
    }
}
