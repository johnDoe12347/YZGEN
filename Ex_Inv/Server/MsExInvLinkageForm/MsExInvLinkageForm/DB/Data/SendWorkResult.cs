using MsExInvLinkageForm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal class SendWorkResult
    {
        public YotWorkResult WorkResult { get; set; } = new YotWorkResult();
        public MstContainer ContainerInfo { get; set; } = new MstContainer();
        public MstPortschedule Portschedule { get; set; } = new MstPortschedule();
        public MstBl Bl { get; set; } = new MstBl();
        public MstBooking Booking { get; set; } = new MstBooking();
        public MsmVessel Vessel { get; set; } = new MsmVessel();
        public MsmShippingLine Shipping { get; set; } = new MsmShippingLine();
        public MstPermission Permission { get; set; } = new MstPermission();
        public MsmContainer Conatiner { get; set; } = new MsmContainer();

        public SendWorkResult(YotWorkResult workResult, MstContainer containerInfo,
            MstPortschedule portschedule, MstBl bl, MstBooking booking, MsmVessel vessel, MsmShippingLine shipping, MstPermission permission, MsmContainer container)
        {
            WorkResult = workResult;
            ContainerInfo = containerInfo;
            if (bl != null) Bl = bl;
            if (booking != null) Booking = booking;
            if (portschedule != null) Portschedule = portschedule;
            if (vessel != null) Vessel = vessel;
            if (shipping != null) Shipping = shipping;
            if (permission != null) Permission = permission;
            if (container != null) Conatiner = container;
        }
    }

    internal class SendWorkResultList : List<SendWorkResult>
    {
    }
}
