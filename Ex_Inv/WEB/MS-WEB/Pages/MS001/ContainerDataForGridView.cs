using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS001
{
    public class ContainerDataForGridView
    {
        public ContainerDataForGridView() { }
        public ContainerDataForGridView(
            MstContainer container,
            MstPermission? permission,
            YotWorkResult? yotWorkResultIo,
             YotWorkResult? yotWorkResultVi)
        {
            ContainerInfoId = container.ContainerInfoId;
            ContainerNo = container.ContainerNo;
            ContainerSize = container.ContainerSize;
            ContainerType = container.ContainerType;
            YardLocation = container.YardLocation;
            Seal1 = container.Seal1;
            EmplacementEntryDate = permission?.EmplacementEntryDate?.ToString("yyyy/MM/dd") ?? "";
            Movement = container.Movement;
            GateOutPlanDate = permission?.GateOutPlanDate?.ToString("yyyy/MM/dd") ?? "";
            GateOutDate = yotWorkResultIo?.WorkEndDt?.ToString("yyyy/MM/dd") ?? "";
            NextTerminalCd = yotWorkResultIo?.NextTerminalCd;
            ManagementFlg = container.ManagementFlg.GetValueOrDefault() == 1;
            ReturnPreplace = container.ReturnPreplace;
            GateInDate = yotWorkResultVi?.WorkEndDt?.ToString("yyyy/MM/dd") ?? "";
            DangerFlg = container.DangerFlg.GetValueOrDefault() == 1;
            RefFlg = container.RefFlg.GetValueOrDefault() == 1;
            CurrentReeferTemp = container.CurrentReeferTemp.AddUnitTemp(container.CurrentReeferUnit);
            SetReeferTemp = container.SetReeferTemp.AddUnitTemp(container.SetReeferUnit);
            Ventilation = container.AmountOfVentilation ?? container.VentilatorOpeningDiv;
            AmountOfVentilation = container.AmountOfVentilation;
            ChartTakeoff = container.ChartTakeoff.GetValueOrDefault() == 1;
            GrossWeight = container.GrossWeight;
            AdministratorChange = container.AdministratorChange.GetValueOrDefault() == 1;
        }

        public int ContainerInfoId { get; set; }
        public bool? ManagementFlg { get; set; }
        public bool? DangerFlg { get; set; }
        public bool? RefFlg { get; set; }
        public bool? ChartTakeoff { get; set; }
        public bool? AdministratorChange { get; set; }
        public string ContainerNo { get; set; }
        public string ContainerSize { get; set; }
        public string ContainerType { get; set; }
        public string YardLocation { get; set; }
        public string Seal1 { get; set; }
        public string EmplacementEntryDate { get; set; }
        public string Movement { get; set; }
        public string GateOutPlanDate { get; set; }
        public string GateOutDate { get; set; }
        public string ReturnPreplace { get; set; }
        public string GateInDate { get; set; }
        public string CurrentReeferTemp { get; set; }
        public string SetReeferTemp { get; set; }
        public string Ventilation { get; set; }
        public string AmountOfVentilation { get; set; }
        public string? NextTerminalCd { get; set; }
        public decimal? GrossWeight { get; set; }
    }
}
