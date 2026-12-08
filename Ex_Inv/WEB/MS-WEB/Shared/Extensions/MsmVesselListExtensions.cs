using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmVesselListExtensions
    {
        public static MsmVessel FindByVesselCd(this List<MsmVessel> msmVessels, string vesselCd)
        {
            var ret = msmVessels
                .SingleOrDefault(x => x.VesselCd == vesselCd);
            if (ret == null) ret = new();
            return ret;
        }

        public static string? GetVesselNameEng(this List<MsmVessel> msmVessels, string? vesselCd)
        {
            return msmVessels
                .SingleOrDefault(x => x.VesselCd == vesselCd)
                ?.VesselNmEng;
        }

        public static string GetSelectedVesselColor(this List<MsmVessel> msmVessels, string vesselCd)
        {
            var selectVessel = msmVessels
                .SingleOrDefault(x => x.VesselCd == vesselCd);

            var textColor = string.IsNullOrWhiteSpace(selectVessel?.TextColor) ? DefaultColor.TextColor : selectVessel.TextColor;
            var backColor = string.IsNullOrWhiteSpace(selectVessel?.BackColor) ? DefaultColor.BackColor : selectVessel.BackColor;
            return $"color: {textColor}; background-color: {backColor};";
        }

        public static List<string> CreateVesselCdList(this List<MsmVessel> msmVessels)
        {
            return msmVessels
                .Select(x => x.VesselCd)
                .Distinct()
                .ToList();
        }

        public static string CreateBackColorAndTextColorForHtmlStyle(this List<MsmVessel> msmVessels, string vesselCd)
        {
            var vessel = msmVessels
                .SingleOrDefault(x => x.VesselCd == vesselCd);

            var textColor = string.IsNullOrWhiteSpace(vessel?.TextColor) ? DefaultColor.TextColor : vessel.TextColor;
            var backColor = string.IsNullOrWhiteSpace(vessel?.BackColor) ? DefaultColor.BackColor : vessel.BackColor;
            return $"color: {textColor}; background-color: {backColor};";
        }

        public static string FindVesselNmJpnByVesselCd(this List<MsmVessel> msmVessels, string vesselCd)
        {
            var vessel = msmVessels
                .SingleOrDefault(x => x.VesselCd == vesselCd);

            return vessel == null ? string.Empty : vessel.VesselNmJpn;
        }

        public static List<MsmVessel> FindOrderByVesselCd(this List<MsmVessel> msmVesselList)
        {
            return msmVesselList
                .Where(v => !string.IsNullOrWhiteSpace(v.VesselCd))
                .OrderBy(v => v.VesselCd)
                .ToList();
        }
    }
}
