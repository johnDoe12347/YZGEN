using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace MS_WEB.Data
{
    public partial class MSWeb01Context : DbContext
    {
        public MSWeb01Context()
        {
        }

        public MSWeb01Context(DbContextOptions<MSWeb01Context> options)
            : base(options)
        {
        }

        public virtual DbSet<MsmCommon> MsmCommons { get; set; } = null!;
        public virtual DbSet<MsmCommonChange> MsmCommonChanges { get; set; } = null!;
        public virtual DbSet<MsmContainer> MsmContainers { get; set; } = null!;
        public virtual DbSet<MsmCustomsOffice> MsmCustomsOffices { get; set; } = null!;
        public virtual DbSet<MsmDamage> MsmDamages { get; set; } = null!;
        public virtual DbSet<MsmDamageCombination> MsmDamageCombinations { get; set; } = null!;
        public virtual DbSet<MsmDetensionSetting> MsmDetensionSettings { get; set; } = null!;
        public virtual DbSet<MsmEdicost> MsmEdicosts { get; set; } = null!;
        public virtual DbSet<MsmFunctionAuth> MsmFunctionAuths { get; set; } = null!;
        public virtual DbSet<MsmHoliday> MsmHolidays { get; set; } = null!;
        public virtual DbSet<MsmHsItem> MsmHsItems { get; set; } = null!;
        public virtual DbSet<MsmImdgUn> MsmImdgUns { get; set; } = null!;
        public virtual DbSet<MsmMenuAuth> MsmMenuAuths { get; set; } = null!;
        public virtual DbSet<MsmNotificationSetting> MsmNotificationSettings { get; set; } = null!;
        public virtual DbSet<MsmOperator> MsmOperators { get; set; } = null!;
        public virtual DbSet<MsmPort> MsmPorts { get; set; } = null!;
        public virtual DbSet<MsmRoute> MsmRoutes { get; set; } = null!;
        public virtual DbSet<MsmShippingLine> MsmShippingLines { get; set; } = null!;
        public virtual DbSet<MsmShippingLineGroup> MsmShippingLineGroups { get; set; } = null!;
        public virtual DbSet<MsmSystemMenu> MsmSystemMenus { get; set; } = null!;
        public virtual DbSet<MsmTerminal> MsmTerminals { get; set; } = null!;
        public virtual DbSet<MsmUser> MsmUsers { get; set; } = null!;
        public virtual DbSet<MsmVessel> MsmVessels { get; set; } = null!;
        public virtual DbSet<MstBl> MstBls { get; set; } = null!;
        public virtual DbSet<MstBooking> MstBookings { get; set; } = null!;
        public virtual DbSet<MstContainer> MstContainers { get; set; } = null!;
        public virtual DbSet<MstDamage> MstDamages { get; set; } = null!;
        public virtual DbSet<MstForwarding> MstForwardings { get; set; } = null!;
        public virtual DbSet<MstInspection> MstInspections { get; set; } = null!;
        public virtual DbSet<MstNacc> MstNaccs { get; set; } = null!;
        public virtual DbSet<MstPermission> MstPermissions { get; set; } = null!;
        public virtual DbSet<MstPortschedule> MstPortschedules { get; set; } = null!;
        public virtual DbSet<MstShippingChange> MstShippingChanges { get; set; } = null!;
        public virtual DbSet<MstShippingChangeCntr> MstShippingChangeCntrs { get; set; } = null!;
        public virtual DbSet<MsvAdminchangeNotificationNoSeq> MsvAdminchangeNotificationNoSeqs { get; set; } = null!;
        public virtual DbSet<YotEir> YotEirs { get; set; } = null!;
        public virtual DbSet<YotPlacard> YotPlacards { get; set; } = null!;
        public virtual DbSet<YotWorkResult> YotWorkResults { get; set; } = null!;
        public virtual DbSet<YotWorkSchedule> YotWorkSchedules { get; set; } = null!;
        public virtual DbSet<YotYard> YotYards { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Name=ConnectionStrings:Application");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MsmCommon>(entity =>
            {
                entity.HasKey(e => new { e.CommonDiv, e.CommonCd });
            });

            modelBuilder.Entity<MsmCommonChange>(entity =>
            {
                entity.HasKey(e => new { e.CommonDiv, e.CommonCd });
            });

            modelBuilder.Entity<MsmCustomsOffice>(entity =>
            {
                entity.Property(e => e.CustomCd).ValueGeneratedNever();
            });

            modelBuilder.Entity<MsmDamage>(entity =>
            {
                entity.HasKey(e => new { e.DamagePartsContentsDiv, e.DamagePartsContentsCd });
            });

            modelBuilder.Entity<MsmDamageCombination>(entity =>
            {
                entity.HasKey(e => new { e.DamagePointCd, e.DamagePartsCd, e.DamageContentsCd });
            });

            modelBuilder.Entity<MsmFunctionAuth>(entity =>
            {
                entity.HasKey(e => new { e.UserCd, e.FunctionCd, e.AuthCd });
            });

            modelBuilder.Entity<MsmHoliday>(entity =>
            {
                entity.HasKey(e => new { e.Name, e.Date });
            });

            modelBuilder.Entity<MsmImdgUn>(entity =>
            {
                entity.HasKey(e => new { e.ImdgUnDiv, e.ImdgUnCd });
            });

            modelBuilder.Entity<MsmMenuAuth>(entity =>
            {
                entity.HasKey(e => new { e.SpecifyKind, e.UseCd, e.MenuCd });
            });

            modelBuilder.Entity<MstShippingChangeCntr>(entity =>
            {
                entity.HasKey(e => new { e.ShippingChangeId, e.ContainerInfoId })
                    .HasName("PK_MST_SHIPPING_CHANGE_CNTR_1");
            });

            modelBuilder.Entity<MsvAdminchangeNotificationNoSeq>(entity =>
            {
                entity.ToView("MSV_ADMINCHANGE_NOTIFICATION_NO_seq");
            });

            modelBuilder.HasSequence("MST_CONTAINER_ADMINCHANGE_NOTIFICATION_NO_seq")
                .HasMax(9999)
                .IsCyclic();

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
