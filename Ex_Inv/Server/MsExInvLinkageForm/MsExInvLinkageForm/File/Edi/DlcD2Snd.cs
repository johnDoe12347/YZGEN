using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MsExInvLinkage.Edi;

namespace MsExInvLinkage
{
    internal class DlcD2Snd : EdiBase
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
        private string _hazardIdNoUpperPart;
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
        public DlcD2Snd()
        {
            SplitData("");
        }
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="data">電文</param>
        public DlcD2Snd(string data)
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
            index = CutData(dataArray, ref _imo, index, MessageLength.EdiLenImo);
            index = CutData(dataArray, ref _unNo, index, MessageLength.EdiLenUnNo);
            index = CutData(dataArray, ref _imoPg, index, MessageLength.EdiLenImoPg);
            index = CutData(dataArray, ref _othDgCd, index, MessageLength.EdiLenOthDgCd);
            index = CutData(dataArray, ref _label, index, MessageLength.EdiLenLabel);
            index = CutData(dataArray, ref _flashPoint, index, MessageLength.EdiLenFlashPoint5);
            index = CutData(dataArray, ref _emsNo, index, MessageLength.EdiLenEmsNo);
            index = CutData(dataArray, ref _mfag, index, MessageLength.EdiLenMfag);
            index = CutData(dataArray, ref _hazardIdNoUpperPart, index, MessageLength.EdiLenHazardIdNoUpperPart);
            index = CutData(dataArray, ref _substanceIdNoLowerPart, index, MessageLength.EdiLenSubstanceIdNoLowerPart);
            index = CutData(dataArray, ref _typeOfDamage, index, MessageLength.EdiLenTypeOfDamage);
            index = CutData(dataArray, ref _actionRequestNotification, index, MessageLength.EdiLenActionRequestNotification);
            index = CutData(dataArray, ref _packingGroupCode, index, MessageLength.EdiLenPackingGroupCode);
            index = CutData(dataArray, ref _dangerousGoodsLabelMarking, index, MessageLength.EdiLenDangerousGoodsLabelMarking);
            index = CutData(dataArray, ref _tremCardNo, index, MessageLength.EdiLenTremCardNo);
            index = CutData(dataArray, ref _typeOfDamageCode, index, MessageLength.EdiLenTypeOfDamageCode);
            index = CutData(dataArray, ref _damageAreaIdCode, index, MessageLength.EdiLenDamageAreaIdCode);
            index = CutData(dataArray, ref _damageAreaId, index, MessageLength.EdiLenDamageAreaId);
            //var sCrlf = "";
            //index = CutData(dataArray, ref sCrlf, index, MessageLength.CommonCrLf);
            MsgLength = index - startIndex;
        }

        public string RecType { get { return _recType; } set { _recType = AdjustData(value, MessageLength.EdiLenRecType); } }
        public string CntnrNo { get { return _cntnrNo; } set { _cntnrNo = AdjustData(value, MessageLength.EdiLenContainerNo); } }
        public string Imo { get { return _imo; } set { _imo = AdjustData(value, MessageLength.EdiLenImo); } }
        public string UnNo { get { return _unNo; } set { _unNo = AdjustData(value, MessageLength.EdiLenUnNo); } }
        public string ImoPg { get { return _imoPg; } set { _imoPg = AdjustData(value, MessageLength.EdiLenImoPg); } }
        public string OthDgCd { get { return _othDgCd; } set { _othDgCd = AdjustData(value, MessageLength.EdiLenOthDgCd); } }
        public string Label { get { return _label; } set { _label = AdjustData(value, MessageLength.EdiLenLabel); } }
        public string FlashPoint { get { return _flashPoint; } set { _flashPoint = AdjustData(value, MessageLength.EdiLenFlashPoint5); } }
        public string EmsNo { get { return _emsNo; } set { _emsNo = AdjustData(value, MessageLength.EdiLenEmsNo); } }
        public string Mfag { get { return _mfag; } set { _mfag = AdjustData(value, MessageLength.EdiLenMfag); } }
        public string HazardIdNoUpperPart { get { return _hazardIdNoUpperPart; } set { _hazardIdNoUpperPart = AdjustData(value, MessageLength.EdiLenHazardIdNoUpperPart); } }
        public string SubstanceIdNoLowerPart { get { return _substanceIdNoLowerPart; } set { _substanceIdNoLowerPart = AdjustData(value, MessageLength.EdiLenSubstanceIdNoLowerPart); } }
        public string TypeOfDamage { get { return _typeOfDamage; } set { _typeOfDamage = AdjustData(value, MessageLength.EdiLenTypeOfDamage); } }
        public string ActionRequestNotification { get { return _actionRequestNotification; } set { _actionRequestNotification = AdjustData(value, MessageLength.EdiLenActionRequestNotification); } }
        public string PackingGroupCode { get { return _packingGroupCode; } set { _packingGroupCode = AdjustData(value, MessageLength.EdiLenPackingGroupCode); } }
        public string DangerousGoodsLabelMarking { get { return _dangerousGoodsLabelMarking; } set { _dangerousGoodsLabelMarking = AdjustData(value, MessageLength.EdiLenDangerousGoodsLabelMarking); } }
        public string TremCardNo { get { return _tremCardNo; } set { _tremCardNo = AdjustData(value, MessageLength.EdiLenTremCardNo); } }
        public string TypeOfDamageCode { get { return _typeOfDamageCode; } set { _typeOfDamageCode = AdjustData(value, MessageLength.EdiLenTypeOfDamageCode); } }
        public string DamageAreaIdCode { get { return _damageAreaIdCode; } set { _damageAreaIdCode = AdjustData(value, MessageLength.EdiLenDamageAreaIdCode); } }
        public string DamageAreaId { get { return _damageAreaId; } set { _damageAreaId = AdjustData(value, MessageLength.EdiLenDamageAreaId); } }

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
            sb.Append(HazardIdNoUpperPart);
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
