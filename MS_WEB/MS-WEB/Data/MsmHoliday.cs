using Csv;
using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class MsmHoliday
    {
        public MsmHoliday() { }

        public MsmHoliday(ICsvLine csvLine)
        {
            if (csvLine.ColumnCount != 2)
                throw new InvalidDataException("祝日名と日付の組み合わせ以外のデータが含まれています。");

            if (!DateTime.TryParse(csvLine[0], out var date))
                throw new InvalidDataException("1列目に日付へ変換出来ないテキストが含まれています。");

            Name = csvLine[1];
            Date = date;
        }
        public string? Name { get; set; }
        public DateTime? Date { get; set; }
    }
}
