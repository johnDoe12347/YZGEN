namespace MS_WEB.Pages.MS133
{
    public class ContainerDataForGridView
    {
        public int ContainerInfoId { get; set; }
        public string? ContainerNo { get; set; }
        public string? ContainerSize { get; set; }
        public string? ContainerType { get; set; }
        public string? ContainerHeight { get; set; }
        public int PermitId { get; set; }
        public bool GateOutWhetherFlg { get; set; } = false;
        public bool? BlDivision { get; set; }
        public bool? AsDryFlg { get; set; }
        public bool? Precool { get; set; }
        public bool? DangerFlg { get; set; }
        public bool? OverSizeFlg { get; set; }
        //public int? VanFlg { get; set; }
        public string? CountContainer { get; set; }
        public string? CountContainerRemaining { get; set; }
        public string? TransportationDestination { get; set; }
        public string? LdCy { get; set; }
        public string? Remarks { get; set; }

        public ContainerDataForGridView Clone()
        {
            return new ContainerDataForGridView
            {
                ContainerInfoId = this.ContainerInfoId,
                ContainerNo = this.ContainerNo,
                ContainerSize = this.ContainerSize,
                ContainerType = this.ContainerType,
                ContainerHeight = this.ContainerHeight,
                PermitId = this.PermitId,
                GateOutWhetherFlg = this.GateOutWhetherFlg,
                BlDivision = this.BlDivision,

                AsDryFlg = this.AsDryFlg,
                Precool = this.Precool,
                DangerFlg = this.DangerFlg,
                OverSizeFlg = this.OverSizeFlg,
                //VanFlg = this.VanFlg,
                TransportationDestination = this.TransportationDestination,
                LdCy = this.LdCy,
                Remarks = this.Remarks
            };
        }
    }
}
