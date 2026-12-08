using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Edi;

namespace MsExInvLinkage
{
    internal class DlcD1Snd : EdiBase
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
        private string _vslClExViod;
        private string _voidFlg;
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
        private string _rfWaterCool;
        private string _rfVolt;
        private string _rfDatLogr;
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
        private string _etdDArrivalDate;
        private string _sailingDate;
        private string _departPortCode;
        private string _departPort;
        private string _nextCallingPortCode;
        private string _nextCallingPort;
        private string _optDischPort;
        private string _eventDateTime;
        private string _facilitycode;
        private string _voyagedirection;
        private string _relatedplaceLocationtwoid;
        private string _noofPackage;
        private string _natureofCargoCode;
        private string _equipmentStatus;
        private string _referenceNo;
        private string _placePort;
        private string _carrierName;
        private string _activitydate;
        private string _activitytime;

        /// <summary>
        /// デフォルトコンストラクタ
        /// </summary>
        public DlcD1Snd()
        {
            SplitData("");
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public DlcD1Snd(string data)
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
            index = CutData(dataArray, ref _recType, index, MessageLength.EdiLenRecType);
            index = CutData(dataArray, ref _cntnrNo, index, MessageLength.EdiLenContainerNo);
            index = CutData(dataArray, ref _cntnrSiz, index, MessageLength.EdiLenContainerSize);
            index = CutData(dataArray, ref _cntnrHgh, index, MessageLength.EdiLenContainerHeight);
            index = CutData(dataArray, ref _cntnrTyp, index, MessageLength.EdiLenCntnrTyp);
            index = CutData(dataArray, ref _cntnrTare, index, MessageLength.EdiLenCntnrTare);
            index = CutData(dataArray, ref _material, index, MessageLength.EdiLenMaterial);
            index = CutData(dataArray, ref _isoCode, index, MessageLength.EdiLenIsoCode);
            index = CutData(dataArray, ref _opeCode, index, MessageLength.EdiLenOpeCode);
            index = CutData(dataArray, ref _opeName, index, MessageLength.EdiLenOpeName);
            index = CutData(dataArray, ref _flatFoldFlg, index, MessageLength.EdiLenFlatFoldFlg);
            index = CutData(dataArray, ref _boeTyp, index, MessageLength.EdiLenBoeTyp);
            index = CutData(dataArray, ref _cntrAttrFlg, index, MessageLength.EdiLenCntrAttrFlg);
            index = CutData(dataArray, ref _rehandFlg, index, MessageLength.EdiLenRehandFlg);
            index = CutData(dataArray, ref _xie, index, MessageLength.EdiLenXie);
            index = CutData(dataArray, ref _bundlFlg, index, MessageLength.EdiLenBundlFlg);
            index = CutData(dataArray, ref _bundlMain, index, MessageLength.EdiLenBundlMain);
            index = CutData(dataArray, ref _terminal, index, MessageLength.EdiLenTerminal);
            index = CutData(dataArray, ref _opeYardCd, index, MessageLength.EdiLenOpeYardCd);
            index = CutData(dataArray, ref _extYrdCd, index, MessageLength.EdiLenExtYrdCd);
            index = CutData(dataArray, ref _vslClEx, index, MessageLength.EdiLenVslClEx);
            index = CutData(dataArray, ref _vslClExViod, index, MessageLength.EdiLenVslClExViod);
            index = CutData(dataArray, ref _voidFlg, index, MessageLength.EdiLenVoidFlg);
            index = CutData(dataArray, ref _lPortCd, index, MessageLength.EdiLenLPortCd);
            index = CutData(dataArray, ref _dPortCd1, index, MessageLength.EdiLenDPortCd1);
            index = CutData(dataArray, ref _dPortCd2, index, MessageLength.EdiLenDPortCd2);
            index = CutData(dataArray, ref _dPortCd3, index, MessageLength.EdiLenDPortCd3);
            index = CutData(dataArray, ref _fPortCd, index, MessageLength.EdiLenFPortCd);
            index = CutData(dataArray, ref _por, index, MessageLength.EdiLenPorCode);
            index = CutData(dataArray, ref _del, index, MessageLength.EdiLenDelCode);
            index = CutData(dataArray, ref _podName, index, MessageLength.EdiLenPodName);
            index = CutData(dataArray, ref _fDest, index, MessageLength.EdiLenFDest);
            index = CutData(dataArray, ref _polName, index, MessageLength.EdiLenPolName);
            index = CutData(dataArray, ref _delName, index, MessageLength.EdiLenDelName);
            index = CutData(dataArray, ref _bst, index, MessageLength.EdiLenBst);
            index = CutData(dataArray, ref _byd, index, MessageLength.EdiLenByd);
            index = CutData(dataArray, ref _dSvcTyp, index, MessageLength.EdiLenDSvcTyp);
            index = CutData(dataArray, ref _lsvctyp, index, MessageLength.EdiLenLsvctyp);
            index = CutData(dataArray, ref _sVslCode, index, MessageLength.EdiLenSVslCode);
            index = CutData(dataArray, ref _sExpVoy, index, MessageLength.EdiLenSExpVoy);
            index = CutData(dataArray, ref _sVslDPort1, index, MessageLength.EdiLenSVslDPort1);
            index = CutData(dataArray, ref _sVslDPort2, index, MessageLength.EdiLenSVslDPort2);
            index = CutData(dataArray, ref _sVslBst, index, MessageLength.EdiLenSVslBst);
            index = CutData(dataArray, ref _trnspFlg, index, MessageLength.EdiLenTrnspFlg);
            index = CutData(dataArray, ref _transhipmentPort, index, MessageLength.EdiLenPort);
            index = CutData(dataArray, ref _transhipmentPortName, index, MessageLength.EdiLenTranshipmentPortName);
            index = CutData(dataArray, ref _lateRcvFlg, index, MessageLength.EdiLenLateRcvFlg);
            index = CutData(dataArray, ref _hotFlg, index, MessageLength.EdiLenHotFlg);
            index = CutData(dataArray, ref _coastFlg, index, MessageLength.EdiLenCoastFlg);
            index = CutData(dataArray, ref _cntnrStat, index, MessageLength.EdiLenCntnrStat);
            index = CutData(dataArray, ref _fullEmpty, index, MessageLength.EdiLenFullEmpty);
            index = CutData(dataArray, ref _cntnrGW, index, MessageLength.EdiLenCntnrGW);
            index = CutData(dataArray, ref _cntnrWCls, index, MessageLength.EdiLenCntnrWCls);
            index = CutData(dataArray, ref _cntnrMaxWt, index, MessageLength.EdiLenCntnrMaxWt);
            index = CutData(dataArray, ref _hndrInst1, index, MessageLength.EdiLenHndrInst1);
            index = CutData(dataArray, ref _hndrInst2, index, MessageLength.EdiLenHndrInst2);
            index = CutData(dataArray, ref _hndrInst3, index, MessageLength.EdiLenHndrInst3);
            index = CutData(dataArray, ref _lodRmk1, index, MessageLength.EdiLenLodRmk1);
            index = CutData(dataArray, ref _lodRmk2, index, MessageLength.EdiLenLodRmk2);
            index = CutData(dataArray, ref _sndDmgFlg, index, MessageLength.EdiLenSndDmgFlg);
            index = CutData(dataArray, ref _rho, index, MessageLength.EdiLenRho);
            index = CutData(dataArray, ref _setTemp, index, MessageLength.EdiLenSetTemp);
            index = CutData(dataArray, ref _tempLimU, index, MessageLength.EdiLenTempLimU);
            index = CutData(dataArray, ref _tempLimL, index, MessageLength.EdiLenTempLimL);
            index = CutData(dataArray, ref _ventMode, index, MessageLength.EdiLenVentMode);
            index = CutData(dataArray, ref _ovLengF, index, MessageLength.EdiLenOvLengF);
            index = CutData(dataArray, ref _ovLengA, index, MessageLength.EdiLenOvLengA);
            index = CutData(dataArray, ref _ovWidthR, index, MessageLength.EdiLenOvWidthR);
            index = CutData(dataArray, ref _ovWidthL, index, MessageLength.EdiLenOvWidthL);
            index = CutData(dataArray, ref _ovHeight, index, MessageLength.EdiLenOvHeight);
            index = CutData(dataArray, ref _shoboFlg, index, MessageLength.EdiLenShoboFlg);
            index = CutData(dataArray, ref _sdwStwFlg, index, MessageLength.EdiLenSdwStwFlg);
            index = CutData(dataArray, ref _srtIdntfy, index, MessageLength.EdiLenSrtIdntfy);
            index = CutData(dataArray, ref _rfWaterCool, index, MessageLength.EdiLenRfWaterCool);
            index = CutData(dataArray, ref _rfVolt, index, MessageLength.EdiLenRfVolt);
            index = CutData(dataArray, ref _rfDatLogr, index, MessageLength.EdiLenRfDatLogr);
            index = CutData(dataArray, ref _inspTyp1, index, MessageLength.EdiLenInspTyp1);
            index = CutData(dataArray, ref _inspTyp2, index, MessageLength.EdiLenInspTyp2);
            index = CutData(dataArray, ref _inspTyp3, index, MessageLength.EdiLenInspTyp3);
            index = CutData(dataArray, ref _inspDate, index, MessageLength.EdiLenInspDate);
            index = CutData(dataArray, ref _remark, index, MessageLength.EdiLenRemark70);
            index = CutData(dataArray, ref _commodity, index, MessageLength.EdiLenCommodity16);
            index = CutData(dataArray, ref _cstmFlg, index, MessageLength.EdiLenCstmFlg);
            index = CutData(dataArray, ref _blNo, index, MessageLength.EdiLenBlNo);
            index = CutData(dataArray, ref _bookingNo, index, MessageLength.EdiLenBookingNo);
            index = CutData(dataArray, ref _sealNo, index, MessageLength.EdiLenSealNo);
            index = CutData(dataArray, ref _dcompFlg, index, MessageLength.EdiLenDcompFlg);
            index = CutData(dataArray, ref _lcompFlg, index, MessageLength.EdiLenLcompFlg);
            index = CutData(dataArray, ref _nationalityCode, index, MessageLength.EdiLenNationalityCode);
            index = CutData(dataArray, ref _tradeCode, index, MessageLength.EdiLenTradeCode);
            index = CutData(dataArray, ref _trade, index, MessageLength.EdiLenTrade);
            index = CutData(dataArray, ref _etdDArrivalDate, index, MessageLength.EdiLenEtdDArrivalDate);
            index = CutData(dataArray, ref _sailingDate, index, MessageLength.EdiLenSailingDate);
            index = CutData(dataArray, ref _departPortCode, index, MessageLength.EdiLenDepartPortCode);
            index = CutData(dataArray, ref _departPort, index, MessageLength.EdiLenDepartPort);
            index = CutData(dataArray, ref _nextCallingPortCode, index, MessageLength.EdiLenNextCallingPortCode);
            index = CutData(dataArray, ref _nextCallingPort, index, MessageLength.EdiLenNextCallingPort);
            index = CutData(dataArray, ref _optDischPort, index, MessageLength.EdiLenOptDischPort);
            index = CutData(dataArray, ref _eventDateTime, index, MessageLength.EdiLenEventDateTime);
            index = CutData(dataArray, ref _facilitycode, index, MessageLength.EdiLenFacilitycode);
            index = CutData(dataArray, ref _voyagedirection, index, MessageLength.EdiLenvoyagedirection);
            index = CutData(dataArray, ref _relatedplaceLocationtwoid, index, MessageLength.EdiLenRelatedplaceLocationtwoid);
            index = CutData(dataArray, ref _noofPackage, index, MessageLength.EdiLenNoofPackage);
            index = CutData(dataArray, ref _natureofCargoCode, index, MessageLength.EdiLenNatureofCargoCode);
            index = CutData(dataArray, ref _equipmentStatus, index, MessageLength.EdiLenEquipmentStatus);
            index = CutData(dataArray, ref _referenceNo, index, MessageLength.EdiLenReferenceNo);
            index = CutData(dataArray, ref _placePort, index, MessageLength.EdiLenPlacePort);
            index = CutData(dataArray, ref _carrierName, index, MessageLength.EdiLenCarrierName);
            index = CutData(dataArray, ref _activitydate, index, MessageLength.EdiLenActivitydate);
            index = CutData(dataArray, ref _activitytime, index, MessageLength.EdiLenActivitytime);
            //var sCrlf = "";
            //index = CutData(dataArray, ref sCrlf, index, MessageLength.CommonCrLf);
            MsgLength = index - startIndex;
        }
        public string RecType { get { return _recType; } set { _recType = AdjustData(value, MessageLength.EdiLenRecType); } }
        public string CntnrNo { get { return _cntnrNo; } set { _cntnrNo = AdjustData(value, MessageLength.EdiLenContainerNo); } }
        public string CntnrSiz { get { return _cntnrSiz; } set { _cntnrSiz = AdjustData(value, MessageLength.EdiLenContainerSize); } }
        public string CntnrHgh { get { return _cntnrHgh; } set { _cntnrHgh = AdjustData(value, MessageLength.EdiLenContainerHeight); } }
        public string CntnrTyp { get { return _cntnrTyp; } set { _cntnrTyp = AdjustData(value, MessageLength.EdiLenCntnrTyp); } }
        public string CntnrTare { get { return _cntnrTare; } set { _cntnrTare = AdjustData(value, MessageLength.EdiLenCntnrTare); } }
        public string Material { get { return _material; } set { _material = AdjustData(value, MessageLength.EdiLenMaterial); } }
        public string IsoCode { get { return _isoCode; } set { _isoCode = AdjustData(value, MessageLength.EdiLenIsoCode); } }
        public string OpeCode { get { return _opeCode; } set { _opeCode = AdjustData(value, MessageLength.EdiLenOpeCode); } }
        public string OpeName { get { return _opeName; } set { _opeName = AdjustData(value, MessageLength.EdiLenOpeName); } }
        public string FlatFoldFlg { get { return _flatFoldFlg; } set { _flatFoldFlg = AdjustData(value, MessageLength.EdiLenFlatFoldFlg); } }
        public string BoeTyp { get { return _boeTyp; } set { _boeTyp = AdjustData(value, MessageLength.EdiLenBoeTyp); } }
        public string CntrAttrFlg { get { return _cntrAttrFlg; } set { _cntrAttrFlg = AdjustData(value, MessageLength.EdiLenCntrAttrFlg); } }
        public string RehandFlg { get { return _rehandFlg; } set { _rehandFlg = AdjustData(value, MessageLength.EdiLenRehandFlg); } }
        public string Xie { get { return _xie; } set { _xie = AdjustData(value, MessageLength.EdiLenXie); } }
        public string BundlFlg { get { return _bundlFlg; } set { _bundlFlg = AdjustData(value, MessageLength.EdiLenBundlFlg); } }
        public string BundlMain { get { return _bundlMain; } set { _bundlMain = AdjustData(value, MessageLength.EdiLenBundlMain); } }
        public string Terminal { get { return _terminal; } set { _terminal = AdjustData(value, MessageLength.EdiLenTerminal); } }
        public string OpeYardCd { get { return _opeYardCd; } set { _opeYardCd = AdjustData(value, MessageLength.EdiLenOpeYardCd); } }
        public string ExtYrdCd { get { return _extYrdCd; } set { _extYrdCd = AdjustData(value, MessageLength.EdiLenExtYrdCd); } }
        public string VslClEx { get { return _vslClEx; } set { _vslClEx = AdjustData(value, MessageLength.EdiLenVslClEx); } }
        public string VslClExViod { get { return _vslClExViod; } set { _vslClExViod = AdjustData(value, MessageLength.EdiLenVslClExViod); } }
        public string VoidFlg { get { return _voidFlg; } set { _voidFlg = AdjustData(value, MessageLength.EdiLenVoidFlg); } }
        public string LPortCd { get { return _lPortCd; } set { _lPortCd = AdjustData(value, MessageLength.EdiLenLPortCd); } }
        public string DPortCd1 { get { return _dPortCd1; } set { _dPortCd1 = AdjustData(value, MessageLength.EdiLenDPortCd1); } }
        public string DPortCd2 { get { return _dPortCd2; } set { _dPortCd2 = AdjustData(value, MessageLength.EdiLenDPortCd2); } }
        public string DPortCd3 { get { return _dPortCd3; } set { _dPortCd3 = AdjustData(value, MessageLength.EdiLenDPortCd3); } }
        public string FPortCd { get { return _fPortCd; } set { _fPortCd = AdjustData(value, MessageLength.EdiLenFPortCd); } }
        public string Por { get { return _por; } set { _por = AdjustData(value, MessageLength.EdiLenPorCode); } }
        public string Del { get { return _del; } set { _del = AdjustData(value, MessageLength.EdiLenDelCode); } }
        public string PodName { get { return _podName; } set { _podName = AdjustData(value, MessageLength.EdiLenPodName); } }
        public string FDest { get { return _fDest; } set { _fDest = AdjustData(value, MessageLength.EdiLenFDest); } }
        public string PolName { get { return _polName; } set { _polName = AdjustData(value, MessageLength.EdiLenPolName); } }
        public string DelName { get { return _delName; } set { _delName = AdjustData(value, MessageLength.EdiLenDelName); } }
        public string Bst { get { return _bst; } set { _bst = AdjustData(value, MessageLength.EdiLenBst); } }
        public string Byd { get { return _byd; } set { _byd = AdjustData(value, MessageLength.EdiLenByd); } }
        public string DSvcTyp { get { return _dSvcTyp; } set { _dSvcTyp = AdjustData(value, MessageLength.EdiLenDSvcTyp); } }
        public string Lsvctyp { get { return _lsvctyp; } set { _lsvctyp = AdjustData(value, MessageLength.EdiLenLsvctyp); } }
        public string SVslCode { get { return _sVslCode; } set { _sVslCode = AdjustData(value, MessageLength.EdiLenSVslCode); } }
        public string SExpVoy { get { return _sExpVoy; } set { _sExpVoy = AdjustData(value, MessageLength.EdiLenSExpVoy); } }
        public string SVslDPort1 { get { return _sVslDPort1; } set { _sVslDPort1 = AdjustData(value, MessageLength.EdiLenSVslDPort1); } }
        public string SVslDPort2 { get { return _sVslDPort2; } set { _sVslDPort2 = AdjustData(value, MessageLength.EdiLenSVslDPort2); } }
        public string SVslBst { get { return _sVslBst; } set { _sVslBst = AdjustData(value, MessageLength.EdiLenSVslBst); } }
        public string TrnspFlg { get { return _trnspFlg; } set { _trnspFlg = AdjustData(value, MessageLength.EdiLenTrnspFlg); } }
        public string TranshipmentPort { get { return _transhipmentPort; } set { _transhipmentPort = AdjustData(value, MessageLength.EdiLenTranshipmentPort); } }
        public string TranshipmentPortName { get { return _transhipmentPortName; } set { _transhipmentPortName = AdjustData(value, MessageLength.EdiLenTranshipmentPortName); } }
        public string LateRcvFlg { get { return _lateRcvFlg; } set { _lateRcvFlg = AdjustData(value, MessageLength.EdiLenLateRcvFlg); } }
        public string HotFlg { get { return _hotFlg; } set { _hotFlg = AdjustData(value, MessageLength.EdiLenHotFlg); } }
        public string CoastFlg { get { return _coastFlg; } set { _coastFlg = AdjustData(value, MessageLength.EdiLenCoastFlg); } }
        public string CntnrStat { get { return _cntnrStat; } set { _cntnrStat = AdjustData(value, MessageLength.EdiLenCntnrStat); } }
        public string FullEmpty { get { return _fullEmpty; } set { _fullEmpty = AdjustData(value, MessageLength.EdiLenFullEmpty); } }
        public string CntnrGW { get { return _cntnrGW; } set { _cntnrGW = AdjustData(value, MessageLength.EdiLenCntnrGW); } }
        public string CntnrWCls { get { return _cntnrWCls; } set { _cntnrWCls = AdjustData(value, MessageLength.EdiLenCntnrWCls); } }
        public string CntnrMaxWt { get { return _cntnrMaxWt; } set { _cntnrMaxWt = AdjustData(value, MessageLength.EdiLenCntnrMaxWt); } }
        public string HndrInst1 { get { return _hndrInst1; } set { _hndrInst1 = AdjustData(value, MessageLength.EdiLenHndrInst1); } }
        public string HndrInst2 { get { return _hndrInst2; } set { _hndrInst2 = AdjustData(value, MessageLength.EdiLenHndrInst2); } }
        public string HndrInst3 { get { return _hndrInst3; } set { _hndrInst3 = AdjustData(value, MessageLength.EdiLenHndrInst3); } }
        public string LodRmk1 { get { return _lodRmk1; } set { _lodRmk1 = AdjustData(value, MessageLength.EdiLenLodRmk1); } }
        public string LodRmk2 { get { return _lodRmk2; } set { _lodRmk2 = AdjustData(value, MessageLength.EdiLenLodRmk2); } }
        public string SndDmgFlg { get { return _sndDmgFlg; } set { _sndDmgFlg = AdjustData(value, MessageLength.EdiLenSndDmgFlg); } }
        public string Rho { get { return _rho; } set { _rho = AdjustData(value, MessageLength.EdiLenRho); } }
        public string SetTemp { get { return _setTemp; } set { _setTemp = AdjustData(value, MessageLength.EdiLenSetTemp); } }
        public string TempLimU { get { return _tempLimU; } set { _tempLimU = AdjustData(value, MessageLength.EdiLenTempLimU); } }
        public string TempLimL { get { return _tempLimL; } set { _tempLimL = AdjustData(value, MessageLength.EdiLenTempLimL); } }
        public string VentMode { get { return _ventMode; } set { _ventMode = AdjustData(value, MessageLength.EdiLenVentMode); } }
        public string OvLengF { get { return _ovLengF; } set { _ovLengF = AdjustData(value, MessageLength.EdiLenOvLengF); } }
        public string OvLengA { get { return _ovLengA; } set { _ovLengA = AdjustData(value, MessageLength.EdiLenOvLengA); } }
        public string OvWidthR { get { return _ovWidthR; } set { _ovWidthR = AdjustData(value, MessageLength.EdiLenOvWidthR); } }
        public string OvWidthL { get { return _ovWidthL; } set { _ovWidthL = AdjustData(value, MessageLength.EdiLenOvWidthL); } }
        public string OvHeight { get { return _ovHeight; } set { _ovHeight = AdjustData(value, MessageLength.EdiLenOvHeight); } }
        public string ShoboFlg { get { return _shoboFlg; } set { _shoboFlg = AdjustData(value, MessageLength.EdiLenShoboFlg); } }
        public string SdwStwFlg { get { return _sdwStwFlg; } set { _sdwStwFlg = AdjustData(value, MessageLength.EdiLenSdwStwFlg); } }
        public string SrtIdntfy { get { return _srtIdntfy; } set { _srtIdntfy = AdjustData(value, MessageLength.EdiLenSrtIdntfy); } }
        public string RfWaterCool { get { return _rfWaterCool; } set { _rfWaterCool = AdjustData(value, MessageLength.EdiLenRfWaterCool); } }
        public string RfVolt { get { return _rfVolt; } set { _rfVolt = AdjustData(value, MessageLength.EdiLenRfVolt); } }
        public string RfDatLogr { get { return _rfDatLogr; } set { _rfDatLogr = AdjustData(value, MessageLength.EdiLenRfDatLogr); } }
        public string InspTyp1 { get { return _inspTyp1; } set { _inspTyp1 = AdjustData(value, MessageLength.EdiLenInspTyp1); } }
        public string InspTyp2 { get { return _inspTyp2; } set { _inspTyp2 = AdjustData(value, MessageLength.EdiLenInspTyp2); } }
        public string InspTyp3 { get { return _inspTyp3; } set { _inspTyp3 = AdjustData(value, MessageLength.EdiLenInspTyp3); } }
        public string InspDate { get { return _inspDate; } set { _inspDate = AdjustData(value, MessageLength.EdiLenInspDate); } }
        public string Remark { get { return _remark; } set { _remark = AdjustData(value, MessageLength.EdiLenRemark70); } }
        public string Commodity { get { return _commodity; } set { _commodity = AdjustData(value, MessageLength.EdiLenCommodity16); } }
        public string CstmFlg { get { return _cstmFlg; } set { _cstmFlg = AdjustData(value, MessageLength.EdiLenCstmFlg); } }
        public string BlNo { get { return _blNo; } set { _blNo = AdjustData(value, MessageLength.EdiLenBlNo); } }
        public string BookingNo { get { return _bookingNo; } set { _bookingNo = AdjustData(value, MessageLength.EdiLenBookingNo); } }
        public string SealNo { get { return _sealNo; } set { _sealNo = AdjustData(value, MessageLength.EdiLenSealNo); } }
        public string DcompFlg { get { return _dcompFlg; } set { _dcompFlg = AdjustData(value, MessageLength.EdiLenDcompFlg); } }
        public string LcompFlg { get { return _lcompFlg; } set { _lcompFlg = AdjustData(value, MessageLength.EdiLenLcompFlg); } }
        public string NationalityCode { get { return _nationalityCode; } set { _nationalityCode = AdjustData(value, MessageLength.EdiLenNationalityCode); } }
        public string TradeCode { get { return _tradeCode; } set { _tradeCode = AdjustData(value, MessageLength.EdiLenTradeCode); } }
        public string Trade { get { return _trade; } set { _trade = AdjustData(value, MessageLength.EdiLenTrade); } }
        public string EtdDArrivalDate { get { return _etdDArrivalDate; } set { _etdDArrivalDate = AdjustData(value, MessageLength.EdiLenEtdDArrivalDate); } }
        public string SailingDate { get { return _sailingDate; } set { _sailingDate = AdjustData(value, MessageLength.EdiLenSailingDate); } }
        public string DepartPortCode { get { return _departPortCode; } set { _departPortCode = AdjustData(value, MessageLength.EdiLenDepartPortCode); } }
        public string DepartPort { get { return _departPort; } set { _departPort = AdjustData(value, MessageLength.EdiLenDepartPort); } }
        public string NextCallingPortCode { get { return _nextCallingPortCode; } set { _nextCallingPortCode = AdjustData(value, MessageLength.EdiLenNextCallingPortCode); } }
        public string NextCallingPort { get { return _nextCallingPort; } set { _nextCallingPort = AdjustData(value, MessageLength.EdiLenNextCallingPort); } }
        public string OptDischPort { get { return _optDischPort; } set { _optDischPort = AdjustData(value, MessageLength.EdiLenOptDischPort); } }
        public string EventDateTime { get { return _eventDateTime; } set { _eventDateTime = AdjustData(value, MessageLength.EdiLenEventDateTime); } }
        public string Facilitycode { get { return _facilitycode; } set { _facilitycode = AdjustData(value, MessageLength.EdiLenFacilitycode); } }
        public string voyagedirection { get { return _voyagedirection; } set { _voyagedirection = AdjustData(value, MessageLength.EdiLenvoyagedirection); } }
        public string RelatedplaceLocationtwoid { get { return _relatedplaceLocationtwoid; } set { _relatedplaceLocationtwoid = AdjustData(value, MessageLength.EdiLenRelatedplaceLocationtwoid); } }
        public string NoofPackage { get { return _noofPackage; } set { _noofPackage = AdjustData(value, MessageLength.EdiLenNoofPackage); } }
        public string NatureofCargoCode { get { return _natureofCargoCode; } set { _natureofCargoCode = AdjustData(value, MessageLength.EdiLenNatureofCargoCode); } }
        public string EquipmentStatus { get { return _equipmentStatus; } set { _equipmentStatus = AdjustData(value, MessageLength.EdiLenEquipmentStatus); } }
        public string ReferenceNo { get { return _referenceNo; } set { _referenceNo = AdjustData(value, MessageLength.EdiLenReferenceNo); } }
        public string PlacePort { get { return _placePort; } set { _placePort = AdjustData(value, MessageLength.EdiLenPlacePort); } }
        public string CarrierName { get { return _carrierName; } set { _carrierName = AdjustData(value, MessageLength.EdiLenCarrierName); } }
        public string Activitydate { get { return _activitydate; } set { _activitydate = AdjustData(value, MessageLength.EdiLenActivitydate); } }
        public string Activitytime { get { return _activitytime; } set { _activitytime = AdjustData(value, MessageLength.EdiLenActivitytime); } }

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
            sb.Append(VslClExViod);
            sb.Append(VoidFlg);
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
            sb.Append(RfWaterCool);
            sb.Append(RfVolt);
            sb.Append(RfDatLogr);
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
            sb.Append(EtdDArrivalDate);
            sb.Append(SailingDate);
            sb.Append(DepartPortCode);
            sb.Append(DepartPort);
            sb.Append(NextCallingPortCode);
            sb.Append(NextCallingPort);
            sb.Append(OptDischPort);
            sb.Append(EventDateTime);
            sb.Append(Facilitycode);
            sb.Append(voyagedirection);
            sb.Append(RelatedplaceLocationtwoid);
            sb.Append(NoofPackage);
            sb.Append(NatureofCargoCode);
            sb.Append(EquipmentStatus);
            sb.Append(ReferenceNo);
            sb.Append(PlacePort);
            sb.Append(CarrierName);
            sb.Append(Activitydate);
            sb.Append(Activitytime);
            //sb.Append(Environment.NewLine);
            return sb.ToString();
        }


        public MstContainer ToMstContainer(DlcHSnd dataH)
        {
            var ret = new MstContainer();
            ret.PortScheduleId = 0;
            ret.BlId = 0;
            ret.BookingId = 0;
            ret.ContainerInfoId = 0;

            ret.ContainerNo = CntnrNo.TrimEnd();
            ret.ContainerSize = CntnrSiz.TrimEnd();
            ret.ContainerType = CntnrTyp.TrimEnd();
            ret.ContainerHeight = CntnrHgh.TrimEnd();
            if (Xie.TrimEnd() == "I")
            {
                ret.ImpOrExp = 1;
                ret.VoyageNo = dataH.ImpVoyage.TrimEnd();
            }
            else if (Xie.TrimEnd() == "X")
            {
                ret.ImpOrExp = 2;
                ret.VoyageNo = dataH.ExpVoyage.TrimEnd();
            }
            else if (string.IsNullOrWhiteSpace(BlNo) || dataH.DataFlag == "A")
            {
                ret.ImpOrExp = 1;
                ret.VoyageNo = dataH.ImpVoyage.TrimEnd();
            }
            else if (string.IsNullOrWhiteSpace(BookingNo) || dataH.DataFlag == "D")
            {
                ret.ImpOrExp = 2;
                ret.VoyageNo = dataH.ExpVoyage.TrimEnd();
            }
            else
            {
                ret.ImpOrExp = 0;
            }
            ret.VesselCd = dataH.VslCode.TrimEnd();
            ret.ShippingCd = OpeCode.TrimEnd();           
            ret.Pol = LPortCd.TrimEnd();
            ret.Pod = DPortCd1.TrimEnd();
            ret.Delivery = Del.TrimEnd();
            ret.FreightformCd = FullEmpty.TrimEnd();
            ret.Seal1 = SealNo.TrimEnd();
            var buf = 0;
            if (int.TryParse(CntnrGW.TrimEnd(), out buf))
            {
                ret.GrossWeight = buf;
            }
            if (int.TryParse(OvLengF.TrimEnd(), out buf))
            {
                ret.OverLengthFront = buf;
            }
            if (int.TryParse(OvLengA.TrimEnd(), out buf))
            {
                ret.OverLengthAfter = buf;
            }
            if (int.TryParse(OvWidthR.TrimEnd(), out buf))
            {
                ret.OverWideRight = buf;
            }
            if (int.TryParse(OvWidthL.TrimEnd(), out buf))
            {
                ret.OverWideLeft = buf;
            }
            if (int.TryParse(OvHeight.TrimEnd(), out buf))
            {
                ret.OverTop = buf;
            }
            if (ret.OverLengthFront > 0 || ret.OverLengthAfter > 0 ||
                ret.OverWideRight > 0 || ret.OverWideLeft > 0 || ret.OverTop > 0)
            {
                ret.OverSizeFlg = 1;
            }
            else
            {
                ret.OverSizeFlg = 0;
            }
            ret.SetReeferTemp = SetTemp.TrimEnd();
            ret.SetReeferUnit = 0;
            ret.Remarks = Remark.TrimEnd();
            return ret;
        }

        public YotWorkSchedule ToYotWorkSchedule(DlcHSnd dataH)
        {
            var ret = new YotWorkSchedule();
            ret.ContainerInfoId = 0;

            ret.ContainerNo = CntnrNo.TrimEnd();
            ret.ContainerSize = CntnrSiz.TrimEnd();
            ret.ContainerType = CntnrTyp.TrimEnd();
            ret.ContainerHeight = CntnrHgh.TrimEnd();
            ret.FreightformCd = FullEmpty.TrimEnd();
            if (CntrAttrFlg.TrimEnd() == "D")
            { //揚げ
                ret.OperationCd = OperationCode._discharge;
                ret.InventoryStatusTo = InventoryStatus.GetStatusGateInWorkEnd(ret.OperationCd, ret.FreightformCd);
            }
            else
            { //積み
                ret.OperationCd = OperationCode._loading;
                //todo: 一旦一律管理外扱いにする
                ret.InventoryStatusTo = InventoryStatus.GetStatusGateOutWorkEnd(ret.OperationCd, ret.FreightformCd);
            }
            if (string.IsNullOrWhiteSpace(Activitydate))
            {
                var tmp = Activitydate;
                if (string.IsNullOrWhiteSpace(Activitytime))
                {
                    tmp += Activitytime;
                }
                ret.WorkEndDt = Activitydate.ToDate();
            }
            ret.DsVoyageNo = dataH.ImpVoyage.TrimEnd();
            ret.LdVoyageNo = dataH.ExpVoyage.TrimEnd();
            ret.TerminalCd = dataH.DataEntryTerminalCode.TrimEnd();
            ret.BlNo = BlNo.TrimEnd();
            ret.BookingNo = BookingNo.TrimEnd();
            var buf = 0;
            if (int.TryParse(CntnrGW.TrimEnd(), out buf))
            {
                ret.GrossWeight = buf;
            }
            ret.SetReeferTemp = SetTemp.TrimEnd();
            ret.Remarks = Remark.TrimEnd();
            return ret;
        }
    }
}
