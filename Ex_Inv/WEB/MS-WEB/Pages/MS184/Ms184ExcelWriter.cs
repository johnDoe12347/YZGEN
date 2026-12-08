using ClosedXML.Excel;
using MS_WEB.Shared.Extensions;
using System.Globalization;

namespace MS_WEB.Pages.MS184
{
    public class Ms184ExcelWriter : IMs184ExcelWriter
    {
        CultureInfo culture = new CultureInfo("ja-JP");
        public async ValueTask<Stream> WriteAsync(List<WorkingContainer> workingContainerList)
        {
            using XLWorkbook workBook = new XLWorkbook();
            var workSheets = workBook.Worksheets.Add("ディテンション管理リスト");
            CreateHeader(workSheets);
            for (int i = 0; i < workingContainerList.Count; i++)
            {
                var workingContainer = workingContainerList[i];
                int row = i + 2;
                CreateRow(workSheets, row, workingContainer);
            }

            var stream = new MemoryStream();
            workBook.SaveAs(stream);

            return stream;
        }

        private static void CreateHeader(IXLWorksheet workSheets)
        {
            int row = 1;
            workSheets.Cell(row, Ms184ExcelColumns.BaseStatus).Value = "Base Status";
            workSheets.Cell(row, Ms184ExcelColumns.VesselCode).Value = "Vessel Code";
            workSheets.Cell(row, Ms184ExcelColumns.VesselName).Value = "Vessel Name";
            workSheets.Cell(row, Ms184ExcelColumns.VoyageNumber).Value = "Voyage No";
            workSheets.Cell(row, Ms184ExcelColumns.CallingSequence).Value = "Calling Sequence";
            workSheets.Cell(row, Ms184ExcelColumns.ActualDateOfDeparture).Value = "Actual Time of Departure";
            workSheets.Cell(row, Ms184ExcelColumns.ActualTimeOfDeparture).Value = "Actual Time of Departure(Time)";
            workSheets.Cell(row, Ms184ExcelColumns.ContainerOperator).Value = "Container Operator";
            workSheets.Cell(row, Ms184ExcelColumns.ContainerOperatorName).Value = "Container Operator Name";
            workSheets.Cell(row, Ms184ExcelColumns.BlBookingNumber).Value = "B/L No/Booking No";
            workSheets.Cell(row, Ms184ExcelColumns.ForwarderName).Value = "Forwarder Name";
            workSheets.Cell(row, Ms184ExcelColumns.ForwarderPersonName).Value = "Forwarder Person Name";
            workSheets.Cell(row, Ms184ExcelColumns.ForwarderTellNumber).Value = "Forwarder Tel No";
            workSheets.Cell(row, Ms184ExcelColumns.ContainerNumber).Value = "Container No";
            workSheets.Cell(row, Ms184ExcelColumns.ContainerSize).Value = "Container Size";
            workSheets.Cell(row, Ms184ExcelColumns.ContainerType).Value = "Container Type";
            workSheets.Cell(row, Ms184ExcelColumns.ContainerHeight).Value = "Container Height";
            workSheets.Cell(row, Ms184ExcelColumns.RhoFlag).Value = "RHO Flag";
            workSheets.Cell(row, Ms184ExcelColumns.ContainerRemarks).Value = "Container Remarks";
            workSheets.Cell(row, Ms184ExcelColumns.DischargingDate).Value = "Discharging Date";
            workSheets.Cell(row, Ms184ExcelColumns.DischargingTime).Value = "Discharging Time";
            workSheets.Cell(row, Ms184ExcelColumns.DeliveryDate).Value = "Delivery Date";
            workSheets.Cell(row, Ms184ExcelColumns.DeliveryTime).Value = "Delivery Time";
            workSheets.Cell(row, Ms184ExcelColumns.DeliveryStatus).Value = "Delivery Status";
            workSheets.Cell(row, Ms184ExcelColumns.ReceiveDate).Value = "Receive Date";
            workSheets.Cell(row, Ms184ExcelColumns.ReceiveTime).Value = "Receive Time";
            workSheets.Cell(row, Ms184ExcelColumns.ReceiveStatus).Value = "Receive Status";
            workSheets.Cell(row, Ms184ExcelColumns.StartDate).Value = "Start Date";
            workSheets.Cell(row, Ms184ExcelColumns.EndDate).Value = "End Date";
            workSheets.Cell(row, Ms184ExcelColumns.DetentionDays).Value = "Detention Days";
            workSheets.Cell(row, Ms184ExcelColumns.FreeTimeDays).Value = "FreeTime Days";
            workSheets.Cell(row, Ms184ExcelColumns.AccountDays).Value = "Account Days";

        }

