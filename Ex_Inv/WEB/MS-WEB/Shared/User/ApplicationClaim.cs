using System.Security.Claims;

namespace MS_WEB.Shared.User
{
    public record ApplicationClaim
    {
        public ApplicationClaim(string type, string value)
        {
            Type = type;
            Value = value;
        }

        public ApplicationClaim(Claim claim)
        {
            Type = claim.Type;
            Value = claim.Value;
        }

        public string Type { get; init; }
        public string Value { get; init; }
        public static ApplicationClaim Invalid { get; } = new("", "");

        public Claim ToClaim() => new Claim(Type, Value);
    }
}
