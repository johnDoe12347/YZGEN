using MS_WEB.Data;
using MS_WEB.Pages.MS042;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Shared.Extensions
{
    public static class MstPortscheduleListExtensions
    {
        public static List<int> CreatePortscheduleIdList(this List<MstPortschedule> mstPortscheduleList)
        {
            return mstPortscheduleList
                .Select(mstPortschedule => mstPortschedule.PortScheduleId)
                .Distinct()
                .ToList();
        }

        public static List<string> CreateVesselCdList(this List<MstPortschedule> mstPortscheduleList)
        {
            return mstPortscheduleList
                .Select(portschedule => portschedule.VesselCd)
                .Distinct()
                .ToList();
        }

        public static MstPortschedule? FindByYotWorkResultDataAndPortScheduleIdAndOperatorCd(this List<MstPortschedule> mstPortSchedule, List<YotWorkResult> yotWorkResultList, int portScheduleId)
        {
            MstPortschedule yotWorkResultData = null;
            foreach (var yotWorkResult in yotWorkResultList)
            {
                yotWorkResultData = mstPortSchedule
                    .Where(mstPortSchedule =>
                        mstPortSchedule.VesselCd == yotWorkResult.VesselCd
                        && mstPortSchedule.ImpVoyageNo == yotWorkResult.DsVoyageNo
                        && mstPortSchedule.OperatorCd == yotWorkResult.OperatorCd
                        && mstPortSchedule.PortScheduleId == portScheduleId)
                    .FirstOrDefault();

                if (yotWorkResultData != null)
                    break;
            }
            return yotWorkResultData;
        }

        public static string CreateBackColorAndTextColorForHtmlStyle(this List<MstPortschedule> mstPortschedule, int portScheduleId)
        {
            var portSchedule = mstPortschedule
                .SingleOrDefault(x => x.PortScheduleId == portScheduleId);

            var textColor = string.IsNullOrWhiteSpace(portSchedule?.TextColorExp) ? DefaultColor.TextColor : portSchedule.TextColorExp;
            var backColor = string.IsNullOrWhiteSpace(portSchedule?.BackColorExp) ? DefaultColor.BackColor : portSchedule.BackColorExp;
            return $"color: {textColor}; background-color: {backColor};";
        }

        public static MstPortschedule? FindByPortScheduleId(this List<MstPortschedule> portscheduleList, int portScheduleId)
        {
            return portscheduleList
                .SingleOrDefault(x => x.PortScheduleId == portScheduleId);
        }

        public static MstPortschedule? FindByPortscheduleId(this List<MstPortschedule> portscheduleList, int portScheduleId)
        {
            return portscheduleList
                .SingleOrDefault(x => x.PortScheduleId == portScheduleId);
        }

        public static MstPortschedule? FindByPortscheduleIdAndOperatorCd(this List<MstPortschedule> portscheduleList, int portScheduleId, string operatorCd)
        {
            var portSchedules = portscheduleList
                            .Where(x => x.PortScheduleId == portScheduleId);

            if (Data.User.CannotQueryAcrossOperators(operatorCd))
            {
                portSchedules = portSchedules
                    .Where(x => x.OperatorCd == operatorCd);
            }

            return portSchedules.SingleOrDefault();
        }

        public static List<VoyageDdl> FindVoyageDdl(this List<MstPortschedule> mstPortscheduleList)
        {
            var impVoyage = mstPortscheduleList
                .Select(portschedule =>
                    new VoyageDdl
                    {
                        VoyageNo = portschedule.ImpVoyageNo,
                        ShippingCd = portschedule.ShippingCd,
                        VesselCd = portschedule.VesselCd,
                        TextColor = portschedule.TextColorImp,
                        BackColor = portschedule.BackColorImp
                    })
                .OrderBy(portschedule => portschedule.VesselCd);

            var expVoyage = mstPortscheduleList
                .Select(portschedule =>
                    new VoyageDdl
                    {
                        VoyageNo = portschedule.ExpVoyageNo,
                        ShippingCd = portschedule.ShippingCd,
                        VesselCd = portschedule.VesselCd,
                        TextColor = portschedule.TextColorExp,
                        BackColor = portschedule.BackColorExp
                    })
                .OrderBy(portschedule => portschedule.VesselCd);

            return impVoyage
                .Union(expVoyage)
                .ToList();
        }

        public static string FindImpVoyageNo(this MstPortschedule mstPortschedule)
        {
            return mstPortschedule.ImpVoyageNo;
        }

        public static string FindExpVoyageNo(this MstPortschedule mstPortschedule)
        {
            return mstPortschedule.ExpVoyageNo;
        }

        public static string CreateBackColorAndTextColorForImportVoyHtmlStyle(this List<MstPortschedule> mstPortschedule, string importVoy)
        {
            var portSchedule = mstPortschedule
                .FirstOrDefault(x => x.ImpVoyageNo == importVoy);

            var textColor = string.IsNullOrWhiteSpace(portSchedule?.TextColorImp) ? DefaultColor.TextColor : portSchedule.TextColorImp;
            var backColor = string.IsNullOrWhiteSpace(portSchedule?.BackColorImp) ? DefaultColor.BackColor : portSchedule.BackColorImp;
            return $"color: {textColor}; background-color: {backColor};";
        }

        public static string CreateBackColorAndTextColorForExportVoyHtmlStyle(this List<MstPortschedule> mstPortschedule, string exportVoy)
        {
            var portSchedule = mstPortschedule
                .FirstOrDefault(x => x.ExpVoyageNo == exportVoy);

            var textColor = string.IsNullOrWhiteSpace(portSchedule?.TextColorExp) ? DefaultColor.TextColor : portSchedule.TextColorExp;
            var backColor = string.IsNullOrWhiteSpace(portSchedule?.BackColorExp) ? DefaultColor.BackColor : portSchedule.BackColorExp;
            return $"color: {textColor}; background-color: {backColor};";
        }

        public static MstPortschedule FindFuturePortScheduleByEta(this List<MstPortschedule> portscheduleList, DateTime currentDateTime)
        {
            return portscheduleList
                .OrderBy(p => p.Eta)
                .FirstOrDefault(x => x.Eta >= currentDateTime);
        }

        public static MstPortschedule FindPastPortScheduleByEta(this List<MstPortschedule> portscheduleList, DateTime currentDateTime)
        {
            return portscheduleList
                .OrderByDescending(p => p.Eta)
                .FirstOrDefault(x => x.Eta < currentDateTime);
        }

        public static List<MstPortschedule> FindOrderByImpVoyageNo(this List<MstPortschedule> portscheduleList)
        {
            return portscheduleList
                .Where(p => !string.IsNullOrWhiteSpace(p.ImpVoyageNo))
                .OrderBy(p => p.ImpVoyageNo)
                .ToList();
        }

        public static List<MstPortschedule> FindOrderByExpVoyageNo(this List<MstPortschedule> portscheduleList)
        {
            return portscheduleList
                .Where(p => !string.IsNullOrWhiteSpace(p.ExpVoyageNo))
                .OrderBy(p => p.ExpVoyageNo)
                .ToList();
        }

        public static List<MstPortschedule> FindByImpVoyageNoIsNotNull(this List<MstPortschedule> portscheduleList)
        {
            return portscheduleList
                .Where(p => !string.IsNullOrWhiteSpace(p.ImpVoyageNo))
                .ToList();
        }

        public static List<MstPortschedule> FindByExpVoyageNoIsNotNull(this List<MstPortschedule> portscheduleList)
        {
            return portscheduleList
                .Where(p => !string.IsNullOrWhiteSpace(p.ExpVoyageNo))
                .ToList();
        }

        public static List<MstPortschedule> OrderByVesselCd(this List<MstPortschedule> portscheduleList)
        {
            return portscheduleList
                .OrderBy(p => p.VesselCd)
                .ToList();
        }

        public static List<MstPortschedule> FindByEtaFrontRear3MonthsBetween(this List<MstPortschedule> portscheduleList)
        {
            var fromDate = DateTime.Now.AddMonths(-3);
            var toDate = DateTime.Now.AddMonths(3);

            return portscheduleList
                .Where(p =>
                    p.DeleteFlg == 0
                    && p.Eta?.Date >= fromDate.Date
                    && p.Eta?.Date <= toDate.Date)
                .ToList();
        }

        public static DateTime? FindEtaByVesselCdImpVoyageNoAndExpVoyageNo(this List<MstPortschedule> portscheduleList, string vesselCd, string importVoyage, string exportVoyage)
        {
            return portscheduleList
                .OrderByDescending(p => p.PortScheduleId)
                .FirstOrDefault(x =>
                    x.VesselCd == vesselCd
                    && x.ImpVoyageNo == importVoyage
                    && x.ExpVoyageNo == exportVoyage)
                ?.Eta;
        }

        public static List<MstPortschedule> FindBySecondVesselCd(this List<MstPortschedule> portscheduleList, string secondVesselCd)
        {
            return portscheduleList
                .Where(x =>
                    x.VesselCd == secondVesselCd)
                .OrderBy(x => x.ExpVoyageNo)
                .ToList();
        }

        public static MstPortschedule FindPastPortScheduleByLatestEta(this List<MstPortschedule> portscheduleList, List<MstContainer> mstContainerList)
        {
            var currentDateTime = DateTime.Now;
            var portScheduleIds = mstContainerList.Select(mstContainer => mstContainer.PortScheduleId).ToList();

            return portscheduleList
                .Where(portSchedule =>
                portScheduleIds.Contains(portSchedule.PortScheduleId))
                .OrderByDescending(p => p.Eta)
                .FirstOrDefault(x => x.Eta < currentDateTime);
        }

        public static List<MstPortschedule> FindByVesselCdAndImportVoyageAndOperatorCd(this List<MstPortschedule> mstPortscheduleList, string vesselCd, string importVoyage)
        {
            var mstPortSchedules = mstPortscheduleList
                .Where(portSchedule =>
                portSchedule.VesselCd == vesselCd
                && portSchedule.ImpVoyageNo == importVoyage);
            return mstPortSchedules.ToList();
        }
    }
}
