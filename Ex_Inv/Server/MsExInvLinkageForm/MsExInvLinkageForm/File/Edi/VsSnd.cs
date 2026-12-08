using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Edi;

namespace MsExInvLinkage
{
    internal class VsSnd : EdiBase
    {
        private string _registKind;
        private string _terminalCode;
        private string _shipperCode;
        private string _callSign;
        private string _vesselCode;
        private string _exportVoyageNoShipper;
        private string _importVoyageNoShipper;
        private string _exportVoyageNoTerminal;
        private string _importVoyageNoTerminal;
        private string _exportVoyageNoShipperLocal;
        private string _importVoyageNoShipperLocal;
        private string _eta;
        private string _etd;
        private string _ata;
        private string _atd;
        private string _portOfEntry;
        private string _offdockFlag;
        private string _domesticShipFlag;
        private string _mainShipShipperFlag;
        private string _lineCode;


        /// <summary>
        /// デフォルトコンストラクタ
        /// </summary>
        public VsSnd()
        {
            SplitData("");
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public VsSnd(string data)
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
            index = CutData(dataArray, ref _vesselCode, index, MessageLength.EdiLenVesselCode);
            index = CutData(dataArray, ref _exportVoyageNoShipper, index, MessageLength.EdiLenExportVoyageNoShipper);
            index = CutData(dataArray, ref _importVoyageNoShipper, index, MessageLength.EdiLenImportVoyageNoShipper);
            index = CutData(dataArray, ref _exportVoyageNoTerminal, index, MessageLength.EdiLenExportVoyageNoTerminal);
            index = CutData(dataArray, ref _importVoyageNoTerminal, index, MessageLength.EdiLenImportVoyageNoTerminal);
            index = CutData(dataArray, ref _exportVoyageNoShipperLocal, index, MessageLength.EdiLenExportVoyageNoShipper);
            index = CutData(dataArray, ref _importVoyageNoShipperLocal, index, MessageLength.EdiLenImportVoyageNoShipper);
            index = CutData(dataArray, ref _eta, index, MessageLength.EdiLenEta);
            index = CutData(dataArray, ref _etd, index, MessageLength.EdiLenEtd);
            index = CutData(dataArray, ref _ata, index, MessageLength.EdiLenAta);
            index = CutData(dataArray, ref _atd, index, MessageLength.EdiLenAtd);
            index = CutData(dataArray, ref _portOfEntry, index, MessageLength.EdiLenPortOfEntry);
            index = CutData(dataArray, ref _offdockFlag, index, MessageLength.EdiLenOffdockFlag);
            index = CutData(dataArray, ref _domesticShipFlag, index, MessageLength.EdiLenDomesticShipFlag);
            index = CutData(dataArray, ref _mainShipShipperFlag, index, MessageLength.EdiLenFlag);
            index = CutData(dataArray, ref _lineCode, index, MessageLength.EdiLenLine);
            //var sCrlf = "";
            //index = CutData(dataArray, ref sCrlf, index, MessageLength.CommonCrLf);
            MsgLength = index - startIndex;
        }

