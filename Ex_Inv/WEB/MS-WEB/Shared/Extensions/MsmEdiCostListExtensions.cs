using MS_WEB.Data;
using MS_WEB.Pages.MS193;

namespace MS_WEB.Shared.Extensions
{
    public static class MsmEdiCostListExtensions
    {
        public static MsmEdicost? FindByTerminalChargeImportContainer(this List<MsmEdicost> msmEdicostList, MstContainer container, bool isHoliday)
        {
            var documentKind = 1;
            var importReportKind = "PI";

            return msmEdicostList
                .FirstOrDefault(ediCost => ediCost.DocumentKind == documentKind
                && ediCost.ReportKind == importReportKind
                && ediCost.MatchesContainerSize(container.ContainerSize)
                && (isHoliday == true
                    || ediCost.MatchesContainerFreightformCode(container.FreightformCd)));
        }

        public static MsmEdicost? FindByTerminalChargeExportContainer(this List<MsmEdicost> msmEdicostList, MstContainer container, bool isHoliday)
        {
            var documentKind = 1;
            var exportReportKind = "PX";

            return msmEdicostList
             .FirstOrDefault(ediCost => ediCost.DocumentKind == documentKind
             && ediCost.ReportKind == exportReportKind
             && ediCost.MatchesContainerSize(container.ContainerSize)
             && (isHoliday == true
                || ediCost.MatchesContainerFreightformCode(container.FreightformCd)));
        }

        public static MsmEdicost? FindByPtiPcModeContainer(this List<MsmEdicost> msmEdicostList, MstContainer container)
        {
            var documentKind = 2;
            var ptiPcModeReportKind = "PO0900";

            return msmEdicostList
             .FirstOrDefault(ediCost => ediCost.DocumentKind == documentKind
             && ediCost.ReportKind == ptiPcModeReportKind
             && ((container.IsPti() && ediCost.CostCode == EdiCostCode._pti) || (container.IsPreCool() && ediCost.CostCode == EdiCostCode._preCool))
             && ediCost.MatchesContainerType(container.ContainerType)
             && ediCost.MatchesContainerFreightformCode(container.FreightformCd));
        }

        public static MsmEdicost? FindByStowageContainer(this List<MsmEdicost> msmEdicostList, MstContainer container)
        {
            var documentKind = 3;
            var ptiPcModeReportKind = "PO1600";

            if (container.ContainerType.Equals("RH") || container.ContainerType.Equals("RF"))
                return msmEdicostList
                    .FirstOrDefault(ediCost =>
                        ediCost.DocumentKind == documentKind
                        && ediCost.ReportKind == ptiPcModeReportKind
                        && ediCost.MatchesContainerType(container.ContainerType));
            else
                return msmEdicostList
                    .FirstOrDefault(ediCost =>
                        ediCost.DocumentKind == documentKind
                        && ediCost.ReportKind == ptiPcModeReportKind
                        && ediCost.CostCode == EdiCostCode._stowage
                        && ediCost.MatchesContainerSize(container.ContainerSize));
        }

        public static MsmEdicost? FindByRefMonitoringImportContainer(this List<MsmEdicost> msmEdicostList, MstContainer container)
        {
            var documentKind = 4;
            var importReportKind = "PI";

            return msmEdicostList
                .FirstOrDefault(ediCost => ediCost.DocumentKind == documentKind
                && ediCost.ReportKind == importReportKind
               && ediCost.CostCode == EdiCostCode._refMonitoring
                && ediCost.MatchesContainerType(container.ContainerType)
                && ediCost.MatchesContainerFreightformCode(container.FreightformCd));
        }

        public static MsmEdicost? FindByRefMonitoringExportContainer(this List<MsmEdicost> msmEdicostList, MstContainer container)
        {
            var documentKind = 4;
            var exportReportKind = "PX";

            return msmEdicostList
             .FirstOrDefault(ediCost => ediCost.DocumentKind == documentKind
             && ediCost.ReportKind == exportReportKind
             && ediCost.CostCode == EdiCostCode._refMonitoring
             && ediCost.MatchesContainerType(container.ContainerType)
             && ediCost.MatchesContainerFreightformCode(container.FreightformCd));
        }

