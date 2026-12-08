using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Edi;

namespace MsExInvLinkage
{
    internal class ActDSnd : EdiBase
    {
        private string _recordID;
        private string _dataEntryTerminalCode;
        private string _containerNo;
        private string _activityDateTime;
        private string _berthCode;
        private string _portCode;
        private string _gateInOutFlag;
        private string _baseStatus;
        private string _statusCode;
        private string _containerOwener;
        private string _containerOperator;
        private string _operatorsizetypeheight;
        private string _size;
        private string _type;
        private string _height;
        private string _containerISOCode;
        private string _yardForOperatorCode;
        private string _vesselOperator;
        private string _vesselCode;
        private string _vesselName;
        private string _voyageNo;
        private string _callingSeq;
        private string _callsign;
        private string _transhipmentPort;
        private string _2ndVesselCode;
        private string _2ndVesselName;
        private string _2ndVoyageNo;
        private string _2ndCallingSeq;
        private string _2ndCallsign;
        private string _transhipmentFlag;
        private string _porCode;
        private string _por;
        private string _polCode;
        private string _pol;
        private string _podCode;
        private string _pod;
        private string _delCode;
        private string _del;
        private string _cy;
        private string _otherCy;
        private string _returnStatus;
        private string _returnPlaceCode;
        private string _shippingLine;
        private string _stowageLocation;
        private string _damageCode;
        private string _damageRank;
        private string _damageRemark;
        private string _damageDateTime;
        private string _leaseCode;
        private string _fullEmpty;
        private string _podService;
        private string _polService;
        private string _socFlag;
        private string _pqFlag;
        private string _marukanFlag;
        private string _blNo;
        private string _bookingNo;
        private string _bookingAllocationNo;
        private string _forwaderCode;
        private string _forwaderName;
        private string _shipperCode;
        private string _shipperName;
        private string _consigneeCode;
        private string _consigneeName;
        private string _commodity;
        private string _truckerCode;
        private string _truckerName;
        private string _shipmentNo;
        private string _sealNo;
        private string _noofPackage;
        private string _kindofPackage;
        private string _grossWeight;
        private string _grossWeightUnit;
        private string _tareWeight;
        private string _tareWeightUnit;
        private string _cargoMeasurement;
        private string _kindofCargoMeasurement;
        private string _imdg1;
        private string _imdg2;
        private string _imdg3;
        private string _imdg4;
        private string _imdg5;
        private string _imdg6;
        private string _undg1;
        private string _undg2;
        private string _undg3;
        private string _undg4;
        private string _undg5;
        private string _undg6;
        private string _ventilation;
        private string _outofgaugeF;
        private string _outofgaugeB;
        private string _outofgaugeR;
        private string _outofgaugeL;
        private string _outofgaugeH;
        private string _outofgaugeUnit;
        private string _setTemp;
        private string _flashPoint;
        private string _remark;
        private string _freeText1;
        private string _freeText2;
        private string _oroshiListNo;
        private string _oroshiPermissionDate;
        private string _lineCode;
        private string _freeTimeDate;
        private string _inlandService;
        private string _tsumiListNo;
        private string _tsumiPermissionDate;
        private string _leaseForOperatorCode;
        private string _cbc;
        private string _stowageInstruction;
        private string _placeOfDeparture;
        private string _assignedPlaceofDelivery;
        private string _pickupInstruction;
        private string _prohibitionCode;



