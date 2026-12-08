using CsvHelper.Configuration;
using MS_WEB.Data;
using MS_WEB.Data.Cts;
using MS_WEB.Shared;

namespace MS_WEB.Pages.MS196
{
    public class ExportExcelData : ICsvFile<ExportWorkResult>
    {
        public ExportExcelData() { }

        public ExportExcelData(List<CtstWorkResult> workResultsList, List<MstContainer> containerList, List<MsmVessel> vesselList, List<MstBooking> bookingList)
        {
            var containerDictionary = containerList
                .Where(x => !string.IsNullOrWhiteSpace(x.ContainerNo))
                .GroupBy(x =>
                {
                    var containerNo = x.ContainerNo ?? "";
                    var vesselCode = x.VesselCd ?? "";
                    var voyageNo = x.VoyageNo ?? "";
                    return new ContainerInfoKey
                    {
                        ContainerNo = containerNo,
                        VesselCode = vesselCode,
                        VoyageNo = voyageNo,
                    };
                })
                .ToDictionary(x => x.Key, x => x.ToArray());

            WorkResults.Clear();
            foreach (var workResult in workResultsList)
            {
                var container = GetResultContainerInfo(containerDictionary, workResult);
                var resultVesselId = workResult?.VesselId?.Trim() ?? "";
                var vessel = vesselList.FirstOrDefault(x => x.VesselCd == resultVesselId);

                string blBookingNo = "";
                if (container is null)
                {
                    blBookingNo = "";
                }
                else if (container.Bls.Any())
                {
                    blBookingNo = container.Bls.First().BlNo?.Trim() ?? "";
                }
                else if (container.BookingId != null)
                {
                    var bookingId = container?.BookingId ?? 0;
                    var booking = bookingList.FirstOrDefault(x => x.BookingId == bookingId);
                    blBookingNo = booking?.BookingNo?.Trim() ?? "";
                }

                string voyageNo = "";
                string vehicleId = "";
                if (!string.IsNullOrWhiteSpace(workResult.DsVoyageNo))
                    voyageNo = workResult.DsVoyageNo.Trim();
                else if (!string.IsNullOrWhiteSpace(workResult.LdVoyageNo))
                    voyageNo = workResult.LdVoyageNo.Trim();

                if (workResult.OperationkindCd == "DS" ||
                    workResult.OperationkindCd == "EI" ||
                    workResult.OperationkindCd == "II" ||
                    workResult.OperationkindCd == "SD" ||
                    workResult.OperationkindCd == "CI" ||
                    workResult.OperationkindCd == "VI" ||
                    workResult.OperationkindCd == "PI" ||
                    workResult.OperationkindCd == "RS" ||
                    workResult.OperationkindCd == "BS"
                    )
                    vehicleId = workResult.VehicleIdTo?.Trim() ?? "";
                else if (workResult.OperationkindCd == "LD" ||
                    workResult.OperationkindCd == "IO" ||
                    workResult.OperationkindCd == "EO" ||
                    workResult.OperationkindCd == "CO" ||
                    workResult.OperationkindCd == "VO" ||
                    workResult.OperationkindCd == "PO" ||
                    workResult.OperationkindCd == "SL"
                    )
                    vehicleId = workResult.VehicleIdFrom?.Trim() ?? "";

                var locaionFrom = "";
                if (!string.IsNullOrWhiteSpace(workResult.LocationFrom))
                {
                    locaionFrom = TransformLocation(workResult.LocationFrom.Trim(), workResult.ContainerSize.Trim());
                }

                var locationTo = "";
                if (!string.IsNullOrWhiteSpace(workResult.LocationTo))
                {
                    locationTo = TransformLocation(workResult.LocationTo.Trim(), workResult.ContainerSize.Trim());
                }

                WorkResults.Add(new ExportWorkResult
                {
                    ContainerNumber = workResult.ContainerNo?.Trim() ?? "",
                    ContainerSizeType = $"{workResult.ContainerSize?.Trim()}/{workResult.ContainerType?.Trim()}",
                    BlBookingNo = blBookingNo,
                    ShippingCd = container?.ShippingCd?.Trim() ?? "",
                    OperationKind = GetOperationKindValue(workResult.OperationkindCd?.Trim(), workResult?.FreightStatusId),
                    FreightStatus = workResult.FreightStatusId == "F" ? "実入" : "空バン",
                    VesselShipName = vessel?.VesselNmEng?.Trim() ?? "",
                    VoyageNo = voyageNo,
                    Line = container?.RoutesCd?.Trim() ?? "",
                    LocationFrom = locaionFrom,
                    LocationTo = locationTo,
                    Cc = vehicleId,
                    WorkCreationDt = workResult.VehicleWorkEndToDt!.Value.ToString("yyyy/MM/dd HH:mm"),
                    CyaCyo = workResult.EdiSendDt != null ? "〇" : "",
                    Remarks = (container?.Remarks ?? string.Empty).Trim(),
                });

            }
        }

