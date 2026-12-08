using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmPortListExtensions
    {
        public static MsmPort? FindByPortCd(this List<MsmPort> msmPorts, string portCd)
        {
            var ret = msmPorts
                .SingleOrDefault(x => x.PortCd == portCd);
            if (ret == null) ret = new();
            return ret;
        }

        public static bool HasMsmPort(this List<MsmPort> msmPorts, string portCd)
        {
            var msmPort = msmPorts.SingleOrDefault(x => x.PortCd == portCd);
                
            return msmPort is not null;
        }
    }
}
