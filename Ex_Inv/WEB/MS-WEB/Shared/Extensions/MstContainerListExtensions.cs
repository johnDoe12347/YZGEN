using MS_WEB.Data;
using MS_WEB.Pages.MS176;
using MS_WEB.Pages.MS035;
using MS_WEB.Pages.MS036;
using MS_WEB.Pages.MS042;

namespace MS_WEB.Shared.Extensions
{
    public static class MstContainerListExtensions
    {
        public static int TotalFull20SizeContainer(this List<MstContainer> mstContainers)
        {
            return mstContainers
               .FullContainer()
               .Size20Container()
               .Count();
        }

        public static int TotalEmpty20SizeContainer(this List<MstContainer> mstContainers)
        {
            return mstContainers
                 .EmptyContainer()
                 .Size20Container()
                 .Count();
        }

        public static int TotalFull40SizeContainer(this List<MstContainer> mstContainers)
        {
            return mstContainers
                .FullContainer()
                .Size40Container()
                .Count();
        }

        public static int TotalEmpty40SizeContainer(this List<MstContainer> mstContainers)
        {
            return mstContainers
                .EmptyContainer()
                .Size40Container()
                .Count();
        }

        public static int TotalFullContainer(this List<MstContainer> mstContainers)
        {
            var freightform = "F";
            return mstContainers.Count(target => target.FreightformCd == freightform);
        }

        public static int TotalEmptyContainer(this List<MstContainer> mstContainers)
        {
            var freightform = "E";
            return mstContainers
                .EmptyContainer()
                .Count();
        }

        public static List<MstContainer> FindBookingContainerList(this List<MstContainer> mstContainerList)
        {
            return mstContainerList
                .Where(x => x.BookingId != null)
                .ToList();
        }

        public static List<MstContainer> FindBookingandShippingContainerList(this List<MstContainer> mstContainerList, int BookingId, string ShippingCd)
        {
            return mstContainerList
                .Where(x =>
                    x.BookingId == BookingId
                    && x.ShippingCd == ShippingCd)
                .ToList();
        }

        public static MstContainer? FindByContainerInfoId(this List<MstContainer> containerList, int containerInfoId)
        {
            return containerList
                .SingleOrDefault(mstContainer => mstContainer.ContainerInfoId == containerInfoId);
        }

        public static string? FindContainerNoByContainerInfoId(this List<MstContainer> containerList, int containerInfoId)
        {
            return containerList
                .Where(mstContainer => mstContainer.ContainerInfoId == containerInfoId)
                .Select(mstContainer => mstContainer.ContainerNo)
                .FirstOrDefault();
        }

        public static int FindContainerInfoIdByContainerNo(this List<MstContainer> containerList, string containerNo)
        {
            return containerList
                .Where(mstContainer => mstContainer.ContainerNo == containerNo)
                .OrderByDescending(mstContainer => mstContainer.ContainerInfoId)
                .Select(mstContainer => mstContainer.ContainerInfoId)
                .FirstOrDefault();
        }

        public static List<MstContainer> FindEmptyContainerList(this List<MstContainer> mstContainers)
        {
            return mstContainers
                .Where(mstContainer => InventoryStatus.IsEmptyInYard(mstContainer.InventoryStatus))
                .ToList();
        }

        public static List<MstContainer> FindImportContainerList(this List<MstContainer> mstContainers, List<MstBl> mstBlList)
        {
            return mstContainers
                .Where(mstContainer =>
                    InventoryStatus.IsImport(mstContainer.InventoryStatus)
                    && mstContainer.Bls.Any(x => mstBlList.Any(mstBl => mstBl.BlId == x.BlId)))
                .ToList();
        }

        public static List<MstContainer> FindExportContainerList(this List<MstContainer> mstContainers, List<MstBooking> mstBookingList)
        {
            return mstContainers
                .Where(mstContainer =>
                    InventoryStatus.IsExport(mstContainer.InventoryStatus)
                    && mstBookingList.Any(mstBooking => mstBooking.BookingId == mstContainer.BookingId))
                .ToList();
        }

        public static List<int> CreateContainerInfoIdList(this List<MstContainer> mstContainers)
        {
            return mstContainers
                .Select(mstContainer => mstContainer.ContainerInfoId)
                .Distinct()
                .ToList();
        }

