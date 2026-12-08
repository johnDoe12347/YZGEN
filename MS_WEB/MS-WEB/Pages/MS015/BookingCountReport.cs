namespace MS_WEB.Pages.MS015
{
    public class BookingCountReport
    {
        public BookingCountReport() { }

        public BookingCountReport(string podData, List<BookingCountReportForShippingCd> bookingCountReportListForShippingCd)
        {
            POD = podData;
            BookingCountReportForShippingCdList = bookingCountReportListForShippingCd;
        }

        public string POD { get; set; }
        public List<BookingCountReportForShippingCd> BookingCountReportForShippingCdList { get; set; }
    }

    public class BookingCountReportForShippingCd
    {
        public BookingCountReportForShippingCd(string pod, string shippingCd, List<BookingCountReportForContainer> bookingCountReportForFull, List<BookingCountReportForContainer> bookingCountReportForEmpty)
        {
            POD = pod;
            ShippingCd = shippingCd;
            BookingCountReportForFullList = bookingCountReportForFull;
            BookingCountReportForEmptyList = bookingCountReportForEmpty;
        }

        public string POD { get; set; }
        public string ShippingCd { get; set; }
        public List<BookingCountReportForContainer> BookingCountReportForFullList { get; set; }
        public List<BookingCountReportForContainer> BookingCountReportForEmptyList { get; set; }
    }

    public class BookingCountReportForContainer
    {
        private static string[] ContainerTypes20 = { "FR", "GP", "HG", "OQ", "OT", "RF", "TK" };
        private static string[] ContainerTypes40 = { "FR", "GP", "HC", "HG", "OQ", "OT", "RF", "RQ", "TK" };

        internal BookingCountReportForContainer(List<BookingContainerListItem> containerDataListForFull, string freightFormCd, string? grossWeight)
        {
            foreach (var container in containerDataListForFull)
            {
                #region // 20 FT
                switch (container.ContainerSize + "_" + container.ContainerType)
                {
                    case "20_FR":
                        FR_20 += 1;
                        break;

                    case "20_GP":
                        GP_20 += 1;
                        break;

                    case "20_HG":
                        HG_20 += 1;
                        break;

                    case "20_OQ":
                        OQ_20 += 1;
                        break;

                    case "20_OT":
                        OT_20 += 1;
                        break;

                    case "20_RF":
                        REF_20 += 1;
                        break;

                    case "20_TK":
                        TK_20 += 1;
                        break;

                    default:
                        if (container.ContainerSize == "20" && !ContainerTypes20.Contains(container.ContainerType))
                            XX_20 += 1;
                        break;
                }

                if (container.ContainerSize == "20" && container.IsDangerous.GetValueOrDefault() == true)
                    DG_20 += 1;

                if (container.ContainerSize == "20" && container.OverSizeFlg.GetValueOrDefault() == 1)
                    OOG_20 += 1;

                Total_20 = FR_20 + GP_20 + HG_20 + OQ_20 + OT_20 + REF_20 + TK_20 + XX_20;
                #endregion

                #region // 40 FT
                switch (container.ContainerSize + "_" + container.ContainerType)
                {
                    case "40_FR":
                        FR_40 += 1;
                        break;

                    case "40_GP":
                        GP_40 += 1;
                        break;

                    case "40_HC":
                        HC_40 += 1;
                        break;

                    case "40_HG":
                        HG_40 += 1;
                        break;

                    case "40_OQ":
                        OQ_40 += 1;
                        break;

                    case "40_OT":
                        OT_40 += 1;
                        break;

                    case "40_RF":
                        REF_40 += 1;
                        break;

                    case "40_RQ":
                        RQ_40 += 1;
                        break;

                    case "40_TK":
                        TK_40 += 1;
                        break;

                    default:
                        if (container.ContainerSize == "40" && !ContainerTypes40.Contains(container.ContainerType))
                            XX_40 += 1;
                        break;
                }

                if (container.ContainerSize == "40" && container.IsDangerous.GetValueOrDefault() == true)
                    DG_40 += 1;

                if (container.ContainerSize == "40" && container.OverSizeFlg.GetValueOrDefault() == 1)
                    OOG_40 += 1;

                Total_40 = FR_40 + GP_40 + HC_40 + HG_40 + OQ_40 + OT_40 + REF_40 + RQ_40 + TK_40 + XX_40;
                #endregion
            }

            FreightFormCd = freightFormCd;
            GrossWeight = grossWeight;
        }

        #region
        public string FreightFormCd { get; set; }
        public int FR_20 { get; set; }
        public int GP_20 { get; set; }
        public int HG_20 { get; set; }
        public int OQ_20 { get; set; }
        public int OT_20 { get; set; }
        public int REF_20 { get; set; }
        public int TK_20 { get; set; }
        public int XX_20 { get; set; }
        public int DG_20 { get; set; }
        public int OOG_20 { get; set; }
        public int Total_20 { get; set; }
        public int FR_40 { get; set; }
        public int GP_40 { get; set; }
        public int HC_40 { get; set; }
        public int HG_40 { get; set; }
        public int OQ_40 { get; set; }
        public int OT_40 { get; set; }
        public int REF_40 { get; set; }
        public int RQ_40 { get; set; }
        public int TK_40 { get; set; }
        public int XX_40 { get; set; }
        public int DG_40 { get; set; }
        public int OOG_40 { get; set; }
        public int Total_40 { get; set; }
        public string? GrossWeight { get; set; }

        #endregion
    }
}
