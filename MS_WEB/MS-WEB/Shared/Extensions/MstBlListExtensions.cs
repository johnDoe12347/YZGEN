using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MstBlListExtensions
    {
        public static string FindByBlId(this List<MstBl> mstBlList, int? blId)
        {
            return mstBlList
                .FirstOrDefault(mstBl => mstBl.BlId == blId)
                ?.BlNo;
        }

        public static MstBl? FindByBlId(this List<MstBl> blList, int blId)
        {
            return blList
                .FirstOrDefault(bl => bl.BlId == blId);
        }

        public static List<string> FindBlIdList(this List<MstBl> mstBllist)
        {
            return mstBllist.Select(b => b.BlId.ToString()).ToList();
        }

        public static List<int?> FindPortscheduleIdList(this List<MstBl> mstBlList)
        {
            return mstBlList
                .Select(mstBl => mstBl.PortScheduleId)
                .ToList();
        }

        public static List<string>? FindShippingCdList(this List<MstBl> mstBlList)
        {
            return mstBlList
                .Select(mstBl => mstBl.ShippingCd)
                .Distinct()
                .ToList();
        }

        public static List<string> FindByShippingCd(this List<MstBl> mstBllist, string shippingCd)
        {
            return mstBllist
                .Where(b => b.ShippingCd == shippingCd)
                .Select(b => b.BlId.ToString())
                .ToList();
        }

        public static List<MstBl> FindBlListByShippingCd(this List<MstBl> mstBllist, string shippingCd)
        {
            return mstBllist
                .Where(b => b.ShippingCd == shippingCd)
                .ToList();
        }

        public static bool ContainsFullBl(this List<MstBl> bls)
            => bls.Any(bl => bl.IsFull);

        public static bool ContainsBls(this List<MstBl> mstBllist, List<MstBl> bls)
            => mstBllist.Any(mstbl => bls.Any(bl => bl.BlId == mstbl.BlId));

        public static MstBl FindByBlNoAndOperatorCd(this List<MstBl> mstBllist, string blNo, string operatorCd)
        {
            return mstBllist
                .Where(x =>
                    x.BlNo == blNo
                    && x.OperatorCd == operatorCd)
                .OrderByDescending(x => x.BlId)
                .FirstOrDefault();
        }

        public static List<int> CreateBlIdList(this List<MstBl> mstBlList)
        {
            return mstBlList
                .Select(mstBl => mstBl.BlId)
                .Distinct()
                .ToList();
        }

        public static List<MstBl> FindByBlNo(this List<MstBl> mstBlList,string blNo)
        {
            return mstBlList
                .Where(x => x.BlNo == blNo)
                .ToList();
        }

        public static List<string>? FindVesselCdList(this List<MstBl> mstBlList)
        {
            return mstBlList
                .Select(mstBl => mstBl.VesselCd)
                .Distinct()
                .ToList();
        }
    }
}
