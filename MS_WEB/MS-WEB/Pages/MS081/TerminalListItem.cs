using MS_WEB.Data;

namespace MS_WEB.Pages.MS081
{
    public class TerminalListItem : MsmTerminal
    {
        public TerminalListItem() { }

        public TerminalListItem(MsmTerminal msmTerminal)
        {
            Id = msmTerminal.Id;
            TerminalCd = msmTerminal.TerminalCd;
            TerminalNmEng = msmTerminal.TerminalNmEng;
            TerminalNmJpn = msmTerminal.TerminalNmJpn;
            TerminalType = msmTerminal.TerminalType;
            OperatorCd = msmTerminal.OperatorCd;
            BondedAreaCd = msmTerminal.BondedAreaCd;
            OwnershipFlg = msmTerminal.OwnershipFlg;
            PortCode = msmTerminal.PortCode;
            IsReturnPlace = msmTerminal.IsReturnPlace.GetValueOrDefault();
            DeleteFlg = msmTerminal.DeleteFlg;
            LastUpdatedByCd = msmTerminal.LastUpdatedByCd;
            CreateDt = msmTerminal.CreateDt;
            UpdateDt = msmTerminal.UpdateDt;
        }
    }
}
