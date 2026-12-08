using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmContainerDbSetExtensions
    {
        public static async ValueTask<bool> HasAsync(this DbSet<MsmContainer> containers, MsmContainer container)
        {
            return await containers
                .AnyAsync(master => master.ContainerNo == container.ContainerNo); ;
        }

        public static async ValueTask<bool> HasAsync(this DbSet<MsmContainer> containers, MstContainer container)
        {
            return await containers
                .AnyAsync(master => master.ContainerNo == container.ContainerNo); ;
        }
    }
}
