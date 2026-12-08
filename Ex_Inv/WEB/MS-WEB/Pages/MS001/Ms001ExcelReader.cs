using ClosedXML.Excel;
using Microsoft.AspNetCore.Components.Forms;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS001
{
    public class Ms001ExcelReader : IMs001ExcelReader
    {
        public async ValueTask<List<FreeTimeBl>> ReadAll(IBrowserFile file)
        {
            if (!file.IsExcel())
                throw new FileFormatException("拡張式（.xlsx）のファイルを選択してください。");

            MemoryStream stream = new MemoryStream();
            await file.OpenReadStream().CopyToAsync(stream);
            using var workbook = new XLWorkbook(stream);

            return ReadFreeTimeBlData(workbook);
        }

        private static List<FreeTimeBl> ReadFreeTimeBlData(XLWorkbook workbook)
        {
            var workSheet = workbook.Worksheets.First();

            List<FreeTimeBl> _freeTimeBlDataList = new List<FreeTimeBl>();
            foreach (var row in workSheet.RowsUsed().Skip(Ms001ExcelRowsAndColumns.RowNumber))
            {
                _freeTimeBlDataList.Add(new FreeTimeBl(row.Cell(Ms001ExcelRowsAndColumns.ColumnNumber1).Value.ToString(), row.Cell(Ms001ExcelRowsAndColumns.ColumnNumber2).Value.ToString()));
            }
            return _freeTimeBlDataList;
        }
    }

    public class Ms001ExcelRowsAndColumns
    {
        public static readonly int RowNumber = 1;
        public static readonly int ColumnNumber1 = 1;
        public static readonly int ColumnNumber2 = 2;
    }

    public class FreeTimeBl
    {
        public string BlNo { get; set; }

        public int SpecialDemurrageFreeTimeDays { get; set; }

        public FreeTimeBl(string blNo, string freeTime)
        {
            if (!blNo.MatchBlNoFormat())
                throw new InvalidDataException("「B/L NO」は半角英数字(大文字)(記号「!\"#%&'()*+,-./:;<=>?@」を許可)35文字以下で入力してください。");

            bool digitsOnly = freeTime.All(char.IsDigit);

            if (!digitsOnly || !freeTime.IsAlphanumeric())
                throw new InvalidDataException("「フリータイム」は1以上999999999以下の整数(半角)で入力してください。");

            BlNo = blNo;
            SpecialDemurrageFreeTimeDays = Convert.ToInt32(freeTime);
        }
    }
}
