using MS_WEB.Data;
using MS_WEB.Data.Link;

namespace MS_WEB.Pages.MS018
{
    public class FGProgressContainer
    {
        public FGProgressContainer(
            MstContainer container,
            List<MstPermission> permissions,
            List<MstInspection> inspections,
            ToscsvYardmap containerLocation)
        {
            _container = container;
            _permissions = permissions;
            _inspections = inspections;
            _containerLocation = containerLocation;
        }

        private MstContainer _container = new();
        private List<MstPermission> _permissions = new();
        private List<MstInspection> _inspections = new();
        private ToscsvYardmap _containerLocation = new();

        public string ShippingCd { get { return _container.ShippingCd; } }
        public string ContainerNo { get { return _container.ContainerNo; } }
        public string ContainerSize { get { return _container.ContainerSize; } }
        public string ContainerType { get { return _container.ContainerType; } }
        public string FreightformCd { get { return _container.FreightformCd; } }
        public string SealNo1 { get { return _container.Seal1; } }
        public string YardLocation { get { return FindLocation(_container.ContainerSize, _containerLocation?.Location?.Trim()); } }
        public decimal? GrossWeight { get { return _container.GrossWeight; } }

        public string PickDate
        {
            get
            {
                var permit = _permissions.FirstOrDefault();
                if (permit == null) return "";

                return permit.PickDt == null ? "" : $"{permit.PickDt:yyyy/MM/dd}";
            }
        }

        public string GateInDate
        {
            get
            {
                var permit = _permissions.FirstOrDefault();
                if (permit == null) return "";

                return permit.GateInDate == null ? "" : $"{permit.GateInDate:yyyy/MM/dd}";
            }
        }

        public string PermitDate
        {
            get
            {
                var permit = _permissions.FirstOrDefault();
                if (permit == null) return "";

                return permit.PermitDate == null ? "" : $"{permit.PermitDate:yyyy/MM/dd}";
            }
        }

        public int InspectionCount
        {
            get
            {
                return _inspections.Count(p => p.DeleteFlg == 0);
            }
        }

        public string LdListDate
        {
            get
            {
                var permit = _permissions.FirstOrDefault();
                if (permit == null) return "";

                return permit.LdListDate == null ? "" : $"{permit.LdListDate:yyyy/MM/dd}";
            }
        }

        public string LdListNo
        {
            get
            {
                var permit = _permissions.FirstOrDefault();
                if (permit == null) return "";

                return permit.LdListNo == null ? "" : permit.LdListNo;
            }
        }

        public string PermitNo
        {
            get
            {
                var permit = _permissions.FirstOrDefault();
                if (permit == null) return "";

                return permit.PermitNo == null ? "" : permit.PermitNo;
            }
        }

        private string? FindLocation(string containerSize, string location)
        {
            var containerLocation = "";

            if (!string.IsNullOrWhiteSpace(location))
            {
                if (containerSize.Equals("20"))
                {
                    containerLocation = location.Substring(0, 2) + " " + location.Substring(2, 2) + "-" + location.Substring(4, 2) + "/\u00A0\u00A0-" +
                        location.Substring(6, 1);
                }
                else if (containerSize.Equals("40"))
                {
                    containerLocation = location.Substring(0, 2) + " " + location.Substring(2, 2) + "-" + location.Substring(4, 2) + "/" +
                        (Convert.ToInt32(location.Substring(4, 2)) + 1).ToString("00") + "-" + location.Substring(6, 1);
                }
            }

            return containerLocation;
        }
    }
}
