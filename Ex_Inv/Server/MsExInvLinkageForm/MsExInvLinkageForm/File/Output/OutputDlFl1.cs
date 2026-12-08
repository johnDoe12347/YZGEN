using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Output;

namespace MsExInvLinkage
{
    internal class OutputDlFl1 : EdiBase
    {
        private string _recType;
        private string _cntnrNo;
        private string _cntnrSiz;
        private string _cntnrHgh;
        private string _cntnrTyp;
        private string _cntnrTare;
        private string _material;
        private string _isoCode;
        private string _opeCode;
        private string _opeName;
        private string _flatFoldFlg;
        private string _boeTyp;
        private string _cntrAttrFlg;
        private string _rehandFlg;
        private string _xie;
        private string _bundlFlg;
        private string _bundlMain;
        private string _terminal;
        private string _opeYardCd;
        private string _extYrdCd;
        private string _vslClEx;
        private string _vslClEx_viod;
        private string _void_Flg;
        private string _lPortCd;
        private string _dPortCd1;
        private string _dPortCd2;
        private string _dPortCd3;
        private string _fPortCd;
        private string _por;
        private string _del;
        private string _podName;
        private string _fDest;
        private string _polName;
        private string _delName;
        private string _bst;
        private string _byd;
        private string _dSvcTyp;
        private string _lsvctyp;
        private string _sVslCode;
        private string _sExpVoy;
        private string _sVslDPort1;
        private string _sVslDPort2;
        private string _sVslBst;
        private string _trnspFlg;
        private string _transhipmentPort;
        private string _transhipmentPortName;
        private string _lateRcvFlg;
        private string _hotFlg;
        private string _coastFlg;
        private string _cntnrStat;
        private string _fullEmpty;
        private string _cntnrGW;
        private string _cntnrWCls;
        private string _cntnrMaxWt;
        private string _hndrInst1;
        private string _hndrInst2;
        private string _hndrInst3;
        private string _lodRmk1;
        private string _lodRmk2;
        private string _sndDmgFlg;
        private string _rho;
        private string _setTemp;
        private string _tempLimU;
        private string _tempLimL;
        private string _ventMode;
        private string _ovLengF;
        private string _ovLengA;
        private string _ovWidthR;
        private string _ovWidthL;
        private string _ovHeight;
        private string _shoboFlg;
        private string _sdwStwFlg;
        private string _srtIdntfy;
        private string _rFWaterCool;
        private string _rFVolt;
        private string _rFDatLogr;
        private string _inspTyp1;
        private string _inspTyp2;
        private string _inspTyp3;
        private string _inspDate;
        private string _remark;
        private string _commodity;
        private string _cstmFlg;
        private string _blNo;
        private string _bookingNo;
        private string _sealNo;
        private string _dcompFlg;
        private string _lcompFlg;
        private string _nationalityCode;
        private string _tradeCode;
        private string _trade;
        private string _etdArrivalDate;
        private string _sailingDate;
        private string _departPortCode;
        private string _departPort;
        private string _nextCallingPortCode;
        private string _nextCallingPort;
        private string _optDischPort;
        private string _eventDateTime;
        private string _facilityCode;
        private string _voyageDirection;
        private string _relatedPlacelocationTwoId;
        private string _noOfPackage;
        private string _natureofCargoCode;
        private string _equipmentStatus;
        private string _referenceNo;
        private string _placePort;
        private string _carrierName;
        private string _activityDate;
        private string _activityTime;

