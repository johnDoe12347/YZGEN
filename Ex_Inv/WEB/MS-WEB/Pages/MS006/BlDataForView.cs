using MS_WEB.Data;
using MS_WEB.Shared.DefaultValues;

namespace MS_WEB.Pages.MS006
{
    public class BlDataForView
    {
        public BlDataForView() { }

        public BlDataForView(MstBl mstBl)
        {
            BlId = mstBl.BlId;
            BlNo = mstBl.BlNo;
            CargoWeight = Convert.ToInt32(mstBl.CargoWeight);
            Measurement = mstBl.Measurement;
            Quantity = mstBl.Quantity;
            PackageCd = mstBl.PackageCd;
            LastUpdatedByCd = mstBl.LastUpdatedByCd;
            UpdateDt = mstBl.UpdateDt;

            foreach (var container in mstBl.Containers)
            {
                BlDataForView.FGContainer containerInfo = new BlDataForView.FGContainer();
                containerInfo.ContainerInfoId = container.ContainerInfoId;
                containerInfo.ContainerNo = container.ContainerNo;
                containerInfo.ContainerSize = container.ContainerSize;
                containerInfo.ContainerType = container.ContainerType;
                containerInfo.UpdateDt = container.UpdateDt;
                FGContainerList.Add(containerInfo);
            }
        }

        public int Id { get; set; }
        public int BlId { get; set; }
        public string BlNo { get; set; }
        public int? CargoWeight { get; set; }
        public int? Measurement { get; set; }
        public int? Quantity { get; set; }
        public string? PackageCd { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string BlNoBackgroundColor { get; set; } = DefaultColor.BackColor;
        public string CargoWeightBackgroundColor { get; set; } = DefaultColor.BackColor;
        public string MeasurementBackgroundColor { get; set; } = DefaultColor.BackColor;
        public string QuantityBackgroundColor { get; set; } = DefaultColor.BackColor;

        public List<FGContainer> FGContainerList { get; set; } = new List<FGContainer>();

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
