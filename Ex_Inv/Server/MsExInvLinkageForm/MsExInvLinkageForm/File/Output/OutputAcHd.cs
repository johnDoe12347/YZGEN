using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Output;

namespace MsExInvLinkage
{
    internal class OutputAcHd : EdiBase
    {
        private string _recordID;
        private string _dataType;
        private string _dataEntryTerminalCode;
        private string _portCode;
        private string _gateInOutFlag;
        private string _baseStatus;
        private string _dataCancelFlag;
        private string _vesselCode;
        private string _vesselName;
        private string _voyageNo;
        private string _callingSeq;
        private string _callsign;
        private string _containerOperator;
        private string _containerNo;
        private string _dataCreatedDateTime;

        /// <summary>
        /// デフォルトコンストラクタ
        /// </summary>
        public OutputAcHd()
        {
            SplitData("");
            RecordID = "HDR";
            DataEntryTerminalCode = "ROKKO";
            PortCode = "JPUKB";
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public OutputAcHd(string data)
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
            index = CutData(dataArray, ref _recordID, index, OutputMessageLength.EdiLenRecordID);
            index = CutData(dataArray, ref _dataType, index, OutputMessageLength.EdiLenDataType);
            index = CutData(dataArray, ref _dataEntryTerminalCode, index, OutputMessageLength.EdiLenDataEntryTerminalCode);
            index = CutData(dataArray, ref _portCode, index, OutputMessageLength.EdiLenPortCode);
            index = CutData(dataArray, ref _gateInOutFlag, index, OutputMessageLength.EdiLenGateInOutFlag);
            index = CutData(dataArray, ref _baseStatus, index, OutputMessageLength.EdiLenBaseStatus);
            index = CutData(dataArray, ref _dataCancelFlag, index, OutputMessageLength.EdiLenDataCancelFlag);
            index = CutData(dataArray, ref _vesselCode, index, OutputMessageLength.EdiLenVesselCode);
            index = CutData(dataArray, ref _vesselName, index, OutputMessageLength.EdiLenVesselName);
            index = CutData(dataArray, ref _voyageNo, index, OutputMessageLength.EdiLenVoyageNo);
            index = CutData(dataArray, ref _callingSeq, index, OutputMessageLength.EdiLenCallingSeq);
            index = CutData(dataArray, ref _callsign, index, OutputMessageLength.EdiLenCallsign);
            index = CutData(dataArray, ref _containerOperator, index, OutputMessageLength.EdiLenContainerOperator);
            index = CutData(dataArray, ref _containerNo, index, OutputMessageLength.EdiLenContainerNoH);
            index = CutData(dataArray, ref _dataCreatedDateTime, index, OutputMessageLength.EdiLenDataCreatedDateTime);

            //var sCrlf = "";
            //index = CutData(dataArray, ref sCrlf, index, MessageLength.CommonCrLf);
            MsgLength = index - startIndex;
        }
        public string RecordID { get { return _recordID; } set { _recordID = AdjustData(value, OutputMessageLength.EdiLenRecordID); } }
        public string DataType { get { return _dataType; } set { _dataType = AdjustData(value, OutputMessageLength.EdiLenDataType); } }
        public string DataEntryTerminalCode { get { return _dataEntryTerminalCode; } set { _dataEntryTerminalCode = AdjustData(value, OutputMessageLength.EdiLenDataEntryTerminalCode); } }
        public string PortCode { get { return _portCode; } set { _portCode = AdjustData(value, OutputMessageLength.EdiLenPortCode); } }
        public string GateInOutFlag { get { return _gateInOutFlag; } set { _gateInOutFlag = AdjustData(value, OutputMessageLength.EdiLenGateInOutFlag); } }
        public string BaseStatus { get { return _baseStatus; } set { _baseStatus = AdjustData(value, OutputMessageLength.EdiLenBaseStatus); } }
        public string DataCancelFlag { get { return _dataCancelFlag; } set { _dataCancelFlag = AdjustData(value, OutputMessageLength.EdiLenDataCancelFlag); } }
        public string VesselCode { get { return _vesselCode; } set { _vesselCode = AdjustData(value, OutputMessageLength.EdiLenVesselCode); } }
        public string VesselName { get { return _vesselName; } set { _vesselName = AdjustData(value, OutputMessageLength.EdiLenVesselName); } }
        public string VoyageNo { get { return _voyageNo; } set { _voyageNo = AdjustData(value, OutputMessageLength.EdiLenVoyageNo); } }
        public string CallingSeq { get { return _callingSeq; } set { _callingSeq = AdjustData(value, OutputMessageLength.EdiLenCallingSeq); } }
        public string Callsign { get { return _callsign; } set { _callsign = AdjustData(value, OutputMessageLength.EdiLenCallsign); } }
        public string ContainerOperator { get { return _containerOperator; } set { _containerOperator = AdjustData(value, OutputMessageLength.EdiLenContainerOperator); } }
        public string ContainerNo { get { return _containerNo; } set { _containerNo = AdjustData(value, OutputMessageLength.EdiLenContainerNoH); } }
        public string DataCreatedDateTime { get { return _dataCreatedDateTime; } set { _dataCreatedDateTime = AdjustData(value, OutputMessageLength.EdiLenDataCreatedDateTime); } }

        /// <summary>
        /// 文字列を返す
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(RecordID);
            sb.Append(DataType);
            sb.Append(DataEntryTerminalCode);
            sb.Append(PortCode);
            sb.Append(GateInOutFlag);
            sb.Append(BaseStatus);
            sb.Append(DataCancelFlag);
            sb.Append(VesselCode);
            sb.Append(VesselName);
            sb.Append(VoyageNo);
            sb.Append(CallingSeq);
            sb.Append(Callsign);
            sb.Append(ContainerOperator);
            sb.Append(ContainerNo);
            sb.Append(DataCreatedDateTime);

            //sb.Append(Environment.NewLine);
            return sb.ToString();
        }
    }
}
