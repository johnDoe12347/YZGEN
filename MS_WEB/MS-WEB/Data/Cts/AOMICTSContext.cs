using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace MS_WEB.Data.Cts
{
    public partial class AOMICTSContext : DbContext
    {
        public AOMICTSContext()
        {
        }

        public AOMICTSContext(DbContextOptions<AOMICTSContext> options)
            : base(options)
        {
        }

        public virtual DbSet<CstostBookingDetailHist> CstostBookingDetailHists { get; set; } = null!;
        public virtual DbSet<CstostBookingHist> CstostBookingHists { get; set; } = null!;
        public virtual DbSet<CstostContainerDetailHist> CstostContainerDetailHists { get; set; } = null!;
        public virtual DbSet<CstostContainerHist> CstostContainerHists { get; set; } = null!;
        public virtual DbSet<CstostFlagHist> CstostFlagHists { get; set; } = null!;
        public virtual DbSet<CstostGateinCHist> CstostGateinCHists { get; set; } = null!;
        public virtual DbSet<CstostGateinEHist> CstostGateinEHists { get; set; } = null!;
        public virtual DbSet<CstostGateinFHist> CstostGateinFHists { get; set; } = null!;
        public virtual DbSet<CstostGateinHist> CstostGateinHists { get; set; } = null!;
        public virtual DbSet<CstostGateinHistBk> CstostGateinHistBks { get; set; } = null!;
        public virtual DbSet<CstostGateinPHist> CstostGateinPHists { get; set; } = null!;
        public virtual DbSet<CstostGateoutAccCHist> CstostGateoutAccCHists { get; set; } = null!;
        public virtual DbSet<CstostGateoutAccEHist> CstostGateoutAccEHists { get; set; } = null!;
        public virtual DbSet<CstostGateoutAccFHist> CstostGateoutAccFHists { get; set; } = null!;
        public virtual DbSet<CstostGateoutAccHist> CstostGateoutAccHists { get; set; } = null!;
        public virtual DbSet<CstostGateoutAccHistBk> CstostGateoutAccHistBks { get; set; } = null!;
        public virtual DbSet<CstostGateoutAccPHist> CstostGateoutAccPHists { get; set; } = null!;
        public virtual DbSet<CstostGateoutHist> CstostGateoutHists { get; set; } = null!;
        public virtual DbSet<CstostPortscheduleHist> CstostPortscheduleHists { get; set; } = null!;
        public virtual DbSet<CstostVanChgHist> CstostVanChgHists { get; set; } = null!;
        public virtual DbSet<CtscAllocationSettingKind> CtscAllocationSettingKinds { get; set; } = null!;
        public virtual DbSet<CtscAllocationUsingKind> CtscAllocationUsingKinds { get; set; } = null!;
        public virtual DbSet<CtscApproachRamp> CtscApproachRamps { get; set; } = null!;
        public virtual DbSet<CtscBayStorageCapacity> CtscBayStorageCapacities { get; set; } = null!;
        public virtual DbSet<CtscBerthId> CtscBerthIds { get; set; } = null!;
        public virtual DbSet<CtscColorPattern> CtscColorPatterns { get; set; } = null!;
        public virtual DbSet<CtscContainerWorkInfo> CtscContainerWorkInfos { get; set; } = null!;
        public virtual DbSet<CtscContainerdamageKind> CtscContainerdamageKinds { get; set; } = null!;
        public virtual DbSet<CtscContainerdamagePo> CtscContainerdamagePos { get; set; } = null!;
        public virtual DbSet<CtscContainersize> CtscContainersizes { get; set; } = null!;
        public virtual DbSet<CtscContainertype> CtscContainertypes { get; set; } = null!;
        public virtual DbSet<CtscContainertypeBackup> CtscContainertypeBackups { get; set; } = null!;
        public virtual DbSet<CtscDiflg> CtscDiflgs { get; set; } = null!;
        public virtual DbSet<CtscDispatchMode> CtscDispatchModes { get; set; } = null!;
        public virtual DbSet<CtscDist> CtscDists { get; set; } = null!;
        public virtual DbSet<CtscDsLdKind> CtscDsLdKinds { get; set; } = null!;
        public virtual DbSet<CtscErrcd> CtscErrcds { get; set; } = null!;
        public virtual DbSet<CtscFreightkind> CtscFreightkinds { get; set; } = null!;
        public virtual DbSet<CtscFreightstatus> CtscFreightstatuses { get; set; } = null!;
        public virtual DbSet<CtscGantryCrane> CtscGantryCranes { get; set; } = null!;
        public virtual DbSet<CtscGateStatus> CtscGateStatuses { get; set; } = null!;
        public virtual DbSet<CtscInOutDivide> CtscInOutDivides { get; set; } = null!;
        public virtual DbSet<CtscInOutSwitch> CtscInOutSwitches { get; set; } = null!;
        public virtual DbSet<CtscInoutpurpose> CtscInoutpurposes { get; set; } = null!;
        public virtual DbSet<CtscIsoHeightCd> CtscIsoHeightCds { get; set; } = null!;
        public virtual DbSet<CtscIsoSizeCd> CtscIsoSizeCds { get; set; } = null!;
        public virtual DbSet<CtscIsoTypeCd> CtscIsoTypeCds { get; set; } = null!;
        public virtual DbSet<CtscLockunlock> CtscLockunlocks { get; set; } = null!;
        public virtual DbSet<CtscMaterial> CtscMaterials { get; set; } = null!;
        public virtual DbSet<CtscOperationType> CtscOperationTypes { get; set; } = null!;
        public virtual DbSet<CtscOperationkind> CtscOperationkinds { get; set; } = null!;
        public virtual DbSet<CtscOperatorKind> CtscOperatorKinds { get; set; } = null!;
        public virtual DbSet<CtscPattern> CtscPatterns { get; set; } = null!;
        public virtual DbSet<CtscPotLastUse> CtscPotLastUses { get; set; } = null!;
        public virtual DbSet<CtscProcessingKind> CtscProcessingKinds { get; set; } = null!;
        public virtual DbSet<CtscReplaceInfo> CtscReplaceInfos { get; set; } = null!;
        public virtual DbSet<CtscRestrainBayClass> CtscRestrainBayClasses { get; set; } = null!;
        public virtual DbSet<CtscRestricted> CtscRestricteds { get; set; } = null!;
        public virtual DbSet<CtscStackDist> CtscStackDists { get; set; } = null!;
        public virtual DbSet<CtscStockCd> CtscStockCds { get; set; } = null!;
        public virtual DbSet<CtscStorageCapacity> CtscStorageCapacities { get; set; } = null!;
        public virtual DbSet<CtscStorageCount> CtscStorageCounts { get; set; } = null!;
        public virtual DbSet<CtscStorageInfo> CtscStorageInfos { get; set; } = null!;
        public virtual DbSet<CtscStorageRegulateCount> CtscStorageRegulateCounts { get; set; } = null!;
        public virtual DbSet<CtscStorageattribute> CtscStorageattributes { get; set; } = null!;
        public virtual DbSet<CtscStoragestatus> CtscStoragestatuses { get; set; } = null!;
        public virtual DbSet<CtscTerminalkind> CtscTerminalkinds { get; set; } = null!;
        public virtual DbSet<CtscTierCount> CtscTierCounts { get; set; } = null!;
        public virtual DbSet<CtscTransship> CtscTransships { get; set; } = null!;
        public virtual DbSet<CtscUnioncode> CtscUnioncodes { get; set; } = null!;
        public virtual DbSet<CtscUseClass> CtscUseClasses { get; set; } = null!;
        public virtual DbSet<CtscVanHeight> CtscVanHeights { get; set; } = null!;
        public virtual DbSet<CtscVanNormal> CtscVanNormals { get; set; } = null!;
        public virtual DbSet<CtscVanType> CtscVanTypes { get; set; } = null!;
        public virtual DbSet<CtscVehicleKindNm> CtscVehicleKindNms { get; set; } = null!;
        public virtual DbSet<CtscVehicleStatus> CtscVehicleStatuses { get; set; } = null!;
        public virtual DbSet<CtscVehicleUser> CtscVehicleUsers { get; set; } = null!;
        public virtual DbSet<CtscVehiclekind> CtscVehiclekinds { get; set; } = null!;
        public virtual DbSet<CtscVehiclestatus1> CtscVehiclestatuses1 { get; set; } = null!;
        public virtual DbSet<CtscVesselDiflg> CtscVesselDiflgs { get; set; } = null!;
        public virtual DbSet<CtscVesselDsArea> CtscVesselDsAreas { get; set; } = null!;
        public virtual DbSet<CtscVesselSettingDivide> CtscVesselSettingDivides { get; set; } = null!;
        public virtual DbSet<CtscVesselTaskKind> CtscVesselTaskKinds { get; set; } = null!;
        public virtual DbSet<CtscVesselWork> CtscVesselWorks { get; set; } = null!;
        public virtual DbSet<CtscVesselWorkSt> CtscVesselWorkSts { get; set; } = null!;
        public virtual DbSet<CtscWeightRank> CtscWeightRanks { get; set; } = null!;
        public virtual DbSet<CtscWorkArea> CtscWorkAreas { get; set; } = null!;
        public virtual DbSet<CtscWorkStatus> CtscWorkStatuses { get; set; } = null!;
        public virtual DbSet<CtscWorkVehicle> CtscWorkVehicles { get; set; } = null!;
        public virtual DbSet<CtscYLane> CtscYLanes { get; set; } = null!;
        public virtual DbSet<CtscYardAttribute> CtscYardAttributes { get; set; } = null!;
        public virtual DbSet<CtsmAaControl> CtsmAaControls { get; set; } = null!;
        public virtual DbSet<CtsmAaEnv> CtsmAaEnvs { get; set; } = null!;
        public virtual DbSet<CtsmAaPattern> CtsmAaPatterns { get; set; } = null!;
        public virtual DbSet<CtsmAllocateRestricted> CtsmAllocateRestricteds { get; set; } = null!;
        public virtual DbSet<CtsmBerth> CtsmBerths { get; set; } = null!;
        public virtual DbSet<CtsmCrossLane> CtsmCrossLanes { get; set; } = null!;
        public virtual DbSet<CtsmDistcombination> CtsmDistcombinations { get; set; } = null!;
        public virtual DbSet<CtsmDistgroup> CtsmDistgroups { get; set; } = null!;
        public virtual DbSet<CtsmDsStackingLaneorder> CtsmDsStackingLaneorders { get; set; } = null!;
        public virtual DbSet<CtsmIssuecomment> CtsmIssuecomments { get; set; } = null!;
        public virtual DbSet<CtsmLane> CtsmLanes { get; set; } = null!;
        public virtual DbSet<CtsmLocation> CtsmLocations { get; set; } = null!;
        public virtual DbSet<CtsmMap> CtsmMaps { get; set; } = null!;
        public virtual DbSet<CtsmMapView> CtsmMapViews { get; set; } = null!;
        public virtual DbSet<CtsmMenu> CtsmMenus { get; set; } = null!;
        public virtual DbSet<CtsmNode> CtsmNodes { get; set; } = null!;
        public virtual DbSet<CtsmPlannerMessage> CtsmPlannerMessages { get; set; } = null!;
        public virtual DbSet<CtsmPodcombination> CtsmPodcombinations { get; set; } = null!;
        public virtual DbSet<CtsmPot> CtsmPots { get; set; } = null!;
        public virtual DbSet<CtsmSoft> CtsmSofts { get; set; } = null!;
        public virtual DbSet<CtsmStackControl> CtsmStackControls { get; set; } = null!;
        public virtual DbSet<CtsmStoredlist> CtsmStoredlists { get; set; } = null!;
        public virtual DbSet<CtsmTerminal> CtsmTerminals { get; set; } = null!;
        public virtual DbSet<CtsmTerminaloperator> CtsmTerminaloperators { get; set; } = null!;
        public virtual DbSet<CtsmUseArea> CtsmUseAreas { get; set; } = null!;
        public virtual DbSet<CtsmUser> CtsmUsers { get; set; } = null!;
        public virtual DbSet<CtsmVehicle> CtsmVehicles { get; set; } = null!;
        public virtual DbSet<CtsmVessel> CtsmVessels { get; set; } = null!;
        public virtual DbSet<CtsmVesselowner> CtsmVesselowners { get; set; } = null!;
        public virtual DbSet<CtsmVesselownerCombination> CtsmVesselownerCombinations { get; set; } = null!;
        public virtual DbSet<CtsmWeightClass> CtsmWeightClasses { get; set; } = null!;
        public virtual DbSet<CtsmWeightRank> CtsmWeightRanks { get; set; } = null!;
        public virtual DbSet<CtsmWorktime> CtsmWorktimes { get; set; } = null!;
        public virtual DbSet<CtsmYardAddress> CtsmYardAddresses { get; set; } = null!;
        public virtual DbSet<CtsmZone> CtsmZones { get; set; } = null!;
        public virtual DbSet<CtssCode> CtssCodes { get; set; } = null!;
        public virtual DbSet<CtstAllocateControl> CtstAllocateControls { get; set; } = null!;
        public virtual DbSet<CtstAnalyzeTbl> CtstAnalyzeTbls { get; set; } = null!;
        public virtual DbSet<CtstAreaManagement> CtstAreaManagements { get; set; } = null!;
        public virtual DbSet<CtstAutoAllocation> CtstAutoAllocations { get; set; } = null!;
        public virtual DbSet<CtstBaseTimeSetting> CtstBaseTimeSettings { get; set; } = null!;
        public virtual DbSet<CtstBooking> CtstBookings { get; set; } = null!;
        public virtual DbSet<CtstBookingDetail> CtstBookingDetails { get; set; } = null!;
        public virtual DbSet<CtstBookingRemark> CtstBookingRemarks { get; set; } = null!;
        public virtual DbSet<CtstChangestatusHist> CtstChangestatusHists { get; set; } = null!;
        public virtual DbSet<CtstContainer> CtstContainers { get; set; } = null!;
        public virtual DbSet<CtstContainerCondition> CtstContainerConditions { get; set; } = null!;
        public virtual DbSet<CtstContainerDamage> CtstContainerDamages { get; set; } = null!;
        public virtual DbSet<CtstContainerInout> CtstContainerInouts { get; set; } = null!;
        public virtual DbSet<CtstContainerLocation> CtstContainerLocations { get; set; } = null!;
        public virtual DbSet<CtstContainerPlugHist> CtstContainerPlugHists { get; set; } = null!;
        public virtual DbSet<CtstCtsexclusive> CtstCtsexclusives { get; set; } = null!;
        public virtual DbSet<CtstDcSwitch> CtstDcSwitches { get; set; } = null!;
        public virtual DbSet<CtstDispatchCondition> CtstDispatchConditions { get; set; } = null!;
        public virtual DbSet<CtstDispatchHist> CtstDispatchHists { get; set; } = null!;
        public virtual DbSet<CtstDispatchRouteHist> CtstDispatchRouteHists { get; set; } = null!;
        public virtual DbSet<CtstDispatchVehicleHist> CtstDispatchVehicleHists { get; set; } = null!;
        public virtual DbSet<CtstDispatchWorkHist> CtstDispatchWorkHists { get; set; } = null!;
        public virtual DbSet<CtstDsStackarea> CtstDsStackareas { get; set; } = null!;
        public virtual DbSet<CtstEirresult> CtstEirresults { get; set; } = null!;
        public virtual DbSet<CtstErrLog> CtstErrLogs { get; set; } = null!;
        public virtual DbSet<CtstGateWorkStatus> CtstGateWorkStatuses { get; set; } = null!;
        public virtual DbSet<CtstHelthcheck> CtstHelthchecks { get; set; } = null!;
        public virtual DbSet<CtstLdStatistic> CtstLdStatistics { get; set; } = null!;
        public virtual DbSet<CtstMapDatum> CtstMapData { get; set; } = null!;
        public virtual DbSet<CtstMapScroll> CtstMapScrolls { get; set; } = null!;
        public virtual DbSet<CtstNodeDirection> CtstNodeDirections { get; set; } = null!;
        public virtual DbSet<CtstOperationHist> CtstOperationHists { get; set; } = null!;
        public virtual DbSet<CtstPlacardresult> CtstPlacardresults { get; set; } = null!;
        public virtual DbSet<CtstPlanSchedule> CtstPlanSchedules { get; set; } = null!;
        public virtual DbSet<CtstPlanScheduleList> CtstPlanScheduleLists { get; set; } = null!;
        public virtual DbSet<CtstPlanScheduleT> CtstPlanScheduleTs { get; set; } = null!;
        public virtual DbSet<CtstPlannerMessage> CtstPlannerMessages { get; set; } = null!;
        public virtual DbSet<CtstPortschedule> CtstPortschedules { get; set; } = null!;
        public virtual DbSet<CtstReeferWork> CtstReeferWorks { get; set; } = null!;
        public virtual DbSet<CtstReeferWorkHist> CtstReeferWorkHists { get; set; } = null!;
        public virtual DbSet<CtstReplaceArea> CtstReplaceAreas { get; set; } = null!;
        public virtual DbSet<CtstRestrictedArea> CtstRestrictedAreas { get; set; } = null!;
        public virtual DbSet<CtstRouteInfo> CtstRouteInfos { get; set; } = null!;
        public virtual DbSet<CtstRowshiftParameter> CtstRowshiftParameters { get; set; } = null!;
        public virtual DbSet<CtstSystemStatus> CtstSystemStatuses { get; set; } = null!;
        public virtual DbSet<CtstVehicle> CtstVehicles { get; set; } = null!;
        public virtual DbSet<CtstVehicleProhibition> CtstVehicleProhibitions { get; set; } = null!;
        public virtual DbSet<CtstVesselGroup> CtstVesselGroups { get; set; } = null!;
        public virtual DbSet<CtstVesselLosstime> CtstVesselLosstimes { get; set; } = null!;
        public virtual DbSet<CtstVesselStowage> CtstVesselStowages { get; set; } = null!;
        public virtual DbSet<CtstVesselTask> CtstVesselTasks { get; set; } = null!;
        public virtual DbSet<CtstVesselWork> CtstVesselWorks { get; set; } = null!;
        public virtual DbSet<CtstWeightClass> CtstWeightClasses { get; set; } = null!;
        public virtual DbSet<CtstWorkBaseTime> CtstWorkBaseTimes { get; set; } = null!;
        public virtual DbSet<CtstWorkBaseTimeHist> CtstWorkBaseTimeHists { get; set; } = null!;
        public virtual DbSet<CtstWorkDirection> CtstWorkDirections { get; set; } = null!;
        public virtual DbSet<CtstWorkReport> CtstWorkReports { get; set; } = null!;
        public virtual DbSet<CtstWorkResult> CtstWorkResults { get; set; } = null!;
        public virtual DbSet<CtstWorkSchedule> CtstWorkSchedules { get; set; } = null!;
        public virtual DbSet<CtstWorkrangeCombination> CtstWorkrangeCombinations { get; set; } = null!;
        public virtual DbSet<CtstWorkrangeGroup> CtstWorkrangeGroups { get; set; } = null!;
        public virtual DbSet<CtstYardLocation> CtstYardLocations { get; set; } = null!;
        public virtual DbSet<CtstYpConfig> CtstYpConfigs { get; set; } = null!;
        public virtual DbSet<CtsvBookingSummary> CtsvBookingSummaries { get; set; } = null!;
        public virtual DbSet<CtsvContainerSearch> CtsvContainerSearches { get; set; } = null!;
        public virtual DbSet<CtsvCpcWorkList2> CtsvCpcWorkList2s { get; set; } = null!;
        public virtual DbSet<CtsvPortscheduleUnique> CtsvPortscheduleUniques { get; set; } = null!;
        public virtual DbSet<CtsvYardHistory> CtsvYardHistories { get; set; } = null!;
        public virtual DbSet<CtsvYardNewest> CtsvYardNewests { get; set; } = null!;
        public virtual DbSet<CtswAllocateControl> CtswAllocateControls { get; set; } = null!;
        public virtual DbSet<CtswPlanSequence> CtswPlanSequences { get; set; } = null!;
        public virtual DbSet<CtswVesselworkInfo> CtswVesselworkInfos { get; set; } = null!;
        public virtual DbSet<CtswVesselworkInfoHist> CtswVesselworkInfoHists { get; set; } = null!;
        public virtual DbSet<PlanTable> PlanTables { get; set; } = null!;
        public virtual DbSet<ToscstContainerLocationHist> ToscstContainerLocationHists { get; set; } = null!;
        public virtual DbSet<ToscstFlagHist> ToscstFlagHists { get; set; } = null!;
        public virtual DbSet<ToscstGateinCHist> ToscstGateinCHists { get; set; } = null!;
        public virtual DbSet<ToscstGateinEHist> ToscstGateinEHists { get; set; } = null!;
        public virtual DbSet<ToscstGateinFHist> ToscstGateinFHists { get; set; } = null!;
        public virtual DbSet<ToscstGateinHist> ToscstGateinHists { get; set; } = null!;
        public virtual DbSet<ToscstGateinHistBk> ToscstGateinHistBks { get; set; } = null!;
        public virtual DbSet<ToscstGateinPHist> ToscstGateinPHists { get; set; } = null!;
        public virtual DbSet<ToscstGateoutAccCHist> ToscstGateoutAccCHists { get; set; } = null!;
        public virtual DbSet<ToscstGateoutAccEHist> ToscstGateoutAccEHists { get; set; } = null!;
        public virtual DbSet<ToscstGateoutAccFHist> ToscstGateoutAccFHists { get; set; } = null!;
        public virtual DbSet<ToscstGateoutAccHist> ToscstGateoutAccHists { get; set; } = null!;
        public virtual DbSet<ToscstGateoutAccPHist> ToscstGateoutAccPHists { get; set; } = null!;
        public virtual DbSet<ToscstGateoutHist> ToscstGateoutHists { get; set; } = null!;
        public virtual DbSet<ToscstVanChgHist> ToscstVanChgHists { get; set; } = null!;
        public virtual DbSet<ToscstWorkResultHist> ToscstWorkResultHists { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Name=ConnectionStrings:Cts");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CstostBookingDetailHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_BOOKING_DETAIL_HIST");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("BOOKING_NO")
                    .IsFixedLength();

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CARGO_TYPE_ID")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("LD_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.ReturnToCy)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RETURN_TO_CY")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.SizetypeCount).HasColumnName("SIZETYPE_COUNT");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstostBookingHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_BOOKING_HIST");

                entity.Property(e => e.AdministratorId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("ADMINISTRATOR_ID")
                    .IsFixedLength();

                entity.Property(e => e.AdministratorNm)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("ADMINISTRATOR_NM")
                    .IsFixedLength();

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("BOOKING_NO")
                    .IsFixedLength();

                entity.Property(e => e.BookingRemarks1)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("BOOKING_REMARKS1")
                    .IsFixedLength();

                entity.Property(e => e.BookingRemarks2)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("BOOKING_REMARKS2")
                    .IsFixedLength();

                entity.Property(e => e.ClosingCfsDt)
                    .HasColumnType("date")
                    .HasColumnName("CLOSING_CFS_DT");

                entity.Property(e => e.CycutDt)
                    .HasColumnType("date")
                    .HasColumnName("CYCUT_DT");

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.ForwardingAgentId)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("FORWARDING_AGENT_ID")
                    .IsFixedLength();

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .IsFixedLength();

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("LD_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("POD")
                    .IsFixedLength();

                entity.Property(e => e.PodNm)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("POD_NM")
                    .IsFixedLength();

                entity.Property(e => e.Pot)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("POT")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.ShipperNm)
                    .HasMaxLength(175)
                    .IsUnicode(false)
                    .HasColumnName("SHIPPER_NM")
                    .IsFixedLength();

                entity.Property(e => e.UpdateBookingNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_BOOKING_NO")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.UpdateLdVoyageNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_LD_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.UpdateVesselId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.UpdateVesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_VESSELOWNER_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselOwnerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_OWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstostContainerDetailHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_CONTAINER_DETAIL_HIST");

                entity.Property(e => e.AsDryFlg).HasColumnName("AS_DRY_FLG");

                entity.Property(e => e.BlNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("BL_NO")
                    .IsFixedLength();

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("BOOKING_NO")
                    .IsFixedLength();

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CARGO_TYPE_ID")
                    .IsFixedLength();

                entity.Property(e => e.ClearancePermitDt)
                    .HasColumnType("date")
                    .HasColumnName("CLEARANCE_PERMIT_DT");

                entity.Property(e => e.ConisigneeNm)
                    .HasMaxLength(175)
                    .IsUnicode(false)
                    .HasColumnName("CONISIGNEE_NM")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerRemark)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_REMARK");

                entity.Property(e => e.CustomsSw).HasColumnName("CUSTOMS_SW");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("DS_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.ExportLockSw).HasColumnName("EXPORT_LOCK_SW");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .IsFixedLength();

                entity.Property(e => e.GateDamageContents)
                    .HasMaxLength(2040)
                    .IsUnicode(false)
                    .HasColumnName("GATE_DAMAGE_CONTENTS");

                entity.Property(e => e.GateInoutClassNm)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("GATE_INOUT_CLASS_NM")
                    .IsFixedLength();

                entity.Property(e => e.GrossWeight)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("GROSS_WEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.InDt)
                    .HasColumnType("datetime")
                    .HasColumnName("IN_DT");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("LD_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.Line)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("LINE")
                    .IsFixedLength();

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.OutScheduleDt)
                    .HasColumnType("date")
                    .HasColumnName("OUT_SCHEDULE_DT");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("POD")
                    .IsFixedLength();

                entity.Property(e => e.Pol)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("POL")
                    .IsFixedLength();

                entity.Property(e => e.PositioningNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("POSITIONING_NO")
                    .IsFixedLength();

                entity.Property(e => e.Pot)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("POT")
                    .IsFixedLength();

                entity.Property(e => e.RankCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD")
                    .IsFixedLength();

                entity.Property(e => e.RankChangedDt)
                    .HasColumnType("datetime")
                    .HasColumnName("RANK_CHANGED_DT");

                entity.Property(e => e.RankLockSw).HasColumnName("RANK_LOCK_SW");

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.ReserveNo)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("RESERVE_NO")
                    .IsFixedLength();

                entity.Property(e => e.SealNumber1Nm)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER1_NM")
                    .IsFixedLength();

                entity.Property(e => e.SealNumber2Nm)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER2_NM")
                    .IsFixedLength();

                entity.Property(e => e.SealNumber3Nm)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER3_NM")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("SET_REEFER_TEMP")
                    .IsFixedLength();

                entity.Property(e => e.ShipperNm)
                    .HasMaxLength(175)
                    .IsUnicode(false)
                    .HasColumnName("SHIPPER_NM")
                    .IsFixedLength();

                entity.Property(e => e.TranshipClassId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANSHIP_CLASS_ID")
                    .IsFixedLength();

                entity.Property(e => e.UdOdId)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("UD_OD_ID")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstostContainerHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_CONTAINER_HIST");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.ContainerMaterial)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_MATERIAL")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerOriginalSize)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_ORIGINAL_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.UpdateContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstostFlagHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_FLAG_HIST");

                entity.Property(e => e.DbSeq).HasColumnName("DB_SEQ");

                entity.Property(e => e.Flag).HasColumnName("FLAG");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.TableName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TABLE_NAME")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstostGateinCHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_GATEIN_C_HIST");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstostGateinEHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_GATEIN_E_HIST");

                entity.Property(e => e.AllocationFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ALLOCATION_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.GateLaneNo)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("GATE_LANE_NO")
                    .IsFixedLength();

                entity.Property(e => e.Line)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("LINE")
                    .IsFixedLength();

                entity.Property(e => e.Location)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("OPERATIONKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.PlaceOfReceipt)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("PLACE_OF_RECEIPT")
                    .IsFixedLength();

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("POD")
                    .IsFixedLength();

                entity.Property(e => e.Pol)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("POL")
                    .IsFixedLength();

                entity.Property(e => e.PortOfFinalDestination)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("PORT_OF_FINAL_DESTINATION")
                    .IsFixedLength();

                entity.Property(e => e.RankCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();

                entity.Property(e => e.VoyNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("VOY_NO")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstostGateinFHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_GATEIN_F_HIST");

                entity.Property(e => e.AllocationFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ALLOCATION_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.AsDry).HasColumnName("AS_DRY");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("BOOKING_NO")
                    .IsFixedLength();

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CARGO_TYPE_ID")
                    .IsFixedLength();

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .IsFixedLength();

                entity.Property(e => e.GateLaneNo)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("GATE_LANE_NO")
                    .IsFixedLength();

                entity.Property(e => e.GrossWeight)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("GROSS_WEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.ImportExportId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("IMPORT_EXPORT_ID")
                    .IsFixedLength();

                entity.Property(e => e.Line)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("LINE")
                    .IsFixedLength();

                entity.Property(e => e.Location)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.Oh).HasColumnName("OH");

                entity.Property(e => e.Ola).HasColumnName("OLA");

                entity.Property(e => e.Olf).HasColumnName("OLF");

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("OPERATIONKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.Owl).HasColumnName("OWL");

                entity.Property(e => e.Owr).HasColumnName("OWR");

                entity.Property(e => e.PlaceOfReceipt)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("PLACE_OF_RECEIPT")
                    .IsFixedLength();

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("POD")
                    .IsFixedLength();

                entity.Property(e => e.Pol)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("POL")
                    .IsFixedLength();

                entity.Property(e => e.PortOfFinalDestination)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("PORT_OF_FINAL_DESTINATION")
                    .IsFixedLength();

                entity.Property(e => e.Pot)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("POT")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("SET_REEFER_TEMP")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();

                entity.Property(e => e.VoyNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("VOY_NO")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstostGateinHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_GATEIN_HIST");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.GateLaneNo)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("GATE_LANE_NO")
                    .IsFixedLength();

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PLACARD_NO")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.RegistrationId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REGISTRATION_ID")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.TrailerkindCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("TRAILERKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstostGateinHistBk>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_GATEIN_HIST_BK");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PLACARD_NO")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.RegistrationId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REGISTRATION_ID")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.TrailerkindCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("TRAILERKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstostGateinPHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_GATEIN_P_HIST");

                entity.Property(e => e.AllocationFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ALLOCATION_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.GateLaneNo)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("GATE_LANE_NO")
                    .IsFixedLength();

                entity.Property(e => e.Location)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("OPERATIONKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.PositioningNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("POSITIONING_NO")
                    .IsFixedLength();

                entity.Property(e => e.RankCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();

                entity.Property(e => e.VoyNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("VOY_NO")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstostGateoutAccCHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_GATEOUT_ACC_C_HIST");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstostGateoutAccEHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_GATEOUT_ACC_E_HIST");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.PickupType)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PICKUP_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.RankCd)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstostGateoutAccFHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_GATEOUT_ACC_F_HIST");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.BlNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("BL_NO")
                    .IsFixedLength();

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("BOOKING_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .IsFixedLength();

                entity.Property(e => e.GateLaneNo)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("GATE_LANE_NO")
                    .IsFixedLength();

                entity.Property(e => e.GrossWeight)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("GROSS_WEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.ImportExportId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("IMPORT_EXPORT_ID")
                    .IsFixedLength();

                entity.Property(e => e.Line)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("LINE")
                    .IsFixedLength();

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("OPERATIONKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PLACARD_NO")
                    .IsFixedLength();

                entity.Property(e => e.PlaceOfReceipt)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("PLACE_OF_RECEIPT")
                    .IsFixedLength();

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("POD")
                    .IsFixedLength();

                entity.Property(e => e.Pol)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("POL")
                    .IsFixedLength();

                entity.Property(e => e.PortOfFinalDestination)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("PORT_OF_FINAL_DESTINATION")
                    .IsFixedLength();

                entity.Property(e => e.PositioningNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("POSITIONING_NO")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.ReserveNo)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("RESERVE_NO")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("SET_REEFER_TEMP")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();

                entity.Property(e => e.VoyNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("VOY_NO")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstostGateoutAccHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_GATEOUT_ACC_HIST");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.ExtentionFlag).HasColumnName("EXTENTION_FLAG");

                entity.Property(e => e.GateLaneNo)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("GATE_LANE_NO")
                    .IsFixedLength();

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("OPERATIONKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PLACARD_NO")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.RegistrationId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REGISTRATION_ID")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.TrailerkindCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("TRAILERKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstostGateoutAccHistBk>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_GATEOUT_ACC_HIST_BK");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.ExtentionFlag).HasColumnName("EXTENTION_FLAG");

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("OPERATIONKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PLACARD_NO")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.RegistrationId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REGISTRATION_ID")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.TrailerkindCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("TRAILERKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstostGateoutAccPHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_GATEOUT_ACC_P_HIST");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.PickupType)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PICKUP_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.PositioningNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("POSITIONING_NO")
                    .IsFixedLength();

                entity.Property(e => e.RankCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstostGateoutHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_GATEOUT_HIST");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.RegistrationId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REGISTRATION_ID")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstostPortscheduleHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_PORTSCHEDULE_HIST");

                entity.Property(e => e.AlongSideId)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("ALONG_SIDE_ID")
                    .IsFixedLength();

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.CargohandlingEndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CARGOHANDLING_END_DT");

                entity.Property(e => e.CargohandlingStartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CARGOHANDLING_START_DT");

                entity.Property(e => e.CfscutDt)
                    .HasColumnType("date")
                    .HasColumnName("CFSCUT_DT");

                entity.Property(e => e.CoastLineFlg).HasColumnName("COAST_LINE_FLG");

                entity.Property(e => e.CycutDt)
                    .HasColumnType("date")
                    .HasColumnName("CYCUT_DT");

                entity.Property(e => e.CyopenDt)
                    .HasColumnType("date")
                    .HasColumnName("CYOPEN_DT");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("DS_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.EtaDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETA_DT");

                entity.Property(e => e.EtdDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETD_DT");

                entity.Property(e => e.FixedFlg).HasColumnName("FIXED_FLG");

                entity.Property(e => e.GantryCraneId1)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("GANTRY_CRANE_ID_1")
                    .IsFixedLength();

                entity.Property(e => e.GantryCraneId2)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("GANTRY_CRANE_ID_2")
                    .IsFixedLength();

                entity.Property(e => e.GantryCraneId3)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("GANTRY_CRANE_ID_3")
                    .IsFixedLength();

                entity.Property(e => e.GantryCraneId4)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("GANTRY_CRANE_ID_4")
                    .IsFixedLength();

                entity.Property(e => e.GantryCraneId5)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("GANTRY_CRANE_ID_5")
                    .IsFixedLength();

                entity.Property(e => e.HouseBitBerth)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("HOUSE_BIT_BERTH")
                    .IsFixedLength();

                entity.Property(e => e.HouseBitPosition)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("HOUSE_BIT_POSITION")
                    .IsFixedLength();

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("LD_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.Line)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("LINE")
                    .IsFixedLength();

                entity.Property(e => e.LoadedDateDt)
                    .HasColumnType("date")
                    .HasColumnName("LOADED_DATE_DT");

                entity.Property(e => e.LoadingListCnt)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("LOADING_LIST_CNT")
                    .IsFixedLength();

                entity.Property(e => e.NumberOfGangCnt).HasColumnName("NUMBER_OF_GANG_CNT");

                entity.Property(e => e.OndockFlg)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ONDOCK_FLG")
                    .IsFixedLength();

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.PortOfBefore)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("PORT_OF_BEFORE")
                    .IsFixedLength();

                entity.Property(e => e.PortOfFinalDestination)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("PORT_OF_FINAL_DESTINATION")
                    .IsFixedLength();

                entity.Property(e => e.PortOfNextDestination)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("PORT_OF_NEXT_DESTINATION")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.RemarkDischarge)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("REMARK_DISCHARGE")
                    .IsFixedLength();

                entity.Property(e => e.RemarkLoading)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("REMARK_LOADING")
                    .IsFixedLength();

                entity.Property(e => e.RemarkVessel)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("REMARK_VESSEL")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.UpdateBerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDsVoyageNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_DS_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.UpdateLdVoyageNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_LD_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.UpdateVesselId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstostVanChgHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CSTOST_VAN_CHG_HIST");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNoNew)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO_NEW")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.Location)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.LocationNew)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION_NEW")
                    .IsFixedLength();

                entity.Property(e => e.NewPickupId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("NEW_PICKUP_ID")
                    .IsFixedLength();

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.PickupType)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PICKUP_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PLACARD_NO")
                    .IsFixedLength();

                entity.Property(e => e.PlacardNoNew)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PLACARD_NO_NEW")
                    .IsFixedLength();

                entity.Property(e => e.RankCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD")
                    .IsFixedLength();

                entity.Property(e => e.RankCdNew)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD_NEW")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.ReturnId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RETURN_ID")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CtscAllocationSettingKind>(entity =>
            {
                entity.HasKey(e => e.AllocationSettingKind)
                    .HasName("PK_CTSC_ALLOCATE_SETTING_KIND");

                entity.ToTable("CTSC_ALLOCATION_SETTING_KIND");

                entity.HasComment("エリア設定区分情報");

                entity.Property(e => e.AllocationSettingKind)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("ALLOCATION_SETTING_KIND")
                    .HasComment("エリア設定区分");

                entity.Property(e => e.AllocationSettingKindNm)
                    .HasMaxLength(32)
                    .HasColumnName("ALLOCATION_SETTING_KIND_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("エリア設定名称");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscAllocationUsingKind>(entity =>
            {
                entity.HasKey(e => e.AllocationUsingKind);

                entity.ToTable("CTSC_ALLOCATION_USING_KIND");

                entity.HasComment("エリア使用区分情報");

                entity.Property(e => e.AllocationUsingKind)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("ALLOCATION_USING_KIND")
                    .HasComment("エリア使用区分");

                entity.Property(e => e.AllocationUsingKindNm)
                    .HasMaxLength(32)
                    .HasColumnName("ALLOCATION_USING_KIND_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("エリア使用区分名称");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscApproachRamp>(entity =>
            {
                entity.HasKey(e => e.ApproachRampCd);

                entity.ToTable("CTSC_APPROACH_RAMP");

                entity.HasComment("車輌進入経路情報");

                entity.Property(e => e.ApproachRampCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("APPROACH_RAMP_CD")
                    .HasComment("車輌進入路");

                entity.Property(e => e.ApproachRampNm)
                    .HasMaxLength(32)
                    .HasColumnName("APPROACH_RAMP_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車輌進入路名称");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscBayStorageCapacity>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_BAY_STORAGE_CAPACITY");

                entity.HasComment("ベイ蔵置可能数コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("ベイ蔵置可能数コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ベイ蔵置可能数名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscBerthId>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_BERTH_ID");

                entity.HasComment("バースマスタ");

                entity.Property(e => e.Code)
                    .HasMaxLength(5)
                    .HasColumnName("CODE")
                    .IsFixedLength()
                    .HasComment("識別コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.BerthDepth)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("BERTH_DEPTH")
                    .HasComment("バース奥行き");

                entity.Property(e => e.BerthWidth)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("BERTH_WIDTH")
                    .HasComment("バース幅");

                entity.Property(e => e.BitInterval)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("BIT_INTERVAL")
                    .HasComment("ビット間隔");

                entity.Property(e => e.BitNoFrom)
                    .HasMaxLength(5)
                    .HasColumnName("BIT_NO_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ビット番号 FROM");

                entity.Property(e => e.BitNoTo)
                    .HasMaxLength(5)
                    .HasColumnName("BIT_NO_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ビット番号 TO");

                entity.Property(e => e.DirectionOfBit)
                    .HasMaxLength(1)
                    .HasColumnName("DIRECTION_OF_BIT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ビット採番向き");

                entity.Property(e => e.DispIndex)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("DISP_INDEX")
                    .HasDefaultValueSql("((0))")
                    .HasComment("表示順");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("文字色");

                entity.Property(e => e.Name)
                    .HasMaxLength(20)
                    .HasColumnName("NAME")
                    .HasComment("バースID");

                entity.Property(e => e.NumberOfBit)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("NUMBER_OF_BIT")
                    .HasComment("ビット数");

                entity.Property(e => e.NumberOfTerminalOperator)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("NUMBER_OF_TERMINAL_OPERATOR")
                    .HasComment("ターミナルオペレータ数");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.StartBitPosition)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("START_BIT_POSITION")
                    .HasComment("開始ビット位置");

                entity.Property(e => e.TerminaloperatorId)
                    .HasMaxLength(20)
                    .HasColumnName("TERMINALOPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ターミナルオペレータID");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscColorPattern>(entity =>
            {
                entity.HasKey(e => new { e.ColorClass, e.ColorIndex });

                entity.ToTable("CTSC_COLOR_PATTERN");

                entity.HasComment("色パターン");

                entity.Property(e => e.ColorClass)
                    .HasMaxLength(10)
                    .HasColumnName("COLOR_CLASS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("使用区分");

                entity.Property(e => e.ColorIndex)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("COLOR_INDEX")
                    .HasComment("色情報のインデックス");

                entity.Property(e => e.ColorRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("COLOR_RGB")
                    .HasDefaultValueSql("((0))")
                    .HasComment("色情報");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscContainerWorkInfo>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_CONTAINER_WORK_INFO");

                entity.HasComment("コンテナ作業情報コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("コンテナ作業情報コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ作業情報名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscContainerdamageKind>(entity =>
            {
                entity.HasKey(e => e.ContainerdamageCd);

                entity.ToTable("CTSC_CONTAINERDAMAGE_KIND");

                entity.HasComment("コンテナダメージ種類コード");

                entity.Property(e => e.ContainerdamageCd)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINERDAMAGE_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナダメージ種類コード");

                entity.Property(e => e.ContainerdamageNm)
                    .HasMaxLength(50)
                    .HasColumnName("CONTAINERDAMAGE_NM")
                    .HasComment("名称");

                entity.Property(e => e.ContainerdamageShort)
                    .HasMaxLength(30)
                    .HasColumnName("CONTAINERDAMAGE_SHORT")
                    .HasComment("略称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscContainerdamagePo>(entity =>
            {
                entity.HasKey(e => e.ContainerdamagePosCd);

                entity.ToTable("CTSC_CONTAINERDAMAGE_POS");

                entity.HasComment("コンテナダメージ位置コード");

                entity.Property(e => e.ContainerdamagePosCd)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINERDAMAGE_POS_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナダメージ位置コード");

                entity.Property(e => e.ContainerdamagePosNm)
                    .HasMaxLength(50)
                    .HasColumnName("CONTAINERDAMAGE_POS_NM")
                    .HasComment("名称");

                entity.Property(e => e.ContainerdamagePosShort)
                    .HasMaxLength(30)
                    .HasColumnName("CONTAINERDAMAGE_POS_SHORT")
                    .HasComment("略称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscContainersize>(entity =>
            {
                entity.HasKey(e => e.ContainersizeCd);

                entity.ToTable("CTSC_CONTAINERSIZE");

                entity.HasComment("コンテナサイズコード");

                entity.Property(e => e.ContainersizeCd)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINERSIZE_CD")
                    .IsFixedLength()
                    .HasComment("コンテナサイズコード");

                entity.Property(e => e.ContainersizeNm)
                    .HasMaxLength(25)
                    .HasColumnName("CONTAINERSIZE_NM")
                    .HasComment("名称");

                entity.Property(e => e.Length)
                    .HasMaxLength(4)
                    .HasColumnName("LENGTH")
                    .HasDefaultValueSql("('0000')")
                    .IsFixedLength()
                    .HasComment("LENGTH");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VpBackgroundRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("VP_BACKGROUND_RGB")
                    .HasComment("VP背景RGB");

                entity.Property(e => e.VpFontRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("VP_FONT_RGB")
                    .HasDefaultValueSql("((16777215))")
                    .HasComment("VPフォントRGB");

                entity.Property(e => e.VpRegistry)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VP_REGISTRY")
                    .HasComment("VP登録状況");

                entity.Property(e => e.YpBackgroundRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_BACKGROUND_RGB")
                    .HasDefaultValueSql("((16777215))")
                    .HasComment("YP背景RGB");

                entity.Property(e => e.YpFontRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_FONT_RGB")
                    .HasComment("YPフォントRGB");

                entity.Property(e => e.YpRegistry)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("YP_REGISTRY")
                    .HasComment("YP登録状況");
            });

            modelBuilder.Entity<CtscContainertype>(entity =>
            {
                entity.HasKey(e => e.ContainertypeCd);

                entity.ToTable("CTSC_CONTAINERTYPE");

                entity.HasComment("コンテナタイプコード");

                entity.Property(e => e.ContainertypeCd)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINERTYPE_CD")
                    .IsFixedLength()
                    .HasComment("コンテナタイプコード");

                entity.Property(e => e.ContainertypeNm)
                    .HasMaxLength(120)
                    .HasColumnName("CONTAINERTYPE_NM")
                    .HasComment("名称");

                entity.Property(e => e.Height)
                    .HasMaxLength(4)
                    .HasColumnName("HEIGHT")
                    .HasDefaultValueSql("('0000')")
                    .IsFixedLength()
                    .HasComment("HEIGHT");

                entity.Property(e => e.KindCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("KIND_CD")
                    .HasComment("種別(CTSC_VAN_TYPE.CODEと一致)");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VpBackgroundRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("VP_BACKGROUND_RGB")
                    .HasComment("VP背景RGB");

                entity.Property(e => e.VpFontRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("VP_FONT_RGB")
                    .HasDefaultValueSql("((16777215))")
                    .HasComment("VPフォントRGB");

                entity.Property(e => e.VpRegistry)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VP_REGISTRY")
                    .HasComment("VP登録状況");

                entity.Property(e => e.Wide)
                    .HasMaxLength(4)
                    .HasColumnName("WIDE")
                    .HasDefaultValueSql("('0000')")
                    .IsFixedLength()
                    .HasComment("WIDE");

                entity.Property(e => e.YpBackgroundRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_BACKGROUND_RGB")
                    .HasDefaultValueSql("((16777215))")
                    .HasComment("YP背景RGB");

                entity.Property(e => e.YpFontRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_FONT_RGB")
                    .HasComment("YPフォントRGB");

                entity.Property(e => e.YpRegistry)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("YP_REGISTRY")
                    .HasComment("YP登録状況");
            });

            modelBuilder.Entity<CtscContainertypeBackup>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CTSC_CONTAINERTYPE_BACKUP");

                entity.Property(e => e.ContainertypeCd)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINERTYPE_CD")
                    .IsFixedLength();

                entity.Property(e => e.ContainertypeNm)
                    .HasMaxLength(120)
                    .HasColumnName("CONTAINERTYPE_NM");

                entity.Property(e => e.Height)
                    .HasMaxLength(4)
                    .HasColumnName("HEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VpBackgroundRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("VP_BACKGROUND_RGB");

                entity.Property(e => e.VpFontRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("VP_FONT_RGB");

                entity.Property(e => e.VpRegistry)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VP_REGISTRY");

                entity.Property(e => e.Wide)
                    .HasMaxLength(4)
                    .HasColumnName("WIDE")
                    .IsFixedLength();

                entity.Property(e => e.YpBackgroundRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_BACKGROUND_RGB");

                entity.Property(e => e.YpFontRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_FONT_RGB");

                entity.Property(e => e.YpRegistry)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("YP_REGISTRY");
            });

            modelBuilder.Entity<CtscDiflg>(entity =>
            {
                entity.HasKey(e => e.Diflg);

                entity.ToTable("CTSC_DIFLG");

                entity.HasComment("確保方向情報");

                entity.Property(e => e.Diflg)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("DIFLG")
                    .HasComment("確保方向フラグ");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.DiflgNm)
                    .HasMaxLength(16)
                    .HasColumnName("DIFLG_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("確保方向名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DB更新日付");
            });

            modelBuilder.Entity<CtscDispatchMode>(entity =>
            {
                entity.HasKey(e => e.ModeCode);

                entity.ToTable("CTSC_DISPATCH_MODE");

                entity.HasComment("配車モード コードマスタ");

                entity.Property(e => e.ModeCode)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("MODE_CODE")
                    .HasComment("配車モードコード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.ModeName)
                    .HasMaxLength(20)
                    .HasColumnName("MODE_NAME")
                    .HasComment("配車モード名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DBの更新日時");
            });

            modelBuilder.Entity<CtscDist>(entity =>
            {
                entity.HasKey(e => e.DistCd);

                entity.ToTable("CTSC_DIST");

                entity.HasComment("DISTコード");

                entity.Property(e => e.DistCd)
                    .HasMaxLength(3)
                    .HasColumnName("DIST_CD")
                    .IsFixedLength()
                    .HasComment("DISTコード");

                entity.Property(e => e.Comments)
                    .HasMaxLength(50)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.DistNm)
                    .HasMaxLength(50)
                    .HasColumnName("DIST_NM")
                    .HasComment("名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscDsLdKind>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_DS_LD_KIND");

                entity.HasComment("揚げ・積み種別コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("揚げ・積み種別コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("揚げ・積み種別名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscErrcd>(entity =>
            {
                entity.HasKey(e => e.ErrCd);

                entity.ToTable("CTSC_ERRCD");

                entity.HasComment("エラーメッセージ管理");

                entity.Property(e => e.ErrCd)
                    .HasMaxLength(7)
                    .HasColumnName("ERR_CD")
                    .IsFixedLength()
                    .HasComment("エラーコード");

                entity.Property(e => e.Cause)
                    .HasMaxLength(2000)
                    .HasColumnName("CAUSE")
                    .HasComment("エラー原因");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.ErrMsg)
                    .HasMaxLength(2000)
                    .HasColumnName("ERR_MSG")
                    .HasComment("エラーメッセージ");

                entity.Property(e => e.Solition)
                    .HasMaxLength(2000)
                    .HasColumnName("SOLITION")
                    .HasComment("対処方法");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscFreightkind>(entity =>
            {
                entity.HasKey(e => e.FreightkindCd);

                entity.ToTable("CTSC_FREIGHTKIND");

                entity.HasComment("貨物種類コード");

                entity.Property(e => e.FreightkindCd)
                    .HasMaxLength(5)
                    .HasColumnName("FREIGHTKIND_CD")
                    .HasComment("貨物種類コード");

                entity.Property(e => e.FreightkindNm)
                    .HasMaxLength(50)
                    .HasColumnName("FREIGHTKIND_NM")
                    .HasComment("名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscFreightstatus>(entity =>
            {
                entity.HasKey(e => e.FreightstatusCd);

                entity.ToTable("CTSC_FREIGHTSTATUS");

                entity.HasComment("実入／空種別コード");

                entity.Property(e => e.FreightstatusCd)
                    .HasMaxLength(1)
                    .HasColumnName("FREIGHTSTATUS_CD")
                    .IsFixedLength()
                    .HasComment("実入／空種別コード");

                entity.Property(e => e.FreightstatusNm)
                    .HasMaxLength(10)
                    .HasColumnName("FREIGHTSTATUS_NM")
                    .HasComment("名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VpBackgroundRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("VP_BACKGROUND_RGB")
                    .HasComment("VP背景RGB");

                entity.Property(e => e.VpFontRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("VP_FONT_RGB")
                    .HasDefaultValueSql("((16777215))")
                    .HasComment("VPフォントRGB");

                entity.Property(e => e.VpRegistry)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VP_REGISTRY")
                    .HasComment("VP登録状況");

                entity.Property(e => e.YpBackgroundRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_BACKGROUND_RGB")
                    .HasDefaultValueSql("((16777215))")
                    .HasComment("YP背景RGB");

                entity.Property(e => e.YpFontRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_FONT_RGB")
                    .HasComment("YPフォントRGB");

                entity.Property(e => e.YpRegistry)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("YP_REGISTRY")
                    .HasComment("YP登録状況");
            });

            modelBuilder.Entity<CtscGantryCrane>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_GANTRY_CRANE");

                entity.HasComment("ガントリークレーンコード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("ガントリークレーンコード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.DispIndex)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("DISP_INDEX")
                    .HasDefaultValueSql("((0))")
                    .HasComment("表示順");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ガントリークレーン名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscGateStatus>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_GATE_STATUS");

                entity.HasComment("ゲート状態");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("ゲート状態コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲート状態名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscInOutDivide>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_IN_OUT_DIVIDE");

                entity.HasComment("INOUT区分コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("INOUT区分コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("INOUT区分名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscInOutSwitch>(entity =>
            {
                entity.HasKey(e => e.VanInoutSwitch);

                entity.ToTable("CTSC_IN_OUT_SWITCH");

                entity.HasComment("搬出入切り替え情報");

                entity.Property(e => e.VanInoutSwitch)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("VAN_INOUT_SWITCH")
                    .HasComment("搬出入切り替え");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DB更新日付");

                entity.Property(e => e.VanInoutSwitchNm)
                    .HasMaxLength(32)
                    .HasColumnName("VAN_INOUT_SWITCH_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("搬出入切り替え名称");
            });

            modelBuilder.Entity<CtscInoutpurpose>(entity =>
            {
                entity.HasKey(e => e.InoutpurposeCd);

                entity.ToTable("CTSC_INOUTPURPOSE");

                entity.HasComment("搬入目的コード");

                entity.Property(e => e.InoutpurposeCd)
                    .HasMaxLength(1)
                    .HasColumnName("INOUTPURPOSE_CD")
                    .IsFixedLength()
                    .HasComment("搬入目的コード");

                entity.Property(e => e.InoutpurposeNm)
                    .HasMaxLength(50)
                    .HasColumnName("INOUTPURPOSE_NM")
                    .HasComment("名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscIsoHeightCd>(entity =>
            {
                entity.HasKey(e => e.IsoHeightCd);

                entity.ToTable("CTSC_ISO_HEIGHT_CD");

                entity.Property(e => e.IsoHeightCd)
                    .HasMaxLength(1)
                    .HasColumnName("ISO_HEIGHT_CD")
                    .IsFixedLength()
                    .HasComment("ISOコード文字");

                entity.Property(e => e.ContainerHeight)
                    .HasColumnType("numeric(3, 2)")
                    .HasColumnName("CONTAINER_HEIGHT")
                    .HasComment("コンテナの高さ");

                entity.Property(e => e.ContainerWidth)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CONTAINER_WIDTH")
                    .HasComment("コンテナの幅(0 = 8.0ft, 1 = 8.0～8.2ft, 2 = 8.2ft～)");

                entity.Property(e => e.PriorityUsedFlag)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("PRIORITY_USED_FLAG")
                    .HasComment("優先使用フラグ");

                entity.Property(e => e.Remark)
                    .HasMaxLength(128)
                    .HasColumnName("REMARK")
                    .HasComment("備考");

                entity.Property(e => e.TosHeightCd)
                    .HasMaxLength(2)
                    .HasColumnName("TOS_HEIGHT_CD")
                    .HasDefaultValueSql("('86')")
                    .IsFixedLength()
                    .HasComment("TOSコード文字列");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscIsoSizeCd>(entity =>
            {
                entity.HasKey(e => e.IsoSizeCd);

                entity.ToTable("CTSC_ISO_SIZE_CD");

                entity.Property(e => e.IsoSizeCd)
                    .HasMaxLength(1)
                    .HasColumnName("ISO_SIZE_CD")
                    .IsFixedLength()
                    .HasComment("ISOコード文字");

                entity.Property(e => e.ContainerLength)
                    .HasColumnType("numeric(3, 1)")
                    .HasColumnName("CONTAINER_LENGTH")
                    .HasComment("コンテナサイズ");

                entity.Property(e => e.PriorityUsedFlag)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("PRIORITY_USED_FLAG")
                    .HasComment("優先使用フラグ");

                entity.Property(e => e.Remark)
                    .HasMaxLength(128)
                    .HasColumnName("REMARK")
                    .HasComment("備考");

                entity.Property(e => e.SlotOverflow)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("SLOT_OVERFLOW")
                    .HasComment("占有スロット");

                entity.Property(e => e.TosSizeCd)
                    .HasMaxLength(2)
                    .HasColumnName("TOS_SIZE_CD")
                    .HasDefaultValueSql("('20')")
                    .IsFixedLength()
                    .HasComment("TOSコード文字列");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<CtscIsoTypeCd>(entity =>
            {
                entity.HasKey(e => e.IsoTypeCd);

                entity.ToTable("CTSC_ISO_TYPE_CD");

                entity.HasComment("ISOコンテナタイプコード");

                entity.Property(e => e.IsoTypeCd)
                    .HasMaxLength(2)
                    .HasColumnName("ISO_TYPE_CD")
                    .IsFixedLength()
                    .HasComment("ISOコード文字列");

                entity.Property(e => e.Characteristics)
                    .HasMaxLength(128)
                    .HasColumnName("CHARACTERISTICS")
                    .HasComment("特徴");

                entity.Property(e => e.PriorityUsedFlag)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("PRIORITY_USED_FLAG")
                    .HasComment("優先使用フラグ");

                entity.Property(e => e.Remark)
                    .HasMaxLength(128)
                    .HasColumnName("REMARK")
                    .HasComment("備考");

                entity.Property(e => e.TosTypeCd)
                    .HasMaxLength(4)
                    .HasColumnName("TOS_TYPE_CD")
                    .HasDefaultValueSql("('DD')")
                    .IsFixedLength()
                    .HasComment("TOSコード文字列");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscLockunlock>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_LOCKUNLOCK");

                entity.HasComment("LOCK/UNLOCKコード");

                entity.Property(e => e.Code)
                    .HasMaxLength(2)
                    .HasColumnName("CODE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOCK/UNLOCKコード");

                entity.Property(e => e.Name)
                    .HasMaxLength(6)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOCK/UNLOCK略称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscMaterial>(entity =>
            {
                entity.HasKey(e => e.MaterialCd);

                entity.ToTable("CTSC_MATERIAL");

                entity.HasComment("マテリアルコード");

                entity.Property(e => e.MaterialCd)
                    .HasMaxLength(1)
                    .HasColumnName("MATERIAL_CD")
                    .IsFixedLength()
                    .HasComment("マテリアルコード");

                entity.Property(e => e.MaterialNm)
                    .HasMaxLength(8)
                    .HasColumnName("MATERIAL_NM")
                    .HasComment("名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscOperationType>(entity =>
            {
                entity.HasKey(e => e.OperationType);

                entity.ToTable("CTSC_OPERATION_TYPE");

                entity.HasComment("作業予定操作タイプマスタ");

                entity.Property(e => e.OperationType)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("OPERATION_TYPE")
                    .HasComment("操作タイプ");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.OperationTypeName)
                    .HasMaxLength(128)
                    .HasColumnName("OPERATION_TYPE_NAME")
                    .HasDefaultValueSql("(' ')")
                    .HasComment("操作タイプ名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DBの更新日時");
            });

            modelBuilder.Entity<CtscOperationkind>(entity =>
            {
                entity.HasKey(e => new { e.OperationkindCd, e.DischargeCd });

                entity.ToTable("CTSC_OPERATIONKIND");

                entity.HasComment("作業種別コード");

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .HasColumnName("OPERATIONKIND_CD")
                    .IsFixedLength()
                    .HasComment("作業種別コード");

                entity.Property(e => e.DischargeCd)
                    .HasMaxLength(2)
                    .HasColumnName("DISCHARGE_CD")
                    .IsFixedLength()
                    .HasComment("本船揚積識別コード");

                entity.Property(e => e.OperationkindNm)
                    .HasMaxLength(30)
                    .HasColumnName("OPERATIONKIND_NM")
                    .HasComment("名称");

                entity.Property(e => e.PrivateCd)
                    .HasMaxLength(3)
                    .HasColumnName("PRIVATE_CD")
                    .IsFixedLength()
                    .HasComment("プライベート作業種別");

                entity.Property(e => e.RchkPrivateCd)
                    .HasMaxLength(2)
                    .HasColumnName("RCHK_PRIVATE_CD")
                    .IsFixedLength()
                    .HasComment("リーファ作業種別");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("略称");
            });

            modelBuilder.Entity<CtscOperatorKind>(entity =>
            {
                entity.HasKey(e => e.OperatorKind);

                entity.ToTable("CTSC_OPERATOR_KIND");

                entity.HasComment("オペレータ区分情報");

                entity.Property(e => e.OperatorKind)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("OPERATOR_KIND")
                    .HasComment("オペレータ区分");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.OperatorKindNm)
                    .HasMaxLength(4)
                    .HasColumnName("OPERATOR_KIND_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("OPERATOR");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscPattern>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_PATTERN");

                entity.HasComment("パターンコード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("パターンコード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("パターン名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscPotLastUse>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_POT_LAST_USE");

                entity.HasComment("POT前回使用色コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("POT前回使用色コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("POT前回使用色名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscProcessingKind>(entity =>
            {
                entity.HasKey(e => e.ProcessingKindCd);

                entity.ToTable("CTSC_PROCESSING_KIND");

                entity.HasComment("処理種別情報");

                entity.Property(e => e.ProcessingKindCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("PROCESSING_KIND_CD")
                    .HasComment("処理種別コード");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.ProcessingKindNm)
                    .HasMaxLength(32)
                    .HasColumnName("PROCESSING_KIND_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("処理種別コード名");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DB更新日付");
            });

            modelBuilder.Entity<CtscReplaceInfo>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_REPLACE_INFO");

                entity.HasComment("積替えエリア設定情報");

                entity.Property(e => e.Code)
                    .HasMaxLength(15)
                    .HasColumnName("CODE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("積替えエリア色情報コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.GroupId)
                    .HasMaxLength(15)
                    .HasColumnName("GROUP_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("積替えエリア色情報グループ");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("積替えエリア色情報名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.UpperLimit)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("UPPER_LIMIT")
                    .HasComment("上限値");
            });

            modelBuilder.Entity<CtscRestrainBayClass>(entity =>
            {
                entity.HasKey(e => e.RestrainBayClass);

                entity.ToTable("CTSC_RESTRAIN_BAY_CLASS");

                entity.HasComment("アロケーションエリア確保制限内容情報");

                entity.Property(e => e.RestrainBayClass)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("RESTRAIN_BAY_CLASS")
                    .HasComment("確保禁止内容");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.RestrainBayClassNm)
                    .HasMaxLength(16)
                    .HasColumnName("RESTRAIN_BAY_CLASS_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("確保禁止内容名");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscRestricted>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_RESTRICTED");

                entity.HasComment("受付制限区域表示色コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("受付制限区域表示色コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("受付制限区域表示色名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscStackDist>(entity =>
            {
                entity.HasKey(e => e.StackDistCd);

                entity.ToTable("CTSC_STACK_DIST");

                entity.HasComment("蔵置識別情報");

                entity.Property(e => e.StackDistCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STACK_DIST_CD")
                    .HasComment("蔵置種別");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.StackDistNm)
                    .HasMaxLength(32)
                    .HasColumnName("STACK_DIST_NM")
                    .HasComment("蔵置種別名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscStockCd>(entity =>
            {
                entity.HasKey(e => e.StockCd);

                entity.ToTable("CTSC_STOCK_CD");

                entity.HasComment("在庫フラグ情報");

                entity.Property(e => e.StockCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("STOCK_CD")
                    .HasComment("在庫フラグ");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.StockCdNm)
                    .HasMaxLength(16)
                    .HasColumnName("STOCK_CD_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("在庫フラグ名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscStorageCapacity>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_STORAGE_CAPACITY");

                entity.HasComment("蔵置可能数コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("蔵置可能数コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("蔵置可能数名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscStorageCount>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_STORAGE_COUNT");

                entity.HasComment("蔵置数コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("蔵置数コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("蔵置数名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscStorageInfo>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_STORAGE_INFO");

                entity.HasComment("蔵置情報コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("蔵置情報コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("蔵置情報名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscStorageRegulateCount>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_STORAGE_REGULATE_COUNT");

                entity.HasComment("蔵置規制段数コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("蔵置規制段数コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("蔵置規制段数名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscStorageattribute>(entity =>
            {
                entity.HasKey(e => e.StorageattributeCd);

                entity.ToTable("CTSC_STORAGEATTRIBUTE");

                entity.HasComment("蔵置属性コード");

                entity.Property(e => e.StorageattributeCd)
                    .HasMaxLength(1)
                    .HasColumnName("STORAGEATTRIBUTE_CD")
                    .IsFixedLength()
                    .HasComment("蔵置属性コード");

                entity.Property(e => e.StorageattributeNm)
                    .HasMaxLength(45)
                    .HasColumnName("STORAGEATTRIBUTE_NM")
                    .HasComment("名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.YpBackgroundRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_BACKGROUND_RGB")
                    .HasDefaultValueSql("((16777215))")
                    .HasComment("YP背景RGB");

                entity.Property(e => e.YpFontRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_FONT_RGB")
                    .HasComment("YPフォントRGB");

                entity.Property(e => e.YpRegistry)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("YP_REGISTRY")
                    .HasComment("YP登録状況");
            });

            modelBuilder.Entity<CtscStoragestatus>(entity =>
            {
                entity.HasKey(e => e.StoragestatusCd);

                entity.ToTable("CTSC_STORAGESTATUS");

                entity.HasComment("蔵置ステータスコード");

                entity.Property(e => e.StoragestatusCd)
                    .HasMaxLength(2)
                    .HasColumnName("STORAGESTATUS_CD")
                    .IsFixedLength()
                    .HasComment("蔵置ステータスコード");

                entity.Property(e => e.StoragestatusNm)
                    .HasMaxLength(25)
                    .HasColumnName("STORAGESTATUS_NM")
                    .HasComment("名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.YpBackgroundRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_BACKGROUND_RGB")
                    .HasDefaultValueSql("((16777215))")
                    .HasComment("YP背景RGB");

                entity.Property(e => e.YpFontRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_FONT_RGB")
                    .HasComment("YPフォントRGB");

                entity.Property(e => e.YpRegistry)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("YP_REGISTRY")
                    .HasComment("YP登録状況");
            });

            modelBuilder.Entity<CtscTerminalkind>(entity =>
            {
                entity.HasKey(e => e.TerminalkindCd);

                entity.ToTable("CTSC_TERMINALKIND");

                entity.HasComment("端末種別コード");

                entity.Property(e => e.TerminalkindCd)
                    .HasMaxLength(2)
                    .HasColumnName("TERMINALKIND_CD")
                    .IsFixedLength()
                    .HasComment("端末種別コード");

                entity.Property(e => e.TerminalkindNm)
                    .HasMaxLength(50)
                    .HasColumnName("TERMINALKIND_NM")
                    .HasComment("名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscTierCount>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_TIER_COUNT");

                entity.HasComment("段数コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("段数コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("段数名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscTransship>(entity =>
            {
                entity.HasKey(e => e.TranshipClassId);

                entity.ToTable("CTSC_TRANSSHIP");

                entity.HasComment("トランシップ区分コード");

                entity.Property(e => e.TranshipClassId)
                    .HasMaxLength(1)
                    .HasColumnName("TRANSHIP_CLASS_ID")
                    .IsFixedLength()
                    .HasComment("トランシップ区分コード");

                entity.Property(e => e.TranshipClassNm)
                    .HasMaxLength(6)
                    .HasColumnName("TRANSHIP_CLASS_NM")
                    .HasComment("名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscUnioncode>(entity =>
            {
                entity.HasKey(e => new { e.UniClass, e.UniCd });

                entity.ToTable("CTSC_UNIONCODES");

                entity.HasComment("共通コード情報");

                entity.Property(e => e.UniClass)
                    .HasMaxLength(10)
                    .HasColumnName("UNI_CLASS")
                    .IsFixedLength()
                    .HasComment("使用区分");

                entity.Property(e => e.UniCd)
                    .HasMaxLength(20)
                    .HasColumnName("UNI_CD")
                    .IsFixedLength()
                    .HasComment("コード");

                entity.Property(e => e.Element1)
                    .HasMaxLength(50)
                    .HasColumnName("ELEMENT1")
                    .IsFixedLength()
                    .HasComment("要素１");

                entity.Property(e => e.Element2)
                    .HasMaxLength(50)
                    .HasColumnName("ELEMENT2")
                    .IsFixedLength()
                    .HasComment("要素２");

                entity.Property(e => e.UniNm)
                    .HasMaxLength(50)
                    .HasColumnName("UNI_NM")
                    .IsFixedLength()
                    .HasComment("名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscUseClass>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_USE_CLASS");

                entity.HasComment("エリア使用区分コードマスター");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("エリア使用区分コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(20)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .HasComment("エリア使用区分名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.VehicleName)
                    .HasMaxLength(20)
                    .HasColumnName("VEHICLE_NAME")
                    .HasDefaultValueSql("(' ')")
                    .HasComment("エリア担当車両名称");

                entity.Property(e => e.VehicleShortName)
                    .HasMaxLength(3)
                    .HasColumnName("VEHICLE_SHORT_NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("エリア担当車両略称");
            });

            modelBuilder.Entity<CtscVanHeight>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_VAN_HEIGHT");

                entity.HasComment("VAN高さコード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("VAN高さコード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("VAN高さ名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscVanNormal>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_VAN_NORMAL");

                entity.HasComment("VAN通常コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("VAN通常コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("VAN通常名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.ShowFlag)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("SHOW_FLAG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("表示区分（1：VANPOOLMAPの入山/出山/共通山の凡例に表示する）");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscVanType>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_VAN_TYPE");

                entity.HasComment("VANタイプコード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("VANタイプコード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("VANタイプ名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscVehicleKindNm>(entity =>
            {
                entity.HasKey(e => new { e.VehicleKindNm, e.VehicleKindCd })
                    .HasName("PK_VEHICLE_KIND_NM");

                entity.ToTable("CTSC_VEHICLE_KIND_NM");

                entity.HasComment("端末種別名称");

                entity.Property(e => e.VehicleKindNm)
                    .HasMaxLength(20)
                    .HasColumnName("VEHICLE_KIND_NM")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength()
                    .HasComment("端末種別名");

                entity.Property(e => e.VehicleKindCd)
                    .HasMaxLength(2)
                    .HasColumnName("VEHICLE_KIND_CD")
                    .IsFixedLength()
                    .HasComment("端末種別コード");

                entity.Property(e => e.YpDispFlg)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("YP_DISP_FLG")
                    .HasComment("YPにて、0:表示しない/1:表示する");
            });

            modelBuilder.Entity<CtscVehicleStatus>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_VEHICLE_STATUS");

                entity.HasComment("車輌ステータスコード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("車輌ステータスコード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車輌ステータス名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscVehicleUser>(entity =>
            {
                entity.HasKey(e => e.UserFlg)
                    .HasName("PK_VEHICLE_USER");

                entity.ToTable("CTSC_VEHICLE_USER");

                entity.HasComment("端末利用者コード");

                entity.Property(e => e.UserFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("USER_FLG")
                    .HasComment("端末利用者コード");

                entity.Property(e => e.UserNm)
                    .HasMaxLength(8)
                    .HasColumnName("USER_NM")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength()
                    .HasComment("端末利用者名（2014年02月時点では、RCのみ適用）");
            });

            modelBuilder.Entity<CtscVehiclekind>(entity =>
            {
                entity.HasKey(e => e.VehiclekindCd);

                entity.ToTable("CTSC_VEHICLEKIND");

                entity.HasComment("車輌種別コード");

                entity.Property(e => e.VehiclekindCd)
                    .HasMaxLength(2)
                    .HasColumnName("VEHICLEKIND_CD")
                    .IsFixedLength()
                    .HasComment("車輌種別コード");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VehiclekindNm)
                    .HasMaxLength(50)
                    .HasColumnName("VEHICLEKIND_NM")
                    .HasComment("名称");

                entity.Property(e => e.VpBackgroundRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("VP_BACKGROUND_RGB")
                    .HasComment("VP背景RGB");

                entity.Property(e => e.VpFontRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("VP_FONT_RGB")
                    .HasDefaultValueSql("((16777215))")
                    .HasComment("VPフォントRGB");

                entity.Property(e => e.VpRegistry)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VP_REGISTRY")
                    .HasComment("VP登録状況");

                entity.Property(e => e.YpBackgroundRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_BACKGROUND_RGB")
                    .HasDefaultValueSql("((16777215))")
                    .HasComment("YP背景RGB");

                entity.Property(e => e.YpFontRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_FONT_RGB")
                    .HasComment("YPフォントRGB");

                entity.Property(e => e.YpRegistry)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("YP_REGISTRY")
                    .HasComment("YP登録状況");
            });

            modelBuilder.Entity<CtscVehiclestatus1>(entity =>
            {
                entity.HasKey(e => e.VehiclestatusCd);

                entity.ToTable("CTSC_VEHICLESTATUS");

                entity.HasComment("車輌状態コード");

                entity.Property(e => e.VehiclestatusCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("VEHICLESTATUS_CD")
                    .HasDefaultValueSql("('00')")
                    .HasComment("車輌状態コード");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VehiclestatusNm)
                    .HasMaxLength(50)
                    .HasColumnName("VEHICLESTATUS_NM")
                    .HasComment("名称");
            });

            modelBuilder.Entity<CtscVesselDiflg>(entity =>
            {
                entity.HasKey(e => e.VesselDiflg);

                entity.ToTable("CTSC_VESSEL_DIFLG");

                entity.HasComment("本船確保方向情報");

                entity.Property(e => e.VesselDiflg)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("VESSEL_DIFLG")
                    .HasComment("本船確保方向フラグ");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VesselDiflgNm)
                    .HasMaxLength(16)
                    .HasColumnName("VESSEL_DIFLG_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船確保方向フラグ名");
            });

            modelBuilder.Entity<CtscVesselDsArea>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_VESSEL_DS_AREA");

                entity.HasComment("本船揚げエリア表示色コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("本船揚げエリア表示色コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船揚げエリア表示色名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscVesselSettingDivide>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_VESSEL_SETTING_DIVIDE");

                entity.HasComment("本船設定区分コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("本船設定区分コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船設定区分名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscVesselTaskKind>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_VESSEL_TASK_KIND");

                entity.HasComment("本船他作業種別");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("本船他作業種別コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船他作業種別名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscVesselWork>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_VESSEL_WORK");

                entity.HasComment("入港予定の本船色情報コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("入港予定の本船色情報コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("入港予定の本船色情報名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscVesselWorkSt>(entity =>
            {
                entity.HasKey(e => e.VesselPlanSts);

                entity.ToTable("CTSC_VESSEL_WORK_STS");

                entity.HasComment("本船プランステータス");

                entity.Property(e => e.VesselPlanSts)
                    .HasMaxLength(1)
                    .HasColumnName("VESSEL_PLAN_STS")
                    .IsFixedLength();

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.VesselPlanStsNm)
                    .HasMaxLength(32)
                    .HasColumnName("VESSEL_PLAN_STS_NM")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CtscWeightRank>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_WEIGHT_RANK");

                entity.HasComment("重量ランクコードテーブル");

                entity.Property(e => e.Code)
                    .HasMaxLength(2)
                    .HasColumnName("CODE")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("重量ランクコード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("重量ランク名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscWorkArea>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_WORK_AREA");

                entity.HasComment("車輌作業範囲コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("車輌作業範囲コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車輌作業範囲名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscWorkStatus>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_WORK_STATUS");

                entity.HasComment("作業ステータスコード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("作業ステータスコード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業ステータス名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscWorkVehicle>(entity =>
            {
                entity.HasKey(e => e.WorkVehicleCd);

                entity.ToTable("CTSC_WORK_VEHICLE");

                entity.HasComment("作業該当車輌情報");

                entity.Property(e => e.WorkVehicleCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WORK_VEHICLE_CD")
                    .HasComment("作業該当車輌");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.WorkVehicleNm)
                    .HasMaxLength(32)
                    .HasColumnName("WORK_VEHICLE_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業該当車輌名称");
            });

            modelBuilder.Entity<CtscYLane>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_Y_LANE");

                entity.HasComment("Yレーンコード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("Yレーンコード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("Yレーン名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtscYardAttribute>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.ToTable("CTSC_YARD_ATTRIBUTE");

                entity.HasComment("ヤード属性コード");

                entity.Property(e => e.Code)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CODE")
                    .HasComment("ヤード属性コード");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasComment("背景色");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("前景色");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ヤード属性名称");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(50)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtsmAaControl>(entity =>
            {
                entity.HasKey(e => e.OperatorVesselId);

                entity.ToTable("CTSM_AA_CONTROL");

                entity.HasComment("蔵置パターン設定");

                entity.Property(e => e.OperatorVesselId)
                    .HasMaxLength(4)
                    .HasColumnName("OPERATOR_VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("営業所/本船ID");

                entity.Property(e => e.AutomaticArea)
                    .HasMaxLength(1)
                    .HasColumnName("AUTOMATIC_AREA")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("エリア確保条件");

                entity.Property(e => e.CargoCondition)
                    .HasMaxLength(50)
                    .HasColumnName("CARGO_CONDITION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("貨物種類");

                entity.Property(e => e.RowShift)
                    .HasMaxLength(1)
                    .HasColumnName("ROW_SHIFT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ROWシフト発行条件");

                entity.Property(e => e.TypeCondition)
                    .HasMaxLength(50)
                    .HasColumnName("TYPE_CONDITION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("蔵置コンテナのコンテナサイズコード");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtsmAaEnv>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CTSM_AA_ENV");

                entity.HasComment("AA環境設定テーブル");

                entity.Property(e => e.WashInDelayIssueTime)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("WASH_IN_DELAY_ISSUE_TIME")
                    .HasDefaultValueSql("((0))")
                    .HasComment("水洗い場行き搬入コンテナの作業指示発行遅延時間");
            });

            modelBuilder.Entity<CtsmAaPattern>(entity =>
            {
                entity.HasKey(e => new { e.OperatorVesselId, e.AreaSeqNo, e.RowNo, e.Tire, e.StackContainerSize });

                entity.ToTable("CTSM_AA_PATTERN");

                entity.HasComment("蔵置パターン設定");

                entity.Property(e => e.OperatorVesselId)
                    .HasMaxLength(4)
                    .HasColumnName("OPERATOR_VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("営業所/本船ID");

                entity.Property(e => e.AreaSeqNo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("AREA_SEQ_NO")
                    .HasComment("エリア確保順番");

                entity.Property(e => e.RowNo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("ROW_NO")
                    .HasComment("ROW_NO");

                entity.Property(e => e.Tire)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TIRE")
                    .HasComment("TIRE");

                entity.Property(e => e.StackContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("STACK_CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("蔵置コンテナのコンテナサイズコード");

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(3)
                    .HasColumnName("CARGO_TYPE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("混在貨物種類");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("実入／空種別コード");

                entity.Property(e => e.PatternSeqNo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("PATTERN_SEQ_NO")
                    .HasComment("重量ランクごとの蔵置順番");

                entity.Property(e => e.StackContainerHeight)
                    .HasMaxLength(4)
                    .HasColumnName("STACK_CONTAINER_HEIGHT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("蔵置コンテナの高さ");

                entity.Property(e => e.StackContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("STACK_CONTAINER_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("蔵置コンテナのタイプコード");

                entity.Property(e => e.UdOdId)
                    .HasMaxLength(2)
                    .HasColumnName("UD_OD_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("UD/OD");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.WeightClass)
                    .HasMaxLength(2)
                    .HasColumnName("WEIGHT_CLASS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("重量クラス");

                entity.Property(e => e.WeightRank)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("WEIGHT_RANK")
                    .HasComment("重量ランク");
            });

            modelBuilder.Entity<CtsmAllocateRestricted>(entity =>
            {
                entity.HasKey(e => new { e.RestrainBerthId, e.RestrainLane, e.RestrainBay });

                entity.ToTable("CTSM_ALLOCATE_RESTRICTED");

                entity.HasComment("アロケーションエリア確保制限情報");

                entity.Property(e => e.RestrainBerthId)
                    .HasMaxLength(5)
                    .HasColumnName("RESTRAIN_BERTH_ID")
                    .IsFixedLength()
                    .HasComment("確保制限バースＩＤ");

                entity.Property(e => e.RestrainLane)
                    .HasMaxLength(1)
                    .HasColumnName("RESTRAIN_LANE")
                    .IsFixedLength()
                    .HasComment("確保制限ヤードレーン");

                entity.Property(e => e.RestrainBay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("RESTRAIN_BAY")
                    .HasComment("確保禁止ベイ");

                entity.Property(e => e.RestrainBayClass)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("RESTRAIN_BAY_CLASS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("確保禁止内容");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<CtsmBerth>(entity =>
            {
                entity.HasKey(e => e.BerthId);

                entity.ToTable("CTSM_BERTH");

                entity.HasComment("バースマスタ");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.BerthDepth)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("BERTH_DEPTH")
                    .HasComment("バース奥行き");

                entity.Property(e => e.BerthNm)
                    .HasMaxLength(20)
                    .HasColumnName("BERTH_NM")
                    .HasComment("名称");

                entity.Property(e => e.BerthWidth)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("BERTH_WIDTH")
                    .HasComment("バース幅");

                entity.Property(e => e.BitInterval)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("BIT_INTERVAL")
                    .HasComment("ビット間隔");

                entity.Property(e => e.BitNoFrom)
                    .HasMaxLength(5)
                    .HasColumnName("BIT_NO_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ビット番号 FROM");

                entity.Property(e => e.BitNoTo)
                    .HasMaxLength(5)
                    .HasColumnName("BIT_NO_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ビット番号 TO");

                entity.Property(e => e.DirectionOfBit)
                    .HasMaxLength(1)
                    .HasColumnName("DIRECTION_OF_BIT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ビット採番向き");

                entity.Property(e => e.NumberOfBit)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("NUMBER_OF_BIT")
                    .HasComment("ビット数");

                entity.Property(e => e.NumberOfTerminalOperator)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("NUMBER_OF_TERMINAL_OPERATOR")
                    .HasComment("ターミナルオペレータ数");

                entity.Property(e => e.StartBitPosition)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("START_BIT_POSITION")
                    .HasComment("開始ビット位置");

                entity.Property(e => e.TerminaloperatorId)
                    .HasMaxLength(20)
                    .HasColumnName("TERMINALOPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ターミナルオペレータID");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtsmCrossLane>(entity =>
            {
                entity.HasKey(e => new { e.BerthId, e.CrossGpsBay });

                entity.ToTable("CTSM_CROSS_LANE");

                entity.HasComment("クロスレーン情報");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースＩＤ");

                entity.Property(e => e.CrossGpsBay)
                    .HasMaxLength(3)
                    .HasColumnName("CROSS_GPS_BAY")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("クロスレーンＧＰＳ出力値");

                entity.Property(e => e.AscLocationBayNo)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("ASC_LOCATION_BAY_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("昇順位置ベイ番号");

                entity.Property(e => e.AscLocationLane)
                    .HasMaxLength(1)
                    .HasColumnName("ASC_LOCATION_LANE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("昇順位置レーン");

                entity.Property(e => e.ConvDistance)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CONV_DISTANCE")
                    .HasDefaultValueSql("((0))")
                    .HasComment("クロスレーン換算距離補正");

                entity.Property(e => e.CrossPosition)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CROSS_POSITION")
                    .HasDefaultValueSql("((0))")
                    .HasComment("クロスレーン換算位置");

                entity.Property(e => e.DesLocationLane)
                    .HasMaxLength(1)
                    .HasColumnName("DES_LOCATION_LANE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("降順位置レーン");

                entity.Property(e => e.DesLocationNo)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("DES_LOCATION_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("降順位置ベイ番号");

                entity.Property(e => e.TcHorPassTime)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("TC_HOR_PASS_TIME")
                    .HasDefaultValueSql("((0))")
                    .HasComment("T/Cクロスレーン横移動補正");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.WallCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WALL_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("通行区分");
            });

            modelBuilder.Entity<CtsmDistcombination>(entity =>
            {
                entity.HasKey(e => new { e.Distgroup, e.Dist });

                entity.ToTable("CTSM_DISTCOMBINATION");

                entity.Property(e => e.Distgroup)
                    .HasMaxLength(3)
                    .HasColumnName("DISTGROUP")
                    .IsFixedLength();

                entity.Property(e => e.Dist)
                    .HasMaxLength(3)
                    .HasColumnName("DIST")
                    .IsFixedLength();

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<CtsmDistgroup>(entity =>
            {
                entity.HasKey(e => e.Distgroup);

                entity.ToTable("CTSM_DISTGROUP");

                entity.HasComment("DISTグループ");

                entity.Property(e => e.Distgroup)
                    .HasMaxLength(3)
                    .HasColumnName("DISTGROUP")
                    .IsFixedLength()
                    .HasComment("DISTグループ");

                entity.Property(e => e.Comments)
                    .HasMaxLength(50)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.DistgroupNm)
                    .HasMaxLength(50)
                    .HasColumnName("DISTGROUP_NM")
                    .HasComment("グループ名");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtsmDsStackingLaneorder>(entity =>
            {
                entity.HasKey(e => new { e.DispBerthId, e.Lane });

                entity.ToTable("CTSM_DS_STACKING_LANEORDER");

                entity.HasComment("揚げスタッキングレーン表示順管理");

                entity.Property(e => e.DispBerthId)
                    .HasMaxLength(5)
                    .HasColumnName("DISP_BERTH_ID")
                    .IsFixedLength()
                    .HasComment("表示バースID");

                entity.Property(e => e.Lane)
                    .HasMaxLength(3)
                    .HasColumnName("LANE")
                    .IsFixedLength()
                    .HasComment("レーン");

                entity.Property(e => e.BerthOrderNo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BERTH_ORDER_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("表示バースIDの表示順序");

                entity.Property(e => e.LaneOrderNo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("LANE_ORDER_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("LANEの表示順序");

                entity.Property(e => e.RealBerthId)
                    .HasMaxLength(5)
                    .HasColumnName("REAL_BERTH_ID")
                    .IsFixedLength()
                    .HasComment("リアルバースID（指定なしの場合、他で指定しているもの以外をリアルバースを示す");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtsmIssuecomment>(entity =>
            {
                entity.HasKey(e => e.CommentId);

                entity.ToTable("CTSM_ISSUECOMMENT");

                entity.HasComment("作業命令コメント");

                entity.Property(e => e.CommentId)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("COMMENT_ID")
                    .HasComment("画面並び順");

                entity.Property(e => e.Comments)
                    .HasMaxLength(255)
                    .HasColumnName("COMMENTS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コメント");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.UserId)
                    .HasMaxLength(5)
                    .HasColumnName("USER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("登録ユーザID");
            });

            modelBuilder.Entity<CtsmLane>(entity =>
            {
                entity.HasKey(e => new { e.BerthId, e.TerminalOperatorId, e.Lane, e.Block });

                entity.ToTable("CTSM_LANE");

                entity.HasComment("レーン管理");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength()
                    .HasComment("BERTH_ID");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .IsFixedLength()
                    .HasComment("TERMINAL_OPERATOR_ID");

                entity.Property(e => e.Lane)
                    .HasMaxLength(3)
                    .HasColumnName("LANE")
                    .IsFixedLength()
                    .HasComment("LANE");

                entity.Property(e => e.Block)
                    .HasMaxLength(1)
                    .HasColumnName("BLOCK")
                    .IsFixedLength()
                    .HasComment("BLOCK");

                entity.Property(e => e.BayFrom)
                    .HasMaxLength(2)
                    .HasColumnName("BAY_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("BAY FROM");

                entity.Property(e => e.BayTo)
                    .HasMaxLength(2)
                    .HasColumnName("BAY_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("BAY TO");

                entity.Property(e => e.BlockKind)
                    .HasMaxLength(2)
                    .HasColumnName("BLOCK_KIND")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("BLOCK区分");

                entity.Property(e => e.BlockLeftedgeDistance)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("BLOCK_LEFTEDGE_DISTANCE")
                    .HasComment("BLOCK左端距離");

                entity.Property(e => e.BlockLength)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("BLOCK_LENGTH")
                    .HasComment("BLOCK長さ");

                entity.Property(e => e.BlockUpperendDistance)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("BLOCK_UPPEREND_DISTANCE")
                    .HasComment("BLOCK上端距離");

                entity.Property(e => e.BlockWidth)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("BLOCK_WIDTH")
                    .HasComment("BLOCK幅");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.DcBlock)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("DC_BLOCK")
                    .HasDefaultValueSql("((0))")
                    .HasComment("DC位置判断用ブロック情報");

                entity.Property(e => e.DispIndex)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("DISP_INDEX")
                    .HasComment("レーンブロックの表示順序");

                entity.Property(e => e.DispatchCarsPerm)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("DISPATCH_CARS_PERM")
                    .HasDefaultValueSql("((0))")
                    .HasComment("配車許可数");

                entity.Property(e => e.FirstBerthId)
                    .HasMaxLength(5)
                    .HasColumnName("FIRST_BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("FIRST BERTH ID");

                entity.Property(e => e.KouhaiFlg)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("KOUHAI_FLG")
                    .HasComment("後背地フラグ");

                entity.Property(e => e.LaneNm)
                    .HasMaxLength(10)
                    .HasColumnName("LANE_NM")
                    .HasComment("名称");

                entity.Property(e => e.RealBerthId)
                    .HasMaxLength(5)
                    .HasColumnName("REAL_BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("実際のBERTH_ID");

                entity.Property(e => e.SecondBerthId)
                    .HasMaxLength(5)
                    .HasColumnName("SECOND_BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("SECOND BERTH ID");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VessslDispatchCarsPerm)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("VESSSL_DISPATCH_CARS_PERM")
                    .HasDefaultValueSql("((0))")
                    .HasComment("本船配車許可数");
            });

            modelBuilder.Entity<CtsmLocation>(entity =>
            {
                entity.HasKey(e => new { e.BerthId, e.Lane, e.YardBlock, e.Bay });

                entity.ToTable("CTSM_LOCATION");

                entity.HasComment("ロケーション管理");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.Lane)
                    .HasMaxLength(2)
                    .HasColumnName("LANE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LANE");

                entity.Property(e => e.YardBlock)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("YARD_BLOCK")
                    .HasComment("BLOCK");

                entity.Property(e => e.Bay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BAY")
                    .HasComment("BAY");

                entity.Property(e => e.ApproachRampCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("APPROACH_RAMP_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車輌進入路");

                entity.Property(e => e.ApproachRampRowNo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("APPROACH_RAMP_ROW_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車両進入ROW№");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.ConvDistance)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("CONV_DISTANCE")
                    .HasComment("換算距離補正");

                entity.Property(e => e.DcBlock)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("DC_BLOCK")
                    .HasDefaultValueSql("((0))")
                    .HasComment("DC位置判断用ブロック情報");

                entity.Property(e => e.DeliveryArea)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("DELIVERY_AREA")
                    .HasDefaultValueSql("((0))")
                    .HasComment("作業範囲設定情報");

                entity.Property(e => e.HorBayConvFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("HOR_BAY_CONV_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("横方向仮想ＢＡＹ変換有無フラグ");

                entity.Property(e => e.HorBayNo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("HOR_BAY_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("横方向仮想ＢＡＹ");

                entity.Property(e => e.MaxRow)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("MAX_ROW")
                    .HasComment("MAX_ROW");

                entity.Property(e => e.MaxTire)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("MAX_TIRE")
                    .HasComment("MAX_TIRE");

                entity.Property(e => e.StackDistCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STACK_DIST_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("蔵置種別");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ターミナルオペレーターＩＤ");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.UseClass)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("USE_CLASS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("エリア使用区分");

                entity.Property(e => e.VerBayConvFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VER_BAY_CONV_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("縦方向仮想ＢＡＹ変換有無フラグ");

                entity.Property(e => e.VerBayNo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("VER_BAY_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("縦方向仮想ＢＡＹ");

                entity.Property(e => e.WorkVehicleCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WORK_VEHICLE_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("作業該当車輌");
            });

            modelBuilder.Entity<CtsmMap>(entity =>
            {
                entity.HasKey(e => e.MapId)
                    .HasName("PK_CTST_MAP_ITEM");

                entity.ToTable("CTSM_MAP");

                entity.HasComment("マップマスター管理用");

                entity.Property(e => e.MapId)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("MAP_ID")
                    .HasComment("マップのID");

                entity.Property(e => e.MapName)
                    .HasMaxLength(50)
                    .HasColumnName("MAP_NAME")
                    .HasDefaultValueSql("(' ')")
                    .HasComment("マップの名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<CtsmMapView>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CTSM_MAP_VIEW");

                entity.HasComment("マップ表示用マスターテーブル");

                entity.Property(e => e.BayInvertFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("BAY_INVERT_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("ベイが2つ毎に逆順になっている場合のフラグ。(例：通常 21,22,23,24 と並ぶ処を 22,21,24,23 と並ぶ場合）(0:通常の並び(default) 1:2ベイ毎に逆順)");

                entity.Property(e => e.BayMargin)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("BAY_MARGIN")
                    .HasDefaultValueSql("((0))")
                    .HasComment("ベイ間のマージン値。(Default:0) BlockView コントロール設定値に使用。");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.Block)
                    .HasMaxLength(1)
                    .HasColumnName("BLOCK")
                    .IsFixedLength()
                    .HasComment("ブロック番号");

                entity.Property(e => e.DispBayFrom)
                    .HasMaxLength(2)
                    .HasColumnName("DISP_BAY_FROM")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength()
                    .HasComment("表示用ブロックの FROM ベイ");

                entity.Property(e => e.DispBayTo)
                    .HasMaxLength(2)
                    .HasColumnName("DISP_BAY_TO")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength()
                    .HasComment("表示用ブロックの TO ベイ");

                entity.Property(e => e.DispBlock)
                    .HasMaxLength(2)
                    .HasColumnName("DISP_BLOCK")
                    .IsFixedLength()
                    .HasComment("表示用ブロック番号");

                entity.Property(e => e.DispBlockKind)
                    .HasMaxLength(2)
                    .HasColumnName("DISP_BLOCK_KIND")
                    .IsFixedLength();

                entity.Property(e => e.DispGroup)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("DISP_GROUP")
                    .HasDefaultValueSql("((1))")
                    .HasComment("レーンマップ表示上のグループ番号(1～)");

                entity.Property(e => e.LabelViewFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("LABEL_VIEW_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("ヤードマップで使用。レーン名称（\"A\"など）をどこに表示じするか、もしくはしないか。(0:無し(default) 1:左 2:右 3:上部 4:下部)");

                entity.Property(e => e.Lane)
                    .HasMaxLength(3)
                    .HasColumnName("LANE")
                    .IsFixedLength()
                    .HasComment("レーン名");

                entity.Property(e => e.LaneDirection)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("LANE_DIRECTION")
                    .HasDefaultValueSql("((0))")
                    .HasComment("レーンの番号振りはどの方向か。(0:左 -> 右(default) 1:右 -> 左 2:上 -> 下 3:下 -> 上)");

                entity.Property(e => e.LaneRotation)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("LANE_ROTATION")
                    .HasDefaultValueSql("((0))")
                    .HasComment("表示におけるレーンの回転方向（レーンマップで使用） 0:そのまま 1:右に 90 度回転 2:左に 90 度回転 3:180 度回転");

                entity.Property(e => e.RowDirection)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("ROW_DIRECTION")
                    .HasDefaultValueSql("((0))")
                    .HasComment("各レーンにおけるロウ番号の振りはどの方向か 0: 上 -> 下(default)(海側から昇順) 1: 下 -> 上(山側から昇順) 2: 左 -> 右(海を上に左側から昇順) 3: 右 -> 左(海を上に右側から昇順)");

                entity.Property(e => e.TurntableDistance)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("TURNTABLE_DISTANCE")
                    .HasDefaultValueSql("((0))")
                    .HasComment("ターンテーブルまでの距離(Default:0)");
            });

            modelBuilder.Entity<CtsmMenu>(entity =>
            {
                entity.HasKey(e => e.MenuId)
                    .HasName("PK_CTSM_MENU_GROUP");

                entity.ToTable("CTSM_MENU");

                entity.HasComment("メニュー情報を管理するテーブル");

                entity.Property(e => e.MenuId)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("MENU_ID")
                    .HasComment("メニューを一意に識別するためのID");

                entity.Property(e => e.CommandNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("COMMAND_NO")
                    .HasComment("コマンド");

                entity.Property(e => e.FormId)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("FORM_ID")
                    .HasDefaultValueSql("((0))")
                    .HasComment("画面ID");

                entity.Property(e => e.IconName)
                    .HasMaxLength(20)
                    .HasColumnName("ICON_NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("アイコンファイル名");

                entity.Property(e => e.MenuName)
                    .HasMaxLength(50)
                    .HasColumnName("MENU_NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("メニュー名称");

                entity.Property(e => e.MenuOrder)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("MENU_ORDER")
                    .HasComment("メニュー表示順序");

                entity.Property(e => e.ParentId)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("PARENT_ID")
                    .HasComment("親のメニューID トップレベルの場合は0");

                entity.Property(e => e.Permissions)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("PERMISSIONS")
                    .HasComment("メニュー実行権限");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtsmNode>(entity =>
            {
                entity.HasKey(e => e.NodeIndex);

                entity.ToTable("CTSM_NODE");

                entity.HasComment("DCの経路探索で使用するノードのマスター");

                entity.Property(e => e.NodeIndex)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("NODE_INDEX")
                    .HasComment("ノードを一意に識別するためのIndex");

                entity.Property(e => e.Bay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BAY")
                    .HasComment("ノードに紐付くベイ番号");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ノードに紐付くバースID");

                entity.Property(e => e.Block)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("BLOCK")
                    .HasComment("ノードに紐付くブロック番号");

                entity.Property(e => e.Lane)
                    .HasMaxLength(2)
                    .HasColumnName("LANE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ノードに紐付くレーン番号");

                entity.Property(e => e.NodeName)
                    .HasMaxLength(128)
                    .HasColumnName("NODE_NAME")
                    .HasComment("ノード名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtsmPlannerMessage>(entity =>
            {
                entity.HasKey(e => e.PlFormatClass);

                entity.ToTable("CTSM_PLANNER_MESSAGE");

                entity.HasComment("プランナー メッセージ雛形");

                entity.Property(e => e.PlFormatClass)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("PL_FORMAT_CLASS")
                    .HasComment("フォーマット タイプ");

                entity.Property(e => e.PlMessageClass)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("PL_MESSAGE_CLASS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("メッセージ種別");

                entity.Property(e => e.PlMessageFormat)
                    .HasMaxLength(192)
                    .HasColumnName("PL_MESSAGE_FORMAT")
                    .IsFixedLength()
                    .HasComment("メッセージ フォーマット");
            });

            modelBuilder.Entity<CtsmPodcombination>(entity =>
            {
                entity.HasKey(e => new { e.Line, e.VesselId, e.Podgroup, e.Pod });

                entity.ToTable("CTSM_PODCOMBINATION");

                entity.HasComment("POD色情報");

                entity.Property(e => e.Line)
                    .HasMaxLength(4)
                    .HasColumnName("LINE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LINE");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.Podgroup)
                    .HasMaxLength(5)
                    .HasColumnName("PODGROUP")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("代表POD");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("POD");

                entity.Property(e => e.BackgroundRgb1)
                    .HasMaxLength(8)
                    .HasColumnName("BACKGROUND_RGB1")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("代表POD色情報");

                entity.Property(e => e.BackgroundRgb2)
                    .HasMaxLength(8)
                    .HasColumnName("BACKGROUND_RGB2")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("POD色情報");

                entity.Property(e => e.FontRgb1)
                    .HasMaxLength(8)
                    .HasColumnName("FONT_RGB1")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("代表PODフォント情報");

                entity.Property(e => e.FontRgb2)
                    .HasMaxLength(8)
                    .HasColumnName("FONT_RGB2")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("PODフォント情報");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日付");
            });

            modelBuilder.Entity<CtsmPot>(entity =>
            {
                entity.HasKey(e => e.Pot);

                entity.ToTable("CTSM_POT");

                entity.Property(e => e.Pot)
                    .HasMaxLength(5)
                    .HasColumnName("POT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("POT名称");

                entity.Property(e => e.BackgroundRgb1)
                    .HasMaxLength(8)
                    .HasColumnName("BACKGROUND_RGB1")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength();

                entity.Property(e => e.PortCd5digit)
                    .HasMaxLength(5)
                    .HasColumnName("PORT_CD_5DIGIT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasMaxLength(8)
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CtsmSoft>(entity =>
            {
                entity.HasKey(e => e.AplId);

                entity.ToTable("CTSM_SOFT");

                entity.HasComment("ソフト管理");

                entity.Property(e => e.AplId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("APL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("アプリケーション ID");

                entity.Property(e => e.Abbreviation)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ABBREVIATION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("略称");

                entity.Property(e => e.ActivationPriority)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("ACTIVATION_PRIORITY")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("起動優先順序");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.DbHost)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("DB_HOST")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DB接続ホスト名");

                entity.Property(e => e.DbPassword)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("DB_PASSWORD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DB接続ユーザー パスワード");

                entity.Property(e => e.DbSvrname)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("DB_SVRNAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DB接続名");

                entity.Property(e => e.DbUser)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("DB_USER")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DB接続ユーザー名");

                entity.Property(e => e.DwHelthcheckCycle)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("DW_HELTHCHECK_CYCLE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("下りヘルスチェック周期");

                entity.Property(e => e.DwHelthcheckRetry)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("DW_HELTHCHECK_RETRY")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("下りヘルスチェックリトライ回数");

                entity.Property(e => e.DwHelthcheckSw)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("DW_HELTHCHECK_SW")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("下りヘルスチェック有無");

                entity.Property(e => e.DwHelthcheckTimeout)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("DW_HELTHCHECK_TIMEOUT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("下りヘルスチェックタイムアウト値");

                entity.Property(e => e.NumberOfLimit)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("NUMBER_OF_LIMIT")
                    .HasComment("起動制限数");

                entity.Property(e => e.PermitMaintenanceClass)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("PERMIT_MAINTENANCE_CLASS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("メンテナンス許可");

                entity.Property(e => e.SoftNm)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("SOFT_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("名称");

                entity.Property(e => e.UpHelthcheckCycle)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("UP_HELTHCHECK_CYCLE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("登りヘルスチェック周期");

                entity.Property(e => e.UpHelthcheckRetry)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("UP_HELTHCHECK_RETRY")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("登りヘルスチェックリトライ回数");

                entity.Property(e => e.UpHelthcheckSw)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("UP_HELTHCHECK_SW")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("登りヘルスチェック有無");

                entity.Property(e => e.UpHelthcheckTimeout)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("UP_HELTHCHECK_TIMEOUT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("登りヘルスチェックタイムアウト値");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.Version)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("VERSION")
                    .HasComment("バージョン");
            });

            modelBuilder.Entity<CtsmStackControl>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CTSM_STACK_CONTROL");

                entity.HasComment("蔵置制御情報");

                entity.Property(e => e.Commom20End)
                    .HasMaxLength(4)
                    .HasColumnName("COMMOM_20_END")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("20共用終了Row");

                entity.Property(e => e.Common20Start)
                    .HasMaxLength(4)
                    .HasColumnName("COMMON_20_START")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("20共用開始Row");

                entity.Property(e => e.Dg20End)
                    .HasMaxLength(4)
                    .HasColumnName("DG_20_END")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("20ＤＧ終了Row");

                entity.Property(e => e.Dg20Start)
                    .HasMaxLength(4)
                    .HasColumnName("DG_20_START")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("20ＤＧ開始Row");

                entity.Property(e => e.Exclusive40CommomEnd)
                    .HasMaxLength(4)
                    .HasColumnName("EXCLUSIVE_40_COMMOM_END")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("40専用ベイ共用終了Row");

                entity.Property(e => e.Exclusive40CommonStart)
                    .HasMaxLength(4)
                    .HasColumnName("EXCLUSIVE_40_COMMON_START")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("40専用ベイ共用開始Row");

                entity.Property(e => e.Exclusive40HeavyEnd)
                    .HasMaxLength(4)
                    .HasColumnName("EXCLUSIVE_40_HEAVY_END")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("40専用ベイ重量終了Row");

                entity.Property(e => e.Exclusive40HeavyStart)
                    .HasMaxLength(4)
                    .HasColumnName("EXCLUSIVE_40_HEAVY_START")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("40専用ベイ重量開始Row");

                entity.Property(e => e.Exclusive40LightEnd)
                    .HasMaxLength(4)
                    .HasColumnName("EXCLUSIVE_40_LIGHT_END")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("40専用ベイ軽量終了Row");

                entity.Property(e => e.Exclusive40LightStart)
                    .HasMaxLength(4)
                    .HasColumnName("EXCLUSIVE_40_LIGHT_START")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("40専用ベイ軽量開始Row");

                entity.Property(e => e.Heavy20End)
                    .HasMaxLength(4)
                    .HasColumnName("HEAVY_20_END")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("20重量終了Row");

                entity.Property(e => e.Heavy20Start)
                    .HasMaxLength(4)
                    .HasColumnName("HEAVY_20_START")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("20重量開始Row");

                entity.Property(e => e.Light20End)
                    .HasMaxLength(4)
                    .HasColumnName("LIGHT_20_END")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("20軽量終了Row");

                entity.Property(e => e.Light20Start)
                    .HasMaxLength(4)
                    .HasColumnName("LIGHT_20_START")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("20軽量開始Row");

                entity.Property(e => e.Mixture40CommomEnd)
                    .HasMaxLength(4)
                    .HasColumnName("MIXTURE_40_COMMOM_END")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("40混在ベイ共用終了Row");

                entity.Property(e => e.Mixture40CommonStart)
                    .HasMaxLength(4)
                    .HasColumnName("MIXTURE_40_COMMON_START")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("40混在ベイ共用開始Row");

                entity.Property(e => e.Mixture40HeavyEnd)
                    .HasMaxLength(4)
                    .HasColumnName("MIXTURE_40_HEAVY_END")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("40混在ベイDD終了Row");

                entity.Property(e => e.Mixture40HeavyStart)
                    .HasMaxLength(4)
                    .HasColumnName("MIXTURE_40_HEAVY_START")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("40混在ベイDD開始Row");

                entity.Property(e => e.Mixture40LightEnd)
                    .HasMaxLength(4)
                    .HasColumnName("MIXTURE_40_LIGHT_END")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("40混在ベイDH終了Row");

                entity.Property(e => e.Mixture40LightStart)
                    .HasMaxLength(4)
                    .HasColumnName("MIXTURE_40_LIGHT_START")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("40混在ベイDH開始Row");

                entity.Property(e => e.Standard20Weight)
                    .HasMaxLength(4)
                    .HasColumnName("STANDARD_20_WEIGHT")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("20重量判断基準");

                entity.Property(e => e.Standard40Weight)
                    .HasMaxLength(4)
                    .HasColumnName("STANDARD_40_WEIGHT")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("40重量判断基準");

                entity.Property(e => e.Ud20Class)
                    .HasMaxLength(4)
                    .HasColumnName("UD_20_CLASS")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("20UD扱い");

                entity.Property(e => e.Ud40Class)
                    .HasMaxLength(4)
                    .HasColumnName("UD_40_CLASS")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("40UD扱い");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtsmStoredlist>(entity =>
            {
                entity.HasKey(e => e.StoredName);

                entity.ToTable("CTSM_STOREDLIST");

                entity.HasComment("STORED情報");

                entity.Property(e => e.StoredName)
                    .HasMaxLength(20)
                    .HasColumnName("STORED_NAME")
                    .HasComment("STORED名");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtsmTerminal>(entity =>
            {
                entity.HasKey(e => e.TerminalId);

                entity.ToTable("CTSM_TERMINAL");

                entity.HasComment("端末管理");

                entity.Property(e => e.TerminalId)
                    .HasMaxLength(10)
                    .HasColumnName("TERMINAL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("端末 ID");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.IpAddress)
                    .HasMaxLength(8)
                    .HasColumnName("IP_ADDRESS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("IP アドレス");

                entity.Property(e => e.PortNo)
                    .HasMaxLength(5)
                    .HasColumnName("PORT_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ポート番号");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtsmTerminaloperator>(entity =>
            {
                entity.HasKey(e => e.TerminaloperatorId);

                entity.ToTable("CTSM_TERMINALOPERATOR");

                entity.HasComment("ターミナルOPマスタ");

                entity.Property(e => e.TerminaloperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINALOPERATOR_ID")
                    .IsFixedLength()
                    .HasComment("ターミナルオペレータID");

                entity.Property(e => e.Address)
                    .HasMaxLength(105)
                    .HasColumnName("ADDRESS")
                    .HasComment("住所");

                entity.Property(e => e.Company)
                    .HasMaxLength(70)
                    .HasColumnName("COMPANY")
                    .HasComment("会社名");

                entity.Property(e => e.CountryCd)
                    .HasMaxLength(2)
                    .HasColumnName("COUNTRY_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("国コード");

                entity.Property(e => e.Fax)
                    .HasMaxLength(20)
                    .HasColumnName("FAX")
                    .HasComment("FAX");

                entity.Property(e => e.Telephone)
                    .HasMaxLength(20)
                    .HasColumnName("TELEPHONE")
                    .HasComment("電話");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.Zip)
                    .HasMaxLength(9)
                    .HasColumnName("ZIP")
                    .HasComment("ZIP");
            });

            modelBuilder.Entity<CtsmUseArea>(entity =>
            {
                entity.HasKey(e => new { e.BerthId, e.Lane, e.Bay, e.Block, e.DsLdKind });

                entity.ToTable("CTSM_USE_AREA");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースＩＤ");

                entity.Property(e => e.Lane)
                    .HasMaxLength(1)
                    .HasColumnName("LANE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ヤードLANE");

                entity.Property(e => e.Bay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BAY")
                    .HasComment("BAY番号　BLOCK毎の場合0を設定");

                entity.Property(e => e.Block)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("BLOCK")
                    .HasComment("BLOCK番号");

                entity.Property(e => e.DsLdKind)
                    .HasMaxLength(5)
                    .HasColumnName("DS_LD_KIND")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("揚げ積みLANEの識別（DS:揚げ、LD:積み、OTHER:混載）");

                entity.Property(e => e.ContainerSb)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SB")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ種別（D:ドライ、R:リーファー、E:空、I:植検）");

                entity.Property(e => e.Diflg)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("DIFLG")
                    .HasComment("確保方向フラグLANE内での確保方向（０：昇順　１：降順）");

                entity.Property(e => e.SecuredTurn)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("SECURED_TURN")
                    .HasComment("確保順番");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DB更新日付");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(5)
                    .HasColumnName("VESSELOWNER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船社ＩＤ");
            });

            modelBuilder.Entity<CtsmUser>(entity =>
            {
                entity.HasKey(e => e.UserNm);

                entity.ToTable("CTSM_USER");

                entity.HasComment("オペレータ情報");

                entity.Property(e => e.UserNm)
                    .HasMaxLength(32)
                    .HasColumnName("USER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ユーザー名");

                entity.Property(e => e.BuiltInFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("BUILT_IN_FLG")
                    .HasComment("システム定義アカウント");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.DispOrder)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("DISP_ORDER")
                    .HasComment("表示順序");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.Password)
                    .HasMaxLength(32)
                    .HasColumnName("PASSWORD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("パスワード");

                entity.Property(e => e.PermitMaintenanceClass)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("PERMIT_MAINTENANCE_CLASS")
                    .HasComment("メンテナンス許可");

                entity.Property(e => e.PersonInCharg)
                    .HasMaxLength(16)
                    .HasColumnName("PERSON_IN_CHARG")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("担当者名");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.UserPermission)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("USER_PERMISSION")
                    .HasComment("許可フラグ");

                entity.Property(e => e.UserType)
                    .HasMaxLength(10)
                    .HasColumnName("USER_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ユーザ区分");
            });

            modelBuilder.Entity<CtsmVehicle>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CTSM_VEHICLE");

                entity.HasComment("車輌マスタ");

                entity.Property(e => e.BAdjustTime)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("B_ADJUST_TIME")
                    .HasComment("ベイ移動調整時間");

                entity.Property(e => e.BTransDistance)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("B_TRANS_DISTANCE")
                    .HasComment("移動先BAYの距離（ベイ数）");

                entity.Property(e => e.BTransTime)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("B_TRANS_TIME")
                    .HasComment("ベイ移動時間");

                entity.Property(e => e.DcStrdTime)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("DC_STRD_TIME")
                    .HasComment("デリバリ基準時間");

                entity.Property(e => e.LAdjustTime)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("L_ADJUST_TIME")
                    .HasComment("レーンチェンジ調整時間");

                entity.Property(e => e.LChgInd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("L_CHG_IND")
                    .HasComment("レーンチェンジ指示件数");

                entity.Property(e => e.LChgNotInd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("L_CHG_NOT_IND")
                    .HasComment("レーンチェンジ指示オフ件数");

                entity.Property(e => e.LTransTime)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("L_TRANS_TIME")
                    .HasComment("レーン移動時間");

                entity.Property(e => e.PickingTime)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("PICKING_TIME")
                    .HasComment("取出時間");

                entity.Property(e => e.ShiftWkBayList)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("SHIFT_WK_BAY_LIST")
                    .HasComment("シフト作業中優先作業範囲");

                entity.Property(e => e.ShiftWkVehicleRange)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("SHIFT_WK_VEHICLE_RANGE")
                    .HasComment("ＢＳ作業時を分割しないベイ範囲");

                entity.Property(e => e.StorageTime)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("STORAGE_TIME")
                    .HasComment("蔵置時間");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VehiclekindCd)
                    .HasMaxLength(2)
                    .HasColumnName("VEHICLEKIND_CD")
                    .IsFixedLength()
                    .HasComment("車輌種別");

                entity.Property(e => e.VesselStnrdTime)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("VESSEL_STNRD_TIME")
                    .HasComment("本船基準時間");

                entity.Property(e => e.VesselWkBayList)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("VESSEL_WK_BAY_LIST")
                    .HasComment("本船作業中ベイ数");

                entity.Property(e => e.YardWkBayList)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("YARD_WK_BAY_LIST")
                    .HasComment("本船作業以外ベイ数");
            });

            modelBuilder.Entity<CtsmVessel>(entity =>
            {
                entity.HasKey(e => e.VesselId);

                entity.ToTable("CTSM_VESSEL");

                entity.HasComment("本船マスタ");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.AmtOfVessel)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("AMT_OF_VESSEL")
                    .HasComment("船高");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasDefaultValueSql("((16777215))")
                    .HasComment("背景色");

                entity.Property(e => e.Beam)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("BEAM")
                    .HasComment("最大幅");

                entity.Property(e => e.Btb)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("BTB")
                    .HasComment("BTB");

                entity.Property(e => e.CallSign)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("CALL_SIGN")
                    .IsFixedLength();

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasDefaultValueSql("(' ')")
                    .HasComment("コメント");

                entity.Property(e => e.DeckRowCenter)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("DECK_ROW_CENTER")
                    .HasComment("DECK ROW CENTER");

                entity.Property(e => e.DeleteFlg)
                    .HasMaxLength(1)
                    .HasColumnName("DELETE_FLG")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("削除フラグ");

                entity.Property(e => e.Draft)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("DRAFT")
                    .HasComment("喫水");

                entity.Property(e => e.ForeColor)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("FORE_COLOR")
                    .HasComment("文字色");

                entity.Property(e => e.GrossTonnage)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("GROSS_TONNAGE")
                    .HasComment("総トン数");

                entity.Property(e => e.HoldRowCenter)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("HOLD_ROW_CENTER")
                    .HasComment("HOLD ROW CENTER");

                entity.Property(e => e.LengthOverAll)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("LENGTH_OVER_ALL")
                    .HasComment("全長");

                entity.Property(e => e.MaximumLoadingTeu)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("MAXIMUM_LOADING_TEU")
                    .HasComment("載貨個数 TEU");

                entity.Property(e => e.MaximumLoadingWeightDeck)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("MAXIMUM_LOADING_WEIGHT_DECK")
                    .HasComment("最大積載重量 DECK");

                entity.Property(e => e.MaximumLoadingWeightHold)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("MAXIMUM_LOADING_WEIGHT_HOLD")
                    .HasComment("最大積載重量 HOLD");

                entity.Property(e => e.ModelNo)
                    .HasMaxLength(2)
                    .HasColumnName("MODEL_NO")
                    .HasComment("本船タイプ");

                entity.Property(e => e.NetTonnage)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("NET_TONNAGE")
                    .HasComment("重量トン数");

                entity.Property(e => e.NumberOfBayAfter)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("NUMBER_OF_BAY_AFTER")
                    .HasComment("ベイ数 AFTER");

                entity.Property(e => e.NumberOfBayForward)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("NUMBER_OF_BAY_FORWARD")
                    .HasComment("ベイ数 FORWARD");

                entity.Property(e => e.PortOfRegistry)
                    .HasMaxLength(5)
                    .HasColumnName("PORT_OF_REGISTRY")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船籍港コード");

                entity.Property(e => e.RowDeckFrom)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("ROW_DECK_FROM")
                    .HasComment("ROW DECK FROM");

                entity.Property(e => e.RowDeckTo)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("ROW_DECK_TO")
                    .HasComment("ROW DECK TO");

                entity.Property(e => e.RowHoldFrom)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("ROW_HOLD_FROM")
                    .HasComment("ROW HOLD FROM");

                entity.Property(e => e.RowHoldTo)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("ROW_HOLD_TO")
                    .HasComment("ROW HOLD TO");

                entity.Property(e => e.ShipNm)
                    .HasMaxLength(35)
                    .HasColumnName("SHIP_NM")
                    .HasComment("本船名");

                entity.Property(e => e.SpSeaTrial)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("SP_SEA_TRIAL")
                    .HasComment("航行速力");

                entity.Property(e => e.TireNoDeckFrom)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("TIRE_NO_DECK_FROM")
                    .HasComment("TIRE NO DECK FROM");

                entity.Property(e => e.TireNoDeckTo)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("TIRE_NO_DECK_TO")
                    .HasComment("TIRE NO DECK TO");

                entity.Property(e => e.TireNoHoldFrom)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("TIRE_NO_HOLD_FROM")
                    .HasComment("TIRE NO HOLD FROM");

                entity.Property(e => e.TireNoHoldTo)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("TIRE_NO_HOLD_TO")
                    .HasComment("TIRE NO HOLD TO");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.UsingBayNo)
                    .HasMaxLength(1)
                    .HasColumnName("USING_BAY_NO")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("ベイ番号使用区分");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength()
                    .HasComment("船社ID");

                entity.Property(e => e.VesseltypeCd)
                    .HasMaxLength(3)
                    .HasColumnName("VESSELTYPE_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船種コード");
            });

            modelBuilder.Entity<CtsmVesselowner>(entity =>
            {
                entity.HasKey(e => e.VesselownerId);

                entity.ToTable("CTSM_VESSELOWNER");

                entity.HasComment("船社マスタ");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength()
                    .HasComment("船社ID");

                entity.Property(e => e.Address)
                    .HasMaxLength(105)
                    .HasColumnName("ADDRESS")
                    .HasComment("住所");

                entity.Property(e => e.BackgroundRgb)
                    .HasMaxLength(8)
                    .HasColumnName("BACKGROUND_RGB")
                    .HasDefaultValueSql("('16777215')")
                    .IsFixedLength()
                    .HasComment("背景色");

                entity.Property(e => e.Company)
                    .HasMaxLength(70)
                    .HasColumnName("COMPANY")
                    .HasComment("会社名");

                entity.Property(e => e.CountryCd)
                    .HasMaxLength(2)
                    .HasColumnName("COUNTRY_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("国コード");

                entity.Property(e => e.DeleteFlg)
                    .HasMaxLength(1)
                    .HasColumnName("DELETE_FLG")
                    .HasDefaultValueSql("((0))")
                    .IsFixedLength()
                    .HasComment("削除フラグ");

                entity.Property(e => e.Fax)
                    .HasMaxLength(20)
                    .HasColumnName("FAX")
                    .HasComment("FAX");

                entity.Property(e => e.ForegroundRgb)
                    .HasMaxLength(8)
                    .HasColumnName("FOREGROUND_RGB")
                    .HasDefaultValueSql("('0')")
                    .IsFixedLength()
                    .HasComment("フォント色");

                entity.Property(e => e.ScacCd)
                    .HasMaxLength(4)
                    .HasColumnName("SCAC_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.ScacCd2)
                    .HasMaxLength(4)
                    .HasColumnName("SCAC_CD2")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.ScacCd3)
                    .HasMaxLength(4)
                    .HasColumnName("SCAC_CD3")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.ScacCd4)
                    .HasMaxLength(4)
                    .HasColumnName("SCAC_CD4")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.ScacCd5)
                    .HasMaxLength(4)
                    .HasColumnName("SCAC_CD5")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.Telephone)
                    .HasMaxLength(20)
                    .HasColumnName("TELEPHONE")
                    .HasComment("電話");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.UserFlg)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("USER_FLG")
                    .HasComment("利用者判別用フラグ 0：通常(辰巳商会様扱い) 1：商船様扱い 2～9：予備");

                entity.Property(e => e.Zip)
                    .HasMaxLength(9)
                    .HasColumnName("ZIP")
                    .HasComment("ZIP");
            });

            modelBuilder.Entity<CtsmVesselownerCombination>(entity =>
            {
                entity.HasKey(e => new { e.VesselownerId, e.VesselownerBranchId })
                    .HasName("PK_CTSM_VESSELOWNER_COMB");

                entity.ToTable("CTSM_VESSELOWNER_COMBINATION");

                entity.HasComment("船社ID組合わせ情報（AA機能にて使用）");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船社ID");

                entity.Property(e => e.VesselownerBranchId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_BRANCH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船社_枝番_ID");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日付");
            });

            modelBuilder.Entity<CtsmWeightClass>(entity =>
            {
                entity.HasKey(e => new { e.WeightClass, e.StackContainerSize });

                entity.ToTable("CTSM_WEIGHT_CLASS");

                entity.HasComment("重量クラス情報情報");

                entity.Property(e => e.WeightClass)
                    .HasMaxLength(2)
                    .HasColumnName("WEIGHT_CLASS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("重量クラス");

                entity.Property(e => e.StackContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("STACK_CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナサイズ");

                entity.Property(e => e.EndWeight)
                    .HasColumnType("numeric(9, 0)")
                    .HasColumnName("END_WEIGHT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("END WEIGHT");

                entity.Property(e => e.StWeight)
                    .HasColumnType("numeric(9, 0)")
                    .HasColumnName("ST_WEIGHT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("START WEIGHT");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日付");
            });

            modelBuilder.Entity<CtsmWeightRank>(entity =>
            {
                entity.HasKey(e => new { e.OperatorVesselId, e.WeightRank, e.WeightClass, e.StackContainerSize });

                entity.ToTable("CTSM_WEIGHT_RANK");

                entity.HasComment("重量ランク情報");

                entity.Property(e => e.OperatorVesselId)
                    .HasMaxLength(4)
                    .HasColumnName("OPERATOR_VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("重量クラス");

                entity.Property(e => e.WeightRank)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("WEIGHT_RANK")
                    .HasComment("重量ランク1～5");

                entity.Property(e => e.WeightClass)
                    .HasMaxLength(2)
                    .HasColumnName("WEIGHT_CLASS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("重量クラス");

                entity.Property(e => e.StackContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("STACK_CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナサイズ");

                entity.Property(e => e.EndWeight)
                    .HasColumnType("numeric(9, 0)")
                    .HasColumnName("END_WEIGHT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("END WEIGHT");

                entity.Property(e => e.StWeight)
                    .HasColumnType("numeric(9, 0)")
                    .HasColumnName("ST_WEIGHT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("START WEIGHT");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日付");

                entity.Property(e => e.WeightClassIndex)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("WEIGHT_CLASS_INDEX")
                    .HasDefaultValueSql("((0))")
                    .HasComment("重量クラスのINDEXで数値が大きいほうが重いクラス");
            });

            modelBuilder.Entity<CtsmWorktime>(entity =>
            {
                entity.HasKey(e => new { e.ContainerSize, e.FreightStatusId, e.OperationkindCd });

                entity.ToTable("CTSM_WORKTIME");

                entity.HasComment("作業時間マスタ");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナサイズ(20、40)");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("実入／空種別コード");

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .HasColumnName("OPERATIONKIND_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("揚げ／積み種別");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.WorkTime)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("WORK_TIME")
                    .HasComment("作業時間");
            });

            modelBuilder.Entity<CtsmYardAddress>(entity =>
            {
                entity.HasKey(e => new { e.BerthId, e.Lane, e.Block });

                entity.ToTable("CTSM_YARD_ADDRESS");

                entity.HasComment("ヤードアドレス（GPS用）");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.Lane)
                    .HasMaxLength(3)
                    .HasColumnName("LANE")
                    .IsFixedLength()
                    .HasComment("レーン名称");

                entity.Property(e => e.Block)
                    .HasMaxLength(2)
                    .HasColumnName("BLOCK")
                    .IsFixedLength()
                    .HasComment("レーンインデックス");

                entity.Property(e => e.AddressType)
                    .HasMaxLength(1)
                    .HasColumnName("ADDRESS_TYPE")
                    .IsFixedLength()
                    .HasComment("アドレスタイプ(0=RTG,1=TL)");

                entity.Property(e => e.BaseBay)
                    .HasMaxLength(3)
                    .HasColumnName("BASE_BAY")
                    .IsFixedLength()
                    .HasComment("基本ベイ");

                entity.Property(e => e.BaseRowNo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BASE_ROW_NO")
                    .HasComment("基本ロウ");

                entity.Property(e => e.BayWidth)
                    .HasColumnType("numeric(14, 2)")
                    .HasColumnName("BAY_WIDTH")
                    .HasComment("ベイ幅");

                entity.Property(e => e.BottomPosition)
                    .HasColumnType("numeric(14, 2)")
                    .HasColumnName("BOTTOM_POSITION")
                    .HasDefaultValueSql("((-1))")
                    .HasComment("棚高さ");

                entity.Property(e => e.CabinPosition)
                    .HasMaxLength(1)
                    .HasColumnName("CABIN_POSITION")
                    .IsFixedLength()
                    .HasComment("キャビン定位置 (0=1ロウ側,1=6ロウ側)");

                entity.Property(e => e.ChassisPosition)
                    .HasMaxLength(1)
                    .HasColumnName("CHASSIS_POSITION")
                    .IsFixedLength()
                    .HasComment("シャーシ降位置 (0=1ロウ側,1=6ロウ側)");

                entity.Property(e => e.CoordinateType)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("COORDINATE_TYPE")
                    .HasComment("平面直角座標系(1-19)");

                entity.Property(e => e.NumberOfBays)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("NUMBER_OF_BAYS")
                    .HasComment("ベイ数");

                entity.Property(e => e.NumberOfRows)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("NUMBER_OF_ROWS")
                    .HasComment("ロウ数");

                entity.Property(e => e.Point0X)
                    .HasColumnType("numeric(14, 3)")
                    .HasColumnName("POINT0_X")
                    .HasComment("基準点0-X");

                entity.Property(e => e.Point0Y)
                    .HasColumnType("numeric(14, 3)")
                    .HasColumnName("POINT0_Y")
                    .HasComment("基準点0-Y");

                entity.Property(e => e.Point0Z)
                    .HasColumnType("numeric(14, 3)")
                    .HasColumnName("POINT0_Z")
                    .HasComment("基準点0-Z");

                entity.Property(e => e.Point1X)
                    .HasColumnType("numeric(14, 3)")
                    .HasColumnName("POINT1_X")
                    .HasComment("基準点1-X");

                entity.Property(e => e.Point1Y)
                    .HasColumnType("numeric(14, 3)")
                    .HasColumnName("POINT1_Y")
                    .HasComment("基準点1-Y");

                entity.Property(e => e.Point1Z)
                    .HasColumnType("numeric(14, 3)")
                    .HasColumnName("POINT1_Z")
                    .HasComment("基準点1-Z");

                entity.Property(e => e.Point2X)
                    .HasColumnType("numeric(14, 3)")
                    .HasColumnName("POINT2_X")
                    .HasComment("基準点2-X");

                entity.Property(e => e.Point2Y)
                    .HasColumnType("numeric(14, 3)")
                    .HasColumnName("POINT2_Y")
                    .HasComment("基準点2-Y");

                entity.Property(e => e.Point2Z)
                    .HasColumnType("numeric(14, 3)")
                    .HasColumnName("POINT2_Z")
                    .HasComment("基準点2-Z");

                entity.Property(e => e.RowBottomStreet)
                    .HasColumnType("numeric(14, 3)")
                    .HasColumnName("ROW_BOTTOM_STREET")
                    .HasComment("ロウ下通路");

                entity.Property(e => e.RowTopStreet)
                    .HasColumnType("numeric(14, 3)")
                    .HasColumnName("ROW_TOP_STREET")
                    .HasComment("ロウ上通路");

                entity.Property(e => e.RowWidth)
                    .HasColumnType("numeric(14, 2)")
                    .HasColumnName("ROW_WIDTH")
                    .HasComment("ロウ幅");

                entity.Property(e => e.StreetNoLargeBay)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("STREET_NO_LARGE_BAY")
                    .HasDefaultValueSql("((-1))")
                    .HasComment("ベイ大側STNUM (不要な場合は-1)");

                entity.Property(e => e.StreetNoSmallBay)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("STREET_NO_SMALL_BAY")
                    .HasDefaultValueSql("((-1))")
                    .HasComment("ベイ小側STNUM (不要な場合は-1)");

                entity.Property(e => e.StreetWidthLargeBay)
                    .HasColumnType("numeric(14, 2)")
                    .HasColumnName("STREET_WIDTH_LARGE_BAY")
                    .HasDefaultValueSql("((0))")
                    .HasComment("ベイ大側ST幅 (不要な場合は0)");

                entity.Property(e => e.StreetWidthSmallBay)
                    .HasColumnType("numeric(14, 2)")
                    .HasColumnName("STREET_WIDTH_SMALL_BAY")
                    .HasDefaultValueSql("((0))")
                    .HasComment("ベイ小側ST幅 (不要な場合は0)");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtsmZone>(entity =>
            {
                entity.HasKey(e => e.ZoneNo);

                entity.ToTable("CTSM_ZONE");

                entity.HasComment("ゾーン管理");

                entity.Property(e => e.ZoneNo)
                    .HasMaxLength(3)
                    .HasColumnName("ZONE_NO")
                    .IsFixedLength()
                    .HasComment("ZONE NO");

                entity.Property(e => e.Comments)
                    .HasMaxLength(256)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.GroundSlotFrom)
                    .HasMaxLength(7)
                    .HasColumnName("GROUND_SLOT_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("GROUND SLOT FROM");

                entity.Property(e => e.GroundSlotTo)
                    .HasMaxLength(7)
                    .HasColumnName("GROUND_SLOT_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("GROUND SLOT TO");

                entity.Property(e => e.LocationFrom)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOCATION FROM");

                entity.Property(e => e.LocationTo)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOCATION TO");

                entity.Property(e => e.MaximumStorage)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("MAXIMUM_STORAGE")
                    .HasComment("蔵置最大数");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.XAxisFrom)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("X_AXIS_FROM")
                    .HasComment("X AXIS FROM");

                entity.Property(e => e.XAxisTo)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("X_AXIS_TO")
                    .HasComment("X AXIS TO");

                entity.Property(e => e.YAxisFrom)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("Y_AXIS_FROM")
                    .HasComment("Y AXIS FROM");

                entity.Property(e => e.YAxisTo)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("Y_AXIS_TO")
                    .HasComment("Y AXIS TO");

                entity.Property(e => e.ZoneKind)
                    .HasMaxLength(2)
                    .HasColumnName("ZONE_KIND")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ZONE区分");

                entity.Property(e => e.ZoneNm)
                    .HasMaxLength(50)
                    .HasColumnName("ZONE_NM")
                    .HasComment("名称");
            });

            modelBuilder.Entity<CtssCode>(entity =>
            {
                entity.HasKey(e => new { e.DataKind, e.Code });

                entity.ToTable("CTSS_CODE");

                entity.Property(e => e.DataKind)
                    .HasMaxLength(10)
                    .HasColumnName("DATA_KIND")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength()
                    .HasComment("データ種別");

                entity.Property(e => e.Code)
                    .HasMaxLength(20)
                    .HasColumnName("CODE")
                    .HasDefaultValueSql("('')")
                    .IsFixedLength()
                    .HasComment("コード");

                entity.Property(e => e.BackgroundRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("BACKGROUND_RGB")
                    .HasComment("バックカラー");

                entity.Property(e => e.CodeName)
                    .HasMaxLength(32)
                    .HasColumnName("CODE_NAME")
                    .IsFixedLength()
                    .HasComment("コード名称");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS");

                entity.Property(e => e.Element1)
                    .HasMaxLength(50)
                    .HasColumnName("ELEMENT1")
                    .IsFixedLength();

                entity.Property(e => e.Element2)
                    .HasMaxLength(50)
                    .HasColumnName("ELEMENT2")
                    .IsFixedLength();

                entity.Property(e => e.FontRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("FONT_RGB")
                    .HasComment("フォントカラー");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<CtstAllocateControl>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CTST_ALLOCATE_CONTROL");

                entity.HasComment("アロケーション制御情報");

                entity.Property(e => e.Basic1bay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BASIC_1BAY")
                    .HasComment("1BAY基本蔵置数");

                entity.Property(e => e.BdShift)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BD_SHIFT")
                    .HasComment("ブルドージング対象在庫の閾値");

                entity.Property(e => e.EmptyAreaMin)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("EMPTY_AREA_MIN")
                    .HasComment("空きエリア数不足予測時の確保閾値");

                entity.Property(e => e.EntryTime)
                    .HasMaxLength(5)
                    .HasColumnName("ENTRY_TIME")
                    .IsFixedLength()
                    .HasComment("確保サイクルタイム");

                entity.Property(e => e.IncreaseMin)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("INCREASE_MIN")
                    .HasComment("BOOKING増加数に対するエリア確保閾値");

                entity.Property(e => e.Max1bay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("MAX_1BAY")
                    .HasComment("1BAY設定最大数");

                entity.Property(e => e.Min1bay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("MIN_1BAY")
                    .HasComment("1BAY設定最小数");

                entity.Property(e => e.Min2bay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("MIN_2BAY")
                    .HasComment("2BAY設定最小数");

                entity.Property(e => e.Min40)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("MIN_40")
                    .HasComment("40DH専用BAY設定条件数");

                entity.Property(e => e.Min40dh)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("MIN_40DH")
                    .HasComment("40DH専用BAY設定最小数");

                entity.Property(e => e.Prohibition20)
                    .HasMaxLength(99)
                    .HasColumnName("PROHIBITION20")
                    .IsFixedLength()
                    .HasComment("20ft禁止BAY");

                entity.Property(e => e.Prohibition40)
                    .HasMaxLength(99)
                    .HasColumnName("PROHIBITION40")
                    .IsFixedLength()
                    .HasComment("40ft禁止BAY");
            });

            modelBuilder.Entity<CtstAnalyzeTbl>(entity =>
            {
                entity.HasKey(e => new { e.SuccessFlg, e.UpdateDt })
                    .HasName("PK_CTST_ANALYZE");

                entity.ToTable("CTST_ANALYZE_TBL");

                entity.HasComment("統計情報取得した日");

                entity.Property(e => e.SuccessFlg)
                    .HasMaxLength(1)
                    .HasColumnName("SUCCESS_FLG")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("統計情報取得日時");
            });

            modelBuilder.Entity<CtstAreaManagement>(entity =>
            {
                entity.HasKey(e => new { e.Lane, e.Block, e.VesselId, e.LdVoyageNo });

                entity.ToTable("CTST_AREA_MANAGEMENT");

                entity.HasComment("本船エリア管理情報");

                entity.Property(e => e.Lane)
                    .HasMaxLength(1)
                    .HasColumnName("LANE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ヤードレーン");

                entity.Property(e => e.Block)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("BLOCK");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING VOYAGE NO");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISCHARGING VOYAGE NO");

                entity.Property(e => e.Line)
                    .HasMaxLength(1)
                    .HasColumnName("LINE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("航路");

                entity.Property(e => e.RequestingAgencyCd)
                    .HasMaxLength(2)
                    .HasColumnName("REQUESTING_AGENCY_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作成元種別");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VesselDiflg)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("VESSEL_DIFLG")
                    .HasComment("本船確保方向フラグ");
            });

            modelBuilder.Entity<CtstAutoAllocation>(entity =>
            {
                entity.HasKey(e => new { e.BerthId, e.Lane, e.Bay, e.RowNumber, e.Tire, e.VesselId, e.LdVoyageNo, e.DsVoyageNo, e.DistgroupInf, e.VanInoutSwitch, e.VesselownerId, e.WeightCls, e.StackContainerHeight, e.StackContainerType });

                entity.ToTable("CTST_AUTO_ALLOCATION");

                entity.HasComment("オートアロケーション情報");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.Lane)
                    .HasMaxLength(1)
                    .HasColumnName("LANE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LANE");

                entity.Property(e => e.Bay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BAY")
                    .HasComment("BAY");

                entity.Property(e => e.RowNumber)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("ROW_NUMBER")
                    .HasComment("ROW");

                entity.Property(e => e.Tire)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TIRE")
                    .HasComment("TIRE");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING VOYAGE NO");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISCHARGING VOYAGE NO");

                entity.Property(e => e.DistgroupInf)
                    .HasMaxLength(300)
                    .HasColumnName("DISTGROUP_INF")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DIST情報");

                entity.Property(e => e.VanInoutSwitch)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VAN_INOUT_SWITCH")
                    .HasComment("VAN搬出入切り替え");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船社ID");

                entity.Property(e => e.WeightCls)
                    .HasMaxLength(2)
                    .HasColumnName("WEIGHT_CLS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("重量クラス");

                entity.Property(e => e.StackContainerHeight)
                    .HasMaxLength(4)
                    .HasColumnName("STACK_CONTAINER_HEIGHT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("蔵置コンテナの高さ");

                entity.Property(e => e.StackContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("STACK_CONTAINER_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("蔵置コンテナのタイプ");

                entity.Property(e => e.AllocationReleaseDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ALLOCATION_RELEASE_DT")
                    .HasComment("エリア解放予定日時");

                entity.Property(e => e.AllocationReservationDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ALLOCATION_RESERVATION_DT")
                    .HasComment("エリア確保日時");

                entity.Property(e => e.AllocationSettingKind)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("ALLOCATION_SETTING_KIND")
                    .HasDefaultValueSql("((0))")
                    .HasComment("エリア設定区分");

                entity.Property(e => e.AllocationUsingKind)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("ALLOCATION_USING_KIND")
                    .HasDefaultValueSql("((0))")
                    .HasComment("エリア使用区分");

                entity.Property(e => e.BayslotFlg)
                    .HasMaxLength(1)
                    .HasColumnName("BAYSLOT_FLG")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ベイ／スロット指定フラグ");

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(3)
                    .HasColumnName("CARGO_TYPE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("貨物種類");

                entity.Property(e => e.CreatedFlg)
                    .HasMaxLength(1)
                    .HasColumnName("CREATED_FLG")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("システム作成フラグ");

                entity.Property(e => e.DistCreatedNo)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("DIST_CREATED_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("DISTエリア作成順番");

                entity.Property(e => e.Distgroup)
                    .HasMaxLength(3)
                    .HasColumnName("DISTGROUP")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("代表DIST");

                entity.Property(e => e.DistgroupCnt)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("DISTGROUP_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("DIST設定数");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("実入／空種別コード");

                entity.Property(e => e.GantryCraneId1)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID1")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ガントリークレーンID１");

                entity.Property(e => e.GantryCraneId2)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID2")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ガントリークレーンID２");

                entity.Property(e => e.GantryCraneId3)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID3")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ガントリークレーンID３");

                entity.Property(e => e.LockUnlock)
                    .HasMaxLength(2)
                    .HasColumnName("LOCK_UNLOCK")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("スロット利用可能フラグ");

                entity.Property(e => e.OperatorKind)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("OPERATOR_KIND")
                    .HasDefaultValueSql("((0))")
                    .HasComment("オペレータ区分");

                entity.Property(e => e.PodgroupCnt)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("PODGROUP_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("代表POD設定数");

                entity.Property(e => e.PodgroupInf)
                    .HasMaxLength(50)
                    .HasColumnName("PODGROUP_INF")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("代表POD情報");

                entity.Property(e => e.SequenceNo)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("SEQUENCE_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("スロット指定時の割当順位");

                entity.Property(e => e.StackAreaPriority)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STACK_AREA_PRIORITY")
                    .HasComment("優先順位");

                entity.Property(e => e.StackContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("STACK_CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("蔵置コンテナのコンテナサイズコード");

                entity.Property(e => e.StackMode)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("STACK_MODE")
                    .HasDefaultValueSql("((0))")
                    .HasComment("蔵置方法（0：フォーク置き 1：テナー置き）");

                entity.Property(e => e.TranshipClassId)
                    .HasMaxLength(1)
                    .HasColumnName("TRANSHIP_CLASS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("L/F区分");

                entity.Property(e => e.TranshipDsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("TRANSHIP_DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("トランシップDSVOYAGE");

                entity.Property(e => e.TranshipLdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("TRANSHIP_LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("トランシップLDVOYAGE");

                entity.Property(e => e.TranshipVesselId)
                    .HasMaxLength(4)
                    .HasColumnName("TRANSHIP_VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("トランシップ本船ID");

                entity.Property(e => e.UdOdId)
                    .HasMaxLength(2)
                    .HasColumnName("UD_OD_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("UD/OD");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VegetableInspectionKbn)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VEGETABLE_INSPECTION_KBN")
                    .HasDefaultValueSql("((0))")
                    .HasComment("植物検査区分");

                entity.Property(e => e.WeightCondition)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WEIGHT_CONDITION")
                    .HasDefaultValueSql("((0))")
                    .HasComment("重量CLS条件変更 0:なし 1:あり");

                entity.Property(e => e.WeightRank)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("WEIGHT_RANK")
                    .HasDefaultValueSql("((0))")
                    .HasComment("重量ランク");
            });

            modelBuilder.Entity<CtstBaseTimeSetting>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CTST_BASE_TIME_SETTING");

                entity.HasComment("可変基準時間用設定管理テーブル");

                entity.Property(e => e.BaseTimeCoef)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("BASE_TIME_COEF")
                    .HasComment("可変基準時間の計算に使用する平均値用の係数(%)");

                entity.Property(e => e.DailyResetFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("DAILY_RESET_FLG")
                    .HasComment("日次リセットを行うかどうかのフラグ(0:行わない、1:行う)");

                entity.Property(e => e.OutlierCoef)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("OUTLIER_COEF")
                    .HasComment("異常値判定用の係数(1～3)");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.WorkCount)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("WORK_COUNT")
                    .HasComment("可変基準時間の計算に用いる作業件数");
            });

            modelBuilder.Entity<CtstBooking>(entity =>
            {
                entity.HasKey(e => new { e.BookingNo, e.LdVoyageNo, e.VesselId, e.VesselownerId });

                entity.ToTable("CTST_BOOKING");

                entity.HasComment("Ｂｏｏｋｉｎｇ情報");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(35)
                    .HasColumnName("BOOKING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("BOOKING NO");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("VOYAGE NO");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船社ID");

                entity.Property(e => e.AdministratorId)
                    .HasMaxLength(4)
                    .HasColumnName("ADMINISTRATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("新管理者コード");

                entity.Property(e => e.AdministratorNm)
                    .HasMaxLength(20)
                    .HasColumnName("ADMINISTRATOR_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("新管理者名");

                entity.Property(e => e.AvailFromNm)
                    .HasMaxLength(10)
                    .HasColumnName("AVAIL_FROM_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("空コン搬出場所");

                entity.Property(e => e.BookingRemarks1)
                    .HasMaxLength(80)
                    .HasColumnName("BOOKING_REMARKS1")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("BOOKING REMARKS1");

                entity.Property(e => e.BookingRemarks2)
                    .HasMaxLength(80)
                    .HasColumnName("BOOKING_REMARKS2")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("BOOKING REMARKS2");

                entity.Property(e => e.ClosingCfsDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CLOSING_CFS_DT")
                    .HasComment("CLOSING CFS");

                entity.Property(e => e.CycutDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CYCUT_DT")
                    .HasComment("CY CUT年月日");

                entity.Property(e => e.Dest)
                    .HasMaxLength(15)
                    .HasColumnName("DEST")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DEST");

                entity.Property(e => e.EtaDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETA_DT")
                    .HasComment("ETA");

                entity.Property(e => e.Fcl20UseCount)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("FCL20_USE_COUNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("20ftコンテナ使用数");

                entity.Property(e => e.Fcl40UseCount)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("FCL40_USE_COUNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("40ftコンテナ使用数");

                entity.Property(e => e.ForwardingAgentId)
                    .HasMaxLength(60)
                    .HasColumnName("FORWARDING_AGENT_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("代理店ID");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .IsFixedLength()
                    .HasComment("実／空種別コード（F：実入、E：空）");

                entity.Property(e => e.FreightfromCd)
                    .HasMaxLength(1)
                    .HasColumnName("FREIGHTFROM_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("貨物形態コード");

                entity.Property(e => e.FullCarryInPlaceNm)
                    .HasMaxLength(10)
                    .HasColumnName("FULL_CARRY_IN_PLACE_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ搬入場所");

                entity.Property(e => e.FullInCyPortId)
                    .HasMaxLength(4)
                    .HasColumnName("FULL_IN_CY_PORT_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("FULL IN CYコード");

                entity.Property(e => e.GateInCyNm)
                    .HasMaxLength(10)
                    .HasColumnName("GATE_IN_CY_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("GATE IN CY");

                entity.Property(e => e.LoadedDateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("LOADED_DATE_DT")
                    .HasComment("LOADED DATETIME");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength()
                    .HasComment("元請コード");

                entity.Property(e => e.OtherUseCount)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("OTHER_USE_COUNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("その他コンテナ使用数");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("POD");

                entity.Property(e => e.Pod5digit)
                    .HasMaxLength(5)
                    .HasColumnName("POD_5DIGIT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.PodNm)
                    .HasMaxLength(20)
                    .HasColumnName("POD_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("POD名称");

                entity.Property(e => e.Podgroup)
                    .HasMaxLength(5)
                    .HasColumnName("PODGROUP")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("代表POD");

                entity.Property(e => e.Podgroup5digit)
                    .HasMaxLength(5)
                    .HasColumnName("PODGROUP_5DIGIT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.PositioningClass)
                    .HasMaxLength(1)
                    .HasColumnName("POSITIONING_CLASS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ポジショニング区分");

                entity.Property(e => e.ReceiveFromDt)
                    .HasColumnType("datetime")
                    .HasColumnName("RECEIVE_FROM_DT")
                    .HasComment("貨物受取期間FROM");

                entity.Property(e => e.ReceiveToDt)
                    .HasColumnType("datetime")
                    .HasColumnName("RECEIVE_TO_DT")
                    .HasComment("貨物受取期間TO");

                entity.Property(e => e.Remark1)
                    .HasMaxLength(25)
                    .HasColumnName("REMARK1")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("特記事項１（貨物種別）");

                entity.Property(e => e.Remark2)
                    .HasMaxLength(15)
                    .HasColumnName("REMARK2")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("特記事項２（設定温度等）");

                entity.Property(e => e.ShipperNm)
                    .HasMaxLength(175)
                    .HasColumnName("SHIPPER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("荷主名");

                entity.Property(e => e.StackingClass)
                    .HasMaxLength(1)
                    .HasColumnName("STACKING_CLASS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("スタッキング区分");

                entity.Property(e => e.TranshipClassId)
                    .HasMaxLength(1)
                    .HasColumnName("TRANSHIP_CLASS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("トランシップコード");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtstBookingDetail>(entity =>
            {
                entity.HasKey(e => new { e.BookingNo, e.LdVoyageNo, e.VesselId, e.VesselownerId, e.ContainerSize, e.ContainerType });

                entity.ToTable("CTST_BOOKING_DETAIL");

                entity.HasComment("Ｂｏｏｋｉｎｇコンテナ詳細情報");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(35)
                    .HasColumnName("BOOKING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("BOOKING NO");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("VOYAGE NO");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船社ID");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナサイズ");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナタイプ");

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CARGO_TYPE_ID")
                    .IsFixedLength()
                    .HasComment("貨物種類コード");

                entity.Property(e => e.EtaDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETA_DT");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength()
                    .HasComment("元請コード");

                entity.Property(e => e.ReturnToCy)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RETURN_TO_CY")
                    .IsFixedLength()
                    .HasComment("搬入先CYフラグ（0：他CY、1：本CY）");

                entity.Property(e => e.SizetypeCount)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("SIZETYPE_COUNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("サイズタイプ別本数");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtstBookingRemark>(entity =>
            {
                entity.HasKey(e => new { e.LdVoyageNo, e.VesselId, e.Pod, e.VesselownerId, e.ContainerSize, e.ContainerType });

                entity.ToTable("CTST_BOOKING_REMARK");

                entity.HasComment("Ｂｏｏｋｉｎｇリマーク情報");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("VOYAGE NO");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("POD");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船社ID");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナサイズ");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナタイプ");

                entity.Property(e => e.BdRemark1)
                    .HasMaxLength(50)
                    .HasColumnName("BD_REMARK1")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("BOOKING詳細REMARK1");

                entity.Property(e => e.BdRemark2)
                    .HasMaxLength(50)
                    .HasColumnName("BD_REMARK2")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("BOOKING詳細REMARK2");

                entity.Property(e => e.EtaDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETA_DT");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtstChangestatusHist>(entity =>
            {
                entity.HasKey(e => e.DbSeq);

                entity.ToTable("CTST_CHANGESTATUS_HIST");

                entity.HasComment("在庫更新ステータス変更履歴");

                entity.Property(e => e.DbSeq)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("DB_SEQ")
                    .HasComment("データベースに書き込んだ順番のカウンタデータベースに書き込んだ順番のカウンタ");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.BlNumberNm)
                    .HasMaxLength(20)
                    .HasColumnName("BL_NUMBER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("BL No");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(16)
                    .HasColumnName("BOOKING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("Booking_No");

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(3)
                    .HasColumnName("CARGO_TYPE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲート搬入、VPプラン時に入力される貨物種別");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("PREFIX + 6桁数字 + チェックディジット");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナサイズ。コンテナサイズコードを参照の事。");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナタイプ。コンテナタイプコードを参照の事。");

                entity.Property(e => e.Dist)
                    .HasMaxLength(3)
                    .HasColumnName("DIST")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲート搬入出時のDISTコード");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISCHARGING_VOYAGE_NO");

                entity.Property(e => e.ErrorCnt)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("ERROR_CNT")
                    .HasComment("エラーフラグ");

                entity.Property(e => e.FinalDestinationNm)
                    .HasMaxLength(15)
                    .HasColumnName("FINAL_DESTINATION_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("FINAL_DESTINATION");

                entity.Property(e => e.ForceFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("FORCE_FLG")
                    .HasComment("強制取込みフラグ");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナの空／実入り判別フラグ。実入／空種別コードを参照の事。");

                entity.Property(e => e.GateInDate)
                    .HasMaxLength(14)
                    .HasColumnName("GATE_IN_DATE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲート搬入出日時");

                entity.Property(e => e.GateRemark1)
                    .HasMaxLength(15)
                    .HasColumnName("GATE_REMARK1")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲートリマーク１");

                entity.Property(e => e.GateRemark2)
                    .HasMaxLength(15)
                    .HasColumnName("GATE_REMARK2")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲートリマーク２");

                entity.Property(e => e.GetDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GET_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("取込み日時");

                entity.Property(e => e.GrossWeight)
                    .HasMaxLength(4)
                    .HasColumnName("GROSS_WEIGHT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("実際の重量（ｔ単位の記載少数点有り　例40.5t）");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING_VOYAGE_NO");

                entity.Property(e => e.Line)
                    .HasMaxLength(4)
                    .HasColumnName("LINE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LINE");

                entity.Property(e => e.Location)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ロケーション");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲート搬出入時のPOD");

                entity.Property(e => e.Pot)
                    .HasMaxLength(5)
                    .HasColumnName("POT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲート搬出入時のPOT");

                entity.Property(e => e.SealNumber1Nm)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL_NUMBER1_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("シール番号１");

                entity.Property(e => e.SealNumber2Nm)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL_NUMBER2_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("シール番号２");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8)
                    .HasColumnName("SET_REEFER_TEMP")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("リーファコンテナ用の設定温度");

                entity.Property(e => e.Status)
                    .HasMaxLength(11)
                    .HasColumnName("STATUS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ステータス。E：EXPORT、I：IMPORT、V：VAN在庫");

                entity.Property(e => e.TranshipClassId)
                    .HasMaxLength(1)
                    .HasColumnName("TRANSHIP_CLASS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("L/F区分。トランシップ区分コード参照の事。L:ローカル F:フィーダ");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasComment("更新日付");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船　ID");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船社　ID。");
            });

            modelBuilder.Entity<CtstContainer>(entity =>
            {
                entity.HasKey(e => e.ContainerNo);

                entity.ToTable("CTST_CONTAINER");

                entity.HasComment("コンテナ情報");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("HEIGHT");

                entity.Property(e => e.ContainerLength)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_LENGTH")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LENGTH");

                entity.Property(e => e.ContainerMaterial)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_MATERIAL")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("マテリアル");

                entity.Property(e => e.ContainerOriginalSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_ORIGINAL_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("オリジナルサイズコード");

                entity.Property(e => e.ContainerOriginalType)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_ORIGINAL_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナサイズコード");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナタイプコード");

                entity.Property(e => e.ContainerWide)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_WIDE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("WIDE");

                entity.Property(e => e.IsFrame).HasColumnName("IS_FRAME");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ターミナルオペレータＩＤ");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtstContainerCondition>(entity =>
            {
                entity.HasKey(e => e.DbSeq);

                entity.ToTable("CTST_CONTAINER_CONDITION");

                entity.HasComment("コンテナ動静情報");

                entity.Property(e => e.DbSeq)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("DB_SEQ")
                    .HasComment("DB_SEQ");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.LocationFrom)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("FROM");

                entity.Property(e => e.LocationTo)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("TO");

                entity.Property(e => e.OdrId)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＯＤＲ　ＩＤ");

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(3)
                    .HasColumnName("OPERATIONKIND_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業種別コード");

                entity.Property(e => e.ProcessingKindCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("PROCESSING_KIND_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("処理種別コード");

                entity.Property(e => e.RequestingAgencyCd)
                    .HasMaxLength(2)
                    .HasColumnName("REQUESTING_AGENCY_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("発行元種別");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtstContainerDamage>(entity =>
            {
                entity.HasKey(e => e.ContainerNo);

                entity.ToTable("CTST_CONTAINER_DAMAGE");

                entity.HasComment("コンテナダメージ情報");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.CorrectionContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CORRECTION_CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号違い");

                entity.Property(e => e.CorrectionContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CORRECTION_CONTAINER_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("タイプ違い");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISCHARGING VOYAGE NO");

                entity.Property(e => e.GantryCraneId)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("G/C_ID");

                entity.Property(e => e.GateDamageContents)
                    .HasMaxLength(980)
                    .HasColumnName("GATE_DAMAGE_CONTENTS")
                    .HasDefaultValueSql("(' ')")
                    .HasComment("ゲート入力ダメージ");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING VOYAGE NO");

                entity.Property(e => e.SideDamageCnt)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("SIDE_DAMAGE_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("サイドダメージ件数");

                entity.Property(e => e.SideDamageInf)
                    .HasMaxLength(256)
                    .HasColumnName("SIDE_DAMAGE_INF")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("サイドダメージ");

                entity.Property(e => e.SideOpId)
                    .HasMaxLength(10)
                    .HasColumnName("SIDE_OP_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("サイドチェッカオペレータID");

                entity.Property(e => e.TopDamageCnt)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("TOP_DAMAGE_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("トップダメージ件数");

                entity.Property(e => e.TopDamageInf)
                    .HasMaxLength(256)
                    .HasColumnName("TOP_DAMAGE_INF")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("トップダメージ");

                entity.Property(e => e.TopOpId)
                    .HasMaxLength(10)
                    .HasColumnName("TOP_OP_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("トップチェッカオペレータID");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");
            });

            modelBuilder.Entity<CtstContainerInout>(entity =>
            {
                entity.HasKey(e => e.ContainerNo);

                entity.ToTable("CTST_CONTAINER_INOUT");

                entity.HasComment("コンテナ搬入出情報");

                entity.HasIndex(e => e.StockCd, "IDX_CTST_CONTAINER_INOUT_STOCK_CD");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.AsDryFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("AS_DRY_FLG")
                    .HasComment("AS DRY（0:通常、1：AS DRY）");

                entity.Property(e => e.BlNumberNm)
                    .HasMaxLength(35)
                    .HasColumnName("BL_NUMBER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("BL No");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(35)
                    .HasColumnName("BOOKING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("Booking_No");

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(3)
                    .HasColumnName("CARGO_TYPE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("CARGO TYPE");

                entity.Property(e => e.CargoWeight)
                    .HasMaxLength(4)
                    .HasColumnName("CARGO_WEIGHT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("カーゴ重量");

                entity.Property(e => e.Checked)
                    .HasMaxLength(1)
                    .HasColumnName("CHECKED")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナチェック状態(0:未チェック,1:チェック済)");

                entity.Property(e => e.CheckedTerminalId)
                    .HasMaxLength(10)
                    .HasColumnName("CHECKED_TERMINAL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナのチェックを行った端末ID");

                entity.Property(e => e.CheckerRemarkCd)
                    .HasMaxLength(3)
                    .HasColumnName("CHECKER_REMARK_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("チェッカーリマークコード");

                entity.Property(e => e.CheckerRemarkMsg)
                    .HasMaxLength(60)
                    .HasColumnName("CHECKER_REMARK_MSG")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("チェッカーリマークメッセージ");

                entity.Property(e => e.ClearancePermitDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CLEARANCE_PERMIT_DT")
                    .HasComment("卸コンテナ許可日");

                entity.Property(e => e.ConisigneeNm)
                    .HasMaxLength(175)
                    .HasColumnName("CONISIGNEE_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("CONISIGNEE");

                entity.Property(e => e.CscPlateSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CSC_PLATE_SW")
                    .HasDefaultValueSql("((0))")
                    .HasComment("CSCプレート有無");

                entity.Property(e => e.CustomsClearanceSw)
                    .HasMaxLength(1)
                    .HasColumnName("CUSTOMS_CLEARANCE_SW")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("通関有無");

                entity.Property(e => e.CustomsSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CUSTOMS_SW")
                    .HasDefaultValueSql("((0))")
                    .HasComment("マル関有無");

                entity.Property(e => e.DeliveryReceiptNm)
                    .HasMaxLength(20)
                    .HasColumnName("DELIVERY_RECEIPT_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("搬入出場所");

                entity.Property(e => e.Dist)
                    .HasMaxLength(3)
                    .HasColumnName("DIST")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISTコード");

                entity.Property(e => e.DistLockSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("DIST_LOCK_SW")
                    .HasDefaultValueSql("((0))")
                    .HasComment("DIST搬出ロック情報");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISCHARGING VOYAGE NO");

                entity.Property(e => e.EirNo)
                    .HasMaxLength(10)
                    .HasColumnName("EIR_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("EIR番号");

                entity.Property(e => e.EmptyStockPointNm)
                    .HasMaxLength(10)
                    .HasColumnName("EMPTY_STOCK_POINT_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("空蔵置場所");

                entity.Property(e => e.ExportLockSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("EXPORT_LOCK_SW")
                    .HasDefaultValueSql("((0))")
                    .HasComment("本船積みロック情報");

                entity.Property(e => e.FfContainreNo)
                    .HasMaxLength(13)
                    .HasColumnName("FF_CONTAINRE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("FF代表コンテナ番号");

                entity.Property(e => e.FinalDestinationNm)
                    .HasMaxLength(20)
                    .HasColumnName("FINAL_DESTINATION_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DEST");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("実入／空種別コード");

                entity.Property(e => e.GateDamageContents)
                    .HasMaxLength(2040)
                    .IsUnicode(false)
                    .HasColumnName("GATE_DAMAGE_CONTENTS")
                    .HasComment("ゲート入力ダメージ");

                entity.Property(e => e.GateInoutClassNm)
                    .HasMaxLength(3)
                    .HasColumnName("GATE_INOUT_CLASS_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("IN/OUT区分");

                entity.Property(e => e.GateLaneNo)
                    .HasMaxLength(2)
                    .HasColumnName("GATE_LANE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("受付ゲートレーン番号");

                entity.Property(e => e.GatePersonInChargNm)
                    .HasMaxLength(16)
                    .HasColumnName("GATE_PERSON_IN_CHARG_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲート担当者");

                entity.Property(e => e.GrossWeight)
                    .HasMaxLength(4)
                    .HasColumnName("GROSS_WEIGHT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("総重量");

                entity.Property(e => e.InDt)
                    .HasColumnType("datetime")
                    .HasColumnName("IN_DT")
                    .HasComment("搬入日(蔵置日)");

                entity.Property(e => e.InlandCarrierNm)
                    .HasMaxLength(15)
                    .HasColumnName("INLAND_CARRIER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("INLAND CARRIER");

                entity.Property(e => e.InlandPlaceNm)
                    .HasMaxLength(15)
                    .HasColumnName("INLAND_PLACE_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("INLAND PLACE");

                entity.Property(e => e.InoutClassCd)
                    .HasMaxLength(2)
                    .HasColumnName("INOUT_CLASS_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("INOUT作業種別");

                entity.Property(e => e.InoutManageDt)
                    .HasMaxLength(14)
                    .HasColumnName("INOUT_MANAGE_DT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("INOUT処理日時");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING VOYAGE NO");

                entity.Property(e => e.LeaserCodeId)
                    .HasMaxLength(4)
                    .HasColumnName("LEASER_CODE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("リース会社コード");

                entity.Property(e => e.Line)
                    .HasMaxLength(11)
                    .HasColumnName("LINE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LINE");

                entity.Property(e => e.MgsetNumberNm)
                    .HasMaxLength(20)
                    .HasColumnName("MGSET_NUMBER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("MG SET番号");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.OutScheduleDt)
                    .HasColumnType("datetime")
                    .HasColumnName("OUT_SCHEDULE_DT")
                    .HasComment("搬出予定日");

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .HasColumnName("PLACARD_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プラカード番号");

                entity.Property(e => e.PlaceOfReceipt)
                    .HasMaxLength(5)
                    .HasColumnName("PLACE_OF_RECEIPT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.PlugOnOffFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("PLUG_ON_OFF_FLG")
                    .HasComment("電源プラグON/OFFフラグ(0:OFF,1:仮ON,2:ON)");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("POD");

                entity.Property(e => e.Pod5digit)
                    .HasMaxLength(5)
                    .HasColumnName("POD_5DIGIT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.Podgroup)
                    .HasMaxLength(5)
                    .HasColumnName("PODGROUP")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("代表POD");

                entity.Property(e => e.Podgroup5digit)
                    .HasMaxLength(5)
                    .HasColumnName("PODGROUP_5DIGIT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.Pol)
                    .HasMaxLength(5)
                    .HasColumnName("POL")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("POL");

                entity.Property(e => e.Pol5digit)
                    .HasMaxLength(5)
                    .HasColumnName("POL_5DIGIT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.PositioningNo)
                    .HasMaxLength(35)
                    .HasColumnName("POSITIONING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.PurposeOfGateInoutId)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("PURPOSE_OF_GATE_INOUT_ID")
                    .HasDefaultValueSql("((0))")
                    .HasComment("搬出入目的コード");

                entity.Property(e => e.Rank)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("RANK")
                    .IsFixedLength()
                    .HasComment("ランクコード");

                entity.Property(e => e.RankChangedDt)
                    .HasColumnType("datetime")
                    .HasColumnName("RANK_CHANGED_DT")
                    .HasComment("ランク変更日時");

                entity.Property(e => e.RankLockSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("RANK_LOCK_SW")
                    .HasComment("コンテナ指定での搬出ロック情報（0：アンロック、１：ロック）");

                entity.Property(e => e.Remark1)
                    .HasMaxLength(64)
                    .HasColumnName("REMARK1")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("特記事項１");

                entity.Property(e => e.Remark2)
                    .HasMaxLength(64)
                    .HasColumnName("REMARK2")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("特記事項２");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(128)
                    .HasColumnName("REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("特記事項３");

                entity.Property(e => e.RepairFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REPAIR_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("修理場フラグ");

                entity.Property(e => e.RepairSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REPAIR_SW")
                    .HasDefaultValueSql("((0))")
                    .HasComment("修理有無");

                entity.Property(e => e.ReserveNo)
                    .HasMaxLength(9)
                    .HasColumnName("RESERVE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.ReturnPlaceNm)
                    .HasMaxLength(15)
                    .HasColumnName("RETURN_PLACE_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("返却／持込場所");

                entity.Property(e => e.SealNumber1Nm)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL_NUMBER1_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("シール番号１");

                entity.Property(e => e.SealNumber2Nm)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL_NUMBER2_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("シール番号２");

                entity.Property(e => e.SealNumber3Nm)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER3_NM")
                    .IsFixedLength()
                    .HasComment("シール番号３");

                entity.Property(e => e.SealSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("SEAL_SW")
                    .HasDefaultValueSql("((0))")
                    .HasComment("SEAL　MISSING");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8)
                    .HasColumnName("SET_REEFER_TEMP")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("リーファ設定温度");

                entity.Property(e => e.ShipperNm)
                    .HasMaxLength(175)
                    .HasColumnName("SHIPPER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("SHIPPER");

                entity.Property(e => e.StockCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("STOCK_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("在庫フラグ");

                entity.Property(e => e.TranshipClassId)
                    .HasMaxLength(1)
                    .HasColumnName("TRANSHIP_CLASS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("L/F区分");

                entity.Property(e => e.UdOdId)
                    .HasMaxLength(2)
                    .HasColumnName("UD_OD_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("UD/OD");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VegetableInspectionKbn)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VEGETABLE_INSPECTION_KBN")
                    .HasDefaultValueSql("((0))")
                    .HasComment("植検フラグ");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船社ID");

                entity.Property(e => e.WashInFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WASH_IN_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("水洗いフラグ");
            });

            modelBuilder.Entity<CtstContainerLocation>(entity =>
            {
                entity.HasKey(e => new { e.ContainerNo, e.BerthId, e.Location, e.StoragestatusCd });

                entity.ToTable("CTST_CONTAINER_LOCATION");

                entity.HasComment("コンテナロケーション情報");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナロケーション情報");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースＩＤ");

                entity.Property(e => e.Location)
                    .HasMaxLength(16)
                    .HasColumnName("LOCATION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ロケーション");

                entity.Property(e => e.StoragestatusCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STORAGESTATUS_CD")
                    .HasComment("蔵置ステータスコード");

                entity.Property(e => e.OdrId)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ODR_ID");

                entity.Property(e => e.SetDt)
                    .HasColumnType("datetime")
                    .HasColumnName("SET_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("設定日時");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ターミナル オペレータID");
            });

            modelBuilder.Entity<CtstContainerPlugHist>(entity =>
            {
                entity.HasKey(e => e.DbSeq);

                entity.ToTable("CTST_CONTAINER_PLUG_HIST");

                entity.HasComment("コンテナ電源プラグON/OFF切替履歴");

                entity.Property(e => e.DbSeq)
                    .HasColumnType("numeric(20, 0)")
                    .ValueGeneratedOnAdd()
                    .HasColumnName("DB_SEQ")
                    .HasComment("履歴のユニークキー");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.PlugOnOffFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("PLUG_ON_OFF_FLG")
                    .HasComment("電源プラグ状態(0:OFF,1:ON)");

                entity.Property(e => e.TerminalId)
                    .HasMaxLength(10)
                    .HasColumnName("TERMINAL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("操作端末");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DBの更新日時");
            });

            modelBuilder.Entity<CtstCtsexclusive>(entity =>
            {
                entity.HasKey(e => e.ExclusiveSts);

                entity.ToTable("CTST_CTSEXCLUSIVE");

                entity.HasComment("V.P － CTS 排他");

                entity.Property(e => e.ExclusiveSts)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("EXCLUSIVE_STS")
                    .HasComment("排他状態");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コメント");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtstDcSwitch>(entity =>
            {
                entity.HasKey(e => e.ModeCode);

                entity.ToTable("CTST_DC_SWITCH");

                entity.HasComment("DC動作モード管理テーブル");

                entity.Property(e => e.ModeCode)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("MODE_CODE")
                    .HasComment("現在の配車モード");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DBの更新日時");
            });

            modelBuilder.Entity<CtstDispatchCondition>(entity =>
            {
                entity.HasKey(e => new { e.VehiclekindCd, e.ModeCode });

                entity.ToTable("CTST_DISPATCH_CONDITION");

                entity.HasComment("配車条件管理テーブル");

                entity.Property(e => e.VehiclekindCd)
                    .HasMaxLength(2)
                    .HasColumnName("VEHICLEKIND_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車両種別(TC or TL)");

                entity.Property(e => e.ModeCode)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("MODE_CODE")
                    .HasComment("配車モード(1:通常時(昼用),2:夜用)");

                entity.Property(e => e.BayTransitTime)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("BAY_TRANSIT_TIME")
                    .HasComment("ベイ通過時間(秒)");

                entity.Property(e => e.CheckBeforeVehicle)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CHECK_BEFORE_VEHICLE")
                    .HasComment("前回配車車両のチェックを行うかどうか(0:行わない、1:行う)");

                entity.Property(e => e.CostBaseMode)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("COST_BASE_MODE")
                    .HasComment("コストベース配車の動作モード(0:作業発行順、1:現在地優先)");

                entity.Property(e => e.DispatchGate)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("DISPATCH_GATE")
                    .HasComment("通常配車(ゲート)を行うかどうか(0:行わない,1:行う)");

                entity.Property(e => e.DispatchShift)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("DISPATCH_SHIFT")
                    .HasComment("通常配車(シフト)を行うかどうか(0:行わない,1:行う)");

                entity.Property(e => e.DispatchVessel)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("DISPATCH_VESSEL")
                    .HasComment("通常配車(本船)を行うかどうか(0:行わない,1:行う)");

                entity.Property(e => e.EmptyVehicleBorder)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("EMPTY_VEHICLE_BORDER")
                    .HasComment("空車両として扱う基準作業数");

                entity.Property(e => e.EmptyVehicleWaitingTime)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("EMPTY_VEHICLE_WAITING_TIME")
                    .HasComment("空車両として扱う最終作業完了時からの経過時間(0の場合は無効)");

                entity.Property(e => e.ExcludedBays)
                    .HasMaxLength(256)
                    .HasColumnName("EXCLUDED_BAYS")
                    .HasDefaultValueSql("(' ')")
                    .HasComment("配車除外ベイ一覧(一覧に含まれるベイ上に存在する車両は配車対象外となる)");

                entity.Property(e => e.ExcludedSingleLaneWorks)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("EXCLUDED_SINGLE_LANE_WORKS")
                    .HasComment("レーン単位での他車両作業取得処理で単一レーンや作業順で先頭レーンの作業は除外する(0:除外しない、1:除外する)");

                entity.Property(e => e.LaneChangeTime)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("LANE_CHANGE_TIME")
                    .HasComment("レーン変更調整時間(秒)");

                entity.Property(e => e.LaneTransitTime)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("LANE_TRANSIT_TIME")
                    .HasComment("レーン通過時間(秒)");

                entity.Property(e => e.MoveAdjustTime)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("MOVE_ADJUST_TIME")
                    .HasComment("移動調整時間(秒)");

                entity.Property(e => e.NeedEmptyVehicleBorder)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("NEED_EMPTY_VEHICLE_BORDER")
                    .HasComment("空車両優先配車を行う基準作業数");

                entity.Property(e => e.NeedEmptyVehicleRange)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("NEED_EMPTY_VEHICLE_RANGE")
                    .HasComment("空車両優先配車を行う基準ベイ範囲(作業位置がベイ範囲内の場合は空車両検索を行わない)");

                entity.Property(e => e.PickingTime)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("PICKING_TIME")
                    .HasComment("取出作業時間(秒)");

                entity.Property(e => e.PrioritizeOnReeferPlant)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("PRIORITIZE_ON_REEFER_PLANT")
                    .HasComment("リーファ・植検レーンの優先配車を行うかどうか(0:行わない、1:行う)");

                entity.Property(e => e.PriorityRange)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("PRIORITY_RANGE")
                    .HasComment("優先作業範囲(ベイ数)");

                entity.Property(e => e.ReassignEmptyVehicle)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REASSIGN_EMPTY_VEHICLE")
                    .HasComment("他レーン作業の空車両再分配を行うかどうか(0:行わない、1:行う)");

                entity.Property(e => e.ReassignNormal)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REASSIGN_NORMAL")
                    .HasComment("通常再配車を行うかどうか(0:行わない,1:行う)");

                entity.Property(e => e.ReassignOnChangeLane)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REASSIGN_ON_CHANGE_LANE")
                    .HasComment("レーン変更時に作業の再割当てを行うかどうか(0:行わない,1:行う)");

                entity.Property(e => e.ReassignOnEndWork)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REASSIGN_ON_END_WORK")
                    .HasComment("作業完了時に作業の再割当てを行うかどうか(0:行わない,1:行う)");

                entity.Property(e => e.ReassignOnMoveWork)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REASSIGN_ON_MOVE_WORK")
                    .HasComment("異なるギャングのMOVE保有時に作業の再割当てを行うかどうか(0:行わない,1:行う)");

                entity.Property(e => e.ReassignOnStartVehicle)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REASSIGN_ON_START_VEHICLE")
                    .HasComment("車両起動時に作業の再割当てを行うかどうか(0:行わない,1:行う)");

                entity.Property(e => e.ReassignOnStartWork)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REASSIGN_ON_START_WORK")
                    .HasComment("作業開始時に作業の再割当てを行うかどうか(0:行わない,1:行う)");

                entity.Property(e => e.RedispatchBaseTime)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("REDISPATCH_BASE_TIME")
                    .HasComment("再配車判定基準時間(秒)");

                entity.Property(e => e.RedispatchExcludedWorks)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("REDISPATCH_EXCLUDED_WORKS")
                    .HasComment("再配車時に対象外となる作業保持数");

                entity.Property(e => e.RedispatchHRange)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REDISPATCH_H_RANGE")
                    .HasComment("再配車時に車両を検索する横範囲");

                entity.Property(e => e.RedispatchVRange)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REDISPATCH_V_RANGE")
                    .HasComment("再配車時に車両を検索する縦範囲");

                entity.Property(e => e.SameLaneRange)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("SAME_LANE_RANGE")
                    .HasComment("同一レーンとして扱うブロック範囲");

                entity.Property(e => e.SameLaneRangeMsHolder)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("SAME_LANE_RANGE_MS_HOLDER")
                    .HasComment("ﾃﾞﾘﾊﾞﾘｰ優先配車範囲(MS保有車両)");

                entity.Property(e => e.SearchEmptyVehicle)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("SEARCH_EMPTY_VEHICLE")
                    .HasComment("空車両優先配車を行うかどうか(0:行わない、1:行う)");

                entity.Property(e => e.SelectableTimeAfterEnd)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("SELECTABLE_TIME_AFTER_END")
                    .HasComment("作業選択時に参照する作業実績の時間(秒数)(0指定の場合は処理無効)");

                entity.Property(e => e.SelectableTimeOnCrosslane)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("SELECTABLE_TIME_ON_CROSSLANE")
                    .HasComment("車両がクロスレーンに進入してから作業選択可能になるまでの時間(秒数)");

                entity.Property(e => e.ShiftPriorityRange)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("SHIFT_PRIORITY_RANGE")
                    .HasComment("同一レーン配車時にシフト優先配車対象となる範囲(ベイ数)");

                entity.Property(e => e.ShiftSplitRange)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("SHIFT_SPLIT_RANGE")
                    .HasComment("シフト作業分割基準範囲(ベイ数)");

                entity.Property(e => e.StackingTime)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("STACKING_TIME")
                    .HasComment("蔵置作業時間(秒)");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DBの更新日時");

                entity.Property(e => e.VesselPriorityRange)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("VESSEL_PRIORITY_RANGE")
                    .HasComment("本船作業保有車両へのﾃﾞﾘﾊﾞﾘｰ配車可能作業範囲(ベイ数)");

                entity.Property(e => e.VesselWorkResultTime)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("VESSEL_WORK_RESULT_TIME")
                    .HasComment("本船作業中判定用の実績時間範囲(秒数)");
            });

            modelBuilder.Entity<CtstDispatchHist>(entity =>
            {
                entity.HasKey(e => new { e.OperationIndex, e.HistoryIndex });

                entity.ToTable("CTST_DISPATCH_HIST");

                entity.HasComment("配車履歴管理テーブル");

                entity.Property(e => e.OperationIndex)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("OPERATION_INDEX")
                    .HasComment("操作履歴管理用Index");

                entity.Property(e => e.HistoryIndex)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("HISTORY_INDEX")
                    .HasComment("同一作業履歴内のIndex");

                entity.Property(e => e.FromTo)
                    .HasMaxLength(1)
                    .HasColumnName("FROM_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("From/To種別(F:From,T:To)");

                entity.Property(e => e.Note)
                    .HasMaxLength(128)
                    .HasColumnName("NOTE")
                    .HasComment("備考");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DBの更新日時");
            });

            modelBuilder.Entity<CtstDispatchRouteHist>(entity =>
            {
                entity.HasKey(e => new { e.OperationIndex, e.VehicleId, e.RouteIndex });

                entity.ToTable("CTST_DISPATCH_ROUTE_HIST");

                entity.HasComment("作業別配車履歴管理テーブル");

                entity.Property(e => e.OperationIndex)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("OPERATION_INDEX")
                    .HasComment("操作履歴管理用Index");

                entity.Property(e => e.VehicleId)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車両ID");

                entity.Property(e => e.RouteIndex)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("ROUTE_INDEX")
                    .HasComment("経路情報登録順Index");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.DbSeq)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("DB_SEQ")
                    .HasComment("移動先作業予定のDB_SEQ");

                entity.Property(e => e.GoalLocation)
                    .HasMaxLength(6)
                    .HasColumnName("GOAL_LOCATION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゴール位置");

                entity.Property(e => e.OdrId)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("移動先作業予定のODR_ID(From作業の場合ODR_ID_FROM,To作業の場合ODR_ID_TO)");

                entity.Property(e => e.Route)
                    .HasMaxLength(500)
                    .HasColumnName("ROUTE")
                    .HasComment("経路情報");

                entity.Property(e => e.StartLocation)
                    .HasMaxLength(6)
                    .HasColumnName("START_LOCATION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("スタート位置");

                entity.Property(e => e.TotalCost)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("TOTAL_COST")
                    .HasComment("コスト");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DBの更新日時");
            });

            modelBuilder.Entity<CtstDispatchVehicleHist>(entity =>
            {
                entity.HasKey(e => new { e.OperationIndex, e.FromTo, e.VehicleId });

                entity.ToTable("CTST_DISPATCH_VEHICLE_HIST");

                entity.HasComment("車両別配車履歴管理テーブル");

                entity.Property(e => e.OperationIndex)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("OPERATION_INDEX")
                    .HasComment("操作履歴管理用Index");

                entity.Property(e => e.FromTo)
                    .HasMaxLength(1)
                    .HasColumnName("FROM_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("From/To種別(F:From,T:To)");

                entity.Property(e => e.VehicleId)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車両ID");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業発生時のバースID");

                entity.Property(e => e.Note)
                    .HasMaxLength(128)
                    .HasColumnName("NOTE")
                    .HasComment("備考");

                entity.Property(e => e.PositionInfo)
                    .HasMaxLength(5)
                    .HasColumnName("POSITION_INFO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業発生時の車両位置");

                entity.Property(e => e.Route)
                    .HasMaxLength(500)
                    .HasColumnName("ROUTE")
                    .HasComment("経路情報");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DBの更新日時");

                entity.Property(e => e.VehicleStatusCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("VEHICLE_STATUS_CD")
                    .HasComment("作業発生時の車両状態コード");
            });

            modelBuilder.Entity<CtstDispatchWorkHist>(entity =>
            {
                entity.HasKey(e => new { e.OperationIndex, e.VehicleId, e.DbSeq, e.OdrId });

                entity.ToTable("CTST_DISPATCH_WORK_HIST");

                entity.HasComment("作業別配車履歴管理テーブル");

                entity.Property(e => e.OperationIndex)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("OPERATION_INDEX")
                    .HasComment("操作履歴管理用Index");

                entity.Property(e => e.VehicleId)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業保持している車両ID");

                entity.Property(e => e.DbSeq)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("DB_SEQ")
                    .HasComment("DB_SEQ");

                entity.Property(e => e.OdrId)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業予定のODR_ID(From作業の場合ODR_ID_FROM,To作業の場合ODR_ID_TO)");

                entity.Property(e => e.AlterGantryCraneId)
                    .HasMaxLength(4)
                    .HasColumnName("ALTER_GANTRY_CRANE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ガントリークレーンID");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.CargohandringIssueClass)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CARGOHANDRING_ISSUE_CLASS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("発行ステータス");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("揚げVoyage");

                entity.Property(e => e.FromTo)
                    .HasMaxLength(1)
                    .HasColumnName("FROM_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("From/To種別(F:From,T:To)");

                entity.Property(e => e.FromVehicleStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("FROM_VEHICLE_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("From車両作業状態");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("積みVoyage");

                entity.Property(e => e.LocationFrom)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("Fromロケーション");

                entity.Property(e => e.LocationTo)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("Toロケーション");

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .HasColumnName("OPERATIONKIND_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業種別");

                entity.Property(e => e.PrivateOperationkindFrom)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プライベート作業種別(From)");

                entity.Property(e => e.PrivateOperationkindTo)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プライベート作業種別(To)");

                entity.Property(e => e.RehandlingCount)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REHANDLING_COUNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("荷繰り本数");

                entity.Property(e => e.ToVehicleStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TO_VEHICLE_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("To車両作業状態");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DBの更新日時");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.WorkStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WORK_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("作業ステータス");
            });

            modelBuilder.Entity<CtstDsStackarea>(entity =>
            {
                entity.HasKey(e => new { e.BerthId, e.Lane, e.Block, e.Bay, e.RowNo, e.Tire });

                entity.ToTable("CTST_DS_STACKAREA");

                entity.HasComment("揚げ予定エリア情報");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("BERTH ID");

                entity.Property(e => e.Lane)
                    .HasMaxLength(1)
                    .HasColumnName("LANE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LANE");

                entity.Property(e => e.Block)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("BLOCK")
                    .HasComment("BLOCK");

                entity.Property(e => e.Bay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BAY")
                    .HasComment("BAY");

                entity.Property(e => e.RowNo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("ROW_NO")
                    .HasComment("ROW");

                entity.Property(e => e.Tire)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TIRE")
                    .HasComment("TIRE");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("エリアを使用する本船の揚Voyage");

                entity.Property(e => e.RegistDt)
                    .HasColumnType("datetime")
                    .HasColumnName("REGIST_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("揚げエリアを設定した日時");

                entity.Property(e => e.StackContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("STACK_CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("エリアを使用する揚げコンテナのサイズ");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("エリアを使用する本船の本船ID");
            });

            modelBuilder.Entity<CtstEirresult>(entity =>
            {
                entity.HasKey(e => e.EirNo);

                entity.ToTable("CTST_EIRRESULT");

                entity.HasComment("EIR 実績");

                entity.Property(e => e.EirNo)
                    .HasMaxLength(10)
                    .HasColumnName("EIR_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("EIR番号");

                entity.Property(e => e.BlNumberNm)
                    .HasMaxLength(20)
                    .HasColumnName("BL_NUMBER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("BL No");

                entity.Property(e => e.BlRemarks)
                    .HasMaxLength(20)
                    .HasColumnName("BL_REMARKS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("B/L REMARKS");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(20)
                    .HasColumnName("BOOKING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("BOOKING NO");

                entity.Property(e => e.CarryintagBookingNo)
                    .HasMaxLength(16)
                    .HasColumnName("CARRYINTAG_BOOKING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("搬入票 BOOKING番号");

                entity.Property(e => e.CarryintagContainerKind)
                    .HasMaxLength(3)
                    .HasColumnName("CARRYINTAG_CONTAINER_KIND")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("搬入票 貨物種類");

                entity.Property(e => e.CarryintagDest)
                    .HasMaxLength(20)
                    .HasColumnName("CARRYINTAG_DEST")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("搬入票 仕向地");

                entity.Property(e => e.CarryintagDgImoUn)
                    .HasMaxLength(15)
                    .HasColumnName("CARRYINTAG_DG_IMO_UN")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("搬入票 DG IMO/UN");

                entity.Property(e => e.CarryintagFlg)
                    .HasMaxLength(1)
                    .HasColumnName("CARRYINTAG_FLG")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("搬入票 有無");

                entity.Property(e => e.CarryintagPod)
                    .HasMaxLength(20)
                    .HasColumnName("CARRYINTAG_POD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("搬入票 揚港");

                entity.Property(e => e.CarryintagSealNumber1)
                    .HasMaxLength(15)
                    .HasColumnName("CARRYINTAG_SEAL_NUMBER1")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("搬入票 シール番号1");

                entity.Property(e => e.CarryintagSealNumber2)
                    .HasMaxLength(15)
                    .HasColumnName("CARRYINTAG_SEAL_NUMBER2")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("搬入票 シール番号2");

                entity.Property(e => e.CarryintagSetReeferTemp)
                    .HasMaxLength(15)
                    .HasColumnName("CARRYINTAG_SET_REEFER_TEMP")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("搬入票 設定温度");

                entity.Property(e => e.ChassisBogieFlg)
                    .HasMaxLength(1)
                    .HasColumnName("CHASSIS_BOGIE_FLG")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("CHASSIS/BOGIE（シャーシ/ボギー）");

                entity.Property(e => e.ChassisBogieNo)
                    .HasMaxLength(20)
                    .HasColumnName("CHASSIS_BOGIE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("CHASSIS/BOGIE NO.（シャーシー、ボギー番号）");

                entity.Property(e => e.CleaningCleanFlg)
                    .HasMaxLength(1)
                    .HasColumnName("CLEANING_CLEAN_FLG")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("CLEANING(クリーニング）関係 CLEAN");

                entity.Property(e => e.CleaningToCleanedFlg)
                    .HasMaxLength(1)
                    .HasColumnName("CLEANING_TO_CLEANED_FLG")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("CLEANING(クリーニング）関係 TO BE CLEANED");

                entity.Property(e => e.Condition)
                    .HasMaxLength(4)
                    .HasColumnName("CONDITION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("CONDITION");

                entity.Property(e => e.ConisigneeNm)
                    .HasMaxLength(20)
                    .HasColumnName("CONISIGNEE_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("荷主名");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("HEIGHT");

                entity.Property(e => e.ContainerKind)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_KIND")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナKINDマテリアル");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナサイズ");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナタイプ");

                entity.Property(e => e.CustomInFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CUSTOM_IN_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("税関 IN");

                entity.Property(e => e.CustomOutFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CUSTOM_OUT_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("税関 OUT");

                entity.Property(e => e.DamagedFlg)
                    .HasMaxLength(1)
                    .HasColumnName("DAMAGED_FLG")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("0：No checked/1：checked");

                entity.Property(e => e.DamegeDefectiveFlg)
                    .HasMaxLength(1)
                    .HasColumnName("DAMEGE_DEFECTIVE_FLG")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DAMEGE(損傷）関係 DEFECTIVE");

                entity.Property(e => e.DamegeSoundFlg)
                    .HasMaxLength(1)
                    .HasColumnName("DAMEGE_SOUND_FLG")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DAMEGE(損傷）関係 SOUND");

                entity.Property(e => e.DeliveryReceiptNm)
                    .HasMaxLength(20)
                    .HasColumnName("DELIVERY_RECEIPT_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("搬入出場所");

                entity.Property(e => e.DistCodeNm)
                    .HasMaxLength(3)
                    .HasColumnName("DIST_CODE_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DIST CODE");

                entity.Property(e => e.EirPublisherNm)
                    .HasMaxLength(16)
                    .HasColumnName("EIR_PUBLISHER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("EIR 発行者");

                entity.Property(e => e.EntryTimeDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ENTRY_TIME_DT")
                    .HasComment("受付日時");

                entity.Property(e => e.ExportInFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("EXPORT_IN_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("EXPORT IN");

                entity.Property(e => e.ExportOutFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("EXPORT_OUT_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("EXPORT OUT");

                entity.Property(e => e.FinalDestinationNm)
                    .HasMaxLength(50)
                    .HasColumnName("FINAL_DESTINATION_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DEST");

                entity.Property(e => e.GateInoutClassNm)
                    .HasMaxLength(3)
                    .HasColumnName("GATE_INOUT_CLASS_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("IN/OUT区分");

                entity.Property(e => e.GateLaneNo)
                    .HasMaxLength(2)
                    .HasColumnName("GATE_LANE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("受付ゲート レーン番号");

                entity.Property(e => e.GateOperator)
                    .HasMaxLength(16)
                    .HasColumnName("GATE_OPERATOR")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲート担当者");

                entity.Property(e => e.GrossWeight)
                    .HasMaxLength(6)
                    .HasColumnName("GROSS_WEIGHT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("総重量");

                entity.Property(e => e.ImportInFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("IMPORT_IN_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("IMPORT IN");

                entity.Property(e => e.ImportOutFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("IMPORT_OUT_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("IMPORT OUT");

                entity.Property(e => e.InlandCarrierNm)
                    .HasMaxLength(15)
                    .HasColumnName("INLAND_CARRIER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("INLAND CARRIER");

                entity.Property(e => e.InlandPlaceNm)
                    .HasMaxLength(15)
                    .HasColumnName("INLAND_PLACE_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("INLAND PLACE");

                entity.Property(e => e.InoutDt)
                    .HasMaxLength(20)
                    .HasColumnName("INOUT_DT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("搬出入日時");

                entity.Property(e => e.LoadingPort)
                    .HasMaxLength(20)
                    .HasColumnName("LOADING_PORT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING PORT");

                entity.Property(e => e.LocalFeeder)
                    .HasMaxLength(1)
                    .HasColumnName("LOCAL_FEEDER")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ローカル/フィーダ(L:LOCAL,F:FEEDER)");

                entity.Property(e => e.MaxGross)
                    .HasMaxLength(5)
                    .HasColumnName("MAX_GROSS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ最大重量(自重含む)(KGS)");

                entity.Property(e => e.PlaceOfReceiptNm)
                    .HasMaxLength(60)
                    .HasColumnName("PLACE_OF_RECEIPT_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("仕向港");

                entity.Property(e => e.PodNm)
                    .HasMaxLength(20)
                    .HasColumnName("POD_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("POD名称");

                entity.Property(e => e.PolDest)
                    .HasMaxLength(15)
                    .HasColumnName("POL_DEST")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("PLACE OF DEPARTURE（出発地）DESTINATION（仕向地）");

                entity.Property(e => e.PolNm)
                    .HasMaxLength(20)
                    .HasColumnName("POL_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("POL名称");

                entity.Property(e => e.PrintCount)
                    .HasMaxLength(2)
                    .HasColumnName("PRINT_COUNT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("EIR出力枚数");

                entity.Property(e => e.PurposeOfGateInout)
                    .HasMaxLength(1)
                    .HasColumnName("PURPOSE_OF_GATE_INOUT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("PURPOSE　OF GATE-IN/OUT");

                entity.Property(e => e.ReeferUnitFlg)
                    .HasMaxLength(1)
                    .HasColumnName("REEFER_UNIT_FLG")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("REEFER UNIT（冷凍装置）");

                entity.Property(e => e.RemarksCnt)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("REMARKS_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("適用繰り返し回数");

                entity.Property(e => e.RemarksInf)
                    .HasMaxLength(2520)
                    .HasColumnName("REMARKS_INF")
                    .HasComment("適用");

                entity.Property(e => e.ReturnPlaceNm)
                    .HasMaxLength(15)
                    .HasColumnName("RETURN_PLACE_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("返却／持込場所");

                entity.Property(e => e.ReturnStatus)
                    .HasMaxLength(20)
                    .HasColumnName("RETURN_STATUS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("RETURN STATUS（返却状態）");

                entity.Property(e => e.ScheduledReturnDt)
                    .HasMaxLength(20)
                    .HasColumnName("SCHEDULED_RETURN_DT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("SCHEDULED RETURN DATETIME（返却予定日）");

                entity.Property(e => e.SealNumber1Nm)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL_NUMBER1_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("シール番号１");

                entity.Property(e => e.SealNumber2Nm)
                    .HasMaxLength(15)
                    .HasColumnName("SEAL_NUMBER2_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("シール番号２");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8)
                    .HasColumnName("SET_REEFER_TEMP")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("リーファ設定温度");

                entity.Property(e => e.SetReeferTempPre)
                    .HasMaxLength(8)
                    .HasColumnName("SET_REEFER_TEMP_PRE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("REEFER TEMPERATURE（冷凍温度） PRESENT");

                entity.Property(e => e.SetReeferTempSet)
                    .HasMaxLength(8)
                    .HasColumnName("SET_REEFER_TEMP_SET")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("REEFER TEMPERATURE（冷凍温度） SETTING");

                entity.Property(e => e.Sheetname)
                    .HasMaxLength(20)
                    .HasColumnName("SHEETNAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("票名称");

                entity.Property(e => e.ShipperNm)
                    .HasMaxLength(20)
                    .HasColumnName("SHIPPER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("SHIPPER");

                entity.Property(e => e.Status)
                    .HasMaxLength(20)
                    .HasColumnName("STATUS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("STATUS");

                entity.Property(e => e.TareWeight)
                    .HasMaxLength(4)
                    .HasColumnName("TARE_WEIGHT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ自重(KGS)");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ターミナルオペレータＩＤ");

                entity.Property(e => e.TranshipClassNm)
                    .HasMaxLength(6)
                    .HasColumnName("TRANSHIP_CLASS_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("T/S区分名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VanInFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VAN_IN_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("VAN IN");

                entity.Property(e => e.VanOutFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VAN_OUT_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("VAN OUT");

                entity.Property(e => e.VesselNm)
                    .HasMaxLength(25)
                    .HasColumnName("VESSEL_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船名");

                entity.Property(e => e.VesselVoyageNoNm)
                    .HasMaxLength(40)
                    .HasColumnName("VESSEL_VOYAGE_NO_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("VESSEL VOYAGE NO");

                entity.Property(e => e.VesselownerNm)
                    .HasMaxLength(35)
                    .HasColumnName("VESSELOWNER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("オペレータ船社名");

                entity.Property(e => e.VoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("VoyageNo");

                entity.Property(e => e.YardLocationDistCodeNm)
                    .HasMaxLength(9)
                    .HasColumnName("YARD_LOCATION_DIST_CODE_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ヤード ロケーション");

                entity.Property(e => e.YardLocationNm)
                    .HasMaxLength(6)
                    .HasColumnName("YARD_LOCATION_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("YARD LOCATION");
            });

            modelBuilder.Entity<CtstErrLog>(entity =>
            {
                entity.HasKey(e => e.ErrSeq);

                entity.ToTable("CTST_ERR_LOG");

                entity.HasComment("エラーログテーブル");

                entity.Property(e => e.ErrSeq)
                    .HasColumnType("numeric(38, 0)")
                    .HasColumnName("ERR_SEQ")
                    .HasComment("シーケンス");

                entity.Property(e => e.CreYmd)
                    .HasMaxLength(24)
                    .HasColumnName("CRE_YMD")
                    .HasComment("処理発生日時");

                entity.Property(e => e.ErrData)
                    .HasMaxLength(4000)
                    .HasColumnName("ERR_DATA");

                entity.Property(e => e.ErrMsg)
                    .HasMaxLength(1000)
                    .HasColumnName("ERR_MSG")
                    .HasComment("エラーメッセージ");

                entity.Property(e => e.OpNm)
                    .HasMaxLength(40)
                    .HasColumnName("OP_NM")
                    .HasComment("業務名");

                entity.Property(e => e.StdNm)
                    .HasMaxLength(30)
                    .HasColumnName("STD_NM")
                    .HasComment("エラーデータ");
            });

            modelBuilder.Entity<CtstGateWorkStatus>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CTST_GATE_WORK_STATUS");

                entity.HasComment("ゲート作業状況");

                entity.Property(e => e.FullEmptyType)
                    .HasMaxLength(2)
                    .HasColumnName("FULL_EMPTY_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("空/実種別 0:空,1:実");

                entity.Property(e => e.GateLaneNo)
                    .HasMaxLength(2)
                    .HasColumnName("GATE_LANE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("要求ゲート レーン番号");

                entity.Property(e => e.IndicateFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("INDICATE_FLG")
                    .HasComment("通知済みフラグ 0:通知済み,1:未通知");

                entity.Property(e => e.InoutType)
                    .HasMaxLength(1)
                    .HasColumnName("INOUT_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("IN/OUT 種別 1:IN ゲート,2:OUT ゲート");

                entity.Property(e => e.Status)
                    .HasMaxLength(1)
                    .HasColumnName("STATUS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("開始/終了状態 0:終了,1:開始");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DB更新日付");
            });

            modelBuilder.Entity<CtstHelthcheck>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CTST_HELTHCHECK");

                entity.HasComment("DB ヘルス チェック");

                entity.Property(e => e.CheckData)
                    .HasMaxLength(10)
                    .HasColumnName("CHECK_DATA")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("CHECK_DATA");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<CtstLdStatistic>(entity =>
            {
                entity.HasKey(e => new { e.Line, e.VesselId, e.ContainerSize, e.ContainerType, e.FreightformCd, e.Podgroup });

                entity.ToTable("CTST_LD_STATISTICS");

                entity.HasComment("過去本船積み情報");

                entity.Property(e => e.Line)
                    .HasMaxLength(20)
                    .HasColumnName("LINE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LINE");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナサイズ");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナタイプ");

                entity.Property(e => e.FreightformCd)
                    .HasMaxLength(1)
                    .HasColumnName("FREIGHTFORM_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("実入り/空種別");

                entity.Property(e => e.Podgroup)
                    .HasMaxLength(5)
                    .HasColumnName("PODGROUP")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("代表POD");

                entity.Property(e => e.SizetypeCount)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("SIZETYPE_COUNT")
                    .HasComment("サイズタイプ別本数");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船社ID");
            });

            modelBuilder.Entity<CtstMapDatum>(entity =>
            {
                entity.HasKey(e => new { e.MapId, e.ItemIndex });

                entity.ToTable("CTST_MAP_DATA");

                entity.HasComment("マップ表示用データ管理");

                entity.Property(e => e.MapId)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("MAP_ID")
                    .HasComment("所属するマップのID");

                entity.Property(e => e.ItemIndex)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("ITEM_INDEX")
                    .HasComment("アイテムを一意に識別するためのID");

                entity.Property(e => e.BackColor)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("BACK_COLOR")
                    .HasDefaultValueSql("((0))")
                    .HasComment("背景色");

                entity.Property(e => e.BackStyle)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("BACK_STYLE")
                    .HasDefaultValueSql("((0))")
                    .HasComment("背景表示モード(0:通常,1:透明)");

                entity.Property(e => e.BayFrom)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BAY_FROM")
                    .HasDefaultValueSql("((0))")
                    .HasComment("開始ベイ番号");

                entity.Property(e => e.BayPosition)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("BAY_POSITION")
                    .HasDefaultValueSql("((0))")
                    .HasComment("ベイ番号の表示位置(1:上,2:下,3:右,4:左)");

                entity.Property(e => e.BayTo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BAY_TO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("終了ベイ番号");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.Block)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("BLOCK")
                    .HasDefaultValueSql("((0))")
                    .HasComment("ブロック番号");

                entity.Property(e => e.BorderColor)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("BORDER_COLOR")
                    .HasDefaultValueSql("((0))")
                    .HasComment("枠線の表示色");

                entity.Property(e => e.BorderType)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("BORDER_TYPE")
                    .HasDefaultValueSql("((0))")
                    .HasComment("枠線の種類");

                entity.Property(e => e.BorderVisible)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("BORDER_VISIBLE")
                    .HasDefaultValueSql("((0))")
                    .HasComment("枠線の表示・非表示(0:表示,1:非表示)");

                entity.Property(e => e.BorderWidth)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BORDER_WIDTH")
                    .HasDefaultValueSql("((0))")
                    .HasComment("枠線の幅");

                entity.Property(e => e.DispUseClass)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("DISP_USE_CLASS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("エリア使用区分(1:ロケーション,2:バンプール,3:両方)");

                entity.Property(e => e.FacilityCode)
                    .HasMaxLength(10)
                    .HasColumnName("FACILITY_CODE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("施設コード");

                entity.Property(e => e.FacilityName)
                    .HasMaxLength(50)
                    .HasColumnName("FACILITY_NAME")
                    .HasDefaultValueSql("(' ')")
                    .HasComment("施設名称");

                entity.Property(e => e.FacilityShortName)
                    .HasMaxLength(20)
                    .HasColumnName("FACILITY_SHORT_NAME")
                    .HasDefaultValueSql("(' ')")
                    .HasComment("施設略称");

                entity.Property(e => e.FontColor)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("FONT_COLOR")
                    .HasDefaultValueSql("((0))")
                    .HasComment("文字色");

                entity.Property(e => e.FontSize)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("FONT_SIZE")
                    .HasDefaultValueSql("((0))")
                    .HasComment("フォントサイズ(pt)");

                entity.Property(e => e.HatchType)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("HATCH_TYPE")
                    .HasDefaultValueSql("((0))")
                    .HasComment("網掛けの種類");

                entity.Property(e => e.ItemType)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("ITEM_TYPE")
                    .HasComment("アイテムの種類（1:レーン、2:施設、3:その他 4：レーン名称）");

                entity.Property(e => e.Lane)
                    .HasMaxLength(2)
                    .HasColumnName("LANE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("レーン番号");

                entity.Property(e => e.MapBlock)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("MAP_BLOCK")
                    .HasDefaultValueSql("((0))")
                    .HasComment("マップ表示用のブロック番号");

                entity.Property(e => e.PositionX)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("POSITION_X")
                    .HasComment("X座標");

                entity.Property(e => e.PositionY)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("POSITION_Y")
                    .HasComment("Y座標");

                entity.Property(e => e.SizeHeight)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("SIZE_HEIGHT")
                    .HasComment("表示する高さ");

                entity.Property(e => e.SizeWidth)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("SIZE_WIDTH")
                    .HasComment("表示する幅");

                entity.Property(e => e.TextBackColor)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("TEXT_BACK_COLOR")
                    .HasDefaultValueSql("((0))")
                    .HasComment("文字の背景色");

                entity.Property(e => e.TextBackStyle)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TEXT_BACK_STYLE")
                    .HasDefaultValueSql("((0))")
                    .HasComment("文字背景表示モード(0:通常,1:透明)");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.Visible)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VISIBLE")
                    .HasComment("表示・非表示(0:表示,1:非表示)");

                entity.Property(e => e.WritingDirection)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WRITING_DIRECTION")
                    .HasDefaultValueSql("((0))")
                    .HasComment("施設名記述方向(0:横書き,1:縦書き)");
            });

            modelBuilder.Entity<CtstMapScroll>(entity =>
            {
                entity.HasKey(e => e.Kind);

                entity.ToTable("CTST_MAP_SCROLL");

                entity.HasComment("マップスクロール用データ管理");

                entity.Property(e => e.Kind)
                    .HasMaxLength(10)
                    .HasColumnName("KIND")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("種別（C4、C3、C2、BACKYARD、VIRTUALなどのスクロール位置の種別）");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.Block)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("BLOCK")
                    .HasComment("ブロック番号");

                entity.Property(e => e.Lane)
                    .HasMaxLength(1)
                    .HasColumnName("LANE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("レーン番号");

                entity.Property(e => e.MapBlock)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("MAP_BLOCK")
                    .HasDefaultValueSql("((0))")
                    .HasComment("マップ表示用のブロック番号");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtstNodeDirection>(entity =>
            {
                entity.HasKey(e => new { e.NodeIndex, e.Destination });

                entity.ToTable("CTST_NODE_DIRECTIONS");

                entity.HasComment("DCの経路探索で使用するノードの移動先");

                entity.Property(e => e.NodeIndex)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("NODE_INDEX")
                    .HasComment("ノードを一意に識別するためのIndex");

                entity.Property(e => e.Destination)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("DESTINATION")
                    .HasComment("移動先のノードIndex");

                entity.Property(e => e.BayAdjustCount)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BAY_ADJUST_COUNT")
                    .HasComment("ベイ調整回数");

                entity.Property(e => e.BayCount)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BAY_COUNT")
                    .HasComment("移動先までのベイ移動数");

                entity.Property(e => e.Cost)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("COST")
                    .HasComment("移動に係るコスト");

                entity.Property(e => e.LaneAdjustCount)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("LANE_ADJUST_COUNT")
                    .HasComment("レーン調整回数");

                entity.Property(e => e.LaneCount)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("LANE_COUNT")
                    .HasComment("移動先までのレーン移動数");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtstOperationHist>(entity =>
            {
                entity.HasKey(e => new { e.TargetDbSeq, e.TargetOdrId, e.OperationIndex });

                entity.ToTable("CTST_OPERATION_HIST");

                entity.HasComment("作業予定操作履歴管理テーブル");

                entity.Property(e => e.TargetDbSeq)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("TARGET_DB_SEQ")
                    .HasComment("操作対象作業予定のDB_SEQ");

                entity.Property(e => e.TargetOdrId)
                    .HasMaxLength(21)
                    .HasColumnName("TARGET_ODR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("操作対象作業予定のODR_ID");

                entity.Property(e => e.OperationIndex)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("OPERATION_INDEX")
                    .HasComment("操作履歴管理用Index");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.FromTo)
                    .HasMaxLength(1)
                    .HasColumnName("FROM_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.LocationFrom)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("Fromロケーション");

                entity.Property(e => e.LocationTo)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("Toロケーション");

                entity.Property(e => e.Note)
                    .HasMaxLength(128)
                    .HasColumnName("NOTE")
                    .HasComment("備考");

                entity.Property(e => e.OperationDate)
                    .HasColumnType("datetime")
                    .HasColumnName("OPERATION_DATE")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("操作日時");

                entity.Property(e => e.OperationType)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("OPERATION_TYPE")
                    .HasComment("操作タイプ");

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .HasColumnName("OPERATIONKIND_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業種別");

                entity.Property(e => e.Operator)
                    .HasMaxLength(10)
                    .HasColumnName("OPERATOR")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("オペレータ");

                entity.Property(e => e.OperatorName)
                    .HasMaxLength(32)
                    .HasColumnName("OPERATOR_NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("オペレータ名");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DBの更新日時");

                entity.Property(e => e.VehicleIdFrom)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車両IDFrom");

                entity.Property(e => e.VehicleIdTo)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車両IDTo");
            });

            modelBuilder.Entity<CtstPlacardresult>(entity =>
            {
                entity.HasKey(e => new { e.PlacardNo, e.InoutDt, e.ContainerNo });

                entity.ToTable("CTST_PLACARDRESULT");

                entity.HasComment("プラカード実績");

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .HasColumnName("PLACARD_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プラカード番号");

                entity.Property(e => e.InoutDt)
                    .HasColumnType("datetime")
                    .HasColumnName("INOUT_DT")
                    .HasComment("搬出入日時");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(20)
                    .HasColumnName("BOOKING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("Booking_No");

                entity.Property(e => e.GateLaneNo)
                    .HasMaxLength(2)
                    .HasColumnName("GATE_LANE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("受付ゲートレーン番号");

                entity.Property(e => e.InlandCarrierNm)
                    .HasMaxLength(15)
                    .HasColumnName("INLAND_CARRIER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("INLAND CARRIER");

                entity.Property(e => e.InlandPlaceNm)
                    .HasMaxLength(15)
                    .HasColumnName("INLAND_PLACE_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("INLAND PLACE");

                entity.Property(e => e.Location)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ロケーション");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.VoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("VOYAGE NO");
            });

            modelBuilder.Entity<CtstPlanSchedule>(entity =>
            {
                entity.HasKey(e => e.PlanningGroupNo);

                entity.ToTable("CTST_PLAN_SCHEDULE");

                entity.HasComment("マーシャリングプランスケジュール");

                entity.Property(e => e.PlanningGroupNo)
                    .HasColumnType("numeric(11, 0)")
                    .HasColumnName("PLANNING_GROUP_NO")
                    .HasComment("プランニンググループ");

                entity.Property(e => e.MakePurpose)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("MAKE_PURPOSE")
                    .HasDefaultValueSql("((0))")
                    .HasComment("作成目的種別");

                entity.Property(e => e.PlanSts)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("PLAN_STS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("プランステータス");

                entity.Property(e => e.PlanningGroupNm)
                    .HasMaxLength(128)
                    .HasColumnName("PLANNING_GROUP_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プランニンググループ名称");

                entity.Property(e => e.RequestingAgencyCd)
                    .HasMaxLength(2)
                    .HasColumnName("REQUESTING_AGENCY_CD")
                    .IsFixedLength()
                    .HasComment("発行元種別");

                entity.Property(e => e.RequestingUserNm)
                    .HasMaxLength(32)
                    .HasColumnName("REQUESTING_USER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("発行ユーザ");

                entity.Property(e => e.StartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("START_DT")
                    .HasComment("作業開始時間");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DB更新日付");
            });

            modelBuilder.Entity<CtstPlanScheduleList>(entity =>
            {
                entity.HasKey(e => new { e.DbSeq, e.PlanningGroupNo, e.PlanType, e.RequestingUserNm, e.RegistDt });

                entity.ToTable("CTST_PLAN_SCHEDULE_LIST");

                entity.HasComment("プランスケジュール情報");

                entity.Property(e => e.DbSeq)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("DB_SEQ")
                    .HasComment("データベースシーケンス");

                entity.Property(e => e.PlanningGroupNo)
                    .HasColumnType("numeric(11, 0)")
                    .HasColumnName("PLANNING_GROUP_NO")
                    .HasComment("PlanninngNo");

                entity.Property(e => e.PlanType)
                    .HasMaxLength(3)
                    .HasColumnName("PLAN_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プラン識別");

                entity.Property(e => e.RequestingUserNm)
                    .HasMaxLength(32)
                    .HasColumnName("REQUESTING_USER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("登録ユーザ");

                entity.Property(e => e.RegistDt)
                    .HasColumnType("datetime")
                    .HasColumnName("REGIST_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("登録日時");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DS_VOY");

                entity.Property(e => e.EditingCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("EDITING_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("編集フラグ");

                entity.Property(e => e.EtaDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETA_DT")
                    .HasComment("ETA_DT");

                entity.Property(e => e.ExecuteCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("EXECUTE_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("実行フラグ");

                entity.Property(e => e.IssueExpectedDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ISSUE_EXPECTED_DT")
                    .HasComment("発行予定時間");

                entity.Property(e => e.IssueNumber)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("ISSUE_NUMBER")
                    .HasDefaultValueSql("((0))")
                    .HasComment("発行制御本数");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LD_VOY");

                entity.Property(e => e.MsEndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("MS_END_DT")
                    .HasComment("MS終了時刻");

                entity.Property(e => e.MsStartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("MS_START_DT")
                    .HasComment("MS開始時刻");

                entity.Property(e => e.PlanningGroupNm)
                    .HasMaxLength(128)
                    .HasColumnName("PLANNING_GROUP_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プラン名称");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");
            });

            modelBuilder.Entity<CtstPlanScheduleT>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CTST_PLAN_SCHEDULE_TS");

                entity.HasComment("PLANNING_GROUP_NO最終発行管理");

                entity.Property(e => e.PlanningGroupDt)
                    .HasMaxLength(8)
                    .HasColumnName("PLANNING_GROUP_DT")
                    .IsFixedLength()
                    .HasComment("PLANNING_GROUP_NO最終発行日");
            });

            modelBuilder.Entity<CtstPlannerMessage>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CTST_PLANNER_MESSAGE");

                entity.HasComment("プランナー メッセージ");

                entity.Property(e => e.PlFormatClass)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("PL_FORMAT_CLASS")
                    .HasComment("フォーマット タイプ");

                entity.Property(e => e.PlMessage)
                    .HasMaxLength(256)
                    .HasColumnName("PL_MESSAGE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("メッセージ");

                entity.Property(e => e.PlMessageClass)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("PL_MESSAGE_CLASS")
                    .HasComment("メッセージ種別");

                entity.Property(e => e.PlcreateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("PLCREATE_DT")
                    .HasComment("発生日時");
            });

            modelBuilder.Entity<CtstPortschedule>(entity =>
            {
                entity.HasKey(e => new { e.BerthId, e.VesselId, e.DsVoyageNo, e.LdVoyageNo, e.TerminalOperatorId });

                entity.ToTable("CTST_PORTSCHEDULE");

                entity.HasComment("本船入港予定");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISCHARGING_VOYAGE_NO");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING_VOYAGE_NO");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ターミナル オペレータID");

                entity.Property(e => e.AlongSideId)
                    .HasMaxLength(3)
                    .HasColumnName("ALONG_SIDE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("接舷向きコード");

                entity.Property(e => e.AtaDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ATA_DT")
                    .HasComment("ATA");

                entity.Property(e => e.AtdDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ATD_DT")
                    .HasComment("ATD");

                entity.Property(e => e.BdlGrp)
                    .HasMaxLength(15)
                    .HasColumnName("BDL_GRP")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船積みFFコンテナのバンドル情報");

                entity.Property(e => e.CargohandlingEndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CARGOHANDLING_END_DT")
                    .HasComment("荷役終了日時");

                entity.Property(e => e.CargohandlingStartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CARGOHANDLING_START_DT")
                    .HasComment("荷役開始日時");

                entity.Property(e => e.CfscutDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CFSCUT_DT")
                    .HasComment("CFS CUT 年月日");

                entity.Property(e => e.CoastLineFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("COAST_LINE_FLG")
                    .HasComment("内航船フラグ（0：外航船、1：内航船）");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.CycutDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CYCUT_DT")
                    .HasComment("CY　CUT 年月日");

                entity.Property(e => e.CyopenDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CYOPEN_DT")
                    .HasComment("CY OPEN 年月日");

                entity.Property(e => e.DeleteFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("DELETE_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("削除フラグ");

                entity.Property(e => e.DisAreaBackcolor)
                    .HasMaxLength(8)
                    .HasColumnName("DIS_AREA_BACKCOLOR")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("揚げエリア管理画面の確保済みエリア描画用");

                entity.Property(e => e.DischargingContainer20ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("DISCHARGING_CONTAINER20FT_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("揚荷数 20FT");

                entity.Property(e => e.DischargingContainer40ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("DISCHARGING_CONTAINER40FT_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("揚荷数 40FT");

                entity.Property(e => e.DsEndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("DS_END_DT")
                    .HasComment("本船揚げ作業終了日時");

                entity.Property(e => e.EtaDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETA_DT")
                    .HasComment("ETA");

                entity.Property(e => e.EtdDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETD_DT")
                    .HasComment("ETD");

                entity.Property(e => e.FixedFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("FIXED_FLG")
                    .HasComment("確定フラグ（0：未確定、1：確定）");

                entity.Property(e => e.FulsuNm)
                    .HasMaxLength(8)
                    .HasColumnName("FULSU_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("フルス");

                entity.Property(e => e.GantryCraneId1)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID_1")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("G/C1 ");

                entity.Property(e => e.GantryCraneId2)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID_2")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("G/C2");

                entity.Property(e => e.GantryCraneId3)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID_3")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("G/C3");

                entity.Property(e => e.GantryCraneId4)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID_4")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("G/C4");

                entity.Property(e => e.GantryCraneId5)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID_5")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("G/C5");

                entity.Property(e => e.GateInCyNm)
                    .HasMaxLength(10)
                    .HasColumnName("GATE_IN_CY_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("GATE IN CY");

                entity.Property(e => e.Gc1EndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC1_END_DT")
                    .HasComment("G/C1の作業終了予定日時");

                entity.Property(e => e.Gc1StartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC1_START_DT")
                    .HasComment("G/C1の作業開始予定日時");

                entity.Property(e => e.Gc2EndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC2_END_DT")
                    .HasComment("G/C2の作業終了予定日時");

                entity.Property(e => e.Gc2StartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC2_START_DT")
                    .HasComment("G/C2の作業開始予定日時");

                entity.Property(e => e.Gc3EndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC3_END_DT")
                    .HasComment("G/C3の作業終了予定日時");

                entity.Property(e => e.Gc3StartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC3_START_DT")
                    .HasComment("G/C3の作業開始予定日時");

                entity.Property(e => e.Gc4EndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC4_END_DT")
                    .HasComment("G/C4の作業終了予定日時");

                entity.Property(e => e.Gc4StartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC4_START_DT")
                    .HasComment("G/C4の作業開始予定日時");

                entity.Property(e => e.Gc5EndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC5_END_DT");

                entity.Property(e => e.Gc5StartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC5_START_DT");

                entity.Property(e => e.HandlingTotalsCnt)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("HANDLING_TOTALS_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("取り扱い合計");

                entity.Property(e => e.HouseBitBerth)
                    .HasMaxLength(5)
                    .HasColumnName("HOUSE_BIT_BERTH")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ハウス ビットバースID");

                entity.Property(e => e.HouseBitPosition)
                    .HasMaxLength(5)
                    .HasColumnName("HOUSE_BIT_POSITION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ハウス ビット位置");

                entity.Property(e => e.IgnoreDifgcInspection)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("IGNORE_DIFGC_INSPECTION")
                    .HasDefaultValueSql("((0))")
                    .HasComment("植検レーンはテナー1機に配車する（0:GC別、1:テナー1機）");

                entity.Property(e => e.IgnoreDifgcReefer)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("IGNORE_DIFGC_REEFER")
                    .HasDefaultValueSql("((0))")
                    .HasComment("リーファレーンはテナー1機に配車する（0:GC別、1:テナー1機）");

                entity.Property(e => e.Line)
                    .HasMaxLength(11)
                    .HasColumnName("LINE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LINE");

                entity.Property(e => e.LoadedDateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("LOADED_DATE_DT")
                    .HasComment("LOADED_DATE");

                entity.Property(e => e.LoadingContainer20ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("LOADING_CONTAINER20FT_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("積荷数 20FT");

                entity.Property(e => e.LoadingContainer40ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("LOADING_CONTAINER40FT_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("積荷数 40FT");

                entity.Property(e => e.LoadingListCnt)
                    .HasMaxLength(5)
                    .HasColumnName("LOADING_LIST_CNT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("積みリスト取得");

                entity.Property(e => e.NumberOfGangCnt)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("NUMBER_OF_GANG_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("ギャング数");

                entity.Property(e => e.OndockFlg)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ONDOCK_FLG")
                    .IsFixedLength()
                    .HasComment("\"ON Dockフラグ（ON Dock：1、OFF Dock：2）\"");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength()
                    .HasComment("元請コード");

                entity.Property(e => e.PortOfBefore)
                    .HasMaxLength(5)
                    .HasColumnName("PORT_OF_BEFORE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("前港");

                entity.Property(e => e.PortOfFinalDestination)
                    .HasMaxLength(5)
                    .HasColumnName("PORT_OF_FINAL_DESTINATION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("最終仕向港");

                entity.Property(e => e.PortOfNextDestination)
                    .HasMaxLength(5)
                    .HasColumnName("PORT_OF_NEXT_DESTINATION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("POD 2nd");

                entity.Property(e => e.RemarkDischarge)
                    .HasMaxLength(60)
                    .HasColumnName("REMARK_DISCHARGE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("特記事項 1（輸入）");

                entity.Property(e => e.RemarkLoading)
                    .HasMaxLength(60)
                    .HasColumnName("REMARK_LOADING")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("特記事項 2（輸出）");

                entity.Property(e => e.RemarkVessel)
                    .HasMaxLength(100)
                    .HasColumnName("REMARK_VESSEL")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("特記事項 3（本船）");

                entity.Property(e => e.ShiftCel2cel20ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("SHIFT_CEL2CEL20FT_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("シフト 20FT（セルセル）");

                entity.Property(e => e.ShiftCel2cel40ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("SHIFT_CEL2CEL40FT_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("シフト 40FT（セルセル）");

                entity.Property(e => e.ShiftOnceland20ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("SHIFT_ONCELAND20FT_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("シフト 20FT（ワンスランド）");

                entity.Property(e => e.ShiftOnceland40ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("SHIFT_ONCELAND40FT_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("シフト 40FT（ワンスランド）");

                entity.Property(e => e.SpecialfreightNm)
                    .HasMaxLength(60)
                    .HasColumnName("SPECIALFREIGHT_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("特殊貨物");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VesselDischargingSts)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_DISCHARGING_STS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("揚げ作業終了ステータス");

                entity.Property(e => e.VesselLoadingSts)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_LOADING_STS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("積み作業終了ステータス");

                entity.Property(e => e.VesselPlanSts)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_PLAN_STS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("本船プランステータス");

                entity.Property(e => e.VesselSiyakuNm)
                    .HasMaxLength(30)
                    .HasColumnName("VESSEL_SIYAKU_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船仕役");

                entity.Property(e => e.VesselStartSts)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_START_STS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("本船作業開始ステータス");

                entity.Property(e => e.VesselWorkEnd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_WORK_END")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.VesselWorkSts)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_WORK_STS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("本船作業ステータス");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船社ID");
            });

            modelBuilder.Entity<CtstReeferWork>(entity =>
            {
                entity.HasKey(e => e.DbSeq);

                entity.ToTable("CTST_REEFER_WORK");

                entity.HasComment("リーファ作業管理");

                entity.Property(e => e.DbSeq)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("DB_SEQ")
                    .HasComment("リーファ作業指示のユニークなID");

                entity.Property(e => e.AlterCargohandlingNo)
                    .HasMaxLength(10)
                    .HasColumnName("ALTER_CARGOHANDLING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船荷役順");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.CreateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CREATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("レコード作成日時");

                entity.Property(e => e.GroupContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("GROUP_CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("荷繰りの親コンテナ番号");

                entity.Property(e => e.LocationFrom)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ蔵置元ロケーション");

                entity.Property(e => e.LocationTo)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ蔵置先ロケーション");

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .HasColumnName("OPERATIONKIND_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業種別コード");

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .HasColumnName("PLACARD_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プラカード番号");

                entity.Property(e => e.PlanningGroupNo)
                    .HasColumnType("numeric(11, 0)")
                    .HasColumnName("PLANNING_GROUP_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("マーシャリングプラン番号");

                entity.Property(e => e.PrivateOperationkindFrom)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プライベート作業種別コード(From)");

                entity.Property(e => e.PrivateOperationkindTo)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プライベート作業種別コード(To)");

                entity.Property(e => e.ReeferClass)
                    .HasMaxLength(1)
                    .HasColumnName("REEFER_CLASS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("リーファフラグ");

                entity.Property(e => e.RefWorkStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REF_WORK_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("リーファ作業種別");

                entity.Property(e => e.ShiftFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("SHIFT_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("荷繰りフラグ");

                entity.Property(e => e.TargetDbSeq)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("TARGET_DB_SEQ")
                    .HasComment("対象作業指示のDB_SEQ");

                entity.Property(e => e.TargetOdrId)
                    .HasMaxLength(21)
                    .HasColumnName("TARGET_ODR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("対象作業指示のODR_ID");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DBの更新日時");

                entity.Property(e => e.UserFlg)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("USER_FLG")
                    .HasComment("RC利用者判別用フラグ 0：通常(辰巳商会様扱い) 1：商船様扱い 2～9：予備");
            });

            modelBuilder.Entity<CtstReeferWorkHist>(entity =>
            {
                entity.HasKey(e => e.DbSeq);

                entity.ToTable("CTST_REEFER_WORK_HIST");

                entity.HasComment("リーファ作業履歴管理");

                entity.Property(e => e.DbSeq)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("DB_SEQ")
                    .HasComment("リーファ作業履歴のユニークなID");

                entity.Property(e => e.AlterCargohandlingNo)
                    .HasMaxLength(10)
                    .HasColumnName("ALTER_CARGOHANDLING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.CreateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CREATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("レコード作成日時");

                entity.Property(e => e.GroupContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("GROUP_CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("荷繰りの親コンテナ番号");

                entity.Property(e => e.LocationFrom)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ蔵置元ロケーション");

                entity.Property(e => e.LocationTo)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ蔵置先ロケーション");

                entity.Property(e => e.OperationType)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("OPERATION_TYPE")
                    .HasComment("操作種別");

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .HasColumnName("OPERATIONKIND_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業種別コード");

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .HasColumnName("PLACARD_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.PrivateOperationkindFrom)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プライベート作業種別コード(From)");

                entity.Property(e => e.PrivateOperationkindTo)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プライベート作業種別コード(To)");

                entity.Property(e => e.ReeferClass)
                    .HasMaxLength(1)
                    .HasColumnName("REEFER_CLASS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.RefWorkStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REF_WORK_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("リーファ作業種別");

                entity.Property(e => e.ShiftFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("SHIFT_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("荷繰りフラグ");

                entity.Property(e => e.TargetDbSeq)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("TARGET_DB_SEQ")
                    .HasComment("対象作業指示のDB_SEQ");

                entity.Property(e => e.TargetOdrId)
                    .HasMaxLength(21)
                    .HasColumnName("TARGET_ODR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("対象作業指示のODR_ID");

                entity.Property(e => e.TerminalIdFrom)
                    .HasMaxLength(10)
                    .HasColumnName("TERMINAL_ID_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("処理端末ID(From)");

                entity.Property(e => e.TerminalIdTo)
                    .HasMaxLength(10)
                    .HasColumnName("TERMINAL_ID_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("端末ID(To)");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("DBの更新日時");

                entity.Property(e => e.UserFlg)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("USER_FLG")
                    .HasComment("RC利用者判別用フラグ 0：通常(辰巳商会様扱い) 1：商船様扱い 2～9：予備");

                entity.Property(e => e.WorkEndTimeFrom)
                    .HasColumnType("datetime")
                    .HasColumnName("WORK_END_TIME_FROM")
                    .HasComment("荷役許可日時");

                entity.Property(e => e.WorkEndTimeTo)
                    .HasColumnType("datetime")
                    .HasColumnName("WORK_END_TIME_TO")
                    .HasComment("電源確認日時");
            });

            modelBuilder.Entity<CtstReplaceArea>(entity =>
            {
                entity.HasKey(e => new { e.DbSeq, e.TerminalOperatorId, e.BerthId, e.AreaKind, e.Location });

                entity.ToTable("CTST_REPLACE_AREA");

                entity.HasComment("オーバーハイ積替えエリア情報");

                entity.Property(e => e.DbSeq)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("DB_SEQ")
                    .HasDefaultValueSql("('0')")
                    .HasComment("DB_SEQ");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("('35')")
                    .IsFixedLength()
                    .HasComment("ターミナルオペレータID");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("('C24  ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.AreaKind)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("AREA_KIND")
                    .HasComment("エリア種別");

                entity.Property(e => e.Location)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ロケーション");

                entity.Property(e => e.Bay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BAY")
                    .HasComment("BAY");

                entity.Property(e => e.Block)
                    .HasMaxLength(1)
                    .HasColumnName("BLOCK")
                    .HasDefaultValueSql("('0')")
                    .IsFixedLength()
                    .HasComment("BLOCK");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナサイズ");

                entity.Property(e => e.Lane)
                    .HasMaxLength(1)
                    .HasColumnName("LANE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LANE");

                entity.Property(e => e.RowNo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("ROW_NO")
                    .HasComment("ROW");

                entity.Property(e => e.SearchNo)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("SEARCH_NO")
                    .HasDefaultValueSql("('0')")
                    .HasComment("サーチNo");

                entity.Property(e => e.Tire)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TIRE")
                    .HasComment("TIRE");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtstRestrictedArea>(entity =>
            {
                entity.HasKey(e => new { e.BerthId, e.Lane, e.Bay });

                entity.ToTable("CTST_RESTRICTED_AREA");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(3)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.Lane)
                    .HasMaxLength(1)
                    .HasColumnName("LANE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("レーン");

                entity.Property(e => e.Bay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BAY")
                    .HasComment("ベイ番号");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtstRouteInfo>(entity =>
            {
                entity.HasKey(e => new { e.OdrId, e.TargetOdrId });

                entity.ToTable("CTST_ROUTE_INFO");

                entity.Property(e => e.OdrId)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID")
                    .IsFixedLength()
                    .HasComment("ODRID");

                entity.Property(e => e.TargetOdrId)
                    .HasMaxLength(21)
                    .HasColumnName("TARGET_ODR_ID")
                    .IsFixedLength()
                    .HasComment("FROMまたはTOのODRIDが入る");

                entity.Property(e => e.CourseCnt)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("COURSE_CNT")
                    .HasComment("経路の数（現状MAX4）");

                entity.Property(e => e.CourseInf)
                    .HasMaxLength(150)
                    .HasColumnName("COURSE_INF")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("T/Cへの経路指示保存領域");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VehicleId)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車両ID");
            });

            modelBuilder.Entity<CtstRowshiftParameter>(entity =>
            {
                entity.HasKey(e => new { e.ContainerType, e.FreightStatusId });

                entity.ToTable("CTST_ROWSHIFT_PARAMETER");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CtstSystemStatus>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CTST_SYSTEM_STATUS");

                entity.Property(e => e.Aa)
                    .HasMaxLength(1)
                    .HasColumnName("AA")
                    .HasDefaultValueSql("('1')")
                    .IsFixedLength()
                    .HasComment("A.A接続状態");

                entity.Property(e => e.Db)
                    .HasMaxLength(1)
                    .HasColumnName("DB")
                    .HasDefaultValueSql("('2')")
                    .IsFixedLength()
                    .HasComment("データベース接続状態");

                entity.Property(e => e.Dc)
                    .HasMaxLength(1)
                    .HasColumnName("DC")
                    .HasDefaultValueSql("('1')")
                    .IsFixedLength()
                    .HasComment("D.C接続状態");

                entity.Property(e => e.Host)
                    .HasMaxLength(1)
                    .HasColumnName("HOST")
                    .HasDefaultValueSql("('1')")
                    .IsFixedLength()
                    .HasComment("ホスト接続状態");

                entity.Property(e => e.System)
                    .HasMaxLength(1)
                    .HasColumnName("SYSTEM")
                    .HasDefaultValueSql("('0')")
                    .IsFixedLength()
                    .HasComment("システム状態");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.Wd)
                    .HasMaxLength(1)
                    .HasColumnName("WD")
                    .HasDefaultValueSql("('1')")
                    .IsFixedLength()
                    .HasComment("W.D接続状態");

                entity.Property(e => e.Yo)
                    .HasMaxLength(1)
                    .HasColumnName("YO")
                    .HasDefaultValueSql("('1')")
                    .IsFixedLength()
                    .HasComment("Y.O接続状態");

                entity.Property(e => e.Yos)
                    .HasMaxLength(1)
                    .HasColumnName("YOS")
                    .HasDefaultValueSql("('1')")
                    .IsFixedLength()
                    .HasComment("Y.O.S接続状態");
            });

            modelBuilder.Entity<CtstVehicle>(entity =>
            {
                entity.HasKey(e => e.TerminalId);

                entity.ToTable("CTST_VEHICLE");

                entity.HasComment("車輌管理情報");

                entity.Property(e => e.TerminalId)
                    .HasMaxLength(10)
                    .HasColumnName("TERMINAL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("端末ＩＤ");

                entity.Property(e => e.AplId)
                    .HasMaxLength(4)
                    .HasColumnName("APL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("アプリケーションID");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISCHARGING VOYAGE NO");

                entity.Property(e => e.GpsStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("GPS_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("GPS状態");

                entity.Property(e => e.HasWorkPriority)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("HAS_WORK_PRIORITY")
                    .HasDefaultValueSql("((0))")
                    .HasComment("保持作業優先配車");

                entity.Property(e => e.IpAddress)
                    .HasMaxLength(15)
                    .HasColumnName("IP_ADDRESS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("IP アドレス");

                entity.Property(e => e.LastWorkEndTime)
                    .HasColumnType("datetime")
                    .HasColumnName("LAST_WORK_END_TIME")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("最終作業完了日時");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING VOYAGE NO");

                entity.Property(e => e.LoginMode)
                    .HasMaxLength(1)
                    .HasColumnName("LOGIN_MODE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ログインモード");

                entity.Property(e => e.PlanningGroupNo)
                    .HasColumnType("numeric(11, 0)")
                    .HasColumnName("PLANNING_GROUP_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("プランニンググループ");

                entity.Property(e => e.PositionInfo)
                    .HasMaxLength(5)
                    .HasColumnName("POSITION_INFO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車輌位置");

                entity.Property(e => e.SelectGantrycraneId)
                    .HasMaxLength(4)
                    .HasColumnName("SELECT_GANTRYCRANE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("選択Ｇ／Ｃ-ＩＤ");

                entity.Property(e => e.SelectVesselId)
                    .HasMaxLength(4)
                    .HasColumnName("SELECT_VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("選択本船ＩＤ");

                entity.Property(e => e.SequenceNumbering)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("SEQUENCE_NUMBERING")
                    .HasDefaultValueSql("((0))")
                    .HasComment("シーケンスID振り直し識別子 0:振り直さない、1:振り直す（CPC用）");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ターミナルオペレーターＩＤ");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.UserFlg)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("USER_FLG")
                    .HasComment("RC利用者判別用フラグ 0：通常(辰巳商会様扱い) 1：商船様扱い 2～9：予備");

                entity.Property(e => e.UserNm)
                    .HasMaxLength(32)
                    .HasColumnName("USER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ユーザー名");

                entity.Property(e => e.VehicleId)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車輌ＩＤ");

                entity.Property(e => e.VehicleKindCd)
                    .HasMaxLength(2)
                    .HasColumnName("VEHICLE_KIND_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車輌種別");

                entity.Property(e => e.VehicleKindNo)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VEHICLE_KIND_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車輌種別No（CPC用）");

                entity.Property(e => e.VehicleStatusCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("VEHICLE_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車輌状態");

                entity.Property(e => e.VehicleTeamId)
                    .HasMaxLength(2)
                    .HasColumnName("VEHICLE_TEAM_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車輌チームID");

                entity.Property(e => e.WorkArea)
                    .HasMaxLength(256)
                    .HasColumnName("WORK_AREA")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車輌作業範囲");

                entity.Property(e => e.WorkAssignmentGroupId)
                    .HasMaxLength(10)
                    .HasColumnName("WORK_ASSIGNMENT_GROUP_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業割当グループID");

                entity.Property(e => e.WorkType)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("WORK_TYPE")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車輌の行う作業種別 本船・ゲート・シフト");
            });

            modelBuilder.Entity<CtstVehicleProhibition>(entity =>
            {
                entity.HasKey(e => new { e.ProhibitBayPosition, e.TerminalOperatorId });

                entity.ToTable("CTST_VEHICLE_PROHIBITION");

                entity.HasComment("車両走行禁止情報");

                entity.Property(e => e.ProhibitBayPosition)
                    .HasMaxLength(5)
                    .HasColumnName("PROHIBIT_BAY_POSITION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車輌規制POSITION（LANE/BAY）");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ターミナルオペレーターＩＤ");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtstVesselGroup>(entity =>
            {
                entity.HasKey(e => new { e.BerthId, e.VesselownerId, e.Lane })
                    .HasName("PK_CTSV_VESSEL_GROUP");

                entity.ToTable("CTST_VESSEL_GROUP");

                entity.HasComment("本船グループＶＩＥＷ情報");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースＩＤ");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(5)
                    .HasColumnName("VESSELOWNER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船社ＩＤ");

                entity.Property(e => e.Lane)
                    .HasMaxLength(1)
                    .HasColumnName("LANE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ヤードレーン");

                entity.Property(e => e.Diflg)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("DIFLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("確保方向フラグ");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISCHARGING VOYAGE NO");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING VOYAGE NO");

                entity.Property(e => e.Line)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("LINE")
                    .HasDefaultValueSql("((0))")
                    .HasComment("航路");

                entity.Property(e => e.SecuredTurn)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("SECURED_TURN")
                    .HasDefaultValueSql("((0))")
                    .HasComment("確保順番");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VesselDiflg)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("VESSEL_DIFLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("本船確保方向フラグ");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");
            });

            modelBuilder.Entity<CtstVesselLosstime>(entity =>
            {
                entity.HasKey(e => new { e.VesselId, e.DsVoyageNo, e.LdVoyageNo, e.SequenceNo, e.SeqBranchNo, e.GantryCraneId });

                entity.ToTable("CTST_VESSEL_LOSSTIME");

                entity.HasComment("本船作業LOSSTIME");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DS_VOYAGE");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LD_VOYAGE");

                entity.Property(e => e.SequenceNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("SEQUENCE_NO")
                    .HasComment("VPのプラン時に付与されるシーケンス番号");

                entity.Property(e => e.SeqBranchNo)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("SEQ_BRANCH_NO")
                    .HasComment("シーケンス枝番号");

                entity.Property(e => e.GantryCraneId)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ガントリークレーンID");

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .HasColumnName("OPERATIONKIND_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業種別コードを参照のこと HO:ハッチオープン、HC:ハッチクローズ、BR：休憩時間、HT:ハウス越え");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("ＤＢの更新日時");
            });

            modelBuilder.Entity<CtstVesselStowage>(entity =>
            {
                entity.HasKey(e => new { e.DsVoyageNo, e.LdVoyageNo, e.VesselId, e.ContainerNo });

                entity.ToTable("CTST_VESSEL_STOWAGE");

                entity.HasComment("本船STOWAGE情報");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISCHARGING_VOYAGE_NO");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING_VOYAGE_NO");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.CaspFinalPod)
                    .HasMaxLength(5)
                    .HasColumnName("CASP_FINAL_POD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("CASP_Final POD");

                entity.Property(e => e.CaspNextPod)
                    .HasMaxLength(5)
                    .HasColumnName("CASP_NEXT_POD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("CASP_POD 2nd");

                entity.Property(e => e.CaspPod)
                    .HasMaxLength(5)
                    .HasColumnName("CASP_POD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("CASP_POD");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナサイズ");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナタイプ");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("実入／空種別コード");

                entity.Property(e => e.ReeferTemp)
                    .HasMaxLength(8)
                    .HasColumnName("REEFER_TEMP")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("リーファ設定温度");

                entity.Property(e => e.VesselLocation)
                    .HasMaxLength(10)
                    .HasColumnName("VESSEL_LOCATION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ロケーション");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船社ID");
            });

            modelBuilder.Entity<CtstVesselTask>(entity =>
            {
                entity.HasKey(e => new { e.VesselId, e.DsVoyageNo, e.LdVoyageNo, e.GantryCraneId, e.TaskKind, e.TaskIndex });

                entity.ToTable("CTST_VESSEL_TASK");

                entity.HasComment("本船他作業");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISCHARGING_VOYAGE_NO");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING_VOYAGE_NO");

                entity.Property(e => e.GantryCraneId)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("G/C");

                entity.Property(e => e.TaskKind)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("TASK_KIND")
                    .HasComment("作業種別（1:休憩）");

                entity.Property(e => e.TaskIndex)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("TASK_INDEX")
                    .HasComment("同一作業種別内で一意の番号");

                entity.Property(e => e.TaskEndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("TASK_END_DT")
                    .HasComment("作業終了日時");

                entity.Property(e => e.TaskStartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("TASK_START_DT")
                    .HasComment("作業開始日時");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtstVesselWork>(entity =>
            {
                entity.HasKey(e => new { e.SeSts, e.VesselId, e.DsVoyageNo, e.LdVoyageNo, e.AlterGantryCraneId });

                entity.ToTable("CTST_VESSEL_WORK");

                entity.HasComment("本船状態テーブル");

                entity.Property(e => e.SeSts)
                    .HasMaxLength(1)
                    .HasColumnName("SE_STS")
                    .IsFixedLength()
                    .HasComment("ステータス");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength()
                    .HasComment("本船特定コード");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .IsFixedLength()
                    .HasComment("DISCHARGING VOYAGE NO");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .IsFixedLength()
                    .HasComment("LOADING VOYAGE NO");

                entity.Property(e => e.AlterGantryCraneId)
                    .HasMaxLength(4)
                    .HasColumnName("ALTER_GANTRY_CRANE_ID")
                    .IsFixedLength()
                    .HasComment("GCコード");

                entity.Property(e => e.BayAftrLaneChg)
                    .HasMaxLength(3)
                    .HasColumnName("BAY_AFTR_LANE_CHG")
                    .IsFixedLength()
                    .HasComment("レーンチェンジ後のベイ番号");

                entity.Property(e => e.CargoWorkCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("CARGO_WORK_CNT")
                    .HasComment("荷役残件数");

                entity.Property(e => e.IsAutoIssueLd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("IS_AUTO_ISSUE_LD");

                entity.Property(e => e.TcWorkCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("TC_WORK_CNT")
                    .HasComment("TC残件数");

                entity.Property(e => e.TlWorkCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("TL_WORK_CNT")
                    .HasComment("TL残件数");

                entity.Property(e => e.ToBreakCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("TO_BREAK_CNT")
                    .HasComment("休憩までの残件数");

                entity.Property(e => e.ToChgLaneCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("TO_CHG_LANE_CNT")
                    .HasComment("レーンチェンジまでの残件数");

                entity.Property(e => e.ToHoCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("TO_HO_CNT")
                    .HasComment("ハッチ作業までの残件数");

                entity.Property(e => e.ToHtCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("TO_HT_CNT")
                    .HasComment("ハウス越え作業までの残件数");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.WorkChassisCnt)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("WORK_CHASSIS_CNT");
            });

            modelBuilder.Entity<CtstWeightClass>(entity =>
            {
                entity.HasKey(e => new { e.VesselId, e.WeightClass, e.StackContainerSize });

                entity.ToTable("CTST_WEIGHT_CLASS");

                entity.HasComment("重量クラス情報情報");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("船社ID");

                entity.Property(e => e.WeightClass)
                    .HasMaxLength(2)
                    .HasColumnName("WEIGHT_CLASS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("重量クラス");

                entity.Property(e => e.StackContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("STACK_CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナサイズ");

                entity.Property(e => e.EndWeight)
                    .HasColumnType("numeric(9, 0)")
                    .HasColumnName("END_WEIGHT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("END WEIGHT");

                entity.Property(e => e.StWeight)
                    .HasColumnType("numeric(9, 0)")
                    .HasColumnName("ST_WEIGHT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("START WEIGHT");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日付");
            });

            modelBuilder.Entity<CtstWorkBaseTime>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CTST_WORK_BASE_TIME");

                entity.HasComment("配車、アラーム発報用可変基準時間管理");

                entity.Property(e => e.BaseTime)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BASE_TIME")
                    .HasComment("可変基準時間(秒)");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtstWorkBaseTimeHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CTST_WORK_BASE_TIME_HIST");

                entity.HasComment("作業基準時間履歴管理用テーブル");

                entity.Property(e => e.Avg)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("AVG")
                    .HasComment("異常値を除いた平均値");

                entity.Property(e => e.BaseTime)
                    .HasColumnType("numeric(10, 0)")
                    .HasColumnName("BASE_TIME")
                    .HasComment("可変基準時間(分)");

                entity.Property(e => e.BaseTimeCoef)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("BASE_TIME_COEF")
                    .HasComment("設定値(基準時間係数)");

                entity.Property(e => e.DailyResetFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("DAILY_RESET_FLG")
                    .HasComment("設定値(日次リセットフラグ)");

                entity.Property(e => e.MaxOperationIndex)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("MAX_OPERATION_INDEX")
                    .HasComment("計算に使用した作業履歴の最大Index");

                entity.Property(e => e.MinOperationIndex)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("MIN_OPERATION_INDEX")
                    .HasComment("計算に使用した作業履歴の最小Index");

                entity.Property(e => e.Outlier)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("OUTLIER")
                    .HasComment("異常値");

                entity.Property(e => e.OutlierCoef)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("OUTLIER_COEF")
                    .HasComment("設定値(異常値係数)");

                entity.Property(e => e.Stddev)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("STDDEV")
                    .HasComment("標準偏差値");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.WorkCount)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("WORK_COUNT")
                    .HasComment("設定値(作業件数)");
            });

            modelBuilder.Entity<CtstWorkDirection>(entity =>
            {
                entity.HasKey(e => e.OdrId);

                entity.ToTable("CTST_WORK_DIRECTIONS");

                entity.HasComment("作業指示");

                entity.Property(e => e.OdrId)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＯＤＲ　ＩＤ");

                entity.Property(e => e.AlterCargohandlingNo)
                    .HasMaxLength(10)
                    .HasColumnName("ALTER_CARGOHANDLING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("運用荷役順番号");

                entity.Property(e => e.AlterGantryCraneId)
                    .HasMaxLength(4)
                    .HasColumnName("ALTER_GANTRY_CRANE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("運用G/C_ID");

                entity.Property(e => e.AlterSequenceNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("ALTER_SEQUENCE_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("運用SEQUENCE_NO");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(20)
                    .HasColumnName("BOOKING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("Booking_No");

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(3)
                    .HasColumnName("CARGO_TYPE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("CARGO TYPE");

                entity.Property(e => e.CargohandlingNo)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("CARGOHANDLING_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("荷役順番号");

                entity.Property(e => e.ChangeStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CHANGE_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("作業変更状態");

                entity.Property(e => e.ChassisAllocateCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CHASSIS_ALLOCATE_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("シャーシ使用指定");

                entity.Property(e => e.ChassisId)
                    .HasMaxLength(10)
                    .HasColumnName("CHASSIS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("シャーシＩＤ");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＨＥＩＧＨＴ");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.ContainerNoRemark)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO_REMARK")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("修正コンテナ番号");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナサイズ");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナタイプ");

                entity.Property(e => e.CourseCnt)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("COURSE_CNT")
                    .HasComment("経路カウンター");

                entity.Property(e => e.CourseInf)
                    .HasMaxLength(150)
                    .HasColumnName("COURSE_INF")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＤＣ経路情報");

                entity.Property(e => e.Dist)
                    .HasMaxLength(3)
                    .HasColumnName("DIST")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＤＩＳＴコード");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISCHARGING VOYAGE NO");

                entity.Property(e => e.FfContainreNo)
                    .HasMaxLength(13)
                    .HasColumnName("FF_CONTAINRE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＦＦ代表コンテナＮｏ");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("実入／空種別コード");

                entity.Property(e => e.FromBayCnt)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("FROM_BAY_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("FROM BAY繰り返し回数");

                entity.Property(e => e.FromBayInf)
                    .HasMaxLength(150)
                    .HasColumnName("FROM_BAY_INF")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("FROM BAY");

                entity.Property(e => e.FromStackStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("FROM_STACK_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("蔵置FROM状態");

                entity.Property(e => e.FromVehicleStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("FROM_VEHICLE_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車輌FROM状態");

                entity.Property(e => e.GateLaneNo)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("GATE_LANE_NO")
                    .IsFixedLength();

                entity.Property(e => e.GrossWeight)
                    .HasMaxLength(4)
                    .HasColumnName("GROSS_WEIGHT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("総重量");

                entity.Property(e => e.GroupId)
                    .HasMaxLength(12)
                    .HasColumnName("GROUP_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＧＲＯＵＰ　ＩＤ");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING VOYAGE NO");

                entity.Property(e => e.LocationFrom)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("FROM");

                entity.Property(e => e.LocationTo)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("TO");

                entity.Property(e => e.OdrIdFrom)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＯＤＲ　ＩＤ_FROM");

                entity.Property(e => e.OdrIdTo)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＯＤＲ　ＩＤ_TO");

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .HasColumnName("OPERATIONKIND_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業種別コード");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.OvertimeSw)
                    .HasMaxLength(1)
                    .HasColumnName("OVERTIME_SW")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("定期時間超過通知フラグ");

                entity.Property(e => e.PickOrderCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("PICK_ORDER_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("取り出し種別指定");

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .HasColumnName("PLACARD_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プラカード番号");

                entity.Property(e => e.PlanningGroupNo)
                    .HasColumnType("numeric(11, 0)")
                    .HasColumnName("PLANNING_GROUP_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("プランニンググループ");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＰＯＤ");

                entity.Property(e => e.PowersupplyFromSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("POWERSUPPLY_FROM_SW")
                    .HasDefaultValueSql("((0))")
                    .HasComment("リーファ電源FROM");

                entity.Property(e => e.PowersupplyToSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("POWERSUPPLY_TO_SW")
                    .HasDefaultValueSql("((0))")
                    .HasComment("リーファ電源TO");

                entity.Property(e => e.PrivateOperationkindFrom)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プライベート作業種別FROMコード");

                entity.Property(e => e.PrivateOperationkindTo)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プライベート作業種別TOコード");

                entity.Property(e => e.ReeferClass)
                    .HasMaxLength(1)
                    .HasColumnName("REEFER_CLASS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("リーファ通知フラグ");

                entity.Property(e => e.RepairFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REPAIR_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("修理場フラグ");

                entity.Property(e => e.RequestingAgencyCd)
                    .HasMaxLength(2)
                    .HasColumnName("REQUESTING_AGENCY_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("発行元種別");

                entity.Property(e => e.RequestingUserNm)
                    .HasMaxLength(32)
                    .HasColumnName("REQUESTING_USER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("発行ユーザ");

                entity.Property(e => e.SequenceNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("SEQUENCE_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("SEQUENCE_NO");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8)
                    .HasColumnName("SET_REEFER_TEMP")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("リーファ設定温度");

                entity.Property(e => e.StackDirectionCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STACK_DIRECTION_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("蔵置方向指定");

                entity.Property(e => e.StackOrderCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STACK_ORDER_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("蔵置種別指定");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength();

                entity.Property(e => e.ToBayCnt)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("TO_BAY_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("TO BAY繰り返し回数");

                entity.Property(e => e.ToBayInf)
                    .HasMaxLength(150)
                    .HasColumnName("TO_BAY_INF")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("TO BAY");

                entity.Property(e => e.ToStackStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TO_STACK_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("蔵置TO状態");

                entity.Property(e => e.ToVehicleStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TO_VEHICLE_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車輌TO状態");

                entity.Property(e => e.TrailerkindCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("TRAILERKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.TranshipClassId)
                    .HasMaxLength(1)
                    .HasColumnName("TRANSHIP_CLASS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("L/F区分");

                entity.Property(e => e.UdOdId)
                    .HasMaxLength(2)
                    .HasColumnName("UD_OD_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("UD/OD");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.VegetableInspectionKbn)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VEGETABLE_INSPECTION_KBN")
                    .HasDefaultValueSql("((0))")
                    .HasComment("本船 植物-動物検査フラグ");

                entity.Property(e => e.VehicleIdFrom)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車輌ID FROM");

                entity.Property(e => e.VehicleIdTo)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車輌ID TO");

                entity.Property(e => e.VehicleLoopCount)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VEHICLE_LOOP_COUNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車輌再配置カウンタ");

                entity.Property(e => e.VehicleOperatorFrom)
                    .HasMaxLength(5)
                    .HasColumnName("VEHICLE_OPERATOR_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車両ＦＲＯＭ　担当オペレータ");

                entity.Property(e => e.VehicleOperatorTo)
                    .HasMaxLength(5)
                    .HasColumnName("VEHICLE_OPERATOR_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車両ＴＯ 担当オペレータ");

                entity.Property(e => e.VehicleWorkEndFromDt)
                    .HasColumnType("datetime")
                    .HasColumnName("VEHICLE_WORK_END_FROM_DT")
                    .HasComment("車輌FROM作業完了時間");

                entity.Property(e => e.VehicleWorkEndToDt)
                    .HasColumnType("datetime")
                    .HasColumnName("VEHICLE_WORK_END_TO_DT")
                    .HasComment("車輌TO作業完了時間");

                entity.Property(e => e.VehicleWorkStartFromDt)
                    .HasColumnType("datetime")
                    .HasColumnName("VEHICLE_WORK_START_FROM_DT")
                    .HasComment("車輌FROM作業開始時間");

                entity.Property(e => e.VehicleWorkStartToDt)
                    .HasColumnType("datetime")
                    .HasColumnName("VEHICLE_WORK_START_TO_DT")
                    .HasComment("車輌TO作業開始時間");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ＩＤ");

                entity.Property(e => e.WashInFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WASH_IN_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("水洗いフラグ");

                entity.Property(e => e.WorkCreationDt)
                    .HasColumnType("datetime")
                    .HasColumnName("WORK_CREATION_DT")
                    .HasComment("指示作成日時");

                entity.Property(e => e.WorkReviseLevelCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WORK_REVISE_LEVEL_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("作業補正レベル");

                entity.Property(e => e.WorkStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WORK_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("作業ステータス");
            });

            modelBuilder.Entity<CtstWorkReport>(entity =>
            {
                entity.HasKey(e => e.DbSeq);

                entity.ToTable("CTST_WORK_REPORT");

                entity.HasComment("作業実績レポート出力用サマリーテーブル");

                entity.Property(e => e.DbSeq)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("DB_SEQ")
                    .HasComment("DB_SEQ");

                entity.Property(e => e.BsCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("BS_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("BS　カウント");

                entity.Property(e => e.CiCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("CI_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("CI　カウント");

                entity.Property(e => e.CoCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("CO_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("CO　カウント");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント欄");

                entity.Property(e => e.DsCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("DS_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("DS　カウント");

                entity.Property(e => e.EiCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("EI_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("EI　カウント");

                entity.Property(e => e.EoCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("EO_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("EO　カウント");

                entity.Property(e => e.IiCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("II_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("II　カウント");

                entity.Property(e => e.IoCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("IO_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("IO　カウント");

                entity.Property(e => e.LdCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("LD_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("LD　カウント");

                entity.Property(e => e.PiCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("PI_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("PI　カウント");

                entity.Property(e => e.PoCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("PO_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("PO　カウント");

                entity.Property(e => e.RegistDt)
                    .HasMaxLength(8)
                    .HasColumnName("REGIST_DT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("登録日");

                entity.Property(e => e.RsCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("RS_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("RS　カウント");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VehicleId)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID")
                    .HasDefaultValueSql("('UNKNOW')")
                    .IsFixedLength()
                    .HasComment("車輌ID");

                entity.Property(e => e.ViCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("VI_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("VI　カウント");

                entity.Property(e => e.VoCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("VO_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("VO　カウント");
            });

            modelBuilder.Entity<CtstWorkResult>(entity =>
            {
                entity.HasKey(e => e.DbSeq);

                entity.ToTable("CTST_WORK_RESULT");

                entity.HasComment("作業実績");

                entity.HasIndex(e => e.ContainerNo, "IDX_CTST_WORK_RESULT_CONTAINER_NO");

                entity.Property(e => e.DbSeq)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("DB_SEQ")
                    .HasComment("DB_SEQ");

                entity.Property(e => e.AlterCargohandlingNo)
                    .HasMaxLength(10)
                    .HasColumnName("ALTER_CARGOHANDLING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("運用荷役順番号");

                entity.Property(e => e.AlterGantryCraneId)
                    .HasMaxLength(4)
                    .HasColumnName("ALTER_GANTRY_CRANE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("運用G/C_ID");

                entity.Property(e => e.AlterSequenceNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("ALTER_SEQUENCE_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("運用SEQUENCE_NO");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(20)
                    .HasColumnName("BOOKING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("Booking_No");

                entity.Property(e => e.AlterBookingId)
                    .HasColumnName("ALTER_BOOKING_ID")
                    .HasComment("変更後BOOKING");

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(3)
                    .HasColumnName("CARGO_TYPE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("CARGO TYPE");

                entity.Property(e => e.CargohandlingNo)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("CARGOHANDLING_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("荷役順番号");

                entity.Property(e => e.ChangeStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CHANGE_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("作業変更状態");

                entity.Property(e => e.ChassisAllocateCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CHASSIS_ALLOCATE_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("シャーシ使用指定");

                entity.Property(e => e.ChassisId)
                    .HasMaxLength(10)
                    .HasColumnName("CHASSIS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("シャーシＩＤ");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＨＥＩＧＨＴ");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.ContainerNoRemark)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO_REMARK")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("修正コンテナ番号");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナサイズ");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナタイプ");

                entity.Property(e => e.Dist)
                    .HasMaxLength(3)
                    .HasColumnName("DIST")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＤＩＳＴコード");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISCHARGING VOYAGE NO");

                entity.Property(e => e.EdiSendDt)
                    .HasColumnType("datetime")
                    .HasColumnName("EDI_SEND_DT");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("実入／空種別コード");

                entity.Property(e => e.FromBayCnt)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("FROM_BAY_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("FROM BAY繰り返し回数");

                entity.Property(e => e.FromBayInf)
                    .HasMaxLength(150)
                    .HasColumnName("FROM_BAY_INF")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("FROM BAY");

                entity.Property(e => e.FromStackStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("FROM_STACK_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("蔵置FROM状態");

                entity.Property(e => e.FromVehicleStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("FROM_VEHICLE_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車輌FROM状態");

                entity.Property(e => e.GateLaneNo)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("GATE_LANE_NO")
                    .IsFixedLength();

                entity.Property(e => e.GrossWeight)
                    .HasMaxLength(4)
                    .HasColumnName("GROSS_WEIGHT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("総重量");

                entity.Property(e => e.GroupId)
                    .HasMaxLength(12)
                    .HasColumnName("GROUP_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＧＲＯＵＰ　ＩＤ");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING VOYAGE NO");

                entity.Property(e => e.LocationFrom)
                    .HasMaxLength(16)
                    .HasColumnName("LOCATION_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("FROM");

                entity.Property(e => e.LocationTo)
                    .HasMaxLength(16)
                    .HasColumnName("LOCATION_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("TO");

                entity.Property(e => e.OdrId)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＯＤＲ　ＩＤ");

                entity.Property(e => e.OdrIdFrom)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＯＤＲ　ＩＤ_FROM");

                entity.Property(e => e.OdrIdTo)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＯＤＲ　ＩＤ_TO");

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .HasColumnName("OPERATIONKIND_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業種別コード");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.OvertimeSw)
                    .HasMaxLength(1)
                    .HasColumnName("OVERTIME_SW")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("定期時間超過通知フラグ");

                entity.Property(e => e.PickOrderCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("PICK_ORDER_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("取り出し種別指定");

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .HasColumnName("PLACARD_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プラカード番号");

                entity.Property(e => e.PlanningGroupNo)
                    .HasColumnType("numeric(11, 0)")
                    .HasColumnName("PLANNING_GROUP_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("プランニンググループ");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＰＯＤ");

                entity.Property(e => e.PowersupplyFromSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("POWERSUPPLY_FROM_SW")
                    .HasDefaultValueSql("((0))")
                    .HasComment("リーファ電源FROM");

                entity.Property(e => e.PowersupplyToSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("POWERSUPPLY_TO_SW")
                    .HasDefaultValueSql("((0))")
                    .HasComment("リーファ電源TO");

                entity.Property(e => e.PrivateOperationkindFrom)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プライベート作業種別FROMコード");

                entity.Property(e => e.PrivateOperationkindTo)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プライベート作業種別TOコード");

                entity.Property(e => e.ReeferClass)
                    .HasMaxLength(1)
                    .HasColumnName("REEFER_CLASS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("リーファ通知フラグ");

                entity.Property(e => e.RequestingAgencyCd)
                    .HasMaxLength(2)
                    .HasColumnName("REQUESTING_AGENCY_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("発行元種別");

                entity.Property(e => e.RequestingUserNm)
                    .HasMaxLength(32)
                    .HasColumnName("REQUESTING_USER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("発行ユーザ");

                entity.Property(e => e.SequenceNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("SEQUENCE_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("SEQUENCE_NO");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8)
                    .HasColumnName("SET_REEFER_TEMP")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("リーファ設定温度");

                entity.Property(e => e.StackDirectionCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STACK_DIRECTION_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("蔵置方向指定");

                entity.Property(e => e.StackOrderCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STACK_ORDER_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("蔵置種別指定");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ターミナルオペレータＩＤ");

                entity.Property(e => e.ToBayCnt)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("TO_BAY_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("TO BAY繰り返し回数");

                entity.Property(e => e.ToBayInf)
                    .HasMaxLength(150)
                    .HasColumnName("TO_BAY_INF")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("TO BAY");

                entity.Property(e => e.ToStackStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TO_STACK_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("蔵置TO状態");

                entity.Property(e => e.ToVehicleStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TO_VEHICLE_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車輌TO状態");

                entity.Property(e => e.TrailerkindCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("TRAILERKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.TranshipClassId)
                    .HasMaxLength(1)
                    .HasColumnName("TRANSHIP_CLASS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("L/F区分");

                entity.Property(e => e.UdOdId)
                    .HasMaxLength(2)
                    .HasColumnName("UD_OD_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("UD/OD");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.VehicleIdFrom)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車輌ID FROM");

                entity.Property(e => e.VehicleIdTo)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車輌ID TO");

                entity.Property(e => e.VehicleLoopCount)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VEHICLE_LOOP_COUNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車輌再配置カウンタ");

                entity.Property(e => e.VehicleOperatorFrom)
                    .HasMaxLength(5)
                    .HasColumnName("VEHICLE_OPERATOR_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車両ＦＲＯＭ　担当オペレータ");

                entity.Property(e => e.VehicleOperatorTo)
                    .HasMaxLength(5)
                    .HasColumnName("VEHICLE_OPERATOR_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("車両ＴＯ 担当オペレータ");

                entity.Property(e => e.VehicleWorkEndFromDt)
                    .HasColumnType("datetime")
                    .HasColumnName("VEHICLE_WORK_END_FROM_DT")
                    .HasComment("車輌FROM作業完了時間");

                entity.Property(e => e.VehicleWorkEndToDt)
                    .HasColumnType("datetime")
                    .HasColumnName("VEHICLE_WORK_END_TO_DT")
                    .HasComment("車輌TO作業完了時間");

                entity.Property(e => e.VehicleWorkStartFromDt)
                    .HasColumnType("datetime")
                    .HasColumnName("VEHICLE_WORK_START_FROM_DT")
                    .HasComment("車輌FROM作業開始時間");

                entity.Property(e => e.VehicleWorkStartToDt)
                    .HasColumnType("datetime")
                    .HasColumnName("VEHICLE_WORK_START_TO_DT")
                    .HasComment("車輌TO作業開始時間");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ＩＤ");

                entity.Property(e => e.VesselLocation)
                    .HasMaxLength(10)
                    .HasColumnName("VESSEL_LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.WorkCreationDt)
                    .HasColumnType("datetime")
                    .HasColumnName("WORK_CREATION_DT")
                    .HasComment("指示作成日時");

                entity.Property(e => e.WorkReviseLevelCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WORK_REVISE_LEVEL_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("作業補正レベル");

                entity.Property(e => e.WorkStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WORK_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("作業ステータス");
            });

            modelBuilder.Entity<CtstWorkSchedule>(entity =>
            {
                entity.HasKey(e => e.DbSeq);

                entity.ToTable("CTST_WORK_SCHEDULE");

                entity.HasComment("作業予定");

                entity.HasIndex(e => new { e.PlanningGroupNo, e.SequenceNo, e.ContainerNo }, "IX_MARSHALING_PLAN_INFO");

                entity.Property(e => e.DbSeq)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("DB_SEQ")
                    .HasComment("データベースに書き込んだ順番のカウンタデータベースに書き込んだ順番のカウンタ");

                entity.Property(e => e.AlterCargohandlingNo)
                    .HasMaxLength(10)
                    .HasColumnName("ALTER_CARGOHANDLING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船作業時の変更情報記載に使用。");

                entity.Property(e => e.AlterGantryCraneId)
                    .HasMaxLength(4)
                    .HasColumnName("ALTER_GANTRY_CRANE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船作業時の変更情報記載に使用。");

                entity.Property(e => e.AlterSequenceNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("ALTER_SEQUENCE_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("本船作業時の変更情報記載に使用。");

                entity.Property(e => e.BeforeVehicleFrom)
                    .HasMaxLength(10)
                    .HasColumnName("BEFORE_VEHICLE_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("前回配車されていた車両（FROM）");

                entity.Property(e => e.BeforeVehicleTo)
                    .HasMaxLength(10)
                    .HasColumnName("BEFORE_VEHICLE_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("前回配車されていた車両（TO）");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("使用バースのID");

                entity.Property(e => e.BlockStartSequenceNo)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("BLOCK_START_SEQUENCE_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("チェッカのブロック開始を行った順番");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(20)
                    .HasColumnName("BOOKING_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲート搬出入時のＢｏｏｋｉｎｇ Noゲート搬出入時のＢｏｏｋｉｎｇ No");

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(3)
                    .HasColumnName("CARGO_TYPE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲート搬入、VPプラン時に入力される貨物種別");

                entity.Property(e => e.CargohandlingNo)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("CARGOHANDLING_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("VPのプラン時に付与される荷役順番");

                entity.Property(e => e.CargohandringIssueClass)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CARGOHANDRING_ISSUE_CLASS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("作業予定を発行した際に使用。0:未発行 1:発行済み 2:自動で拒否（WD/DC）3:手動で拒否（車載） 4:再評価待ち 5:指示配信待ち9:発行中止");

                entity.Property(e => e.ChangeStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CHANGE_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("作業時の変更状態情報0:変更無し 1:TO位置変更 2:FROM位置変更3:FROM&TO位置変更（2&3は当面使用しない）");

                entity.Property(e => e.ChassisAllocateCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CHASSIS_ALLOCATE_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("シャーシの使用有無を指定 0:指定無し（自動判断） 1:配車を指定 ");

                entity.Property(e => e.ChassisId)
                    .HasMaxLength(10)
                    .HasColumnName("CHASSIS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業指示を送信するシャーシ車輌のID");

                entity.Property(e => e.ChassisStatus)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CHASSIS_STATUS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("本船作業時の状態管理に使用。");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント欄");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナタイプに紐付けされている実際の高さ。コンテナタイプコードを参照の事。");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("PREFIX + 6桁数字 + チェックディジット");

                entity.Property(e => e.ContainerNoRemark)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO_REMARK")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号の誤り確認に使用するREMARK。");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナサイズ。コンテナサイズコードを参照の事。");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナタイプ。コンテナタイプコードを参照の事。");

                entity.Property(e => e.DeleteFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("DELETE_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("作業時の状態管理に使用。");

                entity.Property(e => e.Dist)
                    .HasMaxLength(3)
                    .HasColumnName("DIST")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲート搬入出時のDISTコード");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISCHARGING_VOYAGE_NO");

                entity.Property(e => e.FfContainreNo)
                    .HasMaxLength(13)
                    .HasColumnName("FF_CONTAINRE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ＦＦ代表コンテナＮｏ");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナの空／実入り判別フラグ。実入／空種別コードを参照の事。");

                entity.Property(e => e.FromBayCnt)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("FROM_BAY_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("YPプラン時に指定されるFROM BAYの繰り返し回数");

                entity.Property(e => e.FromBayInf)
                    .HasMaxLength(150)
                    .HasColumnName("FROM_BAY_INF")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("YPプラン時に指定されるFROM BAYの繰り返し例：A51A52A61A63…");

                entity.Property(e => e.FromStackStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("FROM_STACK_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("蔵置Fromの状態情報0:未チェック 1:蔵置チェック完了 2:蔵置チェックNG");

                entity.Property(e => e.FromVehicleStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("FROM_VEHICLE_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車輌Fromの状態情報0:未チェック 1:車輌チェック完了（配車） 2:配車チェックNG3:作業中 4:車輌からの拒否 9:作業完了");

                entity.Property(e => e.GantryCraneId)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("VPのプラン時に付与されるG/C　ID。");

                entity.Property(e => e.GateLaneNo)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("GATE_LANE_NO")
                    .IsFixedLength();

                entity.Property(e => e.GrossWeight)
                    .HasMaxLength(4)
                    .HasColumnName("GROSS_WEIGHT")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("実際の重量（ｔ単位の記載少数点有り　例40.5t）");

                entity.Property(e => e.IssueHoldStatus)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("ISSUE_HOLD_STATUS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("作業保留状態(0:非保留,1:保留中,2:保留解除中(作業配信処理中),9:強制保留解除要求中)");

                entity.Property(e => e.IssueHoldTime)
                    .HasColumnType("datetime")
                    .HasColumnName("ISSUE_HOLD_TIME")
                    .HasComment("作業保留開始時間");

                entity.Property(e => e.IssueTime)
                    .HasColumnType("datetime")
                    .HasColumnName("ISSUE_TIME")
                    .HasComment("作業予定発行日時（車載に発行した時間）");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING_VOYAGE_NO");

                entity.Property(e => e.LocationFrom)
                    .HasMaxLength(16)
                    .HasColumnName("LOCATION_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ蔵置元ロケーション");

                entity.Property(e => e.LocationTo)
                    .HasMaxLength(16)
                    .HasColumnName("LOCATION_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ蔵置先ロケーション");

                entity.Property(e => e.OdrId)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業指示のユニークなID");

                entity.Property(e => e.OdrIdFrom)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業指示のユニークなID（FROM車輌用）");

                entity.Property(e => e.OdrIdTo)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業指示のユニークなID（TO車両用）");

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .HasColumnName("OPERATIONKIND_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業種別コードを参照のこと。");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.OvertimeSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("OVERTIME_SW")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PickOrderCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("PICK_ORDER_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("YPプラン時に付与される取り出し指定 00:指定無し 01:LDコンテナ取り出し指定  02:DSコンテナ取り出し指定 1-:システムリザーブ");

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .HasColumnName("PLACARD_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲート搬出入用の番号");

                entity.Property(e => e.PlanningGroupNo)
                    .HasColumnType("numeric(11, 0)")
                    .HasColumnName("PLANNING_GROUP_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("YPプラン時に付与されるグループ番号");

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲート搬出入時のPOD");

                entity.Property(e => e.PowersupplyFromSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("POWERSUPPLY_FROM_SW")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PowersupplyToSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("POWERSUPPLY_TO_SW")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Priority)
                    .HasMaxLength(1)
                    .HasColumnName("PRIORITY")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業の優先度。 1:最優先 ～ 5:最低。通常3");

                entity.Property(e => e.PrivateOperationkindFrom)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プライベート作業種別コードを参照のこと。");

                entity.Property(e => e.PrivateOperationkindTo)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プライベート作業種別コードを参照のこと。");

                entity.Property(e => e.ReeferClass)
                    .HasMaxLength(1)
                    .HasColumnName("REEFER_CLASS")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("リーファチェッカメッセージ通知フラグ。0:無 1:FROM 2:TO 3:両方");

                entity.Property(e => e.RepairFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REPAIR_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("修理場フラグ");

                entity.Property(e => e.RequestingAgencyCd)
                    .HasMaxLength(2)
                    .HasColumnName("REQUESTING_AGENCY_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業作成元の識別。ソフト管理コードを参照の事。");

                entity.Property(e => e.RequestingUserNm)
                    .HasMaxLength(32)
                    .HasColumnName("REQUESTING_USER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業作成元のユーザ（警告発行先として使用）");

                entity.Property(e => e.SequenceNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("SEQUENCE_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("VPのプラン時に付与されるシーケンス番号");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8)
                    .HasColumnName("SET_REEFER_TEMP")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("リーファコンテナ用の設定温度");

                entity.Property(e => e.StChkerGantrycraneId)
                    .HasMaxLength(4)
                    .HasColumnName("ST_CHKER_GANTRYCRANE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("開始チェッカのG/C ID");

                entity.Property(e => e.StackDirectionCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STACK_DIRECTION_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("YPプラン時に付与される蔵置方向指定 00:BAY昇順ROW昇順（Ｄｅｆ） 01:BAY昇順ROW降順指定  10:BAY降順ROW昇順指定  11:BAY降順ROW降順指定");

                entity.Property(e => e.StackOrderCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STACK_ORDER_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("YPプラン時に付与される置き方指定 00:指定無し 01:LDコンテナ蔵置BAY指定  02:DSコンテナ蔵置BAY指定  03:本船シーケンス蔵置SORT指定 1-:電源有無分別蔵置指定");

                entity.Property(e => e.StartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("START_DT")
                    .HasComment("作業開始予定時間。（作業指示への処理開始時間）YPプラン作成時は、プランニンググループで同一時間");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ターミナルオペレータＩＤ");

                entity.Property(e => e.ToBayCnt)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("TO_BAY_CNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("YPプラン時に指定されるTO BAYの繰り返し回数");

                entity.Property(e => e.ToBayInf)
                    .HasMaxLength(150)
                    .HasColumnName("TO_BAY_INF")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("YPプラン時に指定されるTO BAYの繰り返し例：A51A52A61A63…");

                entity.Property(e => e.ToStackStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TO_STACK_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("蔵置Toの状態情報0:未チェック 1:蔵置チェック完了 2:蔵置チェックNG");

                entity.Property(e => e.ToVehicleStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TO_VEHICLE_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車輌Toの状態情報0:未チェック 1:車輌チェック完了（配車） 2:配車チェックNG3:作業中 4:車輌からの拒否 9:作業完了");

                entity.Property(e => e.TrailerkindCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("TRAILERKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.TranshipClassId)
                    .HasMaxLength(1)
                    .HasColumnName("TRANSHIP_CLASS_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("L/F区分。トランシップ区分コード参照の事。L:ローカル F:フィーダ");

                entity.Property(e => e.UdOdId)
                    .HasMaxLength(2)
                    .HasColumnName("UD_OD_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ゲート搬入時に入力される蔵置の指定");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.VegetableInspectionKbn)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VEGETABLE_INSPECTION_KBN")
                    .HasDefaultValueSql("((0))")
                    .HasComment("本船 植物-動物検査フラグ");

                entity.Property(e => e.VehicleChangeFrom)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VEHICLE_CHANGE_FROM")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車両付替えフラグ（FROM）");

                entity.Property(e => e.VehicleChangeTo)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VEHICLE_CHANGE_TO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車両付替えフラグ（TO）");

                entity.Property(e => e.VehicleIdFrom)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("FROM作業指示を送信する車輌のID");

                entity.Property(e => e.VehicleIdTo)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("TO作業指示を送信する車輌のID");

                entity.Property(e => e.VehicleLoopCount)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VEHICLE_LOOP_COUNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車輌再配置カウント情報");

                entity.Property(e => e.VehicleLoopCountSi)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VEHICLE_LOOP_COUNT_SI")
                    .HasDefaultValueSql("((0))")
                    .HasComment("車輌再配置カウント情報(SI作業専用)");

                entity.Property(e => e.VesselBlockCounter)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("VESSEL_BLOCK_COUNTER")
                    .HasComment("チェッカの作業ブロック押下順番の制御用");

                entity.Property(e => e.VesselBlockIndexNo)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("VESSEL_BLOCK_INDEX_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("VPのプラン時に付与されるブロック順番号。");

                entity.Property(e => e.VesselBlockNo)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("VESSEL_BLOCK_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("VPのプラン時に付与されるブロック番号。");

                entity.Property(e => e.VesselBlockStatus)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_BLOCK_STATUS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("本船作業時の状態管理に使用。");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船の名称。ゲート及びVPプラン時に付与される。");

                entity.Property(e => e.VesselLinkNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("VESSEL_LINK_NO")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.VesselLocation)
                    .HasMaxLength(10)
                    .HasColumnName("VESSEL_LOCATION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("VPのプラン時にDS,LD作業での本船側ロケーションが付与される。");

                entity.Property(e => e.VesselMasterSerialNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("VESSEL_MASTER_SERIAL_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("VPのプラン時に付与される本船プラン通しでの通番号");

                entity.Property(e => e.VesselNcFlag)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_NC_FLAG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("本船作業時の状態管理に使用。");

                entity.Property(e => e.VesselStatus)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_STATUS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("本船作業時の状態管理に使用。");

                entity.Property(e => e.VesselStowageType)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_STOWAGE_TYPE")
                    .HasDefaultValueSql("((0))")
                    .HasComment("VPのプラン時に付与されるHOLD／DECK識別　０：HOLD、１：DECK　２：不明");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("VPのプラン時に付与される船社　ID。");

                entity.Property(e => e.WashInFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WASH_IN_FLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("水洗いフラグ");

                entity.Property(e => e.WorkReviseLevelCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WORK_REVISE_LEVEL_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("YPプラン時に付与される作業補正レベル 0:修正無 1:FROM補正のみ  2:TO上下補正含む 3:BAY内補正含む 4:BAY間補正含む");

                entity.Property(e => e.WorkStartSequenceNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("WORK_START_SEQUENCE_NO")
                    .HasDefaultValueSql("((0))")
                    .HasComment("チェッカの作業開始を行った順番");

                entity.Property(e => e.WorkStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WORK_STATUS_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("作業時の状態管理情報0:未発行 1:発行済み 2:作業拒否 8:作業完了（実績転記）9:送信処理完了（実績）");
            });

            modelBuilder.Entity<CtstWorkrangeCombination>(entity =>
            {
                entity.HasKey(e => new { e.VehicleId, e.VehicleKindCd, e.Lane, e.Bay, e.WorkAssignmentGrpId });

                entity.ToTable("CTST_WORKRANGE_COMBINATION");

                entity.HasComment("車輌作業範囲");

                entity.Property(e => e.VehicleId)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID")
                    .IsFixedLength()
                    .HasComment("車輌ID");

                entity.Property(e => e.VehicleKindCd)
                    .HasMaxLength(2)
                    .HasColumnName("VEHICLE_KIND_CD")
                    .IsFixedLength()
                    .HasComment("車輌種別コード");

                entity.Property(e => e.Lane)
                    .HasMaxLength(1)
                    .HasColumnName("LANE")
                    .IsFixedLength()
                    .HasComment("LANE");

                entity.Property(e => e.Bay)
                    .HasMaxLength(2)
                    .HasColumnName("BAY")
                    .IsFixedLength()
                    .HasComment("BAY");

                entity.Property(e => e.WorkAssignmentGrpId)
                    .HasMaxLength(10)
                    .HasColumnName("WORK_ASSIGNMENT_GRP_ID")
                    .HasComment("作業割当グループID");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.QuotaExist)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("QUOTA_EXIST")
                    .HasComment("有効／無効");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtstWorkrangeGroup>(entity =>
            {
                entity.HasKey(e => e.WorkAssignmentGrpId);

                entity.ToTable("CTST_WORKRANGE_GROUP");

                entity.HasComment("車輌作業範囲組み合わせ");

                entity.Property(e => e.WorkAssignmentGrpId)
                    .HasMaxLength(10)
                    .HasColumnName("WORK_ASSIGNMENT_GRP_ID")
                    .HasComment("作業割当グループID");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.QuotaState)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("QUOTA_STATE")
                    .HasComment("割当状態");

                entity.Property(e => e.ReleaseDt)
                    .HasColumnType("datetime")
                    .HasColumnName("RELEASE_DT")
                    .HasComment("解放予定日時");

                entity.Property(e => e.SettingDt)
                    .HasColumnType("datetime")
                    .HasColumnName("SETTING_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("設定日時");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VpBackgroundRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("VP_BACKGROUND_RGB")
                    .HasComment("VP背景RGB");

                entity.Property(e => e.VpFontRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("VP_FONT_RGB")
                    .HasDefaultValueSql("((16777215))")
                    .HasComment("VPフォントRGB");

                entity.Property(e => e.VpRegistry)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VP_REGISTRY")
                    .HasComment("VP登録状況");

                entity.Property(e => e.WorkrangeGroupNm)
                    .HasMaxLength(24)
                    .HasColumnName("WORKRANGE_GROUP_NM")
                    .HasComment("名称");

                entity.Property(e => e.YpBackgroundRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_BACKGROUND_RGB")
                    .HasDefaultValueSql("((16777215))")
                    .HasComment("YP背景RGB");

                entity.Property(e => e.YpFontRgb)
                    .HasColumnType("numeric(8, 0)")
                    .HasColumnName("YP_FONT_RGB")
                    .HasComment("YPフォントRGB");

                entity.Property(e => e.YpRegistry)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("YP_REGISTRY")
                    .HasComment("YP登録状況");
            });

            modelBuilder.Entity<CtstYardLocation>(entity =>
            {
                entity.HasKey(e => new { e.BerthId, e.TerminalOperatorId, e.Lane, e.Bay, e.RowNo, e.Tire });

                entity.ToTable("CTST_YARD_LOCATION");

                entity.HasComment("ヤードロケーション情報");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ターミナル オペレータID");

                entity.Property(e => e.Lane)
                    .HasMaxLength(2)
                    .HasColumnName("LANE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LANE");

                entity.Property(e => e.Bay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BAY")
                    .HasComment("BAY");

                entity.Property(e => e.RowNo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("ROW_NO")
                    .HasComment("ROW_NO");

                entity.Property(e => e.Tire)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TIRE")
                    .HasComment("TIRE");

                entity.Property(e => e.AreaUseKbn)
                    .HasMaxLength(2)
                    .HasColumnName("AREA_USE_KBN")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("蔵置区分");

                entity.Property(e => e.Block)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BLOCK")
                    .HasDefaultValueSql("((0))")
                    .HasComment("BLOCK");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS")
                    .HasComment("コメント");

                entity.Property(e => e.DisplayType)
                    .HasMaxLength(2)
                    .HasColumnName("DISPLAY_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("混在レーン表示種別");

                entity.Property(e => e.Location)
                    .HasMaxLength(16)
                    .HasColumnName("LOCATION")
                    .IsFixedLength()
                    .HasComment("ロケーション");

                entity.Property(e => e.StorageAttribute)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STORAGE_ATTRIBUTE")
                    .HasDefaultValueSql("((0))")
                    .HasComment("蔵置属性コード");

                entity.Property(e => e.StorageControl)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STORAGE_CONTROL")
                    .HasDefaultValueSql("((0))")
                    .HasComment("蔵置操作予約フラグ");

                entity.Property(e => e.SwitchLane)
                    .HasMaxLength(5)
                    .HasColumnName("SWITCH_LANE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("共用ＢＡＹ");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtstYpConfig>(entity =>
            {
                entity.HasKey(e => new { e.UserNm, e.SectionName, e.KeyName });

                entity.ToTable("CTST_YP_CONFIG");

                entity.HasComment("YP設定情報");

                entity.Property(e => e.UserNm)
                    .HasMaxLength(32)
                    .HasColumnName("USER_NM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ユーザー名");

                entity.Property(e => e.SectionName)
                    .HasMaxLength(30)
                    .HasColumnName("SECTION_NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("セクション名");

                entity.Property(e => e.KeyName)
                    .HasMaxLength(30)
                    .HasColumnName("KEY_NAME")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("キー名");

                entity.Property(e => e.Comments)
                    .HasMaxLength(2000)
                    .HasColumnName("COMMENTS")
                    .HasComment("項目の説明");

                entity.Property(e => e.KeyValue)
                    .HasMaxLength(1000)
                    .HasColumnName("KEY_VALUE")
                    .HasComment("値");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtsvBookingSummary>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CTSV_BOOKING_SUMMARY");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("BOOKING_NO")
                    .IsFixedLength();

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CARGO_TYPE_ID");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .IsFixedLength();

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("LD_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.OndockFlg)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ONDOCK_FLG")
                    .IsFixedLength();

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("POD")
                    .IsFixedLength();

                entity.Property(e => e.SizetypeCount).HasColumnName("SIZETYPE_COUNT");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VoyageNo)
                    .HasMaxLength(7)
                    .IsUnicode(false)
                    .HasColumnName("VOYAGE_NO")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CtsvContainerSearch>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CTSV_CONTAINER_SEARCH");

                entity.Property(e => e.AlterCargohandlingNo)
                    .HasMaxLength(10)
                    .HasColumnName("ALTER_CARGOHANDLING_NO")
                    .IsFixedLength();

                entity.Property(e => e.AlterGantryCraneId)
                    .HasMaxLength(4)
                    .HasColumnName("ALTER_GANTRY_CRANE_ID")
                    .IsFixedLength();

                entity.Property(e => e.AlterSequenceNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("ALTER_SEQUENCE_NO");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(3)
                    .HasColumnName("CARGO_TYPE_ID")
                    .IsFixedLength();

                entity.Property(e => e.ChassisId)
                    .HasMaxLength(10)
                    .HasColumnName("CHASSIS_ID")
                    .IsFixedLength();

                entity.Property(e => e.ChassisStatus)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CHASSIS_STATUS");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.CorrectionContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CORRECTION_CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.CorrectionContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CORRECTION_CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.CscPlateSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CSC_PLATE_SW");

                entity.Property(e => e.CustomsSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CUSTOMS_SW");

                entity.Property(e => e.Dist)
                    .HasMaxLength(3)
                    .HasColumnName("DIST")
                    .IsFixedLength();

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .IsFixedLength();

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.LocationFrom)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_FROM")
                    .IsFixedLength();

                entity.Property(e => e.LocationTo)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_TO")
                    .IsFixedLength();

                entity.Property(e => e.OdrIdFrom)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID_FROM")
                    .IsFixedLength();

                entity.Property(e => e.OdrIdTo)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID_TO")
                    .IsFixedLength();

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .HasColumnName("OPERATIONKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .HasColumnName("POD")
                    .IsFixedLength();

                entity.Property(e => e.PrivateOperationkindFrom)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_FROM")
                    .IsFixedLength();

                entity.Property(e => e.PrivateOperationkindTo)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_TO")
                    .IsFixedLength();

                entity.Property(e => e.SealSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("SEAL_SW");

                entity.Property(e => e.SideDamageCnt)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("SIDE_DAMAGE_CNT");

                entity.Property(e => e.SideDamageInf)
                    .HasMaxLength(256)
                    .HasColumnName("SIDE_DAMAGE_INF")
                    .IsFixedLength();

                entity.Property(e => e.TopDamageCnt)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("TOP_DAMAGE_CNT");

                entity.Property(e => e.TopDamageInf)
                    .HasMaxLength(256)
                    .HasColumnName("TOP_DAMAGE_INF")
                    .IsFixedLength();

                entity.Property(e => e.TranshipClassId)
                    .HasMaxLength(1)
                    .HasColumnName("TRANSHIP_CLASS_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselBlockIndexNo)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("VESSEL_BLOCK_INDEX_NO");

                entity.Property(e => e.VesselBlockNo)
                    .HasColumnType("numeric(3, 0)")
                    .HasColumnName("VESSEL_BLOCK_NO");

                entity.Property(e => e.VesselBlockStatus)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_BLOCK_STATUS");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselLinkNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("VESSEL_LINK_NO");

                entity.Property(e => e.VesselLocation)
                    .HasMaxLength(10)
                    .HasColumnName("VESSEL_LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.VesselMasterSerialNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("VESSEL_MASTER_SERIAL_NO");

                entity.Property(e => e.VesselNcFlag)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_NC_FLAG");

                entity.Property(e => e.VesselStatus)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_STATUS");

                entity.Property(e => e.VesselStowageType)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_STOWAGE_TYPE");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CtsvCpcWorkList2>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CTSV_CPC_WORK_LIST2");

                entity.Property(e => e.AlterCargohandlingNo)
                    .HasMaxLength(10)
                    .HasColumnName("ALTER_CARGOHANDLING_NO")
                    .IsFixedLength();

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.CargohandringIssueClass)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CARGOHANDRING_ISSUE_CLASS");

                entity.Property(e => e.ChassisAllocateCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CHASSIS_ALLOCATE_CD");

                entity.Property(e => e.ChassisId)
                    .HasMaxLength(10)
                    .HasColumnName("CHASSIS_ID")
                    .IsFixedLength();

                entity.Property(e => e.ChassisStatus)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CHASSIS_STATUS");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.Dist)
                    .HasMaxLength(3)
                    .HasColumnName("DIST")
                    .IsFixedLength();

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.FfContainreNo)
                    .HasMaxLength(13)
                    .HasColumnName("FF_CONTAINRE_NO")
                    .IsFixedLength();

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .IsFixedLength();

                entity.Property(e => e.FromVehicleStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("FROM_VEHICLE_STATUS_CD");

                entity.Property(e => e.GroupId)
                    .HasMaxLength(12)
                    .HasColumnName("GROUP_ID")
                    .IsFixedLength();

                entity.Property(e => e.IssueTime)
                    .HasColumnType("datetime")
                    .HasColumnName("ISSUE_TIME");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.LocationFrom)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_FROM")
                    .IsFixedLength();

                entity.Property(e => e.LocationTo)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION_TO")
                    .IsFixedLength();

                entity.Property(e => e.OdrId)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID")
                    .IsFixedLength();

                entity.Property(e => e.OdrIdFrom)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID_FROM")
                    .IsFixedLength();

                entity.Property(e => e.OdrIdTo)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID_TO")
                    .IsFixedLength();

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .HasColumnName("OPERATIONKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.OvertimeSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("OVERTIME_SW");

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .HasColumnName("PLACARD_NO")
                    .IsFixedLength();

                entity.Property(e => e.PlanningGroupNo)
                    .HasColumnType("numeric(11, 0)")
                    .HasColumnName("PLANNING_GROUP_NO");

                entity.Property(e => e.PowersupplyFromSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("POWERSUPPLY_FROM_SW");

                entity.Property(e => e.PowersupplyToSw)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("POWERSUPPLY_TO_SW");

                entity.Property(e => e.PrivateOperationkindFrom)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_FROM")
                    .IsFixedLength();

                entity.Property(e => e.PrivateOperationkindTo)
                    .HasMaxLength(2)
                    .HasColumnName("PRIVATE_OPERATIONKIND_TO")
                    .IsFixedLength();

                entity.Property(e => e.ReeferClass)
                    .HasMaxLength(1)
                    .HasColumnName("REEFER_CLASS")
                    .IsFixedLength();

                entity.Property(e => e.RepairFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REPAIR_FLG");

                entity.Property(e => e.SequenceNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("SEQUENCE_NO");

                entity.Property(e => e.StartDt)
                    .HasMaxLength(4000)
                    .HasColumnName("START_DT");

                entity.Property(e => e.ToVehicleStatusCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TO_VEHICLE_STATUS_CD");

                entity.Property(e => e.TranshipClassId)
                    .HasMaxLength(1)
                    .HasColumnName("TRANSHIP_CLASS_ID")
                    .IsFixedLength();

                entity.Property(e => e.VegetableInspectionKbn)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VEGETABLE_INSPECTION_KBN");

                entity.Property(e => e.VehicleIdFrom)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID_FROM")
                    .IsFixedLength();

                entity.Property(e => e.VehicleIdTo)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID_TO")
                    .IsFixedLength();

                entity.Property(e => e.VehicleOperatorFrom)
                    .HasMaxLength(5)
                    .HasColumnName("VEHICLE_OPERATOR_FROM")
                    .IsFixedLength();

                entity.Property(e => e.VehicleOperatorTo)
                    .HasMaxLength(5)
                    .HasColumnName("VEHICLE_OPERATOR_TO")
                    .IsFixedLength();

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselLocation)
                    .HasMaxLength(10)
                    .HasColumnName("VESSEL_LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();

                entity.Property(e => e.WashInFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WASH_IN_FLG");
            });

            modelBuilder.Entity<CtsvPortscheduleUnique>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CTSV_PORTSCHEDULE_UNIQUE");

                entity.Property(e => e.AlongSideId)
                    .HasMaxLength(3)
                    .HasColumnName("ALONG_SIDE_ID")
                    .IsFixedLength();

                entity.Property(e => e.AtaDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ATA_DT");

                entity.Property(e => e.AtdDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ATD_DT");

                entity.Property(e => e.BdlGrp)
                    .HasMaxLength(15)
                    .HasColumnName("BDL_GRP")
                    .IsFixedLength();

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.CargohandlingEndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CARGOHANDLING_END_DT");

                entity.Property(e => e.CargohandlingStartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CARGOHANDLING_START_DT");

                entity.Property(e => e.CfscutDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CFSCUT_DT");

                entity.Property(e => e.CoastLineFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("COAST_LINE_FLG");

                entity.Property(e => e.Comments)
                    .HasMaxLength(128)
                    .HasColumnName("COMMENTS");

                entity.Property(e => e.CycutDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CYCUT_DT");

                entity.Property(e => e.CyopenDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CYOPEN_DT");

                entity.Property(e => e.DeleteFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("DELETE_FLG");

                entity.Property(e => e.DisAreaBackcolor)
                    .HasMaxLength(8)
                    .HasColumnName("DIS_AREA_BACKCOLOR")
                    .IsFixedLength();

                entity.Property(e => e.DischargingContainer20ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("DISCHARGING_CONTAINER20FT_CNT");

                entity.Property(e => e.DischargingContainer40ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("DISCHARGING_CONTAINER40FT_CNT");

                entity.Property(e => e.DsEndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("DS_END_DT");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.EtaDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETA_DT");

                entity.Property(e => e.EtdDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETD_DT");

                entity.Property(e => e.FixedFlg)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("FIXED_FLG");

                entity.Property(e => e.FulsuNm)
                    .HasMaxLength(8)
                    .HasColumnName("FULSU_NM")
                    .IsFixedLength();

                entity.Property(e => e.GantryCraneId1)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID_1")
                    .IsFixedLength();

                entity.Property(e => e.GantryCraneId2)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID_2")
                    .IsFixedLength();

                entity.Property(e => e.GantryCraneId3)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID_3")
                    .IsFixedLength();

                entity.Property(e => e.GantryCraneId4)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID_4")
                    .IsFixedLength();

                entity.Property(e => e.GantryCraneId5)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID_5")
                    .IsFixedLength();

                entity.Property(e => e.GateInCyNm)
                    .HasMaxLength(10)
                    .HasColumnName("GATE_IN_CY_NM")
                    .IsFixedLength();

                entity.Property(e => e.Gc1EndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC1_END_DT");

                entity.Property(e => e.Gc1StartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC1_START_DT");

                entity.Property(e => e.Gc2EndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC2_END_DT");

                entity.Property(e => e.Gc2StartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC2_START_DT");

                entity.Property(e => e.Gc3EndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC3_END_DT");

                entity.Property(e => e.Gc3StartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC3_START_DT");

                entity.Property(e => e.Gc4EndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC4_END_DT");

                entity.Property(e => e.Gc4StartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("GC4_START_DT");

                entity.Property(e => e.HandlingTotalsCnt)
                    .HasColumnType("numeric(6, 0)")
                    .HasColumnName("HANDLING_TOTALS_CNT");

                entity.Property(e => e.HouseBitBerth)
                    .HasMaxLength(5)
                    .HasColumnName("HOUSE_BIT_BERTH")
                    .IsFixedLength();

                entity.Property(e => e.HouseBitPosition)
                    .HasMaxLength(5)
                    .HasColumnName("HOUSE_BIT_POSITION")
                    .IsFixedLength();

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.Line)
                    .HasMaxLength(11)
                    .HasColumnName("LINE")
                    .IsFixedLength();

                entity.Property(e => e.LoadedDateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("LOADED_DATE_DT");

                entity.Property(e => e.LoadingContainer20ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("LOADING_CONTAINER20FT_CNT");

                entity.Property(e => e.LoadingContainer40ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("LOADING_CONTAINER40FT_CNT");

                entity.Property(e => e.LoadingListCnt)
                    .HasMaxLength(5)
                    .HasColumnName("LOADING_LIST_CNT")
                    .IsFixedLength();

                entity.Property(e => e.NumberOfGangCnt)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("NUMBER_OF_GANG_CNT");

                entity.Property(e => e.OffdockFlg).HasColumnName("OFFDOCK_FLG");

                entity.Property(e => e.OndockFlg).HasColumnName("ONDOCK_FLG");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.PortOfBefore)
                    .HasMaxLength(5)
                    .HasColumnName("PORT_OF_BEFORE")
                    .IsFixedLength();

                entity.Property(e => e.PortOfFinalDestination)
                    .HasMaxLength(5)
                    .HasColumnName("PORT_OF_FINAL_DESTINATION")
                    .IsFixedLength();

                entity.Property(e => e.PortOfNextDestination)
                    .HasMaxLength(5)
                    .HasColumnName("PORT_OF_NEXT_DESTINATION")
                    .IsFixedLength();

                entity.Property(e => e.RemarkDischarge)
                    .HasMaxLength(60)
                    .HasColumnName("REMARK_DISCHARGE")
                    .IsFixedLength();

                entity.Property(e => e.RemarkLoading)
                    .HasMaxLength(60)
                    .HasColumnName("REMARK_LOADING")
                    .IsFixedLength();

                entity.Property(e => e.RemarkVessel)
                    .HasMaxLength(100)
                    .HasColumnName("REMARK_VESSEL")
                    .IsFixedLength();

                entity.Property(e => e.ShiftCel2cel20ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("SHIFT_CEL2CEL20FT_CNT");

                entity.Property(e => e.ShiftCel2cel40ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("SHIFT_CEL2CEL40FT_CNT");

                entity.Property(e => e.ShiftOnceland20ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("SHIFT_ONCELAND20FT_CNT");

                entity.Property(e => e.ShiftOnceland40ftCnt)
                    .HasColumnType("numeric(4, 0)")
                    .HasColumnName("SHIFT_ONCELAND40FT_CNT");

                entity.Property(e => e.SpecialfreightNm)
                    .HasMaxLength(60)
                    .HasColumnName("SPECIALFREIGHT_NM")
                    .IsFixedLength();

                entity.Property(e => e.TotalOffdockFlg).HasColumnName("TOTAL_OFFDOCK_FLG");

                entity.Property(e => e.TotalOndockFlg).HasColumnName("TOTAL_ONDOCK_FLG");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselDischargingSts)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_DISCHARGING_STS");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselLoadingSts)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_LOADING_STS");

                entity.Property(e => e.VesselPlanSts)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_PLAN_STS");

                entity.Property(e => e.VesselSiyakuNm)
                    .HasMaxLength(30)
                    .HasColumnName("VESSEL_SIYAKU_NM")
                    .IsFixedLength();

                entity.Property(e => e.VesselStartSts)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_START_STS");

                entity.Property(e => e.VesselWorkEnd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_WORK_END");

                entity.Property(e => e.VesselWorkSts)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("VESSEL_WORK_STS");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CtsvYardHistory>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CTSV_YARD_HISTORY");

                entity.Property(e => e.Bay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BAY");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.Block)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BLOCK");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.Lane)
                    .HasMaxLength(1)
                    .HasColumnName("LANE")
                    .IsFixedLength();

                entity.Property(e => e.Location)
                    .HasMaxLength(6)
                    .HasColumnName("LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.OdrId)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID")
                    .IsFixedLength();

                entity.Property(e => e.RowNo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("ROW_NO");

                entity.Property(e => e.SetDt)
                    .HasColumnType("datetime")
                    .HasColumnName("SET_DT");

                entity.Property(e => e.StorageAttribute)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STORAGE_ATTRIBUTE");

                entity.Property(e => e.StorageControl)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STORAGE_CONTROL");

                entity.Property(e => e.StoragestatusCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STORAGESTATUS_CD");

                entity.Property(e => e.Tire)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TIRE");
            });

            modelBuilder.Entity<CtsvYardNewest>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CTSV_YARD_NEWEST");

                entity.Property(e => e.Bay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BAY");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.Block)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BLOCK");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.Lane)
                    .HasMaxLength(1)
                    .HasColumnName("LANE")
                    .IsFixedLength();

                entity.Property(e => e.Location)
                    .HasMaxLength(5)
                    .HasColumnName("LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.OdrId)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID")
                    .IsFixedLength();

                entity.Property(e => e.RowNo)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("ROW_NO");

                entity.Property(e => e.SetDt)
                    .HasColumnType("datetime")
                    .HasColumnName("SET_DT");

                entity.Property(e => e.StorageAttribute)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STORAGE_ATTRIBUTE");

                entity.Property(e => e.StorageControl)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STORAGE_CONTROL");

                entity.Property(e => e.StoragestatusCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STORAGESTATUS_CD");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .IsFixedLength();

                entity.Property(e => e.Tire)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TIRE");
            });

            modelBuilder.Entity<CtswAllocateControl>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("CTSW_ALLOCATE_CONTROL");

                entity.HasComment("アロケーション制御情報");

                entity.Property(e => e.LastDiflg)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("LAST_DIFLG")
                    .HasDefaultValueSql("((0))")
                    .HasComment("最終確保方向フラグ");

                entity.Property(e => e.LastSecuredTurn)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("LAST_SECURED_TURN")
                    .HasDefaultValueSql("((0))")
                    .HasComment("最終確保順番");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<CtswPlanSequence>(entity =>
            {
                entity.HasKey(e => new { e.SequenceNo, e.PlanningGroupNo, e.PlanType, e.ContainerNo, e.LocationFrom, e.LocationTo });

                entity.ToTable("CTSW_PLAN_SEQUENCE");

                entity.HasComment("マーシャリングプラン情報");

                entity.Property(e => e.SequenceNo)
                    .HasColumnType("numeric(5, 0)")
                    .HasColumnName("SEQUENCE_NO")
                    .HasComment("シーケンスNo");

                entity.Property(e => e.PlanningGroupNo)
                    .HasColumnType("numeric(11, 0)")
                    .HasColumnName("PLANNING_GROUP_NO")
                    .HasComment("PlanninngNo");

                entity.Property(e => e.PlanType)
                    .HasMaxLength(3)
                    .HasColumnName("PLAN_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("プラン識別");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.LocationFrom)
                    .HasMaxLength(7)
                    .HasColumnName("LOCATION_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("FROM LOCATION");

                entity.Property(e => e.LocationTo)
                    .HasMaxLength(7)
                    .HasColumnName("LOCATION_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("TO LOCATION");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("('C11')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.ChassisAllocateCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("CHASSIS_ALLOCATE_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("シャーシ使用指定");

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .HasColumnName("CONTAINER_SIZE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("サイズ");

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .HasColumnName("CONTAINER_TYPE")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("タイプ");

                entity.Property(e => e.EstimationCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("ESTIMATION_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("評価結果フラグ");

                entity.Property(e => e.OdrId)
                    .HasMaxLength(21)
                    .HasColumnName("ODR_ID")
                    .IsFixedLength()
                    .HasComment("ORDID");

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .HasColumnName("OPERATIONKIND_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("作業種別");

                entity.Property(e => e.RegistCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("REGIST_CD")
                    .HasDefaultValueSql("((0))")
                    .HasComment("登録指定フラグ");

                entity.Property(e => e.RequestingAgencyCd)
                    .HasMaxLength(2)
                    .HasColumnName("REQUESTING_AGENCY_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("発行元種別");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("((38))")
                    .IsFixedLength()
                    .HasComment("営業所コード");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");

                entity.Property(e => e.VehicleIdFrom)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID_FROM")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("FROM車輌");

                entity.Property(e => e.VehicleIdTo)
                    .HasMaxLength(10)
                    .HasColumnName("VEHICLE_ID_TO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("TO車輌");

                entity.Property(e => e.WorkReviseLevelCd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("WORK_REVISE_LEVEL_CD")
                    .HasDefaultValueSql("((2))")
                    .HasComment("補正フラグ");
            });

            modelBuilder.Entity<CtswVesselworkInfo>(entity =>
            {
                entity.HasKey(e => new { e.DsVoyageNo, e.LdVoyageNo, e.VesselId, e.BerthId, e.TerminalOperatorId, e.GantryCraneId });

                entity.ToTable("CTSW_VESSELWORK_INFO");

                entity.HasComment("本船作業管理");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISCHARGING VOYAGE NO");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING VOYAGE NO");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ターミナルオペレータID");

                entity.Property(e => e.GantryCraneId)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("G/C_ID");

                entity.Property(e => e.AlongSideId)
                    .HasMaxLength(3)
                    .HasColumnName("ALONG_SIDE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("接舷向きコード");

                entity.Property(e => e.AtaDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ATA_DT")
                    .HasComment("ATA");

                entity.Property(e => e.AtdDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ATD_DT")
                    .HasComment("ATD");

                entity.Property(e => e.CargohandlingEndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CARGOHANDLING_END_DT")
                    .HasComment("荷役終了日時");

                entity.Property(e => e.CargohandlingStartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CARGOHANDLING_START_DT")
                    .HasComment("荷役開始日時");

                entity.Property(e => e.DsWorkEndSts)
                    .HasMaxLength(1)
                    .HasColumnName("DS_WORK_END_STS")
                    .HasDefaultValueSql("('0')")
                    .IsFixedLength()
                    .HasComment("DS作業完了状態");

                entity.Property(e => e.EtaDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETA_DT")
                    .HasComment("ETA");

                entity.Property(e => e.EtdDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETD_DT")
                    .HasComment("ETD");

                entity.Property(e => e.ExclusivePlanSts)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("EXCLUSIVE_PLAN_STS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("プラン編集状態 0：編集なし 2：編集中");

                entity.Property(e => e.FoTerminalId)
                    .HasMaxLength(10)
                    .HasColumnName("FO_TERMINAL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("フォアマンID");

                entity.Property(e => e.IsAutoIssueLd)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("IS_AUTO_ISSUE_LD");

                entity.Property(e => e.LdWorkEndSts)
                    .HasMaxLength(1)
                    .HasColumnName("LD_WORK_END_STS")
                    .HasDefaultValueSql("('0')")
                    .IsFixedLength()
                    .HasComment("LD作業完了状態");

                entity.Property(e => e.PlanChangeCount)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("PLAN_CHANGE_COUNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("本船プラン編集カウント(0～19、19を超えたら0に戻る)");

                entity.Property(e => e.SideChekerId)
                    .HasMaxLength(10)
                    .HasColumnName("SIDE_CHEKER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("サイドチェッカID");

                entity.Property(e => e.SideOpIdHistory)
                    .HasMaxLength(50)
                    .HasColumnName("SIDE_OP_ID_HISTORY")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("サイドチェッカオペレータID履歴");

                entity.Property(e => e.TopChekerId)
                    .HasMaxLength(10)
                    .HasColumnName("TOP_CHEKER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("トップチェッカID");

                entity.Property(e => e.TopOpIdHistory)
                    .HasMaxLength(50)
                    .HasColumnName("TOP_OP_ID_HISTORY")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("トップチェッカオペレータID履歴");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("プラン排他フラグ");

                entity.Property(e => e.VesselStartSts)
                    .HasMaxLength(1)
                    .HasColumnName("VESSEL_START_STS")
                    .HasDefaultValueSql("('0')")
                    .IsFixedLength()
                    .HasComment("本船作業開始状態(GC別)");

                entity.Property(e => e.WorkChassisCnt)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("WORK_CHASSIS_CNT");
            });

            modelBuilder.Entity<CtswVesselworkInfoHist>(entity =>
            {
                entity.HasKey(e => e.Seq);

                entity.ToTable("CTSW_VESSELWORK_INFO_HIST");

                entity.HasComment("本船作業管理ヒストリー");

                entity.Property(e => e.Seq)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("SEQ");

                entity.Property(e => e.AlongSideId)
                    .HasMaxLength(3)
                    .HasColumnName("ALONG_SIDE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("接舷向きコード");

                entity.Property(e => e.AtaDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ATA_DT")
                    .HasComment("ATA");

                entity.Property(e => e.AtdDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ATD_DT")
                    .HasComment("ATD");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("バースID");

                entity.Property(e => e.CargohandlingEndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CARGOHANDLING_END_DT")
                    .HasComment("荷役終了日時");

                entity.Property(e => e.CargohandlingStartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("CARGOHANDLING_START_DT")
                    .HasComment("荷役開始日時");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("DISCHARGING VOYAGE NO");

                entity.Property(e => e.DsWorkEndSts)
                    .HasMaxLength(1)
                    .HasColumnName("DS_WORK_END_STS")
                    .HasDefaultValueSql("('0')")
                    .IsFixedLength()
                    .HasComment("DS作業完了状態");

                entity.Property(e => e.EtaDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETA_DT")
                    .HasComment("ETA");

                entity.Property(e => e.EtdDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETD_DT")
                    .HasComment("ETD");

                entity.Property(e => e.ExclusivePlanSts)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("EXCLUSIVE_PLAN_STS")
                    .HasDefaultValueSql("((0))")
                    .HasComment("プラン編集状態 0：編集なし 2：編集中");

                entity.Property(e => e.FoTerminalId)
                    .HasMaxLength(10)
                    .HasColumnName("FO_TERMINAL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("フォアマンID");

                entity.Property(e => e.GantryCraneId)
                    .HasMaxLength(4)
                    .HasColumnName("GANTRY_CRANE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("G/C_ID");

                entity.Property(e => e.Kind)
                    .HasMaxLength(3)
                    .HasColumnName("KIND")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("更新区分");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("LOADING VOYAGE NO");

                entity.Property(e => e.LdWorkEndSts)
                    .HasMaxLength(1)
                    .HasColumnName("LD_WORK_END_STS")
                    .HasDefaultValueSql("('0')")
                    .IsFixedLength()
                    .HasComment("LD作業完了状態");

                entity.Property(e => e.OldBerthId)
                    .HasMaxLength(5)
                    .HasColumnName("OLD_BERTH_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("旧バースID");

                entity.Property(e => e.OldDsVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("OLD_DS_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("旧DISCHARGING VOYAGE NO");

                entity.Property(e => e.OldGantryCraneId)
                    .HasMaxLength(4)
                    .HasColumnName("OLD_GANTRY_CRANE_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("旧G/C_ID");

                entity.Property(e => e.OldLdVoyageNo)
                    .HasMaxLength(11)
                    .HasColumnName("OLD_LD_VOYAGE_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("旧LOADING VOYAGE NO");

                entity.Property(e => e.OldTerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("OLD_TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("旧ターミナルオペレータID");

                entity.Property(e => e.OldVesselId)
                    .HasMaxLength(4)
                    .HasColumnName("OLD_VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("旧本船ID");

                entity.Property(e => e.PlanChangeCount)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("PLAN_CHANGE_COUNT")
                    .HasDefaultValueSql("((0))")
                    .HasComment("本船プラン編集カウント(0～19、19を超えたら0に戻る)");

                entity.Property(e => e.SideChekerId)
                    .HasMaxLength(10)
                    .HasColumnName("SIDE_CHEKER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("サイドチェッカID");

                entity.Property(e => e.SideOpIdHistory)
                    .HasMaxLength(50)
                    .HasColumnName("SIDE_OP_ID_HISTORY")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("サイドチェッカオペレータID履歴");

                entity.Property(e => e.TerminalOperatorId)
                    .HasMaxLength(4)
                    .HasColumnName("TERMINAL_OPERATOR_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ターミナルオペレータID");

                entity.Property(e => e.TopChekerId)
                    .HasMaxLength(10)
                    .HasColumnName("TOP_CHEKER_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("トップチェッカID");

                entity.Property(e => e.TopOpIdHistory)
                    .HasMaxLength(50)
                    .HasColumnName("TOP_OP_ID_HISTORY")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("トップチェッカオペレータID履歴");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("取込日時");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(4)
                    .HasColumnName("VESSEL_ID")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("本船ID");

                entity.Property(e => e.VesselStartSts)
                    .HasMaxLength(1)
                    .HasColumnName("VESSEL_START_STS")
                    .HasDefaultValueSql("('0')")
                    .IsFixedLength()
                    .HasComment("本船作業開始状態(GC別)");
            });

            modelBuilder.Entity<PlanTable>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("PLAN_TABLE");

                entity.HasComment("SQL計測用");

                entity.Property(e => e.Bytes)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("BYTES");

                entity.Property(e => e.Cardinality)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("CARDINALITY");

                entity.Property(e => e.Cost)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("COST");

                entity.Property(e => e.Id)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("ID");

                entity.Property(e => e.ObjectInstance)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("OBJECT_INSTANCE");

                entity.Property(e => e.ObjectName)
                    .HasMaxLength(30)
                    .HasColumnName("OBJECT_NAME");

                entity.Property(e => e.ObjectNode)
                    .HasMaxLength(128)
                    .HasColumnName("OBJECT_NODE");

                entity.Property(e => e.ObjectOwner)
                    .HasMaxLength(30)
                    .HasColumnName("OBJECT_OWNER");

                entity.Property(e => e.ObjectType)
                    .HasMaxLength(30)
                    .HasColumnName("OBJECT_TYPE");

                entity.Property(e => e.Operation)
                    .HasMaxLength(30)
                    .HasColumnName("OPERATION");

                entity.Property(e => e.Optimizer)
                    .HasMaxLength(255)
                    .HasColumnName("OPTIMIZER");

                entity.Property(e => e.Options)
                    .HasMaxLength(30)
                    .HasColumnName("OPTIONS");

                entity.Property(e => e.Other)
                    .HasColumnType("ntext")
                    .HasColumnName("OTHER");

                entity.Property(e => e.OtherTag)
                    .HasMaxLength(255)
                    .HasColumnName("OTHER_TAG");

                entity.Property(e => e.ParentId)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("PARENT_ID");

                entity.Property(e => e.PartitionId)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("PARTITION_ID");

                entity.Property(e => e.PartitionStart)
                    .HasMaxLength(255)
                    .HasColumnName("PARTITION_START");

                entity.Property(e => e.PartitionStop)
                    .HasMaxLength(255)
                    .HasColumnName("PARTITION_STOP");

                entity.Property(e => e.Position)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("POSITION");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(80)
                    .HasColumnName("REMARKS");

                entity.Property(e => e.SearchColumns)
                    .HasColumnType("numeric(18, 0)")
                    .HasColumnName("SEARCH_COLUMNS");

                entity.Property(e => e.StatementId)
                    .HasMaxLength(30)
                    .HasColumnName("STATEMENT_ID");

                entity.Property(e => e.Timestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("TIMESTAMP");
            });

            modelBuilder.Entity<ToscstContainerLocationHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_CONTAINER_LOCATION_HIST");

                entity.Property(e => e.Bay).HasColumnName("BAY");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.Lane)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("LANE")
                    .IsFixedLength();

                entity.Property(e => e.Location)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.RowNo).HasColumnName("ROW_NO");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.StoragestatusCd).HasColumnName("STORAGESTATUS_CD");

                entity.Property(e => e.Tier).HasColumnName("TIER");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstFlagHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_FLAG_HIST");

                entity.Property(e => e.DbSeq).HasColumnName("DB_SEQ");

                entity.Property(e => e.Flag).HasColumnName("FLAG");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.TableName)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TABLE_NAME")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstGateinCHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_GATEIN_C_HIST");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstGateinEHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_GATEIN_E_HIST");

                entity.Property(e => e.AllocationFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ALLOCATION_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.Location)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstGateinFHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_GATEIN_F_HIST");

                entity.Property(e => e.AllocationFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ALLOCATION_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("ERROR_CNT");

                entity.Property(e => e.Location)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq)
                    .HasColumnType("numeric(20, 0)")
                    .HasColumnName("SEQ");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstGateinHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_GATEIN_HIST");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.GateLaneNo)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("GATE_LANE_NO")
                    .IsFixedLength();

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PLACARD_NO")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.RegistrationId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REGISTRATION_ID")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.TrailerkindCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("TRAILERKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstGateinHistBk>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_GATEIN_HIST_BK");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PLACARD_NO")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.RegistrationId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REGISTRATION_ID")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.TrailerkindCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("TRAILERKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstGateinPHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_GATEIN_P_HIST");

                entity.Property(e => e.AllocationFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ALLOCATION_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.Location)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstGateoutAccCHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_GATEOUT_ACC_C_HIST");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstGateoutAccEHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_GATEOUT_ACC_E_HIST");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNoRes)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO_RES")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.Location)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.PickupType)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PICKUP_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.RankCd)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD")
                    .IsFixedLength();

                entity.Property(e => e.RankCdRes)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD_RES")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.ShiftingCount).HasColumnName("SHIFTING_COUNT");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.SubSeq).HasColumnName("SUB_SEQ");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<ToscstGateoutAccFHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_GATEOUT_ACC_F_HIST");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.Location)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.ShiftingCount).HasColumnName("SHIFTING_COUNT");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.TorailerLane)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TORAILER_LANE")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstGateoutAccHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_GATEOUT_ACC_HIST");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.ExtentionFlag).HasColumnName("EXTENTION_FLAG");

                entity.Property(e => e.GateLaneNo)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("GATE_LANE_NO")
                    .IsFixedLength();

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("OPERATIONKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PLACARD_NO")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.RegistrationId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REGISTRATION_ID")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.TrailerkindCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("TRAILERKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstGateoutAccPHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_GATEOUT_ACC_P_HIST");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNoNew)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO_NEW")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.Location)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.PickupType)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PICKUP_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.PositioningNo)
                    .HasMaxLength(35)
                    .IsUnicode(false)
                    .HasColumnName("POSITIONING_NO")
                    .IsFixedLength();

                entity.Property(e => e.RankCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD")
                    .IsFixedLength();

                entity.Property(e => e.RankCdNew)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD_NEW")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.ShiftingCount).HasColumnName("SHIFTING_COUNT");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<ToscstGateoutHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_GATEOUT_HIST");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.RegistrationId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REGISTRATION_ID")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstVanChgHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_VAN_CHG_HIST");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNoNew)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO_NEW")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSize)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.Location)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.LocationNew)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION_NEW")
                    .IsFixedLength();

                entity.Property(e => e.NewPickupId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("NEW_PICKUP_ID")
                    .IsFixedLength();

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.PickupType)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PICKUP_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PLACARD_NO")
                    .IsFixedLength();

                entity.Property(e => e.PlacardNoNew)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PLACARD_NO_NEW")
                    .IsFixedLength();

                entity.Property(e => e.RankCd)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD")
                    .IsFixedLength();

                entity.Property(e => e.RankCdNew)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD_NEW")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.ReturnId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RETURN_ID")
                    .IsFixedLength();

                entity.Property(e => e.ReturnedLocation)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("RETURNED_LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<ToscstWorkResultHist>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TOSCST_WORK_RESULT_HIST");

                entity.Property(e => e.AlterCargohandlingNo)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ALTER_CARGOHANDLING_NO")
                    .IsFixedLength();

                entity.Property(e => e.AlterGantryCraneId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("ALTER_GANTRY_CRANE_ID")
                    .IsFixedLength();

                entity.Property(e => e.AlterSequenceNo).HasColumnName("ALTER_SEQUENCE_NO");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

                entity.Property(e => e.BerthIdFrom)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID_FROM")
                    .IsFixedLength();

                entity.Property(e => e.BerthIdTo)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("BERTH_ID_TO")
                    .IsFixedLength();

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CARGO_TYPE_ID")
                    .IsFixedLength();

                entity.Property(e => e.ChassisId)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CHASSIS_ID")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNoTo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO_TO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerOriginalHeight)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_ORIGINAL_HEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.ContainerOriginalSize)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_ORIGINAL_SIZE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSizeFrom)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_SIZE_FROM")
                    .IsFixedLength();

                entity.Property(e => e.ContainerSizeTo)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_SIZE_TO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerType)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE")
                    .IsFixedLength();

                entity.Property(e => e.ContainerTypeFrom)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE_FROM")
                    .IsFixedLength();

                entity.Property(e => e.ContainerTypeTo)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_TYPE_TO")
                    .IsFixedLength();

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("DS_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .IsFixedLength();

                entity.Property(e => e.GrossWeight)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("GROSS_WEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("LD_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.LocationFrom)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION_FROM")
                    .IsFixedLength();

                entity.Property(e => e.LocationTo)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION_TO")
                    .IsFixedLength();

                entity.Property(e => e.OdrId)
                    .HasMaxLength(21)
                    .IsUnicode(false)
                    .HasColumnName("ODR_ID")
                    .IsFixedLength();

                entity.Property(e => e.OperationkindCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("OPERATIONKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.PlacardNo)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("PLACARD_NO")
                    .IsFixedLength();

                entity.Property(e => e.Pod)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("POD")
                    .IsFixedLength();

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.RequestingAgencyCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("REQUESTING_AGENCY_CD")
                    .IsFixedLength();

                entity.Property(e => e.SealNumber1NmFrom)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER1_NM_FROM")
                    .IsFixedLength();

                entity.Property(e => e.SealNumber1NmTo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER1_NM_TO")
                    .IsFixedLength();

                entity.Property(e => e.SealNumber2NmFrom)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER2_NM_FROM")
                    .IsFixedLength();

                entity.Property(e => e.SealNumber2NmTo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER2_NM_TO")
                    .IsFixedLength();

                entity.Property(e => e.SealNumber3NmFrom)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER3_NM_FROM")
                    .IsFixedLength();

                entity.Property(e => e.SealNumber3NmTo)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER3_NM_TO")
                    .IsFixedLength();

                entity.Property(e => e.Seq).HasColumnName("SEQ");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("SET_REEFER_TEMP")
                    .IsFixedLength();

                entity.Property(e => e.ShiftReasonCd)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("SHIFT_REASON_CD")
                    .IsFixedLength();

                entity.Property(e => e.TranshipClassId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANSHIP_CLASS_ID")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VehicleIdFrom)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("VEHICLE_ID_FROM")
                    .IsFixedLength();

                entity.Property(e => e.VehicleIdTo)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("VEHICLE_ID_TO")
                    .IsFixedLength();

                entity.Property(e => e.VehicleWorkEndFromDt)
                    .HasColumnType("datetime")
                    .HasColumnName("VEHICLE_WORK_END_FROM_DT");

                entity.Property(e => e.VehicleWorkEndToDt)
                    .HasColumnType("datetime")
                    .HasColumnName("VEHICLE_WORK_END_TO_DT");

                entity.Property(e => e.VehicleWorkStartFromDt)
                    .HasColumnType("datetime")
                    .HasColumnName("VEHICLE_WORK_START_FROM_DT");

                entity.Property(e => e.VehicleWorkStartToDt)
                    .HasColumnType("datetime")
                    .HasColumnName("VEHICLE_WORK_START_TO_DT");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselLocation)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_LOCATION")
                    .IsFixedLength();

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();

                entity.Property(e => e.WorkCreationDt)
                    .HasColumnType("datetime")
                    .HasColumnName("WORK_CREATION_DT");
            });

            modelBuilder.HasSequence("CTSS_ERR_LOG_SEQ");

            modelBuilder.HasSequence<int>("CTSS_MAP_INDEX")
                .HasMin(1)
                .HasMax(9999999);

            modelBuilder.HasSequence("CTSS_OPERATION_SEQ")
                .HasMin(1)
                .HasMax(999999999999999999);

            modelBuilder.HasSequence<int>("CTSS_PLAN_SCHEDULE_LIST")
                .HasMin(0)
                .HasMax(999);

            modelBuilder.HasSequence("CTSS_WORK_RESULT_SEQ")
                .HasMin(1)
                .HasMax(999999999999999)
                .IsCyclic();

            modelBuilder.HasSequence("CTSS_WORK_SCHEDULE_SEQ")
                .HasMin(1)
                .HasMax(999999999999999999);

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
