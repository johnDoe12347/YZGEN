using Microsoft.AspNetCore.Identity;
using MS_WEB.Shared.User;
using MS_WEB.Shared.User.FunctionAuthorities;
using MS_WEB.Shared.User.OperatorCodes;
using MS_WEB.Shared.User.Groups;
using MS_WEB.Pages.AppPageInterfaces;

namespace MS_WEB.Data
{
    public class User
    {
        public User() { }
        public User(
            IdentityUser identityUser,
            ApplicationClaimList applicationClaims,
            UserFunctionAuthorityList functionAuthotities)
        {
            _name = identityUser.UserName;
            ApplicationClaims = applicationClaims;
            FunctionAuthorities = functionAuthotities;
        }

        private User(User user)
        {
            _name = user._name;
            ApplicationClaims = user.ApplicationClaims.Clone();
            FunctionAuthorities = user.FunctionAuthorities.Clone();
        }

        public bool IsOperationCenter()
        {
            return OperatorCode.Value == "OPE";
        }

        public static bool IsOperationCenter(string operatorCd)
        {
            return operatorCd == "OPE";
        }

        public bool IsGateCenter()
        {
            return OperatorCode.Value == "NA";
        }

        public static bool IsGateCenter(string operatorCd)
        {
            return operatorCd == "NA";
        }

        public bool IsTestUser()
        {
            return OperatorCode.Value == "TEST";
        }

        public static bool IsTestUser(string operatorCd)
        {
            return operatorCd == "TEST";
        }

        public bool CanQueryAcrossOperators()
        {
            return IsOperationCenter()
                || IsGateCenter()
                || IsTestUser();
        }

        public bool CannotQueryAcrossOperators()
            => !CanQueryAcrossOperators();

        public static bool CanQueryAcrossOperators(string operatorCd)
        {
            return IsOperationCenter(operatorCd)
                || IsGateCenter(operatorCd)
                || IsTestUser(operatorCd);
        }

        public static bool CannotQueryAcrossOperators(string operatorCd)
            => !CanQueryAcrossOperators(operatorCd);

        public string Name
        {
            get => string.IsNullOrWhiteSpace(_name) ? "" : _name;
            set => _name = value;
        }
        private string _name = "";
        public Group Group
        {
            get
            {
                var group = ApplicationClaims.Find(typeof(Group)) ?? Group.None;
                return (Group)group;
            }
            set => ApplicationClaims.Add(value);
        }
        public OperatorCode OperatorCode
        {
            get
            {
                var operatorCode = ApplicationClaims.Find(typeof(OperatorCode)) ?? OperatorCode.None;
                return (OperatorCode)operatorCode;
            }
            set => ApplicationClaims.Add(value);
        }
        public ApplicationClaimList ApplicationClaims = new();
        public UserFunctionAuthorityList FunctionAuthorities = new();

        public bool IsAdministrator(IAppPage appPage)
        {
            switch (appPage.FunctionCode)
            {
                case FunctionCode code when code == FunctionCode.Ms:
                    return IsMsAdministrator;
                case FunctionCode code when code == FunctionCode.Yp:
                    return IsYpAdministrator;
                case FunctionCode code when code == FunctionCode.Gate:
                    return IsGateAdministrator;
                case FunctionCode code when code == FunctionCode.Vp:
                    return IsVpAdministrator;
                case FunctionCode code when code == FunctionCode.Yo:
                    return IsYoAdministrator;
                default:
                    return false;
            };
        }

        public bool IsMsAdministrator
            => FunctionAuthorities?.MsAuthority?.IsAdministrator ?? false;
        public bool IsYpAdministrator
            => FunctionAuthorities?.YpAuthority?.IsAdministrator ?? false;
        public bool IsGateAdministrator
            => FunctionAuthorities?.GateAuthority?.IsAdministrator ?? false;
        public bool IsVpAdministrator
            => FunctionAuthorities?.VpAuthority?.IsAdministrator ?? false;
        public bool IsYoAdministrator
            => FunctionAuthorities?.YoAuthority?.IsAdministrator ?? false;


        public User Clone()
            => new(this);
    }

    public class NewUser : User
    {
        public string Password { get; set; } = "";
    }


}
