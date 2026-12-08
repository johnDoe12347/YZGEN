using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmForwarderListExtensions
    {
        public static MsmForwarder? FindByForwarderCode(this List<MsmForwarder> msmForwarders, string forwarderCode)
        {
            return msmForwarders.Where(msmForwarder => msmForwarder.ForwarderCd == forwarderCode).SingleOrDefault();
        }
    }
}
