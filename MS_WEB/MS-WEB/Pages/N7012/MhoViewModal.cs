using MS_WEB.Data;
using MS_WEB.Pages.MS043;

namespace MS_WEB.Pages.N7012
{
    public class MhoViewModel
    {
        public MhoViewModel() { }

        public MhoViewModel(InspectionDataForView inspection)
        {
            Pno = inspection.SamplePermitNo;
            Dtm = inspection.InspectionCompletionDate;
            Tim = inspection.InspectionEndDate;
            TakeOutStartDate = inspection.TakeOutStartDate;
            TakeOutEndDate = inspection.TakeOutEndDate;
            InspectionCompletionDate = inspection.InspectionCompletionDate;
            InspectionEndDt = inspection.InspectionEndDate;
            InspectionDate = inspection.InspectionDate;
            InspectionId = inspection.InspectionId;
            ContainerInfoId = inspection.ContainerInfoId;
        }

        public string? Knd { get; set; }
        public string? Pno { get; set; }
        public DateTime? SystemDateTime { get; set; } = DateTime.Now;
        public DateTime? Dtm { get; set; }
        public DateTime? Tim { get; set; }
        public DateTime? TakeOutStartDate { get; set; }
        public DateTime? TakeOutEndDate { get; set; }
        public DateTime? InspectionCompletionDate { get; set; }
        public DateTime? InspectionEndDt { get; set; }
        public DateTime? InspectionDate { get; set; }
        public int InspectionId { get; set; }
        public int ContainerInfoId { get; set; }

        public MstNaccsMho ConvertToMstNaccsMho(string operatorCd)
        {
            return new MstNaccsMho
            {
                ReqGroupId = 1,
                OperatorCd = operatorCd,
                NaccsCd = "MHO",
                Knd = Knd,
                Pno = Pno,
                Dtm = Dtm?.ToString("yyyyMMdd"),
                Tim = Tim?.ToString("HHmm"),
                LastUpdatedByCd = "MHO_UI",
                NaccsSendDt = SystemDateTime,
                CreateDt = SystemDateTime,
                UpdateDt = SystemDateTime,
                DeleteFlg = false
            };
        }

        public MstInspection ConvertToMstInspection(string operatorCd)
        {
            return new MstInspection
            {
                InspectionId = InspectionId,
                ContainerInfoId = ContainerInfoId,
                SamplePermitNo = Pno,
                TakeOutStartDate = TakeOutStartDate,
                TakeOutEndDate = TakeOutEndDate,
                InspectionCompletionDate = Dtm,
                InspectionEndDt = Tim,
                InspectionDate = InspectionDate,
                LastUpdatedByCd = operatorCd,
                CreateDt = SystemDateTime,
                UpdateDt = SystemDateTime,
                DeleteFlg = 0
            };
        }
    }
}
