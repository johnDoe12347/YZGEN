using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal class OutputDl
    {
        public OutputDlSt DlSt { get; set; } = new OutputDlSt();
        public OutputDlHd DlHd { get; set; } = new OutputDlHd();
        public List<OutputDlFl> DlFls { get; set; } = new List<OutputDlFl>();
        private const string _dlEd = "DATAEND";
        private const string _dlEd2 = "DATAENDD      ";

        public OutputDl()
        {

        }

        public List<string> ToLines()
        {
            var lines = new List<string>();
            lines.Add(DlSt.ToString());
            lines.Add(DlHd.ToString());
            foreach (var fl in DlFls)
            {
                lines.Add(fl.DlFl1.ToString());
                foreach (var fl2 in fl.DlFl2s)
                {
                    lines.Add(fl2.ToString());
                }
            }
            lines.Add(_dlEd);
            lines.Add(_dlEd2);
            return lines;
        }
    }

    internal class OutputDlFl
    {
        public OutputDlFl1 DlFl1 { get; set; } = new OutputDlFl1();
        public List< OutputDlFl2> DlFl2s { get; set; } = new List<OutputDlFl2>();
    }
}
