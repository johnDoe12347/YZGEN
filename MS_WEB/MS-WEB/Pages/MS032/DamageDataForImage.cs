using MS_WEB.Data;

namespace MS_WEB.Pages.MS032
{
    public class DamageDataForImage
    {
        public string ImageName { get; set; }
        public int ContainerDamageId { get; set; }
        public string ContainerNo { get; set; }
        public int DamageLevelId { get; set; }
        public string DamageSurfaceCode { get; set; }
        public string ImageData { get; set; }
        public List<DamageDataForRectangle> DamageDataForRectangleList { get; set; } = new List<DamageDataForRectangle>();

        public MstContainerDamage ConvertToMstContainerDamage(string userName)
        {
            return new MstContainerDamage
            {
                ContainerNo = this.ContainerNo,
                DamageLevelId = this.DamageLevelId,
                DeleteFlg = 0,
                LastUpdatedByCd = userName,
                CreateDt = DateTime.Now
            };
        }
    }
}