        /// <summary>
        /// デフォルトコンストラクタ
        /// </summary>
        public ActDSnd()
        {
            SplitData("");
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public ActDSnd(string data)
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
            index = CutData(dataArray, ref _dataEntryTerminalCode, index, MessageLength.EdiLenDataEntryTerminalCode);
            index = CutData(dataArray, ref _containerNo, index, MessageLength.EdiLenContainerNo17);
            index = CutData(dataArray, ref _activityDateTime, index, MessageLength.EdiLenActivityDateTime);
            index = CutData(dataArray, ref _berthCode, index, MessageLength.EdiLenBerthCode);
            index = CutData(dataArray, ref _portCode, index, MessageLength.EdiLenPortCode25);
            index = CutData(dataArray, ref _gateInOutFlag, index, MessageLength.EdiLenGateInOutFlag);
            index = CutData(dataArray, ref _baseStatus, index, MessageLength.EdiLenBaseStatus);
            index = CutData(dataArray, ref _statusCode, index, MessageLength.EdiLenStatusCode);
            index = CutData(dataArray, ref _containerOwener, index, MessageLength.EdiLenContainerOwener);
            index = CutData(dataArray, ref _containerOperator, index, MessageLength.EdiLenContainerOperator);
            index = CutData(dataArray, ref _operatorsizetypeheight, index, MessageLength.EdiLenOperatorsizetypeheight);
            index = CutData(dataArray, ref _size, index, MessageLength.EdiLenSize);
            index = CutData(dataArray, ref _type, index, MessageLength.EdiLenType);
            index = CutData(dataArray, ref _height, index, MessageLength.EdiLenHeight);
            index = CutData(dataArray, ref _containerISOCode, index, MessageLength.EdiLenContainerISOCode);
            index = CutData(dataArray, ref _yardForOperatorCode, index, MessageLength.EdiLenYardForOperatorCode);
            index = CutData(dataArray, ref _vesselOperator, index, MessageLength.EdiLenVesselOperator);
            index = CutData(dataArray, ref _vesselCode, index, MessageLength.EdiLenCallSign);
            index = CutData(dataArray, ref _vesselName, index, MessageLength.EdiLenVesselName);
            index = CutData(dataArray, ref _voyageNo, index, MessageLength.EdiLenVoyageNo17);
            index = CutData(dataArray, ref _callingSeq, index, MessageLength.EdiLenCallingSeq);
            index = CutData(dataArray, ref _callsign, index, MessageLength.EdiLenCallSign);
            index = CutData(dataArray, ref _transhipmentPort, index, MessageLength.EdiLenTranshipmentPort);
            index = CutData(dataArray, ref _2ndVesselCode, index, MessageLength.EdiLen2ndVesselCode);
            index = CutData(dataArray, ref _2ndVesselName, index, MessageLength.EdiLen2ndVesselName);
            index = CutData(dataArray, ref _2ndVoyageNo, index, MessageLength.EdiLen2ndVoyageNo);
            index = CutData(dataArray, ref _2ndCallingSeq, index, MessageLength.EdiLen2ndCallingSeq);
            index = CutData(dataArray, ref _2ndCallsign, index, MessageLength.EdiLen2ndCallsign);
            index = CutData(dataArray, ref _transhipmentFlag, index, MessageLength.EdiLenTranshipmentFlag);
            index = CutData(dataArray, ref _porCode, index, MessageLength.EdiLenPorCode);
            index = CutData(dataArray, ref _por, index, MessageLength.EdiLenPor);
            index = CutData(dataArray, ref _polCode, index, MessageLength.EdiLenPolCode);
            index = CutData(dataArray, ref _pol, index, MessageLength.EdiLenPol);
            index = CutData(dataArray, ref _podCode, index, MessageLength.EdiLenPodCode);
            index = CutData(dataArray, ref _pod, index, MessageLength.EdiLenPod);
            index = CutData(dataArray, ref _delCode, index, MessageLength.EdiLenDelCode);
            index = CutData(dataArray, ref _del, index, MessageLength.EdiLenDel);
            index = CutData(dataArray, ref _cy, index, MessageLength.EdiLenCy);
            index = CutData(dataArray, ref _otherCy, index, MessageLength.EdiLenOtherCy);
            index = CutData(dataArray, ref _returnStatus, index, MessageLength.EdiLenReturnStatus);
            index = CutData(dataArray, ref _returnPlaceCode, index, MessageLength.EdiLenReturnPlaceCode);
            index = CutData(dataArray, ref _shippingLine, index, MessageLength.EdiLenShippingLine);
            index = CutData(dataArray, ref _stowageLocation, index, MessageLength.EdiLenStowageLocation);
            index = CutData(dataArray, ref _damageCode, index, MessageLength.EdiLenDamageCode);
            index = CutData(dataArray, ref _damageRank, index, MessageLength.EdiLenDamageRank);
            index = CutData(dataArray, ref _damageRemark, index, MessageLength.EdiLenDamageRemark);
            index = CutData(dataArray, ref _damageDateTime, index, MessageLength.EdiLenDamageDateTime);
            index = CutData(dataArray, ref _leaseCode, index, MessageLength.EdiLenLeaseCode);
            index = CutData(dataArray, ref _fullEmpty, index, MessageLength.EdiLenFullEmpty);
            index = CutData(dataArray, ref _podService, index, MessageLength.EdiLenPodService);
            index = CutData(dataArray, ref _polService, index, MessageLength.EdiLenPolService);
            index = CutData(dataArray, ref _socFlag, index, MessageLength.EdiLenSocFlag);
            index = CutData(dataArray, ref _pqFlag, index, MessageLength.EdiLenPqFlag);
            index = CutData(dataArray, ref _marukanFlag, index, MessageLength.EdiLenMarukanFlag);
            index = CutData(dataArray, ref _blNo, index, MessageLength.EdiLenBlNo);
            index = CutData(dataArray, ref _bookingNo, index, MessageLength.EdiLenBookingNo20);
            index = CutData(dataArray, ref _bookingAllocationNo, index, MessageLength.EdiLenBookingAllocationNo);
            index = CutData(dataArray, ref _forwaderCode, index, MessageLength.EdiLenForwaderCode);
            index = CutData(dataArray, ref _forwaderName, index, MessageLength.EdiLenForwaderName);
            index = CutData(dataArray, ref _shipperCode, index, MessageLength.EdiLenShipperCode13);
            index = CutData(dataArray, ref _shipperName, index, MessageLength.EdiLenShipperName);
            index = CutData(dataArray, ref _consigneeCode, index, MessageLength.EdiLenConsigneeCode);
            index = CutData(dataArray, ref _consigneeName, index, MessageLength.EdiLenConsigneeName);
            index = CutData(dataArray, ref _commodity, index, MessageLength.EdiLenCommodity35);
            index = CutData(dataArray, ref _truckerCode, index, MessageLength.EdiLenTruckerCode);
            index = CutData(dataArray, ref _truckerName, index, MessageLength.EdiLenTruckerName);
            index = CutData(dataArray, ref _shipmentNo, index, MessageLength.EdiLenShipmentNo);
            index = CutData(dataArray, ref _sealNo, index, MessageLength.EdiLenSealNo);
            index = CutData(dataArray, ref _noofPackage, index, MessageLength.EdiLenNoofPackage);
            index = CutData(dataArray, ref _kindofPackage, index, MessageLength.EdiLenKindofPackage);
            index = CutData(dataArray, ref _grossWeight, index, MessageLength.EdiLenGrossWeight);
            index = CutData(dataArray, ref _grossWeightUnit, index, MessageLength.EdiLenGrossWeightUnit);
            index = CutData(dataArray, ref _tareWeight, index, MessageLength.EdiLenTareWeight);
            index = CutData(dataArray, ref _tareWeightUnit, index, MessageLength.EdiLenTareWeightUnit);
            index = CutData(dataArray, ref _cargoMeasurement, index, MessageLength.EdiLenCargoMeasurement);
            index = CutData(dataArray, ref _kindofCargoMeasurement, index, MessageLength.EdiLenKindofCargoMeasurement);
            index = CutData(dataArray, ref _imdg1, index, MessageLength.EdiLenImdg1);
            index = CutData(dataArray, ref _imdg2, index, MessageLength.EdiLenImdg2);
            index = CutData(dataArray, ref _imdg3, index, MessageLength.EdiLenImdg3);
            index = CutData(dataArray, ref _imdg4, index, MessageLength.EdiLenImdg4);
            index = CutData(dataArray, ref _imdg5, index, MessageLength.EdiLenImdg5);
            index = CutData(dataArray, ref _imdg6, index, MessageLength.EdiLenImdg6);
            index = CutData(dataArray, ref _undg1, index, MessageLength.EdiLenUndg1);
            index = CutData(dataArray, ref _undg2, index, MessageLength.EdiLenUndg2);
            index = CutData(dataArray, ref _undg3, index, MessageLength.EdiLenUndg3);
            index = CutData(dataArray, ref _undg4, index, MessageLength.EdiLenUndg4);
            index = CutData(dataArray, ref _undg5, index, MessageLength.EdiLenUndg5);
            index = CutData(dataArray, ref _undg6, index, MessageLength.EdiLenUndg6);
            index = CutData(dataArray, ref _ventilation, index, MessageLength.EdiLenVentilation);
            index = CutData(dataArray, ref _outofgaugeF, index, MessageLength.EdiLenOutofgaugeF);
            index = CutData(dataArray, ref _outofgaugeB, index, MessageLength.EdiLenOutofgaugeB);
            index = CutData(dataArray, ref _outofgaugeR, index, MessageLength.EdiLenOutofgaugeR);
            index = CutData(dataArray, ref _outofgaugeL, index, MessageLength.EdiLenOutofgaugeL);
            index = CutData(dataArray, ref _outofgaugeH, index, MessageLength.EdiLenOutofgaugeH);
            index = CutData(dataArray, ref _outofgaugeUnit, index, MessageLength.EdiLenOutofgaugeUnit);
            index = CutData(dataArray, ref _setTemp, index, MessageLength.EdiLenSetTemp);
            index = CutData(dataArray, ref _flashPoint, index, MessageLength.EdiLenFlashPoint);
            index = CutData(dataArray, ref _remark, index, MessageLength.EdiLenRemark);
            index = CutData(dataArray, ref _freeText1, index, MessageLength.EdiLenFreeText1);
            index = CutData(dataArray, ref _freeText2, index, MessageLength.EdiLenFreeText2);
            index = CutData(dataArray, ref _oroshiListNo, index, MessageLength.EdiLenOroshiListNo);
            index = CutData(dataArray, ref _oroshiPermissionDate, index, MessageLength.EdiLenOroshiPermissionDate);
            index = CutData(dataArray, ref _lineCode, index, MessageLength.EdiLenLineCode);
            index = CutData(dataArray, ref _freeTimeDate, index, MessageLength.EdiLenFreeTimeDate);
            index = CutData(dataArray, ref _inlandService, index, MessageLength.EdiLenInlandService);
            index = CutData(dataArray, ref _tsumiListNo, index, MessageLength.EdiLenTsumiListNo);
            index = CutData(dataArray, ref _tsumiPermissionDate, index, MessageLength.EdiLenTsumiPermissionDate);
            index = CutData(dataArray, ref _leaseForOperatorCode, index, MessageLength.EdiLenLeaseForOperatorCode);
            index = CutData(dataArray, ref _cbc, index, MessageLength.EdiLenCbc);
            index = CutData(dataArray, ref _stowageInstruction, index, MessageLength.EdiLenStowageInstruction);
            index = CutData(dataArray, ref _placeOfDeparture, index, MessageLength.EdiLenPlaceOfDeparture);
            index = CutData(dataArray, ref _assignedPlaceofDelivery, index, MessageLength.EdiLenAssignedPlaceofDelivery);
            index = CutData(dataArray, ref _pickupInstruction, index, MessageLength.EdiLenPickupInstruction);
            index = CutData(dataArray, ref _prohibitionCode, index, MessageLength.EdiLenProhibitionCode);

            //var sCrlf = "";
            //index = CutData(dataArray, ref sCrlf, index, MessageLength.CommonCrLf);
            MsgLength = index - startIndex;
        }
        public string RecordID { get { return _recordID; } set { _recordID = AdjustData(value, MessageLength.EdiLenRecordID); } }
        public string DataEntryTerminalCode { get { return _dataEntryTerminalCode; } set { _dataEntryTerminalCode = AdjustData(value, MessageLength.EdiLenDataEntryTerminalCode); } }
        public string ContainerNo { get { return _containerNo; } set { _containerNo = AdjustData(value, MessageLength.EdiLenContainerNo17); } }
        public string ActivityDateTime { get { return _activityDateTime; } set { _activityDateTime = AdjustData(value, MessageLength.EdiLenActivityDateTime); } }
        public string BerthCode { get { return _berthCode; } set { _berthCode = AdjustData(value, MessageLength.EdiLenBerthCode); } }
        public string PortCode { get { return _portCode; } set { _portCode = AdjustData(value, MessageLength.EdiLenPortCode25); } }
        public string GateInOutFlag { get { return _gateInOutFlag; } set { _gateInOutFlag = AdjustData(value, MessageLength.EdiLenGateInOutFlag); } }
        public string BaseStatus { get { return _baseStatus; } set { _baseStatus = AdjustData(value, MessageLength.EdiLenBaseStatus); } }
        public string StatusCode { get { return _statusCode; } set { _statusCode = AdjustData(value, MessageLength.EdiLenStatusCode); } }
        public string ContainerOwener { get { return _containerOwener; } set { _containerOwener = AdjustData(value, MessageLength.EdiLenContainerOwener); } }
        public string ContainerOperator { get { return _containerOperator; } set { _containerOperator = AdjustData(value, MessageLength.EdiLenContainerOperator); } }
        public string Operatorsizetypeheight { get { return _operatorsizetypeheight; } set { _operatorsizetypeheight = AdjustData(value, MessageLength.EdiLenOperatorsizetypeheight); } }
        public string Size { get { return _size; } set { _size = AdjustData(value, MessageLength.EdiLenSize); } }
        public string Type { get { return _type; } set { _type = AdjustData(value, MessageLength.EdiLenType); } }
        public string Height { get { return _height; } set { _height = AdjustData(value, MessageLength.EdiLenHeight); } }
        public string ContainerISOCode { get { return _containerISOCode; } set { _containerISOCode = AdjustData(value, MessageLength.EdiLenContainerISOCode); } }
        public string YardForOperatorCode { get { return _yardForOperatorCode; } set { _yardForOperatorCode = AdjustData(value, MessageLength.EdiLenYardForOperatorCode); } }
        public string VesselOperator { get { return _vesselOperator; } set { _vesselOperator = AdjustData(value, MessageLength.EdiLenVesselOperator); } }
        public string VesselCode { get { return _vesselCode; } set { _vesselCode = AdjustData(value, MessageLength.EdiLenCallSign); } }
        public string VesselName { get { return _vesselName; } set { _vesselName = AdjustData(value, MessageLength.EdiLenVesselName); } }
        public string VoyageNo { get { return _voyageNo; } set { _voyageNo = AdjustData(value, MessageLength.EdiLenVoyageNo17); } }
        public string CallingSeq { get { return _callingSeq; } set { _callingSeq = AdjustData(value, MessageLength.EdiLenCallingSeq); } }
        public string Callsign { get { return _callsign; } set { _callsign = AdjustData(value, MessageLength.EdiLenCallSign); } }
        public string TranshipmentPort { get { return _transhipmentPort; } set { _transhipmentPort = AdjustData(value, MessageLength.EdiLenTranshipmentPort); } }
        public string SecondVesselCode { get { return _2ndVesselCode; } set { _2ndVesselCode = AdjustData(value, MessageLength.EdiLen2ndVesselCode); } }
        public string SecondVesselName { get { return _2ndVesselName; } set { _2ndVesselName = AdjustData(value, MessageLength.EdiLen2ndVesselName); } }
        public string SecondVoyageNo { get { return _2ndVoyageNo; } set { _2ndVoyageNo = AdjustData(value, MessageLength.EdiLen2ndVoyageNo); } }
        public string SecondCallingSeq { get { return _2ndCallingSeq; } set { _2ndCallingSeq = AdjustData(value, MessageLength.EdiLen2ndCallingSeq); } }
        public string SecondCallsign { get { return _2ndCallsign; } set { _2ndCallsign = AdjustData(value, MessageLength.EdiLen2ndCallsign); } }
        public string TranshipmentFlag { get { return _transhipmentFlag; } set { _transhipmentFlag = AdjustData(value, MessageLength.EdiLenTranshipmentFlag); } }
        public string PorCode { get { return _porCode; } set { _porCode = AdjustData(value, MessageLength.EdiLenPorCode); } }
        public string Por { get { return _por; } set { _por = AdjustData(value, MessageLength.EdiLenPor); } }
        public string PolCode { get { return _polCode; } set { _polCode = AdjustData(value, MessageLength.EdiLenPolCode); } }
        public string Pol { get { return _pol; } set { _pol = AdjustData(value, MessageLength.EdiLenPol); } }
        public string PodCode { get { return _podCode; } set { _podCode = AdjustData(value, MessageLength.EdiLenPodCode); } }
        public string Pod { get { return _pod; } set { _pod = AdjustData(value, MessageLength.EdiLenPod); } }
        public string DelCode { get { return _delCode; } set { _delCode = AdjustData(value, MessageLength.EdiLenDelCode); } }
        public string Del { get { return _del; } set { _del = AdjustData(value, MessageLength.EdiLenDel); } }
        public string Cy { get { return _cy; } set { _cy = AdjustData(value, MessageLength.EdiLenCy); } }
        public string OtherCy { get { return _otherCy; } set { _otherCy = AdjustData(value, MessageLength.EdiLenOtherCy); } }
        public string ReturnStatus { get { return _returnStatus; } set { _returnStatus = AdjustData(value, MessageLength.EdiLenReturnStatus); } }
        public string ReturnPlaceCode { get { return _returnPlaceCode; } set { _returnPlaceCode = AdjustData(value, MessageLength.EdiLenReturnPlaceCode); } }
        public string ShippingLine { get { return _shippingLine; } set { _shippingLine = AdjustData(value, MessageLength.EdiLenShippingLine); } }
        public string StowageLocation { get { return _stowageLocation; } set { _stowageLocation = AdjustData(value, MessageLength.EdiLenStowageLocation); } }
        public string DamageCode { get { return _damageCode; } set { _damageCode = AdjustData(value, MessageLength.EdiLenDamageCode); } }
        public string DamageRank { get { return _damageRank; } set { _damageRank = AdjustData(value, MessageLength.EdiLenDamageRank); } }
        public string DamageRemark { get { return _damageRemark; } set { _damageRemark = AdjustData(value, MessageLength.EdiLenDamageRemark); } }
        public string DamageDateTime { get { return _damageDateTime; } set { _damageDateTime = AdjustData(value, MessageLength.EdiLenDamageDateTime); } }
        public string LeaseCode { get { return _leaseCode; } set { _leaseCode = AdjustData(value, MessageLength.EdiLenLeaseCode); } }
        public string FullEmpty { get { return _fullEmpty; } set { _fullEmpty = AdjustData(value, MessageLength.EdiLenFullEmpty); } }
        public string PodService { get { return _podService; } set { _podService = AdjustData(value, MessageLength.EdiLenPodService); } }
        public string PolService { get { return _polService; } set { _polService = AdjustData(value, MessageLength.EdiLenPolService); } }
        public string SocFlag { get { return _socFlag; } set { _socFlag = AdjustData(value, MessageLength.EdiLenSocFlag); } }
        public string PqFlag { get { return _pqFlag; } set { _pqFlag = AdjustData(value, MessageLength.EdiLenPqFlag); } }
        public string MarukanFlag { get { return _marukanFlag; } set { _marukanFlag = AdjustData(value, MessageLength.EdiLenMarukanFlag); } }
        public string BlNo { get { return _blNo; } set { _blNo = AdjustData(value, MessageLength.EdiLenBlNo); } }
        public string BookingNo { get { return _bookingNo; } set { _bookingNo = AdjustData(value, MessageLength.EdiLenBookingNo20); } }
        public string BookingAllocationNo { get { return _bookingAllocationNo; } set { _bookingAllocationNo = AdjustData(value, MessageLength.EdiLenBookingAllocationNo); } }
        public string ForwaderCode { get { return _forwaderCode; } set { _forwaderCode = AdjustData(value, MessageLength.EdiLenForwaderCode); } }
        public string ForwaderName { get { return _forwaderName; } set { _forwaderName = AdjustData(value, MessageLength.EdiLenForwaderName); } }
        public string ShipperCode { get { return _shipperCode; } set { _shipperCode = AdjustData(value, MessageLength.EdiLenShipperCode13); } }
        public string ShipperName { get { return _shipperName; } set { _shipperName = AdjustData(value, MessageLength.EdiLenShipperName); } }
        public string ConsigneeCode { get { return _consigneeCode; } set { _consigneeCode = AdjustData(value, MessageLength.EdiLenConsigneeCode); } }
        public string ConsigneeName { get { return _consigneeName; } set { _consigneeName = AdjustData(value, MessageLength.EdiLenConsigneeName); } }
        public string Commodity { get { return _commodity; } set { _commodity = AdjustData(value, MessageLength.EdiLenCommodity35); } }
        public string TruckerCode { get { return _truckerCode; } set { _truckerCode = AdjustData(value, MessageLength.EdiLenTruckerCode); } }
        public string TruckerName { get { return _truckerName; } set { _truckerName = AdjustData(value, MessageLength.EdiLenTruckerName); } }
        public string ShipmentNo { get { return _shipmentNo; } set { _shipmentNo = AdjustData(value, MessageLength.EdiLenShipmentNo); } }
        public string SealNo { get { return _sealNo; } set { _sealNo = AdjustData(value, MessageLength.EdiLenSealNo); } }
        public string NoofPackage { get { return _noofPackage; } set { _noofPackage = AdjustData(value, MessageLength.EdiLenNoofPackage); } }
        public string KindofPackage { get { return _kindofPackage; } set { _kindofPackage = AdjustData(value, MessageLength.EdiLenKindofPackage); } }
        public string GrossWeight { get { return _grossWeight; } set { _grossWeight = AdjustData(value, MessageLength.EdiLenGrossWeight); } }
        public string GrossWeightUnit { get { return _grossWeightUnit; } set { _grossWeightUnit = AdjustData(value, MessageLength.EdiLenGrossWeightUnit); } }
        public string TareWeight { get { return _tareWeight; } set { _tareWeight = AdjustData(value, MessageLength.EdiLenTareWeight); } }
        public string TareWeightUnit { get { return _tareWeightUnit; } set { _tareWeightUnit = AdjustData(value, MessageLength.EdiLenTareWeightUnit); } }
        public string CargoMeasurement { get { return _cargoMeasurement; } set { _cargoMeasurement = AdjustData(value, MessageLength.EdiLenCargoMeasurement); } }
        public string KindofCargoMeasurement { get { return _kindofCargoMeasurement; } set { _kindofCargoMeasurement = AdjustData(value, MessageLength.EdiLenKindofCargoMeasurement); } }
        public string Imdg1 { get { return _imdg1; } set { _imdg1 = AdjustData(value, MessageLength.EdiLenImdg1); } }
        public string Imdg2 { get { return _imdg2; } set { _imdg2 = AdjustData(value, MessageLength.EdiLenImdg2); } }
        public string Imdg3 { get { return _imdg3; } set { _imdg3 = AdjustData(value, MessageLength.EdiLenImdg3); } }
        public string Imdg4 { get { return _imdg4; } set { _imdg4 = AdjustData(value, MessageLength.EdiLenImdg4); } }
        public string Imdg5 { get { return _imdg5; } set { _imdg5 = AdjustData(value, MessageLength.EdiLenImdg5); } }
        public string Imdg6 { get { return _imdg6; } set { _imdg6 = AdjustData(value, MessageLength.EdiLenImdg6); } }
        public string Undg1 { get { return _undg1; } set { _undg1 = AdjustData(value, MessageLength.EdiLenUndg1); } }
        public string Undg2 { get { return _undg2; } set { _undg2 = AdjustData(value, MessageLength.EdiLenUndg2); } }
        public string Undg3 { get { return _undg3; } set { _undg3 = AdjustData(value, MessageLength.EdiLenUndg3); } }
        public string Undg4 { get { return _undg4; } set { _undg4 = AdjustData(value, MessageLength.EdiLenUndg4); } }
        public string Undg5 { get { return _undg5; } set { _undg5 = AdjustData(value, MessageLength.EdiLenUndg5); } }
        public string Undg6 { get { return _undg6; } set { _undg6 = AdjustData(value, MessageLength.EdiLenUndg6); } }
        public string Ventilation { get { return _ventilation; } set { _ventilation = AdjustData(value, MessageLength.EdiLenVentilation); } }
        public string OutofgaugeF { get { return _outofgaugeF; } set { _outofgaugeF = AdjustData(value, MessageLength.EdiLenOutofgaugeF); } }
        public string OutofgaugeB { get { return _outofgaugeB; } set { _outofgaugeB = AdjustData(value, MessageLength.EdiLenOutofgaugeB); } }
        public string OutofgaugeR { get { return _outofgaugeR; } set { _outofgaugeR = AdjustData(value, MessageLength.EdiLenOutofgaugeR); } }
        public string OutofgaugeL { get { return _outofgaugeL; } set { _outofgaugeL = AdjustData(value, MessageLength.EdiLenOutofgaugeL); } }
        public string OutofgaugeH { get { return _outofgaugeH; } set { _outofgaugeH = AdjustData(value, MessageLength.EdiLenOutofgaugeH); } }
        public string OutofgaugeUnit { get { return _outofgaugeUnit; } set { _outofgaugeUnit = AdjustData(value, MessageLength.EdiLenOutofgaugeUnit); } }
        public string SetTemp { get { return _setTemp; } set { _setTemp = AdjustData(value, MessageLength.EdiLenSetTemp); } }
        public string FlashPoint { get { return _flashPoint; } set { _flashPoint = AdjustData(value, MessageLength.EdiLenFlashPoint); } }
        public string Remark { get { return _remark; } set { _remark = AdjustData(value, MessageLength.EdiLenRemark); } }
        public string FreeText1 { get { return _freeText1; } set { _freeText1 = AdjustData(value, MessageLength.EdiLenFreeText1); } }
        public string FreeText2 { get { return _freeText2; } set { _freeText2 = AdjustData(value, MessageLength.EdiLenFreeText2); } }
        public string OroshiListNo { get { return _oroshiListNo; } set { _oroshiListNo = AdjustData(value, MessageLength.EdiLenOroshiListNo); } }
        public string OroshiPermissionDate { get { return _oroshiPermissionDate; } set { _oroshiPermissionDate = AdjustData(value, MessageLength.EdiLenOroshiPermissionDate); } }
        public string LineCode { get { return _lineCode; } set { _lineCode = AdjustData(value, MessageLength.EdiLenLineCode); } }
        public string FreeTimeDate { get { return _freeTimeDate; } set { _freeTimeDate = AdjustData(value, MessageLength.EdiLenFreeTimeDate); } }
        public string InlandService { get { return _inlandService; } set { _inlandService = AdjustData(value, MessageLength.EdiLenInlandService); } }
        public string TsumiListNo { get { return _tsumiListNo; } set { _tsumiListNo = AdjustData(value, MessageLength.EdiLenTsumiListNo); } }
        public string TsumiPermissionDate { get { return _tsumiPermissionDate; } set { _tsumiPermissionDate = AdjustData(value, MessageLength.EdiLenTsumiPermissionDate); } }
        public string LeaseForOperatorCode { get { return _leaseForOperatorCode; } set { _leaseForOperatorCode = AdjustData(value, MessageLength.EdiLenLeaseForOperatorCode); } }
        public string Cbc { get { return _cbc; } set { _cbc = AdjustData(value, MessageLength.EdiLenCbc); } }
        public string StowageInstruction { get { return _stowageInstruction; } set { _stowageInstruction = AdjustData(value, MessageLength.EdiLenStowageInstruction); } }
        public string PlaceOfDeparture { get { return _placeOfDeparture; } set { _placeOfDeparture = AdjustData(value, MessageLength.EdiLenPlaceOfDeparture); } }
        public string AssignedPlaceofDelivery { get { return _assignedPlaceofDelivery; } set { _assignedPlaceofDelivery = AdjustData(value, MessageLength.EdiLenAssignedPlaceofDelivery); } }
        public string PickupInstruction { get { return _pickupInstruction; } set { _pickupInstruction = AdjustData(value, MessageLength.EdiLenPickupInstruction); } }
        public string ProhibitionCode { get { return _prohibitionCode; } set { _prohibitionCode = AdjustData(value, MessageLength.EdiLenProhibitionCode); } }

