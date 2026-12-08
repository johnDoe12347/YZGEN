using MS_WEB.Data;

namespace MS_WEB.Pages.MS020
{
    public class FGProgressContainer
    {

        public FGProgressContainer(
            MstContainer container,
            List<MstPermission> permissions,
            List<MstInspection> inspections,
            YotWorkResult workResultVO,
            YotWorkResult workResultEI)
        {
            _container = container;
            _permissions = permissions;
            _inspections = inspections;
            _workResultVO = workResultVO;
            _workResultEI = workResultEI;
        }

        private MstContainer _container = new();
        private List<MstPermission> _permissions = new();
        private List<MstInspection> _inspections = new();
        private YotWorkResult _workResultVO = new();
        private YotWorkResult _workResultEI = new();


        public string ContainerNo { get { return _container.ContainerNo; } }
        public string ContainerSize { get { return _container.ContainerSize; } }
        public string ContainerType { get { return _container.ContainerType; } }

        public string GateOutDate
        {
            get
            {
                if (_workResultVO == null) return "";
                return _workResultVO.WorkEndDt == null ? "" : $"{_workResultVO.WorkEndDt:yyyy/MM/dd}";
            }
        }

        public string GateInDate
        {
            get
            {
                if (_workResultEI == null) return "";
                return _workResultEI.WorkEndDt == null ? "" : $"{_workResultEI.WorkEndDt:yyyy/MM/dd}";
            }
        }

        public string EpDate
        {
            get
            {
                var permit = _permissions.FirstOrDefault();
                if (permit == null || permit.EpPermitFlg != 1) return "";

                return permit.PermitDate == null ? "" : $"{permit.PermitDate:yyyy/MM/dd}";
            }
        }

        public string InspectionCount
        {
            get
            {
                var planCnt = _inspections.Count;
                var resultCnt = _inspections.Count(p => p.InspectionCompletionFlg == 1);
                return $"{resultCnt}/{planCnt}";
            }
        }
    }
}
