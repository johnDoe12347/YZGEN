using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Edi;

namespace MsExInvLinkage
{
    internal class ImcExcSnd : EdiBase
    {
        private string _registKind;
        private string _terminalCode;
        private string _expImpVoyageNoTerminal;
        private string _callSign;
        private string _expImpVoyageNoEdi;
        private string _shipperCode;
        private string _portOfReceipt;
        private string _portOfLoading;
        private string _portOfDischarge;
        private string _portOfDelivery;
        private string _fullEmpty;
        private string _returnPlace;
        private string _receiptPlace;
        private string _carryOutTo;
        private string _dummyFlag;
        private string _bookingNo;
        private string _blNo;
        private string _containerNo;
        private string _containerSize;
        private string _containerType;
        private string _containerHeight;
        private string _impExpKind;
        private string _commodity;
        private string _shiftOnceLandFlag;

        /// <summary>
        /// デフォルトコンストラクタ
        /// </summary>
        public ImcExcSnd()
        {
            SplitData("");
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public ImcExcSnd(string data)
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
            index = CutData(dataArray, ref _shipperCode, index, MessageLength.EdiLenShipperCode);
            index = CutData(dataArray, ref _portOfReceipt, index, MessageLength.EdiLenPortOfReceipt);
            index = CutData(dataArray, ref _portOfLoading, index, MessageLength.EdiLenPortOfLoading);
            index = CutData(dataArray, ref _portOfDischarge, index, MessageLength.EdiLenPortOfDischarge);
            index = CutData(dataArray, ref _portOfDelivery, index, MessageLength.EdiLenPortOfDelivery);
            index = CutData(dataArray, ref _fullEmpty, index, MessageLength.EdiLenFullEmpty);
            index = CutData(dataArray, ref _returnPlace, index, MessageLength.EdiLenReturnPlace);
            index = CutData(dataArray, ref _receiptPlace, index, MessageLength.EdiLenReceiptPlace);
            index = CutData(dataArray, ref _carryOutTo, index, MessageLength.EdiLenCarryOutTo);
            index = CutData(dataArray, ref _dummyFlag, index, MessageLength.EdiLenDummyFlag);
            index = CutData(dataArray, ref _bookingNo, index, MessageLength.EdiLenBookingNo);
            index = CutData(dataArray, ref _blNo, index, MessageLength.EdiLenBlNo);
            index = CutData(dataArray, ref _containerNo, index, MessageLength.EdiLenContainerNo);
            index = CutData(dataArray, ref _containerSize, index, MessageLength.EdiLenContainerSize);
            index = CutData(dataArray, ref _containerType, index, MessageLength.EdiLenContainerType);
            index = CutData(dataArray, ref _containerHeight, index, MessageLength.EdiLenContainerHeight);
            index = CutData(dataArray, ref _impExpKind, index, MessageLength.EdiLenImpExpKind);
            index = CutData(dataArray, ref _commodity, index, MessageLength.EdiLenCommodity);
            index = CutData(dataArray, ref _shiftOnceLandFlag, index, MessageLength.EdiLenShiftOnceLandFlag);
            //var sCrlf = "";
            //index = CutData(dataArray, ref sCrlf, index, MessageLength.CommonCrLf);
            MsgLength = index - startIndex;
        }

