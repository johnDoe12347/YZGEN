using MS_WEB.Data;
using MS_WEB.Data.Cts;

namespace MS_WEB.Pages.MS005
{
    public class FGProgressContainer
    {
        public FGProgressContainer(MstContainer container, List<MstPermission> permissions, string yardLocation, CtstWorkResult ctstWork, List<MstInspection> inspections)
        {
            _container = container;
            _permissions = permissions;
            _inspections = inspections;
            _ctstWork = ctstWork;
            _yardLocation = yardLocation;
        }

        private MstContainer _container = new();
        private List<MstPermission> _permissions = new();
        private List<MstInspection> _inspections = new();
        private CtstWorkResult _ctstWork;
        private string _yardLocation;

        public string? ShippingCd
        {
            get
            {
                return _container.ShippingCd;
            }
        }

        public string? ContainerNo
        {
            get
            {
                return _container.ContainerNo;
            }
        }

        public string? ContainerSize
        {
            get
            {
                return _container.ContainerSize;
            }
        }

        public string? ContainerType
        {
            get
            {
                return _container.ContainerType;
            }
        }

        public string? DsListDate
        {
            get
            {
                var permit = _permissions.FirstOrDefault();
                if (permit == null) return "";
                return permit.DsListDate != null ? $"{permit.DsListDate:yyyy/MM/dd}" : "";
            }
        }

        public string? InspectionCount
        {
            get
            {
                return $"{_inspections.Count(x => x.DeleteFlg.GetValueOrDefault() == 0)}";
            }
        }

        public string? GateOutDate
        {
            get
            {
                var permit = _permissions.FirstOrDefault();
                if (permit?.GateOutDate != null)
                    return permit.GateOutDate?.ToString("yyyy/MM/dd");
                else
                    return _ctstWork?.VehicleWorkEndToDt?.ToString("yyyy/MM/dd") ?? "";
            }
        }

        public string? GateInDate
        {
            get
            {
                var permit = _permissions.FirstOrDefault();
                if (permit?.EmptyGateInFlg == 1)
                    return permit.GateInDate?.ToString("yyyy/MM/dd");
                else return "";
            }
        }

        public string? FreightformCd
        {
            get
            {
                return _container.FreightformCd;
            }
        }

        public decimal? GrossWeight
        {
            get
            {
                return _container.GrossWeight;
            }
        }

        public string? Seal1
        {
            get
            {
                return _container.Seal1;
            }
        }

        public string? YardLocation
        {
            get
            {
                var permit = _permissions.FirstOrDefault();
                if (permit == null) return "";
                return permit.GateOutDate == null && _ctstWork?.VehicleWorkEndToDt == null ? _yardLocation : "";
            }
        }

        public string? IcoltPermissionDate
        {
            get
            {
                var permit = _permissions.FirstOrDefault();
                if (permit == null) return "";
                return permit.IcoltPermissionDate?.ToString("yyyy/MM/dd") ?? "";
            }
        }
    }
}
