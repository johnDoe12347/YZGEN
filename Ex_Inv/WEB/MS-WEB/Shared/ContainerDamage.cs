namespace MS_WEB.Shared
{
    public class ContainerDamage
    {
        public string Status { get; set; }
        public string Rank { get; set; }
        public string Code => Status + Rank;

        public static ContainerDamage Unknown => new("?", "?");

        public ContainerDamage()
        {
            Status = Unknown.Status;
            Rank = Unknown.Rank;
        }

        public ContainerDamage(string damageCode)
        {
            if (string.IsNullOrWhiteSpace(damageCode) || damageCode.Length != 2)
            {
                Status = Unknown.Status;
                Rank = Unknown.Rank;
                return;
            }

            Status = damageCode[0].ToString();
            Rank = damageCode[1].ToString();
        }

        public ContainerDamage(string status, string rank)
        {
            if (string.IsNullOrWhiteSpace(status) || status.Length != 1)
                Status = Unknown.Status;

            if (string.IsNullOrWhiteSpace(rank) || rank.Length != 1)
                Rank = Unknown.Rank;

            Status = status;
            Rank = rank;
        }
    }
}
