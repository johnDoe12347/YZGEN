using System.Security.Claims;

namespace MS_WEB.Shared.User.Groups
{
    public record Group : ApplicationClaim
    {
        public Group(Claim claim) : base(claim) { }
        public Group(string name) : base(nameof(Group), name) { }
        public string Code => Value;
        public static Group None { get; } = new("");
    }
}