        public static List<InventoryListForCsv> ConvertToEmptyInventoryListForCsv(this List<MstContainer> mstContainerList, string shippingCd, string operatorNm, List<MsmCommon> rankList)
        {
            List<string> containerType2List = new List<string>() { "DD", "RF" };
            List<string> containerType4List = new List<string>() { "DD", "DH", "RF", "RH" };

            string printDate = $"{DateTime.Now:yyyy-MM-dd}";
            List<InventoryListForCsv> inventoryList = new List<InventoryListForCsv>();

            foreach (var rank in rankList)
            {
                inventoryList.Add(new InventoryListForCsv()
                {
                    Now = printDate,
                    ShippingCd = shippingCd,
                    OperatorNm = operatorNm,
                    LargeGroups = "EMPTY",
                    RankStatus = rank.Value2,
                    ContainerTypeDd20 = mstContainerList
                        .Where(z =>
                            z.RankCd == rank.CommonCd
                            && z.ContainerSize == "20"
                            && z.ContainerType == "DD"
                            && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                        ?.Count().ToString() ?? "0",
                    ContainerTypeRf20 = mstContainerList
                        .Where(z =>
                            z.RankCd == rank.CommonCd
                            && z.ContainerSize == "20"
                            && z.ContainerType == "RF"
                            && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                        ?.Count().ToString() ?? "0",
                    ContainerTypeOther20 = mstContainerList
                        .Where(z =>
                            z.RankCd == rank.CommonCd
                            && z.ContainerSize == "20"
                            && !containerType2List.Contains(z.ContainerType)
                            && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                        ?.Count().ToString() ?? "0",
                    ContainerTypeDd40 = mstContainerList
                        .Where(z =>
                            z.RankCd == rank.CommonCd
                            && z.ContainerSize == "40"
                            && z.ContainerType == "DD"
                            && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                        ?.Count().ToString() ?? "0",
                    ContainerTypeDh40 = mstContainerList
                        .Where(z =>
                            z.RankCd == rank.CommonCd
                            && z.ContainerSize == "40"
                            && z.ContainerType == "DH"
                            && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                        ?.Count().ToString() ?? "0",
                    ContainerTypeRf40 = mstContainerList
                        .Where(z =>
                            z.RankCd == rank.CommonCd
                            && z.ContainerSize == "40"
                            && z.ContainerType == "RF"
                            && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                        ?.Count().ToString() ?? "0",
                    ContainerTypeRh40 = mstContainerList
                        .Where(z =>
                            z.RankCd == rank.CommonCd
                            && z.ContainerSize == "40"
                            && z.ContainerType == "RH"
                            && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                        ?.Count().ToString() ?? "0",
                    ContainerTypeOther40 = mstContainerList
                        .Where(z =>
                            z.RankCd == rank.CommonCd
                            && z.ContainerSize == "40"
                            && !containerType4List.Contains(z.ContainerType)
                            && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                        ?.Count().ToString() ?? "0"
                });
            }

            inventoryList.Add(new InventoryListForCsv()
            {
                Now = printDate,
                ShippingCd = shippingCd,
                OperatorNm = operatorNm,
                LargeGroups = "EMPTY",
                RankStatus = "SUB TOTAL",
                ContainerTypeDd20 = mstContainerList
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "DD"
                        && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf20 = mstContainerList
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "RF"
                        && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther20 = mstContainerList
                    .Where(z =>
                        z.ContainerSize == "20"
                        && !containerType2List.Contains(z.ContainerType)
                        && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                    ?.Count().ToString() ?? "0",
                ContainerTypeDd40 = mstContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DD"
                        && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                    ?.Count().ToString() ?? "0",
                ContainerTypeDh40 = mstContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DH"
                        && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf40 = mstContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RF"
                        && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                    ?.Count().ToString() ?? "0",
                ContainerTypeRh40 = mstContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RH"
                        && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther40 = mstContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && !containerType4List.Contains(z.ContainerType)
                        && InventoryStatus.IsEmptyInYard(z.InventoryStatus))
                    ?.Count().ToString() ?? "0"
            });

            return inventoryList;
        }

        public static List<InventoryListForCsv> ConvertToImportInventoryListForCsv(this List<MstContainer> mstContainerList, string shippingCd, string operatorNm, List<MsmTerminal> terminalList, List<YotYard> yotYardList)
        {
            List<string> containerType2List = new List<string>() { "DD", "RF" };
            List<string> containerType4List = new List<string>() { "DD", "DH", "RF", "RH" };

            string printDate = $"{DateTime.Now:yyyy-MM-dd}";
            List<InventoryListForCsv> inventoryList = new List<InventoryListForCsv>();

            var importContainers = mstContainerList
                    .Select(container => new
                    {
                        ContainerNo = container.ContainerNo,
                        OperatorNm = container.OperatorNmJpn,
                        RankCd = container.RankCd,
                        FreightformCd = container.FreightformCd,
                        ContainerSize = container.ContainerSize,
                        ContainerType = container.ContainerType,
                        InventoryStatus = container.InventoryStatus,

                        ReturnPlaceCd = container.ReturnPlaceCd,
                        IsOwnCY = terminalList.Count(terminal => terminal.TerminalCd == container.ReturnPlaceCd) > 0,
                        IsInYard = yotYardList.Any(yotYard => yotYard.ContainerInfoId == container.ContainerInfoId)
                    })
                    .ToList();

            var isOwnCY = false;
            var isInYard = true;

            inventoryList.Add(new InventoryListForCsv()
            {
                Now = printDate,
                ShippingCd = shippingCd,
                OperatorNm = operatorNm,
                LargeGroups = "IMPORT",
                RankStatus = "CY STOCK -Non Return Place-",
                ContainerTypeDd20 = importContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "DD"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf20 = importContainers
                    .Where(z => z.ContainerSize == "20"
                        && z.ContainerType == "RF"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther20 = importContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && !containerType2List.Contains(z.ContainerType)
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeDd40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DD"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeDh40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DH"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RF"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRh40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RH"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && !containerType4List.Contains(z.ContainerType)
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0"
            });

            isOwnCY = true;
            isInYard = true;
            inventoryList.Add(new InventoryListForCsv()
            {
                Now = printDate,
                ShippingCd = shippingCd,
                OperatorNm = operatorNm,
                LargeGroups = "IMPORT",
                RankStatus = "CY STOCK -Return To CY-",
                ContainerTypeDd20 = importContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "DD"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf20 = importContainers
                    .Where(z => z.ContainerSize == "20"
                        && z.ContainerType == "RF"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther20 = importContainers
                    .Where(z => z.ContainerSize == "20"
                        && !containerType2List.Contains(z.ContainerType)
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeDd40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DD"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeDh40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DH"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RF"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRh40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RH"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && !containerType4List.Contains(z.ContainerType)
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0"
            });

            isOwnCY = true;
            isInYard = false;
            inventoryList.Add(new InventoryListForCsv()
            {
                Now = printDate,
                ShippingCd = shippingCd,
                OperatorNm = operatorNm,
                LargeGroups = "IMPORT",
                RankStatus = "CONSIGNEE ON HAND -Return To CY-",
                ContainerTypeDd20 = importContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "DD"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf20 = importContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "RF"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther20 = importContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && !containerType2List.Contains(z.ContainerType)
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeDd40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DD"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeDh40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DH"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RF"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRh40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RH"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && !containerType4List.Contains(z.ContainerType)
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0"
            });

            isOwnCY = false;
            isInYard = false;
            inventoryList.Add(new InventoryListForCsv()
            {
                Now = printDate,
                ShippingCd = shippingCd,
                OperatorNm = operatorNm,
                LargeGroups = "IMPORT",
                RankStatus = "FROM OTHER CY TO CY",
                ContainerTypeDd20 = importContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "DD"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf20 = importContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "RF"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther20 = importContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && !containerType2List.Contains(z.ContainerType)
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeDd40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DD"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeDh40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DH"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RF"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRh40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RH"
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && !containerType4List.Contains(z.ContainerType)
                        && z.IsOwnCY == isOwnCY
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0"
            });

            inventoryList.Add(new InventoryListForCsv()
            {
                Now = printDate,
                ShippingCd = shippingCd,
                OperatorNm = operatorNm,
                LargeGroups = "IMPORT",
                RankStatus = "SUB TOTAL",
                ContainerTypeDd20 = importContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "DD")
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf20 = importContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "RF")
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther20 = importContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && !containerType2List.Contains(z.ContainerType))
                    ?.Count().ToString() ?? "0",
                ContainerTypeDd40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DD")
                    ?.Count().ToString() ?? "0",
                ContainerTypeDh40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DH")
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RF")
                    ?.Count().ToString() ?? "0",
                ContainerTypeRh40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RH")
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther40 = importContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && !containerType4List.Contains(z.ContainerType))
                    ?.Count().ToString() ?? "0"
            });

            return inventoryList;
        }

        public static List<InventoryListForCsv> ConvertToExportInventoryListForCsv(this List<MstContainer> mstContainerList, string shippingCd, string operatorNm, List<MsmTerminal> terminalList, List<YotYard> yotYardList)
        {
            List<string> containerType2List = new List<string>() { "DD", "RF" };
            List<string> containerType4List = new List<string>() { "DD", "DH", "RF", "RH" };

            string printDate = $"{DateTime.Now:yyyy-MM-dd}";
            List<InventoryListForCsv> inventoryList = new List<InventoryListForCsv>();

            var exportContainers = mstContainerList
                    .Select(container => new
                    {
                        ContainerNo = container.ContainerNo,
                        OperatorNm = container.OperatorNmJpn,
                        RankCd = container.RankCd,
                        FreightformCd = container.FreightformCd,
                        ContainerSize = container.ContainerSize,
                        ContainerType = container.ContainerType,
                        InventoryStatus = container.InventoryStatus,

                        ReturnPlaceCd = container.ReturnPlaceCd,
                        IsOwnCY = terminalList.Count(terminal => terminal.TerminalCd == container.ReturnPlaceCd) > 0,
                        IsInYard = yotYardList.Any(yotYard => yotYard.ContainerInfoId == container.ContainerInfoId)
                    })
                    .ToList();

            var isInYard = true;
            var inventory = InventoryStatus.ExportFullGateIn.Code;
            inventoryList.Add(new InventoryListForCsv()
            {
                Now = printDate,
                ShippingCd = shippingCd,
                OperatorNm = operatorNm,
                LargeGroups = "EXPORT",
                RankStatus = "CY STOCK -Export Full In-",
                ContainerTypeDd20 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "DD"
                        && z.FreightformCd == "F"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf20 = exportContainers
                    .Where(z => z.ContainerSize == "20"
                        && z.ContainerType == "RF"
                        && z.FreightformCd == "F"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther20 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && !containerType2List.Contains(z.ContainerType)
                        && z.FreightformCd == "F"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeDd40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DD"
                        && z.FreightformCd == "F"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeDh40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DH"
                        && z.FreightformCd == "F"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RF"
                        && z.FreightformCd == "F"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRh40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RH"
                        && z.FreightformCd == "F"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && !containerType4List.Contains(z.ContainerType)
                        && z.FreightformCd == "F"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0"
            });

            isInYard = true;
            inventory = InventoryStatus.ExportEmptyContainer.Code;
            inventoryList.Add(new InventoryListForCsv()
            {
                Now = printDate,
                ShippingCd = shippingCd,
                OperatorNm = operatorNm,
                LargeGroups = "EXPORT",
                RankStatus = "CY STOCK -Before Empty Pickup-",
                ContainerTypeDd20 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "DD"
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf20 = exportContainers
                    .Where(z => z.ContainerSize == "20"
                        && z.ContainerType == "RF"
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther20 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && !containerType2List.Contains(z.ContainerType)
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeDd40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DD"
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeDh40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DH"
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RF"
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRh40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RH"
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && !containerType4List.Contains(z.ContainerType)
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0"
            });

            isInYard = false;
            inventory = InventoryStatus.ExportEmptyGateOut.Code;
            inventoryList.Add(new InventoryListForCsv()
            {
                Now = printDate,
                ShippingCd = shippingCd,
                OperatorNm = operatorNm,
                LargeGroups = "EXPORT",
                RankStatus = "SHIPPER ON HAND -After Empty Pickup-",
                ContainerTypeDd20 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "DD"
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf20 = exportContainers
                    .Where(z => z.ContainerSize == "20"
                        && z.ContainerType == "RF"
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther20 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && !containerType2List.Contains(z.ContainerType)
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeDd40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DD"
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeDh40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DH"
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RF"
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeRh40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RH"
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && !containerType4List.Contains(z.ContainerType)
                        && z.FreightformCd == "E"
                        && z.InventoryStatus == inventory
                        && z.IsInYard == isInYard)
                    ?.Count().ToString() ?? "0"
            });

            inventoryList.Add(new InventoryListForCsv()
            {
                Now = printDate,
                ShippingCd = shippingCd,
                OperatorNm = operatorNm,
                LargeGroups = "EXPORT",
                RankStatus = "SHIPPER ON HAND From Other CY",
                ContainerTypeDd20 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "DD"
                        && string.IsNullOrWhiteSpace(z.ContainerNo))
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf20 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "RF"
                        && string.IsNullOrWhiteSpace(z.ContainerNo))
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther20 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && !containerType2List.Contains(z.ContainerType)
                        && string.IsNullOrWhiteSpace(z.ContainerNo))
                    ?.Count().ToString() ?? "0",
                ContainerTypeDd40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DD"
                        && string.IsNullOrWhiteSpace(z.ContainerNo))
                    ?.Count().ToString() ?? "0",
                ContainerTypeDh40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DH"
                        && string.IsNullOrWhiteSpace(z.ContainerNo))
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RF"
                        && string.IsNullOrWhiteSpace(z.ContainerNo))
                    ?.Count().ToString() ?? "0",
                ContainerTypeRh40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RH"
                        && string.IsNullOrWhiteSpace(z.ContainerNo))
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && !containerType4List.Contains(z.ContainerType)
                        && string.IsNullOrWhiteSpace(z.ContainerNo))
                    ?.Count().ToString() ?? "0"
            });

            inventoryList.Add(new InventoryListForCsv()
            {
                Now = printDate,
                ShippingCd = shippingCd,
                OperatorNm = operatorNm,
                LargeGroups = "EXPORT",
                RankStatus = "SUB TOTAL",
                ContainerTypeDd20 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "DD")
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf20 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "RF")
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther20 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "20"
                        && !containerType2List.Contains(z.ContainerType))
                    ?.Count().ToString() ?? "0",
                ContainerTypeDd40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DD")
                    ?.Count().ToString() ?? "0",
                ContainerTypeDh40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DH")
                    ?.Count().ToString() ?? "0",
                ContainerTypeRf40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RF")
                    ?.Count().ToString() ?? "0",
                ContainerTypeRh40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RH")
                    ?.Count().ToString() ?? "0",
                ContainerTypeOther40 = exportContainers
                    .Where(z =>
                        z.ContainerSize == "40"
                        && !containerType4List.Contains(z.ContainerType))
                    ?.Count().ToString() ?? "0"
            });

