using MS_WEB.Data;

namespace MS_WEB.Pages.MS181
{
    public class ExportContainer
    {
        public int InfoId => _container.ContainerInfoId;
        public string? No => _container.ContainerNo ?? "";
        public string? Size => _container.ContainerSize;
        public string? Type => _container.ContainerType;
        public int? PortScheduleId => _container.PortScheduleId;
        public string? FreightformCode => _container.FreightformCd;
        public string? PortCode => _container.Pol;
        public bool? IsReefer => _container.RefFlg != 0 && _container.RefFlg != null;
        public bool? IsDanger => _container.DangerFlg != 0 && _container.DangerFlg != null;
        public bool? IsOverSize => _container.OverSizeFlg != 0 && _container.OverSizeFlg != null;
        public string? VoyageNo => _container.VoyageNo;
        public string? ShippingCode => _container.ShippingCd;
        public string? VesselCode => _container.VesselCd;
        public int? BookingId => _container.BookingId;
       public string? GroupListNo => _container.ListNo;
        public string? BookingNo => _booking?.BookingNo ?? "";
        public int? PermitId => _permission?.PermitId;
        public string? LoadingListPermissionNo { get; set; }
        public DateTime? LoadingListPermissionDate { get; set; }
        public int? OrderId => _yotWorkResult?.OrderId;
        public DateTime? WorkEndDate => _yotWorkResult?.WorkEndDt;
        public bool? IsRequestingSendingEdifact => _yotWorkResult?.IsRequestingSendingEdifact;
        public string LastUpdatedByCd => _userName;
        
        private MstContainer _container;
        private MstBooking? _booking;
        private MstPermission? _permission;
        private YotWorkResult? _yotWorkResult;
        private string _userName;

        public ExportContainer(MstContainer container, MstBooking? booking, MstPermission? permission, YotWorkResult? yotWorkResult, string userName)
        {
            _container = container;
            _booking = booking;
            _permission = permission;
            _yotWorkResult = yotWorkResult;
            _userName = userName;
            LoadingListPermissionNo = _permission?.LdListNo ?? "";
            LoadingListPermissionDate = _permission?.LdListDate;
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