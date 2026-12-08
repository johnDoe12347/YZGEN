using MS_WEB.Data;
using MS_WEB.Data.Link;
using MS_WEB.Pages.MS073;

namespace MS_WEB.Pages.GT001
{
    public class GT001DataForGridView
    {
        public GT001DataForGridView() { }

        public GT001DataForGridView(MstPermission permission, MstInspection mstInspection, MstContainer container, MsmOperator msmOperator, string yardLocation, bool isContainerDamageExist)
        {
            MstInspection = mstInspection;
            ImpOrExp = container?.ImpOrExp;
            DoPermitFlg = permission?.DoPermitFlg == 0 ? null : permission?.DoPermitFlg;

            if (permission is { IcoltDiv: 0, IcoltPermissionNo: not null, IcoltPermissionDate: not null })
            {
                IcoltPermitFlg = 1;
            }
            else if (permission is { IcoltDiv: 1, IcoltPermissionNo: not null, IcoltPermissionDate: not null, IcoltPeriodFrom: not null, IcoltPeriodTo: not null })
            {
                IcoltStateFlg = 1;
                IcoltPeriodFrom = permission.IcoltPeriodFrom?.ToString("yyyy/MM/dd");
                IcoltPeriodTo = permission.IcoltPeriodTo?.ToString("yyyy/MM/dd");
            }

            var freetimeTo = permission?.FreetimeTo?.Date ?? DateTime.Now.Date;
            var demurrageTo = permission?.DemurrageTo?.Date ?? DateTime.Now.Date;
            FreeTimeDemurrageTo = (freetimeTo > demurrageTo ? permission?.FreetimeTo : permission?.DemurrageTo)?.ToString("yyyy/MM/dd");

            FreetimeStateFlg = (permission?.FreetimeTo?.Date >= DateTime.Now.Date || permission?.DemurrageTo?.Date >= DateTime.Now.Date) ? 1 : null;
            ContainerInfoId = container.ContainerInfoId;
            ContainerNo = container?.ContainerNo;
            ContainerSize = container?.ContainerSize;
            ContainerType = container?.ContainerType;
            ContainerHeight = container?.ContainerHeight;
            FreightformCd = container?.FreightformCd;
            OperatorCd = msmOperator?.OperatorCd;
            OperatorNmJpn = msmOperator?.OperatorNmJpn;
            GrossWeight = container?.GrossWeight;
            GrossWeightData = container?.GrossWeight == null ? "" : Convert.ToInt32(container?.GrossWeight).ToString();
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

            if (container?.SetReeferUnit.GetValueOrDefault() == 0)
            {
                SetReeferUnitTempC = 1;
                SetReeferUnit = 1;
            }
            else
            {
                SetReeferUnitTempF = 1;
                SetReeferUnit = 2;
            }

            AsDryFlg = container?.AsDryFlg.GetValueOrDefault() == 0 ? null : container?.AsDryFlg;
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
            YardLocation = yardLocation;
            FinalDestinationCd = container?.FinalDestinationCd;
            ReturnPlaceCd = container?.ReturnPlaceCd;
            Remarks = container?.Remarks;
            PlacardNo = Convert.ToString(container?.PlacardNo);
            ContainerDamageFlg = isContainerDamageExist;
            PlaceOfArrivalCd = container?.PlaceOfArrivalCd;
            PlaceOfArrivalNm = container?.PlaceOfArrivalNm;
            ReturnPrePlace = container?.ReturnPreplace;
        }

        public int? DoPermitFlg { get; set; }
        public int? IcoltPermitFlg { get; set; }
        public int? IcoltStateFlg { get; set; } = null;
        public int? FreetimeStateFlg { get; set; }
        public string? IcoltPeriodFrom { get; set; } = null;
        public string? IcoltPeriodTo { get; set; } = null;
        public string? FreeTimeDemurrageTo { get; set; }
        public int ContainerInfoId { get; set; }
        public string? ContainerNo { get; set; }
        public string? ContainerSize { get; set; }
        public string? ContainerType { get; set; }
        public string? ContainerHeight { get; set; }
        public string? FreightformCd { get; set; }
        public string? OperatorCd { get; set; }
        public string? OperatorNmJpn { get; set; }
        public decimal? GrossWeight { get; set; }
        public string? GrossWeightData { get; set; }
        public string? Seal1 { get; set; }
        public string? Seal2 { get; set; }
        public string? Seal3 { get; set; }
        public string? Reseal1 { get; set; }
        public string? Reseal2 { get; set; }
        public string? Reseal3 { get; set; }
        public bool? RefFlg { get; set; }
        public bool? DangerFlg { get; set; }
        public bool? OverSizeFlg { get; set; }
        public string? SetReeferTemp { get; set; }
        public int? AsDryFlg { get; set; }
        public int? SetReeferUnitTempC { get; set; } = null;
        public int? SetReeferUnit { get; set; } = null;
        public int? SetReeferUnitTempF { get; set; } = null;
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
        public int? ImpOrExp { get; set; }
        public bool? ContainerDamageFlg { get; set; }
        public string? ReturnPrePlace { get; set; }
        public string? PlaceOfArrivalCd { get; set; }
        public string? PlaceOfArrivalNm { get; set; }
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

