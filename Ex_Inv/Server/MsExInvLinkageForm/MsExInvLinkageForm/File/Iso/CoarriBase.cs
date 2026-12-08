using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal class CoarriBase
    {
        #region -- Private Fields --
        private CoarriBaseHeader _ch = new CoarriBaseHeader();
        private List<CoarriMain> _cml = new List<CoarriMain>();
        private CoarriBaseTrailer _ct = new CoarriBaseTrailer();
        #endregion

        #region -- Properties --
        internal CoarriBaseHeader CHeader { get { return _ch; } }
        internal List<CoarriMain> CMainList { get { return _cml; } }
        internal CoarriBaseTrailer CTrailer { get { return _ct; } }
        internal bool InsertNewLine
        {
            set
            {
                CHeader.InsertNewLine = value;
                CMainList.ForEach(c => c.InsertNewLine = value);
                CTrailer.InsertNewLine = value;
            }
        } //各セグメント毎に改行で区切るか
        #endregion

        #region -- Methods --
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(_ch.ToString());
            _cml.ForEach(c => sb.Append(c.ToString()));
            sb.Append(_ct.ToString());
            return sb.ToString();
        }
        internal int GetSegCnt()
        {
            var ret = 0;
            ret += _ch.GetSegCnt();
            _cml.ForEach(c => ret += c.GetSegCnt());
            ret += _ct.GetSegCnt();
            return ret;
        }
        #endregion
    }

    internal class CoarriBaseHeader
    {
        #region -- Private Fields --
        private EdiSegmentUNA _sUna = new EdiSegmentUNA();
        private EdiSegmentUNB _sUnb = new EdiSegmentUNB();
        #endregion

        #region -- Properties --
        internal EdiSegmentUNA UNA { get { return _sUna; } }
        internal EdiSegmentUNB UNB { get { return _sUnb; } }

        internal bool InsertNewLine
        {
            set
            {
                UNA.InsertNewLine = value;
                UNB.InsertNewLine = value;
            }
        } //各セグメント毎に改行で区切るか
        #endregion

        #region -- Methods --
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(_sUna.ToString());
            sb.Append(_sUnb.ToString());
            return sb.ToString();
        }
        internal int GetSegCnt()
        {
            var ret = 0;
            ret += _sUna.GetSegCnt();
            ret += _sUnb.GetSegCnt();
            return ret;
        }
        #endregion
    }

    internal class CoarriMain
    {
        #region -- Private Fields --
        private CoarriHeader _ch = new CoarriHeader();
        private CoarriGroup1 _cg1 = new CoarriGroup1();
        private List<CoarriGroup2> _cg2l = new List<CoarriGroup2>();
        private List<CoarriGroup3> _cg3l = new List<CoarriGroup3>();
        private CoarriSummary _cs = new CoarriSummary();
        #endregion

        #region -- Properties --
        internal CoarriHeader CHeader { get { return _ch; } }
        internal CoarriGroup1 CGroup1 { get { return _cg1; } }
        internal List<CoarriGroup2> CGroup2List { get { return _cg2l; } }
        internal List<CoarriGroup3> CGroup3List { get { return _cg3l; } }
        internal CoarriSummary CSummary { get { return _cs; } }
        internal bool InsertNewLine
        {
            set
            {
                CHeader.InsertNewLine = value;
                CGroup1.InsertNewLine = value;
                CGroup2List.ForEach(c => c.InsertNewLine = value);
                CGroup3List.ForEach(c => c.InsertNewLine = value);
                CSummary.InsertNewLine = value;
            }
        } //各セグメント毎に改行で区切るか
        #endregion

        #region -- Methods --
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(_ch.ToString());
            sb.Append(_cg1.ToString());
            _cg2l.ForEach(c => sb.Append(c.ToString()));
            _cg3l.ForEach(c => sb.Append(c.ToString()));
            sb.Append(_cs.ToString());
            return sb.ToString();
        }
        internal int GetSegCnt()
        {
            var ret = 0;
            ret += _ch.GetSegCnt();
            ret += _cg1.GetSegCnt();
            _cg2l.ForEach(c => ret += c.GetSegCnt());
            _cg3l.ForEach(c => ret += c.GetSegCnt());
            ret += _cs.GetSegCnt();
            return ret;
        }
        #endregion
    }

    internal class CoarriBaseTrailer
    {
        #region -- Private Fields --
        private EdiSegmentUNZ _sUnz = new EdiSegmentUNZ();
        #endregion

        #region -- Properties --
        internal EdiSegmentUNZ UNZ { get { return _sUnz; } }
        internal bool InsertNewLine
        {
            set
            {
                UNZ.InsertNewLine = value;
            }
        } //各セグメント毎に改行で区切るか
        #endregion

        #region -- Methods --
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(_sUnz.ToString());
            return sb.ToString();
        }
        internal int GetSegCnt()
        {
            var ret = 0;
            ret += _sUnz.GetSegCnt();
            return ret;
        }
        #endregion
    }

    internal class CoarriHeader
    {
        #region -- Private Fields --
        private EdiSegmentUNG _sUng = new EdiSegmentUNG();
        private EdiSegmentUNH _sUnh = new EdiSegmentUNH();
        private EdiSegmentBGM _sBgm = new EdiSegmentBGM();
        private List<EdiSegmentFTX> _sFtxl = new List<EdiSegmentFTX>();
        private List<EdiSegmentRFF> _sRffl = new List<EdiSegmentRFF>();
        #endregion

        #region -- Properties --
        internal EdiSegmentUNG UNG { get { return _sUng; } }
        internal EdiSegmentUNH UNH { get { return _sUnh; } }
        internal EdiSegmentBGM BGM { get { return _sBgm; } }
        internal List<EdiSegmentFTX> FTXList { get { return _sFtxl; } }
        internal List<EdiSegmentRFF> RFFList { get { return _sRffl; } }
        internal bool InsertNewLine
        {
            set
            {
                UNG.InsertNewLine = value;
                UNH.InsertNewLine = value;
                BGM.InsertNewLine = value;
                FTXList.ForEach(c => c.InsertNewLine = value);
                RFFList.ForEach(c => c.InsertNewLine = value);
            }
        } //各セグメント毎に改行で区切るか
        #endregion

        #region -- Methods --
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(_sUnh.ToString());
            sb.Append(_sBgm.ToString());
            _sFtxl.ForEach(c => sb.Append(c.ToString()));
            _sRffl.ForEach(c => sb.Append(c.ToString()));
            return sb.ToString();
        }
        internal int GetSegCnt()
        {
            var ret = 0;
            ret += _sUnh.GetSegCnt();
            ret += _sBgm.GetSegCnt();
            _sFtxl.ForEach(c => ret += c.GetSegCnt());
            _sRffl.ForEach(c => ret += c.GetSegCnt());
            return ret;
        }
        #endregion
    }

    internal class CoarriGroup1
    {
        #region -- Private Fields --
        private EdiSegmentTDT _sTdt = new EdiSegmentTDT();
        private List<EdiSegmentRFF> _sRffl = new List<EdiSegmentRFF>();
        private List<EdiSegmentLOC> _sLocl = new List<EdiSegmentLOC>();
        private List<EdiSegmentDTM> _sDtml = new List<EdiSegmentDTM>();
        #endregion

        #region -- Properties --
        internal EdiSegmentTDT TDT { get { return _sTdt; } }
        internal List<EdiSegmentRFF> RFFList { get { return _sRffl; } }
        internal List<EdiSegmentLOC> LOCList { get { return _sLocl; } }
        internal List<EdiSegmentDTM> DTMList { get { return _sDtml; } }
        internal bool InsertNewLine
        {
            set
            {
                TDT.InsertNewLine = value;
                RFFList.ForEach(c => c.InsertNewLine = value);
                LOCList.ForEach(c => c.InsertNewLine = value);
                DTMList.ForEach(c => c.InsertNewLine = value);
            }
        } //各セグメント毎に改行で区切るか
        #endregion

        #region -- Methods --
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(_sTdt.ToString());
            _sRffl.ForEach(c => sb.Append(c.ToString()));
            _sLocl.ForEach(c => sb.Append(c.ToString()));
            _sDtml.ForEach(c => sb.Append(c.ToString()));
            return sb.ToString();
        }
        internal int GetSegCnt()
        {
            var ret = 0;
            ret += _sTdt.GetSegCnt();
            _sRffl.ForEach(c => ret += c.GetSegCnt());
            _sLocl.ForEach(c => ret += c.GetSegCnt());
            _sDtml.ForEach(c => ret += c.GetSegCnt());
            return ret;
        }
        #endregion
    }

    internal class CoarriGroup2
    {
        #region -- Private Fields --
        private EdiSegmentNAD _sNad = new EdiSegmentNAD();
        //private List<EdiSegmentCTA> _sCtal = new List<EdiSegmentCTA>();
        #endregion

        #region -- Properties --
        internal EdiSegmentNAD NAD { get { return _sNad; } }
        //internal List<EdiSegmentCTA> CTAList { get { return _sCtal; } }
        internal bool InsertNewLine
        {
            set
            {
                NAD.InsertNewLine = value;
            }
        } //各セグメント毎に改行で区切るか
        #endregion

        #region -- Methods --
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(_sNad.ToString());
            //_sCtal.ForEach(c => sb.Append(c.ToString()));
            return sb.ToString();
        }
        internal int GetSegCnt()
        {
            var ret = 0;
            ret += _sNad.GetSegCnt();
            //_sCtal.ForEach(c => ret += c.GetSegCnt());
            return ret;
        }
        #endregion
    }
    internal class CoarriGroup3
    {
        #region -- Private Fields --
        private EdiSegmentEQD _sEqd = new EdiSegmentEQD();
        private List<EdiSegmentRFF> _sRffl = new List<EdiSegmentRFF>();
        private List<EdiSegmentTMD> _sTmdl = new List<EdiSegmentTMD>();
        private List<EdiSegmentDTM> _sDtml = new List<EdiSegmentDTM>();
        private List<EdiSegmentLOC> _sLocl = new List<EdiSegmentLOC>();
        private List<EdiSegmentMEA> _sMeal = new List<EdiSegmentMEA>();
        private List<EdiSegmentDIM> _sDiml = new List<EdiSegmentDIM>();
        private List<EdiSegmentTMP> _sTmpl = new List<EdiSegmentTMP>();
        private List<EdiSegmentRNG> _sRngl = new List<EdiSegmentRNG>();
        private List<EdiSegmentSEL> _sSell = new List<EdiSegmentSEL>();
        private List<EdiSegmentFTX> _sFtxl = new List<EdiSegmentFTX>();
        private List<EdiSegmentDGS> _sDgsl = new List<EdiSegmentDGS>();
        private List<EdiSegmentEQA> _sEqal = new List<EdiSegmentEQA>();
        private List<EdiSegmentPIA> _sPial = new List<EdiSegmentPIA>();
        private List<CoarriGroup4> _cg4l = new List<CoarriGroup4>();
        private CoarriGroup5 _cg5 = new CoarriGroup5();
        private EdiSegmentNAD _sNad = new EdiSegmentNAD();
        #endregion

        #region -- Properties --
        internal EdiSegmentEQD EQD { get { return _sEqd; } }
        internal List<EdiSegmentRFF> RFFList { get { return _sRffl; } }
        internal List<EdiSegmentTMD> TMDList { get { return _sTmdl; } }
        internal List<EdiSegmentDTM> DTMList { get { return _sDtml; } }
        internal List<EdiSegmentLOC> LOCList { get { return _sLocl; } }
        internal List<EdiSegmentMEA> MEAList { get { return _sMeal; } }
        internal List<EdiSegmentDIM> DIMList { get { return _sDiml; } }
        internal List<EdiSegmentTMP> TMPList { get { return _sTmpl; } }
        internal List<EdiSegmentRNG> RNGList { get { return _sRngl; } }
        internal List<EdiSegmentSEL> SELList { get { return _sSell; } }
        internal List<EdiSegmentFTX> FTXList { get { return _sFtxl; } }
        internal List<EdiSegmentDGS> DGSList { get { return _sDgsl; } }
        internal List<EdiSegmentEQA> EQAList { get { return _sEqal; } }
        internal List<EdiSegmentPIA> PIAList { get { return _sPial; } }
        internal List<CoarriGroup4> CGroup4List { get { return _cg4l; } }
        internal CoarriGroup5 CGroup5 { get { return _cg5; } }
        internal EdiSegmentNAD NAD { get { return _sNad; } }
        internal bool InsertNewLine
        {
            set
            {
                EQD.InsertNewLine = value;
                RFFList.ForEach(c => c.InsertNewLine = value);
                TMDList.ForEach(c => c.InsertNewLine = value);
                DTMList.ForEach(c => c.InsertNewLine = value);
                LOCList.ForEach(c => c.InsertNewLine = value);
                MEAList.ForEach(c => c.InsertNewLine = value);
                DIMList.ForEach(c => c.InsertNewLine = value);
                TMPList.ForEach(c => c.InsertNewLine = value);
                RNGList.ForEach(c => c.InsertNewLine = value);
                SELList.ForEach(c => c.InsertNewLine = value);
                FTXList.ForEach(c => c.InsertNewLine = value);
                DGSList.ForEach(c => c.InsertNewLine = value);
                EQAList.ForEach(c => c.InsertNewLine = value);
                PIAList.ForEach(c => c.InsertNewLine = value);
                CGroup4List.ForEach(c => c.InsertNewLine = value);
                CGroup5.InsertNewLine = value;
                NAD.InsertNewLine = value;
            }
        } //各セグメント毎に改行で区切るか
        #endregion

        #region -- Methods --
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(_sEqd.ToString());
            _sRffl.ForEach(c => sb.Append(c.ToString()));
            _sTmdl.ForEach(c => sb.Append(c.ToString()));
            _sDtml.ForEach(c => sb.Append(c.ToString()));
            _sLocl.ForEach(c => sb.Append(c.ToString()));
            _sMeal.ForEach(c => sb.Append(c.ToString()));
            _sDiml.ForEach(c => sb.Append(c.ToString()));
            _sTmpl.ForEach(c => sb.Append(c.ToString()));
            _sRngl.ForEach(c => sb.Append(c.ToString()));
            _sSell.ForEach(c => sb.Append(c.ToString()));
            _sFtxl.ForEach(c => sb.Append(c.ToString()));
            _sDgsl.ForEach(c => sb.Append(c.ToString()));
            _sEqal.ForEach(c => sb.Append(c.ToString()));
            _sPial.ForEach(c => sb.Append(c.ToString()));
            _cg4l.ForEach(c => sb.Append(c.ToString()));
            sb.Append(_cg5.ToString());
            sb.Append(_sNad.ToString());
            return sb.ToString();
        }
        internal int GetSegCnt()
        {
            var ret = 0;
            ret += _sEqd.GetSegCnt();
            _sRffl.ForEach(c => ret += c.GetSegCnt());
            _sTmdl.ForEach(c => ret += c.GetSegCnt());
            _sDtml.ForEach(c => ret += c.GetSegCnt());
            _sLocl.ForEach(c => ret += c.GetSegCnt());
            _sMeal.ForEach(c => ret += c.GetSegCnt());
            _sDiml.ForEach(c => ret += c.GetSegCnt());
            _sTmpl.ForEach(c => ret += c.GetSegCnt());
            _sRngl.ForEach(c => ret += c.GetSegCnt());
            _sSell.ForEach(c => ret += c.GetSegCnt());
            _sFtxl.ForEach(c => ret += c.GetSegCnt());
            _sDgsl.ForEach(c => ret += c.GetSegCnt());
            _sEqal.ForEach(c => ret += c.GetSegCnt());
            _sPial.ForEach(c => ret += c.GetSegCnt());
            _cg4l.ForEach(c => ret += c.GetSegCnt());
            ret += _cg5.GetSegCnt();
            ret += _sNad.GetSegCnt();
            return ret;
        }
        #endregion
    }
    internal class CoarriGroup4
    {
        #region -- Private Fields --
        private EdiSegmentDAM _sDam = new EdiSegmentDAM();
        //private EdiSegmentCOD _sCod = null;
        #endregion

        #region -- Properties --
        internal EdiSegmentDAM DAM { get { return _sDam; } }
        //internal EdiSegmentCOD COD { get { return _sCod; } }
        internal bool InsertNewLine
        {
            set
            {
                DAM.InsertNewLine = value;
            }
        } //各セグメント毎に改行で区切るか
        #endregion

        #region -- Methods --
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(_sDam.ToString());
            //sb.Append(_sCod.ToString());
            return sb.ToString();
        }
        internal int GetSegCnt()
        {
            var ret = 0;
            ret += _sDam.GetSegCnt();
            //ret += _sCod.GetSegCnt();
            return ret;
        }
        #endregion
    }
    internal class CoarriGroup5
    {
        #region -- Private Fields --
        private EdiSegmentTDT _sTdt = new EdiSegmentTDT();
        private EdiSegmentLOC _sLoc = new EdiSegmentLOC();
        private EdiSegmentDTM _sDtm = new EdiSegmentDTM();
        #endregion

        #region -- Properties --
        internal EdiSegmentTDT TDT { get { return _sTdt; } }
        internal EdiSegmentLOC LOC { get { return _sLoc; } }
        internal EdiSegmentDTM DTM { get { return _sDtm; } }
        internal bool InsertNewLine
        {
            set
            {
                TDT.InsertNewLine = value;
                LOC.InsertNewLine = value;
                DTM.InsertNewLine = value;
            }
        } //各セグメント毎に改行で区切るか
        #endregion

        #region -- Methods --
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(_sTdt.ToString());
            sb.Append(_sLoc.ToString());
            sb.Append(_sDtm.ToString());
            return sb.ToString();
        }
        internal int GetSegCnt()
        {
            var ret = 0;
            ret += _sTdt.GetSegCnt();
            ret += _sLoc.GetSegCnt();
            ret += _sDtm.GetSegCnt();
            return ret;
        }
        #endregion
    }
    internal class CoarriSummary
    {
        #region -- Private Fields --
        private EdiSegmentCNT _sCnt = new EdiSegmentCNT();
        private EdiSegmentUNT _sUnt = new EdiSegmentUNT();
        private EdiSegmentUNE _sUne = new EdiSegmentUNE();
        #endregion

        #region -- Properties --
        internal EdiSegmentCNT CNT { get { return _sCnt; } }
        internal EdiSegmentUNT UNT { get { return _sUnt; } }
        internal EdiSegmentUNE UNE { get { return _sUne; } }
        internal bool InsertNewLine
        {
            set
            {
                CNT.InsertNewLine = value;
                UNT.InsertNewLine = value;
                UNE.InsertNewLine = value;
            }
        } //各セグメント毎に改行で区切るか
        #endregion

        #region -- Methods --
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(_sCnt.ToString());
            sb.Append(_sUnt.ToString());
            sb.Append(_sUne.ToString());
            return sb.ToString();
        }
        internal int GetSegCnt()
        {
            var ret = 0;
            ret += _sCnt.GetSegCnt();
            ret += _sUnt.GetSegCnt();
            ret += _sUne.GetSegCnt();
            return ret;
        }
        #endregion
    }
}
