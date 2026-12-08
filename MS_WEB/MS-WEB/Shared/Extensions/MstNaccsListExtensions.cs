using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MstNaccsListExtensions
    {
        public static MstNacc? FetchNaccsErrorCdAsync(this List<MstNacc> mstNaccsList, MstContainer container)
        {
            return mstNaccsList
                .Where(c =>
                    c.PortScheduleId == container.PortScheduleId
                    && c.ContainerInfoId == container.ContainerInfoId)
                .FirstOrDefault();
        }
    }
}
