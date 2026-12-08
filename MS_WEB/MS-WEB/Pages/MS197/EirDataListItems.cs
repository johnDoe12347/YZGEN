using MS_WEB.Data;

namespace MS_WEB.Pages.MS197
{
    public class EirDataListItems
    {
        public EirDataListItems() { }
        public EirDataListItems(MstEir mstEir)
        {
            EirId = mstEir.Id;
            ContainerNo = mstEir.ContainerNo;
            ContainerSize = mstEir.ContainerSize;
            ContainerType = mstEir.ContainerType;
            FreightFormCd = mstEir.FreightformCd;
            Gate = mstEir.ReceptGateArea;
            CreateDt = mstEir.CreatedDt.ToString("yyyy/MM/dd HH:mm:ss");

            if (mstEir.GateInoutDiv == 1)
                GateInOut = "IN";
            else if (mstEir.GateInoutDiv == 2)
                GateInOut = "OUT";
        }

        public int EirId { get; set; }
        public string? ContainerNo { get; set; }
        public string? ContainerSize { get; set; }
        public string? ContainerType { get; set; }
        public string? FreightFormCd { get; set; }
        public bool AsDryFlg { get; set; } = false;
        public string? Gate { get; set; }
        public string? GateInOut { get; set; }
        public string? CreateDt { get; set; }
        public bool DamageFlag { get; set; } = false;
        public string? Remarks { get; set; }
    }
}
