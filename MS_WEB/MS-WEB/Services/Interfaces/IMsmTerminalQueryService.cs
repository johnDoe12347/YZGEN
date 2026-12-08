using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmTerminalQueryService
    {
        public ValueTask<List<MsmTerminal>> FetchAllAsync();
        public ValueTask<List<MsmTerminal>> FetchByOperatorCdAsync(string operatorCd);
        public ValueTask<List<MsmTerminal>> FetchForPermissionContainerAsync(string operatorCd);
        public ValueTask<List<MsmTerminal>> FetchAllTerminalsAsync();
        public ValueTask<MsmTerminal?> FetchByTerminalCdAsync(string terminalCd);
        public ValueTask<bool> HasSameTerminalCdAlreadyExist(string terminalCd);
        public ValueTask<List<MsmTerminal>> FetchOwnershipTerminalsAsync();
    }
}
