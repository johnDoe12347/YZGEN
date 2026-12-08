using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS031
{
    public class ContainerInfoForSearch
    {
        public ContainerInfoForSearch() { }

        public ContainerInfoForSearch(MstContainer mstContainer, MsmContainer msmContainer, MsmVessel msmVessel, MstPortschedule mstPortSchedule, MsmShippingLine msmShippingLine,YotWorkResult yotWorkResult)
        {
            ContainerNo = mstContainer.ContainerNo;
            YardLocation = yotWorkResult?.LocationTo;
            ContainerSize = mstContainer.ContainerSize;
            ContainerHeight = mstContainer.ContainerHeight;
            ContainerType = mstContainer.ContainerType;
            StatusValue = ChangeInventoryStatusCode(mstContainer.InventoryStatus);
            TareWeight = (msmContainer.TareWeight.HasValue) ? Convert.ToInt32(msmContainer.TareWeight) : new Nullable<int>();
            MarukanFlg = msmContainer.MarukanFlg == 1;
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

        private int ChangeInventoryStatusCode(string inventoryStatus)
        {
            int inventoryCheckValue = 0;
            if (!string.IsNullOrWhiteSpace(inventoryStatus))
            {
                string inventoryStatusCode = inventoryStatus.Substring(0, 1);

                if (inventoryStatusCode == "I")
                    inventoryCheckValue = 1;
                else if (inventoryStatusCode == "E")
                    inventoryCheckValue = 2;
                else if (inventoryStatusCode == "V")
                    inventoryCheckValue = 3;
            }
            return inventoryCheckValue;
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
    }
}
