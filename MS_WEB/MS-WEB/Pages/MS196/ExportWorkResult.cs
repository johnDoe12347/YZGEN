using CsvHelper.Configuration;

namespace MS_WEB.Pages.MS196
{
    public class ExportWorkResult
    {
        public int RowNo { get; set; } = 0;
        public string ContainerNumber { get; set; } = string.Empty;
        public string ContainerSizeType { get; set; } = string.Empty;
        public string BlBookingNo { get; set; } = string.Empty;
        public string ShippingCd { get; set; } = string.Empty;
        public string OperationKind { get; set; } = string.Empty;
        public string FreightStatus { get; set; } = string.Empty;
        public string VesselShipName { get; set; } = string.Empty;
        public string VoyageNo { get; set; } = string.Empty;
        public string Line { get; set; } = string.Empty;
        public string LocationFrom { get; set; } = string.Empty;
        public string LocationTo { get; set; } = string.Empty;
        public string Cc { get; set; } = string.Empty;
        public string WorkCreationDt { get; set; } = string.Empty;
        public string CyaCyo { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
    }

    public class ExportWorkResultMap : ClassMap<ExportWorkResult>
    {
        public ExportWorkResultMap()
        {
            Map(x => x.RowNo).Index(0).Name("No.");
            Map(x => x.ContainerNumber).Index(1).Name("コンテナ番号");
            Map(x => x.ContainerSizeType).Index(2).Name("SZ/TP");
            Map(x => x.BlBookingNo).Index(3).Name("BL BOOKING");
            Map(x => x.ShippingCd).Index(4).Name("管理者");
            Map(x => x.OperationKind).Index(5).Name("作業内容");
            Map(x => x.FreightStatus).Index(6).Name("ステータス");
            Map(x => x.VesselShipName).Index(7).Name("本船");
            Map(x => x.VoyageNo).Index(8).Name("VOY");
            Map(x => x.Line).Index(9).Name("航路名");
            Map(x => x.LocationFrom).Index(10).Name("Loc From");
            Map(x => x.LocationTo).Index(11).Name("Loc To");
            Map(x => x.Cc).Index(12).Name("CC");
            Map(x => x.WorkCreationDt).Index(13).Name("作業時間");
            Map(x => x.CyaCyo).Index(14).Name("CYA CYO");
            Map(x => x.Remarks).Index(15).Name("REMARKS");
        }
    }
}
