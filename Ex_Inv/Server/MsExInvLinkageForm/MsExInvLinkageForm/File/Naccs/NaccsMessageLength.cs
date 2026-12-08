using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage.Naccs
{
    internal static class NaccsMessageLength
    {
        //送信系
        public const int EdiLenControlInformation = 3;
        public const int EdiLenOperationCode = 5;
        //public const int EdiLenReservationArea = 21;
        public const int EdiLenUserCode = 5;
        public const int EdiLenUserId = 3;
        public const int EdiLenUserPassword = 8;
        //public const int EdiLenReservationArea = 174;
        public const int EdiLenMessageTransferInformation = 26;
        //public const int EdiLenReservationArea = 8;
        public const int EdiLenInputId = 10;
        public const int EdiLenIndexTransferInformation = 100;
        //public const int EdiLenReservationArea = 1;
        public const int EdiLenSystemId = 1;
        //public const int EdiLenReservationArea = 27;
        public const int EdiLenMessageLength = 6;

        //受信系の不足分
        //public const int EdiLenReservationArea = 3;
        //public const int EdiLenOperationCode = 5;
        public const int EdiLenOutputInformationCode = 7;
        public const int EdiLenReceiptDateTime = 14;
        //public const int EdiLenUserCode = 5;
        //public const int EdiLenReservationArea = 11;
        public const int EdiLenMachineName = 6;
        //public const int EdiLenReservationArea = 64;
        public const int EdiLenSubject = 64;
        //public const int EdiLenReservationArea = 40;
        //public const int EdiLenMessageTransferInformation = 26;
        public const int EdiLenSerialNumber = 3;
        public const int EdiLenLastView = 1;
        public const int EdiLenMessageType = 1;
        //public const int EdiLenReservationArea = 3;
        //public const int EdiLenInputId = 10;
        //public const int EdiLenIndexTransferInformation = 100;
        public const int EdiLenWanameManagementType = 1;
        //public const int EdiLenReservationArea = 28;
        //public const int EdiLenMessageLength = 6;

    }
}
