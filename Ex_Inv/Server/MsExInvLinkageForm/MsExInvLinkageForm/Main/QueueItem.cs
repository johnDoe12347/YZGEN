using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal class QueueItem : IDisposable
    {
        #region -- Fields --
        /// <summary>
        /// 要求送信時間
        /// </summary>
        private DateTime? _requestTime;

        /// <summary>
        /// タイムアウト時間
        /// </summary>
        internal int Timeout { get; set; }

        #endregion

        #region -- Constructor --

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public QueueItem()
        {
        }
        #endregion

        #region -- Properties --

        /// <summary>
        /// ture:タイムアウトした
        /// </summary>
        internal bool IsTimeout
        {
            get
            {
                if (null == _requestTime)
                {
                    return false;
                }
                else if (Timeout <= 0)
                {
                    return false;
                }
                var t = DateTime.Now - (DateTime)_requestTime;
                if (t.TotalSeconds > Timeout)
                {
                    return true;
                }
                return false;
            }
        }
        #endregion

        #region IDisposable メンバ

        public void Dispose()
        {

        }

        #endregion
    }
}
