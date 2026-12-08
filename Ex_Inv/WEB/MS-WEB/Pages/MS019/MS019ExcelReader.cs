using ClosedXML.Excel;
using Microsoft.AspNetCore.Components.Forms;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS019
{
    public class Ms019ExcelReader : IMs019ExcelReader
    {
        public async ValueTask<List<ContainerInformation>> ReadAll(IBrowserFile file)
        {
            if (!file.IsExcel())
                throw new FileFormatException("拡張式（.xlsx）のファイルを選択してください。");

            MemoryStream stream = new MemoryStream();
            await file.OpenReadStream().CopyToAsync(stream);
            using var workbook = new XLWorkbook(stream);

            return ReadExportEmptyContainer(workbook);
        }

        private static List<ContainerInformation> ReadExportEmptyContainer(XLWorkbook workbook)
        {
            var workSheet = workbook.Worksheets.First();

            List<ContainerInformation> _containerInformation = new List<ContainerInformation>();
            foreach (var row in workSheet.RowsUsed().Skip(Ms019ExcelRowsAndColumns.RowNumber))
            {
                _containerInformation.Add(new ContainerInformation(row.Cell(Ms019ExcelRowsAndColumns.ColumnNumber1).Value.ToString(),
                    row.Cell(Ms019ExcelRowsAndColumns.ColumnNumber2).Value.ToString(),
                    row.Cell(Ms019ExcelRowsAndColumns.ColumnNumber3).Value.ToString(),
                    row.Cell(Ms019ExcelRowsAndColumns.ColumnNumber4).Value.ToString(),
                    row.Cell(Ms019ExcelRowsAndColumns.ColumnNumber5).Value.ToString()));
            }
            return _containerInformation;
        }
    }

    public class Ms019ExcelRowsAndColumns
    {
        public static readonly int RowNumber = 1;
        public static readonly int ColumnNumber1 = 1;
        public static readonly int ColumnNumber2 = 2;
        public static readonly int ColumnNumber3 = 3;
        public static readonly int ColumnNumber4 = 4;
        public static readonly int ColumnNumber5 = 5;
    }

    public class ContainerInformation
    {
        public ContainerInformation() { }

        public string ContainerNo { get; set; } = String.Empty;
        public string ContainerSize { get; set; } = String.Empty;
        public string ContainerType { get; set; } = String.Empty;
        public string? GateInDate { get; set; }
        public string? GateInTime { get; set; }

        public ContainerInformation(string containerNo, string containerSize, string containerType, string gateInDate, string gateInTime)
        {
            if (!containerNo.MatchesContainerNoFormat())
                throw new InvalidDataException("「コンテナNo.」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)14文字以下で設定してください。");

            ContainerNo = containerNo;
            ContainerSize = containerSize;
            ContainerType = containerType;

            if (string.IsNullOrWhiteSpace(gateInDate))
                if (!string.IsNullOrWhiteSpace(gateInTime))
                    throw new InvalidDataException("「搬入日時」が入力されていません。");

            DateTime? date = !string.IsNullOrWhiteSpace(gateInDate) ? DateTime.Parse(gateInDate) : null;
            DateTime? time = !string.IsNullOrWhiteSpace(gateInTime) ? DateTime.Parse(gateInTime) : null;
            GateInDate = date != null ? date.Value.ToString("yyyy/MM/dd") : "";
            if (!string.IsNullOrWhiteSpace(GateInDate))
                GateInTime = time != null ? time.Value.ToString("HH:mm:ss") : "00:00:00";
        }
    }
}
