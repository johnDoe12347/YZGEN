using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Cts
{
    /// <summary>
    /// 船社ID組合わせ情報（AA機能にて使用）
    /// </summary>
    public partial class CtsmVesselownerCombination
    {
        /// <summary>
        /// 船社ID
        /// </summary>
        public string VesselownerId { get; set; } = null!;
        /// <summary>
        /// 船社_枝番_ID
        /// </summary>
        public string VesselownerBranchId { get; set; } = null!;
        /// <summary>
        /// 更新日付
        /// </summary>
        public DateTime UpdateDt { get; set; }
    }
}
