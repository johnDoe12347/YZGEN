using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Naccs;

namespace MsExInvLinkage
{
    internal class NaccsSndBase : NaccsBase
    {
        private string _controlInformation;
        private string _operationCode;
        //private string _reservationArea1;
        private string _userCode;
        private string _userId;
        private string _userPassword;
        //private string _reservationArea2;
        private string _messageTransferInformation;
        //private string _reservationArea3;
        private string _inputId;
        private string _indexTransferInformation;
        //private string _reservationArea4;
        private string _systemId;
        //private string _reservationArea5;
        private string _messageLength;



        /// <summary>
        /// デフォルトコンストラクタ
        /// </summary>
        public NaccsSndBase()
        {
            SplitData("");
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public NaccsSndBase(string data)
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
            index = CutData(dataArray, ref _controlInformation, index, NaccsMessageLength.EdiLenControlInformation);
            index = CutData(dataArray, ref _operationCode, index, NaccsMessageLength.EdiLenOperationCode);
            index += 21;
            index = CutData(dataArray, ref _userCode, index, NaccsMessageLength.EdiLenUserCode);
            index = CutData(dataArray, ref _userId, index, NaccsMessageLength.EdiLenUserId);
            index = CutData(dataArray, ref _userPassword, index, NaccsMessageLength.EdiLenUserPassword);
            index += 174;
            index = CutData(dataArray, ref _messageTransferInformation, index, NaccsMessageLength.EdiLenMessageTransferInformation);
            index += 8;
            index = CutData(dataArray, ref _inputId, index, NaccsMessageLength.EdiLenInputId);
            index = CutData(dataArray, ref _indexTransferInformation, index, NaccsMessageLength.EdiLenIndexTransferInformation);
            index += 1;
            index = CutData(dataArray, ref _systemId, index, NaccsMessageLength.EdiLenSystemId);
            index += 27;
            index = CutData(dataArray, ref _messageLength, index, NaccsMessageLength.EdiLenMessageLength);

            MsgLength = index - startIndex;
        }

        public string ControlInformation { get { return _controlInformation; } set { _controlInformation = AdjustData(value, NaccsMessageLength.EdiLenControlInformation); } }
        public string OperationCode { get { return _operationCode; } set { _operationCode = AdjustData(value, NaccsMessageLength.EdiLenOperationCode); } }
        //public string ReservationArea { get { return _reservationArea; } set { _reservationArea = AdjustData(value, NaccsMessageLength.EdiLenReservationArea); } }
        public string UserCode { get { return _userCode; } set { _userCode = AdjustData(value, NaccsMessageLength.EdiLenUserCode); } }
        public string UserId { get { return _userId; } set { _userId = AdjustData(value, NaccsMessageLength.EdiLenUserId); } }
        public string UserPassword { get { return _userPassword; } set { _userPassword = AdjustData(value, NaccsMessageLength.EdiLenUserPassword); } }
        //public string ReservationArea { get { return _reservationArea; } set { _reservationArea = AdjustData(value, NaccsMessageLength.EdiLenReservationArea); } }
        public string MessageTransferInformation { get { return _messageTransferInformation; } set { _messageTransferInformation = AdjustData(value, NaccsMessageLength.EdiLenMessageTransferInformation); } }
        //public string ReservationArea { get { return _reservationArea; } set { _reservationArea = AdjustData(value, NaccsMessageLength.EdiLenReservationArea); } }
        public string InputId { get { return _inputId; } set { _inputId = AdjustData(value, NaccsMessageLength.EdiLenInputId); } }
        public string IndexTransferInformation { get { return _indexTransferInformation; } set { _indexTransferInformation = AdjustData(value, NaccsMessageLength.EdiLenIndexTransferInformation); } }
        //public string ReservationArea { get { return _reservationArea; } set { _reservationArea = AdjustData(value, NaccsMessageLength.EdiLenReservationArea); } }
        public string SystemId { get { return _systemId; } set { _systemId = AdjustData(value, NaccsMessageLength.EdiLenSystemId); } }
        //public string ReservationArea { get { return _reservationArea; } set { _reservationArea = AdjustData(value, NaccsMessageLength.EdiLenReservationArea); } }
        public string MessageLength { get { return _messageLength; } set { _messageLength = AdjustData(value, NaccsMessageLength.EdiLenMessageLength); } }

        /// <summary>
        /// 文字列を返す
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(ControlInformation);
            sb.Append(OperationCode);
            sb.Append(new string(' ', 21));
            sb.Append(UserCode);
            sb.Append(UserId);
            sb.Append(UserPassword);
            sb.Append(new string(' ', 174));
            sb.Append(MessageTransferInformation);
            sb.Append(new string(' ', 8));
            sb.Append(InputId);
            sb.Append(IndexTransferInformation);
            sb.Append(new string(' ', 1));
            sb.Append(SystemId);
            sb.Append(new string(' ', 27));
            sb.Append(MessageLength);

            return sb.ToString();
        }
    }
}
