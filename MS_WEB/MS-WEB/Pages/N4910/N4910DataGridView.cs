using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.N4910
{
    public class N4910DataGridView
    {
        public string OperatorCd { get; set; }
        public string Rno1 { get; set; }
        public DateTime? Ard1 { get; set; }
        public string Arh1 { get; set; }
        public string? Arw1 { get; set; }
        public string? Acc1 { get; set; }
        public string? Rno2 { get; set; }
        public DateTime? Ard2 { get; set; }
        public string? Arh2 { get; set; }
        public string? Arw2 { get; set; }
        public string? Acc2 { get; set; }
        public string? Rno3 { get; set; }
        public DateTime? Ard3 { get; set; }
        public string? Arh3 { get; set; }
        public string? Arw3 { get; set; }
        public string? Acc3 { get; set; }
        public string? Rno4 { get; set; }
        public DateTime? Ard4 { get; set; }
        public string? Arh4 { get; set; }
        public string? Arw4 { get; set; }
        public string? Acc4 { get; set; }
        public string? Rno5 { get; set; }
        public DateTime? Ard5 { get; set; }
        public string? Arh5 { get; set; }
        public string? Arw5 { get; set; }
        public string? Acc5 { get; set; }

        public MstNaccsDca ConvertToMstNaccsDca()
        {
            return new MstNaccsDca
            {
                ReqGroupId = 1,
                OperatorCd = this.OperatorCd,
                NaccsCd = "DCA",
                Rno1 = this.Rno1,
                Rno2 = string.IsNullOrEmpty(this.Rno2) ? null : this.Rno2,
                Rno3 = string.IsNullOrEmpty(this.Rno3) ? null : this.Rno3,
                Rno4 = string.IsNullOrEmpty(this.Rno4) ? null : this.Rno4,
                Rno5 = string.IsNullOrEmpty(this.Rno5) ? null : this.Rno5,
                Ard1 = this.Ard1.ToString("yyyyMMdd"),
                Ard2 = string.IsNullOrEmpty(this.Ard2.ToString()) ? null : this.Ard2.ToString("yyyyMMdd"),
                Ard3 = string.IsNullOrEmpty(this.Ard3.ToString()) ? null : this.Ard3.ToString("yyyyMMdd"),
                Ard4 = string.IsNullOrEmpty(this.Ard4.ToString()) ? null : this.Ard4.ToString("yyyyMMdd"),
                Ard5 = string.IsNullOrEmpty(this.Ard5.ToString()) ? null : this.Ard5.ToString("yyyyMMdd"),
                Arh1 = this.Arh1,
                Arh2 = string.IsNullOrEmpty(this.Arh2) ? null : this.Arh2,
                Arh3 = string.IsNullOrEmpty(this.Arh3) ? null : this.Arh3,
                Arh4 = string.IsNullOrEmpty(this.Arh4) ? null : this.Arh4,
                Arh5 = string.IsNullOrEmpty(this.Arh5) ? null : this.Arh5,
                Arw1 = string.IsNullOrEmpty(this.Arw1) ? null : this.Arw1,
                Arw2 = string.IsNullOrEmpty(this.Arw2) ? null : this.Arw2,
                Arw3 = string.IsNullOrEmpty(this.Arw3) ? null : this.Arw3,
                Arw4 = string.IsNullOrEmpty(this.Arw4) ? null : this.Arw4,
                Arw5 = string.IsNullOrEmpty(this.Arw5) ? null : this.Arw5,
                Acc1 = string.IsNullOrEmpty(this.Acc1) ? null : this.Acc1,
                Acc2 = string.IsNullOrEmpty(this.Acc2) ? null : this.Acc2,
                Acc3 = string.IsNullOrEmpty(this.Acc3) ? null : this.Acc3,
                Acc4 = string.IsNullOrEmpty(this.Acc4) ? null : this.Acc4,
                Acc5 = string.IsNullOrEmpty(this.Acc5) ? null : this.Acc5,
                NaccsSendDt = DateTime.Now,
                LastUpdatedByCd = "DCA_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };
        }
    }
}