        public MstContainer ConvertToMstContainerForGate(string userName)
        {
            return new MstContainer()
            {
                ContainerInfoId = this.ContainerInfoId,
                Remarks = this.Remarks,
                PlacardNo = this.PlacardNo.ToUpper(),
                OperatorNmJpn = this.OperatorNmJpn,
                DeleteFlg = 0,
                UpdateDt = DateTime.Now,
                LastUpdatedByCd = userName,
            };
        }

        public MstPermission ConvertToMstPermission(string userName, MstPermission permission)
        {
            return new MstPermission()
            {
                PermitId = permission.PermitId,
                ContainerInfoId = this.ContainerInfoId,
                GateOutReceptDate = DateTime.Now,
                PlacardNo = this.PlacardNo.ToUpper(),
                UpdateDt = DateTime.Now,
                LastUpdatedByCd = userName,
            };
        }

        public CstostGateoutAccF ConvertGateOutAccF(string userName)
        {
            return new CstostGateoutAccF()
            {
                ContainerNo = this.ContainerNo,
                OrgnlContractorCd = this.OperatorCd,
                BookingNo = "",
                PositioningNo = "",
                FreightStatusId = this.FreightformCd,
                GrossWeight = this.GrossWeightData,
                SetReeferTemp = FindSetReeferTemp(),
                PlacardNo = this.PlacardNo?.ToString().ToUpper(),
                OperationkindCd = GetOperationkindCd(),
                ImportExportId = "1",
                RecordStatus = 1,
                ErrorCnt = 0,
                UpdateDt = DateTime.Now
            };
        }

        public CstostGateoutAcc ConvertGateOutAcc(string userName)
        {
            return new CstostGateoutAcc()
            {
                RegistrationId = "0",
                OperationkindCd = GetOperationkindCd(),
                ExtentionFlag = 0,
                ContainerNo = this.ContainerNo,
                PlacardNo = this.PlacardNo?.ToString().ToUpper(),
                TrailerkindCd = "",
                RecordStatus = 1,
                ErrorCnt = 0,
                UpdateDt = DateTime.Now
            };
        }

        private string FindSetReeferTemp()
        {
            var setReeferTemp = "";
            var setReeferUnit = this.SetReeferUnitTempC == 1 ? "°C" : "F";

            if (!string.IsNullOrWhiteSpace(this.SetReeferTemp))
                setReeferTemp = string.Concat(this.SetReeferTemp, setReeferUnit);

            return setReeferTemp;
        }

        public CstostGateoutAccC ConvertGateOutAccC(string userName)
        {
            return new CstostGateoutAccC()
            {
                ContainerNo = this.ContainerNo,
                RecordStatus = 1,
                ErrorCnt = 0,
                UpdateDt = DateTime.Now
            };
        }

        public string GetOperationkindCd()
        {
            string operationkindCd = "";
            string[] inspectionCds = { "08", "11" };

            if (this.MstInspection != null && this.MstInspection?.InspectionCompletionFlg.GetValueOrDefault() != 1
                && (this.MstInspection?.InspectionContentsDiv == 2 || inspectionCds.Contains(this.MstInspection?.InspectionCd)))
            {
                operationkindCd = "CO";
            }
            else if (this.ImpOrExp == 1)
            {
                operationkindCd = (this.FreightformCd == "E") ? "VO" : "IO";
            }
            else if (this.ImpOrExp == 2)
            {
                operationkindCd = (this.FreightformCd == "E") ? "VO" : "EO";
            }
            else if (this.FreightformCd == "E")
            {
                operationkindCd = "PO";
            }

            return operationkindCd;
        }
    }
}
