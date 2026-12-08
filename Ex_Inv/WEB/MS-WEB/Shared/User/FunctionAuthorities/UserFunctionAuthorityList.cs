using Microsoft.EntityFrameworkCore.Update.Internal;
using System.Collections;

namespace MS_WEB.Shared.User.FunctionAuthorities
{
    public class UserFunctionAuthorityList
    {
        private List<FunctionAuthority> _userFunctionAuthorities = new();
        public UserFunctionAuthorityList() { }
        public UserFunctionAuthorityList(IEnumerable<FunctionAuthority> userFunctionAuthorities)
        {
            _userFunctionAuthorities = userFunctionAuthorities.ToList();
        }

        private UserFunctionAuthorityList(UserFunctionAuthorityList userFunctionAuthorityList)
        {
            _userFunctionAuthorities = userFunctionAuthorityList.Items
                .Select(x => x with { })
                .ToList();
        }

        public FunctionAuthority? MsAuthority => Find(1);
        public FunctionAuthority? YpAuthority => Find(2);
        public FunctionAuthority? GateAuthority => Find(3);
        public FunctionAuthority? VpAuthority => Find(4);
        public FunctionAuthority? YoAuthority => Find(5);

        public void Add(FunctionAuthority userFunctionAuthority)
        {
            if (Has(userFunctionAuthority))
                Remove(userFunctionAuthority);

            _userFunctionAuthorities.Add(userFunctionAuthority);
        }

        public void Remove(FunctionAuthority userFunctionAuthority)
        {
            _userFunctionAuthorities
                .RemoveAll(x => x.FunctionCode == userFunctionAuthority.FunctionCode);
        }

        public void Remove(IEnumerable<FunctionAuthority> userFunctionAuthorities)
        {
            foreach (var userFunctionAuthority in userFunctionAuthorities)
                Remove(userFunctionAuthority);
        }

        public bool Has(FunctionAuthority userFunctionAuthority)
        {
            return _userFunctionAuthorities
                .Any(x => x.FunctionCode == userFunctionAuthority.FunctionCode);
        }

        public IReadOnlyList<FunctionAuthority> Items
            => _userFunctionAuthorities.OrderBy(x => x.FunctionCode).ToList();

        private FunctionAuthority? Find(int functionCode)
        {
            return _userFunctionAuthorities
                .SingleOrDefault(x => x.FunctionCode == functionCode);
        }

        public UserFunctionAuthorityList Clone()
            => new(this);
    }
}
