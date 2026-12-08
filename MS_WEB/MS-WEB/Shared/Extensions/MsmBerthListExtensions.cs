using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmBerthListExtensions
    {
        public static MsmBerth? FindByBerthCode(this List<MsmBerth> msmBerths, string berthCode)
            => msmBerths.SingleOrDefault(x => x.Name == berthCode);
    }
}
