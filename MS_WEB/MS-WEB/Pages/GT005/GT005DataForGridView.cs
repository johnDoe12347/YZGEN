using MS_WEB.Data;
using MS_WEB.Data.Link;
using MS_WEB.Pages.MS073;

namespace MS_WEB.Pages.GT005
{
    public class GT005DataForGridView
    {
        public GT005DataForGridView() { }

        public GT005DataForGridView(MstPermission permission, MstContainer container, MsmOperator msmOperator, MstInspection mstInspection, string yardLocation, bool isContainerDamageExist)
        {
            MstInspection = mstInspection;
            ImpOrExp = container?.ImpOrExp;
            DoPermitFlg = permission?.DoPermitFlg == 0 ? null : permission?.DoPermitFlg;
            IcoltPermitFlg = permission?.IcoltPermitFlg == 0 ? null : permission?.IcoltPermitFlg;
            IcoltStateFlg = permission?.IcoltStateFlg == 0 ? null : permission?.IcoltStateFlg;
            FreetimeStateFlg = permission?.FreetimeStateFlg == 0 ? null : permission?.FreetimeStateFlg;
            ContainerDamageFlg = isContainerDamageExist;
            FreetimeFrom = permission?.FreetimeFrom?.ToString("yyyy/MM/dd");
            FreetimeTo = permission?.FreetimeTo?.ToString("yyyy/MM/dd");
            ContainerInfoId = container.ContainerInfoId;
            ContainerNo = container?.ContainerNo;
            ContainerSize = container?.ContainerSize;
            ContainerType = container?.ContainerType;
            ContainerHeight = container?.ContainerHeight;
            FreightformCd = container?.FreightformCd;
            Pod = container?.Pod;
            OperatorCd = msmOperator?.OperatorCd;
            OperatorNmJpn = msmOperator?.OperatorNmJpn;
            GrossWeight = container?.GrossWeight;
            Seal1 = container?.Seal1;
            Seal2 = container?.Seal2;
            Seal3 = container?.Seal3;
            Reseal1 = container?.Reseal1;
            Reseal2 = container?.Reseal2;
            Reseal3 = container?.Reseal3;
            RefFlg = string.IsNullOrWhiteSpace(container?.SetReeferTemp) ? false : true;

            DangerFlg = string.IsNullOrWhiteSpace(container.DangerImdg1 + container.DangerImdg2
                + container.DangerImdg3 + container.DangerImdg4 + container.DangerImdg5 + container.DangerImdg6 + container.DangerImdg7
                + container.DangerImdg8 + container.DangerImdg9 + container.DangerImdg10 + container.DangerUn1 + container.DangerUn2
                + container.DangerUn3 + container.DangerUn4 + container.DangerUn5 + container.DangerUn6 + container.DangerUn7
                + container.DangerUn8 + container.DangerUn9 + container.DangerUn10) ? false : true;

            OverSizeFlg = container.OverTop.GetValueOrDefault() + container.OverWideLeft.GetValueOrDefault() + container.OverWideRight.GetValueOrDefault()
                + container.OverLengthFront.GetValueOrDefault() + container.OverLengthAfter.GetValueOrDefault() > 0 ? true : false;

            SetReeferTemp = container?.SetReeferTemp;
            YardLocation = yardLocation;

            if (!string.IsNullOrWhiteSpace(container?.SetReeferTemp))
            {
                bool isUnitCelsius = container?.SetReeferUnit.GetValueOrDefault() == 0;

                RadioSetReeferUnit = isUnitCelsius ? 1 : 2;
                SetReeferUnit = isUnitCelsius ? 0 : 1;
            }

            AsDryFlg = container?.AsDryFlg == 0 ? null : container?.AsDryFlg;
            AmountOfVentilation = container?.AmountOfVentilation;
            VentilatorOpeningDiv = Convert.ToInt32(container.AmountOfVentilation) + container.VentOpenRate.GetValueOrDefault() > 0 ? true : false;
            VentOpenRate = container?.VentOpenRate;
            DangerImdg1 = container?.DangerImdg1;
            DangerImdg2 = container?.DangerImdg2;
            DangerImdg3 = container?.DangerImdg3;
            DangerImdg4 = container?.DangerImdg4;
            DangerImdg5 = container?.DangerImdg5;
            DangerImdg6 = container?.DangerImdg6;
            DangerImdg7 = container?.DangerImdg7;
            DangerImdg8 = container?.DangerImdg8;
            DangerImdg9 = container?.DangerImdg9;
            DangerImdg10 = container?.DangerImdg10;
            DangerUn1 = container?.DangerUn1;
            DangerUn2 = container?.DangerUn2;
            DangerUn3 = container?.DangerUn3;
            DangerUn4 = container?.DangerUn4;
            DangerUn5 = container?.DangerUn5;
            DangerUn6 = container?.DangerUn6;
            DangerUn7 = container?.DangerUn7;
            DangerUn8 = container?.DangerUn8;
            DangerUn9 = container?.DangerUn9;
            DangerUn10 = container?.DangerUn10;
            OverTop = container?.OverTop;
            OverWideLeft = container?.OverWideLeft;
            OverWideRight = container?.OverWideRight;
            OverLengthFront = container?.OverLengthFront;
            OverLengthAfter = container?.OverLengthAfter;
            FinalDestinationCd = container?.FinalDestinationCd;
            ReturnPlaceCd = container?.ReturnPlaceCd;
            Remarks = container?.Remarks;
            PlacardNo = container?.PlacardNo;
            IsNotReeferItem = !container?.ContainerType?.StartsWith("R");
            CurrentSetReeferTemp = container?.CurrentReeferTemp;
            CurrentSetReeferUnit = container?.CurrentReeferUnit;
        }

