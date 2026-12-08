using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmTerminalListExtensions
    {
        public static string? FindTerminalNmJpnByTerminalCd(this List<MsmTerminal> msmTerminalList, string terminalCd)
        {
            var terminal = msmTerminalList.FirstOrDefault(msmTerminal => msmTerminal.TerminalCd == terminalCd);
            return terminal?.TerminalNmJpn;
        }

        public static MsmTerminal? FindByTerminalCd(this List<MsmTerminal> msmTerminalList, string terminalCd)
        {
            return msmTerminalList.Where(msmTerminal => msmTerminal.TerminalCd == terminalCd).FirstOrDefault();
        }

        public static List<MsmTerminal> FindPickupPlace(this List<MsmTerminal> msmTerminalList)
        {
            //本当は2であるべきだが、外部インベントリシステムでは拠点コードにバンプールの識別が無い
            var terminalType = 1;

            return msmTerminalList
                .Where(t => t.TerminalType == terminalType)
                .ToList();
        }

        public static List<MsmTerminal> FindReturnPlace(this List<MsmTerminal> msmTerminalList)
        {
            var terminalType = 1;

            return msmTerminalList
                .Where(t => t.TerminalType == terminalType)
                .ToList();
        }

        public static bool MatchesTerminalCode(this List<MsmTerminal> msmTerminalList, string terminalCode)
        {
            return msmTerminalList.Any(terminal => terminal.TerminalCd == terminalCode);
        }

        public static string FindTerminalNmJpnByTerminalTypeAndCd(this List<MsmTerminal> msmTerminalList, int terminalType, string terminalCode)
        {
            return msmTerminalList
                .FirstOrDefault(t =>
                    t.TerminalType == terminalType
                    && t.TerminalCd == terminalCode)
                ?.TerminalNmJpn;
        }

        public static string? FindByTerminalCdAndOperatorCd(this List<MsmTerminal> msmTerminalList, string terminalCd, string operatorCd)
        {
            return msmTerminalList
               .FirstOrDefault(t =>
                   t.TerminalCd == terminalCd
                   && t.OperatorCd == operatorCd)
               ?.TerminalNmJpn;
        }
    }
}
