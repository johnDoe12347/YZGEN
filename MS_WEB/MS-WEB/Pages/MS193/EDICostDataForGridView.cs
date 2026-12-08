using MS_WEB.Data;

namespace MS_WEB.Pages.MS193
{
    public class EDICostDataForGridView
    {
        public EDICostDataForGridView() { }

        public EDICostDataForGridView(MsmEdicost ediCost)
        {
            Id = ediCost.Id;
            DocumentKind = ediCost.DocumentKind;
            CostCode = ediCost.CostCode;
            Price = ediCost.Price;
            Description = ediCost.Description;
            ContainerSize = ediCost.ContainerSize;
            ContainerType = ediCost.ContainerType;
            FreightFormCd = ediCost.FreightformCd;
            IsReefer = ediCost.IsReefer.GetValueOrDefault();
            InventoryStatus = ediCost.InventoryStatus;
            Delivery = ediCost.Delivery;
            Yard = ediCost.Yard;
            Destination = ediCost.Destination;
        }

        public int Id { get; set; }
        public int? DocumentKind { get; set; }
        public string CostCode { get; set; }
        public int? Price { get; set; }
        public string Description { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string FreightFormCd { get; set; }
        public bool? IsReefer { get; set; }
        public string InventoryStatus { get; set; }
        public string Delivery { get; set; }
        public string Yard { get; set; }
        public string Destination { get; set; }
        public int? DeleteFlg { get; set; } = 0;

        public MsmEdicost ConvertToMsmEdiCost(string userName)
        {
            return new MsmEdicost
            {
                Id = this.Id,
                DocumentKind = this.DocumentKind,
                CostCode = this.CostCode,
                Price = this.Price,
                Description = this.Description,
                ContainerSize = this.ContainerSize,
                ContainerType = this.ContainerType,
                FreightformCd = this.FreightFormCd,
                IsReefer = this.IsReefer,
                InventoryStatus = this.InventoryStatus,
                Delivery = this.Delivery,
                Yard = this.Yard,
                Destination = this.Destination,
                LastUpdatedByCd = userName,
                DeleteFlg = this.DeleteFlg
            };
        }

        public EDICostDataForGridView Clone()
        {
            return new EDICostDataForGridView
            {
                Id = this.Id,
                DocumentKind = this.DocumentKind,
                CostCode = this.CostCode,
                Price = this.Price,
                Description = this.Description,
                ContainerSize = this.ContainerSize,
                ContainerType = this.ContainerType,
                FreightFormCd = this.FreightFormCd,
                IsReefer = this.IsReefer,
                InventoryStatus = this.InventoryStatus,
                Delivery = this.Delivery,
                Yard = this.Yard,
                Destination = this.Destination,
                DeleteFlg = this.DeleteFlg
            };
        }
    }
}
