using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmShippingLineListExtensions
    {
        public static MsmShippingLine? FindByShippingCd(this List<MsmShippingLine> msmShippingLines, string shippingCd)
        {
            var ret = msmShippingLines
                .Where(msmShippingLine => msmShippingLine.ShippingCd == shippingCd).SingleOrDefault();
            if (ret == null) ret = new();
            return ret;
        }

        public static string CreateBackColorAndTextColorForHtmlStyle(this List<MsmShippingLine> msmShippingLines, string shippingCd)
        {
            var shippingLine = msmShippingLines
                .SingleOrDefault(msmShippingLine => msmShippingLine.ShippingCd == shippingCd);

            var textColor = string.IsNullOrWhiteSpace(shippingLine?.TextColor) ? DefaultColor.TextColor : shippingLine.TextColor;
            var backColor = string.IsNullOrWhiteSpace(shippingLine?.BackColor) ? DefaultColor.BackColor : shippingLine.BackColor;

            return $"color: {textColor}; background-color: {backColor};";
        }

        public static string? FindShippingNmJpnByShippingCd(this List<MsmShippingLine> msmShippingLines, string shippingCd)
        {
            return msmShippingLines
                .SingleOrDefault(msmShippingLine => msmShippingLine.ShippingCd == shippingCd)
                ?.ShippingNmJpn;
        }

        public static string? FindShippingNmEngByShippingCd(this List<MsmShippingLine> msmShippingLines, string shippingCd)
        {
            if (shippingCd is null) return "";

            return msmShippingLines
                .SingleOrDefault(msmShippingLine => msmShippingLine.ShippingCd == shippingCd)
                ?.ShippingNmEng;
        }

        public static List<MsmShippingLine> FindOrderByShippingCd(this List<MsmShippingLine> shippingLineList)
        {
            return shippingLineList
                .Where(s => !string.IsNullOrWhiteSpace(s.ShippingCd))
                .OrderBy(s => s.ShippingCd)
                .ToList();
        }
    }
}