        public string RegistKind { get { return _registKind; } set { _registKind = AdjustData(value, MessageLength.EdiLenRegistKind); } }
        public string TerminalCode { get { return _terminalCode; } set { _terminalCode = AdjustData(value, MessageLength.EdiLenTerminalCode); } }
        public string ShipperCode { get { return _shipperCode; } set { _shipperCode = AdjustData(value, MessageLength.EdiLenShipperCode); } }
        public string CallSign { get { return _callSign; } set { _callSign = AdjustData(value, MessageLength.EdiLenCallSign); } }
        public string VesselCode { get { return _vesselCode; } set { _vesselCode = AdjustData(value, MessageLength.EdiLenVesselCode); } }
        public string ExportVoyageNoShipper { get { return _exportVoyageNoShipper; } set { _exportVoyageNoShipper = AdjustData(value, MessageLength.EdiLenExportVoyageNoShipper); } }
        public string ImportVoyageNoShipper { get { return _importVoyageNoShipper; } set { _importVoyageNoShipper = AdjustData(value, MessageLength.EdiLenImportVoyageNoShipper); } }
        public string ExportVoyageNoTerminal { get { return _exportVoyageNoTerminal; } set { _exportVoyageNoTerminal = AdjustData(value, MessageLength.EdiLenExportVoyageNoTerminal); } }
        public string ImportVoyageNoTerminal { get { return _importVoyageNoTerminal; } set { _importVoyageNoTerminal = AdjustData(value, MessageLength.EdiLenImportVoyageNoTerminal); } }
        public string ExportVoyageNoShipperLocal { get { return _exportVoyageNoShipperLocal; } set { _exportVoyageNoShipperLocal = AdjustData(value, MessageLength.EdiLenExportVoyageNoShipper); } }
        public string ImportVoyageNoShipperLocal { get { return _importVoyageNoShipperLocal; } set { _importVoyageNoShipperLocal = AdjustData(value, MessageLength.EdiLenImportVoyageNoShipper); } }
        public string Eta { get { return _eta; } set { _eta = AdjustData(value, MessageLength.EdiLenEta); } }
        public string Etd { get { return _etd; } set { _etd = AdjustData(value, MessageLength.EdiLenEtd); } }
        public string Ata { get { return _ata; } set { _ata = AdjustData(value, MessageLength.EdiLenAta); } }
        public string Atd { get { return _atd; } set { _atd = AdjustData(value, MessageLength.EdiLenAtd); } }
        public string PortOfEntry { get { return _portOfEntry; } set { _portOfEntry = AdjustData(value, MessageLength.EdiLenPortOfEntry); } }
        public string OffdockFlag { get { return _offdockFlag; } set { _offdockFlag = AdjustData(value, MessageLength.EdiLenOffdockFlag); } }
        public string DomesticShipFlag { get { return _domesticShipFlag; } set { _domesticShipFlag = AdjustData(value, MessageLength.EdiLenDomesticShipFlag); } }
        public string MainShipShipperFlag { get { return _mainShipShipperFlag; } set { _mainShipShipperFlag = AdjustData(value, MessageLength.EdiLenFlag); } }
        public string LineCode { get { return _lineCode; } set { _lineCode = AdjustData(value, MessageLength.EdiLenLine); } }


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
            sb.Append(VesselCode);
            sb.Append(ExportVoyageNoShipper);
            sb.Append(ImportVoyageNoShipper);
            sb.Append(ExportVoyageNoTerminal);
            sb.Append(ImportVoyageNoTerminal);
            sb.Append(ExportVoyageNoShipperLocal);
            sb.Append(ImportVoyageNoShipperLocal);
            sb.Append(Eta);
            sb.Append(Etd);
            sb.Append(Ata);
            sb.Append(Atd);
            sb.Append(PortOfEntry);
            sb.Append(OffdockFlag);
            sb.Append(DomesticShipFlag);
            sb.Append(MainShipShipperFlag);
            sb.Append(LineCode);
            //sb.Append(Environment.NewLine);
            return sb.ToString();
        }

        public MstPortschedule ToMstPortschedule()
        {
            var ret = new MstPortschedule();

            ret.ShippingCd = ShipperCode.TrimEnd();
            ret.VesselCd = VesselCode.TrimEnd();
            ret.CallSign = CallSign.TrimEnd();
            ret.ImpVoyageNo = ImportVoyageNoTerminal.TrimEnd();
            ret.OperatorImpVoyageNo = ExportVoyageNoShipper.TrimEnd();
            ret.ExpVoyageNo = ExportVoyageNoTerminal.TrimEnd();
            ret.OperatorExpVoyageNo = ImportVoyageNoShipper.TrimEnd();
            ret.LocalExpVoyageNo = ExportVoyageNoShipperLocal.TrimEnd();
            ret.LocalImpVoyageNo = ImportVoyageNoShipperLocal.TrimEnd();

            ret.OperatorCd = "ROKKO";
            if (!string.IsNullOrWhiteSpace(Eta))
            {
                ret.Eta = Eta.ToDate();
            }
            if (!string.IsNullOrWhiteSpace(Etd))
            {
                ret.Etd = Etd.ToDate();
            }
            ret.PortOfCallCd = "JPUKB";
            if (PortOfEntry.TrimEnd() == "R")
            { //YPCS用特殊処理 「R」の場合はオンドック＝RC2
                ret.YardBlockId = "RC2";
            }
            else
            {
                ret.YardBlockId = PortOfEntry.TrimEnd();
            }
            ret.IsOffDock = OffdockFlag.TrimEnd() == "2";
            ret.InnerFlg = DomesticShipFlag.TrimEnd().ToInt();
            ret.RoutesCd=LineCode.TrimEnd();
            return ret;
        }
    }
}
