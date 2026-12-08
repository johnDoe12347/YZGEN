using MS_WEB.Data;

namespace MS_WEB.Pages.MS032
{
    public class DamageDataForRectangle
    {
        public DamageDataForRectangle() { }

        public DamageDataForRectangle(MstContainerDamageDetail containerDamageDetail)
        {
            this.Id = containerDamageDetail.Id;
            this.DamageTypeId = containerDamageDetail.DamageTypeId;
            this.XCoordinate = Decimal.ToInt32(containerDamageDetail.XCoordinate);
            this.YCoordinate = Decimal.ToInt32(containerDamageDetail.YCoordinate);
            this.Width = 60;
            this.Height = 30;
            this.NewLabel = containerDamageDetail.Label;
            this.OriginalLabel = containerDamageDetail.Label;
            Remarks = containerDamageDetail.Remarks;
        }

        public int Id { get; set; }
        public int DamageTypeId { get; set; }
        public int XCoordinate { get; set; }
        public int YCoordinate { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string NewLabel { get; set; }
        public string OriginalLabel { get; set; }
        public bool IsSelected { get; set; }
        public int DeleteFlg { get; set; }
        public string Remarks { get; set; }
    }
}
