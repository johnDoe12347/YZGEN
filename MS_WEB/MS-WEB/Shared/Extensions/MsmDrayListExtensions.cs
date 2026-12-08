using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmDrayListExtensions
    {
        public static string FindByDrayCd(this List<MsmDray> drayList, string drayCd)
        {
            return drayList
                .FirstOrDefault(x => x.DrayCd == drayCd)?.DrayNmJpn;
        }
    }
}
