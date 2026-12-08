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
    }
}
