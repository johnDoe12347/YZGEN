using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Edi;

namespace MsExInvLinkage
{
    internal class DlcHSnd : EdiBase
    {
        private string _recType;
        private string _dataType;
        private string _dataFlag;
        private string _dataEntryTerminalCode;
        private string _vslCode;
        private string _vesselName;
        private string _callSign;
        private string _carrierCode;
        private string _portCode;
        private string _nextPortCode;
        private string _voyCtrl;
        private string _impVoyage;
        private string _expVoyage;
        private string _opeCode;
        private string _opeName;
        private string _sndSys;
        private string _rcvSys;
        private string _arrivalDate;
        private string _estimateArrivalDate;
        private string _depatureDate;
        private string _genTime;


        /// <summary>
        /// デフォルトコンストラクタ
        /// </summary>
        public DlcHSnd()
        {
            SplitData("");
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public DlcHSnd(string data)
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
            index = CutData(dataArray, ref _recType, index, MessageLength.EdiLenRecType);
            index = CutData(dataArray, ref _dataType, index, MessageLength.EdiLenDataType);
            index = CutData(dataArray, ref _dataFlag, index, MessageLength.EdiLenDataFlag);
            index = CutData(dataArray, ref _dataEntryTerminalCode, index, MessageLength.EdiLenDataEntryTerminalCode);
            index = CutData(dataArray, ref _vslCode, index, MessageLength.EdiLenVslCode);
            index = CutData(dataArray, ref _vesselName, index, MessageLength.EdiLenVesselName17);
            index = CutData(dataArray, ref _callSign, index, MessageLength.EdiLenCallSign);
            index = CutData(dataArray, ref _carrierCode, index, MessageLength.EdiLenCarrierCode);
            index = CutData(dataArray, ref _portCode, index, MessageLength.EdiLenPortCode);
            index = CutData(dataArray, ref _nextPortCode, index, MessageLength.EdiLenNextPortCode);
            index = CutData(dataArray, ref _voyCtrl, index, MessageLength.EdiLenVoyCtrl);
            index = CutData(dataArray, ref _impVoyage, index, MessageLength.EdiLenImpVoyage);
            index = CutData(dataArray, ref _expVoyage, index, MessageLength.EdiLenExpVoyage);
            index = CutData(dataArray, ref _opeCode, index, MessageLength.EdiLenOpeCode);
            index = CutData(dataArray, ref _opeName, index, MessageLength.EdiLenOpeName);
            index = CutData(dataArray, ref _sndSys, index, MessageLength.EdiLenSndSys);
            index = CutData(dataArray, ref _rcvSys, index, MessageLength.EdiLenRcvSys);
            index = CutData(dataArray, ref _arrivalDate, index, MessageLength.EdiLenArrivalDate);
            index = CutData(dataArray, ref _estimateArrivalDate, index, MessageLength.EdiLenEstimateArrivalDate);
            index = CutData(dataArray, ref _depatureDate, index, MessageLength.EdiLenDepatureDate);
            index = CutData(dataArray, ref _genTime, index, MessageLength.EdiLenGenTime);

            //var sCrlf = "";
            //index = CutData(dataArray, ref sCrlf, index, MessageLength.CommonCrLf);
            MsgLength = index - startIndex;
        }

        public string RecType { get { return _recType; } set { _recType = AdjustData(value, MessageLength.EdiLenRecType); } }
        public string DataType { get { return _dataType; } set { _dataType = AdjustData(value, MessageLength.EdiLenDataType); } }
        public string DataFlag { get { return _dataFlag; } set { _dataFlag = AdjustData(value, MessageLength.EdiLenDataFlag); } }
        public string DataEntryTerminalCode { get { return _dataEntryTerminalCode; } set { _dataEntryTerminalCode = AdjustData(value, MessageLength.EdiLenDataEntryTerminalCode); } }
        public string VslCode { get { return _vslCode; } set { _vslCode = AdjustData(value, MessageLength.EdiLenVslCode); } }
        public string VesselName { get { return _vesselName; } set { _vesselName = AdjustData(value, MessageLength.EdiLenVesselName17); } }
        public string CallSign { get { return _callSign; } set { _callSign = AdjustData(value, MessageLength.EdiLenCallSign); } }
        public string CarrierCode { get { return _carrierCode; } set { _carrierCode = AdjustData(value, MessageLength.EdiLenCarrierCode); } }
        public string PortCode { get { return _portCode; } set { _portCode = AdjustData(value, MessageLength.EdiLenPortCode); } }
        public string NextPortCode { get { return _nextPortCode; } set { _nextPortCode = AdjustData(value, MessageLength.EdiLenNextPortCode); } }
        public string VoyCtrl { get { return _voyCtrl; } set { _voyCtrl = AdjustData(value, MessageLength.EdiLenVoyCtrl); } }
        public string ImpVoyage { get { return _impVoyage; } set { _impVoyage = AdjustData(value, MessageLength.EdiLenImpVoyage); } }
        public string ExpVoyage { get { return _expVoyage; } set { _expVoyage = AdjustData(value, MessageLength.EdiLenExpVoyage); } }
        public string OpeCode { get { return _opeCode; } set { _opeCode = AdjustData(value, MessageLength.EdiLenOpeCode); } }
        public string OpeName { get { return _opeName; } set { _opeName = AdjustData(value, MessageLength.EdiLenOpeName); } }
        public string SndSys { get { return _sndSys; } set { _sndSys = AdjustData(value, MessageLength.EdiLenSndSys); } }
        public string RcvSys { get { return _rcvSys; } set { _rcvSys = AdjustData(value, MessageLength.EdiLenRcvSys); } }
        public string ArrivalDate { get { return _arrivalDate; } set { _arrivalDate = AdjustData(value, MessageLength.EdiLenArrivalDate); } }
        public string EstimateArrivalDate { get { return _estimateArrivalDate; } set { _estimateArrivalDate = AdjustData(value, MessageLength.EdiLenEstimateArrivalDate); } }
        public string DepatureDate { get { return _depatureDate; } set { _depatureDate = AdjustData(value, MessageLength.EdiLenDepatureDate); } }
        public string GenTime { get { return _genTime; } set { _genTime = AdjustData(value, MessageLength.EdiLenGenTime); } }

        /// <summary>
        /// 文字列を返す
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(RecType);
            sb.Append(DataType);
            sb.Append(DataFlag);
            sb.Append(DataEntryTerminalCode);
            sb.Append(VslCode);
            sb.Append(VesselName);
            sb.Append(CallSign);
            sb.Append(CarrierCode);
            sb.Append(PortCode);
            sb.Append(NextPortCode);
            sb.Append(VoyCtrl);
            sb.Append(ImpVoyage);
            sb.Append(ExpVoyage);
            sb.Append(OpeCode);
            sb.Append(OpeName);
            sb.Append(SndSys);
            sb.Append(RcvSys);
            sb.Append(ArrivalDate);
            sb.Append(EstimateArrivalDate);
            sb.Append(DepatureDate);
            sb.Append(GenTime);
            //sb.Append(Environment.NewLine);
            return sb.ToString();
        }
    }
}
