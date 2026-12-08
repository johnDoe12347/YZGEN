using MS_WEB.Data;

namespace MS_WEB.Pages.MS005
{
    public class FGProgressContainer
    {
        public FGProgressContainer(MstContainer container, List<MstPermission> permissions, List<MstInspection> inspections,List<YotWorkResult> yotWorkResults)
        {
            _container = container;
            _permissions = permissions;
            _inspections = inspections;
            _yotWorkResults = yotWorkResults;
        }

        private MstContainer _container = new();
        private List<MstPermission> _permissions = new();
        private List<MstInspection> _inspections = new();
        private List<YotWorkResult> _yotWorkResults = new();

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
                return permit.DsListDate == null ? "" : $"{permit.DsListDate:yyyy/MM/dd}";
            }
        }

        public string? InspectionCompletionCount { get { return $"{_inspections.Count(x => x.InspectionCompletionDate != null)} /{_inspections.Count()}"; } }

        public string? GateOutDate
        {
            get
            {
                var yotWorkResult = _yotWorkResults.Find(c => c.OperationCd == "IO");
                if (yotWorkResult?.OperationCd != "IO") return "";
                return yotWorkResult?.WorkEndDt == null ? "" : $"{yotWorkResult.WorkEndDt:yyyy/MM/dd}";
            }
        }

        public string? GateInDate
        {
            get
            {
                var yotWorkResult = _yotWorkResults.Find(c => c.OperationCd == "VI");
                if (yotWorkResult?.OperationCd != "VI") return "";
                return yotWorkResult?.WorkEndDt == null ? "" : $"{yotWorkResult.WorkEndDt:yyyy/MM/dd}";
            }
        }
    }
}