        /// <summary>
        /// 文字列を返す
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(RecordID);
            sb.Append(DataEntryTerminalCode);
            sb.Append(ContainerNo);
            sb.Append(ActivityDateTime);
            sb.Append(BerthCode);
            sb.Append(PortCode);
            sb.Append(GateInOutFlag);
            sb.Append(BaseStatus);
            sb.Append(StatusCode);
            sb.Append(ContainerOwener);
            sb.Append(ContainerOperator);
            sb.Append(Operatorsizetypeheight);
            sb.Append(Size);
            sb.Append(Type);
            sb.Append(Height);
            sb.Append(ContainerISOCode);
            sb.Append(YardForOperatorCode);
            sb.Append(VesselOperator);
            sb.Append(VesselCode);
            sb.Append(VesselName);
            sb.Append(VoyageNo);
            sb.Append(CallingSeq);
            sb.Append(Callsign);
            sb.Append(TranshipmentPort);
            sb.Append(SecondVesselCode);
            sb.Append(SecondVesselName);
            sb.Append(SecondVoyageNo);
            sb.Append(SecondCallingSeq);
            sb.Append(SecondCallsign);
            sb.Append(TranshipmentFlag);
            sb.Append(PorCode);
            sb.Append(Por);
            sb.Append(PolCode);
            sb.Append(Pol);
            sb.Append(PodCode);
            sb.Append(Pod);
            sb.Append(DelCode);
            sb.Append(Del);
            sb.Append(Cy);
            sb.Append(OtherCy);
            sb.Append(ReturnStatus);
            sb.Append(ReturnPlaceCode);
            sb.Append(ShippingLine);
            sb.Append(StowageLocation);
            sb.Append(DamageCode);
            sb.Append(DamageRank);
            sb.Append(DamageRemark);
            sb.Append(DamageDateTime);
            sb.Append(LeaseCode);
            sb.Append(FullEmpty);
            sb.Append(PodService);
            sb.Append(PolService);
            sb.Append(SocFlag);
            sb.Append(PqFlag);
            sb.Append(MarukanFlag);
            sb.Append(BlNo);
            sb.Append(BookingNo);
            sb.Append(BookingAllocationNo);
            sb.Append(ForwaderCode);
            sb.Append(ForwaderName);
            sb.Append(ShipperCode);
            sb.Append(ShipperName);
            sb.Append(ConsigneeCode);
            sb.Append(ConsigneeName);
            sb.Append(Commodity);
            sb.Append(TruckerCode);
            sb.Append(TruckerName);
            sb.Append(ShipmentNo);
            sb.Append(SealNo);
            sb.Append(NoofPackage);
            sb.Append(KindofPackage);
            sb.Append(GrossWeight);
            sb.Append(GrossWeightUnit);
            sb.Append(TareWeight);
            sb.Append(TareWeightUnit);
            sb.Append(CargoMeasurement);
            sb.Append(KindofCargoMeasurement);
            sb.Append(Imdg1);
            sb.Append(Imdg2);
            sb.Append(Imdg3);
            sb.Append(Imdg4);
            sb.Append(Imdg5);
            sb.Append(Imdg6);
            sb.Append(Undg1);
            sb.Append(Undg2);
            sb.Append(Undg3);
            sb.Append(Undg4);
            sb.Append(Undg5);
            sb.Append(Undg6);
            sb.Append(Ventilation);
            sb.Append(OutofgaugeF);
            sb.Append(OutofgaugeB);
            sb.Append(OutofgaugeR);
            sb.Append(OutofgaugeL);
            sb.Append(OutofgaugeH);
            sb.Append(OutofgaugeUnit);
            sb.Append(SetTemp);
            sb.Append(FlashPoint);
            sb.Append(Remark);
            sb.Append(FreeText1);
            sb.Append(FreeText2);
            sb.Append(OroshiListNo);
            sb.Append(OroshiPermissionDate);
            sb.Append(LineCode);
            sb.Append(FreeTimeDate);
            sb.Append(InlandService);
            sb.Append(TsumiListNo);
            sb.Append(TsumiPermissionDate);
            sb.Append(LeaseForOperatorCode);
            sb.Append(Cbc);
            sb.Append(StowageInstruction);
            sb.Append(PlaceOfDeparture);
            sb.Append(AssignedPlaceofDelivery);
            sb.Append(PickupInstruction);
            sb.Append(ProhibitionCode);

