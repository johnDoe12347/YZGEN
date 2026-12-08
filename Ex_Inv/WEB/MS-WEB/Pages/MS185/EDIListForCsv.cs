using MS_WEB.Data;

namespace MS_WEB.Pages.MS185
{
    public class EDIListForCsv
    {
        public string VendorCd { get; set; } = null!;
        public string InvoiceId { get; set; } = null!;
        public string InvoiceDate { get; set; } = null!;
        public string DueDate { get; set; } = null!;
        public string InvoiceCurrency { get; set; } = null!;
        public string InvoiceTotalAmount { get; set; } = null!;
        public string CostCode { get; set; } = null!;
        public string CostDescription { get; set; } = null!;
        public string PortTerminalDeport { get; set; } = null!;
        public string PlaceTo { get; set; } = null!;
        public string WorkingDateGateIn { get; set; } = null!;
        public string GateOut { get; set; } = null!;
        public string FreeDay { get; set; } = null!;
        public string Quantity { get; set; } = null!;
        public string UnitPrice { get; set; } = null!;
        public string ContainerNo { get; set; } = null!;
        public string ContainerSize { get; set; } = null!;
        public string ContainerType { get; set; } = null!;
        public string FullEmpty { get; set; } = null!;
        public string OW { get; set; } = null!;
        public string DG { get; set; } = null!;
        public string InvoiceVoyage { get; set; } = null!;

        public EDIListForCsv() { }

        public EDIListForCsv(
            SearchSettings _searchSettings,
            MstContainer container,
            YotWorkResult? gateInWorkResult,
            YotWorkResult? gateOutWorkResult,
            MsmDetensionSetting? msmDetensionSettings,
            MsmEdicost? msmEdicost,
            int quantity,
            string invoiceVoyage)
        {
            VendorCd = _searchSettings.VendorCode ?? "";
            InvoiceId = _searchSettings.InvoiceId ?? "";
            InvoiceDate = _searchSettings.InvoiceDate?.ToString("yyyyMMdd") ?? "";
            //空文字でOK
            DueDate = "";
            InvoiceCurrency = _searchSettings.InvoiceCurrency ?? "";
            InvoiceTotalAmount = "0";
            CostCode = msmEdicost?.CostCode ?? "";
            CostDescription = msmEdicost?.Description ?? "";
            PortTerminalDeport = _searchSettings.PortTerminalDeport ?? "";
            //空文字でOK
            PlaceTo = "";
            //搬入作業の完了日
            WorkingDateGateIn = gateInWorkResult?.WorkEndDt?.ToString("yyyyMMdd") ?? "";
            //搬出作業の完了日
            GateOut = gateOutWorkResult?.WorkEndDt?.ToString("yyyyMMdd") ?? "";
            FreeDay = msmDetensionSettings?.NumberOfFreetimeDays.ToString() ?? "";
            Quantity = quantity < 0 ? "0" : quantity.ToString();
            UnitPrice = msmEdicost?.Price?.ToString() ?? "0";
            ContainerNo = container.ContainerNo ?? "";
            ContainerSize = container.ContainerSize ?? "";
            ContainerType = container.ContainerType ?? "";

            if (gateInWorkResult != null)
                FullEmpty = SetFullEmpty(gateInWorkResult.FreightformCd);
            else if (gateOutWorkResult != null)
                FullEmpty = SetFullEmpty(gateOutWorkResult.FreightformCd);

            //OverWideLeftもしくは、OverWideRightが0より大きい場合は固定値"Y"
            OW = container.OverWideLeft > 0 || container.OverWideRight > 0 ? "Y" : "";
            //DangerFlg＝trueの場合は固定値"Y"
            DG = container.DangerFlg == 1 ? "Y" : "";
            InvoiceVoyage = invoiceVoyage;
        }

        private string SetFullEmpty(string? freightformCd)
        {
            var fullEmpty = "";

            if (freightformCd == "F")
                fullEmpty = "Full";
            else if (freightformCd == "E")
                fullEmpty = "Empty";

            return fullEmpty;
        }
    }
}
