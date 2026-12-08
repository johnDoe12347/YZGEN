using MS_WEB.Data;

namespace MS_WEB.Pages.MS173
{
    public class NaccsEdiDataForGridView
    {
        public NaccsEdiDataForGridView(MstNacc naccs)
        {
            NaccsId = naccs.NaccsId;
            NaccsType = naccs.NaccsType;
            NaccsSendFile = naccs.NaccsSendFile;
            NaccsReceiveFile = naccs.NaccsReceiveFile;
            ProcessTime = naccs.ProcessTime;
            Message = naccs.Message;
            NaccsErrorCd = naccs.NaccsErrorCd;
            UpdateDt = naccs.UpdateDt;
        }

        public NaccsEdiDataForGridView(MstEdiMonitor ediMonitor)
        {
            NaccsId = ediMonitor.MessegeId;
            NaccsTypeName = ediMonitor.EdiType;
            NaccsSendFile = ediMonitor.SendFile;
            NaccsReceiveFile = ediMonitor.ReceiveFile;
            ProcessTime = ediMonitor.ProcessTime;
            Message = ediMonitor.Message;
            NaccsErrorCd = Convert.ToUInt32(ediMonitor?.Error).ToString();
            UpdateDt = ediMonitor.UpdateDt;
            LastUpdatedByCd = ediMonitor.LastUpdatedByCd;
        }

        public int NaccsId { get; set; }
        public int? NaccsType { get; set; }
        public string? NaccsTypeName { get; set; }
        public string? NaccsSendFile { get; set; }
        public string? NaccsReceiveFile { get; set; }
        public DateTime? ProcessTime { get; set; }
        public string? Message { get; set; }
        public string? NaccsErrorCd { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string? LastUpdatedByCd { get; set; }
    }
}
