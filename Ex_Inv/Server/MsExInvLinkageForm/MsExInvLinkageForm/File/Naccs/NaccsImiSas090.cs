using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    /// <summary>
    /// SAS0901_積荷目録状況照会情報(BL主要項目一覧)(G照会)
    /// </summary>
    internal class NaccsImiSas090 : NaccsRcvBase
    {

        private string _callSign = "";
        private string _pod = "";
        private string _podbranchno = "";
        private string _shippingCd = "";
        private string _voyageNo = "";
        private string _eta = "";

        public string CallSign { get { return _callSign; } set { _callSign = value; } }
        public string Pod { get { return _pod; } set { _pod = value; } }
        public string PodBranchNo { get { return _podbranchno; } set { _podbranchno = value; } }
        public string ShippingCd { get { return _shippingCd; } set { _shippingCd = value; } }
        public string VoyageNo { get { return _voyageNo; } set { _voyageNo = value; } }
        public string Eta { get { return _eta; } set { _eta = value; } }
        public List<BlInfo> Bls { get { return _bls; } }

        private List<BlInfo> _bls = new List<BlInfo>();

        public NaccsImiSas090(string data) : base()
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
            if (!GetLine(out _podbranchno, ref pos)) return;//船卸港枝番
            if (!GetLine(out _shippingCd, ref pos)) return;//船会社コード
            if (!GetLine(out _voyageNo, ref pos)) return;//航海番号
            if (!GetLine(out _eta, ref pos)) return;//入港年月日
            pos++;//Ｂ／Ｌ件数
            for (int i = 0; i < 50; i++)
            {
                var bl = new BlInfo();
                if (!GetLine(out line, ref pos)) break;//Ｂ／Ｌ番号
                bl.BlNo = line;
                if (!GetLine(out line, ref pos)) break;//船積港コード    
                bl.Pol  = line;
                if (!GetLine(out line, ref pos)) break;//最終仕向地コード 
                bl.FDest = line;
                pos++;//最終仕向地名
                if (!GetLine(out line, ref pos)) break;//荷渡地コード
                bl.Del = line;
                pos++;//荷渡地名
                pos++;//荷受人コード
                if (!GetLine(out line, ref pos)) break;//荷受人名
                bl.ConsigneeNm = line;
                if (!GetLine(out line, ref pos)) break;//品名
                bl.CommodityNmEng = line;
                if (!GetLine(out line, ref pos)) break;//個数
                bl.Quantity = line.ToInt();
                if (!GetLine(out line, ref pos)) break;//個数単位コード
                bl.PackageCd = line;
                if (!GetLine(out line, ref pos)) break;//総重量
                bl.GrossWeight = line.ToInt();
                pos++;//重量単位コード
                if (!GetLine(out line, ref pos)) break;//仮陸揚識別
                bl.TempDsReasonCd = line;
                pos++;//コンテナ本数
                if (!GetLine(out line, ref pos)) break;//記号番号
                bl.MarkNo = line;
                if (!GetLine(out line, ref pos)) break;//他法令コード
                bl.OtherLawCd1 = line;
                if (!GetLine(out line, ref pos)) break;//他法令コード
                bl.OtherLawCd2 = line;
                if (!GetLine(out line, ref pos)) break;//他法令コード
                bl.OtherLawCd3 = line;
                if (!GetLine(out line, ref pos)) break;//他法令コード
                bl.OtherLawCd4 = line;
                if (!GetLine(out line, ref pos)) break;//他法令コード
                bl.OtherLawCd5 = line;

                if (!string.IsNullOrWhiteSpace(bl.BlNo))
                {
                    _bls.Add(bl);
                }
            }
        }

        internal class BlInfo
        {
            public string BlNo { get; set; }
            public string Pol { get; set; }
            public string FDest { get; set; }
            public string Del { get; set; }
            public string ConsigneeNm { get; set; }
            public string CommodityNmEng { get; set; }
            public int Quantity { get; set; }
            public string PackageCd { get; set; }
            public decimal GrossWeight { get; set; }
            public string TempDsReasonCd { get; set; }
            public string MarkNo { get; set; }
            public string OtherLawCd1 { get; set; }
            public string OtherLawCd2 { get; set; }
            public string OtherLawCd3 { get; set; }
            public string OtherLawCd4 { get; set; }
            public string OtherLawCd5 { get; set; }
        }
    }
}
