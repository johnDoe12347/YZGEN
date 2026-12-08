namespace MS_WEB.Pages.MS192
{
    public class ExportExcelData
    {
        public ExportExcelData(ContainerList containerList, int rowNumber, bool memoFlg)
        {
            RowNumber = rowNumber;
            _shippingName = containerList.ShippingName;
            ContainerNumber = containerList.ContainerNo;
            ContainerSize = containerList.ContainerSize;
            ContainerType = containerList.ContainerType;
            PermitTariffNm = containerList.PermitTariffNm;
            PermitDate = string.IsNullOrEmpty(containerList.PermitDate) ? "" : Convert.ToDateTime(containerList.PermitDate).ToString("yyyy/M/d");
            PermitNo = containerList.PermitNo;
            ReExportPeriodFrom = string.IsNullOrEmpty(containerList.ReExportPeriodFrom) ? "" : Convert.ToDateTime(containerList.ReExportPeriodFrom).ToString("yyyy/M/d");
            ReExportPeriodTo = string.IsNullOrEmpty(containerList.ReExportPeriodTo) ? "" : Convert.ToDateTime(containerList.ReExportPeriodTo).ToString("yyyy/M/d");
            DeliveryDate = string.IsNullOrEmpty(containerList.DeliveryDate) ? "" : Convert.ToDateTime(containerList.DeliveryDate).ToString("yyyy/M/d"); 
            FactsOfDomesticTransportExists =  containerList.FactsOfDomesticTransportExists;
            ConsigneeNm = memoFlg == true ? "" : containerList.ConsigneeNm;
        }

        public int RowNumber { get; set; }
        public string ContainerNumber { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string PermitTariffNm { get; set; }
        public string PermitDate { get; set; }
        public string PermitNo { get; set; }
        public string ReExportPeriodFrom { get; set; }
        public string ReExportPeriodTo { get; set; }
        public string DeliveryDate { get; set; }
        public string FactsOfDomesticTransportExists { get; set; }
        public string ConsigneeNm { get; set; }

        private string _shippingName;

        public string GetShippingName()
        {
            return _shippingName;
        }
    }
}
