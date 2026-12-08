using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExInvDataConvertTool
{
    public class DbTableBase
    {
        #region -- Methods --
        internal virtual string GetAllColumns(int mode = 0)
        {
            return "*";
        }
        internal virtual string GetAllColumnValues(int mode = 0)
        {
            return "*";
        }
        internal virtual string GetWhereKey()
        {
            return "*";
        }
        #endregion
    }
}
