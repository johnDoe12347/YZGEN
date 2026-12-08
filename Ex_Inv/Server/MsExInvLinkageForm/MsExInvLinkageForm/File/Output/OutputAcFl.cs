using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Output;

namespace MsExInvLinkage
{
    internal class OutputAcFl : EdiBase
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
        private string _operatorSizeTypeHeight;
        private string _size;
        private string _type;
        private string _height;
        private string _containerIsoCode;
        private string _yardForOperatorCode;
        private string _vesselOperator;
        private string _vesselCode;
        private string _vesselName;
        private string _voyageno;
        private string _callingSeq;
        private string _callsign;
        private string _transhipmentPort;
        private string _secondVesselCode;
        private string _secondVesselName;
        private string _secondVoyageNo;
        private string _secondCallingSeq;
        private string _secondCallsign;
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
        private string _pODService;
        private string _pOLService;
        private string _sOCFlag;
        private string _pQFlag;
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
        private string _outOfGaugeF;
        private string _outOfGaugeB;
        private string _outOfGaugeR;
        private string _outOfGaugeL;
        private string _outOfGaugeH;
        private string _outOfGaugeUnit;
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
        private string _placeofDeparture;
        private string _assignedPlaceofDelivery;
        private string _pickupInstruction;
        private string _prohibitionCode;

