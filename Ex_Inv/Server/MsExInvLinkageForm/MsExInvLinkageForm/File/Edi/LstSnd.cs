using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Edi;

namespace MsExInvLinkage
{
    internal class LstSnd : EdiBase
    {
        private string _registKind;
        private string _terminalCode;
        private string _shipperCode;
        private string _callSign;
        private string _expImpVoyageNoTerminal;
        private string _expImpVoyageNoEdi;
        private string _containerType;
        private string _containerSize;
        private string _containerHeight;
        private string _containerNo;
        private string _fullEmpty;
        private string _disLodKind;
        private string _loadingListNo;
        private string _dischargeListNo;
        private string _loadingParmitDate;
        private string _dischargeParmitDate;

        /// <summary>
        /// デフォルトコンストラクタ
        /// </summary>
        public LstSnd()
        {
            SplitData("");
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public LstSnd(string data)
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
            index = CutData(dataArray, ref _shipperCode, index, MessageLength.EdiLenShipperCode);
            index = CutData(dataArray, ref _callSign, index, MessageLength.EdiLenCallSign);
            index = CutData(dataArray, ref _expImpVoyageNoTerminal, index, MessageLength.EdiLenExpImpVoyageNoTerminal);
            index = CutData(dataArray, ref _expImpVoyageNoEdi, index, MessageLength.EdiLenExpImpVoyageNoEdi);
            index = CutData(dataArray, ref _containerType, index, MessageLength.EdiLenContainerType);
            index = CutData(dataArray, ref _containerSize, index, MessageLength.EdiLenContainerSize);
            index = CutData(dataArray, ref _containerHeight, index, MessageLength.EdiLenContainerHeight);
            index = CutData(dataArray, ref _containerNo, index, MessageLength.EdiLenContainerNo);
            index = CutData(dataArray, ref _fullEmpty, index, MessageLength.EdiLenFullEmpty);
            index = CutData(dataArray, ref _disLodKind, index, MessageLength.EdiLenDisLodKind);
            index = CutData(dataArray, ref _loadingListNo, index, MessageLength.EdiLenLoadingListNo);
            index = CutData(dataArray, ref _dischargeListNo, index, MessageLength.EdiLenDischargeListNo);
            index = CutData(dataArray, ref _loadingParmitDate, index, MessageLength.EdiLenLoadingParmitDate);
            index = CutData(dataArray, ref _dischargeParmitDate, index, MessageLength.EdiLenDischargeParmitDate);
            //var sCrlf = "";
            //index = CutData(dataArray, ref sCrlf, index, MessageLength.CommonCrLf);
            MsgLength = index - startIndex;
        }

        public string RegistKind { get { return _registKind; } set { _registKind = AdjustData(value, MessageLength.EdiLenRegistKind); } }
        public string TerminalCode { get { return _terminalCode; } set { _terminalCode = AdjustData(value, MessageLength.EdiLenTerminalCode); } }
        public string ShipperCode { get { return _shipperCode; } set { _shipperCode = AdjustData(value, MessageLength.EdiLenShipperCode); } }
        public string CallSign { get { return _callSign; } set { _callSign = AdjustData(value, MessageLength.EdiLenCallSign); } }
        public string ExpImpVoyageNoTerminal { get { return _expImpVoyageNoTerminal; } set { _expImpVoyageNoTerminal = AdjustData(value, MessageLength.EdiLenExpImpVoyageNoTerminal); } }
        public string ExpImpVoyageNoEdi { get { return _expImpVoyageNoEdi; } set { _expImpVoyageNoEdi = AdjustData(value, MessageLength.EdiLenExpImpVoyageNoEdi); } }
        public string ContainerType { get { return _containerType; } set { _containerType = AdjustData(value, MessageLength.EdiLenContainerType); } }
        public string ContainerSize { get { return _containerSize; } set { _containerSize = AdjustData(value, MessageLength.EdiLenContainerSize); } }
        public string ContainerHeight { get { return _containerHeight; } set { _containerHeight = AdjustData(value, MessageLength.EdiLenContainerHeight); } }
        public string ContainerNo { get { return _containerNo; } set { _containerNo = AdjustData(value, MessageLength.EdiLenContainerNo); } }
        public string FullEmpty { get { return _fullEmpty; } set { _fullEmpty = AdjustData(value, MessageLength.EdiLenFullEmpty); } }
        public string DisLodKind { get { return _disLodKind; } set { _disLodKind = AdjustData(value, MessageLength.EdiLenDisLodKind); } }
        public string LoadingListNo { get { return _loadingListNo; } set { _loadingListNo = AdjustData(value, MessageLength.EdiLenLoadingListNo); } }
        public string DischargeListNo { get { return _dischargeListNo; } set { _dischargeListNo = AdjustData(value, MessageLength.EdiLenDischargeListNo); } }
        public string LoadingParmitDate { get { return _loadingParmitDate; } set { _loadingParmitDate = AdjustData(value, MessageLength.EdiLenLoadingParmitDate); } }
        public string DischargeParmitDate { get { return _dischargeParmitDate; } set { _dischargeParmitDate = AdjustData(value, MessageLength.EdiLenDischargeParmitDate); } }

        /// <summary>
        /// 文字列を返す
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(RegistKind);
            sb.Append(TerminalCode);
            sb.Append(ShipperCode);
            sb.Append(CallSign);
            sb.Append(ExpImpVoyageNoTerminal);
            sb.Append(ExpImpVoyageNoEdi);
            sb.Append(ContainerType);
            sb.Append(ContainerSize);
            sb.Append(ContainerHeight);
            sb.Append(ContainerNo);
            sb.Append(FullEmpty);
            sb.Append(DisLodKind);
            sb.Append(LoadingListNo);
            sb.Append(DischargeListNo);
            sb.Append(LoadingParmitDate);
            sb.Append(DischargeParmitDate);
            //sb.Append(Environment.NewLine);
            return sb.ToString();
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
            ret.FreightformCd = FullEmpty.TrimEnd();
            ret.ShippingCd = ShipperCode.TrimEnd();
            ret.ImpOrExp = DisLodKind.TrimEnd() == "D" ? 1 : 2; ;

            return ret;
        }
        public MstPermission ToMstPermission()
        {
            var ret = new MstPermission();

            ret.ContainerNo = ContainerNo.TrimEnd();
            ret.LdListNo = LoadingListNo.TrimEnd();
            ret.DsListNo = DischargeListNo.TrimEnd();
            ret.LdListDate = LoadingParmitDate.ToDate();
            ret.DsListDate = DischargeParmitDate.ToDate();
            ret.ImpOrExp = DisLodKind.TrimEnd() == "D" ? 1 : 2; ;

            return ret;
        }
    }
}