        public bool? ContainerDamageFlg { get; set; }
        public int? DoPermitFlg { get; set; }
        public int? IcoltPermitFlg { get; set; }
        public int? IcoltStateFlg { get; set; }
        public int? FreetimeStateFlg { get; set; }
        public string? FreetimeFrom { get; set; }
        public string? FreetimeTo { get; set; }
        public int ContainerInfoId { get; set; }
        public string? ContainerNo { get; set; }
        public string? ContainerSize { get; set; }
        public string? ContainerType { get; set; }
        public string? ContainerHeight { get; set; }
        public string? FreightformCd { get; set; }
        public string? Pod { get; set; }
        public string? OperatorCd { get; set; }
        public string? OperatorNmJpn { get; set; }
        public decimal? GrossWeight { get; set; }
        public string? Seal1 { get; set; }
        public string? Seal2 { get; set; }
        public string? Seal3 { get; set; }
        public string? Reseal1 { get; set; }
        public string? Reseal2 { get; set; }
        public string? Reseal3 { get; set; }
        public bool? RefFlg { get; set; }
        public int? VanFlg { get; set; }
        public bool? DangerFlg { get; set; }
        public bool? OverSizeFlg { get; set; }
        public string? SetReeferTemp { get; set; } = null;
        public int? AsDryFlg { get; set; }
        public int RadioSetReeferUnit { get; set; }
        public int? SetReeferUnit { get; set; } = null;
        public bool? VentilatorOpeningDiv { get; set; }
        public string? AmountOfVentilation { get; set; }
        public int? VentOpenRate { get; set; }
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
        public int? OverTop { get; set; }
        public int? OverWideLeft { get; set; }
        public int? OverWideRight { get; set; }
        public int? OverLengthFront { get; set; }
        public int? OverLengthAfter { get; set; }
        public string? YardLocation { get; set; }
        public string? FinalDestinationCd { get; set; }
        public string? ReturnPlaceCd { get; set; }
        public string? Remarks { get; set; }
        public string? PlacardNo { get; set; }
        public string? CurrentSetReeferTemp { get; set; }
        public int? CurrentSetReeferUnit { get; set; }
        public string? PlaceOfArrivalNm { get; set; }
        public int? ImpOrExp { get; set; }
        public string? ReturnPreplace { get; set; }
        public bool? IsNotReeferItem { get; set; } = true;
        public MstInspection? MstInspection { get; set; }