            return inventoryList;
        }

        public static List<InventoryListForCsv> ConvertToTotalInventoryListForCsv(this List<MstContainer> emptyContainerList, string shippingCd, string operatorNm, List<MstContainer> importContainerList, List<MstContainer> exportContainerList)
        {
            List<string> containerType2List = new List<string>() { "DD", "RF" };
            List<string> containerType4List = new List<string>() { "DD", "DH", "RF", "RH" };

            string printDate = $"{DateTime.Now:yyyy-MM-dd}";
            List<InventoryListForCsv> inventoryList = new List<InventoryListForCsv>();

            inventoryList.Add(new InventoryListForCsv()
            {
                Now = printDate,
                ShippingCd = shippingCd,
                OperatorNm = operatorNm,
                LargeGroups = "TOTAL",
                RankStatus = "",
                ContainerTypeDd20 = (emptyContainerList
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "DD")
                    .Count()
                    +
                    importContainerList
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "DD")
                    .Count()
                    +
                    exportContainerList
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "DD")
                    .Count()).ToString(),
                ContainerTypeRf20 = (emptyContainerList
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "RF")
                    .Count()
                    +
                    importContainerList
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "RF")
                    .Count()
                    +
                    exportContainerList
                    .Where(z =>
                        z.ContainerSize == "20"
                        && z.ContainerType == "RF")
                    .Count()).ToString(),
                ContainerTypeOther20 = (emptyContainerList
                    .Where(z =>
                        z.ContainerSize == "20"
                        && !containerType2List.Contains(z.ContainerType))
                    .Count()
                    +
                    importContainerList
                    .Where(z =>
                        z.ContainerSize == "20"
                        && !containerType2List.Contains(z.ContainerType))
                    .Count()
                    +
                    exportContainerList
                    .Where(z =>
                        z.ContainerSize == "20"
                        && !containerType2List.Contains(z.ContainerType))
                    .Count()).ToString(),
                ContainerTypeDd40 = (emptyContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DD")
                    .Count()
                    +
                    importContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DD")
                    .Count()
                    +
                    exportContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DD")
                    .Count()).ToString(),
                ContainerTypeDh40 = (emptyContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DH")
                    .Count()
                    +
                    importContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DH")
                    .Count()
                    +
                    exportContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "DH")
                    .Count()).ToString(),
                ContainerTypeRf40 = (emptyContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RF")
                    .Count()
                    +
                    importContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RF")
                    .Count()
                    +
                    exportContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RF")
                    .Count()).ToString(),
                ContainerTypeRh40 = (emptyContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RH")
                    .Count()
                    +
                    importContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RH")
                    .Count()
                    +
                    exportContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && z.ContainerType == "RH")
                    .Count()).ToString(),
                ContainerTypeOther40 = (emptyContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && !containerType4List.Contains(z.ContainerType))
                    .Count()
                    +
                    importContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && !containerType4List.Contains(z.ContainerType))
                    .Count()
                    +
                    exportContainerList
                    .Where(z =>
                        z.ContainerSize == "40"
                        && !containerType4List.Contains(z.ContainerType))
                    .Count()).ToString(),
            });

            return inventoryList;
        }

        public static string? FindVesselNmJpnByPortScheduleId(this List<MstContainer> containerList, int portScheduleId)
        {
            var container = containerList
                .FirstOrDefault(x => x.PortScheduleId == portScheduleId);

            return container == null ? null : container.VesselNmJpn;
        }

        public static List<FgForwardingCount> FindForwardingIdAndCountList(this List<MstContainer> mstContainers)
        {
            return mstContainers
                .GroupBy(x => x.ForwardingId)
                .Select(g => new FgForwardingCount
                {
                    ForwardingId = g.First().ForwardingId,
                    ContainerCount = g.Count(),
                    ContainerCompletionCount = 0
                })
                .ToList();
        }

        public static List<string> FindContainerInfoIdList(this List<MstContainer> mstContainers, int? forwardingId)
        {
            return mstContainers
                .Where(x => x.ForwardingId == forwardingId)
                .Select(x => x.ContainerInfoId.ToString())
                .ToList();
        }

        public static List<string> CreateForwardingIdListByContainerNo(this List<MstContainer> mstContainers, string containerNo)
        {
            return mstContainers
                .Where(x => x.ContainerNo == containerNo)
                .Select(x => x.ForwardingId.ToString())
                .ToList();
        }

        public static MstContainer FindByContainerNo(this List<MstContainer> mstContainers, string containerNo)
        {
            return mstContainers.First(x => x.ContainerNo == containerNo);
        }

        public static List<ContainerSpecification> FindContainerSpecification(this List<MstContainer> mstContainers)
        {
            return mstContainers
                .GroupBy(x =>
                    new
                    {
                        x.ContainerSize,
                        x.ContainerType,
                        x.RankCd
                    })
                .Select(g => new ContainerSpecification
                {
                    ContainerSize = g.First().ContainerSize,
                    ContainerType = g.First().ContainerType,
                    RankCd = g.First().RankCd,
                    ScheduleCount = g.Count(),
                    ResultCount = 0
                })
                .ToList();
        }

        public static List<int> FindByContainerSizeContainerTypeAndRankCd(this List<MstContainer> mstContainers, string containerSize, string containerType, string rankCd)
        {
            return mstContainers
                .Where(x =>
                    x.ContainerSize == containerSize
                    && x.ContainerType == containerType
                    && x.RankCd == rankCd)
                .Select(x => x.ContainerInfoId)
                .ToList();
        }

        public static List<int> CreateBlIdList(this List<MstContainer> containerList)
        {
            var ret = new List<int>();
            containerList.ForEach(container =>
                ret.AddRange(
                    container.Bls.Select(bl => bl.BlId).ToArray()
                    )
            );

            return ret.Distinct().ToList();
        }

        public static List<int?> CreateBookingIdList(this List<MstContainer> containerList)
        {
            return containerList
                .Select(container => container.BookingId)
                .Distinct()
                .ToList();
        }

        public static List<MstContainer> CreateContainerInfoList(this List<MstContainer> containerList)
        {
            return containerList
                .GroupBy(x => new { x.ContainerNo, x.ContainerSize, x.ContainerType, x.ContainerHeight })
                .Select(y =>
                    new MstContainer()
                    {
                        ContainerNo = y.Key.ContainerNo,
                        ContainerType = y.Key.ContainerType,
                        ContainerSize = y.Key.ContainerSize,
                        ContainerHeight = y.Key.ContainerHeight
                    })
                .ToList();
        }

        public static List<int> FindByContainerNoContainerSizeAndContainerType(this List<MstContainer> mstContainerList, InspectionIdList inspectionIdList)
        {
            return mstContainerList
                .Where(mstContainer =>
                    mstContainer.ContainerNo == inspectionIdList.ContainerNo
                    && mstContainer.ContainerSize == inspectionIdList.ContainerSize
                    && mstContainer.ContainerType == inspectionIdList.ContainerType)
                .Select(mstContainer => mstContainer.ContainerInfoId)
                .ToList();
        }

        public static List<MstContainer> FindByBlIdList(this List<MstContainer> mstContainers, List<string> blIdList)
        {
            return mstContainers.Where(c =>
                c.Bls.Any(bl => blIdList.Contains(bl.BlId.ToString()))
            ).ToList();
        }

        public static List<MstContainer> FindByBookingIdList(this List<MstContainer> mstContainerList, List<string> bookingIdList)
        {
            return mstContainerList.Where(c => bookingIdList.Contains(c.BookingId.ToString())).ToList();
        }

        public static List<string> FindByBlIdListAndShippingCd(this List<MstContainer> mstContainerList, List<string> blIdList, string shippingCd)
        {
            return mstContainerList.FindByBlIdList(blIdList).Where(c => c.ShippingCd == shippingCd)
                .Select(c => c.ContainerInfoId.ToString())
                .ToList();
        }

        public static List<string> FindByBookingIdListAndShippingCd(this List<MstContainer> mstContainerList, List<string> bookingIdList, string shippingCd)
        {
            return mstContainerList
                .Where(c =>
                    bookingIdList.Contains(c.BookingId.ToString())
                    && c.ShippingCd == shippingCd)
                .Select(c => c.ContainerInfoId.ToString())
                .ToList();
        }

        public static List<string> FindFullContainerInfoIDListByBlIdListAndShippingCd(this List<MstContainer> mstContainerList, List<string> blIdList, string shippingCd)
        {
            var FullContainer = "F";
            return mstContainerList
                .Where(c =>
                    c.ContainsBlIds(blIdList)
                    && c.FreightformCd == FullContainer
                    && c.ShippingCd == shippingCd)
                .Select(c => c.ContainerInfoId.ToString())
                .ToList();
        }

        public static int FindByContainerInfoIdListAndReturnPlaceCd(this List<MstContainer> mstContainerList, List<string> containerInfoIdList, List<MsmTerminal> terminalList)
        {
            return mstContainerList
                .Where(c =>
                    containerInfoIdList.Contains(c.ContainerInfoId.ToString())
                    && terminalList.Any(t => t.TerminalCd == c.ReturnPlaceCd))
                .Count();
        }

        public static int FindByContainerInfoIdListAndPickUpPlaceCd(this List<MstContainer> mstContainerList, List<string> containerInfoIdList, List<MsmTerminal> terminalList)
        {
            return mstContainerList
                .Where(c =>
                    containerInfoIdList.Contains(c.ContainerInfoId.ToString())
                    && terminalList.Any(t => t.TerminalCd == c.PickupPlaceCd))
                .Count();
        }

        public static List<string> FindByBlIdAndShippingCd(this List<MstContainer> mstContainerList, int blId, string shippingCd)
        {
            return mstContainerList
                .Where(c =>
                    c.ContainsBlId(blId)
                    && c.ShippingCd == shippingCd)
                .Select(c => c.ContainerInfoId.ToString())
                .ToList();
        }

        public static List<string> FindByBookingIdAndShippingCd(this List<MstContainer> mstContainerList, int BookingId, string shippingCd)
        {
            return mstContainerList
                .Where(c =>
                    c.BookingId == BookingId
                    && c.ShippingCd == shippingCd)
                .Select(c => c.ContainerInfoId.ToString())
                .ToList();
        }

        public static List<string> FindFullContainerByBlIdAndShippingCd(this List<MstContainer> mstContainerList, int blId, string shippingCd)
        {
            var FullContainer = "F";
            return mstContainerList
                .Where(c =>
                    c.ContainsBlId(blId)
                    && c.FreightformCd == FullContainer
                    && c.ShippingCd == shippingCd)
                .Select(c => c.ContainerInfoId.ToString())
                .ToList();
        }

        public static List<MstContainer> FindByInventoryStatus(this List<MstContainer> mstContainerList, string inventoryStatus)
        {
            return mstContainerList.Where(c => c.InventoryStatus == inventoryStatus).ToList();
        }

        public static List<MstContainer> FindByRankCd(this List<MstContainer> mstContainerList, string rankCd)
        {
            var inventoryStatus1 = "VPST";
            var inventoryStatus2 = "VPSC";
            var inventoryStatus3 = "IEDS";
            var inventoryStatus4 = "VPGI";
            return mstContainerList
                .Where(c =>
                    (c.InventoryStatus == inventoryStatus1
                        || c.InventoryStatus == inventoryStatus2
                        || c.InventoryStatus == inventoryStatus3
                        || c.InventoryStatus == inventoryStatus4)
                    && c.RankCd == rankCd)
                .ToList();
        }

        public static List<MstContainer> FindByRankCdLike(this List<MstContainer> mstContainerList, string rankCd)
        {
            var inventoryStatus1 = "VPST";
            var inventoryStatus2 = "VPSC";
            var inventoryStatus3 = "IEDS";
            var inventoryStatus4 = "VPGI";
            return mstContainerList
                .Where(c =>
                    (c.InventoryStatus == inventoryStatus1
                        || c.InventoryStatus == inventoryStatus2
                        || c.InventoryStatus == inventoryStatus3
                        || c.InventoryStatus == inventoryStatus4)
                    && (!string.IsNullOrWhiteSpace(c.RankCd) && c.RankCd.StartsWith(rankCd)))
                .ToList();
        }

        public static List<MstContainer> FindByRankCd(this List<MstContainer> mstContainerList, string rankCd1, string rankCd2, string rankCd3)
        {
            var inventoryStatus1 = "VPST";
            var inventoryStatus2 = "VPSC";
            return mstContainerList
                .Where(c =>
                    (c.InventoryStatus == inventoryStatus1
                        || c.InventoryStatus == inventoryStatus2)
                    && (c.RankCd == rankCd1
                        || c.RankCd == rankCd2
                        || c.RankCd == rankCd3))
                .ToList();
        }

        public static List<MstContainer> FindByContainerInfoIdList(this List<MstContainer> mstContainerList, List<int?> containerInfoIdList)
        {
            return mstContainerList.Where(x => containerInfoIdList.Contains(x.ContainerInfoId)).ToList();
        }

        public static List<MstContainer> FindListForEEGO(this List<MstContainer> mstContainerList, string returnPlaceCode)
        {
            var inventoryStatus = "EEGO";
            return mstContainerList
                .Where(c =>
                    c.InventoryStatus == inventoryStatus
                    && (c.ReturnPlaceCd == returnPlaceCode))
                .ToList();
        }

        public static List<MstContainer> FindListForES(this List<MstContainer> mstContainerList)
        {
            var inventoryStatus = "EEGO";
            return mstContainerList
                .Where(c =>
                    c.InventoryStatus == inventoryStatus
                    && (c.ReturnPlaceCd != null))
                .ToList();
        }

        public static List<MstContainer> FindListForFC(this List<MstContainer> mstContainerList, string returnPlaceCode)
        {
            var inventoryStatus = "IFGO";
            return mstContainerList
                .Where(c =>
                    c.InventoryStatus == inventoryStatus
                    && (c.ReturnPlaceCd == returnPlaceCode))
                .ToList();
        }

        public static int FindCount(this List<MstContainer> mstContainerList, string inventoryStatus, ContainerSpecificationForMS176 containerSpecification)
        {
            return mstContainerList
                .Where(c =>
                    c.InventoryStatus == inventoryStatus
                    && c.ContainerSize == containerSpecification.ContainerSize
                    && c.ContainerType == containerSpecification.ContainerType
                    && c.ContainerHeight == containerSpecification.ContainerHeight)
                .Count();
        }

        public static int FindCountForEAAndRE(this List<MstContainer> mstContainerList, ContainerSpecificationForMS176 containerSpecification)
        {
            return mstContainerList
                .Where(c =>
                    c.ContainerSize == containerSpecification.ContainerSize
                    && c.ContainerType == containerSpecification.ContainerType
                    && c.ContainerHeight == containerSpecification.ContainerHeight)
                .Count();
        }

        public static int FindCountByStatusAndRankCd(this List<MstContainer> mstContainerList, string inventoryStatus1, string inventoryStatus2, string inventoryStatus3, string inventoryStatus4, string rankCd, ContainerSpecificationForMS176 containerSpecification)
        {
            var count = mstContainerList
                .Where(c =>
                    (c.InventoryStatus == inventoryStatus1
                        || c.InventoryStatus == inventoryStatus2
                        || c.InventoryStatus == inventoryStatus3
                        || c.InventoryStatus == inventoryStatus4)
                    && (string.IsNullOrWhiteSpace(c.RankCd)
                        || c.RankCd.StartsWith(rankCd))
                    && c.ContainerSize == containerSpecification.ContainerSize
                    && c.ContainerType == containerSpecification.ContainerType
                    && c.ContainerHeight == containerSpecification.ContainerHeight)
                .Count();
            return count;
        }

        public static int FindCountByRankCdNotLike(this List<MstContainer> mstContainerList, string inventoryStatus1, string rankCd, ContainerSpecificationForMS176 containerSpecification)
        {
            var count = mstContainerList
                .Where(c =>
                    (c.InventoryStatus == inventoryStatus1)
                    && (string.IsNullOrWhiteSpace(c.RankCd)
                        || !c.RankCd.StartsWith(rankCd))
                    && c.ContainerSize == containerSpecification.ContainerSize
                    && c.ContainerType == containerSpecification.ContainerType
                    && c.ContainerHeight == containerSpecification.ContainerHeight)
                .Count();
            return count;
        }

        public static List<MstContainer> FindByShippingCode(this List<MstContainer> mstContainerList, string shippingCode)
        {
            return mstContainerList
                .Where(c => c.ShippingCd == shippingCode)
                .ToList();
        }

        public static IEnumerable<MstContainer> FindByPod(this IEnumerable<MstContainer> mstContainerList, string pod)
        {
            return mstContainerList.Where(c => c.Pod == pod);
        }

        public static IEnumerable<MstContainer> FullContainer(this IEnumerable<MstContainer> mstContainerList)
        {
            return mstContainerList.Where(c => IsFull(c));
        }

        public static IEnumerable<MstContainer> EmptyContainer(this IEnumerable<MstContainer> mstContainerList)
        {
            return mstContainerList.Where(c => IsEmpty(c));
        }

        public static IEnumerable<MstContainer> SpecialContainer(this IEnumerable<MstContainer> mstContainerList)
        {
            return mstContainerList.Where(c => IsSpecialContainer(c));
        }

        public static IEnumerable<MstContainer> Size20Container(this IEnumerable<MstContainer> mstContainerList)
        {
            return mstContainerList.Where(c => c.Is20Size());
        }

        public static IEnumerable<MstContainer> Size40Container(this IEnumerable<MstContainer> mstContainerList)
        {
            return mstContainerList.Where(c => c.Is40Size());
        }

        public static IEnumerable<MstContainer> ReeferContainer(this IEnumerable<MstContainer> mstContainerList)
        {
            return mstContainerList.Where(c => IsReefer(c));
        }

        public static IEnumerable<MstContainer> OverlandContainer(this IEnumerable<MstContainer> mstContainerList)
        {
            return mstContainerList.Where(c => IsTransportationDestination(c));
        }

        public static bool IsFull(this MstContainer mstContainer)
        {
            var fullCode = "F";
            return mstContainer.FreightformCd == fullCode;
        }

        public static bool IsEmpty(this MstContainer mstContainer)
        {
            var emptyCode = "E";
            return mstContainer.FreightformCd == emptyCode || String.IsNullOrWhiteSpace(mstContainer.FreightformCd);
        }

        public static bool Is20Size(this MstContainer mstContainer)
        {
            var size = "20";
            return mstContainer.ContainerSize == size;
        }

        public static bool Is40Size(this MstContainer mstContainer)
        {
            var size = "40";
            return mstContainer.ContainerSize == size;
        }

        public static bool IsReefer(this MstContainer mstContainer)
        {
            return mstContainer.RefFlg == 1;
        }

        public static bool IsPreCool(this MstContainer mstContainer)
        {
            return mstContainer.Precool == 1;
        }

        public static bool IsPti(this MstContainer mstContainer)
        {
            return mstContainer.Pti == "1";
        }

        public static bool IsTransportationDestination(this MstContainer mstContainer)
        {
            return !string.IsNullOrWhiteSpace(mstContainer.TransportationDestination);
        }

        public static bool IsSpecialContainer(this MstContainer mstContainer)
        {
            //・リーファーコンテナ
            //　MST_CONTAINER.SET_REEFER_TEMP
            if (!string.IsNullOrWhiteSpace(mstContainer.SetReeferTemp))
                return true;

            //・オーバーサイズコンテナ：いずれかに1以上の値が入ってる場合
            //　MST_CONTAINER.OVER_WIDE_LEFT
            //　MST_CONTAINER.OVER_WIDE_RIGHT
            //　MST_CONTAINER.OVER_LENGTH_FRONT
            //　MST_CONTAINER.OVER_LENGTH_AFTER
            //　MST_CONTAINER.OVER_TOP
            if (mstContainer.OverWideLeft > 0
                || mstContainer.OverWideRight > 0
                || mstContainer.OverLengthFront > 0
                || mstContainer.OverLengthAfter > 0
                || mstContainer.OverTop > 0)
                return true;

            //・危険品コンテナ：下記に値が入ってる場合
            //　MST_CONTAINER.DANGER_IMDG1
            if (!string.IsNullOrWhiteSpace(mstContainer.DangerImdg1))
                return true;


            return false;
        }

        public static List<MstContainer> FindByShippingCdAndImporExpAndPortScheduleId(this List<MstContainer> mstContainerList, string shippingCd, int portScheduleId)
        {
            var ImpOrExp = 2;
            return mstContainerList
                .Where(x =>
                    x.ShippingCd == shippingCd
                    && x.ImpOrExp == ImpOrExp
                    && x.PortScheduleId == portScheduleId)
                .ToList();
        }

        public static List<MstContainer> FindContainerInfoIdListByExcept(this List<MstContainer> mstContainerList, List<int?> containerInfoIdList)
        {
            return mstContainerList.Where(x => !containerInfoIdList.Contains(x.ContainerInfoId)).ToList();
        }

        public static List<string> FindContainerInfoIdListByInventoryStatusAndContainerSpec(this List<MstContainer> mstContainerList, string inventoryStatus, ContainerSpecificationForMS176 containerSpecification)
        {
            return mstContainerList
                .Where(c =>
                    c.InventoryStatus == inventoryStatus
                    && c.ContainerSize == containerSpecification.ContainerSize
                    && c.ContainerType == containerSpecification.ContainerType
                    && c.ContainerHeight == containerSpecification.ContainerHeight)
                .Select(c => c.ContainerInfoId.ToString())
                .ToList();
        }

        public static List<MstContainer> FindContainerInfoIdListForEAAndRE(this List<MstContainer> mstContainerList, string inventoryStatus1, string rankCd)
        {
            return mstContainerList
                .Where(c =>
                    (c.InventoryStatus == inventoryStatus1)
                    && (string.IsNullOrWhiteSpace(c.RankCd)
                        || c.RankCd.StartsWith(rankCd)))
                .ToList();
        }

        public static List<MstContainer> FindByRankCdNotStartWithAndNotLike(this List<MstContainer> mstContainerList, string rankCd1, string rankCd2, string rankCd3, string rankCd4)
        {
            var inventoryStatus1 = "VPST";
            var inventoryStatus2 = "VPSC";
            var inventoryStatus3 = "IEDS";
            var inventoryStatus4 = "VPGI";
            return mstContainerList
                .Where(c =>
                    (c.InventoryStatus == inventoryStatus1
                        || c.InventoryStatus == inventoryStatus2
                        || c.InventoryStatus == inventoryStatus3
                        || c.InventoryStatus == inventoryStatus4)
                    && (!string.IsNullOrWhiteSpace(c.RankCd) && c.RankCd != null
                            && !c.RankCd.StartsWith(rankCd1))
                    && (c.RankCd != rankCd2
                        && c.RankCd != rankCd3
                        && c.RankCd != rankCd4))
                .ToList();
        }

        public static List<int?> DistinctByPortScheduleId(this List<MstContainer> mstContainerList)
        {
            return mstContainerList
                .Where(x => x.PortScheduleId != null)
                .DistinctBy(x => x.PortScheduleId)
                .Select(x => x.PortScheduleId)
                .ToList();
        }

        public static List<MstContainer> FindByImportInYardCode(this List<MstContainer> containerList)
        {
            var importInYardCodeList = InventoryStatus.ImportInYardCodeList();

            return containerList
                .Where(x => x.DeleteFlg == 0)
                .Where(x => importInYardCodeList.Any(code => code == x.InventoryStatus))
                .ToList();
        }

        public static bool Has(this List<MstContainer> containers, MstContainer container)
            => containers.Any(x => x.ContainerInfoId == container.ContainerInfoId);

        public static List<MstContainer> FindByBlNo(this List<MstContainer> mstContainers, string blNo)
        {
            return mstContainers.Where(c => c.Bls.Any(b => b.BlNo == blNo)).ToList();
        }

        public static List<MstContainer> FindByBookingId(this List<MstContainer> mstContainers, int bookingId)
        {
            return mstContainers.Where(c => c.BookingId == bookingId).ToList();
        }

        public static List<MstContainer> FindByshippingCode(this List<MstContainer> mstContainers, string shippingCode)
        {
            return mstContainers.Where(c => c.ShippingCd == shippingCode).ToList();
        }

        public static int TotalTranshipContainer(this List<MstContainer> mstContainers)
        {
            return mstContainers.Count(c => c.BookingId.HasValue && c.Bls.Any());
        }

        public static List<MstContainer> FindExportContainerList(this List<MstContainer> mstContainers)
        {
            var impOrExp = 2;
            return mstContainers.Where(c => c.ImpOrExp == impOrExp).ToList();
        }

        public static List<MstContainer> RemoveDuplicateContainer(this List<MstContainer> mstContainers)
        {
            //UpdateDtが直近のものを最新情報として扱う
            var latestContainers = mstContainers
                 .GroupBy(c => c.ContainerNo)
                 .Select(group => group.OrderByDescending(item => item.UpdateDt).First())
                 .ToList();

            mstContainers.RemoveAll(c => !latestContainers.Contains(c));

            return mstContainers;
        }
        public static List<MstContainer> FindByRankCdNotLike(this List<MstContainer> mstContainerList, string rankCd)
        {
            var inventoryStatus1 = "VPST";
            var inventoryStatus2 = "VPSC";
            var inventoryStatus3 = "IEDS";
            var inventoryStatus4 = "VPGI";
            return mstContainerList
                .Where(c =>
                    (c.InventoryStatus == inventoryStatus1
                        || c.InventoryStatus == inventoryStatus2
                        || c.InventoryStatus == inventoryStatus3
                        || c.InventoryStatus == inventoryStatus4)
                    && (!string.IsNullOrWhiteSpace(c.RankCd) && c.RankCd != null
                        && !c.RankCd.StartsWith(rankCd)))
                .ToList();
        }
    }
}