using ClosedXML.Excel;
using Microsoft.AspNetCore.Components.Forms;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS015
{
    public class MS015ExcelReader : IMS015ExcelReader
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
            foreach (var row in workSheet.RowsUsed().Skip(Ms015ExcelRowsAndColumns.RowNumber))
            {
                _containerInformation.Add(new ContainerInformation(row.Cell(Ms015ExcelRowsAndColumns.ColumnNumber1).Value.ToString(),
                    row.Cell(Ms015ExcelRowsAndColumns.ColumnNumber2).Value.ToString()));
            }
            return _containerInformation;
        }
    }

    public class Ms015ExcelRowsAndColumns
    {
        public static readonly int RowNumber = 1;
        public static readonly int ColumnNumber1 = 1;
        public static readonly int ColumnNumber2 = 2;
    }

    public class ContainerInformation
    {
        public ContainerInformation() { }

        public string ContainerNo { get; set; } = String.Empty;
        public string Remarks { get; set; } = String.Empty;

        public ContainerInformation(string containerNo, string remarks)
        {
            if (!containerNo.MatchesContainerNoFormat())
                throw new InvalidDataException("「コンテナNO」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)14文字以下で設定してください。");

            ContainerNo = containerNo;
            Remarks = remarks;

        }
    }
}
