using MS_WEB.Data;

namespace MS_WEB.Shared.Extensions
{
    public static class FindBerthCd
    {
        public static string GetBerthCdByContainerType(string containerType, MstPortschedule portschedule)
        {
            var gateId = containerType.StartsWith("R") ? portschedule?.ReeferGateId : portschedule?.NormalGateId;

            return gateId switch
            {
                1 => "A1",
                2 => "A2",
                3 => "A3",
                _ => ""
            };
        }

        public static string GetGateUserCd(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName) || userName.Length < 2)
                return string.Empty;

            var gateUserId = userName.Substring(0, 2).ToLowerInvariant();

            return gateUserId switch
            {
                "a1" => "A1",
                "a2" => "A2",
                "a3" => "A3",
                _ => ""
            };
        }
    }
}
