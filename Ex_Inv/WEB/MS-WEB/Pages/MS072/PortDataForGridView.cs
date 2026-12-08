using MS_WEB.Data;

namespace MS_WEB.Pages.MS072
{
    public class PortDataForGridView
    {
        public PortDataForGridView(MsmPort port)
        {
            PortCd = port.PortCd;
            PortNm = port.PortNm;
            UnLocode = port.UnLocode;
            BackColor = port.BackColor;
            TextColor = port.TextColor;
            IsSetAsPortOfCall = port.PortOfCallFlg.GetValueOrDefault() == 1;
            DeleteFlg = port.DeleteFlg;
            TextWithBackgroundColor = "Text";
        }

        public PortDataForGridView() { }

        public string PortCd { get; set; } = "";
        public string? PortNm { get; set; }
        public string? UnLocode { get; set; }
        public string? BackColor { get; set; }
        public string? TextColor { get; set; }
        public bool IsSetAsPortOfCall { get; set; } = false;
        public int? DeleteFlg { get; set; } = 0;
        public string TextWithBackgroundColor { get; set; }

        public PortDataForGridView Clone()
        {
            return new PortDataForGridView
            {
                PortCd = this.PortCd,
                PortNm = this.PortNm,
                UnLocode = this.UnLocode,
                BackColor = this.BackColor,
                TextColor = this.TextColor,
                IsSetAsPortOfCall = this.IsSetAsPortOfCall,
                DeleteFlg = this.DeleteFlg
            };
        }

        public MsmPort ConvertToMsmPort(string userName)
        {
            return new MsmPort
            {
                PortCd = this.PortCd,
                PortNm = this.PortNm,
                UnLocode = this.UnLocode,
                BackColor = this.BackColor,
                TextColor = this.TextColor,
                PortOfCallFlg = this.IsSetAsPortOfCall == true ? 1 : 0,
                DeleteFlg = this.DeleteFlg,
                LastUpdatedByCd = userName
            };
        }
    }
}