        /// <summary>
        /// デフォルトコンストラクタ
        /// </summary>
        public OutputDlFl1()
        {
            SplitData("");
            RecType = "FL1";
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public OutputDlFl1(string data)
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
            index = CutData(dataArray, ref _recType, index, OutputMessageLength.EdiLenRecType);
            index = CutData(dataArray, ref _cntnrNo, index, OutputMessageLength.EdiLenCntnrNo);
            index = CutData(dataArray, ref _cntnrSiz, index, OutputMessageLength.EdiLenCntnrSiz);
            index = CutData(dataArray, ref _cntnrHgh, index, OutputMessageLength.EdiLenCntnrHgh);
            index = CutData(dataArray, ref _cntnrTyp, index, OutputMessageLength.EdiLenCntnrTyp);
            index = CutData(dataArray, ref _cntnrTare, index, OutputMessageLength.EdiLenCntnrTare);
            index = CutData(dataArray, ref _material, index, OutputMessageLength.EdiLenMaterial);
            index = CutData(dataArray, ref _isoCode, index, OutputMessageLength.EdiLenIsoCode);
            index = CutData(dataArray, ref _opeCode, index, OutputMessageLength.EdiLenOpeCode);
            index = CutData(dataArray, ref _opeName, index, OutputMessageLength.EdiLenOpeName);
            index = CutData(dataArray, ref _flatFoldFlg, index, OutputMessageLength.EdiLenFlatFoldFlg);
            index = CutData(dataArray, ref _boeTyp, index, OutputMessageLength.EdiLenBoeTyp);
            index = CutData(dataArray, ref _cntrAttrFlg, index, OutputMessageLength.EdiLenCntrAttrFlg);
            index = CutData(dataArray, ref _rehandFlg, index, OutputMessageLength.EdiLenRehandFlg);
            index = CutData(dataArray, ref _xie, index, OutputMessageLength.EdiLenXie);
            index = CutData(dataArray, ref _bundlFlg, index, OutputMessageLength.EdiLenBundlFlg);
            index = CutData(dataArray, ref _bundlMain, index, OutputMessageLength.EdiLenBundlMain);
            index = CutData(dataArray, ref _terminal, index, OutputMessageLength.EdiLenTerminal);
            index = CutData(dataArray, ref _opeYardCd, index, OutputMessageLength.EdiLenOpeYardCd);
            index = CutData(dataArray, ref _extYrdCd, index, OutputMessageLength.EdiLenExtYrdCd);
            index = CutData(dataArray, ref _vslClEx, index, OutputMessageLength.EdiLenVslClEx);
            index = CutData(dataArray, ref _vslClEx_viod, index, OutputMessageLength.EdiLenVslClEx_viod);
            index = CutData(dataArray, ref _void_Flg, index, OutputMessageLength.EdiLenVoid_Flg);
            index = CutData(dataArray, ref _lPortCd, index, OutputMessageLength.EdiLenLPortCd);
            index = CutData(dataArray, ref _dPortCd1, index, OutputMessageLength.EdiLenDPortCd1);
            index = CutData(dataArray, ref _dPortCd2, index, OutputMessageLength.EdiLenDPortCd2);
            index = CutData(dataArray, ref _dPortCd3, index, OutputMessageLength.EdiLenDPortCd3);
            index = CutData(dataArray, ref _fPortCd, index, OutputMessageLength.EdiLenFPortCd);
            index = CutData(dataArray, ref _por, index, OutputMessageLength.EdiLenPor);
            index = CutData(dataArray, ref _del, index, OutputMessageLength.EdiLenDel);
            index = CutData(dataArray, ref _podName, index, OutputMessageLength.EdiLenPodName);
            index = CutData(dataArray, ref _fDest, index, OutputMessageLength.EdiLenFDest);
            index = CutData(dataArray, ref _polName, index, OutputMessageLength.EdiLenPolName);
            index = CutData(dataArray, ref _delName, index, OutputMessageLength.EdiLenDelName);
            index = CutData(dataArray, ref _bst, index, OutputMessageLength.EdiLenBst);
            index = CutData(dataArray, ref _byd, index, OutputMessageLength.EdiLenByd);
            index = CutData(dataArray, ref _dSvcTyp, index, OutputMessageLength.EdiLenDSvcTyp);
            index = CutData(dataArray, ref _lsvctyp, index, OutputMessageLength.EdiLenLsvctyp);
            index = CutData(dataArray, ref _sVslCode, index, OutputMessageLength.EdiLenSVslCode);
            index = CutData(dataArray, ref _sExpVoy, index, OutputMessageLength.EdiLenSExpVoy);
            index = CutData(dataArray, ref _sVslDPort1, index, OutputMessageLength.EdiLenSVslDPort1);
            index = CutData(dataArray, ref _sVslDPort2, index, OutputMessageLength.EdiLenSVslDPort2);
            index = CutData(dataArray, ref _sVslBst, index, OutputMessageLength.EdiLenSVslBst);
            index = CutData(dataArray, ref _trnspFlg, index, OutputMessageLength.EdiLenTrnspFlg);
            index = CutData(dataArray, ref _transhipmentPort, index, OutputMessageLength.EdiLenTranshipmentPortShort);
            index = CutData(dataArray, ref _transhipmentPortName, index, OutputMessageLength.EdiLenTranshipmentPortName);
            index = CutData(dataArray, ref _lateRcvFlg, index, OutputMessageLength.EdiLenLateRcvFlg);
            index = CutData(dataArray, ref _hotFlg, index, OutputMessageLength.EdiLenHotFlg);
            index = CutData(dataArray, ref _coastFlg, index, OutputMessageLength.EdiLenCoastFlg);
            index = CutData(dataArray, ref _cntnrStat, index, OutputMessageLength.EdiLenCntnrStat);
            index = CutData(dataArray, ref _fullEmpty, index, OutputMessageLength.EdiLenFullEmpty);
            index = CutData(dataArray, ref _cntnrGW, index, OutputMessageLength.EdiLenCntnrGW);
            index = CutData(dataArray, ref _cntnrWCls, index, OutputMessageLength.EdiLenCntnrWCls);
            index = CutData(dataArray, ref _cntnrMaxWt, index, OutputMessageLength.EdiLenCntnrMaxWt);
            index = CutData(dataArray, ref _hndrInst1, index, OutputMessageLength.EdiLenHndrInst1);
            index = CutData(dataArray, ref _hndrInst2, index, OutputMessageLength.EdiLenHndrInst2);
            index = CutData(dataArray, ref _hndrInst3, index, OutputMessageLength.EdiLenHndrInst3);
            index = CutData(dataArray, ref _lodRmk1, index, OutputMessageLength.EdiLenLodRmk1);
            index = CutData(dataArray, ref _lodRmk2, index, OutputMessageLength.EdiLenLodRmk2);
            index = CutData(dataArray, ref _sndDmgFlg, index, OutputMessageLength.EdiLenSndDmgFlg);
            index = CutData(dataArray, ref _rho, index, OutputMessageLength.EdiLenRho);
            index = CutData(dataArray, ref _setTemp, index, OutputMessageLength.EdiLenSetTemp);
            index = CutData(dataArray, ref _tempLimU, index, OutputMessageLength.EdiLenTempLimU);
            index = CutData(dataArray, ref _tempLimL, index, OutputMessageLength.EdiLenTempLimL);
            index = CutData(dataArray, ref _ventMode, index, OutputMessageLength.EdiLenVentMode);
            index = CutData(dataArray, ref _ovLengF, index, OutputMessageLength.EdiLenOvLengF);
            index = CutData(dataArray, ref _ovLengA, index, OutputMessageLength.EdiLenOvLengA);
            index = CutData(dataArray, ref _ovWidthR, index, OutputMessageLength.EdiLenOvWidthR);
            index = CutData(dataArray, ref _ovWidthL, index, OutputMessageLength.EdiLenOvWidthL);
            index = CutData(dataArray, ref _ovHeight, index, OutputMessageLength.EdiLenOvHeight);
            index = CutData(dataArray, ref _shoboFlg, index, OutputMessageLength.EdiLenShoboFlg);
            index = CutData(dataArray, ref _sdwStwFlg, index, OutputMessageLength.EdiLenSdwStwFlg);
            index = CutData(dataArray, ref _srtIdntfy, index, OutputMessageLength.EdiLenSrtIdntfy);
            index = CutData(dataArray, ref _rFWaterCool, index, OutputMessageLength.EdiLenRFWaterCool);
            index = CutData(dataArray, ref _rFVolt, index, OutputMessageLength.EdiLenRFVolt);
            index = CutData(dataArray, ref _rFDatLogr, index, OutputMessageLength.EdiLenRFDatLogr);
            index = CutData(dataArray, ref _inspTyp1, index, OutputMessageLength.EdiLenInspTyp);
            index = CutData(dataArray, ref _inspDate, index, OutputMessageLength.EdiLenInspDate);
            index = CutData(dataArray, ref _remark, index, OutputMessageLength.EdiLenRemarkLong);
            index = CutData(dataArray, ref _commodity, index, OutputMessageLength.EdiLenCommodityShort);
            index = CutData(dataArray, ref _cstmFlg, index, OutputMessageLength.EdiLenCstmFlg);
            index = CutData(dataArray, ref _blNo, index, OutputMessageLength.EdiLenBlNo);
            index = CutData(dataArray, ref _bookingNo, index, OutputMessageLength.EdiLenBookingNoLong);
            index = CutData(dataArray, ref _sealNo, index, OutputMessageLength.EdiLenSealNo);
            index = CutData(dataArray, ref _dcompFlg, index, OutputMessageLength.EdiLenDcompFlg);
            index = CutData(dataArray, ref _lcompFlg, index, OutputMessageLength.EdiLenLcompFlg);
            index = CutData(dataArray, ref _nationalityCode, index, OutputMessageLength.EdiLenNationalityCode);
            index = CutData(dataArray, ref _tradeCode, index, OutputMessageLength.EdiLenTradeCode);
            index = CutData(dataArray, ref _trade, index, OutputMessageLength.EdiLenTrade);
            index = CutData(dataArray, ref _etdArrivalDate, index, OutputMessageLength.EdiLenEtdArrivalDate);
            index = CutData(dataArray, ref _sailingDate, index, OutputMessageLength.EdiLenSailingDate);
            index = CutData(dataArray, ref _departPortCode, index, OutputMessageLength.EdiLenDepartPortCode);
            index = CutData(dataArray, ref _departPort, index, OutputMessageLength.EdiLenDepartPort);
            index = CutData(dataArray, ref _nextCallingPortCode, index, OutputMessageLength.EdiLenNextCallingPortCode);
            index = CutData(dataArray, ref _nextCallingPort, index, OutputMessageLength.EdiLenNextCallingPort);
            index = CutData(dataArray, ref _optDischPort, index, OutputMessageLength.EdiLenOptDischPort);
            index = CutData(dataArray, ref _eventDateTime, index, OutputMessageLength.EdiLenEventDateTime);
            index = CutData(dataArray, ref _facilityCode, index, OutputMessageLength.EdiLenFacilityCode);
            index = CutData(dataArray, ref _voyageDirection, index, OutputMessageLength.EdiLenvoyageDirection);
            index = CutData(dataArray, ref _relatedPlacelocationTwoId, index, OutputMessageLength.EdiLenRelatedPlacelocationTwoId);
            index = CutData(dataArray, ref _noOfPackage, index, OutputMessageLength.EdiLenNoOfPackage);
            index = CutData(dataArray, ref _natureofCargoCode, index, OutputMessageLength.EdiLenNatureofCargoCode);
            index = CutData(dataArray, ref _equipmentStatus, index, OutputMessageLength.EdiLenEquipmentStatus);
            index = CutData(dataArray, ref _referenceNo, index, OutputMessageLength.EdiLenReferenceNo);
            index = CutData(dataArray, ref _placePort, index, OutputMessageLength.EdiLenPlacePort);
            index = CutData(dataArray, ref _carrierName, index, OutputMessageLength.EdiLenCarrierName);
            index = CutData(dataArray, ref _activityDate, index, OutputMessageLength.EdiLenActivityDate);
            index = CutData(dataArray, ref _activityTime, index, OutputMessageLength.EdiLenActivityTime);

            //var sCrlf = "";
            //index = CutData(dataArray, ref sCrlf, index, MessageLength.CommonCrLf);
            MsgLength = index - startIndex;
        }

