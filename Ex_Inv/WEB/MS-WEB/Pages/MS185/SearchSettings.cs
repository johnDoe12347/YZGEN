namespace MS_WEB.Pages.MS185
{
    public class SearchSettings
    {
        public string? VendorCode { get; set; }
        public string? InvoiceId { get; set; }
        public string? InvoiceCurrency { get; set; }
        public string? PortTerminalDeport { get; set; }
        public string? VesselCode { get; set; } 
        public string? ImportVoy { get; set; }
        public string? ExportVoy { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime? PeriodFrom { get; set; }
        public DateTime? PeriodTo { get; set; }

        //[MS185:EDI用請求データ出力画面]はYANGMING社向けの請求データのみを出力するため、船社コードは“YML”固定
        public string ShippingCode => "YML";
    }
}