        public MstContainer ConvertToMstContainer(ContainerDataForGridView container, string userName)
        {
            return new MstContainer()
            {
                ContainerInfoId = this.ContainerInfoId,
                ContainerNo = container.ContainerNo,
                ContainerSize = container.ContainerSizeCd,
                ContainerType = container.ContainerTypeCd,
                ContainerHeight = container.ContainerHeightCd,
                DeleteFlg = 0,
                UpdateDt = DateTime.Now,
                LastUpdatedByCd = userName,
            };
        }

        public MstContainer ConvertToMstContainerForGate(string userName, MstContainer container)
        {
            container.ContainerInfoId = this.ContainerInfoId;
            container.ContainerNo = this.ContainerNo;
            container.Pod = !string.IsNullOrWhiteSpace(this.Pod) ? this.Pod.ToUpper() : "";
            container.FinalDestinationCd = !string.IsNullOrWhiteSpace(this.FinalDestinationCd) ? this.FinalDestinationCd.ToUpper() : "";
            container.GrossWeight = this.GrossWeight;
            container.Seal1 = !string.IsNullOrWhiteSpace(this.Seal1) ? this.Seal1.ToUpper() : "";
            container.Seal2 = !string.IsNullOrWhiteSpace(this.Seal2) ? this.Seal2.ToUpper() : "";
            container.Seal3 = !string.IsNullOrWhiteSpace(this.Seal3) ? this.Seal3.ToUpper() : "";
            container.Reseal1 = !string.IsNullOrWhiteSpace(this.Reseal1) ? this.Reseal1.ToUpper() : "";
            container.Reseal2 = !string.IsNullOrWhiteSpace(this.Reseal2) ? this.Reseal2.ToUpper() : "";
            container.Reseal3 = !string.IsNullOrWhiteSpace(this.Reseal3) ? this.Reseal3.ToUpper() : "";
            container.SetReeferTemp = this.SetReeferTemp;
            container.SetReeferUnit = this.SetReeferUnit;
            container.YardLocation = !string.IsNullOrWhiteSpace(this.YardLocation) ? ProcessYardLocation(this.YardLocation) : "";
            container.Remarks = this.Remarks;
            container.PlacardNo = this.PlacardNo?.ToUpper();
            container.RefFlg = this.RefFlg == true ? 1 : 0;
            container.AsDryFlg = this.AsDryFlg;
            container.OperatorCd = this.OperatorCd;
            container.VentilatorOpeningDiv = this.VentilatorOpeningDiv == true ? 1 : 0;
            container.AmountOfVentilation = this.AmountOfVentilation;
            container.VentOpenRate = this.VentOpenRate;
            container.DangerImdg1 = this.DangerImdg1;
            container.DangerImdg2 = this.DangerImdg2;
            container.DangerImdg3 = this.DangerImdg3;
            container.DangerImdg4 = this.DangerImdg4;
            container.DangerImdg5 = this.DangerImdg5;
            container.DangerImdg6 = this.DangerImdg6;
            container.DangerImdg7 = this.DangerImdg7;
            container.DangerImdg8 = this.DangerImdg8;
            container.DangerImdg9 = this.DangerImdg9;
            container.DangerImdg10 = this.DangerImdg10;
            container.DangerUn1 = this.DangerUn1;
            container.DangerUn2 = this.DangerUn2;
            container.DangerUn3 = this.DangerUn3;
            container.DangerUn4 = this.DangerUn4;
            container.DangerUn5 = this.DangerUn5;
            container.DangerUn6 = this.DangerUn6;
            container.DangerUn7 = this.DangerUn7;
            container.DangerUn8 = this.DangerUn8;
            container.DangerUn9 = this.DangerUn9;
            container.DangerUn10 = this.DangerUn10;
            container.OverTop = this.OverTop;
            container.OverWideLeft = this.OverWideLeft;
            container.OverWideRight = this.OverWideRight;
            container.OverLengthFront = this.OverLengthFront;
            container.OverLengthAfter = this.OverLengthAfter;
            container.DangerFlg = this.DangerFlg == true ? 1 : 0;
            container.OverSizeFlg = this.OverSizeFlg == true ? 1 : 0;
            container.YardLocation = !string.IsNullOrWhiteSpace(this.YardLocation) ? ProcessYardLocation(this.YardLocation) : "";
            container.UpdateDt = DateTime.Now;
            container.LastUpdatedByCd = userName;

            return container;
        }

