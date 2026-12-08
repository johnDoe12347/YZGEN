using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal static class IntExtension
    {
        static internal string ToSqlStr(this int? target)
        {
            if (target == null)
            {
                return "null";
            }
            else if (target == 0)
            {
                return "null";
            }

            return target.ToString();
        }

    }
}
