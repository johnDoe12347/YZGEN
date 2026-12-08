namespace MS_WEB.Pages.MS019
{
    public class ContainerDetail
    {
        public bool Editing { get; set; } = false;
        public string ContainerSize { get; set; } = String.Empty;
        public string ContainerType { get; set; } = String.Empty;
        public string? ContainerNo { get; set; }
        public int? VanFlg { get; set; }
        public string? RankCd { get; set; }
        public string? SpecialRemarksCd { get; set; }
        public int? DangerFlg =>
            string.IsNullOrWhiteSpace(DangerImdg1) && string.IsNullOrWhiteSpace(DangerImdg2) && string.IsNullOrWhiteSpace(DangerImdg3) && string.IsNullOrWhiteSpace(DangerImdg4) && string.IsNullOrWhiteSpace(DangerImdg5)
            && string.IsNullOrWhiteSpace(DangerUn1) && string.IsNullOrWhiteSpace(DangerUn2) && string.IsNullOrWhiteSpace(DangerUn3) && string.IsNullOrWhiteSpace(DangerUn4) && string.IsNullOrWhiteSpace(DangerUn5)
            ? 0 : 1;
        public int? RefFlg => string.IsNullOrWhiteSpace(CurrentReeferTemp) ? 0 : 1;
        public int? Precool { get; set; }
        public int? AsDryFlg { get; set; }
        public int? OverSizeFlg => ((OverTop == null || OverTop == 0)
            && (OverLengthFront == null || OverLengthFront == 0) && (OverLengthAfter == null || OverLengthAfter == 0)
            && (OverWideLeft == null || OverWideLeft == 0) && (OverWideRight == null || OverWideRight == 0))
            ? 0 : 1;
        public DateTime? PickDt { get; set; }
        public string? PickupPlaceNm { get; set; }
        public string? CarrierJp { get; set; }
        public string? Movement { get; set; }
        public string? ReturnPlaceNm { get; set; }
        public DateTime? PreEmplacementDate { get; set; }
        public int? VentOpenRate { get; set; }
        public string? AmountOfVentilation { get; set; }
        public int ContainerInfoId { get; set; }
        public string? PickupPlaceCd { get; set; }
        public string? ReturnPlaceCd { get; set; }
        public string? DangerImdg1 { get; set; }
        public string? DangerImdg2 { get; set; }
        public string? DangerImdg3 { get; set; }
        public string? DangerImdg4 { get; set; }
        public string? DangerImdg5 { get; set; }
        public string? DangerUn1 { get; set; }
        public string? DangerUn2 { get; set; }
        public string? DangerUn3 { get; set; }
        public string? DangerUn4 { get; set; }
        public string? DangerUn5 { get; set; }
        public string? CurrentReeferTemp { get; set; }
        public int? CurrentReeferUnit { get; set; }
        public int? OverTop { get; set; }
        public int? OverLengthFront { get; set; }
        public int? OverLengthAfter { get; set; }
        public int? OverWideLeft { get; set; }
        public int? OverWideRight { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public decimal? GrossWeight { get; set; }
        public DateTime? GateInDate { get; set; }
        public DateTime? GateInTime { get; set; }
        public bool? IsVan => VanFlg.GetValueOrDefault() == 1;
        public bool? IsReffer => RefFlg.GetValueOrDefault() == 1;
        public bool? IsDanger => DangerFlg.GetValueOrDefault() == 1;
        public bool? IsDry => AsDryFlg.GetValueOrDefault() == 1;
        public bool? IsOverSize => OverSizeFlg.GetValueOrDefault() == 1;
        public bool? IsPreCool => Precool.GetValueOrDefault() == 1;
        public string? GateInDateTime
        {
            get
            {
                return GateInDate.HasValue && GateInTime.HasValue
                    ? GateInDate.Value.ToString("yyyy/MM/dd") + " " + GateInTime.Value.ToString("HH:mm:ss")
                    : null;
            }
        }
    }
}
