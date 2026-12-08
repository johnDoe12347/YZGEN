using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS195
{
    public class BlSplitDataForView
    {
        public BlSplitDataForView() { }

        public BlSplitDataForView(MstBl mstBl, List<MstContainer> mstContainerList, string lastUpdatedByCd)
        {
            OrigBl = mstBl;
            PortScheduleId = mstBl.PortScheduleId ?? 0;
            BlId = mstBl.BlId;
            BlNo = mstBl.BlNo;
            LastUpdatedByCd = lastUpdatedByCd;
            UpdateDt = mstBl.UpdateDt;

            foreach (var container in mstContainerList)
            {
                OrigContainerList.Add(container);
                BlSplitDataForView.FGContainer containerInfo = new BlSplitDataForView.FGContainer();
                containerInfo.ContainerInfoId = container.ContainerInfoId;
                containerInfo.ContainerNo = container.ContainerNo;
                containerInfo.ContainerSize = container.ContainerSize;
                containerInfo.ContainerType = container.ContainerType;
                containerInfo.UpdateDt = container.UpdateDt;
                FGContainerList.Add(containerInfo);
            }
        }

        public int Id { get; set; }
        public int PortScheduleId { get; set; }
        public int BlId { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public string BlNo { get; set; }
        public string BlNoBackgroundColor { get; set; } = DefaultColor.BackColor;
        public DateTime? UpdateDt { get; set; }
        public List<FGContainer> FGContainerList { get; set; } = new List<FGContainer>();
        public MstBl OrigBl { get; set; }
        public List<MstContainer> OrigContainerList { get; set; } = new List<MstContainer>();

        public class FGContainer
        {
            public int ContainerInfoId { get; set; }
            public string? ContainerNo { get; set; }
            public string? ContainerSize { get; set; }
            public string? ContainerType { get; set; }
            public DateTime? UpdateDt { get; set; }
        }
    }
}
