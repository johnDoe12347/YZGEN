using MS_WEB.Data;

namespace MS_WEB.Pages.N2027
{
    public class ContainerInformation
    {
        public ContainerInformation() { }

        public ContainerInformation(MsmContainer msmContainer, MstContainer mstContainer, MsmNaccsTypeChange naccsTypeChange, MstBooking mstBooking, MsmShippingLine msmShippingLine)
        {
            var emtpy = "E";
            var full = "F";

            this.ContainerNo = mstContainer.ContainerNo?.Length > 12 ? mstContainer.ContainerNo.Substring(0, 12) : mstContainer.ContainerNo;
            this.BookingNo = mstBooking.BookingNo;

            if (mstContainer.FreightformCd == emtpy)
                this.FreightformCd = "4";
            else if (mstContainer.FreightformCd == full)
                this.FreightformCd = "5";
            else
                this.FreightformCd = "";

            if (mstBooking?.OnceLandFlg.GetValueOrDefault() == 1)
                this.RegistrationNotRequired = "T";
            else if (mstBooking?.CoastalTransportFlg.GetValueOrDefault() == 1)
                this.RegistrationNotRequired = "X";
            else
                this.RegistrationNotRequired = "";

            this.NaccsContainerSizeCd = naccsTypeChange.NaccsContainerSizeCd + naccsTypeChange.NaccsContainerHeightCd;
            this.NaccsContainerTypeCd = naccsTypeChange.NaccsContainerTypeCd;

            if (msmContainer?.MarukanFlg.GetValueOrDefault() == 1)
                this.Marukan = "2";
            else
                this.Marukan = "";

            this.ContainerAdministrator = msmShippingLine?.NaccsCd;
        }

        public string? ContainerNo { get; set; }
        public string? BookingNo { get; set; }
        public string? FreightformCd { get; set; }
        public string? CargoConvention { get; set; }
        public string? RegistrationNotRequired { get; set; }
        public string? NaccsContainerSizeCd { get; set; }
        public string? NaccsContainerTypeCd { get; set; }
        public string? Marukan { get; set; }
        public string? ContainerAdministrator { get; set; }

        public MstNaccsContainer ConvertToMstNaccsContainer(string operatorCd)
        {
            return new MstNaccsContainer
            {
                ReqGroupId = 1,
                OperatorCd = operatorCd,
                NaccsCd = "CLR",
                Cno = this.ContainerNo,
                Bkn = this.BookingNo,
                Blk = this.CargoConvention,
                Nol = this.RegistrationNotRequired,
                Efg = this.FreightformCd,
                Siz = this.NaccsContainerSizeCd,
                Typ = this.NaccsContainerTypeCd,
                Jpn = this.Marukan,
                Cmd = this.ContainerAdministrator,
                LastUpdatedByCd = "CLR_UI",
                CreateDt = DateTime.Now,
                UpdateDt = DateTime.Now
            };
        }
    }
}