        /// <summary>
        /// デフォルトコンストラクタ
        /// </summary>
        public OutputAcFl()
        {
            SplitData("");
            RecordID = "FL1";
            DataEntryTerminalCode = "ROKKO";
            PortCode = "JPUKB";
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public OutputAcFl(string data)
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
            index = CutData(dataArray, ref _recordID, index, OutputMessageLength.EdiLenRecordID);
            index = CutData(dataArray, ref _dataEntryTerminalCode, index, OutputMessageLength.EdiLenDataEntryTerminalCode);
            index = CutData(dataArray, ref _containerNo, index, OutputMessageLength.EdiLenContainerNoD);
            index = CutData(dataArray, ref _activityDateTime, index, OutputMessageLength.EdiLenActivityDateTime);
            index = CutData(dataArray, ref _berthCode, index, OutputMessageLength.EdiLenBerthCode);
            index = CutData(dataArray, ref _portCode, index, OutputMessageLength.EdiLenMyPortCode);
            index = CutData(dataArray, ref _gateInOutFlag, index, OutputMessageLength.EdiLenGateInOutFlag);
            index = CutData(dataArray, ref _baseStatus, index, OutputMessageLength.EdiLenBaseStatus);
            index = CutData(dataArray, ref _statusCode, index, OutputMessageLength.EdiLenStatusCode);
            index = CutData(dataArray, ref _containerOwener, index, OutputMessageLength.EdiLenContainerOwener);
            index = CutData(dataArray, ref _containerOperator, index, OutputMessageLength.EdiLenContainerOperator);
            index = CutData(dataArray, ref _operatorSizeTypeHeight, index, OutputMessageLength.EdiLenOperatorSizeTypeHeight);
            index = CutData(dataArray, ref _size, index, OutputMessageLength.EdiLenSize);
            index = CutData(dataArray, ref _type, index, OutputMessageLength.EdiLenType);
            index = CutData(dataArray, ref _height, index, OutputMessageLength.EdiLenHeight);
            index = CutData(dataArray, ref _containerIsoCode, index, OutputMessageLength.EdiLenContainerIsoCode);
            index = CutData(dataArray, ref _yardForOperatorCode, index, OutputMessageLength.EdiLenYardForOperatorCode);
            index = CutData(dataArray, ref _vesselOperator, index, OutputMessageLength.EdiLenVesselOperator);
            index = CutData(dataArray, ref _vesselCode, index, OutputMessageLength.EdiLenVesselCode);
            index = CutData(dataArray, ref _vesselName, index, OutputMessageLength.EdiLenVesselName);
            index = CutData(dataArray, ref _voyageno, index, OutputMessageLength.EdiLenVoyageNoLong);
            index = CutData(dataArray, ref _callingSeq, index, OutputMessageLength.EdiLenCallingSeq);
            index = CutData(dataArray, ref _callsign, index, OutputMessageLength.EdiLenCallsign);
            index = CutData(dataArray, ref _transhipmentPort, index, OutputMessageLength.EdiLenTranshipmentPort);
            index = CutData(dataArray, ref _secondVesselCode, index, OutputMessageLength.EdiLenSecondVesselCode);
            index = CutData(dataArray, ref _secondVesselName, index, OutputMessageLength.EdiLenVesselName);
            index = CutData(dataArray, ref _secondVoyageNo, index, OutputMessageLength.EdiLenSecondVoyageNo);
            index = CutData(dataArray, ref _secondCallingSeq, index, OutputMessageLength.EdiLenCallingSeq);
            index = CutData(dataArray, ref _secondCallsign, index, OutputMessageLength.EdiLenCallsign);
            index = CutData(dataArray, ref _transhipmentFlag, index, OutputMessageLength.EdiLenTranshipmentFlag);
            index = CutData(dataArray, ref _porCode, index, OutputMessageLength.EdiLenPortCode);
            index = CutData(dataArray, ref _por, index, OutputMessageLength.EdiLenPort);
            index = CutData(dataArray, ref _polCode, index, OutputMessageLength.EdiLenPortCode);
            index = CutData(dataArray, ref _pol, index, OutputMessageLength.EdiLenPortShort);
            index = CutData(dataArray, ref _podCode, index, OutputMessageLength.EdiLenPortCode);
            index = CutData(dataArray, ref _pod, index, OutputMessageLength.EdiLenPortShort);
            index = CutData(dataArray, ref _delCode, index, OutputMessageLength.EdiLenPortCode);
            index = CutData(dataArray, ref _del, index, OutputMessageLength.EdiLenPort);
            index = CutData(dataArray, ref _cy, index, OutputMessageLength.EdiLenCy);
            index = CutData(dataArray, ref _otherCy, index, OutputMessageLength.EdiLenOtherCy);
            index = CutData(dataArray, ref _returnStatus, index, OutputMessageLength.EdiLenReturnStatus);
            index = CutData(dataArray, ref _returnPlaceCode, index, OutputMessageLength.EdiLenReturnPlaceCode);
            index = CutData(dataArray, ref _shippingLine, index, OutputMessageLength.EdiLenShippingLine);
            index = CutData(dataArray, ref _stowageLocation, index, OutputMessageLength.EdiLenStowageLocation);
            index = CutData(dataArray, ref _damageCode, index, OutputMessageLength.EdiLenDamageCode);
            index = CutData(dataArray, ref _damageRank, index, OutputMessageLength.EdiLenDamageRank);
            index = CutData(dataArray, ref _damageRemark, index, OutputMessageLength.EdiLenDamageRemark);
            index = CutData(dataArray, ref _damageDateTime, index, OutputMessageLength.EdiLenDamageDateTime);
            index = CutData(dataArray, ref _leaseCode, index, OutputMessageLength.EdiLenLeaseCode);
            index = CutData(dataArray, ref _fullEmpty, index, OutputMessageLength.EdiLenFullEmpty);
            index = CutData(dataArray, ref _pODService, index, OutputMessageLength.EdiLenPODService);
            index = CutData(dataArray, ref _pOLService, index, OutputMessageLength.EdiLenPOLService);
            index = CutData(dataArray, ref _sOCFlag, index, OutputMessageLength.EdiLenSOCFlag);
            index = CutData(dataArray, ref _pQFlag, index, OutputMessageLength.EdiLenPQFlag);
            index = CutData(dataArray, ref _marukanFlag, index, OutputMessageLength.EdiLenMarukanFlag);
            index = CutData(dataArray, ref _blNo, index, OutputMessageLength.EdiLenBlNo);
            index = CutData(dataArray, ref _bookingNo, index, OutputMessageLength.EdiLenBookingNo);
            index = CutData(dataArray, ref _bookingAllocationNo, index, OutputMessageLength.EdiLenBookingAllocationNo);
            index = CutData(dataArray, ref _forwaderCode, index, OutputMessageLength.EdiLenForwaderCode);
            index = CutData(dataArray, ref _forwaderName, index, OutputMessageLength.EdiLenForwaderName);
            index = CutData(dataArray, ref _shipperCode, index, OutputMessageLength.EdiLenShipperCode);
            index = CutData(dataArray, ref _shipperName, index, OutputMessageLength.EdiLenShipperName);
            index = CutData(dataArray, ref _consigneeCode, index, OutputMessageLength.EdiLenConsigneeCode);
            index = CutData(dataArray, ref _consigneeName, index, OutputMessageLength.EdiLenConsigneeName);
            index = CutData(dataArray, ref _commodity, index, OutputMessageLength.EdiLenCommodity);
            index = CutData(dataArray, ref _truckerCode, index, OutputMessageLength.EdiLenTruckerCode);
            index = CutData(dataArray, ref _truckerName, index, OutputMessageLength.EdiLenTruckerName);
            index = CutData(dataArray, ref _shipmentNo, index, OutputMessageLength.EdiLenShipmentNo);
            index = CutData(dataArray, ref _sealNo, index, OutputMessageLength.EdiLenSealNo);
            index = CutData(dataArray, ref _noofPackage, index, OutputMessageLength.EdiLenNoofPackage);
            index = CutData(dataArray, ref _kindofPackage, index, OutputMessageLength.EdiLenKindofPackage);
            index = CutData(dataArray, ref _grossWeight, index, OutputMessageLength.EdiLenGrossWeight);
            index = CutData(dataArray, ref _grossWeightUnit, index, OutputMessageLength.EdiLenGrossWeightUnit);
            index = CutData(dataArray, ref _tareWeight, index, OutputMessageLength.EdiLenTareWeight);
            index = CutData(dataArray, ref _tareWeightUnit, index, OutputMessageLength.EdiLenTareWeightUnit);
            index = CutData(dataArray, ref _cargoMeasurement, index, OutputMessageLength.EdiLenCargoMeasurement);
            index = CutData(dataArray, ref _kindofCargoMeasurement, index, OutputMessageLength.EdiLenKindofCargoMeasurement);
            index = CutData(dataArray, ref _imdg1, index, OutputMessageLength.EdiLenImdg);
            index = CutData(dataArray, ref _imdg2, index, OutputMessageLength.EdiLenImdg);
            index = CutData(dataArray, ref _imdg3, index, OutputMessageLength.EdiLenImdg);
            index = CutData(dataArray, ref _imdg4, index, OutputMessageLength.EdiLenImdg);
            index = CutData(dataArray, ref _imdg5, index, OutputMessageLength.EdiLenImdg);
            index = CutData(dataArray, ref _imdg6, index, OutputMessageLength.EdiLenImdg);
            index = CutData(dataArray, ref _undg1, index, OutputMessageLength.EdiLenUndg);
            index = CutData(dataArray, ref _undg2, index, OutputMessageLength.EdiLenUndg);
            index = CutData(dataArray, ref _undg3, index, OutputMessageLength.EdiLenUndg);
            index = CutData(dataArray, ref _undg4, index, OutputMessageLength.EdiLenUndg);
            index = CutData(dataArray, ref _undg5, index, OutputMessageLength.EdiLenUndg);
            index = CutData(dataArray, ref _undg6, index, OutputMessageLength.EdiLenUndg);
            index = CutData(dataArray, ref _ventilation, index, OutputMessageLength.EdiLenVentilation);
            index = CutData(dataArray, ref _outOfGaugeF, index, OutputMessageLength.EdiLenOutOfGauge);
            index = CutData(dataArray, ref _outOfGaugeB, index, OutputMessageLength.EdiLenOutOfGauge);
            index = CutData(dataArray, ref _outOfGaugeR, index, OutputMessageLength.EdiLenOutOfGauge);
            index = CutData(dataArray, ref _outOfGaugeL, index, OutputMessageLength.EdiLenOutOfGauge);
            index = CutData(dataArray, ref _outOfGaugeH, index, OutputMessageLength.EdiLenOutOfGauge);
            index = CutData(dataArray, ref _outOfGaugeUnit, index, OutputMessageLength.EdiLenOutOfGaugeUnit);
            index = CutData(dataArray, ref _setTemp, index, OutputMessageLength.EdiLenSetTemp);
            index = CutData(dataArray, ref _flashPoint, index, OutputMessageLength.EdiLenFlashPoint);
            index = CutData(dataArray, ref _remark, index, OutputMessageLength.EdiLenRemark);
            index = CutData(dataArray, ref _freeText1, index, OutputMessageLength.EdiLenFreeText);
            index = CutData(dataArray, ref _freeText2, index, OutputMessageLength.EdiLenFreeText);
            index = CutData(dataArray, ref _oroshiListNo, index, OutputMessageLength.EdiLenOroshiListNo);
            index = CutData(dataArray, ref _oroshiPermissionDate, index, OutputMessageLength.EdiLenOroshiPermissionDate);
            index = CutData(dataArray, ref _lineCode, index, OutputMessageLength.EdiLenLineCode);
            index = CutData(dataArray, ref _freeTimeDate, index, OutputMessageLength.EdiLenFreeTimeDate);
            index = CutData(dataArray, ref _inlandService, index, OutputMessageLength.EdiLenInlandService);
            index = CutData(dataArray, ref _tsumiListNo, index, OutputMessageLength.EdiLenTsumiListNo);
            index = CutData(dataArray, ref _tsumiPermissionDate, index, OutputMessageLength.EdiLenTsumiPermissionDate);
            index = CutData(dataArray, ref _leaseForOperatorCode, index, OutputMessageLength.EdiLenLeaseForOperatorCode);
            index = CutData(dataArray, ref _cbc, index, OutputMessageLength.EdiLenCbc);
            index = CutData(dataArray, ref _stowageInstruction, index, OutputMessageLength.EdiLenStowageInstruction);
            index = CutData(dataArray, ref _placeofDeparture, index, OutputMessageLength.EdiLenPlaceofDeparture);
            index = CutData(dataArray, ref _assignedPlaceofDelivery, index, OutputMessageLength.EdiLenAssignedPlaceofDelivery);
            index = CutData(dataArray, ref _pickupInstruction, index, OutputMessageLength.EdiLenPickupInstruction);
            index = CutData(dataArray, ref _prohibitionCode, index, OutputMessageLength.EdiLenProhibitionCode);

            //var sCrlf = "";
            //index = CutData(dataArray, ref sCrlf, index, MessageLength.CommonCrLf);
            MsgLength = index - startIndex;
        }
        public string RecordID { get { return _recordID; } set { _recordID = AdjustData(value, OutputMessageLength.EdiLenRecordID); } }
        public string DataEntryTerminalCode { get { return _dataEntryTerminalCode; } set { _dataEntryTerminalCode = AdjustData(value, OutputMessageLength.EdiLenDataEntryTerminalCode); } }
        public string ContainerNo { get { return _containerNo; } set { _containerNo = AdjustData(value, OutputMessageLength.EdiLenContainerNoD); } }
        public string ActivityDateTime { get { return _activityDateTime; } set { _activityDateTime = AdjustData(value, OutputMessageLength.EdiLenActivityDateTime); } }
        public string BerthCode { get { return _berthCode; } set { _berthCode = AdjustData(value, OutputMessageLength.EdiLenBerthCode); } }
        public string PortCode { get { return _portCode; } set { _portCode = AdjustData(value, OutputMessageLength.EdiLenMyPortCode); } }
        public string GateInOutFlag { get { return _gateInOutFlag; } set { _gateInOutFlag = AdjustData(value, OutputMessageLength.EdiLenGateInOutFlag); } }
        public string BaseStatus { get { return _baseStatus; } set { _baseStatus = AdjustData(value, OutputMessageLength.EdiLenBaseStatus); } }
        public string StatusCode { get { return _statusCode; } set { _statusCode = AdjustData(value, OutputMessageLength.EdiLenStatusCode); } }
        public string ContainerOwener { get { return _containerOwener; } set { _containerOwener = AdjustData(value, OutputMessageLength.EdiLenContainerOwener); } }
        public string ContainerOperator { get { return _containerOperator; } set { _containerOperator = AdjustData(value, OutputMessageLength.EdiLenContainerOperator); } }
        public string OperatorSizeTypeHeight { get { return _operatorSizeTypeHeight; } set { _operatorSizeTypeHeight = AdjustData(value, OutputMessageLength.EdiLenOperatorSizeTypeHeight); } }
        public string Size { get { return _size; } set { _size = AdjustData(value, OutputMessageLength.EdiLenSize); } }
        public string Type { get { return _type; } set { _type = AdjustData(value, OutputMessageLength.EdiLenType); } }
        public string Height { get { return _height; } set { _height = AdjustData(value, OutputMessageLength.EdiLenHeight); } }
        public string ContainerIsoCode { get { return _containerIsoCode; } set { _containerIsoCode = AdjustData(value, OutputMessageLength.EdiLenContainerIsoCode); } }
        public string YardForOperatorCode { get { return _yardForOperatorCode; } set { _yardForOperatorCode = AdjustData(value, OutputMessageLength.EdiLenYardForOperatorCode); } }
        public string VesselOperator { get { return _vesselOperator; } set { _vesselOperator = AdjustData(value, OutputMessageLength.EdiLenVesselOperator); } }
        public string VesselCode { get { return _vesselCode; } set { _vesselCode = AdjustData(value, OutputMessageLength.EdiLenVesselCode); } }
        public string VesselName { get { return _vesselName; } set { _vesselName = AdjustData(value, OutputMessageLength.EdiLenVesselName); } }
        public string Voyageno { get { return _voyageno; } set { _voyageno = AdjustData(value, OutputMessageLength.EdiLenVoyageNoLong); } }
        public string CallingSeq { get { return _callingSeq; } set { _callingSeq = AdjustData(value, OutputMessageLength.EdiLenCallingSeq); } }
        public string Callsign { get { return _callsign; } set { _callsign = AdjustData(value, OutputMessageLength.EdiLenCallsign); } }
        public string TranshipmentPort { get { return _transhipmentPort; } set { _transhipmentPort = AdjustData(value, OutputMessageLength.EdiLenTranshipmentPort); } }
        public string SecondVesselCode { get { return _secondVesselCode; } set { _secondVesselCode = AdjustData(value, OutputMessageLength.EdiLenSecondVesselCode); } }
        public string SecondVesselName { get { return _secondVesselName; } set { _secondVesselName = AdjustData(value, OutputMessageLength.EdiLenVesselName); } }
        public string SecondVoyageNo { get { return _secondVoyageNo; } set { _secondVoyageNo = AdjustData(value, OutputMessageLength.EdiLenSecondVoyageNo); } }
        public string SecondCallingSeq { get { return _secondCallingSeq; } set { _secondCallingSeq = AdjustData(value, OutputMessageLength.EdiLenCallingSeq); } }
        public string SecondCallsign { get { return _secondCallsign; } set { _secondCallsign = AdjustData(value, OutputMessageLength.EdiLenCallsign); } }
        public string TranshipmentFlag { get { return _transhipmentFlag; } set { _transhipmentFlag = AdjustData(value, OutputMessageLength.EdiLenTranshipmentFlag); } }
        public string PorCode { get { return _porCode; } set { _porCode = AdjustData(value, OutputMessageLength.EdiLenPortCode); } }
        public string Por { get { return _por; } set { _por = AdjustData(value, OutputMessageLength.EdiLenPort); } }
        public string PolCode { get { return _polCode; } set { _polCode = AdjustData(value, OutputMessageLength.EdiLenPortCode); } }
        public string Pol { get { return _pol; } set { _pol = AdjustData(value, OutputMessageLength.EdiLenPortShort); } }
        public string PodCode { get { return _podCode; } set { _podCode = AdjustData(value, OutputMessageLength.EdiLenPortCode); } }
        public string Pod { get { return _pod; } set { _pod = AdjustData(value, OutputMessageLength.EdiLenPortShort); } }
        public string DelCode { get { return _delCode; } set { _delCode = AdjustData(value, OutputMessageLength.EdiLenPortCode); } }
        public string Del { get { return _del; } set { _del = AdjustData(value, OutputMessageLength.EdiLenPort); } }
        public string Cy { get { return _cy; } set { _cy = AdjustData(value, OutputMessageLength.EdiLenCy); } }
        public string OtherCy { get { return _otherCy; } set { _otherCy = AdjustData(value, OutputMessageLength.EdiLenOtherCy); } }
        public string ReturnStatus { get { return _returnStatus; } set { _returnStatus = AdjustData(value, OutputMessageLength.EdiLenReturnStatus); } }
        public string ReturnPlaceCode { get { return _returnPlaceCode; } set { _returnPlaceCode = AdjustData(value, OutputMessageLength.EdiLenReturnPlaceCode); } }
        public string ShippingLine { get { return _shippingLine; } set { _shippingLine = AdjustData(value, OutputMessageLength.EdiLenShippingLine); } }
        public string StowageLocation { get { return _stowageLocation; } set { _stowageLocation = AdjustData(value, OutputMessageLength.EdiLenStowageLocation); } }
        public string DamageCode { get { return _damageCode; } set { _damageCode = AdjustData(value, OutputMessageLength.EdiLenDamageCode); } }
        public string DamageRank { get { return _damageRank; } set { _damageRank = AdjustData(value, OutputMessageLength.EdiLenDamageRank); } }
        public string DamageRemark { get { return _damageRemark; } set { _damageRemark = AdjustData(value, OutputMessageLength.EdiLenDamageRemark); } }
        public string DamageDateTime { get { return _damageDateTime; } set { _damageDateTime = AdjustData(value, OutputMessageLength.EdiLenDamageDateTime); } }
        public string LeaseCode { get { return _leaseCode; } set { _leaseCode = AdjustData(value, OutputMessageLength.EdiLenLeaseCode); } }
        public string FullEmpty { get { return _fullEmpty; } set { _fullEmpty = AdjustData(value, OutputMessageLength.EdiLenFullEmpty); } }
        public string PODService { get { return _pODService; } set { _pODService = AdjustData(value, OutputMessageLength.EdiLenPODService); } }
        public string POLService { get { return _pOLService; } set { _pOLService = AdjustData(value, OutputMessageLength.EdiLenPOLService); } }
        public string SOCFlag { get { return _sOCFlag; } set { _sOCFlag = AdjustData(value, OutputMessageLength.EdiLenSOCFlag); } }
        public string PQFlag { get { return _pQFlag; } set { _pQFlag = AdjustData(value, OutputMessageLength.EdiLenPQFlag); } }
        public string MarukanFlag { get { return _marukanFlag; } set { _marukanFlag = AdjustData(value, OutputMessageLength.EdiLenMarukanFlag); } }
        public string BlNo { get { return _blNo; } set { _blNo = AdjustData(value, OutputMessageLength.EdiLenBlNo); } }
        public string BookingNo { get { return _bookingNo; } set { _bookingNo = AdjustData(value, OutputMessageLength.EdiLenBookingNo); } }
        public string BookingAllocationNo { get { return _bookingAllocationNo; } set { _bookingAllocationNo = AdjustData(value, OutputMessageLength.EdiLenBookingAllocationNo); } }
        public string ForwaderCode { get { return _forwaderCode; } set { _forwaderCode = AdjustData(value, OutputMessageLength.EdiLenForwaderCode); } }
        public string ForwaderName { get { return _forwaderName; } set { _forwaderName = AdjustData(value, OutputMessageLength.EdiLenForwaderName); } }
        public string ShipperCode { get { return _shipperCode; } set { _shipperCode = AdjustData(value, OutputMessageLength.EdiLenShipperCode); } }
        public string ShipperName { get { return _shipperName; } set { _shipperName = AdjustData(value, OutputMessageLength.EdiLenShipperName); } }
        public string ConsigneeCode { get { return _consigneeCode; } set { _consigneeCode = AdjustData(value, OutputMessageLength.EdiLenConsigneeCode); } }
        public string ConsigneeName { get { return _consigneeName; } set { _consigneeName = AdjustData(value, OutputMessageLength.EdiLenConsigneeName); } }
        public string Commodity { get { return _commodity; } set { _commodity = AdjustData(value, OutputMessageLength.EdiLenCommodity); } }
        public string TruckerCode { get { return _truckerCode; } set { _truckerCode = AdjustData(value, OutputMessageLength.EdiLenTruckerCode); } }
        public string TruckerName { get { return _truckerName; } set { _truckerName = AdjustData(value, OutputMessageLength.EdiLenTruckerName); } }
        public string ShipmentNo { get { return _shipmentNo; } set { _shipmentNo = AdjustData(value, OutputMessageLength.EdiLenShipmentNo); } }
        public string SealNo { get { return _sealNo; } set { _sealNo = AdjustData(value, OutputMessageLength.EdiLenSealNo); } }
        public string NoofPackage { get { return _noofPackage; } set { _noofPackage = AdjustData(value, OutputMessageLength.EdiLenNoofPackage); } }
        public string KindofPackage { get { return _kindofPackage; } set { _kindofPackage = AdjustData(value, OutputMessageLength.EdiLenKindofPackage); } }
        public string GrossWeight { get { return _grossWeight; } set { _grossWeight = AdjustData(value, OutputMessageLength.EdiLenGrossWeight); } }
        public string GrossWeightUnit { get { return _grossWeightUnit; } set { _grossWeightUnit = AdjustData(value, OutputMessageLength.EdiLenGrossWeightUnit); } }
        public string TareWeight { get { return _tareWeight; } set { _tareWeight = AdjustData(value, OutputMessageLength.EdiLenTareWeight); } }
        public string TareWeightUnit { get { return _tareWeightUnit; } set { _tareWeightUnit = AdjustData(value, OutputMessageLength.EdiLenTareWeightUnit); } }
        public string CargoMeasurement { get { return _cargoMeasurement; } set { _cargoMeasurement = AdjustData(value, OutputMessageLength.EdiLenCargoMeasurement); } }
        public string KindofCargoMeasurement { get { return _kindofCargoMeasurement; } set { _kindofCargoMeasurement = AdjustData(value, OutputMessageLength.EdiLenKindofCargoMeasurement); } }
        public string Imdg1 { get { return _imdg1; } set { _imdg1 = AdjustData(value, OutputMessageLength.EdiLenImdg); } }
        public string Imdg2 { get { return _imdg2; } set { _imdg2 = AdjustData(value, OutputMessageLength.EdiLenImdg); } }
        public string Imdg3 { get { return _imdg3; } set { _imdg3 = AdjustData(value, OutputMessageLength.EdiLenImdg); } }
        public string Imdg4 { get { return _imdg4; } set { _imdg4 = AdjustData(value, OutputMessageLength.EdiLenImdg); } }
        public string Imdg5 { get { return _imdg5; } set { _imdg5 = AdjustData(value, OutputMessageLength.EdiLenImdg); } }
        public string Imdg6 { get { return _imdg6; } set { _imdg6 = AdjustData(value, OutputMessageLength.EdiLenImdg); } }
        public string Undg1 { get { return _undg1; } set { _undg1 = AdjustData(value, OutputMessageLength.EdiLenUndg); } }
        public string Undg2 { get { return _undg2; } set { _undg2 = AdjustData(value, OutputMessageLength.EdiLenUndg); } }
        public string Undg3 { get { return _undg3; } set { _undg3 = AdjustData(value, OutputMessageLength.EdiLenUndg); } }
        public string Undg4 { get { return _undg4; } set { _undg4 = AdjustData(value, OutputMessageLength.EdiLenUndg); } }
        public string Undg5 { get { return _undg5; } set { _undg5 = AdjustData(value, OutputMessageLength.EdiLenUndg); } }
        public string Undg6 { get { return _undg6; } set { _undg6 = AdjustData(value, OutputMessageLength.EdiLenUndg); } }
        public string Ventilation { get { return _ventilation; } set { _ventilation = AdjustData(value, OutputMessageLength.EdiLenVentilation); } }
        public string OutOfGaugeF { get { return _outOfGaugeF; } set { _outOfGaugeF = AdjustData(value, OutputMessageLength.EdiLenOutOfGauge); } }
        public string OutOfGaugeB { get { return _outOfGaugeB; } set { _outOfGaugeB = AdjustData(value, OutputMessageLength.EdiLenOutOfGauge); } }
        public string OutOfGaugeR { get { return _outOfGaugeR; } set { _outOfGaugeR = AdjustData(value, OutputMessageLength.EdiLenOutOfGauge); } }
        public string OutOfGaugeL { get { return _outOfGaugeL; } set { _outOfGaugeL = AdjustData(value, OutputMessageLength.EdiLenOutOfGauge); } }
        public string OutOfGaugeH { get { return _outOfGaugeH; } set { _outOfGaugeH = AdjustData(value, OutputMessageLength.EdiLenOutOfGauge); } }
        public string OutOfGaugeUnit { get { return _outOfGaugeUnit; } set { _outOfGaugeUnit = AdjustData(value, OutputMessageLength.EdiLenOutOfGaugeUnit); } }
        public string SetTemp { get { return _setTemp; } set { _setTemp = AdjustData(value, OutputMessageLength.EdiLenSetTemp); } }
        public string FlashPoint { get { return _flashPoint; } set { _flashPoint = AdjustData(value, OutputMessageLength.EdiLenFlashPoint); } }
        public string Remark { get { return _remark; } set { _remark = AdjustData(value, OutputMessageLength.EdiLenRemark); } }
        public string FreeText1 { get { return _freeText1; } set { _freeText1 = AdjustData(value, OutputMessageLength.EdiLenFreeText); } }
        public string FreeText2 { get { return _freeText2; } set { _freeText2 = AdjustData(value, OutputMessageLength.EdiLenFreeText); } }
        public string OroshiListNo { get { return _oroshiListNo; } set { _oroshiListNo = AdjustData(value, OutputMessageLength.EdiLenOroshiListNo); } }
        public string OroshiPermissionDate { get { return _oroshiPermissionDate; } set { _oroshiPermissionDate = AdjustData(value, OutputMessageLength.EdiLenOroshiPermissionDate); } }
        public string LineCode { get { return _lineCode; } set { _lineCode = AdjustData(value, OutputMessageLength.EdiLenLineCode); } }
        public string FreeTimeDate { get { return _freeTimeDate; } set { _freeTimeDate = AdjustData(value, OutputMessageLength.EdiLenFreeTimeDate); } }
        public string InlandService { get { return _inlandService; } set { _inlandService = AdjustData(value, OutputMessageLength.EdiLenInlandService); } }
        public string TsumiListNo { get { return _tsumiListNo; } set { _tsumiListNo = AdjustData(value, OutputMessageLength.EdiLenTsumiListNo); } }
        public string TsumiPermissionDate { get { return _tsumiPermissionDate; } set { _tsumiPermissionDate = AdjustData(value, OutputMessageLength.EdiLenTsumiPermissionDate); } }
        public string LeaseForOperatorCode { get { return _leaseForOperatorCode; } set { _leaseForOperatorCode = AdjustData(value, OutputMessageLength.EdiLenLeaseForOperatorCode); } }
        public string Cbc { get { return _cbc; } set { _cbc = AdjustData(value, OutputMessageLength.EdiLenCbc); } }
        public string StowageInstruction { get { return _stowageInstruction; } set { _stowageInstruction = AdjustData(value, OutputMessageLength.EdiLenStowageInstruction); } }
        public string PlaceofDeparture { get { return _placeofDeparture; } set { _placeofDeparture = AdjustData(value, OutputMessageLength.EdiLenPlaceofDeparture); } }
        public string AssignedPlaceofDelivery { get { return _assignedPlaceofDelivery; } set { _assignedPlaceofDelivery = AdjustData(value, OutputMessageLength.EdiLenAssignedPlaceofDelivery); } }
        public string PickupInstruction { get { return _pickupInstruction; } set { _pickupInstruction = AdjustData(value, OutputMessageLength.EdiLenPickupInstruction); } }
        public string ProhibitionCode { get { return _prohibitionCode; } set { _prohibitionCode = AdjustData(value, OutputMessageLength.EdiLenProhibitionCode); } }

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
            sb.Append(OperatorSizeTypeHeight);
            sb.Append(Size);
            sb.Append(Type);
            sb.Append(Height);
            sb.Append(ContainerIsoCode);
            sb.Append(YardForOperatorCode);
            sb.Append(VesselOperator);
            sb.Append(VesselCode);
            sb.Append(VesselName);
            sb.Append(Voyageno);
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
            sb.Append(PODService);
            sb.Append(POLService);
            sb.Append(SOCFlag);
            sb.Append(PQFlag);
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
            sb.Append(OutOfGaugeF);
            sb.Append(OutOfGaugeB);
            sb.Append(OutOfGaugeR);
            sb.Append(OutOfGaugeL);
            sb.Append(OutOfGaugeH);
            sb.Append(OutOfGaugeUnit);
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
            sb.Append(PlaceofDeparture);
            sb.Append(AssignedPlaceofDelivery);
            sb.Append(PickupInstruction);
            sb.Append(ProhibitionCode);

            //sb.Append(Environment.NewLine);
            return sb.ToString();
        }


    }
}