        public string OperatorCd { get; set; } = string.Empty;
        public string FromDate { get; set; } = string.Empty;
        public string ToDate { get; set; } = string.Empty;

        public List<ExportWorkResult> WorkResults { get; set; } = new();

        public string Name => "作業実績リスト_workResultList";
        public ExportWorkResult[] Body => WorkResults.ToArray();
        public bool HasHeader => true;
        public ClassMap<ExportWorkResult> ClassMap => new ExportWorkResultMap();

        public static class OperationkindCd
        {
            public static readonly string DS = "陸揚";
            public static readonly string LD = "船積";
            public static readonly string SD = "SHIFT";
            public static readonly string SL = "SHIFT";
            public static readonly string II = "搬入";
            public static readonly string EI = "搬入";
            public static readonly string CI = "搬入";
            public static readonly string IO = "搬出";
            public static readonly string EO = "搬出";
            public static readonly string CO = "搬出";
            public static readonly string VI = "搬入";
            public static readonly string PI = "搬入";
            public static readonly string VO = "搬出";
            public static readonly string PO = "搬出";
            public static readonly string RS = "荷繰り";
            public static readonly string BS = "荷繰り";
        }

        public string GetOperationKindValue(string operationKindCd, string FreightStatusId)
        {
            string operationKindValue = "";
            switch (operationKindCd)
            {
                case "DS":
                    operationKindValue = OperationkindCd.DS;
                    break;

                case "LD":
                    operationKindValue = OperationkindCd.LD;
                    break;

                case "EI":
                case "II":
                case "CI":
                    operationKindValue = OperationkindCd.EI;
                    break;

                case "EO":
                case "IO":
                case "CO":
                    operationKindValue = OperationkindCd.EO;
                    break;

                case "VI":
                    operationKindValue = OperationkindCd.VI;
                    break;

                case "VO":
                    operationKindValue = OperationkindCd.VO;
                    break;

                case "PI":
                    operationKindValue = OperationkindCd.PI;
                    break;

                case "PO":
                    operationKindValue = OperationkindCd.PO;
                    break;

                case "RS":
                    operationKindValue = OperationkindCd.RS;
                    break;

                case "BS":
                    operationKindValue = OperationkindCd.BS;
                    break;

                case "SD":
                    operationKindValue = OperationkindCd.SD;
                    break;

                case "SL":
                    operationKindValue = OperationkindCd.SL;
                    break;

                default:
                    operationKindValue = "ERR";
                    break;
            }

            var fe = FreightStatusId == "F" ? "(実)" : "(空)";

            return $"{operationKindValue}{fe}";
        }

        private string TransformLocation(string originalLocation, string containerSize)
        {
            string laneNo = "";
            string bay = "";
            string row = "";
            string tier = "";
            string location = "";

            if (originalLocation.Length == 7)
            {
                var yardLane = 2;
                var position = 0;
                laneNo = originalLocation.Substring(position, yardLane);
                position += yardLane;
                var yardBay = 2;
                bay = originalLocation.Substring(position, yardBay);
                position += yardBay;
                var yardRow = 2;
                row = originalLocation.Substring(position, yardRow);
                position += yardRow;
                var yardTier = 1;
                tier = originalLocation.Substring(position, yardTier);

                var row2 = containerSize == "40" ? (int.Parse(row) + 1).ToString("D2") : "  ";
                location = $"{laneNo}-{bay}-{row}/{row2}-{tier}";
            }

            return location;
        }

        private class ExportExcelDataSource
        {
            public CtstWorkResult WorkResult { get; set; } = null!;
            public MstContainer? Container { get; set; } = null!;
            public MsmVessel? Vessel { get; set; }
        };

        private record ContainerInfoKey
        {
            public string ContainerNo { get; set; } = null!;
            public string VesselCode { get; set; } = null!;
            public string VoyageNo { get; set; } = null!;
        }

        private MstContainer? GetResultContainerInfo(Dictionary<ContainerInfoKey, MstContainer[]> containerDictionary, CtstWorkResult workResult)
        {
            var containerNo = workResult.ContainerNo?.Trim() ?? "";
            var vesselCode = workResult.VesselId?.Trim() ?? "";
            var voyageNo = "";
            if (!string.IsNullOrWhiteSpace(workResult.DsVoyageNo))
                voyageNo = workResult.DsVoyageNo.Trim();
            else if (!string.IsNullOrWhiteSpace(workResult.LdVoyageNo))
                voyageNo = workResult.LdVoyageNo.Trim();

            var containerInfoKey = new ContainerInfoKey
            {
                ContainerNo = containerNo,
                VesselCode = vesselCode,
                VoyageNo = voyageNo,
            };
            containerDictionary.TryGetValue(containerInfoKey, out var containers);
            return containers?.FirstOrDefault();
        }

    }
}