        public string RegistKind { get { return _registKind; } set { _registKind = AdjustData(value, MessageLength.EdiLenRegistKind); } }
        public string TerminalCode { get { return _terminalCode; } set { _terminalCode = AdjustData(value, MessageLength.EdiLenTerminalCode); } }
        public string ExpImpVoyageNoTerminal { get { return _expImpVoyageNoTerminal; } set { _expImpVoyageNoTerminal = AdjustData(value, MessageLength.EdiLenExpImpVoyageNoTerminal); } }
        public string CallSign { get { return _callSign; } set { _callSign = AdjustData(value, MessageLength.EdiLenCallSign); } }
        public string ExpImpVoyageNoEdi { get { return _expImpVoyageNoEdi; } set { _expImpVoyageNoEdi = AdjustData(value, MessageLength.EdiLenExpImpVoyageNoEdi); } }
        public string ShipperCode { get { return _shipperCode; } set { _shipperCode = AdjustData(value, MessageLength.EdiLenShipperCode); } }
        public string PortOfReceipt { get { return _portOfReceipt; } set { _portOfReceipt = AdjustData(value, MessageLength.EdiLenPortOfReceipt); } }
        public string PortOfLoading { get { return _portOfLoading; } set { _portOfLoading = AdjustData(value, MessageLength.EdiLenPortOfLoading); } }
        public string PortOfDischarge { get { return _portOfDischarge; } set { _portOfDischarge = AdjustData(value, MessageLength.EdiLenPortOfDischarge); } }
        public string PortOfDelivery { get { return _portOfDelivery; } set { _portOfDelivery = AdjustData(value, MessageLength.EdiLenPortOfDelivery); } }
        public string FullEmpty { get { return _fullEmpty; } set { _fullEmpty = AdjustData(value, MessageLength.EdiLenFullEmpty); } }
        public string ReturnPlace { get { return _returnPlace; } set { _returnPlace = AdjustData(value, MessageLength.EdiLenReturnPlace); } }
        public string ReceiptPlace { get { return _receiptPlace; } set { _receiptPlace = AdjustData(value, MessageLength.EdiLenReceiptPlace); } }
        public string CarryOutTo { get { return _carryOutTo; } set { _carryOutTo = AdjustData(value, MessageLength.EdiLenCarryOutTo); } }
        public string DummyFlag { get { return _dummyFlag; } set { _dummyFlag = AdjustData(value, MessageLength.EdiLenDummyFlag); } }
        public string BookingNo { get { return _bookingNo; } set { _bookingNo = AdjustData(value, MessageLength.EdiLenBookingNo); } }
        public string BlNo { get { return _blNo; } set { _blNo = AdjustData(value, MessageLength.EdiLenBlNo); } }
        public string ContainerNo { get { return _containerNo; } set { _containerNo = AdjustData(value, MessageLength.EdiLenContainerNo); } }
        public string ContainerSize { get { return _containerSize; } set { _containerSize = AdjustData(value, MessageLength.EdiLenContainerSize); } }
        public string ContainerType { get { return _containerType; } set { _containerType = AdjustData(value, MessageLength.EdiLenContainerType); } }
        public string ContainerHeight { get { return _containerHeight; } set { _containerHeight = AdjustData(value, MessageLength.EdiLenContainerHeight); } }
        public string ImpExpKind { get { return _impExpKind; } set { _impExpKind = AdjustData(value, MessageLength.EdiLenImpExpKind); } }
        public string Commodity { get { return _commodity; } set { _commodity = AdjustData(value, MessageLength.EdiLenCommodity); } }
        public string ShiftOnceLandFlag { get { return _shiftOnceLandFlag; } set { _shiftOnceLandFlag = AdjustData(value, MessageLength.EdiLenShiftOnceLandFlag); } }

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
            sb.Append(ShipperCode);
            sb.Append(PortOfReceipt);
            sb.Append(PortOfLoading);
            sb.Append(PortOfDischarge);
            sb.Append(PortOfDelivery);
            sb.Append(FullEmpty);
            sb.Append(ReturnPlace);
            sb.Append(ReceiptPlace);
            sb.Append(CarryOutTo);
            sb.Append(DummyFlag);
            sb.Append(BookingNo);
            sb.Append(BlNo);
            sb.Append(ContainerNo);
            sb.Append(ContainerSize);
            sb.Append(ContainerType);
            sb.Append(ContainerHeight);
            sb.Append(ImpExpKind);
            sb.Append(Commodity);
            sb.Append(ShiftOnceLandFlag);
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
            ret.Por=PortOfReceipt.TrimEnd();
            ret.Pod = PortOfDischarge.TrimEnd();
            ret.Pol = PortOfLoading.TrimEnd();
            ret.TempDsReasonCd = ShiftOnceLandFlag.TrimEnd();   
            ret.ReturnPlaceCd = ReturnPlace.TrimEnd();
            
            return ret;
        }
        public MstBooking ToMstBooking()
        {
            var ret = new MstBooking();

            ret.VesselCd = "";
            ret.VoyageNo = ExpImpVoyageNoTerminal.TrimEnd();
            ret.BookingNo = BookingNo.TrimEnd();
            ret.ShippingCd = ShipperCode.TrimEnd();
            ret.Por=PortOfReceipt.TrimEnd();
            ret.Pod = PortOfDischarge.TrimEnd();
            ret.Pol = PortOfLoading.TrimEnd();
            ret.FinalDestinationCd = PortOfDelivery.TrimEnd();
            ret.CommodityNmEng = Commodity.TrimEnd();
            ret.IsDummy = DummyFlag.TrimEnd() == "1";
            return ret;
        }

        
        public MstContainer ToMstContainer()
        {
            var ret = new MstContainer();

            ret.VesselCd = "";
            ret.VoyageNo = ExpImpVoyageNoTerminal.TrimEnd();
            ret.ContainerNo = ContainerNo.TrimEnd();
            ret.ContainerSize = ContainerSize.TrimEnd();
            ret.ContainerType = ContainerType.TrimEnd();
            ret.ContainerHeight = ContainerHeight.TrimEnd();
            ret.ShippingCd = ShipperCode.TrimEnd();
            ret.FreightformCd = FullEmpty.TrimEnd();
            ret.Pod = PortOfDischarge.TrimEnd();
            ret.Pol = PortOfLoading.TrimEnd();
            ret.FinalDestinationCd = PortOfDelivery.TrimEnd();
            ret.ReturnPlaceCd = ReturnPlace.TrimEnd();
            ret.Delivery =PortOfDelivery.TrimEnd();
            //todo:搬出先コードが取得できる

            if(ImpExpKind == "X")
                ret.MovementPlaceCd = ReceiptPlace.TrimEnd();
            else
                ret.MovementPlaceCd = CarryOutTo.TrimEnd();

            return ret;
        }
    }
}
