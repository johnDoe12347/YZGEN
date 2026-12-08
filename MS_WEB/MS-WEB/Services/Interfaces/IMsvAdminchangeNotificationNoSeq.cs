namespace MS_WEB.Services.Interfaces
{
    public interface IMsvAdminchangeNotificationNoSeq
    {
        public ValueTask<long> GetSequenceAsync();
    }
}
