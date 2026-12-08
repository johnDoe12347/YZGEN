using MS_WEB.Shared.Extensions;
using MS_WEB.Shared.User.OperatorCodes;
using System.Security.Claims;

namespace MS_WEB.Shared.User
{
    public class ApplicationClaimList
    {
        private List<ApplicationClaim> _applicationClaims = new();

        public ApplicationClaimList() { }
        public ApplicationClaimList(IEnumerable<Claim> claims)
        {
            _applicationClaims = claims
                .Select(x => x.ConvertToApplicationClaim())
                .ToList();
        }

        private ApplicationClaimList(ApplicationClaimList applicationClaimList)
        {
            _applicationClaims = applicationClaimList.Items
                .Select(x => x with { })
                .ToList();
        }

        public void Add(ApplicationClaim applicationClaim)
        {
            if (Has(applicationClaim))
                Remove(applicationClaim);

            _applicationClaims.Add(applicationClaim);
        }

        public void Remove(ApplicationClaim applicationClaim)
        {
            _applicationClaims
                .RemoveAll(x => x.Type == applicationClaim.Type);
        }

        public bool Has(ApplicationClaim applicationClaim)
        {
            return _applicationClaims
                .Any(x => x.Type == applicationClaim.Type);
        }

        public ApplicationClaim? Find(Type type)
        {
            return _applicationClaims
                .SingleOrDefault(x => x.GetType() == type);
        }

        public IReadOnlyList<ApplicationClaim> Items
            => _applicationClaims;

        public ApplicationClaimList Clone()
            => new(this);
    }
}
