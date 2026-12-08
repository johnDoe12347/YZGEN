using System;
using System.Collections.Generic;

namespace MS_WEB.Data.Link
{
    public partial class CstosvOrgnlContractor
    {
        public string OrgnlContractorCd { get; set; } = null!;
        public string ContractorNm { get; set; } = null!;
        public string ContractorShrtNm { get; set; } = null!;
        public DateTime? UpdateDt { get; set; }
    }
}
