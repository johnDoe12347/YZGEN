using ClosedXML.Excel;
using Microsoft.AspNetCore.Components.Forms;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS182
{
    public class Ms182ExcelReader : IMs182ExcelReader
    {
        public async ValueTask<Ms182ExcelContents> ReadAll(IBrowserFile file)
        {
            if (!file.IsExcel())
                throw new FileFormatException();

            MemoryStream stream = new MemoryStream();
            await file.OpenReadStream().CopyToAsync(stream);
            using var workbook = new XLWorkbook(stream);

            List<Container> containerList = ReadContainers(workbook);
            return new Ms182ExcelContents(containerList.ToArray());
        }

        private static List<Container> ReadContainers(XLWorkbook workbook)
        {
            var workSheet = workbook.Worksheets.First();

            List<Container> _containerInformation = new List<Container>();

            foreach (var row in workSheet.RowsUsed())
            {
                _containerInformation.Add(new Container(row.Cell(Ms182ExcelColumns.ContainerNumber).Value.ToString()));
            }

            return _containerInformation;
        }
    }

    public class Ms182ExcelContents
    {
        public Container[] Containers { get; init; }

        public Ms182ExcelContents(Container[] containers)
        {
            Containers = containers;
        }

        public Ms182ExcelContents()
        {
        }
    }

    public class Ms182ExcelColumns
    {
        public static readonly int ContainerNumber = 1;
    }

    public class Container
    {
        public String Number { get; set; }

        public Container(String number)
        {
            Number = number;
        }
    }
}