        public CstostGateinF ConvertCstostGateinF(string userName)
        {
            return new CstostGateinF()
            {
                ContainerNo = this.ContainerNo,
                OrgnlContractorCd = this.OperatorCd,
                Pod = !string.IsNullOrWhiteSpace(this.Pod) ? this.Pod.ToUpper() : "",
                PortOfFinalDestination = !string.IsNullOrWhiteSpace(this.FinalDestinationCd) ? this.FinalDestinationCd.ToUpper() : "",
                ContainerSize = this.ContainerSize,
                ContainerType = this.ContainerType,
                ContainerHeight = this.ContainerHeight,
                GrossWeight = !string.IsNullOrWhiteSpace(this.GrossWeight.ToString()) ? Convert.ToInt32(this.GrossWeight).ToString() : "",
                CargoTypeId = "123",
                AsDry = this.AsDryFlg,
                FreightStatusId = this.FreightformCd,
                SetReeferTemp = FindSetReeferTemp(),
                Oh = this.OverTop,
                Owl = this.OverWideLeft,
                Owr = this.OverWideRight,
                Olf = this.OverLengthFront,
                Ola = this.OverLengthAfter,
                OperationkindCd = GetOperationkindCd(),
                ImportExportId = "2",
                AllocationFlag = "1",
                Location = !string.IsNullOrWhiteSpace(this.YardLocation) ? ProcessYardLocation(this.YardLocation) : "",
                RecordStatus = 1,
                ErrorCnt = 0,
                UpdateDt = DateTime.Now
            };
        }

        public CstostGateinE ConvertCstostGateinE(string userName)
        {
            return new CstostGateinE()
            {
                ContainerNo = this.ContainerNo,
                OrgnlContractorCd = this.OperatorCd,
                Pod = !string.IsNullOrWhiteSpace(this.Pod) ? this.Pod.ToUpper() : "",
                PortOfFinalDestination = !string.IsNullOrWhiteSpace(this.FinalDestinationCd) ? this.FinalDestinationCd.ToUpper() : "",
                ContainerSize = this.ContainerSize,
                ContainerType = this.ContainerType,
                ContainerHeight = this.ContainerHeight,
                OperationkindCd = GetOperationkindCd(),
                ImportExportId = "2",
                AllocationFlag = "1",
                Location = !string.IsNullOrWhiteSpace(this.YardLocation) ? ProcessYardLocation(this.YardLocation) : "",
                RecordStatus = 1,
                ErrorCnt = 0,
                UpdateDt = DateTime.Now
            };
        }

        private string ProcessYardLocation(string yardLocation)
        {
            string userInputLocation = yardLocation.Replace(" ", "").Replace("/", "").Replace("-", "");

            if (userInputLocation.Length > 7)
            {
                userInputLocation = userInputLocation.Remove(7, 1).Remove(6, 1);
            }

            return userInputLocation;
        }

        private string FindSetReeferTemp()
        {
            var setReeferTemp = "";
            var setReeferUnit = this.SetReeferUnit == 0 ? "C" : "F";

            if (!string.IsNullOrWhiteSpace(this.SetReeferTemp))
                setReeferTemp = string.Concat(this.SetReeferTemp, setReeferUnit);

            return setReeferTemp;
        }

