using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    public class DbTableBase
    {
        #region -- Methods --
        internal virtual string GetAllColumns(int mode = 0)
        {
            log4net.ILog log = log4net.LogManager.GetLogger("DBLogger");
            log.Warn("DbTableBase.GetAllColumns()がオーバーライドされていません。");
            return "*";
        }
        internal virtual string GetAllColumnValues(int mode = 0)
        {
            log4net.ILog log = log4net.LogManager.GetLogger("DBLogger");
            log.Warn("DbTableBase.GetAllColumnValues()がオーバーライドされていません。");
            return "*";
        }
        internal virtual string GetWhereKey()
        {
            log4net.ILog log = log4net.LogManager.GetLogger("DBLogger");
            log.Warn("DbTableBase.GetWhereKey()がオーバーライドされていません。");
            return "*";
        }
        #endregion
    }
}