        private static void CreateRow(IXLWorksheet workSheets, int row, WorkingContainer workingContainer)
        {
            workSheets.Cell(row, Ms184ExcelColumns.BaseStatus).Value = workingContainer.BaseStatus;
            workSheets.Cell(row, Ms184ExcelColumns.VesselCode).Value = workingContainer.VesselCode;
            workSheets.Cell(row, Ms184ExcelColumns.VesselName).Value = workingContainer.VesselNameJapanese;
            workSheets.Cell(row, Ms184ExcelColumns.VoyageNumber).Value
                = string.IsNullOrWhiteSpace(workingContainer.ImpVoyageNo) ? workingContainer.ImpVoyageNo : workingContainer.ExpVoyageNo;
            workSheets.Cell(row, Ms184ExcelColumns.CallingSequence).Value = 0;
            workSheets.Cell(row, Ms184ExcelColumns.ActualDateOfDeparture).Value = workingContainer.Etd?.ToString("yyyy/MM/dd");
            workSheets.Cell(row, Ms184ExcelColumns.ActualTimeOfDeparture).Value = workingContainer.Etd?.ToString("HH:mm");
            workSheets.Cell(row, Ms184ExcelColumns.ContainerOperator).Value = workingContainer.ContainerOperator;
            workSheets.Cell(row, Ms184ExcelColumns.ContainerOperatorName).Value = workingContainer.ContainerOperatorName;

            workSheets.Cell(row, Ms184ExcelColumns.ContainerNumber).Value = workingContainer.ContainerNo;
            workSheets.Cell(row, Ms184ExcelColumns.ContainerSize).Value = workingContainer.ContainerSize;
            workSheets.Cell(row, Ms184ExcelColumns.ContainerType).Value = workingContainer.ContainerType;
            workSheets.Cell(row, Ms184ExcelColumns.ContainerHeight).Value = workingContainer.ContainerHeight;

            var rho = "";
            if (workingContainer.IsReefer) rho += "R";
            if (workingContainer.IsDanger) rho += "H";
            if (workingContainer.IsOverSize) rho += "O";
            workSheets.Cell(row, Ms184ExcelColumns.RhoFlag).Value = rho;

            workSheets.Cell(row, Ms184ExcelColumns.ContainerRemarks).Value = workingContainer.ContainerRemarks;
            workSheets.Cell(row, Ms184ExcelColumns.DischargingDate).Value = workingContainer.WorkEndDateDs?.ToString("yyyy/MM/dd");
            workSheets.Cell(row, Ms184ExcelColumns.DischargingTime).Value = workingContainer.WorkEndDateDs?.ToString("HH:mm");
            workSheets.Cell(row, Ms184ExcelColumns.DeliveryDate).Value = workingContainer.WorkEndDateGo?.ToString("yyyy/MM/dd");
            workSheets.Cell(row, Ms184ExcelColumns.DeliveryTime).Value = workingContainer.WorkEndDateGo?.ToString("HH:mm");
            workSheets.Cell(row, Ms184ExcelColumns.DeliveryStatus).Value = "FC";
            workSheets.Cell(row, Ms184ExcelColumns.ReceiveDate).Value = workingContainer.WorkEndDateGi?.ToString("yyyy/MM/dd");
            workSheets.Cell(row, Ms184ExcelColumns.ReceiveTime).Value = workingContainer.WorkEndDateGi?.ToString("HH:mm");
            workSheets.Cell(row, Ms184ExcelColumns.ReceiveStatus).Value = "EA";
            workSheets.Cell(row, Ms184ExcelColumns.StartDate).Value = workingContainer.DetentionStartDate.ToString("yyyy/MM/dd");
            workSheets.Cell(row, Ms184ExcelColumns.EndDate).Value = workingContainer.DetentionEndDate.ToString("yyyy/MM/dd");
            workSheets.Cell(row, Ms184ExcelColumns.DetentionDays).Value = workingContainer.DetentionPeriod;

            if (!string.IsNullOrWhiteSpace(workingContainer.BlNo))
            {
                workSheets.Cell(row, Ms184ExcelColumns.BlBookingNumber).Value = workingContainer.BlNo;
                workSheets.Cell(row, Ms184ExcelColumns.ForwarderName).Value = workingContainer.MstBl?.ForwarderNm;
                workSheets.Cell(row, Ms184ExcelColumns.FreeTimeDays).Value = workingContainer.FreetimeDays;
                workSheets.Cell(row, Ms184ExcelColumns.AccountDays).Value = int.TryParse(workingContainer.DaysOfDetention, out int accountDays) ? accountDays : 0;
            }
        }
    }

    public class Ms184ExcelColumns
    {
        public static readonly string BaseStatus = "A";
        public static readonly string VesselCode = "B";
        public static readonly string VesselName = "C";
        public static readonly string VoyageNumber = "D";
        public static readonly string CallingSequence = "E";
        public static readonly string ActualDateOfDeparture = "F";
        public static readonly string ActualTimeOfDeparture = "G";
        public static readonly string ContainerOperator = "H";
        public static readonly string ContainerOperatorName = "I";
        public static readonly string BlBookingNumber = "J";
        public static readonly string ForwarderName = "K";
        public static readonly string ForwarderPersonName = "L";
        public static readonly string ForwarderTellNumber = "M";
        public static readonly string ContainerNumber = "N";
        public static readonly string ContainerSize = "O";
        public static readonly string ContainerType = "P";
        public static readonly string ContainerHeight = "Q";
        public static readonly string RhoFlag = "R";
        public static readonly string ContainerRemarks = "S";
        public static readonly string DischargingDate = "T";
        public static readonly string DischargingTime = "U";
        public static readonly string DeliveryDate = "V";
        public static readonly string DeliveryTime = "W";
        public static readonly string DeliveryStatus = "X";
        public static readonly string ReceiveDate = "Y";
        public static readonly string ReceiveTime = "Z";
        public static readonly string ReceiveStatus = "AA";
        public static readonly string StartDate = "AB";
        public static readonly string EndDate = "AC";
        public static readonly string DetentionDays = "AD";
        public static readonly string FreeTimeDays = "AE";
        public static readonly string AccountDays = "AF";
    }
}
