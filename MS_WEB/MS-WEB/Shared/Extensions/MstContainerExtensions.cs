using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MstContainerExtensions
    {
        public static bool MatchesContainerNumber(this MstContainer? container, string containerNumber)
            => container?.ContainerNo == containerNumber;

        public static bool ContainsBlId(this MstContainer? container, int blId)
        {
            if (container == null) return false;
            return container.Bls.Any(bl => bl.BlId == blId);
        }

        public static bool ContainsBlIds(this MstContainer? container, List<string> blIdList)
        {
            if (container == null) return false;
            return container.Bls.Any(bl => blIdList.Contains(bl.BlId.ToString()));
        }

        public static bool IsDry(this MstContainer container)
            => container.ContainerType == "GP";
        public static bool IsDryHigh(this MstContainer container)
            => container.ContainerType == "HC";

        public static bool IsReeferAsDry(this MstContainer container)
            => container.AsDryFlg == 1 && container.ContainerType == "RF";
        public static bool IsReeferHighAsDry(this MstContainer container)
            => container.AsDryFlg == 1 && container.ContainerType == "RQ";

        public static bool IsTank(this MstContainer container)
            => container.ContainerType == "TK";
        public static bool IsTankHigh(this MstContainer container)
            => container.ContainerType == "TH";

        public static bool IsInCageOpenTop(this MstContainer container)
            => container.OverSizeFlg != 1 && container.ContainerType == "OT";
        public static bool IsInCageOpenTopHigh(this MstContainer container)
            => container.OverSizeFlg != 1 && container.ContainerType == "OQ";

        public static bool IsInCageFlatRack(this MstContainer container)
            => container.OverSizeFlg != 1 && container.ContainerType == "FR";

        public static bool IsPlatform(this MstContainer container)
            => container.ContainerType == "PL";

        public static bool IsHanger(this MstContainer container)
            => container.ContainerType == "HG";

        public static bool IsOther(this MstContainer container)
            => container.ContainerType == "XX";
    }
}
