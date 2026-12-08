using ClosedXML.Excel;
using Microsoft.AspNetCore.Components.Forms;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS001
{
    public class Ms001ExcelReader : IMs001ExcelReader
    {
        public async ValueTask<List<FreeTimeBl>> ReadAllBl(IBrowserFile file)
        {
            if (!file.IsExcel())
                throw new FileFormatException("拡張式（.xlsx）のファイルを選択してください。");

            MemoryStream stream = new MemoryStream();
            await file.OpenReadStream().CopyToAsync(stream);
            using var workbook = new XLWorkbook(stream);

            return ReadFreeTimeBlData(workbook);
        }

        public async ValueTask<List<FreeTimeContainer>> ReadAllContainer(IBrowserFile file)
        {
            if (!file.IsExcel())
                throw new FileFormatException("拡張式（.xlsx）のファイルを選択してください。");

            MemoryStream stream = new MemoryStream();
            await file.OpenReadStream().CopyToAsync(stream);
            using var workbook = new XLWorkbook(stream);

            return ReadFreeTimeContainerData(workbook);
        }

        private static List<FreeTimeBl> ReadFreeTimeBlData(XLWorkbook workbook)
        {
            var workSheet = workbook.Worksheets.First();

            List<FreeTimeBl> _freeTimeBlDataList = new List<FreeTimeBl>();
            foreach (var row in workSheet.RowsUsed().Skip(Ms001ExcelRowsAndColumns.RowNumber))
            {
                _freeTimeBlDataList.Add(new FreeTimeBl(row.Cell(Ms001ExcelRowsAndColumns.ColumnNumber1).Value.ToString(),
                    row.Cell(Ms001ExcelRowsAndColumns.ColumnNumber2).Value.ToString(),
                    row.Cell(Ms001ExcelRowsAndColumns.ColumnNumber3).Value.ToString(),
                    row.Cell(Ms001ExcelRowsAndColumns.ColumnNumber4).Value.ToString()));
            }
            return _freeTimeBlDataList;
        }

        private static List<FreeTimeContainer> ReadFreeTimeContainerData(XLWorkbook workbook)
        {
            var workSheet = workbook.Worksheets.First();

            List<FreeTimeContainer> _freeTimeContainerDataList = new List<FreeTimeContainer>();
            foreach (var row in workSheet.RowsUsed().Skip(Ms001ExcelRowsAndColumns.RowNumber))
            {
                _freeTimeContainerDataList.Add(new FreeTimeContainer(row.Cell(Ms001ExcelRowsAndColumns.ColumnNumber1).Value.ToString(),
                    row.Cell(Ms001ExcelRowsAndColumns.ColumnNumber2).Value.ToString(),
                    row.Cell(Ms001ExcelRowsAndColumns.ColumnNumber3).Value.ToString(),
                    row.Cell(Ms001ExcelRowsAndColumns.ColumnNumber4).Value.ToString()));
            }
            return _freeTimeContainerDataList;
        }

        public async ValueTask<List<ContainerInformation>> ReadAllRemark(IBrowserFile file)
        {
            if (!file.IsExcel())
                throw new FileFormatException("拡張式（.xlsx）のファイルを選択してください。");

            MemoryStream stream = new MemoryStream();
            await file.OpenReadStream().CopyToAsync(stream);
            using var workbook = new XLWorkbook(stream);

            return ReadImportEmptyContainer(workbook);
        }

        private static List<ContainerInformation> ReadImportEmptyContainer(XLWorkbook workbook)
        {
            var workSheet = workbook.Worksheets.First();

            List<ContainerInformation> _containerInformation = new List<ContainerInformation>();
            foreach (var row in workSheet.RowsUsed().Skip(Ms001ExcelRowsAndColumns.RowNumber))
            {
                _containerInformation.Add(new ContainerInformation(row.Cell(Ms001ExcelRowsAndColumns.ColumnNumber1).Value.ToString(),
                    row.Cell(Ms001ExcelRowsAndColumns.ColumnNumber2).Value.ToString()));
            }
            return _containerInformation;
        }

        public async ValueTask<List<BlContainer>> ReadBlContainer(IBrowserFile file)
        {
            if (!file.IsExcel())
                throw new FileFormatException("拡張式（.xlsx）のファイルを選択してください。");

            MemoryStream stream = new MemoryStream();
            await file.OpenReadStream().CopyToAsync(stream);
            using var workbook = new XLWorkbook(stream);

            return ReadBlContainerData(workbook);
        }

        private static List<BlContainer> ReadBlContainerData(XLWorkbook workbook)
        {
            var workSheet = workbook.Worksheets.First();

            List<BlContainer> _blContainerDataList = new List<BlContainer>();
            foreach (var row in workSheet.RowsUsed().Skip(Ms001ExcelRowsAndColumns.RowNumber))
            {
                _blContainerDataList.Add(new BlContainer(row.Cell(Ms001ExcelRowsAndColumns.ColumnNumber1).Value.ToString(),
                    row.Cell(Ms001ExcelRowsAndColumns.ColumnNumber2).Value.ToString(),
                    row.Cell(Ms001ExcelRowsAndColumns.ColumnNumber3).Value.ToString()));
            }
            return _blContainerDataList;
        }
    }

    public class Ms001ExcelRowsAndColumns
    {
        public static readonly int RowNumber = 1;
        public static readonly int ColumnNumber1 = 1;
        public static readonly int ColumnNumber2 = 2;
        public static readonly int ColumnNumber3 = 3;
        public static readonly int ColumnNumber4 = 4;
    }

    public class FreeTimeBl
    {
        public string BlNo { get; set; }

        public int SpecialDemurrageFreeTimeDays { get; set; }

        public string FreeTimeFrom { get; set; }
        public string FreeTimeTo { get; set; }

        public FreeTimeBl(string blNo, string freeTime, string freeTimeFrom, string freeTimeTo)
        {
            if (!blNo.MatchesBlNoFormat())
                throw new InvalidDataException("「B/L No.」は半角英数字（大文字、スペースを許可）35桁以下で入力してください。");

            bool digitsOnly = freeTime.All(char.IsDigit);

            if (!digitsOnly || !freeTime.IsAlphanumeric() || Convert.ToInt32(freeTime) < 1 || Convert.ToInt32(freeTime) > 999999999)
                throw new InvalidDataException("「フリータイム」は1以上999999999以下の整数(半角)で入力してください。");

            if (string.IsNullOrWhiteSpace(freeTimeFrom))
                throw new InvalidDataException("「フリータイムFROM」が設定されていません。");

            if (string.IsNullOrWhiteSpace(freeTimeTo))
                throw new InvalidDataException("「フリータイムTO」が設定されていません。");

            DateTime freeTimeFromDt;

            if (!DateTime.TryParse(freeTimeFrom.Trim(), out freeTimeFromDt))
                throw new InvalidDataException(string.Format("フリータイムFROM[{0}]が正しくありません。", freeTimeFrom));

            DateTime freeTimeToDt;

            if (!DateTime.TryParse(freeTimeTo.Trim(), out freeTimeToDt))
                throw new InvalidDataException(string.Format("フリータイムTO[{0}]が正しくありません。", freeTimeTo));

            if (freeTimeFromDt > freeTimeToDt)
                throw new InvalidDataException(string.Format("フリータイムTO[{0}]が正しくありません。", freeTimeToDt.ToString("yyyy/MM/dd")));

            BlNo = blNo;
            SpecialDemurrageFreeTimeDays = Convert.ToInt32(freeTime);
            FreeTimeFrom = freeTimeFromDt.ToString("yyyy/MM/dd");
            FreeTimeTo = freeTimeToDt.ToString("yyyy/MM/dd");
        }
    }

    public class FreeTimeContainer
    {
        public string ContainerNo { get; set; }

        public int SpecialDemurrageFreeTimeDays { get; set; }

        public string FreeTimeFrom { get; set; }
        public string FreeTimeTo { get; set; }

        public FreeTimeContainer(string containerNo, string freeTime, string freeTimeFrom, string freeTimeTo)
        {
            if (!containerNo.MatchesContainerNoFormat())
                throw new InvalidDataException("「コンテナNO」は半角英数字(大文字)12文字以下で設定してください。");

            bool digitsOnly = freeTime.All(char.IsDigit);

            if (!digitsOnly || !freeTime.IsAlphanumeric() || Convert.ToInt32(freeTime) < 1 || Convert.ToInt32(freeTime) > 999999999)
                throw new InvalidDataException("「フリータイム」は1以上999999999以下の整数(半角)で入力してください。");

            if (string.IsNullOrWhiteSpace(freeTimeFrom))
                throw new InvalidDataException("「フリータイムFROM」が設定されていません。");

            if (string.IsNullOrWhiteSpace(freeTimeTo))
                throw new InvalidDataException("「フリータイムTO」が設定されていません。");

            DateTime freeTimeFromDt;

            if (!DateTime.TryParse(freeTimeFrom.Trim(), out freeTimeFromDt))
                throw new InvalidDataException(string.Format("フリータイムFROM[{0}]が正しくありません。", freeTimeFrom));

            DateTime freeTimeToDt;

            if (!DateTime.TryParse(freeTimeTo.Trim(), out freeTimeToDt))
                throw new InvalidDataException(string.Format("フリータイムTO[{0}]が正しくありません。", freeTimeTo));

            if (freeTimeFromDt > freeTimeToDt)
                throw new InvalidDataException(string.Format("フリータイムTO[{0}]が正しくありません。", freeTimeToDt.ToString("yyyy/MM/dd")));

            ContainerNo = containerNo;
            SpecialDemurrageFreeTimeDays = Convert.ToInt32(freeTime);
            FreeTimeFrom = freeTimeFromDt.ToString("yyyy/MM/dd");
            FreeTimeTo = freeTimeToDt.ToString("yyyy/MM/dd");
        }
    }

    public class ContainerInformation
    {
        public ContainerInformation() { }

        public string ContainerNo { get; set; } = String.Empty;
        public string Remarks { get; set; } = String.Empty;

        public ContainerInformation(string containerNo, string remarks)
        {
            ContainerNo = containerNo;
            Remarks = remarks;

        }
    }

    public class BlContainer
    {
        public BlContainer() { }

        public BlContainer(string blNo, string containerNo, string returnPlaceCd)
        {
            BlNo = blNo;
            ContainerNo = containerNo;
            ReturnPlaceCd = returnPlaceCd;
        }

        public string BlNo { get; set; }
        public string ContainerNo { get; set; }
        public string ReturnPlaceCd { get; set; }
    }
}
