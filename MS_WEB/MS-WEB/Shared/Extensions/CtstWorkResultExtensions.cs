using MS_WEB.Data.Cts;

namespace MS_WEB.Shared.Extensions
{
    public static class CtstWorkResultExtensions
    {
        public static int FindCountByContainerNo(this List<CtstWorkResult> ctstWorkResultsList, List<string> containerNo)
        {
            return ctstWorkResultsList
                .Count(c => containerNo.Contains(c.ContainerNo?.Trim()));
        }
    }
}