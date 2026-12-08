using MS_WEB.Data;

namespace MS_WEB.Pages.MS180
{
    public class ImportContainer
    {
        public int InfoId => _container.ContainerInfoId;
        public string? No => _container.ContainerNo ?? "";
        public string? Size => _container.ContainerSize;
        public string? Type => _container.ContainerType;
        public int? PortScheduleId => _container.PortScheduleId;
        public int BlId => _bl.BlId;
        public string? FreightformCode => _container.FreightformCd;
        public bool? IsReefer => _container.RefFlg != 0 && _container.RefFlg != null;
        public bool? IsDanger => _container.DangerFlg != 0 && _container.DangerFlg != null;
        public bool? IsOverSize => _container.OverSizeFlg != 0 && _container.OverSizeFlg != null;
        public string? VoyageNo => _container.VoyageNo;
        public string? ShippingCode => _container.ShippingCd;
        public string? VesselCode => _container.VesselCd;
        public string? GroupListNo => _container.ListNo;
        public string? BlNo => _bl.BlNo ?? "";
        public int? PermitId => _permission?.PermitId;
        public string? DischargeListPermissionNo { get; set; }
        public DateTime? DischargeListPermissionDate { get; set; }
        public int? OrderId => _yotWorkResult?.OrderId;
        public DateTime? WorkEndDate => _yotWorkResult?.WorkEndDt;
        public bool? IsRequestingSendingEdifact => _yotWorkResult?.IsRequestingSendingEdifact;
        public string LastUpdatedByCd => _userName;

        private MstContainer _container;
        private MstBl _bl;
        private MstPermission? _permission;
        private YotWorkResult? _yotWorkResult;
        private string _userName;


        public ImportContainer(MstContainer container, MstBl bl, MstPermission? permission, YotWorkResult? yotWorkResult, string userName)
        {
            _container = container;
            _bl = bl;
            _permission = permission;
            _yotWorkResult = yotWorkResult;
            _userName = userName;
            DischargeListPermissionNo = _permission?.DsListNo ?? "";
            DischargeListPermissionDate = _permission?.DsListDate;
        }

        public MstContainer ConvertToMstContainer()
        {
            return new MstContainer
            {
                ContainerInfoId = this.InfoId,
                ListNo = this.GroupListNo,
                LastUpdatedByCd = this.LastUpdatedByCd
            };
        }

        public YotWorkResult ConvertToYotWorkResult()
        {
            return new YotWorkResult
            {
                OrderId = (int)this.OrderId,
                WorkEndDt = this.WorkEndDate,
                IsRequestingSendingEdifact = this.IsRequestingSendingEdifact,
                LastUpdatedByCd = this.LastUpdatedByCd
            };
        }
    }
}