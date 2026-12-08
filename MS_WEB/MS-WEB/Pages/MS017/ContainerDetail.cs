namespace MS_WEB.Pages.MS017
{
    public class ContainerDetail
    {
        public bool Editing { get; set; } = false;
        public bool? IsVan => VanFlg.GetValueOrDefault() == 1;
        public bool? IsReffer => RefFlg.GetValueOrDefault() == 1;
        public bool? IsDanger => DangerFlg.GetValueOrDefault() == 1;
        public bool? IsDry => AsDryFlg.GetValueOrDefault() == 1;
        public bool? IsOverSize => OverSizeFlg.GetValueOrDefault() == 1;
        public bool? IsPreCool => Precool.GetValueOrDefault() == 1;
        public string ContainerSize { get; set; } = string.Empty;
        public string ContainerType { get; set; } = string.Empty;
        public string ContainerHeight { get; set; } = string.Empty;
        public string? ContainerNo { get; set; }
        public string? PickupPlaceNm { get; set; }
        public string? CarrierJp { get; set; }
        public string? Movement { get; set; }
        public string? ReturnPlaceNm { get; set; }
        public string? RankCd { get; set; }
        public string? SpecialRemarksCd { get; set; }
        public string? PickupPlaceCd { get; set; }
        public string? ReturnPlaceCd { get; set; }
        public string? DangerImdg1 { get; set; }
        public string? DangerImdg2 { get; set; }
        public string? DangerImdg3 { get; set; }
        public string? DangerImdg4 { get; set; }
        public string? DangerImdg5 { get; set; }
        public string? DangerImdg6 { get; set; }
        public string? DangerImdg7 { get; set; }
        public string? DangerImdg8 { get; set; }
        public string? DangerImdg9 { get; set; }
        public string? DangerImdg10 { get; set; }
        public string? DangerUn1 { get; set; }
        public string? DangerUn2 { get; set; }
        public string? DangerUn3 { get; set; }
        public string? DangerUn4 { get; set; }
        public string? DangerUn5 { get; set; }
        public string? DangerUn6 { get; set; }
        public string? DangerUn7 { get; set; }
        public string? DangerUn8 { get; set; }
        public string? DangerUn9 { get; set; }
        public string? DangerUn10 { get; set; }
        public string? Remarks { get; set; }
        public string? SetReeferTemp { get; set; }
        public int? VentilatorOpeningDiv { get; set; }
        public string? AmountOfVentilation { get; set; }
        public string? FreightformCd { get; set; }
        public string? GateInDateTime => GateInDate.HasValue && GateInTime.HasValue ? GateInDate.Value.ToString("yyyy/MM/dd") + " " + GateInTime.Value.ToString("HH:mm:ss") : null;
        public int? VanFlg { get; set; }
        public int? DangerFlg =>
            string.IsNullOrWhiteSpace(DangerImdg1) && string.IsNullOrWhiteSpace(DangerImdg2) && string.IsNullOrWhiteSpace(DangerImdg3) && string.IsNullOrWhiteSpace(DangerImdg4) && string.IsNullOrWhiteSpace(DangerImdg5) && string.IsNullOrWhiteSpace(DangerImdg6) && string.IsNullOrWhiteSpace(DangerImdg7) && string.IsNullOrWhiteSpace(DangerImdg8) && string.IsNullOrWhiteSpace(DangerImdg9) && string.IsNullOrWhiteSpace(DangerImdg10)
            && string.IsNullOrWhiteSpace(DangerUn1) && string.IsNullOrWhiteSpace(DangerUn2) && string.IsNullOrWhiteSpace(DangerUn3) && string.IsNullOrWhiteSpace(DangerUn4) && string.IsNullOrWhiteSpace(DangerUn5) && string.IsNullOrWhiteSpace(DangerUn6) && string.IsNullOrWhiteSpace(DangerUn6) && string.IsNullOrWhiteSpace(DangerUn7) && string.IsNullOrWhiteSpace(DangerUn8) && string.IsNullOrWhiteSpace(DangerUn9) && string.IsNullOrWhiteSpace(DangerUn10)
            ? 0 : 1;
        public int? RefFlg => string.IsNullOrWhiteSpace(SetReeferTemp) ? 0 : 1;
        public int? Precool { get; set; }
        public int? AsDryFlg { get; set; }
        public int? OverSizeFlg => ((OverTop == null || OverTop == 0)
            && (OverLengthFront == null || OverLengthFront == 0) && (OverLengthAfter == null || OverLengthAfter == 0)
            && (OverWideLeft == null || OverWideLeft == 0) && (OverWideRight == null || OverWideRight == 0))
            ? 0 : 1;
        public int? VentOpenRate { get; set; }
        public int ContainerInfoId { get; set; }
        public int? SetReeferUnit { get; set; }
        public int? OverTop { get; set; }
        public int? OverLengthFront { get; set; }
        public int? OverLengthAfter { get; set; }
        public int? OverWideLeft { get; set; }
        public int StowReqCd { get; set; }
        public string StowReqName { get; set; } = string.Empty;
        public int? OverWideRight { get; set; }
        public decimal? GrossWeight { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public DateTime? GateInDate { get; set; }
        public DateTime? GateInTime { get; set; }
        public DateTime? PickDt { get; set; }
        public DateTime? PreEmplacementDate { get; set; }
        public string? YardLocation { get; set; }
        public string? VanInSeq { get; set; }
        public int? VanInSeqNumber => int.TryParse(VanInSeq, out var n) ? n : (int?)null;
    }
}
