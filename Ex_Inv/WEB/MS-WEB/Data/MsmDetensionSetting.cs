using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MS_WEB.Data
{
    [Table("MSM_DETENSION_SETTINGS")]
    public partial class MsmDetensionSetting
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }
        [Column("SHIPPING_CD")]
        [StringLength(5)]
        public string ShippingCd { get; set; } = null!;
        [Column("CONTAINER_SIZE")]
        [StringLength(2)]
        public string ContainerSize { get; set; } = null!;
        [Column("CONTAINER_TYPE")]
        [StringLength(2)]
        public string ContainerType { get; set; } = null!;
        [Column("FREETIME_START_POINT_TYPE")]
        public int? FreetimeStartPointType { get; set; }
        [Column("NUMBER_OF_FREETIME_DAYS")]
        public int? NumberOfFreetimeDays { get; set; }
        [Column("IS_COUNTED_INCLUDING_PUBLIC_HOLIDAYS")]
        public bool? IsCountedIncludingPublicHolidays { get; set; }
        [Column("IS_COUNTED_INCLUDING_SATURDAYS")]
        public bool? IsCountedIncludingSaturdays { get; set; }
        [Column("IS_OVERRIDING_SATURDAYS_AS_PUBLIC_HOLIDAYS")]
        public bool? IsOverridingSaturdaysAsPublicHolidays { get; set; }
        [Column("IS_COUNTED_INCLUDING_SUNDAYS")]
        public bool? IsCountedIncludingSundays { get; set; }
        [Column("IS_OVERRIDING_SUNDAYS_AS_PUBLIC_HOLIDAYS")]
        public bool? IsOverridingSundaysAsPublicHolidays { get; set; }
        [Column("DELETE_FLG")]
        public int? DeleteFlg { get; set; }
        [Column("LAST_UPDATED_BY_CD")]
        [StringLength(256)]
        public string? LastUpdatedByCd { get; set; }
        [Column("CREATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? CreateDt { get; set; }
        [Column("UPDATE_DT", TypeName = "timestamp without time zone")]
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
