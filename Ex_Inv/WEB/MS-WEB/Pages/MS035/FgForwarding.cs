using MS_WEB.Data;

namespace MS_WEB.Pages.MS035
{
    public class FgForwarding
    {
        public FgForwarding(MstForwarding mstForwarding, FgForwardingCount forwardingIdCount)
        {
            ForwardingId = mstForwarding.ForwardingId;
            ForwardingNo = mstForwarding.ForwardingNo ?? "";
            ForwardingFrom = mstForwarding.ForwardingFrom ?? "";
            ForwardingTo = mstForwarding.ForwardingTo ?? "";
            ForwardingDate = $"{mstForwarding.ForwardingDate:yyyy/MM/dd}";
            InOrOut = mstForwarding.ForwardingDiv == 1 ? "搬入" : "搬出";
            Remarks = mstForwarding.Remarks ?? "";
            ContainerCount = forwardingIdCount == null ? 0 : forwardingIdCount.ContainerCount;
            ContainerCompletionCount = forwardingIdCount == null ? 0 : forwardingIdCount.ContainerCompletionCount;
            UpdateDt = mstForwarding.UpdateDt;
        }

        public int ForwardingId { get; set; }
        public string ForwardingNo { get; set; }
        public string InOrOut { get; set; }
        public string ForwardingFrom { get; set; }
        public string ForwardingTo { get; set; }
        public string ForwardingDate { get; set; }
        public int ContainerCount { get; set; }
        public int ContainerCompletionCount { get; set; }
        public string Remarks { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string LastUpdatedByCd { get; set; }

        public MstForwarding ConvertToMstForwarding()
        {
            return new MstForwarding
            {
                ForwardingId = this.ForwardingId,
                ForwardingNo = this.ForwardingNo,
                ForwardingFrom = this.ForwardingFrom,
                ForwardingTo = this.ForwardingTo,
                ForwardingDate = Convert.ToDateTime(this.ForwardingDate),
                UpdateDt = this.UpdateDt,
                LastUpdatedByCd = this.LastUpdatedByCd
            };
        }
    }
}