        public string RecType { get { return _recType; } set { _recType = AdjustData(value, OutputMessageLength.EdiLenRecType); } }
        public string CntnrNo { get { return _cntnrNo; } set { _cntnrNo = AdjustData(value, OutputMessageLength.EdiLenCntnrNo); } }
        public string CntnrSiz { get { return _cntnrSiz; } set { _cntnrSiz = AdjustData(value, OutputMessageLength.EdiLenCntnrSiz); } }
        public string CntnrHgh { get { return _cntnrHgh; } set { _cntnrHgh = AdjustData(value, OutputMessageLength.EdiLenCntnrHgh); } }
        public string CntnrTyp { get { return _cntnrTyp; } set { _cntnrTyp = AdjustData(value, OutputMessageLength.EdiLenCntnrTyp); } }
        public string CntnrTare { get { return _cntnrTare; } set { _cntnrTare = AdjustData(value, OutputMessageLength.EdiLenCntnrTare); } }
        public string Material { get { return _material; } set { _material = AdjustData(value, OutputMessageLength.EdiLenMaterial); } }
        public string IsoCode { get { return _isoCode; } set { _isoCode = AdjustData(value, OutputMessageLength.EdiLenIsoCode); } }
        public string OpeCode { get { return _opeCode; } set { _opeCode = AdjustData(value, OutputMessageLength.EdiLenOpeCode); } }
        public string OpeName { get { return _opeName; } set { _opeName = AdjustData(value, OutputMessageLength.EdiLenOpeName); } }
        public string FlatFoldFlg { get { return _flatFoldFlg; } set { _flatFoldFlg = AdjustData(value, OutputMessageLength.EdiLenFlatFoldFlg); } }
        public string BoeTyp { get { return _boeTyp; } set { _boeTyp = AdjustData(value, OutputMessageLength.EdiLenBoeTyp); } }
        public string CntrAttrFlg { get { return _cntrAttrFlg; } set { _cntrAttrFlg = AdjustData(value, OutputMessageLength.EdiLenCntrAttrFlg); } }
        public string RehandFlg { get { return _rehandFlg; } set { _rehandFlg = AdjustData(value, OutputMessageLength.EdiLenRehandFlg); } }
        public string Xie { get { return _xie; } set { _xie = AdjustData(value, OutputMessageLength.EdiLenXie); } }
        public string BundlFlg { get { return _bundlFlg; } set { _bundlFlg = AdjustData(value, OutputMessageLength.EdiLenBundlFlg); } }
        public string BundlMain { get { return _bundlMain; } set { _bundlMain = AdjustData(value, OutputMessageLength.EdiLenBundlMain); } }
        public string Terminal { get { return _terminal; } set { _terminal = AdjustData(value, OutputMessageLength.EdiLenTerminal); } }
        public string OpeYardCd { get { return _opeYardCd; } set { _opeYardCd = AdjustData(value, OutputMessageLength.EdiLenOpeYardCd); } }
        public string ExtYrdCd { get { return _extYrdCd; } set { _extYrdCd = AdjustData(value, OutputMessageLength.EdiLenExtYrdCd); } }
        public string VslClEx { get { return _vslClEx; } set { _vslClEx = AdjustData(value, OutputMessageLength.EdiLenVslClEx); } }
        public string VslClEx_viod { get { return _vslClEx_viod; } set { _vslClEx_viod = AdjustData(value, OutputMessageLength.EdiLenVslClEx_viod); } }
        public string Void_Flg { get { return _void_Flg; } set { _void_Flg = AdjustData(value, OutputMessageLength.EdiLenVoid_Flg); } }
        public string LPortCd { get { return _lPortCd; } set { _lPortCd = AdjustData(value, OutputMessageLength.EdiLenLPortCd); } }
        public string DPortCd1 { get { return _dPortCd1; } set { _dPortCd1 = AdjustData(value, OutputMessageLength.EdiLenDPortCd1); } }
        public string DPortCd2 { get { return _dPortCd2; } set { _dPortCd2 = AdjustData(value, OutputMessageLength.EdiLenDPortCd2); } }
        public string DPortCd3 { get { return _dPortCd3; } set { _dPortCd3 = AdjustData(value, OutputMessageLength.EdiLenDPortCd3); } }
        public string FPortCd { get { return _fPortCd; } set { _fPortCd = AdjustData(value, OutputMessageLength.EdiLenFPortCd); } }
        public string Por { get { return _por; } set { _por = AdjustData(value, OutputMessageLength.EdiLenPor); } }
        public string Del { get { return _del; } set { _del = AdjustData(value, OutputMessageLength.EdiLenDel); } }
        public string PodName { get { return _podName; } set { _podName = AdjustData(value, OutputMessageLength.EdiLenPodName); } }
        public string FDest { get { return _fDest; } set { _fDest = AdjustData(value, OutputMessageLength.EdiLenFDest); } }
        public string PolName { get { return _polName; } set { _polName = AdjustData(value, OutputMessageLength.EdiLenPolName); } }
        public string DelName { get { return _delName; } set { _delName = AdjustData(value, OutputMessageLength.EdiLenDelName); } }
        public string Bst { get { return _bst; } set { _bst = AdjustData(value, OutputMessageLength.EdiLenBst); } }
        public string Byd { get { return _byd; } set { _byd = AdjustData(value, OutputMessageLength.EdiLenByd); } }
        public string DSvcTyp { get { return _dSvcTyp; } set { _dSvcTyp = AdjustData(value, OutputMessageLength.EdiLenDSvcTyp); } }
        public string Lsvctyp { get { return _lsvctyp; } set { _lsvctyp = AdjustData(value, OutputMessageLength.EdiLenLsvctyp); } }
        public string SVslCode { get { return _sVslCode; } set { _sVslCode = AdjustData(value, OutputMessageLength.EdiLenSVslCode); } }
        public string SExpVoy { get { return _sExpVoy; } set { _sExpVoy = AdjustData(value, OutputMessageLength.EdiLenSExpVoy); } }
        public string SVslDPort1 { get { return _sVslDPort1; } set { _sVslDPort1 = AdjustData(value, OutputMessageLength.EdiLenSVslDPort1); } }
        public string SVslDPort2 { get { return _sVslDPort2; } set { _sVslDPort2 = AdjustData(value, OutputMessageLength.EdiLenSVslDPort2); } }
        public string SVslBst { get { return _sVslBst; } set { _sVslBst = AdjustData(value, OutputMessageLength.EdiLenSVslBst); } }
        public string TrnspFlg { get { return _trnspFlg; } set { _trnspFlg = AdjustData(value, OutputMessageLength.EdiLenTrnspFlg); } }
        public string TranshipmentPort { get { return _transhipmentPort; } set { _transhipmentPort = AdjustData(value, OutputMessageLength.EdiLenTranshipmentPortShort); } }
        public string TranshipmentPortName { get { return _transhipmentPortName; } set { _transhipmentPortName = AdjustData(value, OutputMessageLength.EdiLenTranshipmentPortName); } }
        public string LateRcvFlg { get { return _lateRcvFlg; } set { _lateRcvFlg = AdjustData(value, OutputMessageLength.EdiLenLateRcvFlg); } }
        public string HotFlg { get { return _hotFlg; } set { _hotFlg = AdjustData(value, OutputMessageLength.EdiLenHotFlg); } }
        public string CoastFlg { get { return _coastFlg; } set { _coastFlg = AdjustData(value, OutputMessageLength.EdiLenCoastFlg); } }
        public string CntnrStat { get { return _cntnrStat; } set { _cntnrStat = AdjustData(value, OutputMessageLength.EdiLenCntnrStat); } }
        public string FullEmpty { get { return _fullEmpty; } set { _fullEmpty = AdjustData(value, OutputMessageLength.EdiLenFullEmpty); } }
        public string CntnrGW { get { return _cntnrGW; } set { _cntnrGW = AdjustData(value, OutputMessageLength.EdiLenCntnrGW); } }
        public string CntnrWCls { get { return _cntnrWCls; } set { _cntnrWCls = AdjustData(value, OutputMessageLength.EdiLenCntnrWCls); } }
        public string CntnrMaxWt { get { return _cntnrMaxWt; } set { _cntnrMaxWt = AdjustData(value, OutputMessageLength.EdiLenCntnrMaxWt); } }
        public string HndrInst1 { get { return _hndrInst1; } set { _hndrInst1 = AdjustData(value, OutputMessageLength.EdiLenHndrInst1); } }
        public string HndrInst2 { get { return _hndrInst2; } set { _hndrInst2 = AdjustData(value, OutputMessageLength.EdiLenHndrInst2); } }
        public string HndrInst3 { get { return _hndrInst3; } set { _hndrInst3 = AdjustData(value, OutputMessageLength.EdiLenHndrInst3); } }
        public string LodRmk1 { get { return _lodRmk1; } set { _lodRmk1 = AdjustData(value, OutputMessageLength.EdiLenLodRmk1); } }
        public string LodRmk2 { get { return _lodRmk2; } set { _lodRmk2 = AdjustData(value, OutputMessageLength.EdiLenLodRmk2); } }
        public string SndDmgFlg { get { return _sndDmgFlg; } set { _sndDmgFlg = AdjustData(value, OutputMessageLength.EdiLenSndDmgFlg); } }
        public string Rho { get { return _rho; } set { _rho = AdjustData(value, OutputMessageLength.EdiLenRho); } }
        public string SetTemp { get { return _setTemp; } set { _setTemp = AdjustData(value, OutputMessageLength.EdiLenSetTemp); } }
        public string TempLimU { get { return _tempLimU; } set { _tempLimU = AdjustData(value, OutputMessageLength.EdiLenTempLimU); } }
        public string TempLimL { get { return _tempLimL; } set { _tempLimL = AdjustData(value, OutputMessageLength.EdiLenTempLimL); } }
        public string VentMode { get { return _ventMode; } set { _ventMode = AdjustData(value, OutputMessageLength.EdiLenVentMode); } }
        public string OvLengF { get { return _ovLengF; } set { _ovLengF = AdjustData(value, OutputMessageLength.EdiLenOvLengF); } }
        public string OvLengA { get { return _ovLengA; } set { _ovLengA = AdjustData(value, OutputMessageLength.EdiLenOvLengA); } }
        public string OvWidthR { get { return _ovWidthR; } set { _ovWidthR = AdjustData(value, OutputMessageLength.EdiLenOvWidthR); } }
        public string OvWidthL { get { return _ovWidthL; } set { _ovWidthL = AdjustData(value, OutputMessageLength.EdiLenOvWidthL); } }
        public string OvHeight { get { return _ovHeight; } set { _ovHeight = AdjustData(value, OutputMessageLength.EdiLenOvHeight); } }
        public string ShoboFlg { get { return _shoboFlg; } set { _shoboFlg = AdjustData(value, OutputMessageLength.EdiLenShoboFlg); } }
        public string SdwStwFlg { get { return _sdwStwFlg; } set { _sdwStwFlg = AdjustData(value, OutputMessageLength.EdiLenSdwStwFlg); } }
        public string SrtIdntfy { get { return _srtIdntfy; } set { _srtIdntfy = AdjustData(value, OutputMessageLength.EdiLenSrtIdntfy); } }
        public string RFWaterCool { get { return _rFWaterCool; } set { _rFWaterCool = AdjustData(value, OutputMessageLength.EdiLenRFWaterCool); } }
        public string RFVolt { get { return _rFVolt; } set { _rFVolt = AdjustData(value, OutputMessageLength.EdiLenRFVolt); } }
        public string RFDatLogr { get { return _rFDatLogr; } set { _rFDatLogr = AdjustData(value, OutputMessageLength.EdiLenRFDatLogr); } }
        public string InspTyp1 { get { return _inspTyp1; } set { _inspTyp1 = AdjustData(value, OutputMessageLength.EdiLenInspTyp); } }
        public string InspTyp2 { get { return _inspTyp2; } set { _inspTyp2 = AdjustData(value, OutputMessageLength.EdiLenInspTyp); } }
        public string InspTyp3 { get { return _inspTyp3; } set { _inspTyp3 = AdjustData(value, OutputMessageLength.EdiLenInspTyp); } }
        public string InspDate { get { return _inspDate; } set { _inspDate = AdjustData(value, OutputMessageLength.EdiLenInspDate); } }
        public string Remark { get { return _remark; } set { _remark = AdjustData(value, OutputMessageLength.EdiLenRemarkLong); } }
        public string Commodity { get { return _commodity; } set { _commodity = AdjustData(value, OutputMessageLength.EdiLenCommodityShort); } }
        public string CstmFlg { get { return _cstmFlg; } set { _cstmFlg = AdjustData(value, OutputMessageLength.EdiLenCstmFlg); } }
        public string BlNo { get { return _blNo; } set { _blNo = AdjustData(value, OutputMessageLength.EdiLenBlNo); } }
        public string BookingNo { get { return _bookingNo; } set { _bookingNo = AdjustData(value, OutputMessageLength.EdiLenBookingNoLong); } }
        public string SealNo { get { return _sealNo; } set { _sealNo = AdjustData(value, OutputMessageLength.EdiLenSealNo); } }
        public string DcompFlg { get { return _dcompFlg; } set { _dcompFlg = AdjustData(value, OutputMessageLength.EdiLenDcompFlg); } }
        public string LcompFlg { get { return _lcompFlg; } set { _lcompFlg = AdjustData(value, OutputMessageLength.EdiLenLcompFlg); } }
        public string NationalityCode { get { return _nationalityCode; } set { _nationalityCode = AdjustData(value, OutputMessageLength.EdiLenNationalityCode); } }
        public string TradeCode { get { return _tradeCode; } set { _tradeCode = AdjustData(value, OutputMessageLength.EdiLenTradeCode); } }
        public string Trade { get { return _trade; } set { _trade = AdjustData(value, OutputMessageLength.EdiLenTrade); } }
        public string EtdArrivalDate { get { return _etdArrivalDate; } set { _etdArrivalDate = AdjustData(value, OutputMessageLength.EdiLenEtdArrivalDate); } }
        public string SailingDate { get { return _sailingDate; } set { _sailingDate = AdjustData(value, OutputMessageLength.EdiLenSailingDate); } }
        public string DepartPortCode { get { return _departPortCode; } set { _departPortCode = AdjustData(value, OutputMessageLength.EdiLenDepartPortCode); } }
        public string DepartPort { get { return _departPort; } set { _departPort = AdjustData(value, OutputMessageLength.EdiLenDepartPort); } }
        public string NextCallingPortCode { get { return _nextCallingPortCode; } set { _nextCallingPortCode = AdjustData(value, OutputMessageLength.EdiLenNextCallingPortCode); } }
        public string NextCallingPort { get { return _nextCallingPort; } set { _nextCallingPort = AdjustData(value, OutputMessageLength.EdiLenNextCallingPort); } }
        public string OptDischPort { get { return _optDischPort; } set { _optDischPort = AdjustData(value, OutputMessageLength.EdiLenOptDischPort); } }
        public string EventDateTime { get { return _eventDateTime; } set { _eventDateTime = AdjustData(value, OutputMessageLength.EdiLenEventDateTime); } }
        public string FacilityCode { get { return _facilityCode; } set { _facilityCode = AdjustData(value, OutputMessageLength.EdiLenFacilityCode); } }
        public string VoyageDirection { get { return _voyageDirection; } set { _voyageDirection = AdjustData(value, OutputMessageLength.EdiLenvoyageDirection); } }
        public string RelatedPlacelocationTwoId { get { return _relatedPlacelocationTwoId; } set { _relatedPlacelocationTwoId = AdjustData(value, OutputMessageLength.EdiLenRelatedPlacelocationTwoId); } }
        public string NoOfPackage { get { return _noOfPackage; } set { _noOfPackage = AdjustData(value, OutputMessageLength.EdiLenNoOfPackage); } }
        public string NatureofCargoCode { get { return _natureofCargoCode; } set { _natureofCargoCode = AdjustData(value, OutputMessageLength.EdiLenNatureofCargoCode); } }
        public string EquipmentStatus { get { return _equipmentStatus; } set { _equipmentStatus = AdjustData(value, OutputMessageLength.EdiLenEquipmentStatus); } }
        public string ReferenceNo { get { return _referenceNo; } set { _referenceNo = AdjustData(value, OutputMessageLength.EdiLenReferenceNo); } }
        public string PlacePort { get { return _placePort; } set { _placePort = AdjustData(value, OutputMessageLength.EdiLenPlacePort); } }
        public string CarrierName { get { return _carrierName; } set { _carrierName = AdjustData(value, OutputMessageLength.EdiLenCarrierName); } }
        public string ActivityDate { get { return _activityDate; } set { _activityDate = AdjustData(value, OutputMessageLength.EdiLenActivityDate); } }
        public string ActivityTime { get { return _activityTime; } set { _activityTime = AdjustData(value, OutputMessageLength.EdiLenActivityTime); } }

