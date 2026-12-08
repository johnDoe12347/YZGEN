using MS_WEB.Data;

namespace MS_WEB.Pages.MS008
{
    public class ImporPermission
    {
        private MstBl _bl;
        private MstContainer _container;
        private MstPermission? _permission;

        public int BlId => _bl.BlId;
        public string? BlNo => _bl.BlNo;
        public int? PortScheduleId => _bl.PortScheduleId;
        public int ContainerInfoId => _container.ContainerInfoId;
        public string? ContainerNo => _container.ContainerNo;
        public int PermitId => _permission?.PermitId ?? 0;
        public int? DoStateFlg { get; set; }
        public string? DoId { get; set; }
        public int? IcoltDiv { get; set; }
        public bool? IsGateOutFeeStated { get; set; }
        public bool? IsInspectionFeeStated { get; set; }
        public string? IcPermissionNo { get; set; }
        public DateTime? IcPermissionDate { get; set; }
        public string? OltPermissionNo { get; set; }
        public DateTime? OltPermissionDate { get; set; }
        public DateTime? OltPeriodFrom { get; set; }
        public DateTime? OltPeriodTo { get; set; }
        public string? OltCombinedPermissionNo { get; set; }
        public DateTime? OltCombinedPermissionDate { get; set; }


        public ImporPermission() { }

        public ImporPermission(MstBl bl, MstContainer container, MstPermission? permission)
        {
            _bl = bl;
            _container = container;
            _permission = permission;
            DoStateFlg = permission?.DoStateFlg;
            DoId = IsDoLess() ? permission?.DoId : null;
            IcoltDiv = permission?.IcoltDiv;
            IcPermissionNo = IsImportForConsumption() ? permission?.IcoltPermissionNo : null;
            IcPermissionDate = IsImportForConsumption() ? permission?.IcoltPermissionDate : null;
            OltPermissionNo = IsOverLandTransport() ? permission?.IcoltPermissionNo : null;
            OltPermissionDate = IsOverLandTransport() ? permission?.IcoltPermissionDate : null;
            OltPeriodFrom = IsOverLandTransport() ? permission?.IcoltPeriodFrom : null;
            OltPeriodTo = IsOverLandTransport() ? permission?.IcoltPeriodTo : null;
            OltCombinedPermissionNo = permission?.OltCombinedPermissionNo;
            OltCombinedPermissionDate = permission?.OltCombinedPermissionDate;
            IsGateOutFeeStated = permission?.GateOutFeeStateFlg is not null && permission?.GateOutFeeStateFlg != 0;
            IsInspectionFeeStated = permission?.InspectionFeeStateFlg is not null && permission?.InspectionFeeStateFlg != 0;
        }

        public void UpdateImporPermission(ImporPermission editPermission)
        {
            this.DoStateFlg = editPermission.DoStateFlg;
            this.DoId = editPermission.DoId;
            this.IcoltDiv = editPermission.IcoltDiv;
            this.IcPermissionNo = editPermission.IcPermissionNo;
            this.IcPermissionDate = editPermission.IcPermissionDate;
            this.OltPermissionNo = editPermission.OltPermissionNo;
            this.OltPermissionDate = editPermission.OltPermissionDate;
            this.OltPeriodFrom = editPermission.OltPeriodFrom;
            this.OltPeriodTo = editPermission.OltPeriodTo;
            this.OltCombinedPermissionNo = editPermission.OltCombinedPermissionNo;
            this.OltCombinedPermissionDate = editPermission.OltCombinedPermissionDate;
            this.IsGateOutFeeStated = editPermission.IsGateOutFeeStated;
            this.IsInspectionFeeStated = editPermission.IsInspectionFeeStated;
        }

        public MstPermission ConvertToMstPermission()
        {
            return new MstPermission
            {
                PortScheduleId = this.PortScheduleId,
                ContainerInfoId = this.ContainerInfoId,
                ContainerNo = this.ContainerNo,
                BlId = this.BlId,
                BlNo = this.BlNo,
                PermitId = this.PermitId,
                DoStateFlg = this.DoStateFlg,
                DoId = IsDoLess() ? this.DoId : null,
                IcoltDiv = this.IcoltDiv,
                IcoltPermissionNo = ConvertToIcoltPermissionNo(),
                IcoltPermissionDate = ConvertToIcoltPermissionDate(),
                IcoltPeriodFrom = IsOverLandTransport() ? this.OltPeriodFrom : null,
                IcoltPeriodTo = IsOverLandTransport() ? this.OltPeriodTo : null,
                OltCombinedPermissionNo = IsInspectionOrder() ? this.OltCombinedPermissionNo : null,
                OltCombinedPermissionDate = IsInspectionOrder() ? this.OltCombinedPermissionDate : null,
                GateOutFeeStateFlg = this.IsGateOutFeeStated == true ? 1 : 0,
                InspectionFeeStateFlg = this.IsInspectionFeeStated == true ? 1 : 0,
            };
        }

        public bool IsDoLess()
        {
            return DoStateFlg == 3;
        }

        //I/C
        public bool IsImportForConsumption()
        {
            return IcoltDiv == 0;
        }

        //OLT
        public bool IsOverLandTransport()
        {
            return IcoltDiv == 1;
        }

        //指定票
        public bool IsInspectionOrder()
        {
            return IcoltDiv == 2;
        }

        private string? ConvertToIcoltPermissionNo()
        {
            if (IsImportForConsumption())
                return IcPermissionNo;

            if (IsOverLandTransport())
                return OltPermissionNo;

            return null;
        }

        private DateTime? ConvertToIcoltPermissionDate()
        {
            if (IsImportForConsumption())
                return IcPermissionDate;

            if (IsOverLandTransport())
                return OltPermissionDate;

            return null;
        }
    }
}
