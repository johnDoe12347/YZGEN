using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmOperatorListExtensions
    {
        public static string? FindOperatorNmJpnByOperatorCd(this List<MsmOperator> msmOperators, string operatorCd)
        {
            return msmOperators
                .SingleOrDefault(msmOperator => msmOperator.OperatorCd == operatorCd)
                ?.OperatorNmJpn;
        }

        public static MsmOperator? FindOperatorByOperatorCd(this List<MsmOperator> msmOperators, string operatorCd)
        {
            return msmOperators
                .SingleOrDefault(msmOperator => msmOperator.OperatorCd == operatorCd);
        }

        public static string FindBondedAreaNameByOperatorCd(this List<MsmOperator> msmOperators, string operatorCd)
        {
            return msmOperators
                .SingleOrDefault(msmOperator => msmOperator.OperatorCd == operatorCd)
                ?.BondedAreaName
                ?? "青海公共埠頭";
        }
    }
}
