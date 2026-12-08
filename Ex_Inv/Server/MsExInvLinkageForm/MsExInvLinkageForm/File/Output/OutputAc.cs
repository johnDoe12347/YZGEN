using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal class OutputAc
    {
        public OutputAcSt AcSt { get; set; } = new OutputAcSt();
        public OutputAcHd AcHd { get; set; } = new OutputAcHd();
        public OutputAcFl AcFl { get; set; } = new OutputAcFl();
        //private OutputAcSt _acSt;
        //private OutputAcHd _acHd;
        //private OutputAcFl _acFl;
        private const string _acEd = "DATAEND";
        private const string _acEd2 = "DATAENDD      ";

        public OutputAc()
        {

        }

        public List<string> ToLines()
        {
            var lines = new List<string>();
            lines.Add(AcSt.ToString());
            lines.Add(AcHd.ToString());
            lines.Add(AcFl.ToString());
            lines.Add(_acEd);
            lines.Add(_acEd2);
            return lines;
        }
    }
}
