using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace MsExInvLinkage
{
    internal class OutputWorkResultFile
    {
        /// <summary>
        /// ロガー
        /// </summary>
        protected ILog _log = Log.Instance(Log.LogType.File);

        /// <summary>
        /// メイン処理用オブジェクト
        /// </summary>
        private MainControl _mc = MainControl.Instance;

        private AppConfig _config = AppConfig.Instance;


        internal void OutputGateWorkResultFile(List<SendWorkResult> workResults, string shippingCd, List<MstNacc> mstNaccs, List<MsmCommonChange> isoSzTpList, List<MsmCommonChange> chgPortList, List<MsmPort> portList)
        {
            //出力フォーマット
            if (workResults.Count == 0) return;

            var processDateTime = DateTime.Now;
            var processTime = processDateTime.ToString("yyyyMMddHHmmss");
            //var processTimeShort = processDateTime.ToString("yyMMddHHmmss");

            var outPutWorks = new List<OutputAc>();
            foreach (var work in workResults)
            {
                var outPutWork = new OutputAc();
                outPutWork.AcSt.DataType = shippingCd + "AC6";
                //ネーミングルール：AAABBBCDEFFFFFFF_YYYYMMDDHHMMSS.txt
                //例：ROKYML11SCODECO_20230824152045.txt
                var sb = new StringBuilder();
                sb.Append("ROK");
                if (shippingCd == "OOCL" || shippingCd == "OOL")
                {
                    sb.Append("OCL");
                }
                else
                {
                    sb.Append(shippingCd.SubStr(0, 3));
                }
                sb.Append("11SCODECO_").Append(processTime);
                outPutWork.AcSt.FileName = sb.ToString();
                var hd = outPutWork.AcHd;
                var fl = outPutWork.AcFl;
                hd.DataType = outPutWork.AcSt.DataType;

                if (OperationCode.IsInWork(work.WorkResult.OperationCd))
                {
                    hd.GateInOutFlag = "I";
                }
                else
                {
                    hd.GateInOutFlag = "O";
                }

                //インベントリステータス「IEGI」だけは特殊
                //輸入の空返却としての実績だが、輸入「I」ではなく空「E」とする
                if (work.WorkResult.InventoryStatusTo == "IEGI")
                {
                    hd.BaseStatus = "E";
                }
                else if (work.ContainerInfo.ImpOrExp == 1)
                {
                    hd.BaseStatus = "I";
                }
                else if (work.ContainerInfo.ImpOrExp == 2)
                {
                    hd.BaseStatus = "X";
                }
                else
                {
                    hd.BaseStatus = "E";
                }

                hd.VesselCode = work.ContainerInfo.VesselCd;
                hd.VesselName = work.Vessel.VesselNmEng;
                hd.VoyageNo = work.ContainerInfo.VoyageNo;
                hd.Callsign = work.Vessel.CallSign;
                hd.ContainerOperator = work.Shipping.NaccsCd;
                hd.ContainerNo = work.ContainerInfo.ContainerNo;
                hd.DataCreatedDateTime = processTime;

                fl.ContainerNo = work.ContainerInfo.ContainerNo;
                fl.ActivityDateTime = work.WorkResult.WorkEndDt?.ToString("yyyyMMddHHmmss");
                fl.BerthCode = "RC2";
                fl.GateInOutFlag = hd.GateInOutFlag;
                fl.BaseStatus = hd.BaseStatus;
                fl.StatusCode = work.WorkResult.InventoryStatusTo;
                fl.ContainerOperator = hd.ContainerOperator;
                fl.Size = work.ContainerInfo.ContainerSize;
                fl.Type = work.ContainerInfo.ContainerType;
                fl.Height = work.ContainerInfo.ContainerHeight;
                fl.ContainerIsoCode = isoSzTpList.GetIsoCd(work.ContainerInfo.ContainerSize, work.ContainerInfo.ContainerType, work.ContainerInfo.ContainerHeight);
                fl.YardForOperatorCode = "UKBP02";
                fl.VesselCode = hd.VesselCode;
                fl.VesselName = hd.VesselName;
                fl.Voyageno = work.ContainerInfo.VoyageNo;
                fl.CallingSeq = "0";
                fl.Callsign = hd.Callsign;
                fl.SecondCallingSeq = "0";
                fl.PolCode = chgPortList.GetChangePortCd(work.ContainerInfo.Pol);
                fl.Pol = portList.GetPortNm(work.ContainerInfo.Pol);
                fl.PodCode = chgPortList.GetChangePortCd(work.ContainerInfo.Pod);
                fl.Pod = portList.GetPortNm(work.ContainerInfo.Pod);
                if (work.ContainerInfo.ImpOrExp == 1)
                {
                    fl.BlNo = work.Bl.BlNo;
                    //船社設定により、頭に付与されているSCACコードを外す
                    if (work.Shipping.IsRequiredOutputEdiWithoutScacCode ?? false)
                    {
                        if (work.Bl.BlNo.StartsWith(work.Shipping.NaccsCd))
                            fl.BlNo = work.Bl.BlNo.Remove(0, work.Shipping.NaccsCd.Length);
                    }
                    fl.PorCode = chgPortList.GetChangePortCd(work.Bl.Por);
                    fl.Por = portList.GetPortNm(work.Bl.Por);
                    fl.DelCode = chgPortList.GetChangePortCd(work.ContainerInfo.Delivery);
                    fl.Del = portList.GetPortNm(work.ContainerInfo.Delivery);
                }
                else if (work.ContainerInfo.ImpOrExp == 2)
                {
                    if (!work.Booking.IsDummy ?? false)
                        fl.BookingNo = work.Booking.BookingNo;
                    fl.PorCode = chgPortList.GetChangePortCd(work.Booking.Por);
                    fl.Por = portList.GetPortNm(work.Booking.Por);
                    fl.DelCode = chgPortList.GetChangePortCd(work.Booking.FinalDestinationCd);
                    fl.Del = portList.GetPortNm(work.Booking.FinalDestinationCd);
                }
                fl.Cy = work.WorkResult.LocationTo;
                fl.Cy = work.WorkResult.NextTerminalCd;
                //todo:RETURN STATUS
                fl.ReturnPlaceCode = work.ContainerInfo.ReturnPlaceCd;
                fl.ShippingLine = work.Portschedule.RoutesCd;
                fl.DamageCode = work.WorkResult.DamageSoundDiv;
                if (!string.IsNullOrEmpty(work.ContainerInfo.RankCd) && work.ContainerInfo.RankCd.Length > 1)
                    fl.DamageRank = work.ContainerInfo.RankCd.Substring(1, 1);
                else
                    fl.DamageRank = "";
                fl.FullEmpty = work.WorkResult.FreightformCd;
                fl.SOCFlag = work.ContainerInfo.IsSoc ?? false ? "1" : "0";
                fl.MarukanFlag = work.Conatiner.MarukanFlg.ToString();
                fl.SealNo = work.ContainerInfo.Seal1;
                fl.GrossWeight = work.WorkResult.GrossWeight?.ToString();
                fl.GrossWeightUnit = "KGM";
                fl.TareWeight = work.Conatiner.TareWeight.ToString();
                fl.TareWeightUnit = "KG";

                fl.Imdg1 = work.ContainerInfo.DangerImdg1;
                fl.Imdg2 = work.ContainerInfo.DangerImdg2;
                fl.Imdg3 = work.ContainerInfo.DangerImdg3;
                fl.Imdg4 = work.ContainerInfo.DangerImdg4;
                fl.Imdg5 = work.ContainerInfo.DangerImdg5;
                fl.Imdg6 = "";// work.ContainerInfo.DangerImdg6;
                fl.Undg1 = work.ContainerInfo.DangerUn1;
                fl.Undg2 = work.ContainerInfo.DangerUn2;
                fl.Undg3 = work.ContainerInfo.DangerUn3;
                fl.Undg4 = work.ContainerInfo.DangerUn4;
                fl.Undg5 = work.ContainerInfo.DangerUn5;
                fl.Undg6 = "";// work.ContainerInfo.DangerUn6;
                fl.Ventilation = work.ContainerInfo.AmountOfVentilation;
                fl.OutOfGaugeF = work.ContainerInfo.OverLengthFront.ToString();
                fl.OutOfGaugeB = work.ContainerInfo.OverLengthAfter.ToString();
                fl.OutOfGaugeR = work.ContainerInfo.OverWideRight.ToString();
                fl.OutOfGaugeL = work.ContainerInfo.OverWideLeft.ToString();
                fl.OutOfGaugeH = work.ContainerInfo.OverTop.ToString();
                fl.OutOfGaugeUnit = "CM";

                fl.SetTemp = work.WorkResult.SetReeferTemp;
                fl.OroshiListNo = work.Permission.DsListNo;
                fl.OroshiPermissionDate = work.Permission.DsListDate?.ToString("yyyyMMdd");
                fl.LineCode = work.Portschedule.RoutesCd;
                fl.PlaceofDeparture = work.WorkResult.PreviousTerminalCd;
                outPutWorks.Add(outPutWork);
            }

            var fileName = outPutWorks.First().AcSt.FileName.Trim();
            var tmpName = fileName + ".tmp";
            fileName += ".txt";
            var filePath = _config.OutPutFolder;
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            var tmpPath = Path.Combine(filePath, tmpName);
            filePath = Path.Combine(filePath, fileName);

            var lines = new List<string>();
            //ファイル出力
            foreach (var outPutWork in outPutWorks)
            {
                lines.AddRange(outPutWork.ToLines());
            }

            var sjisEnc = Encoding.GetEncoding("Shift_JIS");
            using (StreamWriter writer = new StreamWriter(tmpPath, false, sjisEnc))
            {
                foreach (var line in lines)
                {
                    writer.WriteLine(line);
                }
            }
            File.Move(tmpPath, filePath);

            if (mstNaccs.Count == 0)
            {
                var n = new MstNacc();
                n.NaccsType = 5;
                n.NaccsFolder = "";
                n.NaccsSendFile = filePath;
                n.ProcessTime = processDateTime;
                mstNaccs.Add(n);
            }
        }

        internal void OutpuVesselWorkResultFile(List<SendWorkResult> workResults, string shippingCd, List<MstNacc> mstNaccs, List<MsmCommonChange> isoSzTpList, List<MsmCommonChange> chgPortList, List<MsmPort> portList, List<MsmOperatorYard> shippingTerminalCdList)
        {
            if (workResults.Count == 0) return;

            var processDateTime = DateTime.Now;
            var processTime = processDateTime.ToString("yyyyMMddHHmmss");
            var processTimeShort = processDateTime.ToString("yyMMddHHmmss");

            var bkPortScheduleId = -1;
            var bkIsInWork = false;
            var outPutWorks = new List<OutputDl>();
            var outPutWork = new OutputDl();

            foreach (var work in workResults)
            {
                if (bkPortScheduleId != work.ContainerInfo.PortScheduleId ||
                    bkIsInWork != OperationCode.IsInWork(work.WorkResult.OperationCd))
                {
                    bkPortScheduleId = work.ContainerInfo.PortScheduleId ?? 0;
                    bkIsInWork = OperationCode.IsInWork(work.WorkResult.OperationCd);

                    outPutWork = new OutputDl();
                    outPutWorks.Add(outPutWork);
                    outPutWork.DlSt.DataType = shippingCd + "DL6";
                    //ネーミングルール：AAABBBCDEFFFFFFF_YYYYMMDDHHMMSS.txt
                    //例：ROKYML11SCOARRI_20230824152045.txt
                    var sb = new StringBuilder();
                    sb.Append("ROK");
                    if (shippingCd == "OOCL" || shippingCd == "OOL")
                    {
                        sb.Append("OCL");
                    }
                    else
                    {
                        sb.Append(shippingCd.SubStr(0, 3));
                    }
                    sb.Append("11SCOARRI_").Append(processTime);
                    outPutWork.DlSt.FileName = sb.ToString();

                    var hd = outPutWork.DlHd;
                    hd.DataType = outPutWork.DlSt.DataType;
                    hd.DataFlag = bkIsInWork ? "A" : "D";
                    hd.VslCode = work.ContainerInfo.VesselCd;
                    hd.VesselName = work.Vessel.VesselNmEng;
                    hd.CallSign = work.Vessel.CallSign;
                    hd.CarrierCode = work.Portschedule.ShippingCd;
                    hd.NextPortCode = work.Portschedule.NextPortCd;
                    if (work.ContainerInfo.ImpOrExp == 1)
                    {
                        hd.VoyCtrl = work.Portschedule.OperatorImpVoyageNo;
                    }
                    else if (work.ContainerInfo.ImpOrExp == 2)
                    {
                        hd.VoyCtrl = work.Portschedule.OperatorExpVoyageNo;
                    }
                    hd.ImpVoyage = work.Portschedule.ImpVoyageNo;
                    hd.ExpVoyage = work.Portschedule.ExpVoyageNo;
                    hd.OpeCode = work.Shipping.NaccsCd;
                    hd.OpeName = work.Shipping.ShippingNmEng;
                    hd.SndSys = "";
                    hd.RcvSys = "";

                    if (work.ContainerInfo.ImpOrExp == 1)
                    {
                        hd.SndSys = "VP";
                    }
                    else if (work.ContainerInfo.ImpOrExp == 2)
                    {
                        hd.RcvSys = "VP";
                    }

                    hd.ArrivalDate = "";
                    hd.EstimateArrivalDate = "";
                    hd.DepatureDate = work.Portschedule.Etd?.ToString("yyyyMMddHHmm");
                    hd.GenTime = processDateTime.ToString("yyyyMMddHHmm");
                }
                var fl = new OutputDlFl();
                outPutWork.DlFls.Add(fl);


                fl.DlFl1.CntnrNo = work.ContainerInfo.ContainerNo;
                fl.DlFl1.CntnrSiz = work.ContainerInfo.ContainerSize;
                fl.DlFl1.CntnrHgh = work.ContainerInfo.ContainerHeight;
                fl.DlFl1.CntnrTyp = work.ContainerInfo.ContainerType;
                fl.DlFl1.CntnrTare = "";
                fl.DlFl1.Material = "";
                fl.DlFl1.IsoCode = isoSzTpList.GetIsoCd(work.ContainerInfo.ContainerSize, work.ContainerInfo.ContainerType, work.ContainerInfo.ContainerHeight);
                fl.DlFl1.OpeCode = outPutWork.DlHd.OpeCode;
                fl.DlFl1.OpeName = outPutWork.DlHd.OpeName;
                fl.DlFl1.FlatFoldFlg = "";
                fl.DlFl1.BoeTyp = "";
                fl.DlFl1.CntrAttrFlg = "";
                fl.DlFl1.RehandFlg = "";
                if (work.ContainerInfo.ImpOrExp == 1)
                {
                    fl.DlFl1.Xie = "I";
                }
                else if (work.ContainerInfo.ImpOrExp == 2)
                {
                    fl.DlFl1.Xie = "X";
                }
                else
                {
                    fl.DlFl1.Xie = "";
                }
                fl.DlFl1.BundlFlg = "";
                fl.DlFl1.BundlMain = "";
                fl.DlFl1.Terminal = "";
                fl.DlFl1.OpeYardCd = shippingTerminalCdList.GetChangeOpeYardCd(work.ContainerInfo.ShippingCd, work.ContainerInfo.ReturnPlaceCd);
                fl.DlFl1.ExtYrdCd = "";
                fl.DlFl1.VslClEx = "";
                fl.DlFl1.VslClEx_viod = "";
                fl.DlFl1.Void_Flg = "";
                fl.DlFl1.LPortCd = chgPortList.GetChangePortCd(work.ContainerInfo.Pol);
                fl.DlFl1.DPortCd1 = chgPortList.GetChangePortCd(work.ContainerInfo.Pod);
                fl.DlFl1.DPortCd2 = "";
                fl.DlFl1.DPortCd3 = "";
                fl.DlFl1.FPortCd = work.ContainerInfo.FinalDestinationCd;
                fl.DlFl1.PodName = portList.GetPortNm(work.ContainerInfo.Pod);
                fl.DlFl1.PolName = portList.GetPortNm(work.ContainerInfo.Pol);
                fl.DlFl1.FDest = "";
                if (work.ContainerInfo.ImpOrExp == 1)
                {
                    fl.DlFl1.BlNo = work.Bl.BlNo;
                    //船社設定により、頭に付与されているSCACコードを外す
                    if (work.Shipping.IsRequiredOutputEdiWithoutScacCode ?? false)
                    {
                        if (work.Bl.BlNo.StartsWith(work.Shipping.NaccsCd))
                            fl.DlFl1.BlNo = work.Bl.BlNo.Remove(0, work.Shipping.NaccsCd.Length);
                    }
                    fl.DlFl1.Por = chgPortList.GetChangePortCd(work.Bl.Por);
                    fl.DlFl1.Del = chgPortList.GetChangePortCd(work.ContainerInfo.Delivery);
                    fl.DlFl1.DelName = portList.GetPortNm(work.ContainerInfo.Delivery);
                    fl.DlFl1.CntnrStat = "3"; //Baplie EQDセグメントでは輸入は「3」
                }
                else if (work.ContainerInfo.ImpOrExp == 2)
                {
                    if (!work.Booking.IsDummy ?? false)
                        fl.DlFl1.BookingNo = work.Booking.BookingNo;
                    fl.DlFl1.Por = chgPortList.GetChangePortCd(work.Booking.Por);
                    fl.DlFl1.FDest = chgPortList.GetChangePortCd(work.Booking.FinalDestinationCd);
                    fl.DlFl1.DelName = portList.GetPortNm(work.Booking.FinalDestinationCd);
                    fl.DlFl1.CntnrStat = "2"; //Baplie EQDセグメントでは輸出は「2」
                }
                fl.DlFl1.Bst = "";
                fl.DlFl1.Byd = "";
                fl.DlFl1.DSvcTyp = "";
                fl.DlFl1.Lsvctyp = "";
                fl.DlFl1.SVslCode = "";
                fl.DlFl1.SExpVoy = "";
                fl.DlFl1.SVslDPort1 = "";
                fl.DlFl1.SVslDPort2 = "";
                fl.DlFl1.SVslBst = "";
                fl.DlFl1.TrnspFlg = "";
                fl.DlFl1.TranshipmentPort = "";
                fl.DlFl1.TranshipmentPortName = "";
                fl.DlFl1.LateRcvFlg = "";
                fl.DlFl1.HotFlg = "";
                fl.DlFl1.CoastFlg = "";
                fl.DlFl1.FullEmpty = work.WorkResult.FreightformCd;
                fl.DlFl1.CntnrGW = work.WorkResult.GrossWeight?.ToString();
                fl.DlFl1.CntnrWCls = "";
                fl.DlFl1.CntnrMaxWt = "";
                fl.DlFl1.HndrInst1 = "";
                fl.DlFl1.HndrInst2 = "";
                fl.DlFl1.HndrInst3 = "";
                fl.DlFl1.LodRmk1 = "";
                fl.DlFl1.LodRmk2 = "";
                fl.DlFl1.SndDmgFlg = work.WorkResult.DamageSoundDiv;
                fl.DlFl1.Rho = "";
                fl.DlFl1.SetTemp = work.WorkResult.SetReeferTemp;
                fl.DlFl1.TempLimU = "";
                fl.DlFl1.TempLimL = "";
                fl.DlFl1.VentMode = "";
                fl.DlFl1.OvLengF = work.ContainerInfo.OverLengthFront?.ToString();
                fl.DlFl1.OvLengA = work.ContainerInfo.OverLengthAfter?.ToString();
                fl.DlFl1.OvWidthR = work.ContainerInfo.OverWideRight?.ToString();
                fl.DlFl1.OvWidthL = work.ContainerInfo.OverWideLeft?.ToString();
                fl.DlFl1.OvHeight = work.ContainerInfo.OverTop?.ToString();
                fl.DlFl1.ShoboFlg = "";
                fl.DlFl1.SdwStwFlg = "";
                fl.DlFl1.SrtIdntfy = "";
                fl.DlFl1.RFWaterCool = "";
                fl.DlFl1.RFVolt = "";
                fl.DlFl1.RFDatLogr = "";
                fl.DlFl1.InspTyp1 = "";
                fl.DlFl1.InspTyp2 = "";
                fl.DlFl1.InspTyp3 = "";
                fl.DlFl1.InspDate = "";
                fl.DlFl1.Remark = "";
                fl.DlFl1.Commodity = "";
                fl.DlFl1.CstmFlg = "";
                fl.DlFl1.SealNo = work.ContainerInfo.Seal1;
                fl.DlFl1.DcompFlg = "";
                fl.DlFl1.LcompFlg = "";
                fl.DlFl1.NationalityCode = "";
                fl.DlFl1.TradeCode = "";
                fl.DlFl1.Trade = "";
                fl.DlFl1.EtdArrivalDate = work.Portschedule.Etd?.ToString("yyyyMMdd");
                fl.DlFl1.SailingDate = work.Portschedule.Etd?.ToString("yyyyMMdd");
                fl.DlFl1.DepartPortCode = "";
                fl.DlFl1.DepartPort = "";
                fl.DlFl1.NextCallingPortCode = "";
                fl.DlFl1.NextCallingPort = "";
                fl.DlFl1.OptDischPort = "";
                fl.DlFl1.EventDateTime = work.WorkResult.WorkEndDt?.ToString("yyyyMMddHHmm");
                fl.DlFl1.FacilityCode = "";
                fl.DlFl1.VoyageDirection = "";
                fl.DlFl1.RelatedPlacelocationTwoId = "";
                fl.DlFl1.NoOfPackage = "";
                fl.DlFl1.NatureofCargoCode = "";
                fl.DlFl1.EquipmentStatus = "";
                fl.DlFl1.ReferenceNo = "";
                fl.DlFl1.PlacePort = "";
                fl.DlFl1.CarrierName = "";
                fl.DlFl1.ActivityDate = work.WorkResult.WorkEndDt?.ToString("yyyyMMdd");
                fl.DlFl1.ActivityTime = work.WorkResult.WorkEndDt?.ToString("HHmm");

                if (!string.IsNullOrWhiteSpace(work.ContainerInfo.DangerImdg1))
                {
                    var fl2 = new OutputDlFl2();
                    fl.DlFl2s.Add(fl2);
                    fl2.CntnrNo = fl.DlFl1.CntnrNo;
                    fl2.Imo = work.ContainerInfo.DangerImdg1;
                    fl2.UnNo = work.ContainerInfo.DangerUn1;
                }
                if (!string.IsNullOrWhiteSpace(work.ContainerInfo.DangerImdg2))
                {
                    var fl2 = new OutputDlFl2();
                    fl.DlFl2s.Add(fl2);
                    fl2.CntnrNo = fl.DlFl1.CntnrNo;
                    fl2.Imo = work.ContainerInfo.DangerImdg2;
                    fl2.UnNo = work.ContainerInfo.DangerUn2;
                }
                if (!string.IsNullOrWhiteSpace(work.ContainerInfo.DangerImdg3))
                {
                    var fl2 = new OutputDlFl2();
                    fl.DlFl2s.Add(fl2);
                    fl2.CntnrNo = fl.DlFl1.CntnrNo;
                    fl2.Imo = work.ContainerInfo.DangerImdg3;
                    fl2.UnNo = work.ContainerInfo.DangerUn3;
                }
                if (!string.IsNullOrWhiteSpace(work.ContainerInfo.DangerImdg4))
                {
                    var fl2 = new OutputDlFl2();
                    fl.DlFl2s.Add(fl2);
                    fl2.CntnrNo = fl.DlFl1.CntnrNo;
                    fl2.Imo = work.ContainerInfo.DangerImdg4;
                    fl2.UnNo = work.ContainerInfo.DangerUn4;
                }
                if (!string.IsNullOrWhiteSpace(work.ContainerInfo.DangerImdg5))
                {
                    var fl2 = new OutputDlFl2();
                    fl.DlFl2s.Add(fl2);
                    fl2.CntnrNo = fl.DlFl1.CntnrNo;
                    fl2.Imo = work.ContainerInfo.DangerImdg5;
                    fl2.UnNo = work.ContainerInfo.DangerUn5;
                }
            }

            var fileName = outPutWorks.First().DlSt.FileName.Trim();
            var tmpName = fileName + ".tmp";
            fileName += ".txt";
            var filePath = _config.OutPutFolder;
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            var tmpPath = Path.Combine(filePath, tmpName);
            filePath = Path.Combine(filePath, fileName);

            var lines = new List<string>();
            //ファイル出力
            foreach (var work in outPutWorks)
            {
                lines.AddRange(work.ToLines());
            }

            var sjisEnc = Encoding.GetEncoding("Shift_JIS");
            using (StreamWriter writer = new StreamWriter(tmpPath, false, sjisEnc))
            {
                foreach (var line in lines)
                {
                    writer.WriteLine(line);
                }
            }
            File.Move(tmpPath, filePath);

            if (mstNaccs.Count == 0)
            {
                var n = new MstNacc();
                n.NaccsType = 6;
                n.NaccsFolder = "";
                n.NaccsSendFile = filePath;
                n.ProcessTime = processDateTime;
                mstNaccs.Add(n);
            }
        }
    }
}