            //sb.Append(Environment.NewLine);
            return sb.ToString();
        }

        public MstContainer ToMstContainer()
        {
            var ret = new MstContainer();
            ret.PortScheduleId = 0;
            ret.BlId = 0;
            ret.BookingId = 0;
            ret.ContainerInfoId = 0;

            ret.ContainerNo = ContainerNo.TrimEnd();
            ret.ContainerSize = Size.TrimEnd();
            ret.ContainerType = Type.TrimEnd();
            ret.ContainerHeight = Height.TrimEnd();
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
            ret.VesselCd = VesselCode.TrimEnd();
            ret.VoyageNo = VoyageNo.TrimEnd();
            ret.Pol = PolCode.TrimEnd();
            ret.Pod = _podCode.TrimEnd();
            ret.Delivery = DelCode.TrimEnd();
            ret.RankCd = DamageCode.TrimEnd();
            ret.FreightformCd = FullEmpty.TrimEnd();
            ret.IsSoc = SocFlag.TrimEnd() == "1";
            ret.Seal1 = SealNo.TrimEnd();
            var bufd = 0d;
            if (double.TryParse(GrossWeight.TrimEnd(), out bufd))
            {
                ret.GrossWeight = (decimal)bufd;
            }
            var buf = 0;
            if (int.TryParse(OutofgaugeF.TrimEnd(), out buf))
            {
                ret.OverLengthFront = buf;
            }
            if (int.TryParse(OutofgaugeB.TrimEnd(), out buf))
            {
                ret.OverLengthAfter = buf;
            }
            if (int.TryParse(OutofgaugeR.TrimEnd(), out buf))
            {
                ret.OverWideRight = buf;
            }
            if (int.TryParse(OutofgaugeL.TrimEnd(), out buf))
            {
                ret.OverWideLeft = buf;
            }
            if (int.TryParse(OutofgaugeH.TrimEnd(), out buf))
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
            ret.Pol = PolCode;
            ret.Pod = PodCode;
            ret.Delivery = DelCode;
            ret.ReturnPlaceCd = ReturnPlaceCode.TrimEnd();
            ret.DangerImdg1 = Imdg1.TrimEnd();
            ret.DangerImdg2 = Imdg2.TrimEnd();
            ret.DangerImdg3 = Imdg3.TrimEnd();
            ret.DangerImdg4 = Imdg4.TrimEnd();
            ret.DangerImdg5 = Imdg5.TrimEnd();
            ret.DangerUn1 = Undg1.TrimEnd();
            ret.DangerUn2 = Undg2.TrimEnd();
            ret.DangerUn3 = Undg3.TrimEnd();
            ret.DangerUn4 = Undg4.TrimEnd();
            ret.DangerUn5 = Undg5.TrimEnd();
            ret.VentilatorOpeningDiv = Ventilation.TrimEnd();

            return ret;
        }

