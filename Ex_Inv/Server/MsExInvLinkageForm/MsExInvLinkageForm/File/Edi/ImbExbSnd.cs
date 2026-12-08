using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Edi;

namespace MsExInvLinkage
{
    internal class ImbExbSnd : EdiBase
    {
        private string _registKind;
        private string _terminalCode;
        private string _expImpVoyageNoTerminal;
        private string _callSign;
        private string _expImpVoyageNoEdi;
        private string _impExpKind;
        private string _dummyFlag;
        private string _bookingNo;
        private string _blNo;
        private string _containerSize;
        private string _containerType;
        private string _containerHeight;
        private string _exportRreserveCount;
        private string _exportInYardCount;
        private string _importCount;
        private string _shipperCode;

        /// <summary>
        /// デフォルトコンストラクタ
        /// </summary>
        public ImbExbSnd()
        {
            SplitData("");
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public ImbExbSnd(string data)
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
            index = CutData(dataArray, ref _registKind, index, MessageLength.EdiLenRegistKind);
            index = CutData(dataArray, ref _terminalCode, index, MessageLength.EdiLenTerminalCode);
            index = CutData(dataArray, ref _expImpVoyageNoTerminal, index, MessageLength.EdiLenExportVoyageNoTerminal);
            index = CutData(dataArray, ref _callSign, index, MessageLength.EdiLenCallSign);
            index = CutData(dataArray, ref _expImpVoyageNoEdi, index, MessageLength.EdiLenExpImpVoyageNoEdi);
            index = CutData(dataArray, ref _impExpKind, index, MessageLength.EdiLenImpExpKind);
            index = CutData(dataArray, ref _dummyFlag, index, MessageLength.Length1);
            index = CutData(dataArray, ref _bookingNo, index, MessageLength.EdiLenBookingNo);
            index = CutData(dataArray, ref _blNo, index, MessageLength.EdiLenBlNo);
            index = CutData(dataArray, ref _containerSize, index, MessageLength.EdiLenContainerSize);
            index = CutData(dataArray, ref _containerType, index, MessageLength.EdiLenContainerType);
            index = CutData(dataArray, ref _containerHeight, index, MessageLength.EdiLenContainerHeight);
            index = CutData(dataArray, ref _exportRreserveCount, index, MessageLength.EdiLenExportRreserveCount);
            index = CutData(dataArray, ref _exportInYardCount, index, MessageLength.EdiLenExportInYardCount);
            index = CutData(dataArray, ref _importCount, index, MessageLength.EdiLenImportCount);
            index = CutData(dataArray, ref _shipperCode, index, MessageLength.EdiLenShipperCode);
            //var sCrlf = "";
            //index = CutData(dataArray, ref sCrlf, index, MessageLength.CommonCrLf);
            MsgLength = index - startIndex;
        }

        public string RegistKind { get { return _registKind; } set { _registKind = AdjustData(value, MessageLength.EdiLenRegistKind); } }
        public string TerminalCode { get { return _terminalCode; } set { _terminalCode = AdjustData(value, MessageLength.EdiLenTerminalCode); } }
        public string ExpImpVoyageNoTerminal { get { return _expImpVoyageNoTerminal; } set { _expImpVoyageNoTerminal = AdjustData(value, MessageLength.EdiLenExportVoyageNoTerminal); } }
        public string CallSign { get { return _callSign; } set { _callSign = AdjustData(value, MessageLength.EdiLenCallSign); } }
        public string ExpImpVoyageNoEdi { get { return _expImpVoyageNoEdi; } set { _expImpVoyageNoEdi = AdjustData(value, MessageLength.EdiLenExpImpVoyageNoEdi); } }
        public string ImpExpKind { get { return _impExpKind; } set { _impExpKind = AdjustData(value, MessageLength.EdiLenImpExpKind); } }
        public string DummyFlag { get { return _dummyFlag; } set { _dummyFlag = AdjustData(value, MessageLength.Length1); } }
        public string BookingNo { get { return _bookingNo; } set { _bookingNo = AdjustData(value, MessageLength.EdiLenBookingNo); } }
        public string BlNo { get { return _blNo; } set { _blNo = AdjustData(value, MessageLength.EdiLenBlNo); } }
        public string ContainerSize { get { return _containerSize; } set { _containerSize = AdjustData(value, MessageLength.EdiLenContainerSize); } }
        public string ContainerType { get { return _containerType; } set { _containerType = AdjustData(value, MessageLength.EdiLenContainerType); } }
        public string ContainerHeight { get { return _containerHeight; } set { _containerHeight = AdjustData(value, MessageLength.EdiLenContainerHeight); } }
        public string ExportRreserveCount { get { return _exportRreserveCount; } set { _exportRreserveCount = AdjustData(value, MessageLength.EdiLenExportRreserveCount); } }
        public string ExportInYardCount { get { return _exportInYardCount; } set { _exportInYardCount = AdjustData(value, MessageLength.EdiLenExportInYardCount); } }
        public string ImportCount { get { return _importCount; } set { _importCount = AdjustData(value, MessageLength.EdiLenImportCount); } }
        public string ShipperCode { get { return _shipperCode; } set { _shipperCode = AdjustData(value, MessageLength.EdiLenShipperCode); } }

        /// <summary>
        /// 文字列を返す
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(RegistKind);
            sb.Append(TerminalCode);
            sb.Append(ExpImpVoyageNoTerminal);
            sb.Append(CallSign);
            sb.Append(ExpImpVoyageNoEdi);
            sb.Append(ImpExpKind);
            sb.Append(DummyFlag);
            sb.Append(BookingNo);
            sb.Append(BlNo);
            sb.Append(ContainerSize);
            sb.Append(ContainerType);
            sb.Append(ContainerHeight);
            sb.Append(ExportRreserveCount);
            sb.Append(ExportInYardCount);
            sb.Append(ImportCount);
            sb.Append(ShipperCode);
            //sb.Append(Environment.NewLine);
            return sb.ToString();
        }

        public MstBl ToMstBl()
        {
            var ret = new MstBl();

            ret.VesselCd = "";
            ret.VoyageNo = ExpImpVoyageNoTerminal.TrimEnd();
            ret.BlNo = BlNo.TrimEnd();
            ret.ShippingCd = ShipperCode.TrimEnd();

            return ret;
        }
        public MstBooking ToMstBooking()
        {
            var ret = new MstBooking();

            ret.VesselCd = "";
            ret.VoyageNo = ExpImpVoyageNoTerminal.TrimEnd();
            ret.BookingNo = BookingNo.TrimEnd();
            ret.ShippingCd = ShipperCode.TrimEnd();
            ret.IsDummy = DummyFlag.TrimEnd() == "1";
            return ret;
        }
    }
}