        public static MsmEdicost? FindByTruckFullImportContainer(this List<MsmEdicost> msmEdicostList, MstContainer container, string? yardBlockId)
        {
            var documentKind = 5;
            var importReportKind = "PI";

            return msmEdicostList
             .FirstOrDefault(ediCost => ediCost.DocumentKind == documentKind
             && ediCost.ReportKind == importReportKind
             && ediCost.CostCode == EdiCostCode._truckFull
             && ediCost.MatchesContainerSize(container.ContainerSize)
             && ediCost.MatchesContainerInventoryStatus(container.InventoryStatus)
             && ediCost.MatchesContainerDelivery(container.Delivery)
             && ediCost.MatchesYard(yardBlockId));
        }

        public static MsmEdicost? FindByTruckEmptyImportContainer(this List<MsmEdicost> msmEdicostList, MstContainer container, string? yardBlockId)
        {
            var documentKind = 6;
            var importReportKind = "PI";

            return msmEdicostList
             .FirstOrDefault(ediCost => ediCost.DocumentKind == documentKind
             && ediCost.ReportKind == importReportKind
             && ediCost.CostCode == EdiCostCode._truckEmpty
             && ediCost.MatchesContainerSize(container.ContainerSize)
             && ediCost.MatchesContainerInventoryStatus(container.InventoryStatus)
             && ediCost.MatchesYard(yardBlockId));
        }

        public static MsmEdicost? FindByTruckEmptyExportContainer(this List<MsmEdicost> msmEdicostList, MstContainer container, string? yardBlockId)
        {
            var documentKind = 6;
            var importReportKind = "PX";

            return msmEdicostList
             .FirstOrDefault(ediCost => ediCost.DocumentKind == documentKind
             && ediCost.ReportKind == importReportKind
             && ediCost.CostCode == EdiCostCode._truckEmpty
             && ediCost.MatchesContainerSize(container.ContainerSize)
             && ediCost.MatchesContainerInventoryStatus(container.InventoryStatus)
             && ediCost.MatchesYard(yardBlockId));
        }

        public static bool MatchesContainerSize(this MsmEdicost ediCost, string? containerSize)
        {
            return (ediCost.ContainerSize == containerSize);
        }

        public static bool MatchesContainerType(this MsmEdicost ediCost, string? containerType)
        {
            return (ediCost.ContainerType == containerType);
        }

        public static bool MatchesContainerFreightformCode(this MsmEdicost ediCost, string? freightformCode)
        {
            return (ediCost.FreightformCd == freightformCode);
        }

        public static bool MatchesContainerInventoryStatus(this MsmEdicost ediCost, string? containerInventoryStatus)
        {
            return (ediCost.InventoryStatus == containerInventoryStatus);
        }

        public static bool MatchesContainerDelivery(this MsmEdicost ediCost, string? containerDelivery)
        {
            return (ediCost.Delivery == containerDelivery);
        }

        public static bool MatchesYard(this MsmEdicost ediCost, string? yardBlockId)
        {
            return (ediCost.Yard == yardBlockId);
        }

        public static List<EDICostDataForGridView> OrderByDocumentKind(this List<EDICostDataForGridView> ediCostList)
        {
            return ediCostList.OrderBy(x => x.DocumentKind).DistinctBy(x => x.DocumentKind).ToList();
        }

        public static List<MsmEdicost> OrderByDocumentKind(this List<MsmEdicost> ediCostList)
        {
            return ediCostList
                .OrderBy(x => x.DocumentKind)
                .ThenBy(x => x.CostCode)
                .ThenBy(x => x.Price)
                .ToList();
        }

        public static List<MsmEdicost> FindEdiCostForHoliday(this List<MsmEdicost> ediCostList)
        {
            var costCode = "V2A012";
            var containerSize20 = "20";
            var containerSize40 = "40";

            return ediCostList.Where(x =>
                x.CostCode == costCode
                && (x.ContainerSize == containerSize20
                    || x.ContainerSize == containerSize40)
                ).ToList();
        }
    }
}
