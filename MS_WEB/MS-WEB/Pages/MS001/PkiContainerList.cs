namespace MS_WEB.Pages.MS001
{
    public class PkiParamClass
    {
        public PkiParamClass() { }

        public PkiParamClass(ContainerDataForGridView containerDataForGridView)
        {
            BlId = containerDataForGridView.BlId;
            ContainerInfoId = containerDataForGridView.ContainerInfoId;
        }

        public PkiParamClass(BlDataForGridView bl)
        {
            BlId = bl.BlId;
            ContainerInfoId = Convert.ToInt32(bl?.ContainerInfoId);
        }

        public int BlId { get; set; }
        public int ContainerInfoId { get; set; }
    }
}