        public MstEir ConvertToMstEir(string userName)
        {
            return new MstEir()
            {
                OperatorNmJpn = this.OperatorNmJpn,
                GateInoutDiv = 1,
                GateInoutDt = DateTime.Now,
                ContainerNo = this.ContainerNo,
                ContainerSize = this.ContainerSize,
                ContainerType = this.ContainerType,
                ContainerHeight = this.ContainerHeight,
                GrossWeight = this.GrossWeight,
                Seal1 = !string.IsNullOrWhiteSpace(this.Reseal1) ? this.Reseal1.ToUpper() : !string.IsNullOrWhiteSpace(this.Seal1) ? this.Seal1.ToUpper() : "",
                Seal2 = !string.IsNullOrWhiteSpace(this.Reseal2) ? this.Reseal2.ToUpper() : !string.IsNullOrWhiteSpace(this.Seal2) ? this.Seal2.ToUpper() : "",
                Seal3 = !string.IsNullOrWhiteSpace(this.Reseal3) ? this.Reseal3.ToUpper() : !string.IsNullOrWhiteSpace(this.Seal3) ? this.Seal3.ToUpper() : "",
                FreightformCd = this.FreightformCd,
                ReturnReplace = this.ReturnPreplace,
                VentOpenRate = this.VentOpenRate.GetValueOrDefault(),
                AmountOfVentilation = this.AmountOfVentilation,
                SetReeferTemp = this.SetReeferTemp,
                SetReeferUnitC = this.SetReeferUnit == 0 ? 1 : 0,
                SetReeferUnitF = this.SetReeferUnit == 1 ? 1 : 0,
                CurrentReeferTemp = this.CurrentSetReeferTemp,
                CurrentReeferUnitC = this.CurrentSetReeferUnit == 0 ? 1 : 0,
                CurrentReeferUnitF = this.CurrentSetReeferUnit == 1 ? 1 : 0,
                IsDeleted = false,
                CreatedUser = userName,
                CreatedDt = DateTime.Now,
                VentilatorOpen = FindVentilatorStatus("OPEN"),
                VentilatorClose = FindVentilatorStatus("CLOSE")
            };
        }

        public CstostGatein ConvertCstostGatein(string userName)
        {
            return new CstostGatein()
            {
                RegistrationId = "0",
                ContainerNo = this.ContainerNo,
                TrailerkindCd = "",
                RecordStatus = 1,
                ErrorCnt = 0,
                UpdateDt = DateTime.Now
            };
        }

        public string GetOperationkindCd()
        {
            string operationkindCd = "";

            if (this.MstInspection != null && this.MstInspection?.InspectionCompletionFlg.GetValueOrDefault() != 1)
            {
                operationkindCd = "CI";
            }
            else if (this.ImpOrExp == 1)
            {
                operationkindCd = (this.FreightformCd == "E") ? "VI" : "II";
            }
            else if (this.ImpOrExp == 2)
            {
                operationkindCd = (this.FreightformCd == "E") ? "VI" : "EI";
            }
            else if (this.FreightformCd == "E")
            {
                operationkindCd = "VI";
            }

            return operationkindCd;
        }

        public CstostGateinC ConvertGateInC(string userName)
        {
            return new CstostGateinC()
            {
                ContainerNo = this.ContainerNo,
                RecordStatus = 1,
                ErrorCnt = 0,
                UpdateDt = DateTime.Now
            };
        }

        private int FindVentilatorStatus(string status)
        {
            bool isVentOpenRateNull = !this.VentOpenRate.HasValue;
            bool isAmountNullOrEmpty = string.IsNullOrWhiteSpace(this.AmountOfVentilation);

            if (isVentOpenRateNull && isAmountNullOrEmpty)
                return 0;

            int ventRate = this.VentOpenRate ?? 0;
            int amountOfVent = Convert.ToInt32(this.AmountOfVentilation);

            if (status == "CLOSE" && (ventRate + amountOfVent == 0))
                return 1;

            if (status == "OPEN" && (ventRate + amountOfVent > 0))
                return 1;

            return 0;
        }
    }
}
