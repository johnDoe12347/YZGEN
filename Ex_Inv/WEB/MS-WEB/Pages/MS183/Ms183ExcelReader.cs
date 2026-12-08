using ClosedXML.Excel;
using Microsoft.AspNetCore.Components.Forms;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS183
{
    public class Ms183ExcelReader : IMs183ExcelReader
    {
        public async ValueTask<XLWorkbook> ReadAll(string filePath)
        {
            XLWorkbook workBook = new XLWorkbook(filePath);
            return workBook;
        }

        public async ValueTask<List<ContainerInformation>> ReadAllAsync(IBrowserFile file)
        {
            if (!file.IsExcel())
                throw new FileFormatException("拡張式（.xlsx）のファイルを選択してください。");

            MemoryStream stream = new MemoryStream();
            await file.OpenReadStream().CopyToAsync(stream);
            using var workbook = new XLWorkbook(stream);

            return ReadContainers(workbook);
        }

        private static List<ContainerInformation> ReadContainers(XLWorkbook workbook)
        {
            var workSheet = workbook.Worksheets.First();

            List<ContainerInformation> _containerInformation = new List<ContainerInformation>();
            foreach (var row in workSheet.RowsUsed().Skip(Ms183ExcelRowsAndColumns.RowNumber))
            {
                _containerInformation.Add(new ContainerInformation(row.Cell(Ms183ExcelRowsAndColumns.ColumnNumber1).Value.ToString(),
                    row.Cell(Ms183ExcelRowsAndColumns.ColumnNumber2).Value.ToString(),
                    row.Cell(Ms183ExcelRowsAndColumns.ColumnNumber3).Value.ToString(),
                    row.Cell(Ms183ExcelRowsAndColumns.ColumnNumber4).Value.ToString(),
                    row.Cell(Ms183ExcelRowsAndColumns.ColumnNumber5).Value.ToString(),
                    row.Cell(Ms183ExcelRowsAndColumns.ColumnNumber6).Value.ToString()));
            }
            return _containerInformation;
        }
    }

    public class Ms183ExcelRowsAndColumns
    {
        public static readonly int ColumnNumber1 = 1;
        public static readonly int ColumnNumber2 = 2;
        public static readonly int ColumnNumber3 = 3;
        public static readonly int ColumnNumber4 = 4;
        public static readonly int ColumnNumber5 = 5;
        public static readonly int ColumnNumber6 = 6;
        public static readonly int RowNumber = 1;
    }

    public class ContainerInformation
    {
        public ContainerInformation() { }

        public string ContainerNo { get; set; } = String.Empty;
        public string ShippingCd { get; set; } = String.Empty;
        public string PermissionDsListDate { get; set; } = String.Empty;
        public string PermissionDsListNo { get; set; } = String.Empty;
        public string ReExportPeriodFrom { get; set; } = String.Empty;
        public string ReExportPeriodTo { get; set; } = String.Empty;

        public ContainerInformation(string containerNo, string shippingCd, string permitDate, string permissionNumber, string reExportPeriodFrom,
            string reExportPeriodTo)
        {
            ContainerNo = containerNo;
            ShippingCd = shippingCd;
            PermissionDsListNo = permissionNumber;

            DateTime? pDate = !string.IsNullOrWhiteSpace(permitDate) ? DateTime.Parse(permitDate) : null;
            PermissionDsListDate = pDate != null ? pDate.Value.ToString("yyyy/MM/dd") : "";

            DateTime? exportFromDate = !string.IsNullOrWhiteSpace(reExportPeriodFrom) ? DateTime.Parse(reExportPeriodFrom) : null;
            ReExportPeriodFrom = exportFromDate != null ? exportFromDate.Value.ToString("yyyy/MM/dd") : "";

            DateTime? exportToDate = !string.IsNullOrWhiteSpace(reExportPeriodTo) ? DateTime.Parse(reExportPeriodTo) : null;
            ReExportPeriodTo = exportToDate != null ? exportToDate.Value.ToString("yyyy/MM/dd") : "";
        }
    }
}
