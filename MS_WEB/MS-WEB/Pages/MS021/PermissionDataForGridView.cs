using MS_WEB.Data;

namespace MS_WEB.Pages.MS021
{
    public class PermissionDataForGridView
    {
        public PermissionDataForGridView(MstContainer mstContainer, MstBooking mstBooking, MstPermission mstPermission , string userName)
        {
            BookingId = mstBooking.BookingId;
            BookingNo = mstBooking.BookingNo;
            PermitId = mstPermission == null ? 0 : mstPermission.PermitId;
            ContainerInfoId = mstContainer.ContainerInfoId;
            ContainerNo = mstContainer.ContainerNo;
            VanNumber = mstPermission == null ? null : mstPermission.VanCount;
            AclNumber = mstPermission == null ? null : mstPermission.AclCount;
            InKindWeight = mstContainer.GrossWeight;
            VanWeight = mstPermission == null ? null : mstPermission.VanWeight;
            AclWeight = mstPermission == null ? null : mstPermission.AclWeight;
            VanVolume = mstPermission == null ? null : mstPermission.VanCapacity;
            AclVolume = mstPermission == null ? null : mstPermission.AclCapacity;
            IsExportPermit = mstPermission == null ? false : mstPermission.EpPermitFlg == 1;
            PermitDt = mstPermission == null ? null : mstPermission.PermitDate;
            UpdateDt = mstPermission == null ? null : mstPermission.UpdateDt;
            PortScheduleId = mstContainer.PortScheduleId ?? 0;
            UserName = userName;
        }

        public PermissionDataForGridView() { }

        public int BookingId { get; set; }
        public string BookingNo { get; set; }
        public int PermitId { get; set; }
        public int ContainerInfoId { get; set; }
        public string ContainerNo { get; set; }
        public int? VanNumber { get; set; }
        public int? AclNumber { get; set; }
        public decimal? InKindWeight { get; set; }
        public decimal? VanWeight { get; set; }
        public decimal? AclWeight { get; set; }
        public decimal? VanVolume { get; set; }
        public decimal? AclVolume { get; set; }
        public bool IsExportPermit { get; set; }
        public DateTime? PermitDt { get; set; }
        public string UserName { get; set; }
        public string StrPermitDt
        {
            get
            {
                return PermitDt == null ? null : PermitDt?.ToString("yyyy/MM/dd");
            }
        }
        public int PortScheduleId { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string VanNumberBackColor { get; set; }
        public string VanWeightBackColor { get; set; }
        public string VanVolumeBackColor { get; set; }
        public string AclNumberBackColor { get; set; }
        public string AclWeightBackColor { get; set; }
        public string AclVolumeBackColor { get; set; }
        public bool IsRecordEdited { get; set; } = false;

        public PermissionDataForGridView Clone()
        {
            return new PermissionDataForGridView
            {
                BookingId = this.BookingId,
                BookingNo = this.BookingNo,
                PermitId = this == null ? 0 : this.PermitId,
                ContainerInfoId = this.ContainerInfoId,
                ContainerNo = this.ContainerNo,
                VanNumber = this.VanNumber,
                AclNumber = this.AclNumber,
                InKindWeight = this.InKindWeight,
                VanWeight = this.VanWeight,
                AclWeight = this.AclWeight,
                VanVolume = this.VanVolume,
                AclVolume = this.AclVolume,
                IsExportPermit = this.IsExportPermit,
                PermitDt = this.PermitDt,
                UpdateDt = this.UpdateDt,
                PortScheduleId = this.PortScheduleId,
                UserName = this.UserName
            };
        }

        public MstPermission ConvertToMstPermission()
        {
            return new MstPermission
            {
                PermitId = this.PermitId,
                PortScheduleId = this.PortScheduleId,
                ContainerInfoId = this.ContainerInfoId,
                ContainerNo = this.ContainerNo,
                BookingId = this.BookingId,
                BookingNo = this.BookingNo,
                ImpOrExp = 2,
                EpPermitFlg = this.IsExportPermit ? 1 : 0,
                PermitDate = this.PermitDt,
                VanCount = this.VanNumber,
                VanWeight = this.VanWeight,
                VanCapacity = this.VanVolume,
                AclCount = this.AclNumber,
                AclWeight = this.AclWeight,
                AclCapacity = this.AclVolume,
                UpdateDt = this.UpdateDt,
                LastUpdatedByCd = this.UserName
            };
        }
    }
}
