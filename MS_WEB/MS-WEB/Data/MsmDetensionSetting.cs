using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MS_WEB.Data
{
    public partial class MsmDetensionSetting
    {
        public int Id { get; set; }
        public string ShippingCd { get; set; } = null!;
        public string ContainerSize { get; set; } = null!;
        public string ContainerType { get; set; } = null!;
        public int? FreetimeStartPointType { get; set; }
        public int? NumberOfFreetimeDays { get; set; }
        public bool? IsCountedIncludingPublicHolidays { get; set; }
        public bool? IsCountedIncludingSaturdays { get; set; }
        public bool? IsOverridingSaturdaysAsPublicHolidays { get; set; }
        public bool? IsCountedIncludingSundays { get; set; }
        public bool? IsOverridingSundaysAsPublicHolidays { get; set; }
        public int? DeleteFlg { get; set; }
        public string? LastUpdatedByCd { get; set; }
        public DateTime? CreateDt { get; set; }
        public DateTime? UpdateDt { get; set; }
        [NotMapped]
        public bool IsNotCountedIncludingPublicHolidays
        {
            get => !IsCountedIncludingPublicHolidays.GetValueOrDefault();
            set => IsCountedIncludingPublicHolidays = !value;
        }
        [NotMapped]
        public bool IsNotCountedIncludingSaturdays
        {
            get => !IsCountedIncludingSaturdays.GetValueOrDefault();
            set => IsCountedIncludingSaturdays = !value;
        }
        [NotMapped]
        public bool IsNotCountedIncludingSundays
        {
            get => !IsCountedIncludingSundays.GetValueOrDefault();
            set => IsCountedIncludingSundays = !value;
        }


        public bool Equals(MsmDetensionSetting other)
        {
            if (other is null)
                return false;

            return this.ShippingCd == other.ShippingCd
                && this.ContainerSize == other.ContainerSize
                && this.ContainerType == other.ContainerType;
        }

        public override bool Equals(object obj)
        {
            if (obj is null) return false;
            return Equals(obj as MsmDetensionSetting);
        }

        public override int GetHashCode()
        {
            return (ShippingCd, ContainerSize, ContainerType).GetHashCode();
        }
    }
}
