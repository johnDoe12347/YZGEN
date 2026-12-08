using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    /// <summary>
    /// SAS0910_積荷目録状況照会情報(コンテナ主要項目一覧)(H照会)
    /// </summary>
    internal class NaccsImiSas091 : NaccsRcvBase
    {
        private string _callSign = "";
        private string _pod = "";
        private string _podBranchNo = "";
        private string _shippingCd = "";
        private string _voyageNo = "";
        private string _eta = "";

        public string CallSign { get { return _callSign; } set { _callSign = value; } }
        public string Pod { get { return _pod; } set { _pod = value; } }
        public string PodBranchNo { get { return _podBranchNo; } set { _podBranchNo = value; } }
        public string ShippingCd { get { return _shippingCd; } set { _shippingCd = value; } }
        public string VoyageNo { get { return _voyageNo; } set { _voyageNo = value; } }
        public string Eta { get { return _eta; } set { _eta = value; } }
        public List<CntrInfo> Cntrs { get { return _cntrs; } }

        private List<CntrInfo> _cntrs = new List<CntrInfo>();

        public NaccsImiSas091(string data) : base()
        {
        }

        public void ReadLines(List<string> lines)
        {
            _lines.AddRange(lines);
            var pos = 0;
            var line = "";
            pos++; //出力共通項目
            pos++; //処理結果コード
            pos++; //照会区分
            if (!GetLine(out _callSign, ref pos)) return;//船舶コード
            pos++;//船名
            if (!GetLine(out _pod, ref pos)) return;//船卸港コード
            if (!GetLine(out _podBranchNo, ref pos)) return;//船卸港枝番
            if (!GetLine(out _shippingCd, ref pos)) return;//船会社コード
            if (!GetLine(out _voyageNo, ref pos)) return;//航海番号
            if (!GetLine(out _eta, ref pos)) return;//入港年月日
            pos++;//コンテナ本数
            for (int i = 0; i < 50; i++)
            {
                var cntr = new CntrInfo();
                if (!GetLine(out line, ref pos)) break;//コンテナ番号
                cntr.CntrNo = line;
                if (!GetLine(out line, ref pos)) break;//シール番号
                cntr.SealNo = line;
                if (!GetLine(out line, ref pos)) break;//空／実入りコンテナ識別
                cntr.FullEmpty = line;
                if (!GetLine(out line, ref pos)) break;//コンテナサイズコード
                cntr.CntrSize = line;
                if (!GetLine(out line, ref pos)) break;//コンテナタイプコード
                cntr.CntrType = line;
                pos++;//仮陸揚識別
                pos++;//荷渡形態コード
                pos++;//貨物数
                cntr.BlNos.Clear();
                for (int j = 0; j < 20; j++)
                {
                    if (!GetLine(out line, ref pos)) break;//Ｂ／Ｌ番号
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    cntr.BlNos.Add(line);
                }
                if (!string.IsNullOrWhiteSpace(cntr.CntrNo))
                {
                    _cntrs.Add(cntr);
                }
            }

        }

        internal class CntrInfo
        {
            public string CntrNo { get; set; }
            public string SealNo { get; set; }
            public string FullEmpty { get; set; }
            public string CntrSize { get; set; }
            public string CntrType { get; set; }
            public List<string> BlNos { get; set; } = new List<string>();
        }
    }
}
