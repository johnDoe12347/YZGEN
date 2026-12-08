using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS073
{
    public class ContainerDataForGridView
    {
        public ContainerDataForGridView() { }

        public ContainerDataForGridView(MsmContainer container, MsmShippingLine shippingLine)
        {
            ContainerNo = container.ContainerNo;
            ContainerSizeCd = container.ContainerSizeCd;
            ContainerTypeCd = container.ContainerTypeCd;
            ContainerHeightCd = container.ContainerHeightCd;
            _tareWeight = Convert.ToInt32(container.TareWeight);
            _maxGrossWeight = Convert.ToInt32(container.MaxGrossWeight);
            ContainerOwnershipCd = container.ContainerOwnershipCd;
            ContainerApplicableTreatyCd = container.ContainerApplicableTreatyCd;
            VanningForm = container.VanningForm;
            ContainerProductionDate = container.ContainerProductionDate;
            ProductionDateStringFormat = $"{container.ContainerProductionDate:yyyy/MM/dd}";
            ShippingCd = container.ShippingCd;
            MarukanFlg = container.MarukanFlg.GetValueOrDefault() == 1;
            TankFrameFlg = container.TankFrameFlg.GetValueOrDefault();
            IsSoc = container.IsSoc.GetValueOrDefault();

            DeleteFlg = container.DeleteFlg;

            if (shippingLine != null)
            {
                _shippingLineBackColor = shippingLine.BackColor;
                _shippingLineTextColor = shippingLine.TextColor;
            }
        }

        public string ContainerNo { get; set; }
        public string ContainerSizeCd { get; set; }
        public string ContainerTypeCd { get; set; }
        public string ContainerHeightCd { get; set; }
        public string ContainerOwnershipCd { get; set; }
        public string ContainerApplicableTreatyCd { get; set; }
        public string VanningForm { get; set; }
        public DateTime? ContainerProductionDate { get; set; }
        public string? ProductionDateStringFormat { get; set; }
        public string ShippingCd { get; set; }
        public bool MarukanFlg { get; set; } = false;
        public bool? TankFrameFlg { get; set; } = false;
        public bool IsSoc { get; set; } = false;
        public int? DeleteFlg { get; set; } = 0;
        public string OwnereShipValue { get; set; }
        public string ApplicableTreatyValue { get; set; }
        public string VanningFormValue { get; set; }
        public string ShippingNmJpn { get; set; }
        public string ContainerProductionDateTextColor { get; set; } = DefaultColor.TextColor;

        public string ShippingLineBackColor
        {
            get
            {
                return string.IsNullOrWhiteSpace(_shippingLineBackColor) ? DefaultColor.BackColor : _shippingLineBackColor;
            }
            set
            {
                _shippingLineBackColor = value;
            }
        }
        private string? _shippingLineBackColor;

        public string ShippingLineTextColor
        {
            get
            {
                return string.IsNullOrWhiteSpace(_shippingLineTextColor) ? DefaultColor.TextColor : _shippingLineTextColor;
            }
            set
            {
                _shippingLineTextColor = value;
            }
        }
        private string? _shippingLineTextColor;

        public int? TareWeight
        {
            get
            {
                return _tareWeight == 0 ? null : _tareWeight;
            }
            set
            {
                _tareWeight = value;
            }
        }
        private int? _tareWeight { get; set; }

        public int? MaxGrossWeight
        {
            get
            {
                return _maxGrossWeight == 0 ? null : _maxGrossWeight;
            }
            set
            {
                _maxGrossWeight = value;
            }
        }
        private int? _maxGrossWeight { get; set; }

        public ContainerDataForGridView Clone()
        {
            return new ContainerDataForGridView
            {
                ContainerNo = this.ContainerNo,
                ContainerSizeCd = this.ContainerSizeCd,
                ContainerTypeCd = this.ContainerTypeCd,
                ContainerHeightCd = this.ContainerHeightCd,
                TareWeight = this.TareWeight,
                MaxGrossWeight = this.MaxGrossWeight,
                ContainerOwnershipCd = this.ContainerOwnershipCd,
                ContainerApplicableTreatyCd = this.ContainerApplicableTreatyCd,
                VanningForm = this.VanningForm,
                ContainerProductionDate = this.ContainerProductionDate,
                ProductionDateStringFormat = this.ProductionDateStringFormat,
                ShippingCd = this.ShippingCd,
                MarukanFlg = this.MarukanFlg,
                TankFrameFlg = this.TankFrameFlg,
                IsSoc = this.IsSoc,
                ShippingLineBackColor = this.ShippingLineBackColor,
                ShippingLineTextColor = this.ShippingLineTextColor,
                DeleteFlg = this.DeleteFlg,
                OwnereShipValue = this.OwnereShipValue,
                ApplicableTreatyValue = this.ApplicableTreatyValue,
                VanningFormValue = this.VanningFormValue,
                ShippingNmJpn = this.ShippingNmJpn
            };
        }

        public MsmContainer ConvertToMsmContainer(string userName)
        {
            return new MsmContainer
            {
                ContainerNo = this.ContainerNo,
                ContainerSizeCd = this.ContainerSizeCd,
                ContainerTypeCd = this.ContainerTypeCd,
                ContainerHeightCd = this.ContainerHeightCd,
                TareWeight = this.TareWeight,
                MaxGrossWeight = this.MaxGrossWeight,
                ContainerOwnershipCd = this.ContainerOwnershipCd,
                ContainerApplicableTreatyCd = this.ContainerApplicableTreatyCd,
                VanningForm = this.VanningForm,
                ContainerProductionDate = this.ContainerProductionDate,
                ShippingCd = this.ShippingCd,
                MarukanFlg = this.MarukanFlg ? 1 : 0,
                TankFrameFlg = this.TankFrameFlg.GetValueOrDefault(),
                IsSoc = this.IsSoc,
                DeleteFlg = this.DeleteFlg,
                LastUpdatedByCd = userName
            };
        }
    }
}
