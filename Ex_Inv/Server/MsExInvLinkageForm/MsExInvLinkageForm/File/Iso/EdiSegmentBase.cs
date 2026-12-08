using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    #region -- EdiSegment Class --
    internal class EdiSegmentBase
    {
        #region -- Properties --
        internal int Pos { get; set; } = 0; //何要素目だったか
        internal bool InsertNewLine { get; set; } = false; //各セグメント毎に改行で区切るか
        #endregion

        #region -- Methods --
        protected string CodecoJoin(string separator, params string[] values)
        {
            if (values == null || values.Length == 0) { return ""; }

            //有効な値が入っている最終位置を探す
            for (var i = values.Length - 1; i >= 0; i--)
            {
                if (!string.IsNullOrEmpty(values[i]))
                {
                    //区切り文字で連結して返す
                    return string.Join(separator, values.Take(i + 1).ToArray());
                }
            }

            return "";
        }
        internal int GetSegCnt()
        {
            if (string.IsNullOrEmpty(ToString())) { return 0; }
            return 1;
        }
        #endregion
    }
    internal class EdiSegmentUNA : EdiSegmentBase
    {
        #region -- Properties --
        internal string Val { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentUNA()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            Val = line.SubStr(5);
        }

        public override string ToString()
        {
            if (string.IsNullOrWhiteSpace(Val)) { return ""; }
            var sb = new StringBuilder();
            sb.Append($"UNA{Val}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentUNB : EdiSegmentBase
    {
        #region -- Properties --
        internal string SyntaxId { get; set; } = "";                    //構文識別子
        internal string SyntaxVer { get; set; } = "";                   //構文バージョン
        internal string SenderId { get; set; } = "";                    //送付者識別
        internal string SenderIdQualifier { get; set; } = "";
        internal string RecipientId { get; set; } = "";                 //受取人識別
        internal string ReceiverIdQualifier { get; set; } = "";
        internal string DateOfPreparation { get; set; } = "";           //準備の日付
        internal string TimeOfPreparation { get; set; } = "";           //準備の時間
        internal string InterchangeControlReference { get; set; } = ""; //置き換えコントロール参照
        internal string E0026 { get; set; } = ""; //協会の割り当てられたコード
        internal string CommunicationsAgreementId { get; set; } = "";   //コミュニケーション協定識別
        #endregion

        #region -- Constructor --
        public EdiSegmentUNB()
        {
            SyntaxId = "UNOA";
            SyntaxVer = "2";
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas= item.Split(':');
                if (i == 1)
                {
                    SyntaxId = datas.Length > 0 ? datas[0] : "";
                    SyntaxVer = datas.Length > 1 ? datas[1] : "";
                }
                else if (i == 2)
                {
                    SenderId = datas.Length > 0 ? datas[0] : "";
                    SenderIdQualifier = datas.Length > 1 ? datas[1] : "";
                }
                else if (i == 3)
                {
                    RecipientId = datas.Length > 0 ? datas[0] : "";
                    ReceiverIdQualifier = datas.Length > 1 ? datas[1] : "";
                }
                else if (i == 4)
                {
                    DateOfPreparation = datas.Length > 0 ? datas[0] : "";
                    TimeOfPreparation = datas.Length > 1 ? datas[1] : "";
                }
                else if (i == 5)
                {
                    InterchangeControlReference = item;
                }
                else if (i == 7)
                {
                    E0026 = item;
                }
                else if (i == 10)
                {
                    CommunicationsAgreementId = item;
                }
            }
        }

        public override string ToString()
        {
            var s001 = CodecoJoin(":", SyntaxId, SyntaxVer);
            var s002 = CodecoJoin(":", SenderId, SenderIdQualifier);
            var s003 = CodecoJoin(":", RecipientId, ReceiverIdQualifier);
            var s004 = CodecoJoin(":", DateOfPreparation, TimeOfPreparation);
            var e0020 = InterchangeControlReference;
            var s005 = ""; //RECIPIENTS REFERENCE PASSWORD
            var e0026 = E0026; //APPLICATION REFERENCE
            var e0029 = ""; //PROCESSING PRIORITY CODE
            var e0031 = ""; //ACKNOWLEDGEMENT REQUEST
            var e0032 = CommunicationsAgreementId;
            var e0035 = ""; //TEST INDICATOR

            var sb = new StringBuilder();
            sb.Append($"UNB+{CodecoJoin("+", s001, s002, s003, s004, e0020, s005, e0026, e0029, e0031, e0032, e0035)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentUNG : EdiSegmentBase
    {
        #region -- Properties --
        internal string FunctionalGroupIdentification { get; set; } = "";
        internal string SenderId { get; set; } = "";
        internal string SenderIdQualifier { get; set; } = "";
        internal string ReceiverId { get; set; } = "";
        internal string ReceiverIdQualifier { get; set; } = "";
        internal string DateTheEnvelopeWasCreated { get; set; } = "";
        internal string TimeTheEnvelopeWasCreated { get; set; } = "";
        internal string FunctionalGroupReference { get; set; } = "";
        internal string ControlAgency { get; set; } = "";
        internal string MessageVersionNbr { get; set; } = "";
        internal string MessageReleaseNbr { get; set; } = "";
        internal string AssociationAssignedCode { get; set; } = "";
        internal string ApplicationPassword { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentUNG()
        {
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    FunctionalGroupIdentification = item;
                }
                else if (i == 2)
                {
                    SenderId = datas.Length > 0 ? datas[0] : "";
                    SenderIdQualifier = datas.Length > 1 ? datas[1] : "";
                }
                else if (i == 3)
                {
                    ReceiverId = datas.Length > 0 ? datas[0] : "";
                    ReceiverIdQualifier = datas.Length > 1 ? datas[1] : "";
                }
                else if (i == 4)
                {
                    DateTheEnvelopeWasCreated = datas.Length > 0 ? datas[0] : "";
                    TimeTheEnvelopeWasCreated = datas.Length > 1 ? datas[1] : "";
                }
                else if (i == 5)
                {
                    FunctionalGroupReference = item;
                }
                else if (i == 6)
                {
                    ControlAgency = item;
                }
                else if (i == 7)
                {
                    MessageVersionNbr = datas.Length > 0 ? datas[0] : "";
                    MessageReleaseNbr = datas.Length > 1 ? datas[1] : "";
                    AssociationAssignedCode = datas.Length > 2 ? datas[2] : "";
                }
                else if (i == 8)
                {
                    ApplicationPassword = item;
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(FunctionalGroupIdentification)) { return ""; }

            var ung01 = FunctionalGroupIdentification;
            var ung02 = CodecoJoin(":", SenderId, SenderIdQualifier);
            var ung03 = CodecoJoin(":", ReceiverId, ReceiverIdQualifier);
            var ung04 = CodecoJoin(":", DateTheEnvelopeWasCreated, TimeTheEnvelopeWasCreated);
            var ung05 = FunctionalGroupReference;
            var ung06 = ControlAgency;
            var ung07 = CodecoJoin(":", MessageVersionNbr, MessageReleaseNbr, AssociationAssignedCode);
            var ung08 = ApplicationPassword;

            var sb = new StringBuilder();
            sb.Append($"UNG+{CodecoJoin("+", ung01, ung02, ung03, ung04, ung05, ung06, ung07, ung08)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentUNH : EdiSegmentBase
    {
        #region -- Properties --
        internal string E0062 { get; set; } = ""; //メッセージ参照番号
        internal string E0065 { get; set; } = ""; //メッセージタイプ識別子
        internal string E0052 { get; set; } = ""; //メッセージタイプバージョン
        internal string E0054 { get; set; } = ""; //メッセージタイプリリース番号
        internal string E0051 { get; set; } = ""; //制御政府機関
        internal string E0057 { get; set; } = ""; //協会の割り当てられたコード
        internal string E0068 { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentUNH()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    E0062 = item;
                }
                else if (i == 2)
                {
                    E0065 = datas.Length > 0 ? datas[0] : "";
                    E0052 = datas.Length > 1 ? datas[1] : "";
                    E0054 = datas.Length > 2 ? datas[2] : "";
                    E0051 = datas.Length > 3 ? datas[3] : "";
                    E0057 = datas.Length > 4 ? datas[4] : "";
                }
                else if (i == 3)
                {
                    E0068 = item;
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(E0062)) { return ""; }

            var e0062 = E0062;
            var s009 = CodecoJoin(":", E0065, E0052, E0054, E0051, E0057);
            var e0068 = E0068;

            var sb = new StringBuilder();
            sb.Append($"UNH+{CodecoJoin("+", e0062, s009, e0068)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentBGM : EdiSegmentBase
    {
        #region -- Properties --
        internal string E1001 { get; set; } = "";
        internal string E1131 { get; set; } = "";
        internal string E3055 { get; set; } = "";
        internal string E1000 { get; set; } = "";
        internal string E1004 { get; set; } = "";
        internal string E1225 { get; set; } = "";
        internal string E4343 { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentBGM()
        {
            E1225 = "9";
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    E1001 = datas.Length > 0 ? datas[0] : "";
                    E1131 = datas.Length > 1 ? datas[1] : "";
                    E3055 = datas.Length > 2 ? datas[2] : "";
                    E1000 = datas.Length > 3 ? datas[3] : "";
                }
                else if (i == 2)
                {
                    E1004 = item;
                }
                else if (i == 3)
                {
                    E1225 = item;
                }
                else if (i == 4)
                {
                    E4343 = item;
                }
            }
        }

        public override string ToString()
        {
            var c002 = CodecoJoin(":", E1001, E1131, E3055, E1000);
            var e1004 = E1004;
            var e1225 = E1225;
            var e4343 = E4343;

            var sb = new StringBuilder();
            sb.Append($"BGM+{CodecoJoin("+", c002, e1004, e1225, e4343)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentFTX : EdiSegmentBase
    {
        #region -- Properties --
        internal string E4451 { get; set; } = "";
        internal string E4453 { get; set; } = "";
        internal string FreeTextCoded { get; set; } = "";
        internal string FreeText1 { get; set; } = "";
        internal string FreeText2 { get; set; } = "";
        internal string FreeText3 { get; set; } = "";
        internal string FreeText4 { get; set; } = "";
        internal string FreeText5 { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentFTX()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    E4451 = item;
                }
                else if (i == 2)
                {
                    E4453 = item;
                }
                else if (i == 3)
                {
                    FreeTextCoded = item;
                }
                else if (i == 4)
                {
                    FreeText1 = datas.Length > 0 ? datas[0] : "";
                    FreeText2 = datas.Length > 1 ? datas[1] : "";
                    FreeText3 = datas.Length > 2 ? datas[2] : "";
                    FreeText4 = datas.Length > 3 ? datas[3] : "";
                    FreeText5 = datas.Length > 4 ? datas[4] : "";
                }
            }
        }
        public override string ToString()
        {
            if (string.IsNullOrEmpty(E4451)) { return ""; }

            var e4451 = E4451;
            var e4453 = E4453;
            var c107 = FreeTextCoded;
            var c108 = CodecoJoin(":", FreeText1, FreeText2, FreeText3, FreeText4, FreeText5);

            var sb = new StringBuilder();
            sb.Append($"FTX+{CodecoJoin("+", e4451, e4453, c107, c108)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }//複数4
    internal class EdiSegmentRFF : EdiSegmentBase
    {
        #region -- Properties --
        internal string E1153 { get; set; } = "";
        internal string E1154 { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentRFF()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    E1153 = datas.Length > 0 ? datas[0] : "";
                    E1154 = datas.Length > 1 ? datas[1] : "";
                }
            }
        }
        public override string ToString()
        {
            if (string.IsNullOrEmpty(E1153)) { return ""; }

            var c506 = CodecoJoin(":", E1153, E1154);

            var sb = new StringBuilder();
            sb.Append($"RFF+{CodecoJoin("+", c506)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }//複数3
    internal class EdiSegmentTDT : EdiSegmentBase
    {
        #region -- Properties --
        internal string E8051 { get; set; } = "";
        internal string E8028 { get; set; } = ""; //VoyageNo
        internal string E8067 { get; set; } = "";
        internal string E8179 { get; set; } = "";
        internal string E8178 { get; set; } = ""; //CallSign
        internal string E3127 { get; set; } = "";
        internal string E1131 { get; set; } = "";
        internal string E3055 { get; set; } = "";
        internal string E3128 { get; set; } = "";
        internal string E8213 { get; set; } = "";
        internal string C222E1131 { get; set; } = "";
        internal string C222E3055 { get; set; } = "";
        internal string E8212 { get; set; } = "";
        internal string E8453 { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentTDT()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    E8051 = item;
                }
                else if (i == 2)
                {
                    E8028 = item;
                }
                else if (i == 3)
                {
                    E8067 = item;
                }
                else if (i ==4)
                {
                    E8179 = datas.Length > 0 ? datas[0] : "";
                    E8178 = datas.Length > 1 ? datas[1] : "";
                }
                else if (i == 5)
                {
                    E3127 = datas.Length > 0 ? datas[0] : "";
                    E1131 = datas.Length > 1 ? datas[1] : "";
                    E3055 = datas.Length > 2 ? datas[2] : "";
                    E3128 = datas.Length > 3 ? datas[3] : "";
                }
                else if (i == 8)
                {
                    E8213 = datas.Length > 0 ? datas[0] : "";
                    C222E1131 = datas.Length > 1 ? datas[1] : "";
                    C222E3055 = datas.Length > 2 ? datas[2] : "";
                    E8212 = datas.Length > 3 ? datas[3] : "";
                    E8453 = datas.Length > 4 ? datas[4] : "";
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(E8051)) { return ""; }

            var e8051 = E8051;
            var e8028 = E8028;
            var c220 = E8067;
            var c228 = CodecoJoin(":", E8179, E8178);
            var c040 = CodecoJoin(":", E3127, E1131, E3055, E3128);
            var c222 = CodecoJoin(":", E8213, C222E1131, C222E3055, E8212, E8453);

            var sb = new StringBuilder();
            sb.Append($"TDT+{CodecoJoin("+", e8051, e8028, c220, c228, c040, "", "", c222)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }//複数2
    internal class EdiSegmentLOC : EdiSegmentBase
    {
        #region -- Properties --
        internal string E3227 { get; set; } = "";
        internal string E3225 { get; set; } = "";
        internal string E1131 { get; set; } = "";
        internal string E3055 { get; set; } = "";
        internal string E3224 { get; set; } = "";
        internal string C519E3223 { get; set; } = "";
        internal string C519E1131 { get; set; } = "";
        internal string C519E3055 { get; set; } = "";
        internal string C519E3222 { get; set; } = "";
        internal string C553E3233 { get; set; } = "";
        internal string C553E1131 { get; set; } = "";
        internal string C553E2055 { get; set; } = "";
        internal string C553E3232 { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentLOC()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    E3227 = item;
                }
                else if (i == 2)
                {
                    E3225 = datas.Length > 0 ? datas[0] : "";
                    E1131 = datas.Length > 1 ? datas[1] : "";
                    E3055 = datas.Length > 2 ? datas[2] : "";
                    E3224 = datas.Length > 3 ? datas[3] : "";
                }
                else if (i == 3)
                {
                    C519E3223 = datas.Length > 0 ? datas[0] : "";
                    C519E1131 = datas.Length > 1 ? datas[1] : "";
                    C519E3055 = datas.Length > 2 ? datas[2] : "";
                    C519E3222 = datas.Length > 3 ? datas[3] : "";
                }
                else if (i == 4)
                {
                    C553E3233 = datas.Length > 0 ? datas[0] : "";
                    C553E1131 = datas.Length > 1 ? datas[1] : "";
                    C553E2055 = datas.Length > 2 ? datas[2] : "";
                    C553E3232 = datas.Length > 3 ? datas[3] : "";
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(E3227)) { return ""; }

            var e3227 = E3227;
            var c517 = CodecoJoin(":", E3225, E1131, E3055, E3224);
            var c519 = CodecoJoin(":", C519E3223, C519E1131, C519E3055, C519E3222);
            var c553 = CodecoJoin(":", C553E3233, C553E1131, C553E2055, C553E3232);

            var sb = new StringBuilder();
            sb.Append($"LOC+{CodecoJoin("+", e3227, c517, c519, c553)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }//複数3
    internal class EdiSegmentDTM : EdiSegmentBase
    {
        #region -- Properties --
        internal string E2005 { get; set; } = "";
        internal string E2380 { get; set; } = "";
        internal string E2379 { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentDTM()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    E2005 = datas.Length > 0 ? datas[0] : "";
                    E2380 = datas.Length > 1 ? datas[1] : "";
                    E2379 = datas.Length > 2 ? datas[2] : "";
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(E2005)) { return ""; }

            var c507 = CodecoJoin(":", E2005, E2380, E2379);

            var sb = new StringBuilder();
            sb.Append($"DTM+{CodecoJoin("+", c507)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }//複数3
    internal class EdiSegmentNAD : EdiSegmentBase
    {
        #region -- Properties --
        internal string PartyQualifier { get; set; } = "";
        internal string PartyIdIdentification { get; set; } = "";
        internal string CodeListQualifier { get; set; } = "";
        internal string CodeListResponsibleAgencyCoded { get; set; } = "";
        internal string NameAndAddress { get; set; } = "";
        internal string NameAndAddressLine1 { get; set; } = "";
        internal string NameAndAddressLine2 { get; set; } = "";
        internal string NameAndAddressLine3 { get; set; } = "";
        internal string NameAndAddressLine4 { get; set; } = "";
        internal string NameAndAddressLine5 { get; set; } = "";
        internal string PartyName1 { get; set; } = "";
        internal string PartyName2 { get; set; } = "";
        internal string PartyName3 { get; set; } = "";
        internal string PartyName4 { get; set; } = "";
        internal string PartyName5 { get; set; } = "";
        internal string StreetAndNumberPoBox1 { get; set; } = "";
        internal string StreetAndNumberPoBox2 { get; set; } = "";
        internal string StreetAndNumberPoBox3 { get; set; } = "";
        internal string CityName { get; set; } = "";
        internal string CountrySubentityIdentification { get; set; } = "";
        internal string PostcodeIdentification { get; set; } = "";
        internal string CountryCoded { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentNAD()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    PartyQualifier = item;
                }
                else if (i == 2)
                {
                    PartyIdIdentification = datas.Length > 0 ? datas[0] : "";
                    CodeListQualifier = datas.Length > 1 ? datas[1] : "";
                    CodeListResponsibleAgencyCoded = datas.Length > 2 ? datas[2] : "";
                }
                else if (i == 3)
                {
                    NameAndAddressLine1 = datas.Length > 0 ? datas[0] : "";
                    NameAndAddressLine2 = datas.Length > 1 ? datas[1] : "";
                    NameAndAddressLine3 = datas.Length > 2 ? datas[2] : "";
                    NameAndAddressLine4 = datas.Length > 3 ? datas[3] : "";
                    NameAndAddressLine5 = datas.Length > 4 ? datas[4] : "";
                }
                else if (i == 4)
                {
                    PartyName1 = datas.Length > 0 ? datas[0] : "";
                    PartyName2 = datas.Length > 1 ? datas[1] : "";
                    PartyName3 = datas.Length > 2 ? datas[2] : "";
                    PartyName4 = datas.Length > 3 ? datas[3] : "";
                    PartyName5 = datas.Length > 4 ? datas[4] : "";
                }
                else if (i == 5)
                {
                    StreetAndNumberPoBox1 = datas.Length > 0 ? datas[0] : "";
                    StreetAndNumberPoBox2 = datas.Length > 1 ? datas[1] : "";
                    StreetAndNumberPoBox3 = datas.Length > 2 ? datas[2] : "";
                }
                else if (i == 6)
                {
                    CityName = item;
                }
                else if (i == 7)
                {
                    CountrySubentityIdentification = item;
                }
                else if (i == 8)
                {
                    PostcodeIdentification = item;
                }
                else if (i == 9)
                {
                    CountryCoded = item;
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(PartyQualifier)) { return ""; }

            var e3035 = PartyQualifier;
            var c082 = CodecoJoin(":", PartyIdIdentification, CodeListQualifier, CodeListResponsibleAgencyCoded);
            var c058 = CodecoJoin(":", NameAndAddressLine1, NameAndAddressLine2, NameAndAddressLine3, NameAndAddressLine4, NameAndAddressLine5);
            var c080 = CodecoJoin(":", PartyName1, PartyName2, PartyName3, PartyName4, PartyName5);
            var c059 = CodecoJoin(":", StreetAndNumberPoBox1, StreetAndNumberPoBox2, StreetAndNumberPoBox3);
            var e3164 = CityName;
            var e3229 = CountrySubentityIdentification;
            var e3251 = PostcodeIdentification;
            var e3207 = CountryCoded;

            var sb = new StringBuilder();
            sb.Append($"NAD+{CodecoJoin("+", e3035, c082, c058, c080, c059, e3164, e3229, e3251, e3207)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }//複数2
    internal class EdiSegmentCTA : EdiSegmentBase
    {
        #region -- Properties --
        internal string ContactFunctionCoded { get; set; } = "";
        internal string DepartmentOrEmployee { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentCTA()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    ContactFunctionCoded = item;
                }
                else if (i == 2)
                {
                    DepartmentOrEmployee = datas.Length > 1 ? datas[1] : "";
                }
            }
        }

        public override string ToString()
        {
            var e3139 = ContactFunctionCoded;
            var e3412 = CodecoJoin(":", "", DepartmentOrEmployee);

            var sb = new StringBuilder();
            sb.Append($"CTA+{CodecoJoin("+", e3139, e3412)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentGID : EdiSegmentBase
    {
        #region -- Properties --
        internal string GoodsItemNumber { get; set; } = "";
        internal string NumberOfPackages { get; set; } = "";
        internal string TypeOfPackagesIdentification { get; set; } = "";
        internal string TypeOfPackages { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentGID()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    GoodsItemNumber = item;
                }
                else if (i == 2)
                {
                    NumberOfPackages = datas.Length > 0 ? datas[0] : "";
                    TypeOfPackagesIdentification = datas.Length > 1 ? datas[1] : "";
                    TypeOfPackages = datas.Length > 4 ? datas[4] : "";
                }
            }
        }

        public override string ToString()
        {
            var e1496 = GoodsItemNumber;
            var c213 = CodecoJoin(":", NumberOfPackages, TypeOfPackagesIdentification, "", "", TypeOfPackages);

            var sb = new StringBuilder();
            sb.Append($"GID+{CodecoJoin("+", e1496, c213)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentHAN : EdiSegmentBase
    {
        #region -- Properties --
        internal string HandlingInstructionsCoded { get; set; } = "";
        internal string CodeListQualifier { get; set; } = "";
        internal string CodeListResponsibleAgencyCoded { get; set; } = "";
        internal string HandlingInstructions { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentHAN()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    HandlingInstructionsCoded = datas.Length > 0 ? datas[0] : "";
                    CodeListQualifier = datas.Length > 1 ? datas[1] : "";
                    CodeListResponsibleAgencyCoded = datas.Length > 2 ? datas[2] : "";
                    HandlingInstructions = datas.Length > 3 ? datas[3] : "";
                }
            }
        }

        public override string ToString()
        {
            var c524 = CodecoJoin(":", HandlingInstructionsCoded, CodeListQualifier, CodeListResponsibleAgencyCoded, HandlingInstructions);

            var sb = new StringBuilder();
            sb.Append($"HAN+{CodecoJoin("+", c524)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentPIA : EdiSegmentBase
    {
        #region -- Properties --
        internal string ProductIdFunctionQualifier { get; set; } = "";
        internal string ItemNumber { get; set; } = "";
        internal string ItemNumberTypeCoded { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentPIA()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    ProductIdFunctionQualifier = item;
                }
                else if (i == 2)
                {
                    ItemNumber = datas.Length > 0 ? datas[0] : "";
                    ItemNumberTypeCoded = datas.Length > 1 ? datas[1] : "";
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(ProductIdFunctionQualifier)) { return ""; }

            var e4347 = ProductIdFunctionQualifier;
            var c212 = CodecoJoin(":", ItemNumber, ItemNumberTypeCoded);

            var sb = new StringBuilder();
            sb.Append($"PIA+{CodecoJoin("+", e4347, c212)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentMEA : EdiSegmentBase
    {
        #region -- Properties --
        internal string E6311 { get; set; } = "";
        internal string E6313 { get; set; } = "";
        internal string E6411 { get; set; } = "";
        internal string E6314 { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentMEA()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    E6311 = item;
                }
                else if (i == 2)
                {
                    E6313 = item;
                }
                else if (i == 3)
                {
                    E6411 = datas.Length > 0 ? datas[0] : "";
                    E6314 = datas.Length > 1 ? datas[1] : "";
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(E6311)) { return ""; }

            var e6311 = E6311;
            var c502 = E6313;
            var c174 = CodecoJoin(":", E6411, E6314);

            var sb = new StringBuilder();
            sb.Append($"MEA+{CodecoJoin("+", e6311, c502, c174)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }//複数2
    internal class EdiSegmentTMP : EdiSegmentBase
    {
        #region -- Properties --
        internal string TemperatureQualifier { get; set; } = "";
        internal string TemperatureSetting { get; set; } = "";
        internal string MeasureUnitQualifier { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentTMP()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    TemperatureQualifier = item;
                }
                else if (i == 2)
                {
                    TemperatureSetting = datas.Length > 0 ? datas[0] : "";
                    MeasureUnitQualifier = datas.Length > 1 ? datas[1] : "";
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(TemperatureQualifier)) { return ""; }

            var e6245 = TemperatureQualifier;
            var c239 = CodecoJoin(":", TemperatureSetting, MeasureUnitQualifier);

            var sb = new StringBuilder();
            sb.Append($"TMP+{CodecoJoin("+", e6245, c239)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentRNG : EdiSegmentBase
    {
        #region -- Properties --
        internal string RangeTypeQualifier { get; set; } = "";
        internal string MeasureUnitQualifier { get; set; } = "";
        internal string RangeMinimum { get; set; } = "";
        internal string RangeMaximum { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentRNG()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    RangeTypeQualifier = item;
                }
                else if (i == 2)
                {
                    MeasureUnitQualifier = datas.Length > 0 ? datas[0] : "";
                    RangeMinimum = datas.Length > 1 ? datas[1] : "";
                    RangeMaximum = datas.Length > 2 ? datas[2] : "";
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(RangeTypeQualifier)) { return ""; }

            var e6167 = RangeTypeQualifier;
            var c280 = CodecoJoin(":", MeasureUnitQualifier, RangeMinimum, RangeMaximum);

            var sb = new StringBuilder();
            sb.Append($"RNG+{CodecoJoin("+", e6167, c280)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentSGP : EdiSegmentBase
    {
        #region -- Properties --
        internal string EquipmentIdentificationNumber { get; set; } = "";
        internal string NumberOfPackages { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentSGP()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    EquipmentIdentificationNumber = datas.Length > 0 ? datas[0] : "";
                    NumberOfPackages = datas.Length > 1 ? datas[1] : "";
                }
            }
        }

        public override string ToString()
        {
            var c237 = CodecoJoin(":", EquipmentIdentificationNumber, NumberOfPackages);

            var sb = new StringBuilder();
            sb.Append($"SGP+{CodecoJoin("+", c237)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentDGS : EdiSegmentBase
    {
        #region -- Properties --
        internal string E8273 { get; set; } = "";
        internal string E8351_ImdgCd { get; set; } = "";
        internal string E8078 { get; set; } = "";
        internal string E8092 { get; set; } = "";
        internal string E7124_UnNumber { get; set; } = "";
        internal string E7106 { get; set; } = "";
        internal string E6411 { get; set; } = "";
        internal string E8339 { get; set; } = "";
        internal string E8364 { get; set; } = "";
        internal string E8410 { get; set; } = "";
        internal string E8126 { get; set; } = "";
        internal string E8158 { get; set; } = "";
        internal string E8186 { get; set; } = "";
        internal string E8246_1 { get; set; } = "";
        internal string E8246_2 { get; set; } = "";
        internal string E8246_3 { get; set; } = "";
        internal string E8255 { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentDGS()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    E8273 = item;
                }
                else if (i == 2)
                {
                    E8351_ImdgCd = datas.Length > 0 ? datas[0] : "";
                    E8078 = datas.Length > 1 ? datas[1] : "";
                    E8092 = datas.Length > 2 ? datas[2] : "";
                }
                else if (i == 3)
                {
                    E7124_UnNumber = datas.Length > 0 ? datas[0] : "";
                }
                else if (i == 4)
                {
                    E7106 = datas.Length > 0 ? datas[0] : "";
                    E6411 = datas.Length > 1 ? datas[1] : "";
                }
                else if (i == 5)
                {
                    E8339 = item;
                }
                else if (i == 6)
                {
                    E8364 = item;
                }
                else if (i == 7)
                {
                    E8410 = item;
                }
                else if (i == 8)
                {
                    E8126 = item;
                }
                else if (i == 9)
                {
                    E8158 = datas.Length > 0 ? datas[0] : "";
                    E8186 = datas.Length > 1 ? datas[1] : "";
                }
                else if (i == 10)
                {
                    E8246_1 = datas.Length > 0 ? datas[0] : "";
                    E8246_2 = datas.Length > 1 ? datas[1] : "";
                    E8246_3 = datas.Length > 2 ? datas[2] : "";
                }
                else if (i == 11)
                {
                    E8255 = item;
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(E8351_ImdgCd)) { return ""; }

            var e8273 = E8273;
            var c205 = CodecoJoin(":", E8351_ImdgCd, E8078, E8092);
            var c234 = CodecoJoin(":", E7124_UnNumber);
            var c223 = CodecoJoin(":", E7106, E6411);
            var e8339 = E8339;
            var e8364 = E8364;
            var e8410 = E8410;
            var e8126 = E8126;
            var c235 = CodecoJoin(":", E8158, E8186);
            var c236 = CodecoJoin(":", E8246_1, E8246_2, E8246_3);
            var e8255 = E8255;

            var sb = new StringBuilder();
            sb.Append($"DGS+{CodecoJoin("+", e8273, c205, c234, c223, e8339, e8364, e8410, e8126, c235, c236, e8255)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentEQD : EdiSegmentBase
    {
        #region -- Properties --
        internal string E8053 { get; set; } = ""; //BB: Breakbulk、CH: Chassis、CN: Container、RG: Reefer Generator、SW: Swap Body、TE: Trailer
        internal EdiElementC237 C237 { get; set; } = new EdiElementC237();
        internal EdiElementC224 C224 { get; set; } = new EdiElementC224();
        internal string E8077 { get; set; } = ""; //1: Shipper Supplied、2: Carrier Supplied、3: Third Party Supplied
        internal string E8249 { get; set; } = ""; //1: Continental、2: Export、3: Import、6: Transhipment
        internal string E8169 { get; set; } = ""; //4: Empty、5: Full、6: No volume available (unknown)
        #endregion

        #region -- Constructor --
        public EdiSegmentEQD()
        {
            E8053 = "CN"; //BB: Break bulk、CN: Container、SW: Swap body(本アプリではCNしか扱わない)
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    E8053 = item;
                }
                else if (i == 2)
                {
                    C237.ReadLine(item);
                }
                else if (i == 3)
                {
                    C224.ReadLine(item);
                }
                else if (i == 4)
                {
                    E8077 = item;
                }
                else if (i == 5)
                {
                    E8249 = item;
                }
                else if (i == 6)
                {
                    E8169 = item;
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(E8053)) { return ""; }

            var e8053 = E8053;
            var c237 = C237.ToString();
            var c224 = C224.ToString();
            var e8077 = E8077;
            var e8249 = E8249;
            var e8169 = E8169;

            var sb = new StringBuilder();
            sb.Append($"EQD+{CodecoJoin("+", e8053, c237, c224, e8077, e8249, e8169)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentTMD : EdiSegmentBase
    {
        #region -- Properties --
        internal string E8335 { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentTMD()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    E8335 = item;
                }
            }
        }

        public override string ToString()
        {
            var c219 = E8335;

            var sb = new StringBuilder();
            sb.Append($"TMD+{CodecoJoin("+", c219)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentDIM : EdiSegmentBase
    {
        #region -- Properties --
        internal string DimensionQualifier { get; set; } = "";
        internal string MeasureUnitQualifier { get; set; } = "";
        internal string LengthDimension { get; set; } = "";
        internal string WidthDimension { get; set; } = "";
        internal string HeightDimension { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentDIM()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    DimensionQualifier = item;
                }
                else if (i == 2)
                {
                    MeasureUnitQualifier = datas.Length > 0 ? datas[0] : "";
                    LengthDimension = datas.Length > 1 ? datas[1] : "";
                    WidthDimension = datas.Length > 2 ? datas[2] : "";
                    HeightDimension = datas.Length > 3 ? datas[3] : "";
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(DimensionQualifier)) { return ""; }

            var e6145 = DimensionQualifier;
            var c2111 = CodecoJoin(":", MeasureUnitQualifier, LengthDimension, WidthDimension, HeightDimension);

            var sb = new StringBuilder();
            sb.Append($"DIM+{CodecoJoin("+", e6145, c2111)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentSEL : EdiSegmentBase
    {
        #region -- Properties --
        internal string SealNumber { get; set; } = "";
        internal string SealingPartyCoded { get; set; } = "";
        internal string SealingParty { get; set; } = "";
        internal string SealConditionCoded { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentSEL()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    SealNumber = item;
                }
                else if (i == 2)
                {
                    SealingPartyCoded = datas.Length > 0 ? datas[0] : "";
                    SealingParty = datas.Length > 1 ? datas[1] : "";
                }
                else if (i == 3)
                {
                    SealConditionCoded = item;
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(SealNumber)) { return ""; }

            var e9308 = SealNumber;
            var c215 = CodecoJoin(":", SealingPartyCoded, SealingParty);
            var e4517 = SealConditionCoded;

            var sb = new StringBuilder();
            sb.Append($"SEL+{CodecoJoin("+", e9308, c215, e4517)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentEQA : EdiSegmentBase
    {
        #region -- Properties --
        internal string EquipmentQualifier { get; set; } = "";
        internal string EquipmentIdentificationNumber { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentEQA()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    EquipmentQualifier = item;
                }
                else if (i == 2)
                {
                    EquipmentIdentificationNumber = item;
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(EquipmentQualifier)) { return ""; }

            var e8053 = EquipmentQualifier;
            var c237 = EquipmentIdentificationNumber;

            var sb = new StringBuilder();
            sb.Append($"EQA+{CodecoJoin("+", e8053, c237)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentDAM : EdiSegmentBase
    {
        #region -- Properties --
        internal string E7493 { get; set; } = "";
        internal string E7501 { get; set; } = "";
        internal string E1131 { get; set; } = "";
        internal string E3055 { get; set; } = "";
        internal string E7500 { get; set; } = "";
        internal string E7503 { get; set; } = "";
        internal string C822E1131 { get; set; } = "";
        internal string C822E3055 { get; set; } = "";
        internal string E7502 { get; set; } = "";
        internal string E7509 { get; set; } = "";
        internal string C825E1131 { get; set; } = "";
        internal string C825E3055 { get; set; } = "";
        internal string E7508 { get; set; } = "";
        internal string E1229 { get; set; } = "";
        internal string C826E1131 { get; set; } = "";
        internal string C826E3055 { get; set; } = "";
        internal string E1228 { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentDAM()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    E7493 = item;
                }
                else if (i == 2)
                {
                    E7501 = datas.Length > 0 ? datas[0] : "";
                    E1131 = datas.Length > 1 ? datas[1] : "";
                    E3055 = datas.Length > 2 ? datas[2] : "";
                    E7500 = datas.Length > 3 ? datas[3] : "";
                }
                else if (i == 3)
                {
                    E7503 = datas.Length > 0 ? datas[0] : "";
                    C822E1131 = datas.Length > 1 ? datas[1] : "";
                    C822E3055 = datas.Length > 2 ? datas[2] : "";
                    E7502 = datas.Length > 3 ? datas[3] : "";
                }
                else if (i == 4)
                {
                    E7509 = datas.Length > 0 ? datas[0] : "";
                    C825E1131 = datas.Length > 1 ? datas[1] : "";
                    C825E3055 = datas.Length > 2 ? datas[2] : "";
                    E7508 = datas.Length > 3 ? datas[3] : "";
                }
                else if (i == 5)
                {
                    C826E1131 = datas.Length > 0 ? datas[0] : "";
                    C826E1131 = datas.Length > 1 ? datas[1] : "";
                    C826E3055 = datas.Length > 2 ? datas[2] : "";
                    E1228 = datas.Length > 3 ? datas[3] : "";
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(E7493)) { return ""; }

            var e7493 = E7493;
            var c821 = CodecoJoin(":", E7501, E1131, E3055, E7500);
            var c822 = CodecoJoin(":", E7503, C822E1131, C822E3055, E7502);
            var c825 = CodecoJoin(":", E7509, C825E1131, C825E3055, E7508);
            var c826 = CodecoJoin(":", C826E1131, C826E1131, C826E3055, E1228);

            var sb = new StringBuilder();
            sb.Append($"DAM+{CodecoJoin("+", e7493, c821, c822, c825, c826)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentCOD : EdiSegmentBase
    {
        #region -- Properties --
        internal string E7505 { get; set; } = "";
        internal string E1131 { get; set; } = "";
        internal string E3055 { get; set; } = "";
        internal string E7504 { get; set; } = "";
        internal string E7507 { get; set; } = "";
        internal string C824E1131 { get; set; } = "";
        internal string C824E3055 { get; set; } = "";
        internal string E7506 { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentCOD()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    E7505 = datas.Length > 0 ? datas[0] : "";
                    E1131 = datas.Length > 1 ? datas[1] : "";
                    E3055 = datas.Length > 2 ? datas[2] : "";
                    E7504 = datas.Length > 3 ? datas[3] : "";
                }
                else if (i == 2)
                {
                    E7507 = datas.Length > 0 ? datas[0] : "";
                    C824E1131 = datas.Length > 1 ? datas[1] : "";
                    C824E3055 = datas.Length > 2 ? datas[2] : "";
                    E7506 = datas.Length > 3 ? datas[3] : "";
                }
            }
        }

        public override string ToString()
        {
            var c823 = CodecoJoin(":", E7505, E1131, E3055, E7504);
            var c824 = CodecoJoin(":", E7507, C824E1131, C824E3055, E7506);

            if (string.IsNullOrEmpty(c823) && string.IsNullOrEmpty(c824)) { return ""; }

            var sb = new StringBuilder();
            sb.Append($"COD+{CodecoJoin("+", c823, c824)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentCNT : EdiSegmentBase
    {
        #region -- Properties --
        internal string E6069 { get; set; } = "";
        internal string E6066 { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentCNT()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    E6069 = datas.Length > 0 ? datas[0] : "";
                    E6066 = datas.Length > 1 ? datas[1] : "";
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(E6069)) { return ""; }

            var c270 = CodecoJoin(":", E6069, E6066);

            var sb = new StringBuilder();
            sb.Append($"CNT+{CodecoJoin("+", c270)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentUNT : EdiSegmentBase
    {
        #region -- Properties --
        internal string E0074 { get; set; } = "";
        internal string E0062 { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentUNT()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    E0074 = item;
                }
                else if (i == 2)
                {
                    E0062 = item;
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(E0074)) { return ""; }

            var e0074 = E0074;
            var e0062 = E0062;

            var sb = new StringBuilder();
            sb.Append($"UNT+{CodecoJoin("+", e0074, e0062)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentUNE : EdiSegmentBase
    {
        #region -- Properties --
        internal string Val { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentUNE()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    Val = item;
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrWhiteSpace(Val)) { return ""; }
            var sb = new StringBuilder();

            sb.Append($"UNE+{Val}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    internal class EdiSegmentUNZ : EdiSegmentBase
    {
        #region -- Properties --
        internal string InterchangeControlCount { get; set; } = "";
        internal string InterchangeControlReference { get; set; } = "";
        #endregion

        #region -- Constructor --
        public EdiSegmentUNZ()
        {
            //Initialize();
        }
        #endregion

        #region -- Methods --
        public void ReadLine(string line)
        {
            var items = line.Split('+');
            for (var i = 0; i < items.Length; i++)
            {
                var item = items[i];
                var datas = item.Split(':');
                if (i == 1)
                {
                    InterchangeControlCount = item;
                }
                else if (i == 2)
                {
                    InterchangeControlReference = item;
                }
            }
        }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(InterchangeControlCount)) { return ""; }

            var e0036 = InterchangeControlCount;
            var e0020 = InterchangeControlReference;

            var sb = new StringBuilder();
            sb.Append($"UNZ+{CodecoJoin("+", e0036, e0020)}'");
            if (InsertNewLine) { sb.Append(Environment.NewLine); }
            return sb.ToString();
        }
        #endregion
    }
    #endregion

    #region -- EdiElement Class --
    #region -- Base --
    internal class EdiElementBase
    {
        #region -- Methods --
        protected virtual bool IsCheckMandatory()
        {
            return true;
        }
        protected string EdiJoin(string separator, params string[] values)
        {
            if (values == null || values.Length == 0) { return ""; }

            //有効な値が入っている最終位置を探す
            for (var i = values.Length - 1; i >= 0; i--)
            {
                if (!string.IsNullOrEmpty(values[i]))
                {
                    //区切り文字で連結して返す
                    return string.Join(separator, values.Take(i + 1).ToArray());
                }
            }

            return "";
        }
        #endregion
    }
    #endregion
    #region -- C224 --
    internal class EdiElementC224 : EdiElementBase
    {
        #region -- Properties --
        internal string E8155 { get; set; } = ""; //Size/Type Code
        internal string E1131 { get; set; } = "102"; //102: Size and type
        internal string E3055 { get; set; } = "5"; //5: ISO
        internal string E8154 { get; set; } = ""; //Equipment size/type (free text)
        #endregion

        #region -- Methods --
        protected override bool IsCheckMandatory()
        {
            if (string.IsNullOrEmpty(E8155)) { return false; }
            return true;
        }
        public void ReadLine(string item)
        {
            var datas = item.Split(':');
            E8155 = datas.Length > 0 ? datas[0] : "";
            E1131 = datas.Length > 1 ? datas[1] : "";
            E3055 = datas.Length > 2 ? datas[2] : "";
            E8154 = datas.Length > 3 ? datas[3] : "";
        }
        public override string ToString()
        {
            if (!IsCheckMandatory()) { return ""; }
            return EdiJoin(":", E8155, E1131, E3055, E8154);
        }
        #endregion
    }
    #endregion
    #region -- C237 --
    internal class EdiElementC237 : EdiElementBase
    {
        #region -- Properties --
        internal string E8260 { get; set; } = "";
        internal string E1131 { get; set; } = "";
        internal string E3055 { get; set; } = "";
        internal string E3207 { get; set; } = "";
        #endregion

        #region -- Methods --
        protected override bool IsCheckMandatory()
        {
            if (string.IsNullOrEmpty(E8260)) { return false; }
            return true;
        }
        public void ReadLine(string item)
        {
            var datas = item.Split(':');
            E8260 = datas.Length > 0 ? datas[0] : "";
            E1131 = datas.Length > 1 ? datas[1] : "";
            E3055 = datas.Length > 2 ? datas[2] : "";
            E3207 = datas.Length > 3 ? datas[3] : "";
        }
        public override string ToString()
        {
            if (!IsCheckMandatory()) { return ""; }
            return EdiJoin(":", E8260, E1131, E3055, E3207);
        }
        #endregion
    }
    #endregion
    #endregion
}
