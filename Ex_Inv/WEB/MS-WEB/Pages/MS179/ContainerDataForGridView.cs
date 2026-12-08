using MS_WEB.Data;

namespace MS_WEB.Pages.MS179
{
    public class ContainerDataForGridView
    {
        public ContainerDataForGridView() { }

        public ContainerDataForGridView(MsmContainer container)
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
            IsMarukan = container.MarukanFlg == 1;
            DeleteFlg = container.DeleteFlg;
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
        public bool IsMarukan { get; set; }
        public int? DeleteFlg { get; set; }
        public string OwnereShipValue { get; set; }
        public string ApplicableTreatyValue { get; set; }
        public string VanningFormValue { get; set; }
        public string ShippingNmJpn { get; set; }
        private int? _tareWeight { get; set; }
        private int? _maxGrossWeight { get; set; }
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
                IsMarukan = this.IsMarukan,
                DeleteFlg = this.DeleteFlg,
                OwnereShipValue = this.OwnereShipValue,
                ApplicableTreatyValue = this.ApplicableTreatyValue,
                VanningFormValue = this.VanningFormValue,
                ShippingNmJpn = this.ShippingNmJpn
            };
        }

        public MsmContainer ConvertToMsmContainer()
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
                MarukanFlg = this.IsMarukan ? 1 : 0,
                DeleteFlg = this.DeleteFlg
            };
        }
    }
}
