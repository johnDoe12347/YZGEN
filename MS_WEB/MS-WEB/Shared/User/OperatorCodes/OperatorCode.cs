using System.Security.Claims;

namespace MS_WEB.Shared.User.OperatorCodes
{
    public record OperatorCode : ApplicationClaim
    {
        public OperatorCode(Claim claim) : base(claim) { }
        public OperatorCode(string value) : base(nameof(OperatorCode), value) { }
        public static OperatorCode None { get; } = new(nameof(None));
    }
}
