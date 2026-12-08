using Microsoft.AspNetCore.Components;
using MS_WEB.Data;
using MS_WEB.Shared;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS006
{
    public record BlSplitForView
    {
        public int PanelNo { get; set; }
        public int BlId { get; set; }
        public int PortScheduleId { get; set; }
        public string? BlNo { get; set; }
        public decimal? CargoWeight { get; set; }
        public bool IsCWDisabledItem { get; set; }
        public decimal? Measurement { get; set; }
        public string? MeasurementUnit { get; set; }
        public string? MeasurementUnitName { get; set; }
        public bool IsMeasurementDisabledItem { get; set; }
        public int? Quantity { get; set; }
        public string? PackageCd { get; set; }
        public string? PackageCdName { get; set; }
        public bool IsQuantityDisabledItem { get; set; }
        public ElementReference FocusBlNumber { get; set; }
        public ElementReference FocusCargoWeight { get; set; }
        public ElementReference FocusMeasurement { get; set; }
        public ElementReference FocusQuantity { get; set; }
        public string BlNoBackColor { get; set; } = DefaultColor.BackColor;
        public string CargoWeigthBackColor { get; set; } = DefaultColor.BackColor;
        public string MeasurementBackColor { get; set; } = DefaultColor.BackColor;
        public string MeasurementUnitBackColor { get; set; } = DefaultColor.BackColor;
        public string QuantityBackColor { get; set; } = DefaultColor.BackColor;
        public string PackageCdBackColor { get; set; } = DefaultColor.BackColor;
        public List<ContainerForView> ContainerList { get; set; } = new();
        public ContainerForView? SelectedContainerItem { get; set; } = new();

        public BlSplitForView()
        {
        }

        public BlSplitForView(MstBl mstBl, string packageCdName)
        {
            BlId = mstBl.BlId;
            PortScheduleId = mstBl.PortScheduleId ?? 0;
            BlNo = mstBl.BlNo;
            CargoWeight = mstBl.CargoWeight;
            Measurement = mstBl.Measurement;
            MeasurementUnit = mstBl.MeasurementUnit;
            MeasurementUnitName = mstBl.MeasurementUnit == null ? null : MeasurementUnitRange.Parse(mstBl.MeasurementUnit).UnitName;
            Quantity = mstBl.Quantity;
            PackageCd = mstBl.PackageCd;
            PackageCdName = packageCdName;

            foreach (var mstContainerItem in mstBl.Containers)
            {
                ContainerForView containerItem = new(mstContainerItem);
                ContainerList.Add(containerItem);
            }
        }

        public MstBl ConvertToMstBl()
        {
            MstBl mstBl = new();

            mstBl.BlNo = this.BlNo;
            mstBl.CargoWeight = this.CargoWeight;
            mstBl.Measurement = this.Measurement;
            mstBl.MeasurementUnit = this.MeasurementUnit;
            mstBl.Quantity = this.Quantity;
            mstBl.PackageCd = this.PackageCd;

            foreach (var containerItem in ContainerList)
            {
                MstContainer mstContainer = new();
                var container = containerItem.MstContainer.Clone();

                mstContainer.ContainerInfoId = container.ContainerInfoId;
                mstContainer.ContainerNo = container.ContainerNo;
                mstContainer.ContainerSize = container.ContainerSize;
                mstContainer.ContainerType = container.ContainerType;
                mstContainer.ContainerHeight = container.ContainerHeight;
                mstContainer.PortScheduleId = container.PortScheduleId;
                mstContainer.BookingId = container.BookingId;
                mstContainer.ForwardingId = container.ForwardingId;
                mstContainer.InspectionId = container.InspectionId;
                mstContainer.ClearanceId = container.ClearanceId;
                mstContainer.FreightformCd = container.FreightformCd;
                mstContainer.GrossWeight = container.GrossWeight;
                mstContainer.CargoWeight = container.CargoWeight;
                mstContainer.Class = container.Class;
                mstContainer.ImpOrExp = container.ImpOrExp;
                mstContainer.VoyageNo = container.VoyageNo;
                mstContainer.RoutesCd = container.RoutesCd;
                mstContainer.Departure = container.Departure;
                mstContainer.Pot = container.Pot;
                mstContainer.Pol = container.Pol;
                mstContainer.Pod = container.Pod;
                mstContainer.PlacardNo = container.PlacardNo;
                mstContainer.OperatorCd = container.OperatorCd;
                mstContainer.OperatorNmJpn = container.OperatorNmJpn;
                mstContainer.ShippingCd = container.ShippingCd;
                mstContainer.ShippingNmJpn = container.ShippingNmJpn;
                mstContainer.VesselCd = container.VesselCd;
                mstContainer.VesselNmJpn = container.VesselNmJpn;
                mstContainer.CarrierJp = container.CarrierJp;
                mstContainer.Movement = container.Movement;
                mstContainer.TransportationDestination = container.TransportationDestination;
                mstContainer.RssRewritesTransportationDestination = container.RssRewritesTransportationDestination;
                mstContainer.YardLocation = container.YardLocation;
                mstContainer.ReturnPlaceCd = container.ReturnPlaceCd;
                mstContainer.ReturnPreplace = container.ReturnPreplace;
                mstContainer.FinalDestinationCd = container.FinalDestinationCd;
                mstContainer.DestNm = container.DestNm;
                mstContainer.MovementPlaceCd = container.MovementPlaceCd;
                mstContainer.LdCy = container.LdCy;
                mstContainer.BerthCd = container.BerthCd;
                mstContainer.ManagementFlg = container.ManagementFlg;
                mstContainer.PackageCd = container.PackageCd;
                mstContainer.PackageNm = container.PackageNm;
                mstContainer.OverWideLeft = container.OverWideLeft;
                mstContainer.OverWideRight = container.OverWideRight;
                mstContainer.OverLengthFront = container.OverLengthFront;
                mstContainer.OverLengthAfter = container.OverLengthAfter;
                mstContainer.OverTop = container.OverTop;
                mstContainer.OverSizeFlg = container.OverSizeFlg;
                mstContainer.RefFlg = container.RefFlg;
                mstContainer.SetReeferTemp = container.SetReeferTemp;
                mstContainer.SetReeferUnit = container.SetReeferUnit;
                mstContainer.CurrentReeferTemp = container.CurrentReeferTemp;
                mstContainer.CurrentReeferUnit = container.CurrentReeferUnit;
                mstContainer.PowerPlug = container.PowerPlug;
                mstContainer.PackunitId = container.PackunitId;
                mstContainer.SpVanFlg = container.SpVanFlg;
                mstContainer.AsDryFlg = container.AsDryFlg;
                mstContainer.IsSoc = container.IsSoc;
                mstContainer.IdnotifyNo = container.IdnotifyNo;
                mstContainer.FtdFlg = container.FtdFlg;
                mstContainer.FtdSeal = container.FtdSeal;
                mstContainer.PtiDate = container.PtiDate;
                mstContainer.PlugRmk = container.PlugRmk;
                mstContainer.PlugTime = container.PlugTime;
                mstContainer.LclFcl = container.LclFcl;
                mstContainer.Remarks = container.Remarks;
                mstContainer.Pti = container.Pti;
                mstContainer.GateRemark = container.GateRemark;
                mstContainer.ContainerRemark = container.ContainerRemark;
                mstContainer.ChartFlg = container.ChartFlg;
                mstContainer.ChartTakeoff = container.ChartTakeoff;
                mstContainer.VentOpenRate = container.VentOpenRate;
                mstContainer.AmountOfVentilation = container.AmountOfVentilation;
                mstContainer.VentilationVolumeUnit = container.VentilationVolumeUnit;
                mstContainer.RankCd = container.RankCd;
                mstContainer.SpecialRemarksCd = container.SpecialRemarksCd;
                mstContainer.Precool = container.Precool;
                mstContainer.VanFlg = container.VanFlg;
                mstContainer.HsCd = container.HsCd;
                mstContainer.BlDivision = container.BlDivision;
                mstContainer.DangerFlg = container.DangerFlg;
                mstContainer.DangerImdg1 = container.DangerImdg1;
                mstContainer.DangerImdg2 = container.DangerImdg2;
                mstContainer.DangerImdg3 = container.DangerImdg3;
                mstContainer.DangerImdg4 = container.DangerImdg4;
                mstContainer.DangerImdg5 = container.DangerImdg5;
                mstContainer.DangerUn1 = container.DangerUn1;
                mstContainer.DangerUn2 = container.DangerUn2;
                mstContainer.DangerUn3 = container.DangerUn3;
                mstContainer.DangerUn4 = container.DangerUn4;
                mstContainer.DangerUn5 = container.DangerUn5;
                mstContainer.SealModifyFlg = container.SealModifyFlg;
                mstContainer.Seal1 = container.Seal1;
                mstContainer.Seal2 = container.Seal2;
                mstContainer.Seal3 = container.Seal3;
                mstContainer.Seal4 = container.Seal4;
                mstContainer.Seal5 = container.Seal5;
                mstContainer.Seal6 = container.Seal6;
                mstContainer.Reseal1 = container.Reseal1;
                mstContainer.Reseal2 = container.Reseal2;
                mstContainer.Reseal3 = container.Reseal3;
                mstContainer.Reseal4 = container.Reseal4;
                mstContainer.Reseal5 = container.Reseal5;
                mstContainer.Reseal6 = container.Reseal6;
                mstContainer.ResealReason1 = container.ResealReason1;
                mstContainer.ResealReason2 = container.ResealReason2;
                mstContainer.ResealReason3 = container.ResealReason3;
                mstContainer.ResealReason4 = container.ResealReason4;
                mstContainer.ResealReason5 = container.ResealReason5;
                mstContainer.ResealReason6 = container.ResealReason6;
                mstContainer.HandOverSealNo1 = container.HandOverSealNo1;
                mstContainer.HandOverSealNo2 = container.HandOverSealNo2;
                mstContainer.HandOverSealNo3 = container.HandOverSealNo3;
                mstContainer.AdministratorChange = container.AdministratorChange;
                mstContainer.ReexportPermissionDate = container.ReexportPermissionDate;
                mstContainer.ReexportPermissionNo = container.ReexportPermissionNo;
                mstContainer.ReexportPermissionOperatorCd = container.ReexportPermissionOperatorCd;
                mstContainer.FactsOfDomesticTransportExists = container.FactsOfDomesticTransportExists;
                mstContainer.InventoryStatus = container.InventoryStatus;
                mstContainer.PickupPlaceCd = container.PickupPlaceCd;
                mstContainer.PreEmplacementDate = container.PreEmplacementDate;
                mstContainer.ListNo = container.ListNo;
                mstContainer.DemurrageFreeTimeStartDate = container.DemurrageFreeTimeStartDate;
                mstContainer.DemurrageFreeTimeEndDate = container.DemurrageFreeTimeEndDate;
                mstContainer.ExtendedDemurrageFreeTimeEndDate = container.ExtendedDemurrageFreeTimeEndDate;
                mstContainer.DeleteFlg = container.DeleteFlg;
                mstContainer.LastUpdatedByCd = container.LastUpdatedByCd;
                mstContainer.CreateDt = container.CreateDt;
                mstContainer.UpdateDt = container.UpdateDt;
                mstContainer.Delivery = container.Delivery;
                mstContainer.DeliveryNo = container.DeliveryNo;
                mstContainer.AdminchangeNotificationNo = container.AdminchangeNotificationNo;
                mstContainer.AdminchangeOutputDate = container.AdminchangeOutputDate;
                mstContainer.DkContainerType = container.DkContainerType;
                mstContainer.DrayCd = container.DrayCd;
                mstContainer.DrayNmJpn = container.DrayNmJpn;
                mstContainer.NaccsOpCd = container.NaccsOpCd;
                mstContainer.PlaceOfArrivalCd = container.PlaceOfArrivalCd;
                mstContainer.PlaceOfArrivalNm = container.PlaceOfArrivalNm;
                mstContainer.PrivateStatusCd = container.PrivateStatusCd;
                mstContainer.PurposeOfGateInout = container.PurposeOfGateInout;
                mstContainer.DsServiceCd = container.DsServiceCd;
                mstContainer.LdServiceCd = container.LdServiceCd;
                mstContainer.VentilatorOpeningDiv = container.VentilatorOpeningDiv;
                mstContainer.StowReqCd = container.StowReqCd;
                mstContainer.NaccsProcessFlg = container.NaccsProcessFlg;
                mstContainer.NaccsCd = container.NaccsCd;

                mstBl.Containers.Add(mstContainer);
            }

            return mstBl;
        }
    }
}
