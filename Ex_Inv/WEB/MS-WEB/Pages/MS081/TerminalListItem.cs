using MS_WEB.Data;

namespace MS_WEB.Pages.MS081
{
    public class TerminalListItem : MsmTerminal
    {
        public MsmCommon OwnershipFlgData { get; set; } = new();
        public MsmCommon BondedAreaKindData { get; set; } = new();
        public string OwnershipFlgNm => OwnershipFlgData.Value1 ?? string.Empty;
        public string TerminalTypeNm => BondedAreaKindData.Value1 ?? string.Empty;
        public TerminalListItem()
        {

        }
        public TerminalListItem(MsmTerminal msmTerminal)
        {
            TerminalCd = msmTerminal.TerminalCd;
            TerminalNmEng = msmTerminal.TerminalNmEng;
            TerminalNmJpn = msmTerminal.TerminalNmJpn;
            TerminalType = msmTerminal.TerminalType;
            OperatorCd = msmTerminal.OperatorCd;
            BondedAreaCd = msmTerminal.BondedAreaCd;
            OwnershipFlg = msmTerminal.OwnershipFlg;
            PortCode = msmTerminal.PortCode;
            IsInManagedArea = msmTerminal.IsInManagedArea.GetValueOrDefault();
            DeleteFlg = msmTerminal.DeleteFlg;
            LastUpdatedByCd = msmTerminal.LastUpdatedByCd;
            CreateDt = msmTerminal.CreateDt;
            UpdateDt = msmTerminal.UpdateDt;
        }
        public bool TrySetOwnershipFlgDataFrom(IEnumerable<MsmCommon> ownershipFlgs)
        {
            if (ownershipFlgs.Any(o => o.CommonCd == OwnershipFlg?.ToString()))
            {
                OwnershipFlgData = ownershipFlgs.First(o => o.CommonCd == OwnershipFlg?.ToString());
                return true;
            }
            return false;
        }
        public bool TrySetBondedAreaKindDataFrom(IEnumerable<MsmCommon> bondedAreaKinds)
        {
            if (bondedAreaKinds.Any(o => o.CommonCd == TerminalType?.ToString()))
            {
                BondedAreaKindData = bondedAreaKinds.First(o => o.CommonCd == TerminalType?.ToString());
                return true;
            }
            return false;
        }
    }
}
