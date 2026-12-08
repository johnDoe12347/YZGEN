using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace MS_WEB.Data
{
    public partial class AomiMsContext : DbContext
    {
        public AomiMsContext()
        {
        }

        public AomiMsContext(DbContextOptions<AomiMsContext> options)
            : base(options)
        {
        }

        public virtual DbSet<MsmBerth> MsmBerths { get; set; } = null!;
        public virtual DbSet<MsmBit> MsmBits { get; set; } = null!;
        public virtual DbSet<MsmCommon> MsmCommons { get; set; } = null!;
        public virtual DbSet<MsmCommonChange> MsmCommonChanges { get; set; } = null!;
        public virtual DbSet<MsmContainer> MsmContainers { get; set; } = null!;
        public virtual DbSet<MsmCustomsOffice> MsmCustomsOffices { get; set; } = null!;
        public virtual DbSet<MsmDamage> MsmDamages { get; set; } = null!;
        public virtual DbSet<MsmDamageCombination> MsmDamageCombinations { get; set; } = null!;
        public virtual DbSet<MsmDamageLevel> MsmDamageLevels { get; set; } = null!;
        public virtual DbSet<MsmDamageType> MsmDamageTypes { get; set; } = null!;
        public virtual DbSet<MsmDemurrageFreeTime> MsmDemurrageFreeTimes { get; set; } = null!;
        public virtual DbSet<MsmDemurragePrice> MsmDemurragePrices { get; set; } = null!;
        public virtual DbSet<MsmDetensionSetting> MsmDetensionSettings { get; set; } = null!;
        public virtual DbSet<MsmDkTypeChange> MsmDkTypeChanges { get; set; } = null!;
        public virtual DbSet<MsmDray> MsmDrays { get; set; } = null!;
        public virtual DbSet<MsmEdicost> MsmEdicosts { get; set; } = null!;
        public virtual DbSet<MsmForwarder> MsmForwarders { get; set; } = null!;
        public virtual DbSet<MsmFunctionAuth> MsmFunctionAuths { get; set; } = null!;
        public virtual DbSet<MsmGantryCrane> MsmGantryCranes { get; set; } = null!;
        public virtual DbSet<MsmGate> MsmGates { get; set; } = null!;
        public virtual DbSet<MsmHoliday> MsmHolidays { get; set; } = null!;
        public virtual DbSet<MsmHsItem> MsmHsItems { get; set; } = null!;
        public virtual DbSet<MsmImdgUn> MsmImdgUns { get; set; } = null!;
        public virtual DbSet<MsmMenuAuth> MsmMenuAuths { get; set; } = null!;
        public virtual DbSet<MsmMonitoringTiming> MsmMonitoringTimings { get; set; } = null!;
        public virtual DbSet<MsmNaccsTypeChange> MsmNaccsTypeChanges { get; set; } = null!;
        public virtual DbSet<MsmNotificationSetting> MsmNotificationSettings { get; set; } = null!;
        public virtual DbSet<MsmOperator> MsmOperators { get; set; } = null!;
        public virtual DbSet<MsmPort> MsmPorts { get; set; } = null!;
        public virtual DbSet<MsmPrinter> MsmPrinters { get; set; } = null!;
        public virtual DbSet<MsmRoute> MsmRoutes { get; set; } = null!;
        public virtual DbSet<MsmShippingLine> MsmShippingLines { get; set; } = null!;
        public virtual DbSet<MsmShippingLineGroup> MsmShippingLineGroups { get; set; } = null!;
        public virtual DbSet<MsmStorageUsageFreeTime> MsmStorageUsageFreeTimes { get; set; } = null!;
        public virtual DbSet<MsmSystemMenu> MsmSystemMenus { get; set; } = null!;
        public virtual DbSet<MsmTerminal> MsmTerminals { get; set; } = null!;
        public virtual DbSet<MsmUser> MsmUsers { get; set; } = null!;
        public virtual DbSet<MsmVessel> MsmVessels { get; set; } = null!;
        public virtual DbSet<MstBl> MstBls { get; set; } = null!;
        public virtual DbSet<MstBooking> MstBookings { get; set; } = null!;
        public virtual DbSet<MstContainer> MstContainers { get; set; } = null!;
        public virtual DbSet<MstContainerDamage> MstContainerDamages { get; set; } = null!;
        public virtual DbSet<MstContainerDamageDetail> MstContainerDamageDetails { get; set; } = null!;
        public virtual DbSet<MstDamage> MstDamages { get; set; } = null!;
        public virtual DbSet<MstEdiMonitor> MstEdiMonitors { get; set; } = null!;
        public virtual DbSet<MstEir> MstEirs { get; set; } = null!;
        public virtual DbSet<MstEirDamage> MstEirDamages { get; set; } = null!;
        public virtual DbSet<MstEirPrintRequest> MstEirPrintRequests { get; set; } = null!;
        public virtual DbSet<MstForwarding> MstForwardings { get; set; } = null!;
        public virtual DbSet<MstInspection> MstInspections { get; set; } = null!;
        public virtual DbSet<MstNacc> MstNaccs { get; set; } = null!;
        public virtual DbSet<MstNaccsCcl> MstNaccsCcls { get; set; } = null!;
        public virtual DbSet<MstNaccsCcx> MstNaccsCcxes { get; set; } = null!;
        public virtual DbSet<MstNaccsClr> MstNaccsClrs { get; set; } = null!;
        public virtual DbSet<MstNaccsContainer> MstNaccsContainers { get; set; } = null!;
        public virtual DbSet<MstNaccsCya> MstNaccsCyas { get; set; } = null!;
        public virtual DbSet<MstNaccsCyb> MstNaccsCybs { get; set; } = null!;
        public virtual DbSet<MstNaccsCyc> MstNaccsCycs { get; set; } = null!;
        public virtual DbSet<MstNaccsCyd> MstNaccsCyds { get; set; } = null!;
        public virtual DbSet<MstNaccsCyo> MstNaccsCyos { get; set; } = null!;
        public virtual DbSet<MstNaccsDca> MstNaccsDcas { get; set; } = null!;
        public virtual DbSet<MstNaccsDcc> MstNaccsDccs { get; set; } = null!;
        public virtual DbSet<MstNaccsDcl01> MstNaccsDcl01s { get; set; } = null!;
        public virtual DbSet<MstNaccsDcl02> MstNaccsDcl02s { get; set; } = null!;
        public virtual DbSet<MstNaccsFtr> MstNaccsFtrs { get; set; } = null!;
        public virtual DbSet<MstNaccsMho> MstNaccsMhos { get; set; } = null!;
        public virtual DbSet<MstNaccsOv> MstNaccsOvs { get; set; } = null!;
        public virtual DbSet<MstNaccsPid> MstNaccsPids { get; set; } = null!;
        public virtual DbSet<MstNaccsPki> MstNaccsPkis { get; set; } = null!;
        public virtual DbSet<MstNaccsPkk> MstNaccsPkks { get; set; } = null!;
        public virtual DbSet<MstNaccsSai> MstNaccsSais { get; set; } = null!;
        public virtual DbSet<MstNaccsSendReq> MstNaccsSendReqs { get; set; } = null!;
        public virtual DbSet<MstPermission> MstPermissions { get; set; } = null!;
        public virtual DbSet<MstPortScheduleGantoryCrane> MstPortScheduleGantoryCranes { get; set; } = null!;
        public virtual DbSet<MstPortschedule> MstPortschedules { get; set; } = null!;
        public virtual DbSet<MstReeferMonitoringResult> MstReeferMonitoringResults { get; set; } = null!;
        public virtual DbSet<MstShippingChange> MstShippingChanges { get; set; } = null!;
        public virtual DbSet<MstShippingChangeCntr> MstShippingChangeCntrs { get; set; } = null!;
        public virtual DbSet<YotEir> YotEirs { get; set; } = null!;
        public virtual DbSet<YotPlacard> YotPlacards { get; set; } = null!;
        public virtual DbSet<YotWorkResult> YotWorkResults { get; set; } = null!;
        public virtual DbSet<YotWorkSchedule> YotWorkSchedules { get; set; } = null!;
        public virtual DbSet<YotYard> YotYards { get; set; } = null!;
        public virtual DbSet<MstNaccsImi> MstNaccsImis { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Name=ConnectionStrings:Application");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MsmBerth>(entity =>
            {
                entity.ToTable("MSM_BERTHS");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Length).HasColumnName("LENGTH");

                entity.Property(e => e.LengthUnit)
                    .HasMaxLength(1)
                    .HasColumnName("LENGTH_UNIT");

                entity.Property(e => e.NaccsName)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_NAME");

                entity.Property(e => e.Name)
                    .HasMaxLength(30)
                    .HasColumnName("NAME");

                entity.Property(e => e.WaterDepth).HasColumnName("WATER_DEPTH");

                entity.Property(e => e.WaterDepthUnit)
                    .HasMaxLength(1)
                    .HasColumnName("WATER_DEPTH_UNIT");
            });

            modelBuilder.Entity<MsmBit>(entity =>
            {
                entity.HasKey(e => e.BitNo);

                entity.ToTable("MSM_BITS");

                entity.Property(e => e.BitNo)
                    .ValueGeneratedNever()
                    .HasColumnName("BIT_NO");

                entity.Property(e => e.DistanceFromPreviousBit).HasColumnName("DISTANCE_FROM_PREVIOUS_BIT");

                entity.Property(e => e.DistanceFromZero).HasColumnName("DISTANCE_FROM_ZERO");

                entity.Property(e => e.DistanceUnit)
                    .HasMaxLength(1)
                    .HasColumnName("DISTANCE_UNIT");
            });

            modelBuilder.Entity<MsmCommon>(entity =>
            {
                entity.HasKey(e => new { e.CommonDiv, e.CommonCd });

                entity.ToTable("MSM_COMMON");

                entity.Property(e => e.CommonDiv)
                    .HasMaxLength(8)
                    .HasColumnName("COMMON_DIV");

                entity.Property(e => e.CommonCd)
                    .HasMaxLength(8)
                    .HasColumnName("COMMON_CD");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.Value1)
                    .HasMaxLength(100)
                    .HasColumnName("VALUE1");

                entity.Property(e => e.Value2)
                    .HasMaxLength(50)
                    .HasColumnName("VALUE2");

                entity.Property(e => e.Value3)
                    .HasMaxLength(50)
                    .HasColumnName("VALUE3");

                entity.Property(e => e.Value4)
                    .HasMaxLength(50)
                    .HasColumnName("VALUE4");

                entity.Property(e => e.Value5)
                    .HasMaxLength(50)
                    .HasColumnName("VALUE5");
            });

            modelBuilder.Entity<MsmCommonChange>(entity =>
            {
                entity.HasKey(e => new { e.CommonDiv, e.CommonCd });

                entity.ToTable("MSM_COMMON_CHANGES");

                entity.Property(e => e.CommonDiv)
                    .HasMaxLength(8)
                    .HasColumnName("COMMON_DIV");

                entity.Property(e => e.CommonCd)
                    .HasMaxLength(8)
                    .HasColumnName("COMMON_CD");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.Value1)
                    .HasMaxLength(50)
                    .HasColumnName("VALUE1");

                entity.Property(e => e.Value2)
                    .HasMaxLength(50)
                    .HasColumnName("VALUE2");

                entity.Property(e => e.Value3)
                    .HasMaxLength(50)
                    .HasColumnName("VALUE3");

                entity.Property(e => e.Value4)
                    .HasMaxLength(50)
                    .HasColumnName("VALUE4");

                entity.Property(e => e.Value5)
                    .HasMaxLength(50)
                    .HasColumnName("VALUE5");
            });

            modelBuilder.Entity<MsmContainer>(entity =>
            {
                entity.HasKey(e => e.ContainerNo);

                entity.ToTable("MSM_CONTAINERS");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(14)
                    .HasColumnName("CONTAINER_NO");

                entity.Property(e => e.ContainerApplicableTreatyCd)
                    .HasMaxLength(1)
                    .HasColumnName("CONTAINER_APPLICABLE_TREATY_CD");

                entity.Property(e => e.ContainerDamageId).HasColumnName("CONTAINER_DAMAGE_ID");

                entity.Property(e => e.ContainerHeightCd)
                    .HasMaxLength(5)
                    .HasColumnName("CONTAINER_HEIGHT_CD");

                entity.Property(e => e.ContainerOwnershipCd)
                    .HasMaxLength(1)
                    .HasColumnName("CONTAINER_OWNERSHIP_CD");

                entity.Property(e => e.ContainerProductionDate)
                    .HasPrecision(3)
                    .HasColumnName("CONTAINER_PRODUCTION_DATE");

                entity.Property(e => e.ContainerSizeCd)
                    .HasMaxLength(5)
                    .HasColumnName("CONTAINER_SIZE_CD");

                entity.Property(e => e.ContainerTypeCd)
                    .HasMaxLength(5)
                    .HasColumnName("CONTAINER_TYPE_CD");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.IsSoc).HasColumnName("IS_SOC");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.MarukanFlg).HasColumnName("MARUKAN_FLG");

                entity.Property(e => e.TankFrameFlg).HasColumnName("TANK_FRAME_FLG");

                entity.Property(e => e.MaxGrossWeight)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("MAX_GROSS_WEIGHT");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD");

                entity.Property(e => e.TareWeight)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("TARE_WEIGHT");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VanningForm)
                    .HasMaxLength(2)
                    .HasColumnName("VANNING_FORM");
            });

            modelBuilder.Entity<MsmCustomsOffice>(entity =>
            {
                entity.HasKey(e => e.CustomCd);

                entity.ToTable("MSM_CUSTOMS_OFFICES");

                entity.Property(e => e.CustomCd)
                    .ValueGeneratedNever()
                    .HasColumnName("CUSTOM_CD");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.CustomNmJpn)
                    .HasMaxLength(10)
                    .HasColumnName("CUSTOM_NM_JPN");

                entity.Property(e => e.CustomRn)
                    .HasMaxLength(10)
                    .HasColumnName("CUSTOM_RN");

                entity.Property(e => e.CustomSnJpn)
                    .HasMaxLength(5)
                    .HasColumnName("CUSTOM_SN_JPN");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmDamage>(entity =>
            {
                entity.HasKey(e => new { e.DamagePartsContentsDiv, e.DamagePartsContentsCd });

                entity.ToTable("MSM_DAMAGE");

                entity.Property(e => e.DamagePartsContentsDiv).HasColumnName("DAMAGE_PARTS_CONTENTS_DIV");

                entity.Property(e => e.DamagePartsContentsCd)
                    .HasMaxLength(2)
                    .HasColumnName("DAMAGE_PARTS_CONTENTS_CD");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DamagePartsContentsNmEng)
                    .HasMaxLength(30)
                    .HasColumnName("DAMAGE_PARTS_CONTENTS_NM_ENG");

                entity.Property(e => e.DamagePartsContentsNmJpn)
                    .HasMaxLength(30)
                    .HasColumnName("DAMAGE_PARTS_CONTENTS_NM_JPN");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmDamageCombination>(entity =>
            {
                entity.HasKey(e => new { e.DamagePointCd, e.DamagePartsCd, e.DamageContentsCd });

                entity.ToTable("MSM_DAMAGE_COMBINATION");

                entity.Property(e => e.DamagePointCd)
                    .HasMaxLength(1)
                    .HasColumnName("DAMAGE_POINT_CD");

                entity.Property(e => e.DamagePartsCd)
                    .HasMaxLength(2)
                    .HasColumnName("DAMAGE_PARTS_CD");

                entity.Property(e => e.DamageContentsCd)
                    .HasMaxLength(2)
                    .HasColumnName("DAMAGE_CONTENTS_CD");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmDamageLevel>(entity =>
            {
                entity.ToTable("MSM_DAMAGE_LEVELS");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CreateDt).HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Name)
                    .HasMaxLength(10)
                    .HasColumnName("NAME");

                entity.Property(e => e.UpdateDt).HasColumnName("UPDATE_DT");

                entity.Property(e => e.Value).HasColumnName("VALUE");
            });

            modelBuilder.Entity<MsmDamageType>(entity =>
            {
                entity.ToTable("MSM_DAMAGE_TYPES");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Code)
                    .HasMaxLength(2)
                    .HasColumnName("CODE");

                entity.Property(e => e.CreateDt).HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.EnglishName)
                    .HasMaxLength(20)
                    .HasColumnName("ENGLISH_NAME");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Name)
                    .HasMaxLength(20)
                    .HasColumnName("NAME");

                entity.Property(e => e.UpdateDt).HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmDemurrageFreeTime>(entity =>
            {
                entity.ToTable("MSM_DEMURRAGE_FREE_TIMES");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ApplicableLimitCount).HasColumnName("APPLICABLE_LIMIT_COUNT");

                entity.Property(e => e.CalculationPointType).HasColumnName("CALCULATION_POINT_TYPE");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_TYPE");

                entity.Property(e => e.CountsHolidays)
                    .IsRequired()
                    .HasColumnName("COUNTS_HOLIDAYS")
                    .HasDefaultValueSql("(CONVERT([bit],(0)))");

                entity.Property(e => e.CountsSaturdays)
                    .IsRequired()
                    .HasColumnName("COUNTS_SATURDAYS")
                    .HasDefaultValueSql("(CONVERT([bit],(0)))");

                entity.Property(e => e.CountsSundays)
                    .IsRequired()
                    .HasColumnName("COUNTS_SUNDAYS")
                    .HasDefaultValueSql("(CONVERT([bit],(0)))");

                entity.Property(e => e.CreateDt).HasColumnName("CREATE_DT");

                entity.Property(e => e.Days).HasColumnName("DAYS");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.RoutesCd)
                    .HasMaxLength(10)
                    .HasColumnName("ROUTES_CD");

                entity.Property(e => e.UpdateDt).HasColumnName("UPDATE_DT");

                entity.Property(e => e.PresetName)
                    .HasMaxLength(10)
                    .HasColumnName("PRESET_NAME");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD");
            });

            modelBuilder.Entity<MsmDemurragePrice>(entity =>
            {
                entity.ToTable("MSM_DEMURRAGE_PRICES");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ApplicableLimitDays).HasColumnName("APPLICABLE_LIMIT_DAYS");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_TYPE");

                entity.Property(e => e.CreateDt).HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.RoutesCd)
                    .HasMaxLength(10)
                    .HasColumnName("ROUTES_CD");

                entity.Property(e => e.UnitPrice).HasColumnName("UNIT_PRICE");

                entity.Property(e => e.UpdateDt).HasColumnName("UPDATE_DT");

                entity.Property(e => e.PresetName)
                    .HasMaxLength(10)
                    .HasColumnName("PRESET_NAME");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD");
            });

            modelBuilder.Entity<MsmDetensionSetting>(entity =>
            {
                entity.ToTable("MSM_DETENSION_SETTINGS");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_TYPE");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.FreetimeStartPointType).HasColumnName("FREETIME_START_POINT_TYPE");

                entity.Property(e => e.IsCountedIncludingPublicHolidays).HasColumnName("IS_COUNTED_INCLUDING_PUBLIC_HOLIDAYS");

                entity.Property(e => e.IsCountedIncludingSaturdays).HasColumnName("IS_COUNTED_INCLUDING_SATURDAYS");

                entity.Property(e => e.IsCountedIncludingSundays).HasColumnName("IS_COUNTED_INCLUDING_SUNDAYS");

                entity.Property(e => e.IsOverridingSaturdaysAsPublicHolidays).HasColumnName("IS_OVERRIDING_SATURDAYS_AS_PUBLIC_HOLIDAYS");

                entity.Property(e => e.IsOverridingSundaysAsPublicHolidays).HasColumnName("IS_OVERRIDING_SUNDAYS_AS_PUBLIC_HOLIDAYS");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.NumberOfFreetimeDays).HasColumnName("NUMBER_OF_FREETIME_DAYS");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmDkTypeChange>(entity =>
            {
                entity.HasKey(e => e.ChangeId);

                entity.ToTable("MSM_DK_TYPE_CHANGE");

                entity.Property(e => e.ChangeId).HasColumnName("CHANGE_ID");

                entity.Property(e => e.AomiContainerHeightCd)
                    .HasMaxLength(5)
                    .HasColumnName("AOMI_CONTAINER_HEIGHT_CD");

                entity.Property(e => e.AomiContainerSizeCd)
                    .HasMaxLength(5)
                    .HasColumnName("AOMI_CONTAINER_SIZE_CD");

                entity.Property(e => e.AomiContainerTypeCd)
                    .HasMaxLength(5)
                    .HasColumnName("AOMI_CONTAINER_TYPE_CD");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.DkContainerHeightCd)
                    .HasMaxLength(5)
                    .HasColumnName("DK_CONTAINER_HEIGHT_CD");

                entity.Property(e => e.DkContainerSizeCd)
                    .HasMaxLength(5)
                    .HasColumnName("DK_CONTAINER_SIZE_CD");

                entity.Property(e => e.DkContainerTypeCd)
                    .HasMaxLength(5)
                    .HasColumnName("DK_CONTAINER_TYPE_CD");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmDray>(entity =>
            {
                entity.HasKey(e => new { e.DrayCd, e.OperatorCd });

                entity.ToTable("MSM_DRAY");

                entity.Property(e => e.DrayCd)
                    .HasMaxLength(5)
                    .HasColumnName("DRAY_CD");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.DrayNmEng)
                    .HasMaxLength(60)
                    .HasColumnName("DRAY_NM_ENG");

                entity.Property(e => e.DrayNmJpn)
                    .HasMaxLength(60)
                    .HasColumnName("DRAY_NM_JPN");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmEdicost>(entity =>
            {
                entity.ToTable("MSM_EDICOST");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE");

                entity.Property(e => e.CostCode)
                    .HasMaxLength(8)
                    .HasColumnName("COST_CODE");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Delivery)
                    .HasMaxLength(5)
                    .HasColumnName("DELIVERY");

                entity.Property(e => e.Description)
                    .HasMaxLength(64)
                    .HasColumnName("DESCRIPTION");

                entity.Property(e => e.Destination)
                    .HasMaxLength(5)
                    .HasColumnName("DESTINATION");

                entity.Property(e => e.DocumentKind).HasColumnName("DOCUMENT_KIND");

                entity.Property(e => e.FreightformCd)
                    .HasMaxLength(3)
                    .HasColumnName("FREIGHTFORM_CD");

                entity.Property(e => e.InventoryStatus)
                    .HasMaxLength(4)
                    .HasColumnName("INVENTORY_STATUS");

                entity.Property(e => e.IsReefer).HasColumnName("IS_REEFER");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Original)
                    .HasMaxLength(5)
                    .HasColumnName("ORIGINAL");

                entity.Property(e => e.Price).HasColumnName("PRICE");

                entity.Property(e => e.ReportKind)
                    .HasMaxLength(6)
                    .HasColumnName("REPORT_KIND");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.Wd).HasColumnName("WD");

                entity.Property(e => e.Yard)
                    .HasMaxLength(5)
                    .HasColumnName("YARD");
            });

            modelBuilder.Entity<MsmForwarder>(entity =>
            {
                entity.ToTable("MSM_FORWARDER");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.ForwarderAddress)
                    .HasMaxLength(100)
                    .HasColumnName("FORWARDER_ADDRESS");

                entity.Property(e => e.ForwarderCd)
                    .HasMaxLength(5)
                    .HasColumnName("FORWARDER_CD");

                entity.Property(e => e.ForwarderNmEng)
                    .HasMaxLength(50)
                    .HasColumnName("FORWARDER_NM_ENG");

                entity.Property(e => e.ForwarderNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("FORWARDER_NM_JPN");

                entity.Property(e => e.ForwarderTel)
                    .HasMaxLength(20)
                    .HasColumnName("FORWARDER_TEL");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmFunctionAuth>(entity =>
            {
                entity.HasKey(e => new { e.UserCd, e.FunctionCd, e.AuthCd });

                entity.ToTable("MSM_FUNCTION_AUTH");

                entity.Property(e => e.UserCd)
                    .HasMaxLength(256)
                    .HasColumnName("USER_CD");

                entity.Property(e => e.FunctionCd).HasColumnName("FUNCTION_CD");

                entity.Property(e => e.AuthCd).HasColumnName("AUTH_CD");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmGantryCrane>(entity =>
            {
                entity.ToTable("MSM_GANTRY_CRANES");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Code)
                    .HasMaxLength(4)
                    .HasColumnName("CODE");

                entity.Property(e => e.CreateDt)
                    .HasColumnName("CREATE_DT")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DisplayOrder).HasColumnName("DISPLAY_ORDER");

                entity.Property(e => e.DistanceUnit)
                    .HasMaxLength(1)
                    .HasColumnName("DISTANCE_UNIT")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.IsDeleted)
                    .IsRequired()
                    .HasColumnName("IS_DELETED")
                    .HasDefaultValueSql("(CONVERT([bit],(0)))");

                entity.Property(e => e.MaxDistance).HasColumnName("MAX_DISTANCE");

                entity.Property(e => e.MinDistance).HasColumnName("MIN_DISTANCE");

                entity.Property(e => e.Name)
                    .HasMaxLength(20)
                    .HasColumnName("NAME");

                entity.Property(e => e.UpdateDt).HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmGate>(entity =>
            {
                entity.ToTable("MSM_GATES");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CreateDt)
                    .HasColumnName("CREATE_DT")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsDeleted)
                    .IsRequired()
                    .HasColumnName("IS_DELETED")
                    .HasDefaultValueSql("(CONVERT([bit],(0)))");

                entity.Property(e => e.Name)
                    .HasMaxLength(20)
                    .HasColumnName("NAME");

                entity.Property(e => e.UpdateDt).HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmHoliday>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("MSM_HOLIDAYS");

                entity.Property(e => e.Date)
                    .HasPrecision(3)
                    .HasColumnName("DATE");

                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .HasColumnName("NAME");
            });

            modelBuilder.Entity<MsmHsItem>(entity =>
            {
                entity.HasKey(e => e.HsCd);

                entity.ToTable("MSM_HS_ITEMS");

                entity.Property(e => e.HsCd)
                    .HasMaxLength(10)
                    .HasColumnName("HS_CD");

                entity.Property(e => e.CommodityNmEng)
                    .HasMaxLength(350)
                    .HasColumnName("COMMODITY_NM_ENG");

                entity.Property(e => e.CommodityNmJpn)
                    .HasMaxLength(350)
                    .HasColumnName("COMMODITY_NM_JPN");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmImdgUn>(entity =>
            {
                entity.HasKey(e => new { e.ImdgUnDiv, e.ImdgUnCd });

                entity.ToTable("MSM_IMDG_UN");

                entity.Property(e => e.ImdgUnDiv).HasColumnName("IMDG_UN_DIV");

                entity.Property(e => e.ImdgUnCd)
                    .HasMaxLength(4)
                    .HasColumnName("IMDG_UN_CD");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.ImdgUnNm)
                    .HasMaxLength(500)
                    .HasColumnName("IMDG_UN_NM");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmMenuAuth>(entity =>
            {
                entity.HasKey(e => new { e.SpecifyKind, e.UseCd, e.MenuCd });

                entity.ToTable("MSM_MENU_AUTH");

                entity.Property(e => e.SpecifyKind).HasColumnName("SPECIFY_KIND");

                entity.Property(e => e.UseCd)
                    .HasMaxLength(256)
                    .HasColumnName("USE_CD");

                entity.Property(e => e.MenuCd)
                    .HasMaxLength(5)
                    .HasColumnName("MENU_CD");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmMonitoringTiming>(entity =>
            {
                entity.ToTable("MSM_MONITORING_TIMINGS");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Name)
                    .HasMaxLength(256)
                    .HasColumnName("NAME");
            });

            modelBuilder.Entity<MsmNaccsTypeChange>(entity =>
            {
                entity.HasKey(e => e.ChangeId);

                entity.ToTable("MSM_NACCS_TYPE_CHANGE");

                entity.Property(e => e.ChangeId).HasColumnName("CHANGE_ID");

                entity.Property(e => e.AomiContainerHeightCd)
                    .HasMaxLength(5)
                    .HasColumnName("AOMI_CONTAINER_HEIGHT_CD");

                entity.Property(e => e.AomiContainerSizeCd)
                    .HasMaxLength(5)
                    .HasColumnName("AOMI_CONTAINER_SIZE_CD");

                entity.Property(e => e.AomiContainerTypeCd)
                    .HasMaxLength(5)
                    .HasColumnName("AOMI_CONTAINER_TYPE_CD");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.NaccsContainerHeightCd)
                    .HasMaxLength(5)
                    .HasColumnName("NACCS_CONTAINER_HEIGHT_CD");

                entity.Property(e => e.NaccsContainerSizeCd)
                    .HasMaxLength(5)
                    .HasColumnName("NACCS_CONTAINER_SIZE_CD");

                entity.Property(e => e.NaccsContainerTypeCd)
                    .HasMaxLength(5)
                    .HasColumnName("NACCS_CONTAINER_TYPE_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmNotificationSetting>(entity =>
            {
                entity.ToTable("MSM_NOTIFICATION_SETTINGS");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.NotificationType)
                    .HasMaxLength(10)
                    .HasColumnName("NOTIFICATION_TYPE");

                entity.Property(e => e.SendingAddress).HasColumnName("SENDING_ADDRESS");

                entity.Property(e => e.SendingMessage).HasColumnName("SENDING_MESSAGE");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD");

                entity.Property(e => e.TerminalCd)
                    .HasMaxLength(5)
                    .HasColumnName("TERMINAL_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmOperator>(entity =>
            {
                entity.ToTable("MSM_OPERATOR");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Address)
                    .HasMaxLength(200)
                    .HasColumnName("ADDRESS");

                entity.Property(e => e.BondedAreaCd)
                    .HasMaxLength(5)
                    .HasColumnName("BONDED_AREA_CD");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DefaultTerminalGateId).HasColumnName("DEFAULT_TERMINAL_GATE_ID");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.EdiPassword)
                    .HasMaxLength(20)
                    .HasColumnName("EDI_PASSWORD");

                entity.Property(e => e.EdiUser)
                    .HasMaxLength(20)
                    .HasColumnName("EDI_USER");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.NaccsCyId)
                    .HasMaxLength(3)
                    .HasColumnName("NACCS_CY_ID");

                entity.Property(e => e.NaccsCyPassword)
                    .HasMaxLength(8)
                    .HasColumnName("NACCS_CY_PASSWORD");

                entity.Property(e => e.NaccsCyUser)
                    .HasMaxLength(5)
                    .HasColumnName("NACCS_CY_USER");

                entity.Property(e => e.NaccsSaId)
                    .HasMaxLength(3)
                    .HasColumnName("NACCS_SA_ID");

                entity.Property(e => e.NaccsSaPassword)
                    .HasMaxLength(8)
                    .HasColumnName("NACCS_SA_PASSWORD");

                entity.Property(e => e.NaccsSaUser)
                    .HasMaxLength(5)
                    .HasColumnName("NACCS_SA_USER");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.OperatorNmEng)
                    .HasMaxLength(50)
                    .HasColumnName("OPERATOR_NM_ENG");

                entity.Property(e => e.OperatorNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("OPERATOR_NM_JPN");

                entity.Property(e => e.OperatorRnEng)
                    .HasMaxLength(20)
                    .HasColumnName("OPERATOR_RN_ENG");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselColor)
                    .HasMaxLength(6)
                    .HasColumnName("VESSEL_COLOR");

                entity.Property(e => e.BondedAreaName)
                    .HasMaxLength(60)
                    .HasColumnName("BONDED_AREA_NAME");
            });

            modelBuilder.Entity<MsmPort>(entity =>
            {
                entity.HasKey(e => e.PortCd);

                entity.ToTable("MSM_PORTS");

                entity.Property(e => e.PortCd)
                    .HasMaxLength(5)
                    .HasColumnName("PORT_CD");

                entity.Property(e => e.BackColor)
                    .HasMaxLength(7)
                    .HasColumnName("BACK_COLOR");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.PortNm)
                    .HasMaxLength(20)
                    .HasColumnName("PORT_NM");

                entity.Property(e => e.PortOfCallFlg).HasColumnName("PORT_OF_CALL_FLG");

                entity.Property(e => e.TextColor)
                    .HasMaxLength(7)
                    .HasColumnName("TEXT_COLOR");

                entity.Property(e => e.UnLocode)
                    .HasMaxLength(5)
                    .HasColumnName("UN_LOCODE");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmPrinter>(entity =>
            {
                entity.ToTable("MSM_PRINTERS");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT");

                entity.Property(e => e.CreatedUser)
                    .HasMaxLength(50)
                    .HasColumnName("CREATED_USER");

                entity.Property(e => e.IpAddress)
                    .HasMaxLength(15)
                    .HasColumnName("IP_ADDRESS");

                entity.Property(e => e.IsDeleted).HasColumnName("IS_DELETED");

                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .HasColumnName("NAME");

                entity.Property(e => e.PrinterNo)
                    .HasMaxLength(2)
                    .HasColumnName("PRINTER_NO")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.PlacementLocation)
                    .HasMaxLength(5)
                    .HasColumnName("PLACEMENT_LOCATION")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.UpdatedAt).HasColumnName("UPDATED_AT");

                entity.Property(e => e.UpdatedUser)
                    .HasMaxLength(50)
                    .HasColumnName("UPDATED_USER");
            });

            modelBuilder.Entity<MsmRoute>(entity =>
            {
                entity.HasKey(e => new { e.RoutesCd, e.ShippingCd });

                entity.ToTable("MSM_ROUTES");

                entity.Property(e => e.RoutesCd)
                    .HasMaxLength(10)
                    .HasColumnName("ROUTES_CD");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.BackColor)
                    .HasMaxLength(7)
                    .HasColumnName("BACK_COLOR");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.RoutesNm)
                    .HasMaxLength(20)
                    .HasColumnName("ROUTES_NM");

                entity.Property(e => e.TextColor)
                    .HasMaxLength(7)
                    .HasColumnName("TEXT_COLOR");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmShippingLine>(entity =>
            {
                entity.HasKey(e => e.ShippingCd);

                entity.ToTable("MSM_SHIPPING_LINES");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD");

                entity.Property(e => e.AdminAddress)
                    .HasMaxLength(200)
                    .HasColumnName("ADMIN_ADDRESS");

                entity.Property(e => e.AutoCoarriSendingInterval).HasColumnName("AUTO_COARRI_SENDING_INTERVAL");

                entity.Property(e => e.AutoCodecoSendingInterval).HasColumnName("AUTO_CODECO_SENDING_INTERVAL");

                entity.Property(e => e.BackColor)
                    .HasMaxLength(7)
                    .HasColumnName("BACK_COLOR");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.DmFreetimeNumberOfDaysE).HasColumnName("DM_FREETIME_NUMBER_OF_DAYS_E");

                entity.Property(e => e.DmFreetimeNumberOfDaysF).HasColumnName("DM_FREETIME_NUMBER_OF_DAYS_F");

                entity.Property(e => e.DmFreetimeNumberOfDaysR).HasColumnName("DM_FREETIME_NUMBER_OF_DAYS_R");

                entity.Property(e => e.DmFreetimeReckoningDateDivE).HasColumnName("DM_FREETIME_RECKONING_DATE_DIV_E");

                entity.Property(e => e.DmFreetimeReckoningDateDivF).HasColumnName("DM_FREETIME_RECKONING_DATE_DIV_F");

                entity.Property(e => e.DmFreetimeReckoningDateDivR).HasColumnName("DM_FREETIME_RECKONING_DATE_DIV_R");

                entity.Property(e => e.DmNotHolidayFlgE).HasColumnName("DM_NOT_HOLIDAY_FLG_E");

                entity.Property(e => e.DmNotHolidayFlgF).HasColumnName("DM_NOT_HOLIDAY_FLG_F");

                entity.Property(e => e.DmNotHolidayFlgR).HasColumnName("DM_NOT_HOLIDAY_FLG_R");

                entity.Property(e => e.DmNotSaturdayFlgE).HasColumnName("DM_NOT_SATURDAY_FLG_E");

                entity.Property(e => e.DmNotSaturdayFlgF).HasColumnName("DM_NOT_SATURDAY_FLG_F");

                entity.Property(e => e.DmNotSaturdayFlgR).HasColumnName("DM_NOT_SATURDAY_FLG_R");

                entity.Property(e => e.DmNotSundayFlgE).HasColumnName("DM_NOT_SUNDAY_FLG_E");

                entity.Property(e => e.DmNotSundayFlgF).HasColumnName("DM_NOT_SUNDAY_FLG_F");

                entity.Property(e => e.DmNotSundayFlgR).HasColumnName("DM_NOT_SUNDAY_FLG_R");

                entity.Property(e => e.DtFreetimeNumberOfDaysE).HasColumnName("DT_FREETIME_NUMBER_OF_DAYS_E");

                entity.Property(e => e.DtFreetimeNumberOfDaysF).HasColumnName("DT_FREETIME_NUMBER_OF_DAYS_F");

                entity.Property(e => e.DtFreetimeNumberOfDaysR).HasColumnName("DT_FREETIME_NUMBER_OF_DAYS_R");

                entity.Property(e => e.DtFreetimeReckoningDateDivE).HasColumnName("DT_FREETIME_RECKONING_DATE_DIV_E");

                entity.Property(e => e.DtFreetimeReckoningDateDivF).HasColumnName("DT_FREETIME_RECKONING_DATE_DIV_F");

                entity.Property(e => e.DtFreetimeReckoningDateDivR).HasColumnName("DT_FREETIME_RECKONING_DATE_DIV_R");

                entity.Property(e => e.DtNotHolidayFlgE).HasColumnName("DT_NOT_HOLIDAY_FLG_E");

                entity.Property(e => e.DtNotHolidayFlgF).HasColumnName("DT_NOT_HOLIDAY_FLG_F");

                entity.Property(e => e.DtNotHolidayFlgR).HasColumnName("DT_NOT_HOLIDAY_FLG_R");

                entity.Property(e => e.DtNotSaturdayFlgE).HasColumnName("DT_NOT_SATURDAY_FLG_E");

                entity.Property(e => e.DtNotSaturdayFlgF).HasColumnName("DT_NOT_SATURDAY_FLG_F");

                entity.Property(e => e.DtNotSaturdayFlgR).HasColumnName("DT_NOT_SATURDAY_FLG_R");

                entity.Property(e => e.DtNotSundayFlgE).HasColumnName("DT_NOT_SUNDAY_FLG_E");

                entity.Property(e => e.DtNotSundayFlgF).HasColumnName("DT_NOT_SUNDAY_FLG_F");

                entity.Property(e => e.DtNotSundayFlgR).HasColumnName("DT_NOT_SUNDAY_FLG_R");

                entity.Property(e => e.IsRequiredAutoCoarriSending).HasColumnName("IS_REQUIRED_AUTO_COARRI_SENDING");

                entity.Property(e => e.IsRequiredAutoCodecoSending).HasColumnName("IS_REQUIRED_AUTO_CODECO_SENDING");

                entity.Property(e => e.IsRequiredOutputEdiWithoutScacCode).HasColumnName("IS_REQUIRED_OUTPUT_EDI_WITHOUT_SCAC_CODE");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(8)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NmOfRepresentative)
                    .HasMaxLength(50)
                    .HasColumnName("NM_OF_REPRESENTATIVE");

                entity.Property(e => e.OutputCodecoFormat).HasColumnName("OUTPUT_CODECO_FORMAT");

                entity.Property(e => e.ParentCompany)
                    .HasMaxLength(50)
                    .HasColumnName("PARENT_COMPANY");

                entity.Property(e => e.ShippingNmEng)
                    .HasMaxLength(50)
                    .HasColumnName("SHIPPING_NM_ENG");

                entity.Property(e => e.ShippingNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("SHIPPING_NM_JPN");

                entity.Property(e => e.TextColor)
                    .HasMaxLength(7)
                    .HasColumnName("TEXT_COLOR");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmShippingLineGroup>(entity =>
            {
                entity.ToTable("MSM_SHIPPING_LINE_GROUPS");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.MainShippingLineCode)
                    .HasMaxLength(5)
                    .HasColumnName("MAIN_SHIPPING_LINE_CODE");

                entity.Property(e => e.SubShippingLineCode)
                    .HasMaxLength(5)
                    .HasColumnName("SUB_SHIPPING_LINE_CODE");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmStorageUsageFreeTime>(entity =>
            {
                entity.ToTable("MSM_STORAGE_USAGE_FREE_TIMES");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_TYPE");

                entity.Property(e => e.CountsHoliday).HasColumnName("COUNTS_HOLIDAY");

                entity.Property(e => e.CountsSaturday).HasColumnName("COUNTS_SATURDAY");

                entity.Property(e => e.CountsSunday).HasColumnName("COUNTS_SUNDAY");

                entity.Property(e => e.CreateUser)
                    .HasMaxLength(256)
                    .HasColumnName("CREATE_USER");

                entity.Property(e => e.CreatedAt)
                    .HasPrecision(3)
                    .HasColumnName("CREATED_AT");

                entity.Property(e => e.Days).HasColumnName("DAYS");

                entity.Property(e => e.IsDeleted).HasColumnName("IS_DELETED");

                entity.Property(e => e.OperatorCode)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CODE");

                entity.Property(e => e.ShippingCode)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CODE");

                entity.Property(e => e.UpdateUser)
                    .HasMaxLength(256)
                    .HasColumnName("UPDATE_USER");

                entity.Property(e => e.UpdatedAt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATED_AT");
            });

            modelBuilder.Entity<MsmSystemMenu>(entity =>
            {
                entity.HasKey(e => e.SystemCd);

                entity.ToTable("MSM_SYSTEM_MENUS");

                entity.Property(e => e.SystemCd)
                    .HasMaxLength(5)
                    .HasColumnName("SYSTEM_CD");

                entity.Property(e => e.AdminCd)
                    .HasMaxLength(16)
                    .HasColumnName("ADMIN_CD");

                entity.Property(e => e.AdminNm)
                    .HasMaxLength(15)
                    .HasColumnName("ADMIN_NM");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Password)
                    .HasMaxLength(16)
                    .HasColumnName("PASSWORD");

                entity.Property(e => e.SystemNm)
                    .HasMaxLength(30)
                    .HasColumnName("SYSTEM_NM");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.Value1)
                    .HasMaxLength(20)
                    .HasColumnName("VALUE1");

                entity.Property(e => e.Value2)
                    .HasMaxLength(20)
                    .HasColumnName("VALUE2");

                entity.Property(e => e.Value3)
                    .HasMaxLength(20)
                    .HasColumnName("VALUE3");
            });

            modelBuilder.Entity<MsmTerminal>(entity =>
            {
                entity.ToTable("MSM_TERMINALS");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.BondedAreaCd)
                    .HasMaxLength(5)
                    .HasColumnName("BONDED_AREA_CD");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.IsInManagedArea).HasColumnName("IS_IN_MANAGED_AREA");

                entity.Property(e => e.IsReturnPlace).HasColumnName("IS_RETURN_PLACE");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.OwnershipFlg).HasColumnName("OWNERSHIP_FLG");

                entity.Property(e => e.PortCode)
                    .HasMaxLength(5)
                    .HasColumnName("PORT_CODE");

                entity.Property(e => e.TerminalCd)
                    .HasMaxLength(6)
                    .HasColumnName("TERMINAL_CD");

                entity.Property(e => e.TerminalNmEng)
                    .HasMaxLength(50)
                    .HasColumnName("TERMINAL_NM_ENG");

                entity.Property(e => e.TerminalNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("TERMINAL_NM_JPN");

                entity.Property(e => e.TerminalType).HasColumnName("TERMINAL_TYPE");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MsmUser>(entity =>
            {
                entity.HasKey(e => e.UserCd);

                entity.ToTable("MSM_USERS");

                entity.Property(e => e.UserCd)
                    .HasMaxLength(16)
                    .HasColumnName("USER_CD");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.GroupCd)
                    .HasMaxLength(5)
                    .HasColumnName("GROUP_CD");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.Password)
                    .HasMaxLength(16)
                    .HasColumnName("PASSWORD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.UserNm)
                    .HasMaxLength(15)
                    .HasColumnName("USER_NM");
            });

            modelBuilder.Entity<MsmVessel>(entity =>
            {
                entity.HasKey(e => e.VesselCd);

                entity.ToTable("MSM_VESSELS");

                entity.Property(e => e.VesselCd)
                    .HasMaxLength(5)
                    .HasColumnName("VESSEL_CD");

                entity.Property(e => e.BackColor)
                    .HasMaxLength(7)
                    .HasColumnName("BACK_COLOR");

                entity.Property(e => e.BowToBridge)
                    .HasColumnType("decimal(6, 2)")
                    .HasColumnName("BOW_TO_BRIDGE");

                entity.Property(e => e.CallSign)
                    .HasMaxLength(9)
                    .HasColumnName("CALL_SIGN");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.GrossTonnage).HasColumnName("GROSS_TONNAGE");

                entity.Property(e => e.ImoNo)
                    .HasMaxLength(11)
                    .HasColumnName("IMO_NO");

                entity.Property(e => e.InnerFlg).HasColumnName("INNER_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Length)
                    .HasColumnType("decimal(6, 2)")
                    .HasColumnName("LENGTH");

                entity.Property(e => e.Nationality)
                    .HasMaxLength(20)
                    .HasColumnName("NATIONALITY");

                entity.Property(e => e.PureTonnage).HasColumnName("PURE_TONNAGE");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD");

                entity.Property(e => e.TextColor)
                    .HasMaxLength(7)
                    .HasColumnName("TEXT_COLOR");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselNmEng)
                    .HasMaxLength(50)
                    .HasColumnName("VESSEL_NM_ENG");

                entity.Property(e => e.VesselNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("VESSEL_NM_JPN");

                entity.Property(e => e.VesselRnEng)
                    .HasMaxLength(20)
                    .HasColumnName("VESSEL_RN_ENG");
            });

            modelBuilder.Entity<MstBl>(entity =>
            {
                entity.HasKey(e => e.BlId);

                entity.ToTable("MST_BL");

                entity.Property(e => e.BlId).HasColumnName("BL_ID");

                entity.Property(e => e.AmountOfVentilation)
                    .HasMaxLength(10)
                    .HasColumnName("AMOUNT_OF_VENTILATION");

                entity.Property(e => e.Article)
                    .HasMaxLength(140)
                    .HasColumnName("ARTICLE");

                entity.Property(e => e.BlNo)
                    .HasMaxLength(35)
                    .HasColumnName("BL_NO");

                entity.Property(e => e.BlType)
                    .HasMaxLength(5)
                    .HasColumnName("BL_TYPE");

                entity.Property(e => e.CargoWeight)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("CARGO_WEIGHT");

                entity.Property(e => e.CargoWeightUnit)
                    .HasMaxLength(3)
                    .HasColumnName("CARGO_WEIGHT_UNIT");

                entity.Property(e => e.CoastalTransportFlg).HasColumnName("COASTAL_TRANSPORT_FLG");

                entity.Property(e => e.CommodityNmEng)
                    .HasMaxLength(350)
                    .HasColumnName("COMMODITY_NM_ENG");

                entity.Property(e => e.CommodityNmJpn)
                    .HasMaxLength(350)
                    .HasColumnName("COMMODITY_NM_JPN");

                entity.Property(e => e.ConsigneeAddr)
                    .HasMaxLength(200)
                    .HasColumnName("CONSIGNEE_ADDR");

                entity.Property(e => e.ConsigneeNm)
                    .HasMaxLength(175)
                    .HasColumnName("CONSIGNEE_NM");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DangerImdg1)
                    .HasMaxLength(3)
                    .HasColumnName("DANGER_IMDG1");

                entity.Property(e => e.DangerImdg2)
                    .HasMaxLength(3)
                    .HasColumnName("DANGER_IMDG2");

                entity.Property(e => e.DangerImdg3)
                    .HasMaxLength(3)
                    .HasColumnName("DANGER_IMDG3");

                entity.Property(e => e.DangerImdg4)
                    .HasMaxLength(3)
                    .HasColumnName("DANGER_IMDG4");

                entity.Property(e => e.DangerImdg5)
                    .HasMaxLength(3)
                    .HasColumnName("DANGER_IMDG5");

                entity.Property(e => e.DangerUn1)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN1");

                entity.Property(e => e.DangerUn2)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN2");

                entity.Property(e => e.DangerUn3)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN3");

                entity.Property(e => e.DangerUn4)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN4");

                entity.Property(e => e.DangerUn5)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN5");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.DeliveryType)
                    .HasMaxLength(4)
                    .HasColumnName("DELIVERY_TYPE");

                entity.Property(e => e.DsService)
                    .HasMaxLength(30)
                    .HasColumnName("DS_SERVICE");

                entity.Property(e => e.DsServiceCd)
                    .HasMaxLength(10)
                    .HasColumnName("DS_SERVICE_CD");

                entity.Property(e => e.FinalDestinationCd)
                    .HasMaxLength(5)
                    .HasColumnName("FINAL_DESTINATION_CD");

                entity.Property(e => e.FinalDestinationNm)
                    .HasMaxLength(20)
                    .HasColumnName("FINAL_DESTINATION_NM");

                entity.Property(e => e.ForwarderAddress)
                    .HasMaxLength(100)
                    .HasColumnName("FORWARDER_ADDRESS");

                entity.Property(e => e.ForwarderCd)
                    .HasMaxLength(5)
                    .HasColumnName("FORWARDER_CD");

                entity.Property(e => e.ForwarderNm)
                    .HasMaxLength(50)
                    .HasColumnName("FORWARDER_NM");

                entity.Property(e => e.FreightformCd)
                    .HasMaxLength(3)
                    .HasColumnName("FREIGHTFORM_CD");

                entity.Property(e => e.GrossWeight)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("GROSS_WEIGHT");

                entity.Property(e => e.GrossWeightUnit)
                    .HasMaxLength(3)
                    .HasColumnName("GROSS_WEIGHT_UNIT");

                entity.Property(e => e.HsCd)
                    .HasMaxLength(10)
                    .HasColumnName("HS_CD");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.LdServiceCd)
                    .HasMaxLength(10)
                    .HasColumnName("LD_SERVICE_CD");

                entity.Property(e => e.MarkNo)
                    .HasMaxLength(10)
                    .HasColumnName("MARK_NO");

                entity.Property(e => e.Marks)
                    .HasMaxLength(200)
                    .HasColumnName("MARKS");

                entity.Property(e => e.Measurement)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("MEASUREMENT");

                entity.Property(e => e.MeasurementUnit)
                    .HasMaxLength(3)
                    .HasColumnName("MEASUREMENT_UNIT");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsOpCd)
                    .HasMaxLength(5)
                    .HasColumnName("NACCS_OP_CD");

                entity.Property(e => e.NaccsProcessFlg).HasColumnName("NACCS_PROCESS_FLG");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.NotifyParty1Addr)
                    .HasMaxLength(200)
                    .HasColumnName("NOTIFY_PARTY1_ADDR");

                entity.Property(e => e.NotifyParty1Nm)
                    .HasMaxLength(175)
                    .HasColumnName("NOTIFY_PARTY1_NM");

                entity.Property(e => e.NotifyPartyAddr)
                    .HasMaxLength(200)
                    .HasColumnName("NOTIFY_PARTY_ADDR");

                entity.Property(e => e.NotifyPartyNm)
                    .HasMaxLength(175)
                    .HasColumnName("NOTIFY_PARTY_NM");

                entity.Property(e => e.OnceLandFlg).HasColumnName("ONCE_LAND_FLG");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.OperatorNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("OPERATOR_NM_JPN");

                entity.Property(e => e.OriginalBlId).HasColumnName("ORIGINAL_BL_ID");

                entity.Property(e => e.OriginalVoyNo)
                    .HasMaxLength(11)
                    .HasColumnName("ORIGINAL_VOY_NO");

                entity.Property(e => e.OtherLawCd1)
                    .HasMaxLength(2)
                    .HasColumnName("OTHER_LAW_CD_1");

                entity.Property(e => e.OtherLawCd2)
                    .HasMaxLength(2)
                    .HasColumnName("OTHER_LAW_CD_2");

                entity.Property(e => e.OtherLawCd3)
                    .HasMaxLength(2)
                    .HasColumnName("OTHER_LAW_CD_3");

                entity.Property(e => e.OtherLawCd4)
                    .HasMaxLength(2)
                    .HasColumnName("OTHER_LAW_CD_4");

                entity.Property(e => e.OtherLawCd5)
                    .HasMaxLength(2)
                    .HasColumnName("OTHER_LAW_CD_5");

                entity.Property(e => e.PackageCd)
                    .HasMaxLength(2)
                    .HasColumnName("PACKAGE_CD");

                entity.Property(e => e.PermissionInYard)
                    .HasMaxLength(1)
                    .HasColumnName("PERMISSION_IN_YARD");

                entity.Property(e => e.PlaceOfArrivalCd)
                    .HasMaxLength(5)
                    .HasColumnName("PLACE_OF_ARRIVAL_CD");

                entity.Property(e => e.PlaceOfArrivalNm)
                    .HasMaxLength(60)
                    .HasColumnName("PLACE_OF_ARRIVAL_NM");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD");

                entity.Property(e => e.Pol)
                    .HasMaxLength(5)
                    .HasColumnName("POL");

                entity.Property(e => e.Por)
                    .HasMaxLength(5)
                    .HasColumnName("POR");

                entity.Property(e => e.PortScheduleId).HasColumnName("PORT_SCHEDULE_ID");

                entity.Property(e => e.Pot)
                    .HasMaxLength(5)
                    .HasColumnName("POT");

                entity.Property(e => e.Quantity).HasColumnName("QUANTITY");

                entity.Property(e => e.ReceiveType)
                    .HasMaxLength(4)
                    .HasColumnName("RECEIVE_TYPE");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(100)
                    .HasColumnName("REMARKS");

                entity.Property(e => e.RemarksAdd)
                    .HasMaxLength(100)
                    .HasColumnName("REMARKS_ADD");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.ReturnPlaceCd)
                    .HasMaxLength(5)
                    .HasColumnName("RETURN_PLACE_CD");

                entity.Property(e => e.SecondVesselCd)
                    .HasMaxLength(5)
                    .HasColumnName("SECOND_VESSEL_CD");

                entity.Property(e => e.SecondVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("SECOND_VOYAGE_NO");

                entity.Property(e => e.SetTemperature)
                    .HasMaxLength(8)
                    .HasColumnName("SET_TEMPERATURE");

                entity.Property(e => e.ShipperAddr)
                    .HasMaxLength(200)
                    .HasColumnName("SHIPPER_ADDR");

                entity.Property(e => e.ShipperNm)
                    .HasMaxLength(175)
                    .HasColumnName("SHIPPER_NM");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD");

                entity.Property(e => e.ShippingNmEng)
                    .HasMaxLength(50)
                    .HasColumnName("SHIPPING_NM_ENG");

                entity.Property(e => e.ShippingNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("SHIPPING_NM_JPN");

                entity.Property(e => e.SpecialDemurrageFreetimeDays).HasColumnName("SPECIAL_DEMURRAGE_FREETIME_DAYS");

                entity.Property(e => e.SpecialDetensionFreetimeDays).HasColumnName("SPECIAL_DETENSION_FREETIME_DAYS");

                entity.Property(e => e.SpecialRemarksCd)
                    .HasMaxLength(5)
                    .HasColumnName("SPECIAL_REMARKS_CD");

                entity.Property(e => e.TempDsFlg)
                    .HasMaxLength(3)
                    .HasColumnName("TEMP_DS_FLG");

                entity.Property(e => e.TempDsFrom)
                    .HasPrecision(3)
                    .HasColumnName("TEMP_DS_FROM");

                entity.Property(e => e.TempDsPeriod).HasColumnName("TEMP_DS_PERIOD");

                entity.Property(e => e.TempDsReasonCd)
                    .HasMaxLength(3)
                    .HasColumnName("TEMP_DS_REASON_CD");

                entity.Property(e => e.TempDsTo)
                    .HasPrecision(3)
                    .HasColumnName("TEMP_DS_TO");

                entity.Property(e => e.TemperatureUnit)
                    .HasMaxLength(1)
                    .HasColumnName("TEMPERATURE_UNIT");

                entity.Property(e => e.TransportCd)
                    .HasMaxLength(2)
                    .HasColumnName("TRANSPORT_CD");

                entity.Property(e => e.TransportFrom)
                    .HasPrecision(3)
                    .HasColumnName("TRANSPORT_FROM");

                entity.Property(e => e.TransportTo)
                    .HasPrecision(3)
                    .HasColumnName("TRANSPORT_TO");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VentOpenRate).HasColumnName("VENT_OPEN_RATE");

                entity.Property(e => e.VentilationVolumeUnit)
                    .HasMaxLength(3)
                    .HasColumnName("VENTILATION_VOLUME_UNIT");

                entity.Property(e => e.VentilatorOpeningDiv)
                    .HasMaxLength(1)
                    .HasColumnName("VENTILATOR_OPENING_DIV");

                entity.Property(e => e.VesselCd)
                    .HasMaxLength(5)
                    .HasColumnName("VESSEL_CD");

                entity.Property(e => e.VesselNmEng)
                    .HasMaxLength(50)
                    .HasColumnName("VESSEL_NM_ENG");

                entity.Property(e => e.VesselNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("VESSEL_NM_JPN");

                entity.Property(e => e.VoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("VOYAGE_NO");

                entity.HasMany(d => d.Containers)
                    .WithMany(p => p.Bls)
                    .UsingEntity<Dictionary<string, object>>(
                        "MstBlMstContainer",
                        l => l.HasOne<MstContainer>().WithMany().HasForeignKey("ContainersContainerInfoId").OnDelete(DeleteBehavior.ClientSetNull),
                        r => r.HasOne<MstBl>().WithMany().HasForeignKey("BlsBlId").OnDelete(DeleteBehavior.ClientSetNull),
                        j =>
                        {
                            j.HasKey("BlsBlId", "ContainersContainerInfoId");

                            j.ToTable("MstBlMstContainer");

                            j.HasIndex(new[] { "ContainersContainerInfoId" }, "IX_MstBlMstContainer_ContainersContainerInfoId");
                        });

                entity.Property(e => e.IsPlanedInspection).HasColumnName("IS_PLANED_INSPECTION");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");
            });

            modelBuilder.Entity<MstBooking>(entity =>
            {
                entity.HasKey(e => e.BookingId);

                entity.ToTable("MST_BOOKING");

                entity.Property(e => e.BookingId).HasColumnName("BOOKING_ID");

                entity.Property(e => e.AmountOfVentilation)
                    .HasMaxLength(10)
                    .HasColumnName("AMOUNT_OF_VENTILATION");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(35)
                    .HasColumnName("BOOKING_NO");

                entity.Property(e => e.BookingType)
                    .HasMaxLength(5)
                    .HasColumnName("BOOKING_TYPE");

                entity.Property(e => e.CargoWeight)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("CARGO_WEIGHT");

                entity.Property(e => e.CargoWeightUnit)
                    .HasMaxLength(3)
                    .HasColumnName("CARGO_WEIGHT_UNIT");

                entity.Property(e => e.CoastalTransportFlg).HasColumnName("COASTAL_TRANSPORT_FLG");

                entity.Property(e => e.CommodityNmEng)
                    .HasMaxLength(350)
                    .HasColumnName("COMMODITY_NM_ENG");

                entity.Property(e => e.CommodityNmJpn)
                    .HasMaxLength(350)
                    .HasColumnName("COMMODITY_NM_JPN");

                entity.Property(e => e.ConsigneeAddr)
                    .HasMaxLength(200)
                    .HasColumnName("CONSIGNEE_ADDR");

                entity.Property(e => e.ConsigneeNm)
                    .HasMaxLength(175)
                    .HasColumnName("CONSIGNEE_NM");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.CyOpenDate)
                    .HasPrecision(3)
                    .HasColumnName("CY_OPEN_DATE");

                entity.Property(e => e.CyoOrCyaFlg).HasColumnName("CYO_OR_CYA_FLG");

                entity.Property(e => e.DangerImdg1)
                    .HasMaxLength(3)
                    .HasColumnName("DANGER_IMDG1");

                entity.Property(e => e.DangerImdg2)
                    .HasMaxLength(3)
                    .HasColumnName("DANGER_IMDG2");

                entity.Property(e => e.DangerImdg3)
                    .HasMaxLength(3)
                    .HasColumnName("DANGER_IMDG3");

                entity.Property(e => e.DangerImdg4)
                    .HasMaxLength(3)
                    .HasColumnName("DANGER_IMDG4");

                entity.Property(e => e.DangerImdg5)
                    .HasMaxLength(3)
                    .HasColumnName("DANGER_IMDG5");

                entity.Property(e => e.DangerUn1)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN1");

                entity.Property(e => e.DangerUn2)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN2");

                entity.Property(e => e.DangerUn3)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN3");

                entity.Property(e => e.DangerUn4)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN4");

                entity.Property(e => e.DangerUn5)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN5");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.DeliveryTerm)
                    .HasPrecision(3)
                    .HasColumnName("DELIVERY_TERM");

                entity.Property(e => e.DeliveryType)
                    .HasMaxLength(4)
                    .HasColumnName("DELIVERY_TYPE");

                entity.Property(e => e.DrayCd)
                    .HasMaxLength(5)
                    .HasColumnName("DRAY_CD");

                entity.Property(e => e.DrayNmJpn)
                    .HasMaxLength(60)
                    .HasColumnName("DRAY_NM_JPN");

                entity.Property(e => e.DsServiceCd)
                    .HasMaxLength(10)
                    .HasColumnName("DS_SERVICE_CD");

                entity.Property(e => e.FinalDestinationCd)
                    .HasMaxLength(5)
                    .HasColumnName("FINAL_DESTINATION_CD");

                entity.Property(e => e.FinalDestinationNm)
                    .HasMaxLength(20)
                    .HasColumnName("FINAL_DESTINATION_NM");

                entity.Property(e => e.ForwarderAddress)
                    .HasMaxLength(100)
                    .HasColumnName("FORWARDER_ADDRESS");

                entity.Property(e => e.ForwarderCd)
                    .HasMaxLength(5)
                    .HasColumnName("FORWARDER_CD");

                entity.Property(e => e.ForwarderNm)
                    .HasMaxLength(50)
                    .HasColumnName("FORWARDER_NM");

                entity.Property(e => e.FreightformCd)
                    .HasMaxLength(3)
                    .HasColumnName("FREIGHTFORM_CD");

                entity.Property(e => e.GrossWeight)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("GROSS_WEIGHT");

                entity.Property(e => e.GrossWeightUnit)
                    .HasMaxLength(3)
                    .HasColumnName("GROSS_WEIGHT_UNIT");

                entity.Property(e => e.HsCd)
                    .HasMaxLength(10)
                    .HasColumnName("HS_CD");

                entity.Property(e => e.IsDummy).HasColumnName("IS_DUMMY");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.LdServiceCd)
                    .HasMaxLength(10)
                    .HasColumnName("LD_SERVICE_CD");

                entity.Property(e => e.Measurement)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("MEASUREMENT");

                entity.Property(e => e.MeasurementUnit)
                    .HasMaxLength(3)
                    .HasColumnName("MEASUREMENT_UNIT");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsProcessFlg).HasColumnName("NACCS_PROCESS_FLG");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.OnceLandFlg).HasColumnName("ONCE_LAND_FLG");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.OperatorNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("OPERATOR_NM_JPN");

                entity.Property(e => e.OriginalVoyNo)
                    .HasMaxLength(11)
                    .HasColumnName("ORIGINAL_VOY_NO");

                entity.Property(e => e.PackageCd)
                    .HasMaxLength(2)
                    .HasColumnName("PACKAGE_CD");

                entity.Property(e => e.PermissionDate)
                    .HasPrecision(3)
                    .HasColumnName("PERMISSION_DATE");

                entity.Property(e => e.PermissionInYard)
                    .HasMaxLength(1)
                    .HasColumnName("PERMISSION_IN_YARD");

                entity.Property(e => e.PermissionNo)
                    .HasMaxLength(35)
                    .HasColumnName("PERMISSION_NO");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD");

                entity.Property(e => e.Pol)
                    .HasMaxLength(5)
                    .HasColumnName("POL");

                entity.Property(e => e.Por)
                    .HasMaxLength(5)
                    .HasColumnName("POR");

                entity.Property(e => e.PortScheduleId).HasColumnName("PORT_SCHEDULE_ID");

                entity.Property(e => e.Pot)
                    .HasMaxLength(5)
                    .HasColumnName("POT");

                entity.Property(e => e.PowerPlug).HasColumnName("POWER_PLUG");

                entity.Property(e => e.Quantity).HasColumnName("QUANTITY");

                entity.Property(e => e.ReceiptPlaceCd)
                    .HasMaxLength(5)
                    .HasColumnName("RECEIPT_PLACE_CD");

                entity.Property(e => e.ReceiveType)
                    .HasMaxLength(4)
                    .HasColumnName("RECEIVE_TYPE");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(100)
                    .HasColumnName("REMARKS");

                entity.Property(e => e.RemarksAdd)
                    .HasMaxLength(100)
                    .HasColumnName("REMARKS_ADD");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.SetTemperature)
                    .HasMaxLength(8)
                    .HasColumnName("SET_TEMPERATURE");

                entity.Property(e => e.ShipperAddr)
                    .HasMaxLength(200)
                    .HasColumnName("SHIPPER_ADDR");

                entity.Property(e => e.ShipperNm)
                    .HasMaxLength(175)
                    .HasColumnName("SHIPPER_NM");

                entity.Property(e => e.ShippingAddr)
                    .HasMaxLength(21)
                    .HasColumnName("SHIPPING_ADDR");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD");

                entity.Property(e => e.ShippingNmEng)
                    .HasMaxLength(50)
                    .HasColumnName("SHIPPING_NM_ENG");

                entity.Property(e => e.ShippingNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("SHIPPING_NM_JPN");

                entity.Property(e => e.SpecialRemarksCd)
                    .HasMaxLength(5)
                    .HasColumnName("SPECIAL_REMARKS_CD");

                entity.Property(e => e.TemperatureUnit)
                    .HasMaxLength(1)
                    .HasColumnName("TEMPERATURE_UNIT");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VentOpenRate).HasColumnName("VENT_OPEN_RATE");

                entity.Property(e => e.VentilationVolumeUnit)
                    .HasMaxLength(3)
                    .HasColumnName("VENTILATION_VOLUME_UNIT");

                entity.Property(e => e.VentilatorOpeningDiv)
                    .HasMaxLength(1)
                    .HasColumnName("VENTILATOR_OPENING_DIV");

                entity.Property(e => e.VesselCd)
                    .HasMaxLength(5)
                    .HasColumnName("VESSEL_CD");

                entity.Property(e => e.VesselNmEng)
                    .HasMaxLength(50)
                    .HasColumnName("VESSEL_NM_ENG");

                entity.Property(e => e.VesselNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("VESSEL_NM_JPN");

                entity.Property(e => e.VoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("VOYAGE_NO");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");
            });

            modelBuilder.Entity<MstContainer>(entity =>
            {
                entity.HasKey(e => e.ContainerInfoId);

                entity.ToTable("MST_CONTAINER");

                entity.HasComment("");

                entity.Property(e => e.ContainerInfoId)
                    .HasColumnName("CONTAINER_INFO_ID")
                    .HasComment("");

                entity.Property(e => e.AdminchangeNotificationNo)
                    .HasMaxLength(11)
                    .HasColumnName("ADMINCHANGE_NOTIFICATION_NO");

                entity.Property(e => e.AdminchangeOutputDate).HasColumnName("ADMINCHANGE_OUTPUT_DATE");

                entity.Property(e => e.AdministratorChange)
                    .HasColumnName("ADMINISTRATOR_CHANGE")
                    .HasComment("");

                entity.Property(e => e.AmountOfVentilation)
                    .HasMaxLength(10)
                    .HasColumnName("AMOUNT_OF_VENTILATION")
                    .HasComment("");

                entity.Property(e => e.AsDryFlg)
                    .HasColumnName("AS_DRY_FLG")
                    .HasComment("");

                entity.Property(e => e.BerthCd)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_CD")
                    .HasComment("");

                entity.Property(e => e.BlDivision)
                    .HasColumnName("BL_DIVISION")
                    .HasComment("");

                entity.Property(e => e.BookingId)
                    .HasColumnName("BOOKING_ID")
                    .HasComment("");

                entity.Property(e => e.CargoWeight)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("CARGO_WEIGHT")
                    .HasComment("");

                entity.Property(e => e.CarrierJp)
                    .HasMaxLength(50)
                    .HasColumnName("CARRIER_JP")
                    .HasComment("");

                entity.Property(e => e.ChartFlg)
                    .HasColumnName("CHART_FLG")
                    .HasComment("");

                entity.Property(e => e.ChartTakeoff)
                    .HasColumnName("CHART_TAKEOFF")
                    .HasComment("");

                entity.Property(e => e.Class)
                    .HasMaxLength(5)
                    .HasColumnName("CLASS")
                    .HasComment("");

                entity.Property(e => e.ClearanceId)
                    .HasColumnName("CLEARANCE_ID")
                    .HasComment("");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .HasComment("");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(14)
                    .HasColumnName("CONTAINER_NO")
                    .HasComment("");

                entity.Property(e => e.ContainerRemark)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_REMARK")
                    .HasComment("");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasComment("");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE")
                    .HasComment("");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT")
                    .HasComment("");

                entity.Property(e => e.CurrentReeferTemp)
                    .HasMaxLength(8)
                    .HasColumnName("CURRENT_REEFER_TEMP")
                    .HasComment("");

                entity.Property(e => e.CurrentReeferUnit)
                    .HasColumnName("CURRENT_REEFER_UNIT")
                    .HasComment("");

                entity.Property(e => e.DangerFlg)
                    .HasColumnName("DANGER_FLG")
                    .HasComment("");

                entity.Property(e => e.DangerImdg1)
                    .HasMaxLength(3)
                    .HasColumnName("DANGER_IMDG1")
                    .HasComment("");

                entity.Property(e => e.DangerImdg2)
                    .HasMaxLength(3)
                    .HasColumnName("DANGER_IMDG2")
                    .HasComment("");

                entity.Property(e => e.DangerImdg3)
                    .HasMaxLength(3)
                    .HasColumnName("DANGER_IMDG3")
                    .HasComment("");

                entity.Property(e => e.DangerImdg4)
                    .HasMaxLength(3)
                    .HasColumnName("DANGER_IMDG4")
                    .HasComment("");

                entity.Property(e => e.DangerImdg5)
                    .HasMaxLength(3)
                    .HasColumnName("DANGER_IMDG5")
                    .HasComment("");

                entity.Property(e => e.DangerImdg6)
                  .HasMaxLength(3)
                  .HasColumnName("DANGER_IMDG6")
                  .HasComment("");

                entity.Property(e => e.DangerImdg7)
                  .HasMaxLength(3)
                  .HasColumnName("DANGER_IMDG7")
                  .HasComment("");

                entity.Property(e => e.DangerImdg8)
                  .HasMaxLength(3)
                  .HasColumnName("DANGER_IMDG8")
                  .HasComment("");

                entity.Property(e => e.DangerImdg9)
                  .HasMaxLength(3)
                  .HasColumnName("DANGER_IMDG9")
                  .HasComment("");

                entity.Property(e => e.DangerImdg10)
                 .HasMaxLength(3)
                 .HasColumnName("DANGER_IMDG10")
                 .HasComment("");

                entity.Property(e => e.DangerUn1)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN1")
                    .HasComment("");

                entity.Property(e => e.DangerUn2)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN2")
                    .HasComment("");

                entity.Property(e => e.DangerUn3)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN3")
                    .HasComment("");

                entity.Property(e => e.DangerUn4)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN4")
                    .HasComment("");

                entity.Property(e => e.DangerUn5)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN5")
                    .HasComment("");

                entity.Property(e => e.DangerUn6)
                 .HasMaxLength(4)
                 .HasColumnName("DANGER_UN6")
                 .HasComment("");

                entity.Property(e => e.DangerUn7)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN7")
                    .HasComment("");

                entity.Property(e => e.DangerUn8)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN8")
                    .HasComment("");

                entity.Property(e => e.DangerUn9)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN9")
                    .HasComment("");

                entity.Property(e => e.DangerUn10)
                    .HasMaxLength(4)
                    .HasColumnName("DANGER_UN10")
                    .HasComment("");

                entity.Property(e => e.DeleteFlg)
                    .HasColumnName("DELETE_FLG")
                    .HasComment("");

                entity.Property(e => e.Delivery)
                    .HasMaxLength(5)
                    .HasColumnName("DELIVERY");

                entity.Property(e => e.DeliveryNo)
                    .HasMaxLength(12)
                    .HasColumnName("DELIVERY_NO");

                entity.Property(e => e.DemurrageFreeTimeEndDate)
                    .HasPrecision(3)
                    .HasColumnName("DEMURRAGE_FREE_TIME_END_DATE")
                    .HasComment("");

                entity.Property(e => e.DemurrageFreeTimeStartDate)
                    .HasPrecision(3)
                    .HasColumnName("DEMURRAGE_FREE_TIME_START_DATE")
                    .HasComment("");

                entity.Property(e => e.Departure)
                    .HasMaxLength(30)
                    .HasColumnName("DEPARTURE")
                    .HasComment("");

                entity.Property(e => e.DestNm)
                    .HasMaxLength(60)
                    .HasColumnName("DEST_NM")
                    .HasComment("");

                entity.Property(e => e.DkContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("DK_CONTAINER_TYPE");

                entity.Property(e => e.DrayCd)
                    .HasMaxLength(5)
                    .HasColumnName("DRAY_CD");

                entity.Property(e => e.DrayNmJpn)
                    .HasMaxLength(60)
                    .HasColumnName("DRAY_NM_JPN");

                entity.Property(e => e.DsServiceCd)
                    .HasMaxLength(10)
                    .HasColumnName("DS_SERVICE_CD");

                entity.Property(e => e.ExtendedDemurrageFreeTimeEndDate)
                    .HasPrecision(3)
                    .HasColumnName("EXTENDED_DEMURRAGE_FREE_TIME_END_DATE")
                    .HasComment("");

                entity.Property(e => e.FactsOfDomesticTransportExists)
                    .HasColumnName("FACTS_OF_DOMESTIC_TRANSPORT_EXISTS")
                    .HasComment("");

                entity.Property(e => e.FinalDestinationCd)
                    .HasMaxLength(5)
                    .HasColumnName("FINAL_DESTINATION_CD")
                    .HasComment("");

                entity.Property(e => e.ForwardingId)
                    .HasColumnName("FORWARDING_ID")
                    .HasComment("");

                entity.Property(e => e.FreightformCd)
                    .HasMaxLength(3)
                    .HasColumnName("FREIGHTFORM_CD")
                    .HasComment("");

                entity.Property(e => e.FtdFlg)
                    .HasColumnName("FTD_FLG")
                    .HasComment("");

                entity.Property(e => e.FtdSeal)
                    .HasMaxLength(15)
                    .HasColumnName("FTD_SEAL")
                    .HasComment("");

                entity.Property(e => e.GateRemark)
                    .HasMaxLength(80)
                    .HasColumnName("GATE_REMARK")
                    .HasComment("");

                entity.Property(e => e.GrossWeight)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("GROSS_WEIGHT")
                    .HasComment("");

                entity.Property(e => e.HandOverSealNo1)
                    .HasMaxLength(15)
                    .HasColumnName("HAND_OVER_SEAL_NO1")
                    .HasComment("");

                entity.Property(e => e.HandOverSealNo2)
                    .HasMaxLength(15)
                    .HasColumnName("HAND_OVER_SEAL_NO2")
                    .HasComment("");

                entity.Property(e => e.HandOverSealNo3)
                    .HasMaxLength(15)
                    .HasColumnName("HAND_OVER_SEAL_NO3")
                    .HasComment("");

                entity.Property(e => e.HsCd)
                    .HasMaxLength(10)
                    .HasColumnName("HS_CD")
                    .HasComment("");

                entity.Property(e => e.IdnotifyNo)
                    .HasMaxLength(2)
                    .HasColumnName("IDNOTIFY_NO")
                    .HasComment("");

                entity.Property(e => e.ImpOrExp)
                    .HasColumnName("IMP_OR_EXP")
                    .HasComment("");

                entity.Property(e => e.InspectionId)
                    .HasColumnName("INSPECTION_ID")
                    .HasComment("");

                entity.Property(e => e.InventoryStatus)
                    .HasMaxLength(4)
                    .HasColumnName("INVENTORY_STATUS")
                    .HasComment("");

                entity.Property(e => e.IsSoc)
                    .HasColumnName("IS_SOC")
                    .HasComment("");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD")
                    .HasComment("");

                entity.Property(e => e.LclFcl)
                    .HasMaxLength(3)
                    .HasColumnName("LCL_FCL")
                    .HasComment("");

                entity.Property(e => e.LdCy)
                    .HasMaxLength(30)
                    .HasColumnName("LD_CY")
                    .HasComment("");

                entity.Property(e => e.LdServiceCd)
                    .HasMaxLength(10)
                    .HasColumnName("LD_SERVICE_CD");

                entity.Property(e => e.ListNo)
                    .HasMaxLength(20)
                    .HasColumnName("LIST_NO")
                    .HasComment("");

                entity.Property(e => e.ManagementFlg)
                    .HasColumnName("MANAGEMENT_FLG")
                    .HasComment("");

                entity.Property(e => e.Movement)
                    .HasMaxLength(30)
                    .HasColumnName("MOVEMENT")
                    .HasComment("");

                entity.Property(e => e.MovementPlaceCd)
                    .HasMaxLength(5)
                    .HasColumnName("MOVEMENT_PLACE_CD")
                    .HasComment("");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsOpCd)
                    .HasMaxLength(5)
                    .HasColumnName("NACCS_OP_CD");

                entity.Property(e => e.NaccsProcessFlg).HasColumnName("NACCS_PROCESS_FLG");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD")
                    .HasComment("");

                entity.Property(e => e.OperatorNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("OPERATOR_NM_JPN")
                    .HasComment("");

                entity.Property(e => e.OverLengthAfter)
                    .HasColumnName("OVER_LENGTH_AFTER")
                    .HasComment("");

                entity.Property(e => e.OverLengthFront)
                    .HasColumnName("OVER_LENGTH_FRONT")
                    .HasComment("");

                entity.Property(e => e.OverSizeFlg)
                    .HasColumnName("OVER_SIZE_FLG")
                    .HasComment("");

                entity.Property(e => e.OverTop)
                    .HasColumnName("OVER_TOP")
                    .HasComment("");

                entity.Property(e => e.OverWideLeft)
                    .HasColumnName("OVER_WIDE_LEFT")
                    .HasComment("");

                entity.Property(e => e.OverWideRight)
                    .HasColumnName("OVER_WIDE_RIGHT")
                    .HasComment("");

                entity.Property(e => e.PackageCd)
                    .HasMaxLength(2)
                    .HasColumnName("PACKAGE_CD")
                    .HasComment("");

                entity.Property(e => e.PackageNm)
                    .HasMaxLength(20)
                    .HasColumnName("PACKAGE_NM")
                    .HasComment("");

                entity.Property(e => e.PackunitId)
                    .HasColumnName("PACKUNIT_ID")
                    .HasComment("");

                entity.Property(e => e.PickupPlaceCd)
                    .HasMaxLength(5)
                    .HasColumnName("PICKUP_PLACE_CD")
                    .HasComment("");

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .HasColumnName("PLACARD_NO")
                    .HasComment("");

                entity.Property(e => e.PlaceOfArrivalCd)
                    .HasMaxLength(6)
                    .HasColumnName("PLACE_OF_ARRIVAL_CD");

                entity.Property(e => e.PlaceOfArrivalNm)
                    .HasMaxLength(60)
                    .HasColumnName("PLACE_OF_ARRIVAL_NM");

                entity.Property(e => e.PlugRmk)
                    .HasMaxLength(8)
                    .HasColumnName("PLUG_RMK")
                    .HasComment("");

                entity.Property(e => e.PlugTime)
                    .HasPrecision(3)
                    .HasColumnName("PLUG_TIME")
                    .HasComment("");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD")
                    .HasComment("");

                entity.Property(e => e.Pol)
                    .HasMaxLength(5)
                    .HasColumnName("POL")
                    .HasComment("");

                entity.Property(e => e.PortScheduleId)
                    .HasColumnName("PORT_SCHEDULE_ID")
                    .HasComment("");

                entity.Property(e => e.Pot)
                    .HasMaxLength(5)
                    .HasColumnName("POT")
                    .HasComment("");

                entity.Property(e => e.PowerPlug)
                    .HasColumnName("POWER_PLUG")
                    .HasComment("");

                entity.Property(e => e.PreEmplacementDate)
                    .HasPrecision(3)
                    .HasColumnName("PRE_EMPLACEMENT_DATE")
                    .HasComment("");

                entity.Property(e => e.Precool)
                    .HasColumnName("PRECOOL")
                    .HasComment("");

                entity.Property(e => e.PrivateStatusCd)
                    .HasMaxLength(4)
                    .HasColumnName("PRIVATE_STATUS_CD");

                entity.Property(e => e.Pti)
                    .HasMaxLength(5)
                    .HasColumnName("PTI")
                    .HasComment("");

                entity.Property(e => e.PtiDate)
                    .HasPrecision(3)
                    .HasColumnName("PTI_DATE")
                    .HasComment("");

                entity.Property(e => e.PurposeOfGateInout).HasColumnName("PURPOSE_OF_GATE_INOUT");

                entity.Property(e => e.RankCd)
                    .HasMaxLength(2)
                    .HasColumnName("RANK_CD")
                    .HasComment("");

                entity.Property(e => e.ReexportPermissionDate)
                    .HasPrecision(3)
                    .HasColumnName("REEXPORT_PERMISSION_DATE")
                    .HasComment("");

                entity.Property(e => e.ReexportPermissionNo)
                    .HasMaxLength(20)
                    .HasColumnName("REEXPORT_PERMISSION_NO")
                    .HasComment("");

                entity.Property(e => e.ReexportPermissionOperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("REEXPORT_PERMISSION_OPERATOR_CD")
                    .HasComment("");

                entity.Property(e => e.RefFlg)
                    .HasColumnName("REF_FLG")
                    .HasComment("");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(100)
                    .HasColumnName("REMARKS")
                    .HasComment("");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.Reseal1)
                    .HasMaxLength(15)
                    .HasColumnName("RESEAL1")
                    .HasComment("");

                entity.Property(e => e.Reseal2)
                    .HasMaxLength(15)
                    .HasColumnName("RESEAL2")
                    .HasComment("");

                entity.Property(e => e.Reseal3)
                    .HasMaxLength(15)
                    .HasColumnName("RESEAL3")
                    .HasComment("");

                entity.Property(e => e.Reseal4)
                    .HasMaxLength(15)
                    .HasColumnName("RESEAL4")
                    .HasComment("");

                entity.Property(e => e.Reseal5)
                    .HasMaxLength(15)
                    .HasColumnName("RESEAL5")
                    .HasComment("");

                entity.Property(e => e.Reseal6)
                    .HasMaxLength(15)
                    .HasColumnName("RESEAL6")
                    .HasComment("");

                entity.Property(e => e.ResealReason1)
                    .HasColumnName("RESEAL_REASON1")
                    .HasComment("");

                entity.Property(e => e.ResealReason2)
                    .HasColumnName("RESEAL_REASON2")
                    .HasComment("");

                entity.Property(e => e.ResealReason3)
                    .HasColumnName("RESEAL_REASON3")
                    .HasComment("");

                entity.Property(e => e.ResealReason4)
                    .HasColumnName("RESEAL_REASON4")
                    .HasComment("");

                entity.Property(e => e.ResealReason5)
                    .HasColumnName("RESEAL_REASON5")
                    .HasComment("");

                entity.Property(e => e.ResealReason6)
                    .HasColumnName("RESEAL_REASON6")
                    .HasComment("");

                entity.Property(e => e.ReturnPlaceCd)
                    .HasMaxLength(6)
                    .HasColumnName("RETURN_PLACE_CD")
                    .HasComment("");

                entity.Property(e => e.ReturnPreplace)
                    .HasMaxLength(50)
                    .HasColumnName("RETURN_PREPLACE")
                    .HasComment("");

                entity.Property(e => e.RoutesCd)
                    .HasMaxLength(10)
                    .HasColumnName("ROUTES_CD")
                    .HasComment("");

                entity.Property(e => e.RssRewritesTransportationDestination)
                    .HasColumnName("RSS_REWRITES_TRANSPORTATION_DESTINATION")
                    .HasComment("");

                entity.Property(e => e.Seal1)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL1")
                    .HasComment("");

                entity.Property(e => e.Seal2)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL2")
                    .HasComment("");

                entity.Property(e => e.Seal3)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL3")
                    .HasComment("");

                entity.Property(e => e.Seal4)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL4")
                    .HasComment("");

                entity.Property(e => e.Seal5)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL5")
                    .HasComment("");

                entity.Property(e => e.Seal6)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL6")
                    .HasComment("");

                entity.Property(e => e.SealModifyFlg)
                    .HasColumnName("SEAL_MODIFY_FLG")
                    .HasComment("");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8)
                    .HasColumnName("SET_REEFER_TEMP")
                    .HasComment("");

                entity.Property(e => e.SetReeferUnit)
                    .HasColumnName("SET_REEFER_UNIT")
                    .HasComment("");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD")
                    .HasComment("");

                entity.Property(e => e.ShippingNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("SHIPPING_NM_JPN")
                    .HasComment("");

                entity.Property(e => e.SpVanFlg)
                    .HasColumnName("SP_VAN_FLG")
                    .HasComment("");

                entity.Property(e => e.SpecialRemarksCd)
                    .HasMaxLength(5)
                    .HasColumnName("SPECIAL_REMARKS_CD")
                    .HasComment("");

                entity.Property(e => e.StowReqCd).HasColumnName("STOW_REQ_CD");

                entity.Property(e => e.TransportationDestination)
                    .HasMaxLength(50)
                    .HasColumnName("TRANSPORTATION_DESTINATION")
                    .HasComment("");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VanFlg)
                    .HasColumnName("VAN_FLG")
                    .HasComment("");

                entity.Property(e => e.VentOpenRate)
                    .HasColumnName("VENT_OPEN_RATE")
                    .HasComment("");

                entity.Property(e => e.VentilationVolumeUnit)
                    .HasMaxLength(3)
                    .HasColumnName("VENTILATION_VOLUME_UNIT")
                    .HasComment("");

                entity.Property(e => e.VentilatorOpeningDiv).HasColumnName("VENTILATOR_OPENING_DIV");

                entity.Property(e => e.VesselCd)
                    .HasMaxLength(5)
                    .HasColumnName("VESSEL_CD")
                    .HasComment("");

                entity.Property(e => e.VesselNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("VESSEL_NM_JPN")
                    .HasComment("");

                entity.Property(e => e.VoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("VOYAGE_NO")
                    .HasComment("");

                entity.Property(e => e.YardLocation)
                    .HasMaxLength(12)
                    .HasColumnName("YARD_LOCATION")
                    .HasComment("");

                entity.Property(e => e.VanIsSeq)
                    .HasMaxLength(4)
                    .HasColumnName("VAN_IN_SEQ")
                    .HasComment("");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.TerminalEntryDate)
                    .HasPrecision(3)
                    .HasColumnName("TERMINAL_ENTRY_DATE");
            });

            modelBuilder.Entity<MstContainerDamage>(entity =>
            {
                entity.ToTable("MST_CONTAINER_DAMAGES");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(14)
                    .HasColumnName("CONTAINER_NO");

                entity.Property(e => e.CreateDt).HasColumnName("CREATE_DT");

                entity.Property(e => e.DamageLevelId).HasColumnName("DAMAGE_LEVEL_ID");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.UpdateDt).HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstContainerDamageDetail>(entity =>
            {
                entity.ToTable("MST_CONTAINER_DAMAGE_DETAILS");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ContainerDamageId).HasColumnName("CONTAINER_DAMAGE_ID");

                entity.Property(e => e.CreateDt).HasColumnName("CREATE_DT");

                entity.Property(e => e.DamageSurfaceCode)
                    .HasMaxLength(1)
                    .HasColumnName("DAMAGE_SURFACE_CODE");

                entity.Property(e => e.DamageTypeId).HasColumnName("DAMAGE_TYPE_ID");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Label)
                    .HasMaxLength(3)
                    .HasColumnName("LABEL");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS");

                entity.Property(e => e.UpdateDt).HasColumnName("UPDATE_DT");

                entity.Property(e => e.XCoordinate)
                    .HasColumnType("decimal(5, 2)")
                    .HasColumnName("X_COORDINATE");

                entity.Property(e => e.YCoordinate)
                    .HasColumnType("decimal(5, 2)")
                    .HasColumnName("Y_COORDINATE");
            });

            modelBuilder.Entity<MstDamage>(entity =>
            {
                entity.HasKey(e => e.DamageId);

                entity.ToTable("MST_DAMAGE");

                entity.Property(e => e.DamageId).HasColumnName("DAMAGE_ID");

                entity.Property(e => e.ContainerInfoId).HasColumnName("CONTAINER_INFO_ID");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DamageCleanCostDiv).HasColumnName("DAMAGE_CLEAN_COST_DIV");

                entity.Property(e => e.DamageCleanDiv).HasColumnName("DAMAGE_CLEAN_DIV");

                entity.Property(e => e.DamageContentsCd)
                    .HasMaxLength(2)
                    .HasColumnName("DAMAGE_CONTENTS_CD");

                entity.Property(e => e.DamagePartsCd)
                    .HasMaxLength(2)
                    .HasColumnName("DAMAGE_PARTS_CD");

                entity.Property(e => e.DamagePointDtlCd)
                    .HasMaxLength(2)
                    .HasColumnName("DAMAGE_POINT_DTL_CD");

                entity.Property(e => e.DamageRemark)
                    .HasMaxLength(50)
                    .HasColumnName("DAMAGE_REMARK");

                entity.Property(e => e.DamageRepairCostDiv).HasColumnName("DAMAGE_REPAIR_COST_DIV");

                entity.Property(e => e.DamageRepairDiv).HasColumnName("DAMAGE_REPAIR_DIV");

                entity.Property(e => e.DamageSplitCd)
                    .HasMaxLength(2)
                    .HasColumnName("DAMAGE_SPLIT_CD");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstEdiMonitor>(entity =>
            {
                entity.HasKey(e => e.MessegeId);

                entity.ToTable("MST_EDI_MONITOR");

                entity.Property(e => e.MessegeId).HasColumnName("MESSEGE_ID");

                entity.Property(e => e.ContainerInfoId).HasColumnName("CONTAINER_INFO_ID");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(14)
                    .HasColumnName("CONTAINER_NO");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.DisplayFlg).HasColumnName("DISPLAY_FLG");

                entity.Property(e => e.EdiType)
                    .HasMaxLength(10)
                    .HasColumnName("EDI_TYPE");

                entity.Property(e => e.Error).HasColumnName("ERROR");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.ProcessTime)
                    .HasPrecision(3)
                    .HasColumnName("PROCESS_TIME");

                entity.Property(e => e.ReceiveFile)
                    .HasMaxLength(256)
                    .HasColumnName("RECEIVE_FILE");

                entity.Property(e => e.SendFile)
                    .HasMaxLength(256)
                    .HasColumnName("SEND_FILE");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstEir>(entity =>
            {
                entity.ToTable("MST_EIRS");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.AmountOfVentilation)
                    .HasMaxLength(10)
                    .HasColumnName("AMOUNT_OF_VENTILATION")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.CargoManagedNo)
                    .HasMaxLength(35)
                    .HasColumnName("CARGO_MANAGED_NO");

                entity.Property(e => e.CargoOwner)
                    .HasMaxLength(175)
                    .HasColumnName("CARGO_OWNER")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_HEIGHT");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(14)
                    .HasColumnName("CONTAINER_NO");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE");

                entity.Property(e => e.CreatedDt)
                    .HasColumnName("CREATED_DT")
                    .HasDefaultValueSql("('0001-01-01T00:00:00.0000000')");

                entity.Property(e => e.CreatedUser)
                    .HasMaxLength(50)
                    .HasColumnName("CREATED_USER");

                entity.Property(e => e.CurrentReeferTemp)
                    .HasMaxLength(8)
                    .HasColumnName("CURRENT_REEFER_TEMP")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.CurrentReeferUnitC).HasColumnName("CURRENT_REEFER_UNIT_C");

                entity.Property(e => e.CurrentReeferUnitF).HasColumnName("CURRENT_REEFER_UNIT_F");

                entity.Property(e => e.DrayNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("DRAY_NM_JPN")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.FinalDestinationCd)
                    .HasMaxLength(5)
                    .HasColumnName("FINAL_DESTINATION_CD");

                entity.Property(e => e.FreightformCd)
                    .HasMaxLength(3)
                    .HasColumnName("FREIGHTFORM_CD");

                entity.Property(e => e.GateInoutDiv).HasColumnName("GATE_INOUT_DIV");

                entity.Property(e => e.GateInoutDt).HasColumnName("GATE_INOUT_DT");

                entity.Property(e => e.GrossWeight)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("GROSS_WEIGHT");

                entity.Property(e => e.IsDeleted).HasColumnName("IS_DELETED");

                entity.Property(e => e.OperatorNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("OPERATOR_NM_JPN");

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(50)
                    .HasColumnName("PLACARD_NO")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.PlaceOfArrivalNm)
                    .HasMaxLength(35)
                    .HasColumnName("PLACE_OF_ARRIVAL_NM")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD");

                entity.Property(e => e.PurposeOfGateInout).HasColumnName("PURPOSE_OF_GATE_INOUT");

                entity.Property(e => e.ReceptGateArea)
                    .HasMaxLength(10)
                    .HasColumnName("RECEPT_GATE_AREA")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.ReturnReplace)
                    .HasMaxLength(50)
                    .HasColumnName("RETURN_REPLACE")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.Seal1)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL1")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.Seal2)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL2")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.Seal3)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL3")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8)
                    .HasColumnName("SET_REEFER_TEMP")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.SetReeferUnitC).HasColumnName("SET_REEFER_UNIT_C");

                entity.Property(e => e.SetReeferUnitF).HasColumnName("SET_REEFER_UNIT_F");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.ShippingNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("SHIPPING_NM_JPN")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.TerminalNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("TERMINAL_NM_JPN")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.VentOpenRate).HasColumnName("VENT_OPEN_RATE");

                entity.Property(e => e.VentilatorClose).HasColumnName("VENTILATOR_CLOSE");

                entity.Property(e => e.VentilatorOpen).HasColumnName("VENTILATOR_OPEN");

                entity.Property(e => e.VesselNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("VESSEL_NM_JPN")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.VoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("VOYAGE_NO")
                    .HasDefaultValueSql("(N'')");
            });

            modelBuilder.Entity<MstEirDamage>(entity =>
            {
                entity.ToTable("MST_EIR_DAMAGES");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CreatedDt).HasColumnName("CREATED_DT");

                entity.Property(e => e.CreatedUser)
                    .HasMaxLength(50)
                    .HasColumnName("CREATED_USER");

                entity.Property(e => e.DamageLabel)
                    .HasMaxLength(3)
                    .HasColumnName("DAMAGE_LABEL");

                entity.Property(e => e.DamageSurfaceCode)
                    .HasMaxLength(1)
                    .HasColumnName("DAMAGE_SURFACE_CODE");

                entity.Property(e => e.DamageTypeCode)
                    .HasMaxLength(2)
                    .HasColumnName("DAMAGE_TYPE_CODE");

                entity.Property(e => e.EirId).HasColumnName("EIR_ID");

                entity.Property(e => e.IsDeleted).HasColumnName("IS_DELETED");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS");

                entity.Property(e => e.XCoordinate)
                    .HasColumnType("decimal(5, 2)")
                    .HasColumnName("X_COORDINATE");

                entity.Property(e => e.YCoordinate)
                    .HasColumnType("decimal(5, 2)")
                    .HasColumnName("Y_COORDINATE");
            });

            modelBuilder.Entity<MstEirPrintRequest>(entity =>
            {
                entity.ToTable("MST_EIR_PRINT_REQUESTS");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.MsmPrinterId).HasColumnName("MSM_PRINTER_ID");

                entity.Property(e => e.MstEirId).HasColumnName("MST_EIR_ID");
            });

            modelBuilder.Entity<MstForwarding>(entity =>
            {
                entity.HasKey(e => e.ForwardingId);

                entity.ToTable("MST_FORWARDING");

                entity.Property(e => e.ForwardingId).HasColumnName("FORWARDING_ID");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.DsServiceCd)
                    .HasMaxLength(10)
                    .HasColumnName("DS_SERVICE_CD");

                entity.Property(e => e.ForwardingDate)
                    .HasPrecision(3)
                    .HasColumnName("FORWARDING_DATE");

                entity.Property(e => e.ForwardingDiv).HasColumnName("FORWARDING_DIV");

                entity.Property(e => e.ForwardingFrom)
                    .HasMaxLength(30)
                    .HasColumnName("FORWARDING_FROM");

                entity.Property(e => e.ForwardingNo)
                    .HasMaxLength(35)
                    .HasColumnName("FORWARDING_NO");

                entity.Property(e => e.ForwardingTo)
                    .HasMaxLength(30)
                    .HasColumnName("FORWARDING_TO");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.LdServiceCd)
                    .HasMaxLength(10)
                    .HasColumnName("LD_SERVICE_CD");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.OperatorNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("OPERATOR_NM_JPN");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(100)
                    .HasColumnName("REMARKS");

                entity.Property(e => e.RemarksAdd)
                    .HasMaxLength(100)
                    .HasColumnName("REMARKS_ADD");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD");

                entity.Property(e => e.ShippingNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("SHIPPING_NM_JPN");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselCd)
                    .HasMaxLength(5)
                    .HasColumnName("VESSEL_CD");

                entity.Property(e => e.VesselNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("VESSEL_NM_JPN");

                entity.Property(e => e.VoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("VOYAGE_NO");
            });

            modelBuilder.Entity<MstInspection>(entity =>
            {
                entity.HasKey(e => e.InspectionId);

                entity.ToTable("MST_INSPECTION");

                entity.HasIndex(e => e.ContainerInfoId, "IDX_MST_INSPECTION_CONTAINER");

                entity.Property(e => e.InspectionId).HasColumnName("INSPECTION_ID");

                entity.Property(e => e.ContainerInfoId).HasColumnName("CONTAINER_INFO_ID");

                entity.Property(e => e.ContinuationInspectionFlg).HasColumnName("CONTINUATION_INSPECTION_FLG");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.ImpOrExp).HasColumnName("IMP_OR_EXP");

                entity.Property(e => e.InspectionCd)
                    .HasMaxLength(5)
                    .HasColumnName("INSPECTION_CD");

                entity.Property(e => e.InspectionCompletionDate)
                    .HasPrecision(3)
                    .HasColumnName("INSPECTION_COMPLETION_DATE");

                entity.Property(e => e.InspectionCompletionFlg).HasColumnName("INSPECTION_COMPLETION_FLG");

                entity.Property(e => e.InspectionContentsDiv).HasColumnName("INSPECTION_CONTENTS_DIV");

                entity.Property(e => e.InspectionDate)
                    .HasPrecision(3)
                    .HasColumnName("INSPECTION_DATE");

                entity.Property(e => e.InspectionEndDt)
                    .HasPrecision(3)
                    .HasColumnName("INSPECTION_END_DT");

                entity.Property(e => e.InspectionNm)
                    .HasMaxLength(50)
                    .HasColumnName("INSPECTION_NM");

                entity.Property(e => e.InspectionStartDt)
                    .HasPrecision(3)
                    .HasColumnName("INSPECTION_START_DT");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsProcessFlg).HasColumnName("NACCS_PROCESS_FLG");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.OperatorNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("OPERATOR_NM_JPN");

                entity.Property(e => e.PortScheduleId).HasColumnName("PORT_SCHEDULE_ID");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(100)
                    .HasColumnName("REMARKS");

                entity.Property(e => e.SamplePermitNo)
                    .HasMaxLength(11)
                    .HasColumnName("SAMPLE_PERMIT_NO");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD");

                entity.Property(e => e.ShippingNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("SHIPPING_NM_JPN");

                entity.Property(e => e.TakeOutEndDate)
                    .HasPrecision(3)
                    .HasColumnName("TAKE_OUT_END_DATE");

                entity.Property(e => e.TakeOutStartDate)
                    .HasPrecision(3)
                    .HasColumnName("TAKE_OUT_START_DATE");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselCd)
                    .HasMaxLength(5)
                    .HasColumnName("VESSEL_CD");

                entity.Property(e => e.VesselNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("VESSEL_NM_JPN");

                entity.Property(e => e.VoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("VOYAGE_NO");

                entity.Property(e => e.WithoutReturnFlg).HasColumnName("WITHOUT_RETURN_FLG");
            });

            modelBuilder.Entity<MstNacc>(entity =>
            {
                entity.HasKey(e => e.NaccsId);

                entity.ToTable("MST_NACCS");

                entity.Property(e => e.NaccsId).HasColumnName("NACCS_ID");

                entity.Property(e => e.BlId).HasColumnName("BL_ID");

                entity.Property(e => e.BlNo)
                    .HasMaxLength(35)
                    .HasColumnName("BL_NO");

                entity.Property(e => e.BookingId).HasColumnName("BOOKING_ID");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(35)
                    .HasColumnName("BOOKING_NO");

                entity.Property(e => e.ContainerInfoId).HasColumnName("CONTAINER_INFO_ID");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(14)
                    .HasColumnName("CONTAINER_NO");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsFolder)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_FOLDER");

                entity.Property(e => e.NaccsReceiveFile)
                    .HasMaxLength(256)
                    .HasColumnName("NACCS_RECEIVE_FILE");

                entity.Property(e => e.NaccsSendFile)
                    .HasMaxLength(256)
                    .HasColumnName("NACCS_SEND_FILE");

                entity.Property(e => e.NaccsType).HasColumnName("NACCS_TYPE");

                entity.Property(e => e.PortScheduleId).HasColumnName("PORT_SCHEDULE_ID");

                entity.Property(e => e.ProcessTime)
                    .HasPrecision(3)
                    .HasColumnName("PROCESS_TIME");

                entity.Property(e => e.SendrequestFlag).HasColumnName("SENDREQUEST_FLAG");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.WorkScheduleId).HasColumnName("WORK_SCHEDULE_ID");
            });

            modelBuilder.Entity<MstNaccsCcl>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_CCL");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.CreateDt).HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Lpr)
                    .HasMaxLength(5)
                    .HasColumnName("LPR");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt).HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt).HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Sen)
                    .HasMaxLength(9)
                    .HasColumnName("SEN");

                entity.Property(e => e.Sna)
                    .HasMaxLength(35)
                    .HasColumnName("SNA");

                entity.Property(e => e.UpdateDt).HasColumnName("UPDATE_DT");

                entity.Property(e => e.Voy)
                    .HasMaxLength(10)
                    .HasColumnName("VOY");
            });

            modelBuilder.Entity<MstNaccsCcx>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_CCX");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.Cgo)
                    .HasMaxLength(35)
                    .HasColumnName("CGO");

                entity.Property(e => e.Cno)
                    .HasMaxLength(12)
                    .HasColumnName("CNO");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.Dch)
                    .HasMaxLength(1)
                    .HasColumnName("DCH");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Dm1)
                    .HasMaxLength(5)
                    .HasColumnName("DM_1");

                entity.Property(e => e.Dm2)
                    .HasMaxLength(5)
                    .HasColumnName("DM_2");

                entity.Property(e => e.Dm3)
                    .HasMaxLength(5)
                    .HasColumnName("DM_3");

                entity.Property(e => e.Dm4)
                    .HasMaxLength(5)
                    .HasColumnName("DM_4");

                entity.Property(e => e.Dm5)
                    .HasMaxLength(5)
                    .HasColumnName("DM_5");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Sel1)
                    .HasMaxLength(15)
                    .HasColumnName("SEL1");

                entity.Property(e => e.Sel2)
                    .HasMaxLength(15)
                    .HasColumnName("SEL2");

                entity.Property(e => e.Sel3)
                    .HasMaxLength(15)
                    .HasColumnName("SEL3");

                entity.Property(e => e.Sel4)
                    .HasMaxLength(15)
                    .HasColumnName("SEL4");

                entity.Property(e => e.Sel5)
                    .HasMaxLength(15)
                    .HasColumnName("SEL5");

                entity.Property(e => e.Sel6)
                    .HasMaxLength(15)
                    .HasColumnName("SEL6");

                entity.Property(e => e.Spc)
                    .HasMaxLength(3)
                    .HasColumnName("SPC");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstNaccsClr>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_CLR");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.Lfd)
                    .HasMaxLength(1)
                    .HasColumnName("LFD");

                entity.Property(e => e.Knd)
                    .HasMaxLength(1)
                    .HasColumnName("KND");

                entity.Property(e => e.Lno)
                   .HasMaxLength(11)
                   .HasColumnName("LNO");

                entity.Property(e => e.Cdt)
                   .HasMaxLength(8)
                   .HasColumnName("CDT");

                entity.Property(e => e.Sen)
                   .HasMaxLength(9)
                   .HasColumnName("SEN");

                entity.Property(e => e.Sna)
                   .HasMaxLength(35)
                   .HasColumnName("SNA");

                entity.Property(e => e.Lpr)
                   .HasMaxLength(5)
                   .HasColumnName("LPR");

                entity.Property(e => e.Voy)
                   .HasMaxLength(10)
                   .HasColumnName("VOY");

                entity.Property(e => e.Plc)
                   .HasMaxLength(5)
                   .HasColumnName("PLC");

                entity.Property(e => e.Brt)
                   .HasMaxLength(5)
                   .HasColumnName("BRT");

                entity.Property(e => e.Cmc)
                   .HasMaxLength(17)
                   .HasColumnName("CMC");

                entity.Property(e => e.Cmn)
                   .HasMaxLength(70)
                   .HasColumnName("CMN");

                entity.Property(e => e.Cma)
                   .HasMaxLength(105)
                   .HasColumnName("CMA");

                entity.Property(e => e.Ovr)
                   .HasMaxLength(1)
                   .HasColumnName("OVR");

                entity.Property(e => e.CnrCount).HasColumnName("CNR_COUNT");

                entity.Property(e => e.ListNo)
                   .HasMaxLength(3)
                   .HasColumnName("LIST_NO");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstNaccsContainer>(entity =>
            {
                entity.HasKey(e => e.LinkId);

                entity.ToTable("MST_NACCS_CONTAINER");

                entity.Property(e => e.LinkId).HasColumnName("LINK_ID");

                entity.Property(e => e.Bln)
                    .HasMaxLength(35)
                    .HasColumnName("BLN");

                entity.Property(e => e.Cno)
                    .HasMaxLength(12)
                    .HasColumnName("CNO");

                entity.Property(e => e.Cow)
                    .HasMaxLength(3)
                    .HasColumnName("COW");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.Ctr)
                    .HasMaxLength(1)
                    .HasColumnName("CTR");

                entity.Property(e => e.Dch)
                    .HasMaxLength(1)
                    .HasColumnName("DCH");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Dlv)
                    .HasMaxLength(2)
                    .HasColumnName("DLV");

                entity.Property(e => e.Dm1)
                    .HasMaxLength(5)
                    .HasColumnName("DM_1");

                entity.Property(e => e.Dm2)
                    .HasMaxLength(5)
                    .HasColumnName("DM_2");

                entity.Property(e => e.Dm3)
                    .HasMaxLength(5)
                    .HasColumnName("DM_3");

                entity.Property(e => e.Dm4)
                    .HasMaxLength(5)
                    .HasColumnName("DM_4");

                entity.Property(e => e.Dm5)
                    .HasMaxLength(5)
                    .HasColumnName("DM_5");

                entity.Property(e => e.Efg)
                    .HasMaxLength(3)
                    .HasColumnName("EFG");

                entity.Property(e => e.Ftd)
                    .HasMaxLength(4)
                    .HasColumnName("FTD");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.Se1)
                    .HasMaxLength(15)
                    .HasColumnName("SE_1");

                entity.Property(e => e.Se2)
                    .HasMaxLength(15)
                    .HasColumnName("SE_2");

                entity.Property(e => e.Se3)
                    .HasMaxLength(15)
                    .HasColumnName("SE_3");

                entity.Property(e => e.Se4)
                    .HasMaxLength(15)
                    .HasColumnName("SE_4");

                entity.Property(e => e.Se5)
                    .HasMaxLength(15)
                    .HasColumnName("SE_5");

                entity.Property(e => e.Se6)
                    .HasMaxLength(15)
                    .HasColumnName("SE_6");

                entity.Property(e => e.Siz)
                    .HasMaxLength(2)
                    .HasColumnName("SIZ");

                entity.Property(e => e.Typ)
                    .HasMaxLength(2)
                    .HasColumnName("TYP");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.Van)
                    .HasMaxLength(3)
                    .HasColumnName("VAN");

                entity.Property(e => e.Bkn)
                    .HasMaxLength(35)
                    .HasColumnName("BKN");

                entity.Property(e => e.Blk)
                   .HasMaxLength(1)
                   .HasColumnName("BLK");

                entity.Property(e => e.Nol)
                   .HasMaxLength(1)
                   .HasColumnName("NOL");

                entity.Property(e => e.Jpn)
                   .HasMaxLength(1)
                   .HasColumnName("JPN");

                entity.Property(e => e.Cmd)
                   .HasMaxLength(17)
                   .HasColumnName("CMD");
            });

            modelBuilder.Entity<MstNaccsCya>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_CYA");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.Bns)
                    .HasMaxLength(1)
                    .HasColumnName("BNS");

                entity.Property(e => e.Bok)
                    .HasMaxLength(16)
                    .HasColumnName("BOK");

                entity.Property(e => e.Ckd)
                    .HasMaxLength(3)
                    .HasColumnName("CKD");

                entity.Property(e => e.Cno)
                    .HasMaxLength(12)
                    .HasColumnName("CNO");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.Dch)
                    .HasMaxLength(2)
                    .HasColumnName("DCH");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Dm1)
                    .HasMaxLength(1)
                    .HasColumnName("DM_1");

                entity.Property(e => e.Dm2)
                    .HasMaxLength(1)
                    .HasColumnName("DM_2");

                entity.Property(e => e.Dm3)
                    .HasMaxLength(1)
                    .HasColumnName("DM_3");

                entity.Property(e => e.Dm4)
                    .HasMaxLength(1)
                    .HasColumnName("DM_4");

                entity.Property(e => e.Dm5)
                    .HasMaxLength(1)
                    .HasColumnName("DM_5");

                entity.Property(e => e.Dpr)
                    .HasMaxLength(5)
                    .HasColumnName("DPR");

                entity.Property(e => e.Dtm)
                    .HasMaxLength(8)
                    .HasColumnName("DTM");

                entity.Property(e => e.Efg)
                    .HasMaxLength(3)
                    .HasColumnName("EFG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Lpr)
                    .HasMaxLength(5)
                    .HasColumnName("LPR");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.Rcp)
                    .HasMaxLength(5)
                    .HasColumnName("RCP");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Sca)
                    .HasMaxLength(4)
                    .HasColumnName("SCA");

                entity.Property(e => e.Sen)
                    .HasMaxLength(9)
                    .HasColumnName("SEN");

                entity.Property(e => e.Siz)
                    .HasMaxLength(3)
                    .HasColumnName("SIZ");

                entity.Property(e => e.Tim)
                    .HasMaxLength(4)
                    .HasColumnName("TIM");

                entity.Property(e => e.Typ)
                    .HasMaxLength(2)
                    .HasColumnName("TYP");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.Voy)
                    .HasMaxLength(10)
                    .HasColumnName("VOY");
            });

            modelBuilder.Entity<MstNaccsCyb>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_CYB");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.Aps)
                    .HasMaxLength(8)
                    .HasColumnName("APS");

                entity.Property(e => e.Bln)
                    .HasMaxLength(35)
                    .HasColumnName("BLN");

                entity.Property(e => e.Cmd)
                    .HasMaxLength(70)
                    .HasColumnName("CMD");

                entity.Property(e => e.Cn1)
                    .HasMaxLength(70)
                    .HasColumnName("CN1");

                entity.Property(e => e.Cn2)
                    .HasMaxLength(35)
                    .HasColumnName("CN2");

                entity.Property(e => e.Cn3)
                    .HasMaxLength(35)
                    .HasColumnName("CN3");

                entity.Property(e => e.Cn4)
                    .HasMaxLength(35)
                    .HasColumnName("CN4");

                entity.Property(e => e.Cna)
                    .HasMaxLength(105)
                    .HasColumnName("CNA");

                entity.Property(e => e.Cnc)
                    .HasMaxLength(2)
                    .HasColumnName("CNC");

                entity.Property(e => e.Cnn)
                    .HasMaxLength(175)
                    .HasColumnName("CNN");

                entity.Property(e => e.Cno)
                    .HasMaxLength(12)
                    .HasColumnName("CNO");

                entity.Property(e => e.Cnp)
                    .HasMaxLength(9)
                    .HasColumnName("CNP");

                entity.Property(e => e.Cns)
                    .HasMaxLength(17)
                    .HasColumnName("CNS");

                entity.Property(e => e.Cow)
                    .HasMaxLength(3)
                    .HasColumnName("COW");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.Ctl)
                    .HasMaxLength(14)
                    .HasColumnName("CTL");

                entity.Property(e => e.Ctr)
                    .HasMaxLength(1)
                    .HasColumnName("CTR");

                entity.Property(e => e.Dch)
                    .HasMaxLength(1)
                    .HasColumnName("DCH");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Dlv)
                    .HasMaxLength(2)
                    .HasColumnName("DLV");

                entity.Property(e => e.Dm1)
                    .HasMaxLength(5)
                    .HasColumnName("DM_1");

                entity.Property(e => e.Dm2)
                    .HasMaxLength(5)
                    .HasColumnName("DM_2");

                entity.Property(e => e.Dm3)
                    .HasMaxLength(5)
                    .HasColumnName("DM_3");

                entity.Property(e => e.Dm4)
                    .HasMaxLength(5)
                    .HasColumnName("DM_4");

                entity.Property(e => e.Dm5)
                    .HasMaxLength(5)
                    .HasColumnName("DM_5");

                entity.Property(e => e.Dpr)
                    .HasMaxLength(5)
                    .HasColumnName("DPR");

                entity.Property(e => e.Dtm)
                    .HasMaxLength(8)
                    .HasColumnName("DTM");

                entity.Property(e => e.Gwt)
                    .HasMaxLength(10)
                    .HasColumnName("GWT");

                entity.Property(e => e.Hsn)
                    .HasMaxLength(4)
                    .HasColumnName("HSN");

                entity.Property(e => e.Idt)
                    .HasMaxLength(8)
                    .HasColumnName("IDT");

                entity.Property(e => e.Krr)
                    .HasMaxLength(3)
                    .HasColumnName("KRR");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Lpr)
                    .HasMaxLength(5)
                    .HasColumnName("LPR");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.Mrk)
                    .HasMaxLength(140)
                    .HasColumnName("MRK");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.Olt)
                    .HasMaxLength(11)
                    .HasColumnName("OLT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.Org)
                    .HasMaxLength(2)
                    .HasColumnName("ORG");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.Put)
                    .HasMaxLength(3)
                    .HasColumnName("PUT");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Sen)
                    .HasMaxLength(9)
                    .HasColumnName("SEN");

                entity.Property(e => e.Siz)
                    .HasMaxLength(2)
                    .HasColumnName("SIZ");

                entity.Property(e => e.Sl1)
                    .HasMaxLength(15)
                    .HasColumnName("SL_1");

                entity.Property(e => e.Sl2)
                    .HasMaxLength(15)
                    .HasColumnName("SL_2");

                entity.Property(e => e.Sl3)
                    .HasMaxLength(15)
                    .HasColumnName("SL_3");

                entity.Property(e => e.Sl4)
                    .HasMaxLength(15)
                    .HasColumnName("SL_4");

                entity.Property(e => e.Sl5)
                    .HasMaxLength(15)
                    .HasColumnName("SL_5");

                entity.Property(e => e.Sl6)
                    .HasMaxLength(15)
                    .HasColumnName("SL_6");

                entity.Property(e => e.Snm)
                    .HasMaxLength(35)
                    .HasColumnName("SNM");

                entity.Property(e => e.Spc)
                    .HasMaxLength(3)
                    .HasColumnName("SPC");

                entity.Property(e => e.Tim)
                    .HasMaxLength(4)
                    .HasColumnName("TIM");

                entity.Property(e => e.Typ)
                    .HasMaxLength(2)
                    .HasColumnName("TYP");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.Van)
                    .HasMaxLength(3)
                    .HasColumnName("VAN");

                entity.Property(e => e.Vol)
                    .HasMaxLength(10)
                    .HasColumnName("VOL");

                entity.Property(e => e.Vut)
                    .HasMaxLength(3)
                    .HasColumnName("VUT");

                entity.Property(e => e.Wut)
                    .HasMaxLength(3)
                    .HasColumnName("WUT");

                entity.Property(e => e.BlCount)
                    .HasColumnName("BL_COUNT");
            });

            modelBuilder.Entity<MstNaccsCyc>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_CYC");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.CnrCount).HasColumnName("CNR_COUNT");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Knd)
                    .HasMaxLength(1)
                    .HasColumnName("KND");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Man)
                    .HasMaxLength(1)
                    .HasColumnName("MAN");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Sen)
                    .HasMaxLength(9)
                    .HasColumnName("SEN");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.Voy)
                    .HasMaxLength(10)
                    .HasColumnName("VOY");
            });

            modelBuilder.Entity<MstNaccsCyd>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_CYD");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.Aps)
                    .HasMaxLength(8)
                    .HasColumnName("APS");

                entity.Property(e => e.Bln)
                    .HasMaxLength(35)
                    .HasColumnName("BLN");

                entity.Property(e => e.Cmd)
                    .HasMaxLength(70)
                    .HasColumnName("CMD");

                entity.Property(e => e.Cn1)
                    .HasMaxLength(70)
                    .HasColumnName("CN1");

                entity.Property(e => e.Cn2)
                    .HasMaxLength(35)
                    .HasColumnName("CN2");

                entity.Property(e => e.Cn3)
                    .HasMaxLength(35)
                    .HasColumnName("CN3");

                entity.Property(e => e.Cn4)
                    .HasMaxLength(35)
                    .HasColumnName("CN4");

                entity.Property(e => e.Cna)
                    .HasMaxLength(105)
                    .HasColumnName("CNA");

                entity.Property(e => e.Cnc)
                    .HasMaxLength(2)
                    .HasColumnName("CNC");

                entity.Property(e => e.Cnn)
                    .HasMaxLength(175)
                    .HasColumnName("CNN");

                entity.Property(e => e.Cnp)
                    .HasMaxLength(9)
                    .HasColumnName("CNP");

                entity.Property(e => e.CnrCount).HasColumnName("CNR_COUNT");

                entity.Property(e => e.Cns)
                    .HasMaxLength(17)
                    .HasColumnName("CNS");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.Ctl)
                    .HasMaxLength(14)
                    .HasColumnName("CTL");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Dpr)
                    .HasMaxLength(5)
                    .HasColumnName("DPR");

                entity.Property(e => e.Dtm)
                    .HasMaxLength(8)
                    .HasColumnName("DTM");

                entity.Property(e => e.Gwt)
                    .HasMaxLength(10)
                    .HasColumnName("GWT");

                entity.Property(e => e.Hsn)
                    .HasMaxLength(4)
                    .HasColumnName("HSN");

                entity.Property(e => e.Idt)
                    .HasMaxLength(8)
                    .HasColumnName("IDT");

                entity.Property(e => e.Krr)
                    .HasMaxLength(3)
                    .HasColumnName("KRR");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Lpr)
                    .HasMaxLength(5)
                    .HasColumnName("LPR");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.Mrk)
                    .HasMaxLength(140)
                    .HasColumnName("MRK");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.Olt)
                    .HasMaxLength(11)
                    .HasColumnName("OLT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.Org)
                    .HasMaxLength(2)
                    .HasColumnName("ORG");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.Put)
                    .HasMaxLength(3)
                    .HasColumnName("PUT");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Sen)
                    .HasMaxLength(9)
                    .HasColumnName("SEN");

                entity.Property(e => e.Snm)
                    .HasMaxLength(35)
                    .HasColumnName("SNM");

                entity.Property(e => e.Spc)
                    .HasMaxLength(3)
                    .HasColumnName("SPC");

                entity.Property(e => e.Tim)
                    .HasMaxLength(4)
                    .HasColumnName("TIM");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.Vol)
                    .HasMaxLength(10)
                    .HasColumnName("VOL");

                entity.Property(e => e.Vut)
                    .HasMaxLength(3)
                    .HasColumnName("VUT");

                entity.Property(e => e.Wut)
                    .HasMaxLength(3)
                    .HasColumnName("WUT");
            });

            modelBuilder.Entity<MstNaccsCyo>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_CYO");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.Arr)
                    .HasMaxLength(5)
                    .HasColumnName("ARR");

                entity.Property(e => e.Cno)
                    .HasMaxLength(12)
                    .HasColumnName("CNO");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Dtm)
                    .HasMaxLength(8)
                    .HasColumnName("DTM");

                entity.Property(e => e.Knd)
                    .HasMaxLength(1)
                    .HasColumnName("KND");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.Okd)
                    .HasMaxLength(1)
                    .HasColumnName("OKD");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Tim)
                    .HasMaxLength(4)
                    .HasColumnName("TIM");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstNaccsDca>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_DCA");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.Acc1)
                    .HasMaxLength(2)
                    .HasColumnName("ACC1");

                entity.Property(e => e.Acc2)
                    .HasMaxLength(2)
                    .HasColumnName("ACC2");

                entity.Property(e => e.Acc3)
                    .HasMaxLength(2)
                    .HasColumnName("ACC3");

                entity.Property(e => e.Acc4)
                    .HasMaxLength(2)
                    .HasColumnName("ACC4");

                entity.Property(e => e.Acc5)
                    .HasMaxLength(2)
                    .HasColumnName("ACC5");

                entity.Property(e => e.Ard1)
                    .HasMaxLength(8)
                    .HasColumnName("ARD1");

                entity.Property(e => e.Ard2)
                    .HasMaxLength(8)
                    .HasColumnName("ARD2");

                entity.Property(e => e.Ard3)
                    .HasMaxLength(8)
                    .HasColumnName("ARD3");

                entity.Property(e => e.Ard4)
                    .HasMaxLength(8)
                    .HasColumnName("ARD4");

                entity.Property(e => e.Ard5)
                    .HasMaxLength(8)
                    .HasColumnName("ARD5");

                entity.Property(e => e.Arh1)
                    .HasMaxLength(5)
                    .HasColumnName("ARH1");

                entity.Property(e => e.Arh2)
                    .HasMaxLength(5)
                    .HasColumnName("ARH2");

                entity.Property(e => e.Arh3)
                    .HasMaxLength(5)
                    .HasColumnName("ARH3");

                entity.Property(e => e.Arh4)
                    .HasMaxLength(5)
                    .HasColumnName("ARH4");

                entity.Property(e => e.Arh5)
                    .HasMaxLength(5)
                    .HasColumnName("ARH5");

                entity.Property(e => e.Arw1)
                    .HasMaxLength(5)
                    .HasColumnName("ARW1");

                entity.Property(e => e.Arw2)
                    .HasMaxLength(5)
                    .HasColumnName("ARW2");

                entity.Property(e => e.Arw3)
                    .HasMaxLength(5)
                    .HasColumnName("ARW3");

                entity.Property(e => e.Arw4)
                    .HasMaxLength(5)
                    .HasColumnName("ARW4");

                entity.Property(e => e.Arw5)
                    .HasMaxLength(5)
                    .HasColumnName("ARW5");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Rno1)
                    .HasMaxLength(11)
                    .HasColumnName("RNO1");

                entity.Property(e => e.Rno2)
                    .HasMaxLength(11)
                    .HasColumnName("RNO2");

                entity.Property(e => e.Rno3)
                    .HasMaxLength(11)
                    .HasColumnName("RNO3");

                entity.Property(e => e.Rno4)
                    .HasMaxLength(11)
                    .HasColumnName("RNO4");

                entity.Property(e => e.Rno5)
                    .HasMaxLength(11)
                    .HasColumnName("RNO5");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstNaccsDcc>(entity =>
            {
                entity.HasKey(e => new { e.ReqId, e.ReqGroupId });

                entity.Property(e => e.ReqId).ValueGeneratedNever();

                entity.ToTable("MST_NACCS_DCC");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.Arh)
                    .HasMaxLength(5)
                    .HasColumnName("ARH");

                entity.Property(e => e.Arw)
                    .HasMaxLength(5)
                    .HasColumnName("ARW");

                entity.Property(e => e.CnrCount).HasColumnName("CNR_COUNT");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.Dbc)
                    .HasMaxLength(5)
                    .HasColumnName("DBC");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Dpc)
                    .HasMaxLength(5)
                    .HasColumnName("DPC");

                entity.Property(e => e.Drc)
                    .HasMaxLength(6)
                    .HasColumnName("DRC");

                entity.Property(e => e.Eyn)
                    .HasMaxLength(20)
                    .HasColumnName("EYN");

                entity.Property(e => e.Hin)
                    .HasMaxLength(70)
                    .HasColumnName("HIN");

                entity.Property(e => e.Ind)
                    .HasMaxLength(8)
                    .HasColumnName("IND");

                entity.Property(e => e.Jth)
                    .HasMaxLength(1)
                    .HasColumnName("JTH");

                entity.Property(e => e.Ksu)
                    .HasMaxLength(8)
                    .HasColumnName("KSU");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Lvc)
                    .HasMaxLength(9)
                    .HasColumnName("LVC");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.Ntc)
                    .HasMaxLength(3)
                    .HasColumnName("NTC");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.Qua)
                    .HasMaxLength(10)
                    .HasColumnName("QUA");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).ValueGeneratedNever().HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Sas)
                    .HasMaxLength(1)
                    .HasColumnName("SAS");

                entity.Property(e => e.Skc)
                    .HasMaxLength(2)
                    .HasColumnName("SKC");

                entity.Property(e => e.Spn)
                    .HasMaxLength(35)
                    .HasColumnName("SPN");

                entity.Property(e => e.Spr)
                    .HasMaxLength(18)
                    .HasColumnName("SPR");

                entity.Property(e => e.Stc)
                    .HasMaxLength(3)
                    .HasColumnName("STC");

                entity.Property(e => e.Tus)
                    .HasMaxLength(3)
                    .HasColumnName("TUS");

                entity.Property(e => e.Ukd)
                    .HasMaxLength(8)
                    .HasColumnName("UKD");

                entity.Property(e => e.Umc)
                    .HasMaxLength(3)
                    .HasColumnName("UMC");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.Usd)
                    .HasMaxLength(8)
                    .HasColumnName("USD");

                entity.Property(e => e.Ysn)
                    .HasMaxLength(10)
                    .HasColumnName("YSN");
            });

            modelBuilder.Entity<MstNaccsDcl01>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_DCL01");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.Brt)
                    .HasMaxLength(5)
                    .HasColumnName("BRT");

                entity.Property(e => e.Cma)
                    .HasMaxLength(105)
                    .HasColumnName("CMA");

                entity.Property(e => e.Cmc)
                    .HasMaxLength(17)
                    .HasColumnName("CMC");

                entity.Property(e => e.Cmn)
                    .HasMaxLength(70)
                    .HasColumnName("CMN");

                entity.Property(e => e.CnrCount).HasColumnName("CNR_COUNT");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.Cyc)
                    .HasMaxLength(5)
                    .HasColumnName("CYC");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Dpr)
                    .HasMaxLength(5)
                    .HasColumnName("DPR");

                entity.Property(e => e.Eda)
                    .HasMaxLength(1)
                    .HasColumnName("EDA");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.ListNo)
                    .HasMaxLength(3)
                    .HasColumnName("LIST_NO");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Sca)
                    .HasMaxLength(4)
                    .HasColumnName("SCA");

                entity.Property(e => e.Sen)
                    .HasMaxLength(9)
                    .HasColumnName("SEN");

                entity.Property(e => e.Tno)
                    .HasMaxLength(9)
                    .HasColumnName("TNO");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstNaccsDcl02>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_DCL02");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Knd)
                    .HasMaxLength(1)
                    .HasColumnName("KND");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.Ovr)
                    .HasMaxLength(1)
                    .HasColumnName("OVR");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Tno)
                    .HasMaxLength(9)
                    .HasColumnName("TNO");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstNaccsFtr>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_FTR");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.B1)
                    .HasMaxLength(60)
                    .HasColumnName("B_1");

                entity.Property(e => e.B10)
                    .HasMaxLength(60)
                    .HasColumnName("B_10");

                entity.Property(e => e.B11)
                    .HasMaxLength(60)
                    .HasColumnName("B_11");

                entity.Property(e => e.B12)
                    .HasMaxLength(60)
                    .HasColumnName("B_12");

                entity.Property(e => e.B13)
                    .HasMaxLength(60)
                    .HasColumnName("B_13");

                entity.Property(e => e.B14)
                    .HasMaxLength(60)
                    .HasColumnName("B_14");

                entity.Property(e => e.B15)
                    .HasMaxLength(60)
                    .HasColumnName("B_15");

                entity.Property(e => e.B16)
                    .HasMaxLength(60)
                    .HasColumnName("B_16");

                entity.Property(e => e.B17)
                    .HasMaxLength(60)
                    .HasColumnName("B_17");

                entity.Property(e => e.B18)
                    .HasMaxLength(60)
                    .HasColumnName("B_18");

                entity.Property(e => e.B19)
                    .HasMaxLength(60)
                    .HasColumnName("B_19");

                entity.Property(e => e.B2)
                    .HasMaxLength(60)
                    .HasColumnName("B_2");

                entity.Property(e => e.B20)
                    .HasMaxLength(60)
                    .HasColumnName("B_20");

                entity.Property(e => e.B3)
                    .HasMaxLength(60)
                    .HasColumnName("B_3");

                entity.Property(e => e.B4)
                    .HasMaxLength(60)
                    .HasColumnName("B_4");

                entity.Property(e => e.B5)
                    .HasMaxLength(60)
                    .HasColumnName("B_5");

                entity.Property(e => e.B6)
                    .HasMaxLength(60)
                    .HasColumnName("B_6");

                entity.Property(e => e.B7)
                    .HasMaxLength(60)
                    .HasColumnName("B_7");

                entity.Property(e => e.B8)
                    .HasMaxLength(60)
                    .HasColumnName("B_8");

                entity.Property(e => e.B9)
                    .HasMaxLength(60)
                    .HasColumnName("B_9");

                entity.Property(e => e.BlCount).HasColumnName("BL_COUNT");

                entity.Property(e => e.CnrCount).HasColumnName("CNR_COUNT");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Hzt)
                    .HasMaxLength(5)
                    .HasColumnName("HZT");

                entity.Property(e => e.I1)
                    .HasMaxLength(60)
                    .HasColumnName("I_1");

                entity.Property(e => e.I10)
                    .HasMaxLength(60)
                    .HasColumnName("I_10");

                entity.Property(e => e.I11)
                    .HasMaxLength(60)
                    .HasColumnName("I_11");

                entity.Property(e => e.I12)
                    .HasMaxLength(60)
                    .HasColumnName("I_12");

                entity.Property(e => e.I13)
                    .HasMaxLength(60)
                    .HasColumnName("I_13");

                entity.Property(e => e.I14)
                    .HasMaxLength(60)
                    .HasColumnName("I_14");

                entity.Property(e => e.I15)
                    .HasMaxLength(60)
                    .HasColumnName("I_15");

                entity.Property(e => e.I16)
                    .HasMaxLength(60)
                    .HasColumnName("I_16");

                entity.Property(e => e.I17)
                    .HasMaxLength(60)
                    .HasColumnName("I_17");

                entity.Property(e => e.I18)
                    .HasMaxLength(60)
                    .HasColumnName("I_18");

                entity.Property(e => e.I19)
                    .HasMaxLength(60)
                    .HasColumnName("I_19");

                entity.Property(e => e.I2)
                    .HasMaxLength(60)
                    .HasColumnName("I_2");

                entity.Property(e => e.I20)
                    .HasMaxLength(60)
                    .HasColumnName("I_20");

                entity.Property(e => e.I3)
                    .HasMaxLength(60)
                    .HasColumnName("I_3");

                entity.Property(e => e.I4)
                    .HasMaxLength(60)
                    .HasColumnName("I_4");

                entity.Property(e => e.I5)
                    .HasMaxLength(60)
                    .HasColumnName("I_5");

                entity.Property(e => e.I6)
                    .HasMaxLength(60)
                    .HasColumnName("I_6");

                entity.Property(e => e.I7)
                    .HasMaxLength(60)
                    .HasColumnName("I_7");

                entity.Property(e => e.I8)
                    .HasMaxLength(60)
                    .HasColumnName("I_8");

                entity.Property(e => e.I9)
                    .HasMaxLength(60)
                    .HasColumnName("I_9");

                entity.Property(e => e.Ind)
                    .HasMaxLength(8)
                    .HasColumnName("IND");

                entity.Property(e => e.Kon)
                    .HasMaxLength(10)
                    .HasColumnName("KON");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Lcd)
                    .HasMaxLength(8)
                    .HasColumnName("LCD");

                entity.Property(e => e.Mdc)
                    .HasMaxLength(1)
                    .HasColumnName("MDC");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Scc)
                    .HasMaxLength(4)
                    .HasColumnName("SCC");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.Vec)
                    .HasMaxLength(9)
                    .HasColumnName("VEC");
            });

            modelBuilder.Entity<MstNaccsMho>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_MHO");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Dtm)
                    .HasMaxLength(8)
                    .HasColumnName("DTM");

                entity.Property(e => e.Knd)
                    .HasMaxLength(1)
                    .HasColumnName("KND");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.Pno)
                    .HasMaxLength(11)
                    .HasColumnName("PNO");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Tim)
                    .HasMaxLength(4)
                    .HasColumnName("TIM");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstNaccsOv>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_OVS");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.Apz)
                    .HasMaxLength(2)
                    .HasColumnName("APZ");

                entity.Property(e => e.Bec)
                    .HasMaxLength(5)
                    .HasColumnName("BEC");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Hin)
                    .HasMaxLength(70)
                    .HasColumnName("HIN");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Lsc)
                    .HasMaxLength(2)
                    .HasColumnName("LSC");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.Pac)
                    .HasMaxLength(5)
                    .HasColumnName("PAC");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.Qua)
                    .HasMaxLength(10)
                    .HasColumnName("QUA");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Stc)
                    .HasMaxLength(3)
                    .HasColumnName("STC");

                entity.Property(e => e.Tkd)
                    .HasMaxLength(8)
                    .HasColumnName("TKD");

                entity.Property(e => e.Tkt)
                    .HasMaxLength(4)
                    .HasColumnName("TKT");

                entity.Property(e => e.Tsd)
                    .HasMaxLength(8)
                    .HasColumnName("TSD");

                entity.Property(e => e.Tst)
                    .HasMaxLength(4)
                    .HasColumnName("TST");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.Vec)
                    .HasMaxLength(9)
                    .HasColumnName("VEC");

                entity.Property(e => e.Vna)
                    .HasMaxLength(35)
                    .HasColumnName("VNA");
            });

            modelBuilder.Entity<MstNaccsPid>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_PID");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Dpe)
                    .HasMaxLength(1)
                    .HasColumnName("DPE");

                entity.Property(e => e.Dpr)
                    .HasMaxLength(5)
                    .HasColumnName("DPR");

                entity.Property(e => e.Idt)
                    .HasMaxLength(8)
                    .HasColumnName("IDT");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Sen)
                    .HasMaxLength(9)
                    .HasColumnName("SEN");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstNaccsPki>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_PKI");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.Brt)
                    .HasMaxLength(5)
                    .HasColumnName("BRT");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.Dcn)
                    .HasMaxLength(1)
                    .HasColumnName("DCN");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Dpr)
                    .HasMaxLength(5)
                    .HasColumnName("DPR");

                entity.Property(e => e.Eda)
                    .HasMaxLength(1)
                    .HasColumnName("EDA");

                entity.Property(e => e.Edt)
                    .HasMaxLength(8)
                    .HasColumnName("EDT");

                entity.Property(e => e.Etm)
                    .HasMaxLength(4)
                    .HasColumnName("ETM");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.ListNo)
                    .HasMaxLength(3)
                    .HasColumnName("LIST_NO");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.Ovr)
                    .HasMaxLength(1)
                    .HasColumnName("OVR");

                entity.Property(e => e.Plc)
                    .HasMaxLength(5)
                    .HasColumnName("PLC");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Sca1)
                    .HasMaxLength(4)
                    .HasColumnName("SCA1");

                entity.Property(e => e.Sca10)
                    .HasMaxLength(4)
                    .HasColumnName("SCA10");

                entity.Property(e => e.Sca11)
                    .HasMaxLength(4)
                    .HasColumnName("SCA11");

                entity.Property(e => e.Sca12)
                    .HasMaxLength(4)
                    .HasColumnName("SCA12");

                entity.Property(e => e.Sca13)
                    .HasMaxLength(4)
                    .HasColumnName("SCA13");

                entity.Property(e => e.Sca14)
                    .HasMaxLength(4)
                    .HasColumnName("SCA14");

                entity.Property(e => e.Sca15)
                    .HasMaxLength(4)
                    .HasColumnName("SCA15");

                entity.Property(e => e.Sca16)
                    .HasMaxLength(4)
                    .HasColumnName("SCA16");

                entity.Property(e => e.Sca17)
                    .HasMaxLength(4)
                    .HasColumnName("SCA17");

                entity.Property(e => e.Sca18)
                    .HasMaxLength(4)
                    .HasColumnName("SCA18");

                entity.Property(e => e.Sca19)
                    .HasMaxLength(4)
                    .HasColumnName("SCA19");

                entity.Property(e => e.Sca2)
                    .HasMaxLength(4)
                    .HasColumnName("SCA2");

                entity.Property(e => e.Sca20)
                    .HasMaxLength(4)
                    .HasColumnName("SCA20");

                entity.Property(e => e.Sca3)
                    .HasMaxLength(4)
                    .HasColumnName("SCA3");

                entity.Property(e => e.Sca4)
                    .HasMaxLength(4)
                    .HasColumnName("SCA4");

                entity.Property(e => e.Sca5)
                    .HasMaxLength(4)
                    .HasColumnName("SCA5");

                entity.Property(e => e.Sca6)
                    .HasMaxLength(4)
                    .HasColumnName("SCA6");

                entity.Property(e => e.Sca7)
                    .HasMaxLength(4)
                    .HasColumnName("SCA7");

                entity.Property(e => e.Sca8)
                    .HasMaxLength(4)
                    .HasColumnName("SCA8");

                entity.Property(e => e.Sca9)
                    .HasMaxLength(4)
                    .HasColumnName("SCA9");

                entity.Property(e => e.Sdt)
                    .HasMaxLength(8)
                    .HasColumnName("SDT");

                entity.Property(e => e.Sen)
                    .HasMaxLength(9)
                    .HasColumnName("SEN");

                entity.Property(e => e.Stm)
                    .HasMaxLength(4)
                    .HasColumnName("STM");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstNaccsPkk>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_PKK");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.Brt)
                    .HasMaxLength(5)
                    .HasColumnName("BRT");

                entity.Property(e => e.CnrCount).HasColumnName("CNR_COUNT");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.Dcn)
                    .HasMaxLength(1)
                    .HasColumnName("DCN");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Dpr)
                    .HasMaxLength(5)
                    .HasColumnName("DPR");

                entity.Property(e => e.Eda)
                    .HasMaxLength(1)
                    .HasColumnName("EDA");

                entity.Property(e => e.Edt)
                    .HasMaxLength(8)
                    .HasColumnName("EDT");

                entity.Property(e => e.Etm)
                    .HasMaxLength(4)
                    .HasColumnName("ETM");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.ListNo)
                    .HasMaxLength(3)
                    .HasColumnName("LIST_NO");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.Ovr)
                    .HasMaxLength(1)
                    .HasColumnName("OVR");

                entity.Property(e => e.Plc)
                    .HasMaxLength(5)
                    .HasColumnName("PLC");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Sdt)
                    .HasMaxLength(8)
                    .HasColumnName("SDT");

                entity.Property(e => e.Sen)
                    .HasMaxLength(9)
                    .HasColumnName("SEN");

                entity.Property(e => e.Stm)
                    .HasMaxLength(4)
                    .HasColumnName("STM");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstNaccsSai>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_SAI");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.Aps)
                    .HasMaxLength(8)
                    .HasColumnName("APS");

                entity.Property(e => e.Bln)
                    .HasMaxLength(35)
                    .HasColumnName("BLN");

                entity.Property(e => e.Cmd)
                    .HasMaxLength(70)
                    .HasColumnName("CMD");

                entity.Property(e => e.Cn1)
                    .HasMaxLength(70)
                    .HasColumnName("CN1");

                entity.Property(e => e.Cn2)
                    .HasMaxLength(35)
                    .HasColumnName("CN2");

                entity.Property(e => e.Cn3)
                    .HasMaxLength(35)
                    .HasColumnName("CN3");

                entity.Property(e => e.Cn4)
                    .HasMaxLength(35)
                    .HasColumnName("CN4");

                entity.Property(e => e.Cna)
                    .HasMaxLength(175)
                    .HasColumnName("CNA");

                entity.Property(e => e.Cnc)
                    .HasMaxLength(2)
                    .HasColumnName("CNC");

                entity.Property(e => e.Cnn)
                    .HasMaxLength(175)
                    .HasColumnName("CNN");

                entity.Property(e => e.Cnp)
                    .HasMaxLength(9)
                    .HasColumnName("CNP");

                entity.Property(e => e.CnrCount).HasColumnName("CNR_COUNT");

                entity.Property(e => e.Cns)
                    .HasMaxLength(17)
                    .HasColumnName("CNS");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.Ctl)
                    .HasMaxLength(14)
                    .HasColumnName("CTL");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.Dpr)
                    .HasMaxLength(5)
                    .HasColumnName("DPR");

                entity.Property(e => e.Dsn)
                    .HasMaxLength(20)
                    .HasColumnName("DSN");

                entity.Property(e => e.Dst)
                    .HasMaxLength(5)
                    .HasColumnName("DST");

                entity.Property(e => e.Dtm)
                    .HasMaxLength(8)
                    .HasColumnName("DTM");

                entity.Property(e => e.Gwt)
                    .HasMaxLength(10)
                    .HasColumnName("GWT");

                entity.Property(e => e.Hsn)
                    .HasMaxLength(4)
                    .HasColumnName("HSN");

                entity.Property(e => e.Idt)
                    .HasMaxLength(8)
                    .HasColumnName("IDT");

                entity.Property(e => e.Krd)
                    .HasMaxLength(2)
                    .HasColumnName("KRD");

                entity.Property(e => e.Krr)
                    .HasMaxLength(3)
                    .HasColumnName("KRR");

                entity.Property(e => e.Krs)
                    .HasMaxLength(3)
                    .HasColumnName("KRS");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.Lpr)
                    .HasMaxLength(5)
                    .HasColumnName("LPR");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.Mrk)
                    .HasMaxLength(140)
                    .HasColumnName("MRK");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.NaccsIolinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.Nte)
                    .HasMaxLength(140)
                    .HasColumnName("NTE");

                entity.Property(e => e.Nwt)
                    .HasMaxLength(10)
                    .HasColumnName("NWT");

                entity.Property(e => e.Nwu)
                    .HasMaxLength(3)
                    .HasColumnName("NWU");

                entity.Property(e => e.Olt)
                    .HasMaxLength(30)
                    .HasColumnName("OLT");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.Org)
                    .HasMaxLength(2)
                    .HasColumnName("ORG");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.Put)
                    .HasMaxLength(3)
                    .HasColumnName("PUT");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ReqGroupId).HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.Rsn)
                    .HasMaxLength(3)
                    .HasColumnName("RSN");

                entity.Property(e => e.Sen)
                    .HasMaxLength(9)
                    .HasColumnName("SEN");

                entity.Property(e => e.Sh1)
                    .HasMaxLength(70)
                    .HasColumnName("SH1");

                entity.Property(e => e.Sh2)
                    .HasMaxLength(35)
                    .HasColumnName("SH2");

                entity.Property(e => e.Sh3)
                    .HasMaxLength(35)
                    .HasColumnName("SH3");

                entity.Property(e => e.Sh4)
                    .HasMaxLength(35)
                    .HasColumnName("SH4");

                entity.Property(e => e.Sha)
                    .HasMaxLength(175)
                    .HasColumnName("SHA");

                entity.Property(e => e.Shc)
                    .HasMaxLength(2)
                    .HasColumnName("SHC");

                entity.Property(e => e.Shn)
                    .HasMaxLength(175)
                    .HasColumnName("SHN");

                entity.Property(e => e.Shp)
                    .HasMaxLength(9)
                    .HasColumnName("SHP");

                entity.Property(e => e.Shs)
                    .HasMaxLength(17)
                    .HasColumnName("SHS");

                entity.Property(e => e.Sht)
                    .HasMaxLength(2)
                    .HasColumnName("SHT");

                entity.Property(e => e.Snm)
                    .HasMaxLength(35)
                    .HasColumnName("SNM");

                entity.Property(e => e.Tim)
                    .HasMaxLength(4)
                    .HasColumnName("TIM");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.Vol)
                    .HasMaxLength(10)
                    .HasColumnName("VOL");

                entity.Property(e => e.Vut)
                    .HasMaxLength(3)
                    .HasColumnName("VUT");

                entity.Property(e => e.Wut)
                    .HasMaxLength(3)
                    .HasColumnName("WUT");
            });

            modelBuilder.Entity<MstNaccsImi>(entity =>
            {
                entity.HasKey(e => e.ReqId);

                entity.ToTable("MST_NACCS_IMI");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.ReqGroupId)
                    .HasColumnName("REQ_GROUP_ID");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.Kbn)
                    .HasMaxLength(1)
                    .HasColumnName("KBN");

                entity.Property(e => e.Sen)
                    .HasMaxLength(9)
                    .HasColumnName("SEN");

                entity.Property(e => e.Dpr)
                    .HasMaxLength(5)
                    .HasColumnName("DPR");

                entity.Property(e => e.Eda)
                    .HasMaxLength(1)
                    .HasColumnName("EDA");

                entity.Property(e => e.Sca)
                    .HasMaxLength(4)
                    .HasColumnName("SCA");

                entity.Property(e => e.Cyc)
                    .HasMaxLength(5)
                    .HasColumnName("CYC");

                entity.Property(e => e.Bln)
                    .HasMaxLength(35)
                    .HasColumnName("BLN");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.ProcResDt)
                    .HasPrecision(3)
                    .HasColumnName("PROC_RES_DT");

                entity.Property(e => e.NaccsErrorCd)
                    .HasMaxLength(75)
                    .HasColumnName("NACCS_ERROR_CD");

                entity.Property(e => e.Message)
                    .HasMaxLength(256)
                    .HasColumnName("MESSAGE");

                entity.Property(e => e.ReSendCmpFlg).HasColumnName("RE_SEND_CMP_FLG");

                entity.Property(e => e.ProcContInfo)
                    .HasMaxLength(26)
                    .HasColumnName("PROC_CONT_INFO");

                entity.Property(e => e.NaccsIoLinkId)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_IOLINK_ID");

                entity.Property(e => e.ProcTkovInfo)
                    .HasMaxLength(100)
                    .HasColumnName("PROC_TKOV_INFO");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                   .HasMaxLength(256)
                   .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstNaccsSendReq>(entity =>
            {
                entity.HasKey(e => new { e.ReqId, e.NaccsCd });

                entity.ToTable("MST_NACCS_SEND_REQ");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD")
                    .HasDefaultValueSql("(N'')");

                entity.Property(e => e.CreateDt).HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.StatFlg).HasColumnName("STAT_FLG");

                entity.Property(e => e.UpdateDt).HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstPermission>(entity =>
            {
                entity.HasKey(e => e.PermitId);

                entity.ToTable("MST_PERMISSION");

                entity.HasIndex(e => e.ContainerInfoId, "IDX_MST_PERMISSION_CONTAINER");

                entity.HasIndex(e => new { e.ContainerNo, e.BlNo }, "IDX_MST_PERMISSION_CONTAINER_BL");

                entity.Property(e => e.PermitId).HasColumnName("PERMIT_ID");

                entity.Property(e => e.AclCapacity)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("ACL_CAPACITY");

                entity.Property(e => e.AclCount).HasColumnName("ACL_COUNT");

                entity.Property(e => e.AclWeight)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("ACL_WEIGHT");

                entity.Property(e => e.ApplicationDate)
                    .HasPrecision(3)
                    .HasColumnName("APPLICATION_DATE");

                entity.Property(e => e.BlId).HasColumnName("BL_ID");

                entity.Property(e => e.BlNo)
                    .HasMaxLength(35)
                    .HasColumnName("BL_NO");

                entity.Property(e => e.BookingId).HasColumnName("BOOKING_ID");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(35)
                    .HasColumnName("BOOKING_NO");

                entity.Property(e => e.ContainerInfoId).HasColumnName("CONTAINER_INFO_ID");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(14)
                    .HasColumnName("CONTAINER_NO");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.DeliveryDate)
                    .HasPrecision(3)
                    .HasColumnName("DELIVERY_DATE");

                entity.Property(e => e.DemurrageDt)
                    .HasPrecision(3)
                    .HasColumnName("DEMURRAGE_DT");

                entity.Property(e => e.DemurrageFrom)
                    .HasPrecision(3)
                    .HasColumnName("DEMURRAGE_FROM");

                entity.Property(e => e.DemurrageRecycleFlg).HasColumnName("DEMURRAGE_RECYCLE_FLG");

                entity.Property(e => e.DemurrageTo)
                    .HasPrecision(3)
                    .HasColumnName("DEMURRAGE_TO");

                entity.Property(e => e.DoDate)
                    .HasPrecision(3)
                    .HasColumnName("DO_DATE");

                entity.Property(e => e.DoId)
                    .HasMaxLength(10)
                    .HasColumnName("DO_ID");

                entity.Property(e => e.DoPermitFlg).HasColumnName("DO_PERMIT_FLG");

                entity.Property(e => e.DoSendTo)
                    .HasMaxLength(5)
                    .HasColumnName("DO_SEND_TO");

                entity.Property(e => e.DoStateFlg).HasColumnName("DO_STATE_FLG");

                entity.Property(e => e.DocVerificationFlg).HasColumnName("DOC_VERIFICATION_FLG");

                entity.Property(e => e.DorDate)
                    .HasPrecision(3)
                    .HasColumnName("DOR_DATE");

                entity.Property(e => e.DsListDate)
                    .HasPrecision(3)
                    .HasColumnName("DS_LIST_DATE");

                entity.Property(e => e.DsListNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_LIST_NO");

                entity.Property(e => e.EmplacementEntryDate)
                    .HasPrecision(3)
                    .HasColumnName("EMPLACEMENT_ENTRY_DATE");

                entity.Property(e => e.EmptyGateInFlg).HasColumnName("EMPTY_GATE_IN_FLG");

                entity.Property(e => e.EpPermitFlg).HasColumnName("EP_PERMIT_FLG");

                entity.Property(e => e.ExportDeclarationNumber)
                    .HasMaxLength(11)
                    .HasColumnName("EXPORT_DECLARATION_NUMBER");

                entity.Property(e => e.ForcedOutStateFlg).HasColumnName("FORCED_OUT_STATE_FLG");

                entity.Property(e => e.ForwardingId).HasColumnName("FORWARDING_ID");

                entity.Property(e => e.ForwardingNo)
                    .HasMaxLength(35)
                    .HasColumnName("FORWARDING_NO");

                entity.Property(e => e.FreetimeFrom)
                    .HasPrecision(3)
                    .HasColumnName("FREETIME_FROM");

                entity.Property(e => e.FreetimePeriod)
                    .HasMaxLength(8)
                    .HasColumnName("FREETIME_PERIOD");

                entity.Property(e => e.FreetimeStateFlg).HasColumnName("FREETIME_STATE_FLG");

                entity.Property(e => e.FreetimeTo)
                    .HasPrecision(3)
                    .HasColumnName("FREETIME_TO");

                entity.Property(e => e.GateInDate)
                    .HasPrecision(3)
                    .HasColumnName("GATE_IN_DATE");

                entity.Property(e => e.GateInPlanDate)
                    .HasPrecision(3)
                    .HasColumnName("GATE_IN_PLAN_DATE");

                entity.Property(e => e.GateInReceptDate)
                    .HasPrecision(3)
                    .HasColumnName("GATE_IN_RECEPT_DATE");

                entity.Property(e => e.GateOutDate)
                    .HasPrecision(3)
                    .HasColumnName("GATE_OUT_DATE");

                entity.Property(e => e.GateOutFeeStateFlg).HasColumnName("GATE_OUT_FEE_STATE_FLG");

                entity.Property(e => e.GateOutForbidFlg).HasColumnName("GATE_OUT_FORBID_FLG");

                entity.Property(e => e.GateOutPlanDate)
                    .HasPrecision(3)
                    .HasColumnName("GATE_OUT_PLAN_DATE");

                entity.Property(e => e.GateOutReceptDate)
                    .HasPrecision(3)
                    .HasColumnName("GATE_OUT_RECEPT_DATE");

                entity.Property(e => e.GateOutWhetherFlg).HasColumnName("GATE_OUT_WHETHER_FLG");

                entity.Property(e => e.IcoltDiv).HasColumnName("ICOLT_DIV");

                entity.Property(e => e.IcoltPeriodFrom)
                    .HasPrecision(3)
                    .HasColumnName("ICOLT_PERIOD_FROM");

                entity.Property(e => e.IcoltPeriodTo)
                    .HasPrecision(3)
                    .HasColumnName("ICOLT_PERIOD_TO");

                entity.Property(e => e.IcoltPermissionDate)
                    .HasPrecision(3)
                    .HasColumnName("ICOLT_PERMISSION_DATE");

                entity.Property(e => e.IcoltPermissionNo)
                    .HasMaxLength(11)
                    .HasColumnName("ICOLT_PERMISSION_NO");

                entity.Property(e => e.IcoltPermitFlg).HasColumnName("ICOLT_PERMIT_FLG");

                entity.Property(e => e.IcoltStateFlg).HasColumnName("ICOLT_STATE_FLG");

                entity.Property(e => e.ImpOrExp).HasColumnName("IMP_OR_EXP");

                entity.Property(e => e.InspectionFeeStateFlg).HasColumnName("INSPECTION_FEE_STATE_FLG");

                entity.Property(e => e.InspectionReturnStateFlg).HasColumnName("INSPECTION_RETURN_STATE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.LdListDate)
                    .HasPrecision(3)
                    .HasColumnName("LD_LIST_DATE");

                entity.Property(e => e.LdListNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_LIST_NO");

                entity.Property(e => e.ManagementFlg).HasColumnName("MANAGEMENT_FLG");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsProcessFlg).HasColumnName("NACCS_PROCESS_FLG");

                entity.Property(e => e.OltCombinedPermissionDate)
                    .HasPrecision(3)
                    .HasColumnName("OLT_COMBINED_PERMISSION_DATE");

                entity.Property(e => e.OltCombinedPermissionNo)
                    .HasMaxLength(11)
                    .HasColumnName("OLT_COMBINED_PERMISSION_NO");

                entity.Property(e => e.OltCombinedStateFlg).HasColumnName("OLT_COMBINED_STATE_FLG");

                entity.Property(e => e.OriginalOrderNo)
                    .HasMaxLength(20)
                    .HasColumnName("ORIGINAL_ORDER_NO");

                entity.Property(e => e.PermitDate)
                    .HasPrecision(3)
                    .HasColumnName("PERMIT_DATE");

                entity.Property(e => e.PermitNo)
                    .HasMaxLength(11)
                    .HasColumnName("PERMIT_NO");

                entity.Property(e => e.PermitTariffNm)
                    .HasMaxLength(30)
                    .HasColumnName("PERMIT_TARIFF_NM");

                entity.Property(e => e.PickDt)
                    .HasPrecision(3)
                    .HasColumnName("PICK_DT");

                entity.Property(e => e.PickupPlaceCd)
                    .HasMaxLength(5)
                    .HasColumnName("PICKUP_PLACE_CD");

                entity.Property(e => e.PortScheduleId).HasColumnName("PORT_SCHEDULE_ID");

                entity.Property(e => e.ReExportPeriodFrom)
                    .HasPrecision(3)
                    .HasColumnName("RE_EXPORT_PERIOD_FROM");

                entity.Property(e => e.ReExportPeriodTo)
                    .HasPrecision(3)
                    .HasColumnName("RE_EXPORT_PERIOD_TO");

                entity.Property(e => e.ReceptionDt)
                    .HasPrecision(3)
                    .HasColumnName("RECEPTION_DT");

                entity.Property(e => e.TakeoffacceptanceNo)
                    .HasMaxLength(8)
                    .HasColumnName("TAKEOFFACCEPTANCE_NO");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VanCapacity)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("VAN_CAPACITY");

                entity.Property(e => e.VanCount).HasColumnName("VAN_COUNT");

                entity.Property(e => e.VanWeight)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("VAN_WEIGHT");

                entity.Property(e => e.WorkDate)
                    .HasPrecision(3)
                    .HasColumnName("WORK_DATE");

                entity.Property(e => e.WorkFinishDate)
                    .HasPrecision(3)
                    .HasColumnName("WORK_FINISH_DATE");

                entity.Property(e => e.PlacardNo)
                    .HasPrecision(4)
                    .HasColumnName("PLACARD_NO");
            });

            modelBuilder.Entity<MstPortScheduleGantoryCrane>(entity =>
            {
                entity.HasKey(e => new { e.MsmGantryCraneId, e.MstPortscheduleId });

                entity.HasIndex(e => e.MstPortscheduleId, "IX_MstPortScheduleGantoryCranes_MstPortscheduleId");

                entity.HasOne(d => d.MsmGantryCrane)
                    .WithMany(p => p.MstPortScheduleGantoryCranes)
                    .HasForeignKey(d => d.MsmGantryCraneId);

                entity.HasOne(d => d.MstPortschedule)
                    .WithMany(p => p.MstPortScheduleGantoryCranes)
                    .HasForeignKey(d => d.MstPortscheduleId);
            });

            modelBuilder.Entity<MstPortschedule>(entity =>
            {
                entity.HasKey(e => e.PortScheduleId);

                entity.ToTable("MST_PORTSCHEDULE");

                entity.Property(e => e.PortScheduleId).HasColumnName("PORT_SCHEDULE_ID");

                entity.Property(e => e.ActualTimeOfClearance)
                    .HasPrecision(3)
                    .HasColumnName("ACTUAL_TIME_OF_CLEARANCE");

                entity.Property(e => e.ActualTimeOfUnberthing)
                    .HasPrecision(3)
                    .HasColumnName("ACTUAL_TIME_OF_UNBERTHING");

                entity.Property(e => e.Atb)
                    .HasPrecision(3)
                    .HasColumnName("ATB");

                entity.Property(e => e.BackColorExp)
                    .HasMaxLength(7)
                    .HasColumnName("BACK_COLOR_EXP");

                entity.Property(e => e.BackColorImp)
                    .HasMaxLength(7)
                    .HasColumnName("BACK_COLOR_IMP");

                entity.Property(e => e.BerthCd)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_CD");

                entity.Property(e => e.BerthingDirection).HasColumnName("BERTHING_DIRECTION");

                entity.Property(e => e.BitNo).HasColumnName("BIT_NO");

                entity.Property(e => e.BridgeBitMovingDirectionBit).HasColumnName("BRIDGE_BIT_MOVING_DIRECTION_BIT");

                entity.Property(e => e.BridgeBitMovingDistance).HasColumnName("BRIDGE_BIT_MOVING_DISTANCE");

                entity.Property(e => e.BridgeBitMovingDistanceUnit)
                    .HasMaxLength(1)
                    .HasColumnName("BRIDGE_BIT_MOVING_DISTANCE_UNIT");

                entity.Property(e => e.CallSign)
                    .HasMaxLength(9)
                    .HasColumnName("CALL_SIGN");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.CyCutDate)
                    .HasPrecision(3)
                    .HasColumnName("CY_CUT_DATE");

                entity.Property(e => e.CyOpenDate)
                    .HasPrecision(3)
                    .HasColumnName("CY_OPEN_DATE");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.EdiSendDt)
                    .HasPrecision(3)
                    .HasColumnName("EDI_SEND_DT");

                entity.Property(e => e.EndBit).HasColumnName("END_BIT");

                entity.Property(e => e.EstimatedTimeOfClearance)
                    .HasPrecision(3)
                    .HasColumnName("ESTIMATED_TIME_OF_CLEARANCE");

                entity.Property(e => e.EstimatedTimeOfUnberthing)
                    .HasPrecision(3)
                    .HasColumnName("ESTIMATED_TIME_OF_UNBERTHING");

                entity.Property(e => e.Eta)
                    .HasPrecision(3)
                    .HasColumnName("ETA");

                entity.Property(e => e.Etb)
                    .HasPrecision(3)
                    .HasColumnName("ETB");

                entity.Property(e => e.Etd)
                    .HasPrecision(3)
                    .HasColumnName("ETD");

                entity.Property(e => e.ExpVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("EXP_VOYAGE_NO");

                entity.Property(e => e.FinishedFlg).HasColumnName("FINISHED_FLG");

                entity.Property(e => e.FixedGateTime)
                    .HasPrecision(3)
                    .HasColumnName("FIXED_GATE_TIME");

                entity.Property(e => e.GateIsFixed).HasColumnName("GATE_IS_FIXED");

                entity.Property(e => e.Gc1)
                    .HasMaxLength(3)
                    .HasColumnName("GC1");

                entity.Property(e => e.Gc2)
                    .HasMaxLength(3)
                    .HasColumnName("GC2");

                entity.Property(e => e.Gc3)
                    .HasMaxLength(3)
                    .HasColumnName("GC3");

                entity.Property(e => e.HazardCyOpenDate)
                    .HasPrecision(3)
                    .HasColumnName("HAZARD_CY_OPEN_DATE");

                entity.Property(e => e.ImpVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("IMP_VOYAGE_NO");

                entity.Property(e => e.InnerFlg).HasColumnName("INNER_FLG");

                entity.Property(e => e.IsCanceled).HasColumnName("IS_CANCELED");

                entity.Property(e => e.IsFixed).HasColumnName("IS_FIXED");

                entity.Property(e => e.IsOffDock).HasColumnName("IS_OFF_DOCK");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.LocalExpVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LOCAL_EXP_VOYAGE_NO");

                entity.Property(e => e.LocalImpVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LOCAL_IMP_VOYAGE_NO");

                entity.Property(e => e.MasterCooperationPortScheduleId).HasColumnName("MASTER_COOPERATION_PORT_SCHEDULE_ID");

                entity.Property(e => e.NaccsCd)
                    .HasMaxLength(10)
                    .HasColumnName("NACCS_CD");

                entity.Property(e => e.NaccsProcessFlg).HasColumnName("NACCS_PROCESS_FLG");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");

                entity.Property(e => e.NextPortCd)
                    .HasMaxLength(5)
                    .HasColumnName("NEXT_PORT_CD");

                entity.Property(e => e.NormalGateId).HasColumnName("NORMAL_GATE_ID");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.OperatorExpVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("OPERATOR_EXP_VOYAGE_NO");

                entity.Property(e => e.OperatorImpVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("OPERATOR_IMP_VOYAGE_NO");

                entity.Property(e => e.OriginalVoyNo)
                    .HasMaxLength(11)
                    .HasColumnName("ORIGINAL_VOY_NO");

                entity.Property(e => e.PodBranchNm)
                    .HasMaxLength(30)
                    .HasColumnName("POD_BRANCH_NM");

                entity.Property(e => e.PodBranchNo)
                    .HasMaxLength(5)
                    .HasColumnName("POD_BRANCH_NO");

                entity.Property(e => e.PortOfCallCd)
                    .HasMaxLength(5)
                    .HasColumnName("PORT_OF_CALL_CD");

                entity.Property(e => e.PriorPortCd)
                    .HasMaxLength(5)
                    .HasColumnName("PRIOR_PORT_CD");

                entity.Property(e => e.ReeferCyOpenDate)
                    .HasPrecision(3)
                    .HasColumnName("REEFER_CY_OPEN_DATE");

                entity.Property(e => e.ReeferGateId).HasColumnName("REEFER_GATE_ID");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(100)
                    .HasColumnName("REMARKS");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.RoutesCd)
                    .HasMaxLength(10)
                    .HasColumnName("ROUTES_CD");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD");

                entity.Property(e => e.SignalDateTime)
                    .HasPrecision(3)
                    .HasColumnName("SIGNAL_DATE_TIME");

                entity.Property(e => e.StartBit).HasColumnName("START_BIT");

                entity.Property(e => e.TextColorExp)
                    .HasMaxLength(7)
                    .HasColumnName("TEXT_COLOR_EXP");

                entity.Property(e => e.TextColorImp)
                    .HasMaxLength(7)
                    .HasColumnName("TEXT_COLOR_IMP");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselCd)
                    .HasMaxLength(5)
                    .HasColumnName("VESSEL_CD");

                entity.Property(e => e.WorkEndDt)
                    .HasPrecision(3)
                    .HasColumnName("WORK_END_DT");

                entity.Property(e => e.WorkFinishDate)
                    .HasPrecision(3)
                    .HasColumnName("WORK_FINISH_DATE");

                entity.Property(e => e.WorkStartDt)
                    .HasPrecision(3)
                    .HasColumnName("WORK_START_DT");

                entity.Property(e => e.YardBlockId)
                    .HasMaxLength(5)
                    .HasColumnName("YARD_BLOCK_ID");

                entity.Property(e => e.ReqId).HasColumnName("REQ_ID");

                entity.Property(e => e.NaccsSendDt)
                    .HasPrecision(3)
                    .HasColumnName("NACCS_SEND_DT");
            });

            modelBuilder.Entity<MstReeferMonitoringResult>(entity =>
            {
                entity.ToTable("MST_REEFER_MONITORING_RESULTS");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.ContainerInfoId).HasColumnName("CONTAINER_INFO_ID");

                entity.Property(e => e.CreateDt).HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.MonitoredAt).HasColumnName("MONITORED_AT");

                entity.Property(e => e.MonitoringTimingId).HasColumnName("MONITORING_TIMING_ID");

                entity.Property(e => e.SettingTemperature)
                    .HasColumnType("decimal(3, 1)")
                    .HasColumnName("SETTING_TEMPERATURE");

                entity.Property(e => e.SettingTemperatureUnit)
                    .HasMaxLength(1)
                    .HasColumnName("SETTING_TEMPERATURE_UNIT");

                entity.Property(e => e.Temperature)
                    .HasColumnType("decimal(3, 1)")
                    .HasColumnName("TEMPERATURE");

                entity.Property(e => e.TemperatureUnit)
                    .HasMaxLength(1)
                    .HasColumnName("TEMPERATURE_UNIT");

                entity.Property(e => e.UpdateDt).HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstShippingChange>(entity =>
            {
                entity.HasKey(e => e.ShippingChangeId);

                entity.ToTable("MST_SHIPPING_CHANGE");

                entity.Property(e => e.ShippingChangeId).HasColumnName("SHIPPING_CHANGE_ID");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.FinishedFlg).HasColumnName("FINISHED_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.NewAddress)
                    .HasMaxLength(200)
                    .HasColumnName("NEW_ADDRESS");

                entity.Property(e => e.NewNmOfRepresentative)
                    .HasMaxLength(50)
                    .HasColumnName("NEW_NM_OF_REPRESENTATIVE");

                entity.Property(e => e.NewShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("NEW_SHIPPING_CD");

                entity.Property(e => e.NewShippingNm)
                    .HasMaxLength(50)
                    .HasColumnName("NEW_SHIPPING_NM");

                entity.Property(e => e.NoticeNo)
                    .HasMaxLength(20)
                    .HasColumnName("NOTICE_NO");

                entity.Property(e => e.OrgAddress)
                    .HasMaxLength(200)
                    .HasColumnName("ORG_ADDRESS");

                entity.Property(e => e.OrgNmOfRepresentative)
                    .HasMaxLength(50)
                    .HasColumnName("ORG_NM_OF_REPRESENTATIVE");

                entity.Property(e => e.OrgShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("ORG_SHIPPING_CD");

                entity.Property(e => e.OrgShippingNm)
                    .HasMaxLength(50)
                    .HasColumnName("ORG_SHIPPING_NM");

                entity.Property(e => e.PrintingDt)
                    .HasPrecision(3)
                    .HasColumnName("PRINTING_DT");

                entity.Property(e => e.PrintingUserCd)
                    .HasMaxLength(256)
                    .HasColumnName("PRINTING_USER_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<MstShippingChangeCntr>(entity =>
            {
                entity.HasKey(e => new { e.ShippingChangeId, e.ContainerInfoId })
                    .HasName("PK_MST_SHIPPING_CHANGE_CNTR_1");

                entity.ToTable("MST_SHIPPING_CHANGE_CNTR");

                entity.Property(e => e.ShippingChangeId).HasColumnName("SHIPPING_CHANGE_ID");

                entity.Property(e => e.ContainerInfoId).HasColumnName("CONTAINER_INFO_ID");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<YotEir>(entity =>
            {
                entity.HasKey(e => e.EirNo);

                entity.ToTable("YOT_EIR");

                entity.Property(e => e.EirNo)
                    .HasMaxLength(15)
                    .HasColumnName("EIR_NO");

                entity.Property(e => e.BerthCd)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_CD");

                entity.Property(e => e.BlNo)
                    .HasMaxLength(35)
                    .HasColumnName("BL_NO");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(35)
                    .HasColumnName("BOOKING_NO");

                entity.Property(e => e.CarrierJp)
                    .HasMaxLength(50)
                    .HasColumnName("CARRIER_JP");

                entity.Property(e => e.ConsigneeNm)
                    .HasMaxLength(175)
                    .HasColumnName("CONSIGNEE_NM");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_HEIGHT");

                entity.Property(e => e.ContainerMaterialCd)
                    .HasMaxLength(5)
                    .HasColumnName("CONTAINER_MATERIAL_CD");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(14)
                    .HasColumnName("CONTAINER_NO");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE");

                entity.Property(e => e.ContainerState)
                    .HasMaxLength(20)
                    .HasColumnName("CONTAINER_STATE");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.FinalDestinationCd)
                    .HasMaxLength(5)
                    .HasColumnName("FINAL_DESTINATION_CD");

                entity.Property(e => e.GateInOutDt)
                    .HasPrecision(3)
                    .HasColumnName("GATE_IN_OUT_DT");

                entity.Property(e => e.GrossWeight)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("GROSS_WEIGHT");

                entity.Property(e => e.ImoNo)
                    .HasMaxLength(11)
                    .HasColumnName("IMO_NO");

                entity.Property(e => e.InOrOut)
                    .HasMaxLength(3)
                    .HasColumnName("IN_OR_OUT");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.MovementPlaceNm)
                    .HasMaxLength(50)
                    .HasColumnName("MOVEMENT_PLACE_NM");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD");

                entity.Property(e => e.Pol)
                    .HasMaxLength(5)
                    .HasColumnName("POL");

                entity.Property(e => e.Por)
                    .HasMaxLength(5)
                    .HasColumnName("POR");

                entity.Property(e => e.RemarksDamage01)
                    .HasMaxLength(250)
                    .HasColumnName("REMARKS_DAMAGE_01");

                entity.Property(e => e.RemarksDamage02)
                    .HasMaxLength(250)
                    .HasColumnName("REMARKS_DAMAGE_02");

                entity.Property(e => e.RemarksDamage03)
                    .HasMaxLength(250)
                    .HasColumnName("REMARKS_DAMAGE_03");

                entity.Property(e => e.RemarksDamage04)
                    .HasMaxLength(250)
                    .HasColumnName("REMARKS_DAMAGE_04");

                entity.Property(e => e.RemarksDamage05)
                    .HasMaxLength(250)
                    .HasColumnName("REMARKS_DAMAGE_05");

                entity.Property(e => e.RemarksDamage06)
                    .HasMaxLength(250)
                    .HasColumnName("REMARKS_DAMAGE_06");

                entity.Property(e => e.RemarksDamage07)
                    .HasMaxLength(250)
                    .HasColumnName("REMARKS_DAMAGE_07");

                entity.Property(e => e.RemarksDamage08)
                    .HasMaxLength(250)
                    .HasColumnName("REMARKS_DAMAGE_08");

                entity.Property(e => e.RemarksDamage09)
                    .HasMaxLength(250)
                    .HasColumnName("REMARKS_DAMAGE_09");

                entity.Property(e => e.RemarksDamage10)
                    .HasMaxLength(250)
                    .HasColumnName("REMARKS_DAMAGE_10");

                entity.Property(e => e.RemarksGate)
                    .HasMaxLength(100)
                    .HasColumnName("REMARKS_GATE");

                entity.Property(e => e.Reseal1)
                    .HasMaxLength(15)
                    .HasColumnName("RESEAL1");

                entity.Property(e => e.Reseal2)
                    .HasMaxLength(15)
                    .HasColumnName("RESEAL2");

                entity.Property(e => e.Reseal3)
                    .HasMaxLength(15)
                    .HasColumnName("RESEAL3");

                entity.Property(e => e.ReturnPreplace)
                    .HasMaxLength(50)
                    .HasColumnName("RETURN_PREPLACE");

                entity.Property(e => e.Seal1)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL1");

                entity.Property(e => e.Seal2)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL2");

                entity.Property(e => e.Seal3)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL3");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8)
                    .HasColumnName("SET_REEFER_TEMP");

                entity.Property(e => e.ShippingCd)
                    .HasMaxLength(5)
                    .HasColumnName("SHIPPING_CD");

                entity.Property(e => e.ShippingNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("SHIPPING_NM_JPN");

                entity.Property(e => e.TransportationDestination)
                    .HasMaxLength(50)
                    .HasColumnName("TRANSPORTATION_DESTINATION");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.UserNm)
                    .HasMaxLength(30)
                    .HasColumnName("USER_NM");

                entity.Property(e => e.VesselCd)
                    .HasMaxLength(5)
                    .HasColumnName("VESSEL_CD");

                entity.Property(e => e.VesselNmJpn)
                    .HasMaxLength(50)
                    .HasColumnName("VESSEL_NM_JPN");

                entity.Property(e => e.VoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("VOYAGE_NO");

                entity.Property(e => e.YardLocation)
                    .HasMaxLength(12)
                    .HasColumnName("YARD_LOCATION");
            });

            modelBuilder.Entity<YotPlacard>(entity =>
            {
                entity.HasKey(e => e.GateDt);

                entity.ToTable("YOT_PLACARD");

                entity.Property(e => e.GateDt)
                    .HasMaxLength(8)
                    .HasColumnName("GATE_DT");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.PlacardNo).HasColumnName("PLACARD_NO");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<YotWorkResult>(entity =>
            {
                entity.HasKey(e => e.OrderId);

                entity.ToTable("YOT_WORK_RESULT");

                entity.Property(e => e.OrderId).HasColumnName("ORDER_ID");

                entity.Property(e => e.BerthCd)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_CD");

                entity.Property(e => e.BlNo)
                    .HasMaxLength(35)
                    .HasColumnName("BL_NO");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(35)
                    .HasColumnName("BOOKING_NO");

                entity.Property(e => e.CargohandringIssueClass)
                    .HasMaxLength(3)
                    .HasColumnName("CARGOHANDRING_ISSUE_CLASS");

                entity.Property(e => e.ChassisAllocateCd)
                    .HasMaxLength(1)
                    .HasColumnName("CHASSIS_ALLOCATE_CD");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_HEIGHT");

                entity.Property(e => e.ContainerInfoId).HasColumnName("CONTAINER_INFO_ID");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(14)
                    .HasColumnName("CONTAINER_NO");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DamageSoundDiv)
                    .HasMaxLength(1)
                    .HasColumnName("DAMAGE_SOUND_DIV");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO");

                entity.Property(e => e.EirNo)
                    .HasMaxLength(15)
                    .HasColumnName("EIR_NO");

                entity.Property(e => e.FfContainreNo)
                    .HasMaxLength(13)
                    .HasColumnName("FF_CONTAINRE_NO");

                entity.Property(e => e.ForwardingNo)
                    .HasMaxLength(35)
                    .HasColumnName("FORWARDING_NO");

                entity.Property(e => e.FreightformCd)
                    .HasMaxLength(3)
                    .HasColumnName("FREIGHTFORM_CD");

                entity.Property(e => e.GrossWeight)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("GROSS_WEIGHT");

                entity.Property(e => e.InspectionId).HasColumnName("INSPECTION_ID");

                entity.Property(e => e.InventoryStatusFrom)
                    .HasMaxLength(4)
                    .HasColumnName("INVENTORY_STATUS_FROM");

                entity.Property(e => e.InventoryStatusTo)
                    .HasMaxLength(4)
                    .HasColumnName("INVENTORY_STATUS_TO");

                entity.Property(e => e.IsRequestingSendingEdifact).HasColumnName("IS_REQUESTING_SENDING_EDIFACT");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO");

                entity.Property(e => e.LocationFrom)
                    .HasMaxLength(12)
                    .HasColumnName("LOCATION_FROM");

                entity.Property(e => e.LocationTo)
                    .HasMaxLength(12)
                    .HasColumnName("LOCATION_TO");

                entity.Property(e => e.NextTerminalCd)
                    .HasMaxLength(5)
                    .HasColumnName("NEXT_TERMINAL_CD");

                entity.Property(e => e.OperationCd)
                    .HasMaxLength(2)
                    .HasColumnName("OPERATION_CD");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.OvertimeSw).HasColumnName("OVERTIME_SW");

                entity.Property(e => e.PlacardNo).HasColumnName("PLACARD_NO");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD");

                entity.Property(e => e.PowersupplyFromSw).HasColumnName("POWERSUPPLY_FROM_SW");

                entity.Property(e => e.PowersupplyToSw).HasColumnName("POWERSUPPLY_TO_SW");

                entity.Property(e => e.PreviousTerminalCd)
                    .HasMaxLength(5)
                    .HasColumnName("PREVIOUS_TERMINAL_CD");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(100)
                    .HasColumnName("REMARKS");

                entity.Property(e => e.RepairFlg).HasColumnName("REPAIR_FLG");

                entity.Property(e => e.RequestingAgencyCd)
                    .HasMaxLength(2)
                    .HasColumnName("REQUESTING_AGENCY_CD");

                entity.Property(e => e.SentEdifactAt)
                    .HasPrecision(3)
                    .HasColumnName("SENT_EDIFACT_AT");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8)
                    .HasColumnName("SET_REEFER_TEMP");

                entity.Property(e => e.SpecialRemarksCd)
                    .HasMaxLength(5)
                    .HasColumnName("SPECIAL_REMARKS_CD");

                entity.Property(e => e.TerminalCd)
                    .HasMaxLength(5)
                    .HasColumnName("TERMINAL_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VehicleIdFrom)
                    .HasMaxLength(1)
                    .HasColumnName("VEHICLE_ID_FROM");

                entity.Property(e => e.VehicleIdTo)
                    .HasMaxLength(1)
                    .HasColumnName("VEHICLE_ID_TO");

                entity.Property(e => e.VesselCd)
                    .HasMaxLength(5)
                    .HasColumnName("VESSEL_CD");

                entity.Property(e => e.WashInFlg).HasColumnName("WASH_IN_FLG");

                entity.Property(e => e.WorkEndDt)
                    .HasPrecision(3)
                    .HasColumnName("WORK_END_DT");

                entity.Property(e => e.WorkIssuedDt)
                    .HasPrecision(3)
                    .HasColumnName("WORK_ISSUED_DT");

                entity.Property(e => e.WorkPriority)
                    .HasMaxLength(1)
                    .HasColumnName("WORK_PRIORITY");

                entity.Property(e => e.WorkScheduleId).HasColumnName("WORK_SCHEDULE_ID");

                entity.Property(e => e.WorkStartDt)
                    .HasPrecision(3)
                    .HasColumnName("WORK_START_DT");

                entity.Property(e => e.WorkStateCd)
                    .HasMaxLength(1)
                    .HasColumnName("WORK_STATE_CD");
            });

            modelBuilder.Entity<YotWorkSchedule>(entity =>
            {
                entity.HasKey(e => e.WorkScheduleId);

                entity.ToTable("YOT_WORK_SCHEDULE");

                entity.Property(e => e.WorkScheduleId).HasColumnName("WORK_SCHEDULE_ID");

                entity.Property(e => e.BerthCd)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_CD");

                entity.Property(e => e.BlNo)
                    .HasMaxLength(35)
                    .HasColumnName("BL_NO");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(35)
                    .HasColumnName("BOOKING_NO");

                entity.Property(e => e.CargohandringIssueClass)
                    .HasMaxLength(3)
                    .HasColumnName("CARGOHANDRING_ISSUE_CLASS");

                entity.Property(e => e.ChassisAllocateCd)
                    .HasMaxLength(1)
                    .HasColumnName("CHASSIS_ALLOCATE_CD");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_HEIGHT");

                entity.Property(e => e.ContainerInfoId).HasColumnName("CONTAINER_INFO_ID");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(14)
                    .HasColumnName("CONTAINER_NO");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DamageSoundDiv)
                    .HasMaxLength(1)
                    .HasColumnName("DAMAGE_SOUND_DIV");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO");

                entity.Property(e => e.EirNo)
                    .HasMaxLength(15)
                    .HasColumnName("EIR_NO");

                entity.Property(e => e.FfContainreNo)
                    .HasMaxLength(13)
                    .HasColumnName("FF_CONTAINRE_NO");

                entity.Property(e => e.ForwardingNo)
                    .HasMaxLength(35)
                    .HasColumnName("FORWARDING_NO");

                entity.Property(e => e.FreightformCd)
                    .HasMaxLength(3)
                    .HasColumnName("FREIGHTFORM_CD");

                entity.Property(e => e.GrossWeight)
                    .HasColumnType("decimal(9, 3)")
                    .HasColumnName("GROSS_WEIGHT");

                entity.Property(e => e.InspectionId).HasColumnName("INSPECTION_ID");

                entity.Property(e => e.InventoryStatusFrom)
                    .HasMaxLength(4)
                    .HasColumnName("INVENTORY_STATUS_FROM");

                entity.Property(e => e.InventoryStatusTo)
                    .HasMaxLength(4)
                    .HasColumnName("INVENTORY_STATUS_TO");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO");

                entity.Property(e => e.LocationFrom)
                    .HasMaxLength(12)
                    .HasColumnName("LOCATION_FROM");

                entity.Property(e => e.LocationTo)
                    .HasMaxLength(12)
                    .HasColumnName("LOCATION_TO");

                entity.Property(e => e.OperationCd)
                    .HasMaxLength(2)
                    .HasColumnName("OPERATION_CD");

                entity.Property(e => e.OperatorCd)
                    .HasMaxLength(5)
                    .HasColumnName("OPERATOR_CD");

                entity.Property(e => e.OvertimeSw).HasColumnName("OVERTIME_SW");

                entity.Property(e => e.PlacardNo).HasColumnName("PLACARD_NO");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD");

                entity.Property(e => e.PowersupplyFromSw).HasColumnName("POWERSUPPLY_FROM_SW");

                entity.Property(e => e.PowersupplyToSw).HasColumnName("POWERSUPPLY_TO_SW");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(100)
                    .HasColumnName("REMARKS");

                entity.Property(e => e.RepairFlg).HasColumnName("REPAIR_FLG");

                entity.Property(e => e.RequestingAgencyCd)
                    .HasMaxLength(2)
                    .HasColumnName("REQUESTING_AGENCY_CD");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8)
                    .HasColumnName("SET_REEFER_TEMP");

                entity.Property(e => e.SpecialRemarksCd)
                    .HasMaxLength(5)
                    .HasColumnName("SPECIAL_REMARKS_CD");

                entity.Property(e => e.TerminalCd)
                    .HasMaxLength(5)
                    .HasColumnName("TERMINAL_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VehicleIdFrom)
                    .HasMaxLength(1)
                    .HasColumnName("VEHICLE_ID_FROM");

                entity.Property(e => e.VehicleIdTo)
                    .HasMaxLength(1)
                    .HasColumnName("VEHICLE_ID_TO");

                entity.Property(e => e.VesselCd)
                    .HasMaxLength(5)
                    .HasColumnName("VESSEL_CD");

                entity.Property(e => e.WashInFlg).HasColumnName("WASH_IN_FLG");

                entity.Property(e => e.WorkEndDt)
                    .HasPrecision(3)
                    .HasColumnName("WORK_END_DT");

                entity.Property(e => e.WorkIssuedDt)
                    .HasPrecision(3)
                    .HasColumnName("WORK_ISSUED_DT");

                entity.Property(e => e.WorkPriority)
                    .HasMaxLength(1)
                    .HasColumnName("WORK_PRIORITY");

                entity.Property(e => e.WorkStartDt)
                    .HasPrecision(3)
                    .HasColumnName("WORK_START_DT");

                entity.Property(e => e.WorkStateCd)
                    .HasMaxLength(1)
                    .HasColumnName("WORK_STATE_CD");
            });

            modelBuilder.Entity<YotYard>(entity =>
            {
                entity.HasKey(e => e.YardId);

                entity.ToTable("YOT_YARD");

                entity.Property(e => e.YardId).HasColumnName("YARD_ID");

                entity.Property(e => e.AreaDiv)
                    .HasMaxLength(5)
                    .HasColumnName("AREA_DIV");

                entity.Property(e => e.ContainerInfoId).HasColumnName("CONTAINER_INFO_ID");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(14)
                    .HasColumnName("CONTAINER_NO");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE");

                entity.Property(e => e.CreateDt)
                    .HasPrecision(3)
                    .HasColumnName("CREATE_DT");

                entity.Property(e => e.DeleteFlg).HasColumnName("DELETE_FLG");

                entity.Property(e => e.FreightformCd)
                    .HasMaxLength(3)
                    .HasColumnName("FREIGHTFORM_CD");

                entity.Property(e => e.LastUpdatedByCd)
                    .HasMaxLength(256)
                    .HasColumnName("LAST_UPDATED_BY_CD");

                entity.Property(e => e.StackStatus)
                    .HasMaxLength(2)
                    .HasColumnName("STACK_STATUS");

                entity.Property(e => e.TerminalCd)
                    .HasMaxLength(5)
                    .HasColumnName("TERMINAL_CD");

                entity.Property(e => e.UpdateDt)
                    .HasPrecision(3)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.YardBayId)
                    .HasMaxLength(2)
                    .HasColumnName("YARD_BAY_ID");

                entity.Property(e => e.YardBlockId)
                    .HasMaxLength(5)
                    .HasColumnName("YARD_BLOCK_ID");

                entity.Property(e => e.YardLaneId)
                    .HasMaxLength(3)
                    .HasColumnName("YARD_LANE_ID");

                entity.Property(e => e.YardRowId)
                    .HasMaxLength(2)
                    .HasColumnName("YARD_ROW_ID");

                entity.Property(e => e.YardTierId)
                    .HasMaxLength(2)
                    .HasColumnName("YARD_TIER_ID");
            });

            modelBuilder.HasSequence("MST_CONTAINER_ADMINCHANGE_NOTIFICATION_NO_seq")
                .HasMin(1)
                .HasMax(9999)
                .IsCyclic();

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
