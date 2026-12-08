using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class YotYardListExtensions
    {
        public static List<int?> FindByYardBlockId(this List<YotYard> yotYardList, string yardBlockId)
        {
            return yotYardList
                .Where(c =>
                    c.YardBlockId == yardBlockId)
                .Select(c => c.ContainerInfoId)
                .ToList();
        }
    }
}
