using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Naccs;

namespace MsExInvLinkage
{
    internal class NaccsRcvBase : NaccsBase
    {
        //private string _reservationArea1;
        private string _operationCode;
        private string _outputInformationCode;
        private string _receiptDateTime;
        private string _userCode;
        //private string _reservationArea2;
        private string _machineName;
        //private string _reservationArea3;
        private string _subject;
        //private string _reservationArea4;
        private string _messageTransferInformation;
        private string _serialNumber;
        private string _lastView;
        private string _messageType;
        //private string _reservationArea5;
        private string _inputId;
        private string _indexTransferInformation;
        private string _wanameManagementType;
        //private string _reservationArea6;
        private string _naccsMsgLength;

        /// <summary>
        /// デフォルトコンストラクタ
        /// </summary>
        public NaccsRcvBase()
        {
            SplitData("");
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public NaccsRcvBase(string data)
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
            index += 3;
            index = CutData(dataArray, ref _operationCode, index, NaccsMessageLength.EdiLenOperationCode);
            index = CutData(dataArray, ref _outputInformationCode, index, NaccsMessageLength.EdiLenOutputInformationCode);
            index = CutData(dataArray, ref _receiptDateTime, index, NaccsMessageLength.EdiLenReceiptDateTime);
            index = CutData(dataArray, ref _userCode, index, NaccsMessageLength.EdiLenUserCode);
            index += 11;
            index = CutData(dataArray, ref _machineName, index, NaccsMessageLength.EdiLenMachineName);
            index += 64;
            index = CutData(dataArray, ref _subject, index, NaccsMessageLength.EdiLenSubject);
            index += 40;
            index = CutData(dataArray, ref _messageTransferInformation, index, NaccsMessageLength.EdiLenMessageTransferInformation);
            index = CutData(dataArray, ref _serialNumber, index, NaccsMessageLength.EdiLenSerialNumber);
            index = CutData(dataArray, ref _lastView, index, NaccsMessageLength.EdiLenLastView);
            index = CutData(dataArray, ref _messageType, index, NaccsMessageLength.EdiLenMessageType);
            index += 3;
            index = CutData(dataArray, ref _inputId, index, NaccsMessageLength.EdiLenInputId);
            index = CutData(dataArray, ref _indexTransferInformation, index, NaccsMessageLength.EdiLenIndexTransferInformation);
            index = CutData(dataArray, ref _wanameManagementType, index, NaccsMessageLength.EdiLenWanameManagementType);
            index += 28;
            index = CutData(dataArray, ref _naccsMsgLength, index, NaccsMessageLength.EdiLenMessageLength);
            MsgLength = index - startIndex;
        }

        //public string ReservationArea { get { return _reservationArea; } set { _reservationArea = AdjustData(value, NaccsMessageLength.EdiLenReservationArea); } }
        public string OperationCode { get { return _operationCode; } set { _operationCode = AdjustData(value, NaccsMessageLength.EdiLenOperationCode); } }
        public string OutputInformationCode { get { return _outputInformationCode; } set { _outputInformationCode = AdjustData(value, NaccsMessageLength.EdiLenOutputInformationCode); } }
        public string ReceiptDateTime { get { return _receiptDateTime; } set { _receiptDateTime = AdjustData(value, NaccsMessageLength.EdiLenReceiptDateTime); } }
        public string UserCode { get { return _userCode; } set { _userCode = AdjustData(value, NaccsMessageLength.EdiLenUserCode); } }
        //public string ReservationArea { get { return _reservationArea; } set { _reservationArea = AdjustData(value, NaccsMessageLength.EdiLenReservationArea); } }
        public string MachineName { get { return _machineName; } set { _machineName = AdjustData(value, NaccsMessageLength.EdiLenMachineName); } }
        //public string ReservationArea { get { return _reservationArea; } set { _reservationArea = AdjustData(value, NaccsMessageLength.EdiLenReservationArea); } }
        public string Subject { get { return _subject; } set { _subject = AdjustData(value, NaccsMessageLength.EdiLenSubject); } }
        //public string ReservationArea { get { return _reservationArea; } set { _reservationArea = AdjustData(value, NaccsMessageLength.EdiLenReservationArea); } }
        public string MessageTransferInformation { get { return _messageTransferInformation; } set { _messageTransferInformation = AdjustData(value, NaccsMessageLength.EdiLenMessageTransferInformation); } }
        public string SerialNumber { get { return _serialNumber; } set { _serialNumber = AdjustData(value, NaccsMessageLength.EdiLenSerialNumber); } }
        public string LastView { get { return _lastView; } set { _lastView = AdjustData(value, NaccsMessageLength.EdiLenLastView); } }
        public string MessageType { get { return _messageType; } set { _messageType = AdjustData(value, NaccsMessageLength.EdiLenMessageType); } }
        //public string ReservationArea { get { return _reservationArea; } set { _reservationArea = AdjustData(value, NaccsMessageLength.EdiLenReservationArea); } }
        public string InputId { get { return _inputId; } set { _inputId = AdjustData(value, NaccsMessageLength.EdiLenInputId); } }
        public string IndexTransferInformation { get { return _indexTransferInformation; } set { _indexTransferInformation = AdjustData(value, NaccsMessageLength.EdiLenIndexTransferInformation); } }
        public string WanameManagementType { get { return _wanameManagementType; } set { _wanameManagementType = AdjustData(value, NaccsMessageLength.EdiLenWanameManagementType); } }
        //public string ReservationArea { get { return _reservationArea; } set { _reservationArea = AdjustData(value, NaccsMessageLength.EdiLenReservationArea); } }
        public string NaccsMsgLength { get { return _naccsMsgLength; } set { _naccsMsgLength = AdjustData(value, NaccsMessageLength.EdiLenMessageLength); } }

        /// <summary>
        /// 文字列を返す
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(new string(' ', 3));
            sb.Append(OperationCode);
            sb.Append(OutputInformationCode);
            sb.Append(ReceiptDateTime);
            sb.Append(UserCode);
            sb.Append(new string(' ', 11));
            sb.Append(MachineName);
            sb.Append(new string(' ', 64));
            sb.Append(Subject);
            sb.Append(new string(' ', 40));
            sb.Append(MessageTransferInformation);
            sb.Append(SerialNumber);
            sb.Append(LastView);
            sb.Append(MessageType);
            sb.Append(new string(' ', 3));
            sb.Append(InputId);
            sb.Append(IndexTransferInformation);
            sb.Append(WanameManagementType);
            sb.Append(new string(' ', 28));
            sb.Append(NaccsMsgLength);
            return sb.ToString();
        }
    }
}
