using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Edi;

namespace MsExInvLinkage
{
    internal class ActHSnd : EdiBase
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
        private string _voyageno;
        private string _callingSeq;
        private string _callSign;
        private string _containerOperator;
        private string _containerNo;
        private string _dataCreatedDateTime;

        /// <summary>
        /// デフォルトコンストラクタ
        /// </summary>
        public ActHSnd()
        {
            SplitData("");
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public ActHSnd(string data)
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
            index = CutData(dataArray, ref _recordID, index, MessageLength.EdiLenRecordID);
            index = CutData(dataArray, ref _dataType, index, MessageLength.EdiLenDataType);
            index = CutData(dataArray, ref _dataEntryTerminalCode, index, MessageLength.EdiLenDataEntryTerminalCode);
            index = CutData(dataArray, ref _portCode, index, MessageLength.EdiLenPortCode);
            index = CutData(dataArray, ref _gateInOutFlag, index, MessageLength.EdiLenGateInOutFlag);
            index = CutData(dataArray, ref _baseStatus, index, MessageLength.EdiLenBaseStatus);
            index = CutData(dataArray, ref _dataCancelFlag, index, MessageLength.EdiLenDataCancelFlag);
            index = CutData(dataArray, ref _vesselCode, index, MessageLength.EdiLenCallSign); //本船だが桁数は9桁
            index = CutData(dataArray, ref _vesselName, index, MessageLength.EdiLenVesselName);
            index = CutData(dataArray, ref _voyageno, index, MessageLength.EdiLenVoyageno);
            index = CutData(dataArray, ref _callingSeq, index, MessageLength.EdiLenCallingSeq);
            index = CutData(dataArray, ref _callSign, index, MessageLength.EdiLenCallSign);
            index = CutData(dataArray, ref _containerOperator, index, MessageLength.EdiLenContainerOperator);
            index = CutData(dataArray, ref _containerNo, index, MessageLength.EdiLenContainerNo);
            index = CutData(dataArray, ref _dataCreatedDateTime, index, MessageLength.EdiLenDataCreatedDateTime);

            //var sCrlf = "";
            //index = CutData(dataArray, ref sCrlf, index, MessageLength.CommonCrLf);
            MsgLength = index - startIndex;
        }
        public string RecordID { get { return _recordID; } set { _recordID = AdjustData(value, MessageLength.EdiLenRecordID); } }
        public string DataType { get { return _dataType; } set { _dataType = AdjustData(value, MessageLength.EdiLenDataType); } }
        public string DataEntryTerminalCode { get { return _dataEntryTerminalCode; } set { _dataEntryTerminalCode = AdjustData(value, MessageLength.EdiLenDataEntryTerminalCode); } }
        public string PortCode { get { return _portCode; } set { _portCode = AdjustData(value, MessageLength.EdiLenPortCode); } }
        public string GateInOutFlag { get { return _gateInOutFlag; } set { _gateInOutFlag = AdjustData(value, MessageLength.EdiLenGateInOutFlag); } }
        public string BaseStatus { get { return _baseStatus; } set { _baseStatus = AdjustData(value, MessageLength.EdiLenBaseStatus); } }
        public string DataCancelFlag { get { return _dataCancelFlag; } set { _dataCancelFlag = AdjustData(value, MessageLength.EdiLenDataCancelFlag); } }
        public string VesselCode { get { return _vesselCode; } set { _vesselCode = AdjustData(value, MessageLength.EdiLenCallSign); } } //本船だが桁数は9桁
        public string VesselName { get { return _vesselName; } set { _vesselName = AdjustData(value, MessageLength.EdiLenVesselName); } }
        public string Voyageno { get { return _voyageno; } set { _voyageno = AdjustData(value, MessageLength.EdiLenVoyageno); } }
        public string CallingSeq { get { return _callingSeq; } set { _callingSeq = AdjustData(value, MessageLength.EdiLenCallingSeq); } }
        public string CallSign { get { return _callSign; } set { _callSign = AdjustData(value, MessageLength.EdiLenCallSign); } }
        public string ContainerOperator { get { return _containerOperator; } set { _containerOperator = AdjustData(value, MessageLength.EdiLenContainerOperator); } }
        public string ContainerNo { get { return _containerNo; } set { _containerNo = AdjustData(value, MessageLength.EdiLenContainerNo); } }
        public string DataCreatedDateTime { get { return _dataCreatedDateTime; } set { _dataCreatedDateTime = AdjustData(value, MessageLength.EdiLenDataCreatedDateTime); } }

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
            sb.Append(Voyageno);
            sb.Append(CallingSeq);
            sb.Append(CallSign);
            sb.Append(ContainerOperator);
            sb.Append(ContainerNo);
            sb.Append(DataCreatedDateTime);
            //sb.Append(Environment.NewLine);
            return sb.ToString();
        }

        public MstContainer ToMstContainer()
        {
            var ret = new MstContainer();

            ret.VesselCd = "";
            ret.VoyageNo = "";
            ret.ContainerNo = ContainerNo.TrimEnd();
            if (BaseStatus.TrimEnd() == "I")
            {
                ret.ImpOrExp = 1;
            }
            else if (BaseStatus.TrimEnd() == "X")
            {
                ret.ImpOrExp = 2;
            }
            else
            {
                ret.ImpOrExp = 0;
            }

            return ret;
        }
    }
}
