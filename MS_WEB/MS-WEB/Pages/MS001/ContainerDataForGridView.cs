using MS_WEB.Data;
using MS_WEB.Data.Cts;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS001
{
    public class ContainerDataForGridView
    {
        public ContainerDataForGridView() { }
        public ContainerDataForGridView(
            MstContainer container,
            MstPermission? permission,
            MstBl bl,
            MsmShippingLine shippingLine,
            string yardLocation,
            CtstWorkResult workResult,
            MstInspection? inspection,
            MstNacc nacc,
            User user)
        {
            BlId = bl.BlId;
            BlNo = bl.BlNo;
            ContainerInfoId = container.ContainerInfoId;
            ShippingCd = container.ShippingCd ?? "";
            ContainerNo = container.ContainerNo;
            ContainerSize = container.ContainerSize;
            ContainerType = container.ContainerType;
            ContainerHeight = container.ContainerHeight;
            FreightformCd = container.FreightformCd;
            ListNo = container.ListNo?.Length > 3 ? container.ListNo?.Substring(0, 3) : container.ListNo;
            if (user.IsOperationCenter() || user.IsGateCenter())
                DeliveryNo = string.IsNullOrWhiteSpace(container.DeliveryNo) ? "" : "***";
            else
                DeliveryNo = container.DeliveryNo;

            YardLocation = permission?.GateOutDate == null && workResult?.VehicleWorkEndToDt == null ? yardLocation : "";
            Seal1 = container.Seal1;
            Seal2 = container.Seal2;
            Seal3 = container.Seal3;
            Seal4 = container.Seal4;
            Seal5 = container.Seal5;
            Seal6 = container.Seal6;
            EmplacementEntryDate = permission?.EmplacementEntryDate?.ToString("yyyy/MM/dd") ?? "";
            FreetimeTo = permission?.FreetimeTo?.ToString("MM/dd") ?? "";
            PlaceOfArrivalNM = container.PlaceOfArrivalNm;
            GateOutPlanDate = permission?.GateOutPlanDate?.ToString("yyyy/MM/dd") ?? "";
            GateOutDate = FindGateOutDate(permission, workResult);
            ManagementFlg = container.ManagementFlg.GetValueOrDefault() == 1;
            ReturnPreplace = container.ReturnPreplace;
            InspectionFlg = inspection != null ? true : false;
            DangerFlg = container.DangerFlg.GetValueOrDefault() == 1;
            RefFlg = container.RefFlg.GetValueOrDefault() == 1;
            CurrentReeferTemp = container.CurrentReeferTemp.AddUnitTemp(container.CurrentReeferUnit);
            SetReeferTemp = container.SetReeferTemp.AddUnitTemp(container.SetReeferUnit);
            SetReeferTempUnit = FindSetReeferTempUnit(container);
            Ventilation = container.AmountOfVentilation ?? container.VentilatorOpeningDiv?.ToString();
            AmountOfVentilation = container.AmountOfVentilation;
            GrossWeight = container.GrossWeight;
            TextColorShip = shippingLine?.TextColor ?? "";
            BackColorShip = shippingLine?.BackColor ?? "";
            Pol = container.Pol;
            AsDryFlg = container?.AsDryFlg.GetValueOrDefault();
            OverSizeFlg = container?.OverSizeFlg.GetValueOrDefault();
            DangerImdg1 = container?.DangerImdg1;
            DangerImdg2 = container?.DangerImdg2;
            DangerImdg3 = container?.DangerImdg3;
            DangerImdg4 = container?.DangerImdg4;
            DangerImdg5 = container?.DangerImdg5;
            DangerUn1 = container?.DangerUn1;
            DangerUn2 = container?.DangerUn2;
            DangerUn3 = container?.DangerUn3;
            DangerUn4 = container?.DangerUn4;
            DangerUn5 = container?.DangerUn5;
            Remarks = container?.Remarks;

            GateOutReceptDate = permission?.GateOutReceptDate?.ToString("yyyy/MM/dd");
            ForwarderCd = bl.ForwarderCd;
            ConsigneeNm = bl.ConsigneeNm;
            CommodityNmJpn = bl.CommodityNmJpn;
            Quantity = bl.Quantity;
            IndvdQuantity = bl.Quantity;
            FinalDestionationCd = bl.FinalDestinationCd;
            NaccsCd = container?.NaccsCd;
            NaccsProcessFlg = container?.NaccsProcessFlg;
            TerminalEntryDate = container?.TerminalEntryDate?.ToString("yyyy/MM/dd");

            DsListNo = permission?.DsListNo;
            DsListDate = permission?.DsListDate?.ToString("yyyy/MM/dd");

            IcoltFlg = permission?.IcoltDiv.GetValueOrDefault() == 1;
            if (permission?.IcoltDiv.GetValueOrDefault() == 0)
            {
                IcPermissionNo = permission?.IcoltPermissionNo;
                IcPermissionDate = permission?.IcoltPermissionDate?.ToString("yyyy/MM/dd");
            }
            else if (permission?.IcoltDiv.GetValueOrDefault() == 1)
            {
                OltPermissionNo = permission?.IcoltPermissionNo;
                IcoltPeriodTo = permission?.IcoltPeriodTo?.ToString("yyyy/MM/dd");
                OltPermissionDate = permission?.IcoltPermissionDate?.ToString("yyyy/MM/dd");
                IcoltPeriodFrom = permission?.IcoltPeriodFrom?.ToString("yyyy/MM/dd");
            }

            DoFlg = permission?.DoPermitFlg.GetValueOrDefault() == 1;
            GateInReceptDate = permission?.GateInReceptDate?.ToString("yyyy/MM/dd");
            FreetimeFrom = permission?.FreetimeFrom?.ToString("yyyy/MM/dd");

            Inspection = $"{inspection?.InspectionNm}  {inspection?.InspectionDate?.ToString("yyyy/MM/dd")}";
            NaccsErrorCd = nacc?.NaccsErrorCd;

            DisplayFreeTimePeriod = permission?.DemurrageTo ?? permission?.FreetimeTo;
            FreeTimeOverDays = Math.Max(0, (DateTime.Today - DisplayFreeTimePeriod)?.Days ?? 0);
            CollectsDemurrage = permission?.DemurrageRecycleFlg == 1;
            DemurragePeriod = Math.Max(0, (permission?.DemurrageTo - permission?.DemurrageFrom)?.Days ?? 0);
            Dm = GetDemurrageDays();
        }

        private string? FindSetReeferTempUnit(MstContainer container)
        {
            var setReeferTempUnit = "";

            var setReeferUnit = container.SetReeferUnit == 0 ? "C" : "F";

            if (!string.IsNullOrWhiteSpace(container.SetReeferTemp))
                setReeferTempUnit = string.Concat(container.SetReeferTemp, " ", setReeferUnit);

            return setReeferTempUnit;
        }

        private string? FindGateOutDate(MstPermission permission, CtstWorkResult workResult)
        {
            var gateOutDate = "";

            if (permission?.GateOutDate != null)
                gateOutDate = permission?.GateOutDate?.ToString("yyyy/MM/dd");
            else
                gateOutDate = workResult?.VehicleWorkEndToDt.ToString("yyyy/MM/dd");

            return gateOutDate;
        }

        public int ContainerInfoId { get; set; }
        public bool? ManagementFlg { get; set; }
        public bool? DangerFlg { get; set; }
        public bool? RefFlg { get; set; }
        public bool? InspectionFlg { get; set; }
        public int BlId { get; set; }
        public string BlNo { get; set; }
        public string ShippingCd { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public string FreightformCd { get; set; }
        public string ListNo { get; set; }
        public string DeliveryNo { get; set; }
        public string YardLocation { get; set; }
        public string Seal1 { get; set; }
        public string Seal2 { get; set; }
        public string Seal3 { get; set; }
        public string Seal4 { get; set; }
        public string Seal5 { get; set; }
        public string Seal6 { get; set; }
        public string EmplacementEntryDate { get; set; }
        public string FreetimeTo { get; set; }
        public string PlaceOfArrivalNM { get; set; }
        public string GateOutPlanDate { get; set; }
        public string GateOutDate { get; set; }
        public string ReturnPreplace { get; set; }
        public string CurrentReeferTemp { get; set; }
        public string SetReeferTemp { get; set; }
        public string SetReeferTempUnit { get; set; }
        public string Ventilation { get; set; }
        public string AmountOfVentilation { get; set; }
        public decimal? GrossWeight { get; set; }
        public string BackColorShip { get; set; }
        public string TextColorShip { get; set; }
        public string Pol { get; set; }
        public int? AsDryFlg { get; set; }
        public int? OverSizeFlg { get; set; }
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
        public string? GateOutReceptDate { get; set; }
        public string? ForwarderCd { get; set; }
        public string? ConsigneeNm { get; set; }
        public string? CommodityNmJpn { get; set; }
        public int? Quantity { get; set; }
        public string? DsListNo { get; set; }
        public string? DsListDate { get; set; }
        public string? IcPermissionNo { get; set; }
        public string? OltPermissionNo { get; set; }
        public string? IcPermissionDate { get; set; }
        public int? IndvdQuantity { get; set; }
        public bool? IcoltFlg { get; set; }
        public string? IcoltPeriodTo { get; set; }
        public string? OltPermissionDate { get; set; }
        public bool? DoFlg { get; set; }
        public string? Inspection { get; set; }
        public string? GateInReceptDate { get; set; }
        public string? FinalDestionationCd { get; set; }
        public string? NaccsCd { get; set; }
        public string? FreetimeFrom { get; set; }
        public int? Dm { get; set; }
        public bool? BundledFlg { get; set; } = false;
        public string? TerminalEntryDate { get; set; }
        public string? NaccsErrorCd { get; set; }
        public string? IcoltPeriodFrom { get; set; }
        public DateTime? DisplayFreeTimePeriod { get; set; }
        public int FreeTimeOverDays { get; set; }
        public bool CollectsDemurrage { get; set; }
        public int DemurragePeriod { get; set; }
        public string? Remarks { get; set; }
        public int? NaccsProcessFlg { get; set; }

        public int GetDemurrageDays()
        {
            if (FreeTimeOverDays <= 0)
                return 0;

            if (GateOutReceptDate is not null)
                return 0;

            if (CollectsDemurrage)
                return DemurragePeriod;

            return FreeTimeOverDays;
        }
    }
}
