using MS_WEB.Data;
using MS_WEB.Data.Cts;
using MS_WEB.Data.Link;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS031
{
    public class ContainerInfoForSearch
    {
        public ContainerInfoForSearch() { }

        public ContainerInfoForSearch(MstContainer mstContainer, MsmContainer msmContainer, MsmVessel msmVessel, MstPortschedule mstPortSchedule, MsmShippingLine msmShippingLine, CtstWorkResult ctstWorkResult, ToscsvYardmap containerLocation)
        {
            ContainerNo = mstContainer.ContainerNo;
            YardLocation = ReviseLocationTo(containerLocation?.Location, mstContainer.ContainerSize);
            ContainerSize = mstContainer.ContainerSize;
            ContainerHeight = mstContainer.ContainerHeight;
            ContainerType = mstContainer.ContainerType;
            StatusValue = ChangeStatusCode(mstContainer.ImpOrExp.GetValueOrDefault());
            TareWeight = msmContainer?.TareWeight != null ? Convert.ToInt32(msmContainer?.TareWeight) : new Nullable<int>();
            MarukanFlg = msmContainer?.MarukanFlg == 1;
            VesselCd = msmVessel.VesselCd;
            VesselNmJpn = msmVessel.VesselNmJpn;
            VoyageNo = mstContainer.VoyageNo;
            ShippingCd = mstContainer.ShippingCd;
            ShippingNmJpn = mstContainer.ShippingNmJpn;
            OperatorNmJpn = mstContainer.OperatorNmJpn;
            BackColorShippingLine = msmShippingLine.BackColor;
            TextColorShippingLine = msmShippingLine.TextColor;
            TextColor = msmVessel.TextColor;
            BackColor = msmVessel.BackColor;

            if (mstContainer.ImpOrExp == 1)
            {
                TextColorVoy = mstPortSchedule.TextColorImp;
                BackColorVoy = mstPortSchedule.BackColorImp;
            }
            else if (mstContainer.ImpOrExp == 2)
            {
                TextColorVoy = mstPortSchedule.TextColorExp;
                BackColorVoy = mstPortSchedule.BackColorExp;
            }
        }

        private int ChangeStatusCode(int inventoryStatus)
        {
            int statusCheckValue = 3;

            if (inventoryStatus == 1)
                statusCheckValue = 1;
            else if (inventoryStatus == 2)
                statusCheckValue = 2;

            return statusCheckValue;
        }

        public string ContainerNo { get; set; }
        public string YardLocation { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string ContainerHeight { get; set; }
        public int StatusValue { get; set; }
        public int? TareWeight { get; set; }
        public bool MarukanFlg { get; set; }
        public string VesselCd { get; set; }
        public string VesselNmJpn { get; set; }
        public string VoyageNo { get; set; }
        public string ShippingCd { get; set; }
        public string ShippingNmJpn { get; set; }
        public string OperatorNmJpn { get; set; }
        private string _textColor { get; set; }
        private string _backColor { get; set; }
        private string _textColorVoy { get; set; }
        private string _backColorVoy { get; set; }
        private string _textColorShip { get; set; }
        private string _backColorShip { get; set; }

        public string TextColor
        {
            get
            {
                return String.IsNullOrWhiteSpace(_textColor) ? DefaultColor.TextColor : _textColor;
            }
            set
            {
                _textColor = value;
            }
        }

        public string BackColor
        {
            get
            {
                return String.IsNullOrWhiteSpace(_backColor) ? DefaultColor.BackColor : _backColor;
            }
            set
            {
                _backColor = value;
            }
        }

        public string TextColorVoy
        {
            get
            {
                return String.IsNullOrWhiteSpace(_textColorVoy) ? DefaultColor.TextColor : _textColorVoy;
            }
            set
            {
                _textColorVoy = value;
            }
        }

        public string BackColorVoy
        {
            get
            {
                return String.IsNullOrWhiteSpace(_backColorVoy) ? DefaultColor.BackColor : _backColorVoy;
            }
            set
            {
                _backColorVoy = value;
            }
        }

        public string TextColorShippingLine
        {
            get
            {
                return String.IsNullOrWhiteSpace(_textColorShip) ? DefaultColor.TextColor : _textColorShip;
            }
            set
            {
                _textColorShip = value;
            }
        }

        public string BackColorShippingLine
        {
            get
            {
                return String.IsNullOrWhiteSpace(_backColorShip) ? DefaultColor.BackColor : _backColorShip;
            }
            set
            {
                _backColorShip = value;
            }
        }

        private string ReviseLocationTo(string locationTo, string containerSize)
        {
            var yardLocation = string.Empty;

            if (string.IsNullOrWhiteSpace(locationTo))
                return yardLocation;

            if (containerSize.StartsWith("4"))
            {
                yardLocation = locationTo.Substring(0, 2) + " " + locationTo.Substring(2, 2) + "-" + locationTo.Substring(4, 2) + "/"
                    + (Convert.ToInt32(locationTo.Substring(4, 2)) + 1).ToString("00") + "-" + locationTo.Substring(6);
            }
            else if (containerSize.StartsWith("2"))
            {
                yardLocation = locationTo.Substring(0, 2) + " " + locationTo.Substring(2, 2) + "-" + locationTo.Substring(4, 2) + "/\u00A0\u00A0"
                    + "-" + locationTo.Substring(6);
            }

            return yardLocation;
        }
    }
}
