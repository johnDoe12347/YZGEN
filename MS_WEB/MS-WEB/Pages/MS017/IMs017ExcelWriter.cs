namespace MS_WEB.Pages.MS017
{
    public interface IMs017ExcelWriter
    {
        public ValueTask<Stream> ExcelWriter(List<ContainerDetail> containerDetailsList);
    }
}
