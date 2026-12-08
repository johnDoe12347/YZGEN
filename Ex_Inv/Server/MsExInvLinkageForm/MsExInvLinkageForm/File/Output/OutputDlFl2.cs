using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Output;

namespace MsExInvLinkage
{
    internal class OutputDlFl2 : EdiBase
    {
        private string _recType;
        private string _cntnrNo;
        private string _imo;
        private string _unNo;
        private string _imoPg;
        private string _othDgCd;
        private string _label;
        private string _flashPoint;
        private string _emsNo;
        private string _mfag;
        private string _hazardIdNoupperPart;
        private string _substanceIdNoLowerPart;
        private string _typeOfDamage;
        private string _actionRequestNotification;
        private string _packingGroupCode;
        private string _dangerousGoodsLabelMarking;
        private string _tremCardNo;
        private string _typeOfDamageCode;
        private string _damageAreaIdCode;
        private string _damageAreaId;

        /// <summary>
        /// デフォルトコンストラクタ
        /// </summary>
        public OutputDlFl2()
        {
            SplitData("");
            RecType = "FL2";
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public OutputDlFl2(string data)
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
            index = CutData(dataArray, ref _imo, index, OutputMessageLength.EdiLenImo);
            index = CutData(dataArray, ref _unNo, index, OutputMessageLength.EdiLenUnNo);
            index = CutData(dataArray, ref _imoPg, index, OutputMessageLength.EdiLenImoPg);
            index = CutData(dataArray, ref _othDgCd, index, OutputMessageLength.EdiLenOthDgCd);
            index = CutData(dataArray, ref _label, index, OutputMessageLength.EdiLenLabel);
            index = CutData(dataArray, ref _flashPoint, index, OutputMessageLength.EdiLenFlashPointShort);
            index = CutData(dataArray, ref _emsNo, index, OutputMessageLength.EdiLenEmsNo);
            index = CutData(dataArray, ref _mfag, index, OutputMessageLength.EdiLenMfag);
            index = CutData(dataArray, ref _hazardIdNoupperPart, index, OutputMessageLength.EdiLenHazardIdNoupperPart);
            index = CutData(dataArray, ref _substanceIdNoLowerPart, index, OutputMessageLength.EdiLenSubstanceIdNoLowerPart);
            index = CutData(dataArray, ref _typeOfDamage, index, OutputMessageLength.EdiLenTypeOfDamage);
            index = CutData(dataArray, ref _actionRequestNotification, index, OutputMessageLength.EdiLenActionRequestNotification);
            index = CutData(dataArray, ref _packingGroupCode, index, OutputMessageLength.EdiLenPackingGroupCode);
            index = CutData(dataArray, ref _dangerousGoodsLabelMarking, index, OutputMessageLength.EdiLenDangerousGoodsLabelMarking);
            index = CutData(dataArray, ref _tremCardNo, index, OutputMessageLength.EdiLenTremCardNo);
            index = CutData(dataArray, ref _typeOfDamageCode, index, OutputMessageLength.EdiLenTypeOfDamageCode);
            index = CutData(dataArray, ref _damageAreaIdCode, index, OutputMessageLength.EdiLenDamageAreaIdCode);
            index = CutData(dataArray, ref _damageAreaId, index, OutputMessageLength.EdiLenDamageAreaId);

            //var sCrlf = "";
            //index = CutData(dataArray, ref sCrlf, index, MessageLength.CommonCrLf);
            MsgLength = index - startIndex;
        }
        public string RecType { get { return _recType; } set { _recType = AdjustData(value, OutputMessageLength.EdiLenRecType); } }
        public string CntnrNo { get { return _cntnrNo; } set { _cntnrNo = AdjustData(value, OutputMessageLength.EdiLenCntnrNo); } }
        public string Imo { get { return _imo; } set { _imo = AdjustData(value, OutputMessageLength.EdiLenImo); } }
        public string UnNo { get { return _unNo; } set { _unNo = AdjustData(value, OutputMessageLength.EdiLenUnNo); } }
        public string ImoPg { get { return _imoPg; } set { _imoPg = AdjustData(value, OutputMessageLength.EdiLenImoPg); } }
        public string OthDgCd { get { return _othDgCd; } set { _othDgCd = AdjustData(value, OutputMessageLength.EdiLenOthDgCd); } }
        public string Label { get { return _label; } set { _label = AdjustData(value, OutputMessageLength.EdiLenLabel); } }
        public string FlashPoint { get { return _flashPoint; } set { _flashPoint = AdjustData(value, OutputMessageLength.EdiLenFlashPointShort); } }
        public string EmsNo { get { return _emsNo; } set { _emsNo = AdjustData(value, OutputMessageLength.EdiLenEmsNo); } }
        public string Mfag { get { return _mfag; } set { _mfag = AdjustData(value, OutputMessageLength.EdiLenMfag); } }
        public string HazardIdNoupperPart { get { return _hazardIdNoupperPart; } set { _hazardIdNoupperPart = AdjustData(value, OutputMessageLength.EdiLenHazardIdNoupperPart); } }
        public string SubstanceIdNoLowerPart { get { return _substanceIdNoLowerPart; } set { _substanceIdNoLowerPart = AdjustData(value, OutputMessageLength.EdiLenSubstanceIdNoLowerPart); } }
        public string TypeOfDamage { get { return _typeOfDamage; } set { _typeOfDamage = AdjustData(value, OutputMessageLength.EdiLenTypeOfDamage); } }
        public string ActionRequestNotification { get { return _actionRequestNotification; } set { _actionRequestNotification = AdjustData(value, OutputMessageLength.EdiLenActionRequestNotification); } }
        public string PackingGroupCode { get { return _packingGroupCode; } set { _packingGroupCode = AdjustData(value, OutputMessageLength.EdiLenPackingGroupCode); } }
        public string DangerousGoodsLabelMarking { get { return _dangerousGoodsLabelMarking; } set { _dangerousGoodsLabelMarking = AdjustData(value, OutputMessageLength.EdiLenDangerousGoodsLabelMarking); } }
        public string TremCardNo { get { return _tremCardNo; } set { _tremCardNo = AdjustData(value, OutputMessageLength.EdiLenTremCardNo); } }
        public string TypeOfDamageCode { get { return _typeOfDamageCode; } set { _typeOfDamageCode = AdjustData(value, OutputMessageLength.EdiLenTypeOfDamageCode); } }
        public string DamageAreaIdCode { get { return _damageAreaIdCode; } set { _damageAreaIdCode = AdjustData(value, OutputMessageLength.EdiLenDamageAreaIdCode); } }
        public string DamageAreaId { get { return _damageAreaId; } set { _damageAreaId = AdjustData(value, OutputMessageLength.EdiLenDamageAreaId); } }

        /// <summary>
        /// 文字列を返す
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(RecType);
            sb.Append(CntnrNo);
            sb.Append(Imo);
            sb.Append(UnNo);
            sb.Append(ImoPg);
            sb.Append(OthDgCd);
            sb.Append(Label);
            sb.Append(FlashPoint);
            sb.Append(EmsNo);
            sb.Append(Mfag);
            sb.Append(HazardIdNoupperPart);
            sb.Append(SubstanceIdNoLowerPart);
            sb.Append(TypeOfDamage);
            sb.Append(ActionRequestNotification);
            sb.Append(PackingGroupCode);
            sb.Append(DangerousGoodsLabelMarking);
            sb.Append(TremCardNo);
            sb.Append(TypeOfDamageCode);
            sb.Append(DamageAreaIdCode);
            sb.Append(DamageAreaId);

            //sb.Append(Environment.NewLine);
            return sb.ToString();
        }
    }
}