        public MstBl ToMstBl(int? portScheduleId, int? blId)
        {
            var ret = new MstBl();
            ret.PortScheduleId = portScheduleId;
            ret.BlId = blId ?? 0;
            ret.BlNo = BlNo;
            ret.ConsigneeNm = ConsigneeName;
            ret.Por = PorCode;
            ret.Pol = PolCode;
            ret.Pod = PodCode;
            ret.FinalDestinationCd = DelCode;
            return ret;
        }

        public MstBooking ToMstBooking(int? portScheduleId, int? bookingId)
        {
            var ret = new MstBooking();
            ret.PortScheduleId = 0;
            ret.BookingId = bookingId ?? 0;
            ret.BookingNo = BookingNo;
            ret.ConsigneeNm = ConsigneeName;
            ret.Por = PorCode;
            ret.Pol = PolCode;
            ret.Pod = PodCode;
            ret.FinalDestinationCd = DelCode;
            return ret;
        }

        public MstPermission ToMstPermission()
        {
            var ret = new MstPermission();
            ret.PortScheduleId = 0;
            ret.BlId = 0;
            ret.BookingId = 0;
            ret.ContainerInfoId = 0;

            ret.ContainerNo = ContainerNo.TrimEnd();
            ret.LdListNo = TsumiListNo.TrimEnd();
            ret.DsListNo = OroshiListNo.TrimEnd();
            ret.LdListDate = TsumiPermissionDate.ToDate();
            ret.DsListDate = OroshiPermissionDate.ToDate();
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

        public YotWorkSchedule ToYotWorkSchedule()
        {
            var ret = new YotWorkSchedule();
            ret.ContainerInfoId = 0;

            ret.ContainerNo = ContainerNo.TrimEnd();
            ret.ContainerSize = Size.TrimEnd();
            ret.ContainerType = Type.TrimEnd();
            ret.ContainerHeight = Height.TrimEnd();
            ret.FreightformCd = FullEmpty.TrimEnd();
            if (GateInOutFlag.TrimEnd() == "I")
            { //搬入
                if (BaseStatus.TrimEnd() == "I")
                {
                    ret.OperationCd = OperationCode._importIn;
                }
                else if (BaseStatus.TrimEnd() == "X")
                {
                    ret.OperationCd = OperationCode._exportIn;
                }
                else
                {
                    ret.OperationCd = OperationCode._vanIn;
                }
                ret.InventoryStatusTo = InventoryStatus.GetStatusGateInWorkEnd(ret.OperationCd, ret.FreightformCd);
            }
            else
            { //搬出
                if (BaseStatus.TrimEnd() == "I")
                {
                    ret.OperationCd = OperationCode._importOut;
                }
                else if (BaseStatus.TrimEnd() == "X")
                {
                    ret.OperationCd = OperationCode._exportOut;
                }
                else
                {
                    ret.OperationCd = OperationCode._vanOut;
                }
                //todo: 一旦一律管理外扱いにする
                ret.InventoryStatusTo = InventoryStatus.GetStatusGateOutWorkEnd(ret.OperationCd, ret.FreightformCd);
            }
            ret.WorkEndDt = ActivityDateTime.ToDate();
            ret.VesselCd = VesselCode.TrimEnd();
            if (BaseStatus.TrimEnd() == "I")
            {
                ret.DsVoyageNo = VoyageNo.TrimEnd();
            }
            else if (BaseStatus.TrimEnd() == "X")
            {
                ret.LdVoyageNo = VoyageNo.TrimEnd();
            }
            ret.TerminalCd = Cy.TrimEnd();
            ret.DamageSoundDiv = DamageCode.TrimEnd();
            ret.BlNo = BlNo.TrimEnd();
            ret.BookingNo = BookingNo.TrimEnd();
            var bufd = 0d;
            if (double.TryParse(GrossWeight.TrimEnd(), out bufd))
            {
                ret.GrossWeight = (decimal)bufd;
            }
            ret.SetReeferTemp = SetTemp.TrimEnd();
            ret.Remarks = Remark.TrimEnd();
            return ret;
        }
    }
}
