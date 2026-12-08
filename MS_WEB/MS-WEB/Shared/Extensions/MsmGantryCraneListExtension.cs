using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmGantryCraneListExtension
    {
        public static string FindById(this List<MsmGantryCrane> msmGantryCranes, int id)
        {
            return msmGantryCranes
                .SingleOrDefault(msmGantryCrane => msmGantryCrane.Id == id)
                .Code;
        }
    }
}
