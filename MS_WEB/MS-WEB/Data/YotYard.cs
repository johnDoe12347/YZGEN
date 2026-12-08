using System;
using System.Collections.Generic;

namespace MS_WEB.Data
{
    public partial class YotYard
    {
        public int YardId { get; set; }
        public string? YardBlockId { get; set; }
        public string? YardLaneId { get; set; }
        public string? YardBayId { get; set; }
        public string? YardRowId { get; set; }
        public string? YardTierId { get; set; }
        public string? AreaDiv { get; set; }
        public string? StackStatus { get; set; }
        public int? ContainerInfoId { get; set; }
        public string? ContainerNo { get; set; }
        public string? ContainerSize { get; set; }
        public string? ContainerType { get; set; }
        public string? FreightformCd { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        public string? TerminalCd { get; set; }
    }
}
