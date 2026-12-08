using MS_WEB.Data;

namespace MS_WEB.Pages.MS182
{
    public class StatusChangeContainer
    {
        public ContainerDamage Damage { get; set; }
        public MstContainer MstContainer { get; private set; }
        public MstPortschedule? MstPortschedule { get; private set; }
        public MstBl? MstBl { get; private set; }
        public MstBooking? MstBooking { get; private set; }
        public YotWorkResult? YotWorkResult { get; private set; }
        public string VesselCode
            => MstPortschedule?.VesselCd ?? "";
        public string ImpVoyageNo
            => MstPortschedule?.ImpVoyageNo ?? "";
        public string ExpVoyageNo
            => MstPortschedule?.ExpVoyageNo ?? "";
        public string BlNo
            => MstBl?.BlNo ?? "";
        public string BookingNo
            => MstBooking?.BookingNo ?? "";

        private StatusChangeContainer(StatusChangeContainer statusChangeContainer)
            : this(statusChangeContainer.MstContainer, statusChangeContainer.MstPortschedule, statusChangeContainer.MstBl, statusChangeContainer.MstBooking, statusChangeContainer.YotWorkResult)
        {
        }

        public StatusChangeContainer(MstContainer container, MstPortschedule? portschedule = null, MstBl? bl = null, MstBooking? booking = null, YotWorkResult? yotWorkResult = null)
        {
            MstContainer = container;
            MstPortschedule = portschedule;
            MstBl = bl;
            MstBooking = booking;
            YotWorkResult = yotWorkResult;
            Damage = container.RankCd is null ? ContainerDamage.Error : new(container.RankCd);
        }

        public StatusChangeContainer Clone() => new(this);
    }

    public record ContainerDamage
    {
        public string Status { get; init; }
        public string Rank { get; init; }
        public string Code => Status + Rank;
        public static ContainerDamage Error => new("?", "?");

        public ContainerDamage(string damageCode)
        {
            if (damageCode.Length != 2)
            {
                Status = Error.Status;
                Rank = Error.Rank;
                return;
            }

            Status = damageCode[0].ToString();
            Rank = damageCode[1].ToString();
        }

        public ContainerDamage(string status, string rank)
        {
            if (status.Length != 1)
                throw new ArgumentException();

            if (rank.Length != 1)
                throw new ArgumentException();

            Status = status;
            Rank = rank;
        }
    }
}
