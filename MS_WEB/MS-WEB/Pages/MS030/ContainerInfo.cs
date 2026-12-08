using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS030
{
    public class ContainerInfo
    {
        public int ContainerInfoId { get; set; }
        public string RequestContainerNo { get; set; }
        public int MarukanFlg { get; set; }
        public string? YardLocation { get; set; }
        public int InspectionFlg { get; set; }
        public int IcPermitFlg { get; set; }
        public int OltPermitFlg { get; set; }
        public int IcoltDiv { get; set; }
        public int DoPermitFlg { get; set; }
        public string? ForwardingNo { get; set; }
        public string? EtaDateStr { get; set; }
        public string? EtbDateStr { get; set; }
        public string? EtdDateStr { get; set; }
        public string? ApplicationDateStr { get; set; }
        public string? FreetimeToDateStr { get; set; }
        public string? FullGateOutDate { get; set; }
        public string? EmptyGateInDate { get; set; }
        public string? EmptyGateOutDate { get; set; }
        public string? FullGateInDate { get; set; }
        public int RadioSetReeferUnit { get; set; }
        public int RadioCurReeferUnit { get; set; }
        public string? FreightformCd { get; set; } = "None";

        public string ContainerNoBackgroundColor { get; set; } = DefaultColor.BackColor;
        public string GrossWeightBackgroundColor { get; set; } = DefaultColor.BackColor;
        public string Seal1BackgroundColor { get; set; } = DefaultColor.BackColor;
        public string Seal2BackgroundColor { get; set; } = DefaultColor.BackColor;
        public string Seal3BackgroundColor { get; set; } = DefaultColor.BackColor;
        public string Seal4BackgroundColor { get; set; } = DefaultColor.BackColor;
        public string Seal5BackgroundColor { get; set; } = DefaultColor.BackColor;
        public string Seal6BackgroundColor { get; set; } = DefaultColor.BackColor;
        public string Reseal1BackgroundColor { get; set; } = DefaultColor.BackColor;
        public string Reseal2BackgroundColor { get; set; } = DefaultColor.BackColor;
        public string Reseal3BackgroundColor { get; set; } = DefaultColor.BackColor;
        public string Reseal4BackgroundColor { get; set; } = DefaultColor.BackColor;
        public string Reseal5BackgroundColor { get; set; } = DefaultColor.BackColor;
        public string Reseal6BackgroundColor { get; set; } = DefaultColor.BackColor;
        public string SetReeferTempBackgroundColor { get; set; } = DefaultColor.BackColor;
        public string CurrentReeferTempBackgroundColor { get; set; } = DefaultColor.BackColor;
        public string AmountOfVentilationBackgroundColor { get; set; } = DefaultColor.BackColor;
        public string VentOpenRateBackgroundColor { get; set; } = DefaultColor.BackColor;
        public string OverTopBackgroundColor { get; set; } = DefaultColor.BackColor;
        public string OverWideLeftBackgroundColor { get; set; } = DefaultColor.BackColor;
        public string OverWideRightBackgroundColor { get; set; } = DefaultColor.BackColor;
        public string OverLengthFrontBackgroundColor { get; set; } = DefaultColor.BackColor;
        public string OverLengthAfterBackgroundColor { get; set; } = DefaultColor.BackColor;
    }
}