        /// <summary>
        /// 文字列を返す
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(RecType);
            sb.Append(CntnrNo);
            sb.Append(CntnrSiz);
            sb.Append(CntnrHgh);
            sb.Append(CntnrTyp);
            sb.Append(CntnrTare);
            sb.Append(Material);
            sb.Append(IsoCode);
            sb.Append(OpeCode);
            sb.Append(OpeName);
            sb.Append(FlatFoldFlg);
            sb.Append(BoeTyp);
            sb.Append(CntrAttrFlg);
            sb.Append(RehandFlg);
            sb.Append(Xie);
            sb.Append(BundlFlg);
            sb.Append(BundlMain);
            sb.Append(Terminal);
            sb.Append(OpeYardCd);
            sb.Append(ExtYrdCd);
            sb.Append(VslClEx);
            sb.Append(VslClEx_viod);
            sb.Append(Void_Flg);
            sb.Append(LPortCd);
            sb.Append(DPortCd1);
            sb.Append(DPortCd2);
            sb.Append(DPortCd3);
            sb.Append(FPortCd);
            sb.Append(Por);
            sb.Append(Del);
            sb.Append(PodName);
            sb.Append(FDest);
            sb.Append(PolName);
            sb.Append(DelName);
            sb.Append(Bst);
            sb.Append(Byd);
            sb.Append(DSvcTyp);
            sb.Append(Lsvctyp);
            sb.Append(SVslCode);
            sb.Append(SExpVoy);
            sb.Append(SVslDPort1);
            sb.Append(SVslDPort2);
            sb.Append(SVslBst);
            sb.Append(TrnspFlg);
            sb.Append(TranshipmentPort);
            sb.Append(TranshipmentPortName);
            sb.Append(LateRcvFlg);
            sb.Append(HotFlg);
            sb.Append(CoastFlg);
            sb.Append(CntnrStat);
            sb.Append(FullEmpty);
            sb.Append(CntnrGW);
            sb.Append(CntnrWCls);
            sb.Append(CntnrMaxWt);
            sb.Append(HndrInst1);
            sb.Append(HndrInst2);
            sb.Append(HndrInst3);
            sb.Append(LodRmk1);
            sb.Append(LodRmk2);
            sb.Append(SndDmgFlg);
            sb.Append(Rho);
            sb.Append(SetTemp);
            sb.Append(TempLimU);
            sb.Append(TempLimL);
            sb.Append(VentMode);
            sb.Append(OvLengF);
            sb.Append(OvLengA);
            sb.Append(OvWidthR);
            sb.Append(OvWidthL);
            sb.Append(OvHeight);
            sb.Append(ShoboFlg);
            sb.Append(SdwStwFlg);
            sb.Append(SrtIdntfy);
            sb.Append(RFWaterCool);
            sb.Append(RFVolt);
            sb.Append(RFDatLogr);
            sb.Append(InspTyp1);
            sb.Append(InspTyp2);
            sb.Append(InspTyp3);
            sb.Append(InspDate);
            sb.Append(Remark);
            sb.Append(Commodity);
            sb.Append(CstmFlg);
            sb.Append(BlNo);
            sb.Append(BookingNo);
            sb.Append(SealNo);
            sb.Append(DcompFlg);
            sb.Append(LcompFlg);
            sb.Append(NationalityCode);
            sb.Append(TradeCode);
            sb.Append(Trade);
            sb.Append(EtdArrivalDate);
            sb.Append(SailingDate);
            sb.Append(DepartPortCode);
            sb.Append(DepartPort);
            sb.Append(NextCallingPortCode);
            sb.Append(NextCallingPort);
            sb.Append(OptDischPort);
            sb.Append(EventDateTime);
            sb.Append(FacilityCode);
            sb.Append(VoyageDirection);
            sb.Append(RelatedPlacelocationTwoId);
            sb.Append(NoOfPackage);
            sb.Append(NatureofCargoCode);
            sb.Append(EquipmentStatus);
            sb.Append(ReferenceNo);
            sb.Append(PlacePort);
            sb.Append(CarrierName);
            sb.Append(ActivityDate);
            sb.Append(ActivityTime);

            //sb.Append(Environment.NewLine);
            return sb.ToString();
        }
    }
}
