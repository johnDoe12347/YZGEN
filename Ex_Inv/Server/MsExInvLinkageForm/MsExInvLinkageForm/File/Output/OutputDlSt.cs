using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Output;

namespace MsExInvLinkage
{
    internal class OutputDlSt : EdiBase
    {
        private string _dataHeader;
        private string _operatorCd;
        private string _dataType;
        private string _fileKind;
        private string _reserve1;
        private string _portCode;
        private string _terminalCd;
        private string _reserve2;
        private string _fileName;

        /// <summary>
        /// デフォルトコンストラクタ
        /// </summary>
        public OutputDlSt()
        {
            SplitData("");
            DataHeader = "DATASTRTM";
            OperatorCd = "ROKKO";
            DataType = "";
            FileKind = "COARRI";
            Reserve1 = "0";
            PortCode = "JPUKB  ";
            TerminalCd = "ROKKO";
            Reserve2 = "PE";
            FileName = "";
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public OutputDlSt(string data)
        {
            SplitData(data);
        }

        /// <summary>
        /// データを分割する
        /// </summary>
        /// <param name="data">データ</param>
        private void SplitData(string data)
        {
            SplitData(data, 0);
        }

        /// <summary>
        /// データを分割する
        /// </summary>
        /// <param name="data">データ</param>
        /// <param name="startIndex">切り出し開始Index</param>
        private void SplitData(string data, int startIndex)
        {
            var dataArray = Enc.GetBytes(data);  //byte配列に変換
            var index = startIndex;
            index = CutData(dataArray, ref _dataHeader, index, OutputMessageLength.EdiLenDataHeader);
            index = CutData(dataArray, ref _operatorCd, index, OutputMessageLength.EdiLenOperatorCd);
            index = CutData(dataArray, ref _dataType, index, OutputMessageLength.EdiLenDataType);
            index = CutData(dataArray, ref _fileKind, index, OutputMessageLength.EdiLenFileKind);
            index = CutData(dataArray, ref _reserve1, index, OutputMessageLength.EdiLenReserve1);
            index = CutData(dataArray, ref _portCode, index, OutputMessageLength.EdiLenPortCode);
            index = CutData(dataArray, ref _terminalCd, index, OutputMessageLength.EdiLenTerminalCd);
            index = CutData(dataArray, ref _reserve2, index, OutputMessageLength.EdiLenReserve2);
            index = CutData(dataArray, ref _fileName, index, OutputMessageLength.EdiLenFileName);

            //var sCrlf = "";
            //index = CutData(dataArray, ref sCrlf, index, MessageLength.CommonCrLf);
            MsgLength = index - startIndex;
        }
        public string DataHeader { get { return _dataHeader; } set { _dataHeader = AdjustData(value, OutputMessageLength.EdiLenDataHeader); } }
        public string OperatorCd { get { return _operatorCd; } set { _operatorCd = AdjustData(value, OutputMessageLength.EdiLenOperatorCd); } }
        public string DataType { get { return _dataType; } set { _dataType = AdjustData(value, OutputMessageLength.EdiLenDataType); } }
        public string FileKind { get { return _fileKind; } set { _fileKind = AdjustData(value, OutputMessageLength.EdiLenFileKind); } }
        public string Reserve1 { get { return _reserve1; } set { _reserve1 = AdjustData(value, OutputMessageLength.EdiLenReserve1); } }
        public string PortCode { get { return _portCode; } set { _portCode = AdjustData(value, OutputMessageLength.EdiLenPortCode); } }
        public string TerminalCd { get { return _terminalCd; } set { _terminalCd = AdjustData(value, OutputMessageLength.EdiLenTerminalCd); } }
        public string Reserve2 { get { return _reserve2; } set { _reserve2 = AdjustData(value, OutputMessageLength.EdiLenReserve2); } }
        public string FileName { get { return _fileName; } set { _fileName = AdjustData(value, OutputMessageLength.EdiLenFileName); } }

        /// <summary>
        /// 文字列を返す
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(DataHeader);
            sb.Append(OperatorCd);
            sb.Append(DataType);
            sb.Append(FileKind);
            sb.Append(Reserve1);
            sb.Append(PortCode);
            sb.Append(TerminalCd);
            sb.Append(Reserve2);
            sb.Append(FileName);

            //sb.Append(Environment.NewLine);
            return sb.ToString();
        }
    }
}
