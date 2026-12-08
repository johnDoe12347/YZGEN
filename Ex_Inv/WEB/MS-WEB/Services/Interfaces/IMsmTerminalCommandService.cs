using MS_WEB.Data;

namespace MS_WEB.Services.Interfaces
{
    public interface IMsmTerminalCommandService
    {
        public ValueTask SaveAsync(MsmTerminal msmTerminal);
        public ValueTask DeleteAsync(IEnumerable<MsmTerminal> msmTerminals);
    }
}
