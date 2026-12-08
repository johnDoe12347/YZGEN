using MS_WEB.Data;

namespace MS_WEB.Shared.CommonWrappers
{
    public class UserGroup
    {
        private MsmCommon _msmCommon;

        public UserGroup(MsmCommon msmCommon)
        {
            _msmCommon = msmCommon;
        }

        public string Code => _msmCommon.CommonCd;
        public string? Name => _msmCommon.Value1;

    }
}
