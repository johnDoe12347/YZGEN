using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace MS_WEB.Data.Link
{
    public partial class AOMILINKContext : DbContext
    {
        public AOMILINKContext()
        {
        }

        public AOMILINKContext(DbContextOptions<AOMILINKContext> options)
            : base(options)
        {
        }

        public virtual DbSet<CstostBaseFlag> CstostBaseFlags { get; set; } = null!;
        public virtual DbSet<CstostBooking> CstostBookings { get; set; } = null!;
        public virtual DbSet<CstostBookingDetail> CstostBookingDetails { get; set; } = null!;
        public virtual DbSet<CstostContainer> CstostContainers { get; set; } = null!;
        public virtual DbSet<CstostContainerDetail> CstostContainerDetails { get; set; } = null!;
        public virtual DbSet<CstostFlag> CstostFlags { get; set; } = null!;
        public virtual DbSet<CstostGatein> CstostGateins { get; set; } = null!;
        public virtual DbSet<CstostGateinC> CstostGateinCs { get; set; } = null!;
        public virtual DbSet<CstostGateinE> CstostGateinEs { get; set; } = null!;
        public virtual DbSet<CstostGateinF> CstostGateinFs { get; set; } = null!;
        public virtual DbSet<CstostGateinP> CstostGateinPs { get; set; } = null!;
        public virtual DbSet<CstostGateout> CstostGateouts { get; set; } = null!;
        public virtual DbSet<CstostGateoutAcc> CstostGateoutAccs { get; set; } = null!;
        public virtual DbSet<CstostGateoutAccC> CstostGateoutAccCs { get; set; } = null!;
        public virtual DbSet<CstostGateoutAccE> CstostGateoutAccEs { get; set; } = null!;
        public virtual DbSet<CstostGateoutAccF> CstostGateoutAccFs { get; set; } = null!;
        public virtual DbSet<CstostGateoutAccP> CstostGateoutAccPs { get; set; } = null!;
        public virtual DbSet<CstostPortschedule> CstostPortschedules { get; set; } = null!;
        public virtual DbSet<CstostVanChg> CstostVanChgs { get; set; } = null!;
        public virtual DbSet<CstosvBookingSummary> CstosvBookingSummaries { get; set; } = null!;
        public virtual DbSet<CstosvCargoType> CstosvCargoTypes { get; set; } = null!;
        public virtual DbSet<CstosvContainerRank> CstosvContainerRanks { get; set; } = null!;
        public virtual DbSet<CstosvDamage> CstosvDamages { get; set; } = null!;
        public virtual DbSet<CstosvDamagePart> CstosvDamageParts { get; set; } = null!;
        public virtual DbSet<CstosvDamagePo> CstosvDamagePos { get; set; } = null!;
        public virtual DbSet<CstosvDischargingDatum> CstosvDischargingData { get; set; } = null!;
        public virtual DbSet<CstosvInoutSchedule> CstosvInoutSchedules { get; set; } = null!;
        public virtual DbSet<CstosvInspectionSchedule> CstosvInspectionSchedules { get; set; } = null!;
        public virtual DbSet<CstosvLoadingDatum> CstosvLoadingData { get; set; } = null!;
        public virtual DbSet<CstosvOffdockIn> CstosvOffdockIns { get; set; } = null!;
        public virtual DbSet<CstosvOrgnlContractor> CstosvOrgnlContractors { get; set; } = null!;
        public virtual DbSet<CstosvVesselId> CstosvVesselIds { get; set; } = null!;
        public virtual DbSet<CstosvVesselowner> CstosvVesselowners { get; set; } = null!;
        public virtual DbSet<ToscstContainerLocation> ToscstContainerLocations { get; set; } = null!;
        public virtual DbSet<ToscstFlag> ToscstFlags { get; set; } = null!;
        public virtual DbSet<ToscstGatein> ToscstGateins { get; set; } = null!;
        public virtual DbSet<ToscstGateinC> ToscstGateinCs { get; set; } = null!;
        public virtual DbSet<ToscstGateinE> ToscstGateinEs { get; set; } = null!;
        public virtual DbSet<ToscstGateinF> ToscstGateinFs { get; set; } = null!;
        public virtual DbSet<ToscstGateinP> ToscstGateinPs { get; set; } = null!;
        public virtual DbSet<ToscstGateout> ToscstGateouts { get; set; } = null!;
        public virtual DbSet<ToscstGateoutAcc> ToscstGateoutAccs { get; set; } = null!;
        public virtual DbSet<ToscstGateoutAccC> ToscstGateoutAccCs { get; set; } = null!;
        public virtual DbSet<ToscstGateoutAccE> ToscstGateoutAccEs { get; set; } = null!;
        public virtual DbSet<ToscstGateoutAccF> ToscstGateoutAccFs { get; set; } = null!;
        public virtual DbSet<ToscstGateoutAccP> ToscstGateoutAccPs { get; set; } = null!;
        public virtual DbSet<ToscstVanChg> ToscstVanChgs { get; set; } = null!;
        public virtual DbSet<ToscstWorkResult> ToscstWorkResults { get; set; } = null!;
        public virtual DbSet<ToscsvContainerDsDamage> ToscsvContainerDsDamages { get; set; } = null!;
        public virtual DbSet<ToscsvShiftReason> ToscsvShiftReasons { get; set; } = null!;
        public virtual DbSet<ToscsvStowageDatum> ToscsvStowageData { get; set; } = null!;
        public virtual DbSet<ToscsvYardmap> ToscsvYardmaps { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Name=ConnectionStrings:Link");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CstostBaseFlag>(entity =>
            {
                entity.HasKey(e => e.DbSeq)
                    .HasName("PK__CSTOST_BF__1773229E6A99A76A");

                entity.ToTable("CSTOST_BASE_FLAG");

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

            modelBuilder.Entity<CstostBooking>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_B__CA1938C0F75660EF");

                entity.ToTable("CSTOST_BOOKING");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

            modelBuilder.Entity<CstostBookingDetail>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_B__CA1938C035280D88");

                entity.ToTable("CSTOST_BOOKING_DETAIL");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

            modelBuilder.Entity<CstostContainer>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_C__CA1938C050400151");

                entity.ToTable("CSTOST_CONTAINER");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

                entity.Property(e => e.UpdateContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstostContainerDetail>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_C__CA1938C0BA876E1F");

                entity.ToTable("CSTOST_CONTAINER_DETAIL");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

            modelBuilder.Entity<CstostFlag>(entity =>
            {
                entity.HasKey(e => e.DbSeq)
                    .HasName("PK__CSTOST_F__1773229E6A99A76A");

                entity.ToTable("CSTOST_FLAG");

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

            modelBuilder.Entity<CstostGatein>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_G__CA1938C0A868F0E1");

                entity.ToTable("CSTOST_GATEIN");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

                entity.Property(e => e.TrailerkindCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("TRAILERKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstostGateinC>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_G__CA1938C0DCE41CDB");

                entity.ToTable("CSTOST_GATEIN_C");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstostGateinE>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_G__CA1938C070630333");

                entity.ToTable("CSTOST_GATEIN_E");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

                entity.Property(e => e.ImportExportId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("IMPORT_EXPORT_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstostGateinF>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_G__CA1938C01BBAE8E8");

                entity.ToTable("CSTOST_GATEIN_F");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

            modelBuilder.Entity<CstostGateinP>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_G__CA1938C0EADEB598");

                entity.ToTable("CSTOST_GATEIN_P");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

            modelBuilder.Entity<CstostGateout>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_G__CA1938C0F0445701");

                entity.ToTable("CSTOST_GATEOUT");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstostGateoutAcc>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_G__CA1938C06CA71608");

                entity.ToTable("CSTOST_GATEOUT_ACC");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

                entity.Property(e => e.TrailerkindCd)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("TRAILERKIND_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstostGateoutAccC>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_G__CA1938C02FDEDE1F");

                entity.ToTable("CSTOST_GATEOUT_ACC_C");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstostGateoutAccE>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_G__CA1938C0D137F237");

                entity.ToTable("CSTOST_GATEOUT_ACC_E");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstostGateoutAccF>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_G__CA1938C0BBE7653F");

                entity.ToTable("CSTOST_GATEOUT_ACC_F");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

            modelBuilder.Entity<CstostGateoutAccP>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_G__CA1938C03D7A5530");

                entity.ToTable("CSTOST_GATEOUT_ACC_P");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstostPortschedule>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_P__CA1938C09AD60E27");

                entity.ToTable("CSTOST_PORTSCHEDULE");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

            modelBuilder.Entity<CstostVanChg>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__CSTOST_V__CA1938C08AB9F7E3");

                entity.ToTable("CSTOST_VAN_CHG");

                entity.Property(e => e.Seq)
                    .HasColumnName("SEQ");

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

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstosvBookingSummary>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CSTOSV_BOOKING_SUMMARY");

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

            modelBuilder.Entity<CstosvCargoType>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CSTOSV_CARGO_TYPE");

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CARGO_TYPE_ID");

                entity.Property(e => e.CargoTypeNm)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CARGO_TYPE_NM");

                entity.Property(e => e.UpdateDt)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstosvContainerRank>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CSTOSV_CONTAINER_RANK");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD");

                entity.Property(e => e.RankCd)
                    .HasMaxLength(350)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD")
                    .IsFixedLength();

                entity.Property(e => e.RankNm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("RANK_NM")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID");
            });

            modelBuilder.Entity<CstosvDamage>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CSTOSV_DAMAGE");

                entity.Property(e => e.DamageCd)
                    .HasMaxLength(350)
                    .IsUnicode(false)
                    .HasColumnName("DAMAGE_CD")
                    .IsFixedLength();

                entity.Property(e => e.DamageNm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("DAMAGE_NM")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstosvDamagePart>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CSTOSV_DAMAGE_PART");

                entity.Property(e => e.DamagepartCd)
                    .HasMaxLength(350)
                    .IsUnicode(false)
                    .HasColumnName("DAMAGEPART_CD")
                    .IsFixedLength();

                entity.Property(e => e.DamagepartNm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("DAMAGEPART_NM")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstosvDamagePo>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CSTOSV_DAMAGE_POS");

                entity.Property(e => e.DamageposCd)
                    .HasMaxLength(350)
                    .IsUnicode(false)
                    .HasColumnName("DAMAGEPOS_CD")
                    .IsFixedLength();

                entity.Property(e => e.DamageposNm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("DAMAGEPOS_NM")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstosvDischargingDatum>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CSTOSV_DISCHARGING_DATA");

                entity.Property(e => e.BlNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("BL_NO")
                    .IsFixedLength();

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("BOOKING_NO")
                    .IsFixedLength();

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CARGO_TYPE_ID");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerOriginalSize)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_ORIGINAL_SIZE");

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

                entity.Property(e => e.CscPlateExist)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CSC_PLATE_EXIST");

                entity.Property(e => e.CustomsSw)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CUSTOMS_SW")
                    .IsFixedLength();

                entity.Property(e => e.Dest)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("DEST")
                    .IsFixedLength();

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("DS_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.EtaDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETA_DT");

                entity.Property(e => e.ExportpermitNo)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("EXPORTPERMIT_NO")
                    .IsFixedLength();

                entity.Property(e => e.ExportpermitYmd)
                    .HasColumnType("datetime")
                    .HasColumnName("EXPORTPERMIT_YMD");

                entity.Property(e => e.FlatbedCnt)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CNT");

                entity.Property(e => e.FlatbedContainerNo1)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO1");

                entity.Property(e => e.FlatbedContainerNo2)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO2");

                entity.Property(e => e.FlatbedContainerNo3)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO3");

                entity.Property(e => e.FlatbedContainerNo4)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO4");

                entity.Property(e => e.FlatbedContainerNo5)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO5");

                entity.Property(e => e.FlatbedContainerNo6)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO6");

                entity.Property(e => e.FlatbedContainerNo7)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO7");

                entity.Property(e => e.FlatbedContainerNo8)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO8");

                entity.Property(e => e.FlatbedContainerNo9)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO9");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .IsFixedLength();

                entity.Property(e => e.GrossWeight).HasColumnName("GROSS_WEIGHT");

                entity.Property(e => e.HazardInfo).HasColumnName("HAZARD_INFO");

                entity.Property(e => e.Hzdimdg1)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG1");

                entity.Property(e => e.Hzdimdg10)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG10");

                entity.Property(e => e.Hzdimdg2)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG2");

                entity.Property(e => e.Hzdimdg3)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG3");

                entity.Property(e => e.Hzdimdg4)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG4");

                entity.Property(e => e.Hzdimdg5)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG5");

                entity.Property(e => e.Hzdimdg6)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG6");

                entity.Property(e => e.Hzdimdg7)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG7");

                entity.Property(e => e.Hzdimdg8)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG8");

                entity.Property(e => e.Hzdimdg9)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG9");

                entity.Property(e => e.Hzdun1)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN1");

                entity.Property(e => e.Hzdun10)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN10");

                entity.Property(e => e.Hzdun2)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN2");

                entity.Property(e => e.Hzdun3)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN3");

                entity.Property(e => e.Hzdun4)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN4");

                entity.Property(e => e.Hzdun5)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN5");

                entity.Property(e => e.Hzdun6)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN6");

                entity.Property(e => e.Hzdun7)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN7");

                entity.Property(e => e.Hzdun8)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN8");

                entity.Property(e => e.Hzdun9)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN9");

                entity.Property(e => e.InspectionCheckFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("INSPECTION_CHECK_FLAG");

                entity.Property(e => e.Material)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("MATERIAL");

                entity.Property(e => e.Oh).HasColumnName("OH");

                entity.Property(e => e.Ola).HasColumnName("OLA");

                entity.Property(e => e.Olf).HasColumnName("OLF");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.Orig)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORIG");

                entity.Property(e => e.OrigPol)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_POL");

                entity.Property(e => e.Owl).HasColumnName("OWL");

                entity.Property(e => e.Owr).HasColumnName("OWR");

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

                entity.Property(e => e.Powersupply)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("POWERSUPPLY");

                entity.Property(e => e.RankCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD");

                entity.Property(e => e.Remark1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("REMARK1");

                entity.Property(e => e.Remark2)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REMARK2");

                entity.Property(e => e.SealNumber1Nm)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER1_NM")
                    .IsFixedLength();

                entity.Property(e => e.SealNumber2Nm)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER2_NM");

                entity.Property(e => e.SealNumber3Nm)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER3_NM");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8000)
                    .IsUnicode(false)
                    .HasColumnName("SET_REEFER_TEMP");

                entity.Property(e => e.TransPod)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANS_POD");

                entity.Property(e => e.TranshipClassId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANSHIP_CLASS_ID");

                entity.Property(e => e.TranshipVesselId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANSHIP_VESSEL_ID");

                entity.Property(e => e.TranshipVoyageNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANSHIP_VOYAGE_NO");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselLocation)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_LOCATION");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstosvInoutSchedule>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CSTOSV_INOUT_SCHEDULE");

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

                entity.Property(e => e.InoutClassNm)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("INOUT_CLASS_NM");

                entity.Property(e => e.InoutCount).HasColumnName("INOUT_COUNT");

                entity.Property(e => e.InoutScheduleDt)
                    .HasColumnType("datetime")
                    .HasColumnName("INOUT_SCHEDULE_DT");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD");

                entity.Property(e => e.RankCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID");
            });

            modelBuilder.Entity<CstosvInspectionSchedule>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CSTOSV_INSPECTION_SCHEDULE");

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CARGO_TYPE_ID");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(12)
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

                entity.Property(e => e.ContinueFlg)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CONTINUE_FLG");

                entity.Property(e => e.ImportExportClass).HasColumnName("IMPORT_EXPORT_CLASS");

                entity.Property(e => e.InspectionCd)
                    .HasMaxLength(350)
                    .IsUnicode(false)
                    .HasColumnName("INSPECTION_CD")
                    .IsFixedLength();

                entity.Property(e => e.InspectionDt)
                    .HasColumnType("datetime")
                    .HasColumnName("INSPECTION_DT");

                entity.Property(e => e.InspectionEndDt)
                    .HasColumnType("datetime")
                    .HasColumnName("INSPECTION_END_DT");

                entity.Property(e => e.InspectionFinishDt)
                    .HasColumnType("datetime")
                    .HasColumnName("INSPECTION_FINISH_DT");

                entity.Property(e => e.InspectionName)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("INSPECTION_NAME")
                    .IsFixedLength();

                entity.Property(e => e.InspectionStartDt)
                    .HasColumnType("datetime")
                    .HasColumnName("INSPECTION_START_DT");

                entity.Property(e => e.InspectionTypeCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("INSPECTION_TYPE_CD");

                entity.Property(e => e.InspectionTypeNm)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("INSPECTION_TYPE_NM");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.Remark)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REMARK");

                entity.Property(e => e.ResealNumber1Nm)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("RESEAL_NUMBER1_NM")
                    .IsFixedLength();

                entity.Property(e => e.ResealNumber2Nm)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RESEAL_NUMBER2_NM");

                entity.Property(e => e.ResealNumber3Nm)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RESEAL_NUMBER3_NM");

                entity.Property(e => e.ReturnFlg)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RETURN_FLG");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstosvLoadingDatum>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CSTOSV_LOADING_DATA");

                entity.Property(e => e.BlNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("BL_NO")
                    .IsFixedLength();

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("BOOKING_NO")
                    .IsFixedLength();

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CARGO_TYPE_ID");

                entity.Property(e => e.ContainerHeight)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_HEIGHT")
                    .IsFixedLength();

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ContainerOriginalSize)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_ORIGINAL_SIZE");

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

                entity.Property(e => e.CscPlateExist)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CSC_PLATE_EXIST");

                entity.Property(e => e.CustomsSw)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CUSTOMS_SW")
                    .IsFixedLength();

                entity.Property(e => e.Dest)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("DEST")
                    .IsFixedLength();

                entity.Property(e => e.EtaDt)
                    .HasColumnType("datetime")
                    .HasColumnName("ETA_DT");

                entity.Property(e => e.ExportpermitNo)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("EXPORTPERMIT_NO")
                    .IsFixedLength();

                entity.Property(e => e.ExportpermitYmd)
                    .HasColumnType("datetime")
                    .HasColumnName("EXPORTPERMIT_YMD");

                entity.Property(e => e.FlatbedCnt)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CNT");

                entity.Property(e => e.FlatbedContainerNo1)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO1");

                entity.Property(e => e.FlatbedContainerNo2)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO2");

                entity.Property(e => e.FlatbedContainerNo3)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO3");

                entity.Property(e => e.FlatbedContainerNo4)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO4");

                entity.Property(e => e.FlatbedContainerNo5)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO5");

                entity.Property(e => e.FlatbedContainerNo6)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO6");

                entity.Property(e => e.FlatbedContainerNo7)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO7");

                entity.Property(e => e.FlatbedContainerNo8)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO8");

                entity.Property(e => e.FlatbedContainerNo9)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FLATBED_CONTAINER_NO9");

                entity.Property(e => e.FreightStatusId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHT_STATUS_ID")
                    .IsFixedLength();

                entity.Property(e => e.GrossWeight).HasColumnName("GROSS_WEIGHT");

                entity.Property(e => e.HazardInfo).HasColumnName("HAZARD_INFO");

                entity.Property(e => e.Hzdimdg1)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG1");

                entity.Property(e => e.Hzdimdg10)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG10");

                entity.Property(e => e.Hzdimdg2)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG2");

                entity.Property(e => e.Hzdimdg3)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG3");

                entity.Property(e => e.Hzdimdg4)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG4");

                entity.Property(e => e.Hzdimdg5)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG5");

                entity.Property(e => e.Hzdimdg6)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG6");

                entity.Property(e => e.Hzdimdg7)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG7");

                entity.Property(e => e.Hzdimdg8)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG8");

                entity.Property(e => e.Hzdimdg9)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("HZDIMDG9");

                entity.Property(e => e.Hzdun1)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN1");

                entity.Property(e => e.Hzdun10)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN10");

                entity.Property(e => e.Hzdun2)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN2");

                entity.Property(e => e.Hzdun3)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN3");

                entity.Property(e => e.Hzdun4)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN4");

                entity.Property(e => e.Hzdun5)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN5");

                entity.Property(e => e.Hzdun6)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN6");

                entity.Property(e => e.Hzdun7)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN7");

                entity.Property(e => e.Hzdun8)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN8");

                entity.Property(e => e.Hzdun9)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("HZDUN9");

                entity.Property(e => e.InspectionCheckFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("INSPECTION_CHECK_FLAG");

                entity.Property(e => e.LdVoyageNo)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("LD_VOYAGE_NO")
                    .IsFixedLength();

                entity.Property(e => e.Material)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("MATERIAL");

                entity.Property(e => e.Oh).HasColumnName("OH");

                entity.Property(e => e.Ola).HasColumnName("OLA");

                entity.Property(e => e.Olf).HasColumnName("OLF");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.Orig)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORIG");

                entity.Property(e => e.OrigPol)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_POL");

                entity.Property(e => e.Owl).HasColumnName("OWL");

                entity.Property(e => e.Owr).HasColumnName("OWR");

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

                entity.Property(e => e.Powersupply)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("POWERSUPPLY");

                entity.Property(e => e.RankCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD");

                entity.Property(e => e.Remark1)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("REMARK1");

                entity.Property(e => e.Remark2)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REMARK2");

                entity.Property(e => e.SealNumber1Nm)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER1_NM")
                    .IsFixedLength();

                entity.Property(e => e.SealNumber2Nm)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER2_NM");

                entity.Property(e => e.SealNumber3Nm)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NUMBER3_NM");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(8000)
                    .IsUnicode(false)
                    .HasColumnName("SET_REEFER_TEMP");

                entity.Property(e => e.TransPod)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANS_POD");

                entity.Property(e => e.TranshipClassId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANSHIP_CLASS_ID");

                entity.Property(e => e.TranshipVesselId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANSHIP_VESSEL_ID");

                entity.Property(e => e.TranshipVoyageNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANSHIP_VOYAGE_NO");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselLocation)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_LOCATION");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstosvOffdockIn>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CSTOSV_OFFDOCK_IN");

                entity.Property(e => e.CargoTypeId)
                    .HasMaxLength(1)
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

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.SizetypeCount).HasColumnName("SIZETYPE_COUNT");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstosvOrgnlContractor>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CSTOSV_ORGNL_CONTRACTOR");

                entity.Property(e => e.ContractorNm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("CONTRACTOR_NM")
                    .IsFixedLength();

                entity.Property(e => e.ContractorShrtNm)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CONTRACTOR_SHRT_NM")
                    .IsFixedLength();

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<CstosvVesselId>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CSTOSV_VESSEL_ID");

                entity.Property(e => e.CallSign)
                    .HasMaxLength(350)
                    .IsUnicode(false)
                    .HasColumnName("CALL_SIGN")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(350)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselNm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_NM")
                    .IsFixedLength();
            });

            modelBuilder.Entity<CstosvVesselowner>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("CSTOSV_VESSELOWNER");

                entity.Property(e => e.OrgnlContractorCd)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("ORGNL_CONTRACTOR_CD")
                    .IsFixedLength();

                entity.Property(e => e.ScacCd)
                    .HasMaxLength(350)
                    .IsUnicode(false)
                    .HasColumnName("SCAC_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(350)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID")
                    .IsFixedLength();

                entity.Property(e => e.VesselownerNm)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_NM")
                    .IsFixedLength();
            });

            modelBuilder.Entity<ToscstContainerLocation>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__TOSCST_C__CA1938C0094DAC57");

                entity.ToTable("TOSCST_CONTAINER_LOCATION");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

                entity.Property(e => e.StoragestatusCd).HasColumnName("STORAGESTATUS_CD");

                entity.Property(e => e.Tier).HasColumnName("TIER");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstFlag>(entity =>
            {
                entity.HasKey(e => e.DbSeq)
                    .HasName("PK__TOSCST_F__1773229E3CD760D4");

                entity.ToTable("TOSCST_FLAG");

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

            modelBuilder.Entity<ToscstGatein>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__TOSCST_G__CA1938C0DA082FFF");

                entity.ToTable("TOSCST_GATEIN");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

            modelBuilder.Entity<ToscstGateinC>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__TOSCST_G__CA1938C081CD0360");

                entity.ToTable("TOSCST_GATEIN_C");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstGateinE>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__TOSCST_G__CA1938C088E2F422");

                entity.ToTable("TOSCST_GATEIN_E");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstGateinF>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__TOSCST_G__CA1938C0FB0E34CD");

                entity.ToTable("TOSCST_GATEIN_F");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ")
                    .HasComment("通知レコード登録番号");

                entity.Property(e => e.AllocationFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ALLOCATION_FLAG")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ロケーション設定フラグ（0：自動、1：ゲート手入力）");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("コンテナ番号");

                entity.Property(e => e.ErrorCnt)
                    .HasColumnName("ERROR_CNT")
                    .HasComment("共有データ取得時エラーフラグ");

                entity.Property(e => e.Location)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("ヤードロケーション（卸し場所）");

                entity.Property(e => e.RecordStatus)
                    .HasColumnName("RECORD_STATUS")
                    .HasComment("共有データレコード状態（1：INS、2：UPD、3：DEL）");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength()
                    .HasComment("処理結果（０：正常完了、≠０：エラーコード）");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT")
                    .HasDefaultValueSql("(getdate())")
                    .HasComment("更新日時");
            });

            modelBuilder.Entity<ToscstGateinP>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__TOSCST_G__CA1938C0FC126A38");

                entity.ToTable("TOSCST_GATEIN_P");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstGateout>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__TOSCST_G__CA1938C09973777B");

                entity.ToTable("TOSCST_GATEOUT");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstGateoutAcc>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__TOSCST_G__CA1938C039960808");

                entity.ToTable("TOSCST_GATEOUT_ACC");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

            modelBuilder.Entity<ToscstGateoutAccC>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__TOSCST_G__CA1938C0FF937AD5");

                entity.ToTable("TOSCST_GATEOUT_ACC_C");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(13)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO")
                    .IsFixedLength();

                entity.Property(e => e.ErrorCnt).HasColumnName("ERROR_CNT");

                entity.Property(e => e.RecordStatus).HasColumnName("RECORD_STATUS");

                entity.Property(e => e.StatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS_CD")
                    .IsFixedLength();

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscstGateoutAccE>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__TOSCST_G__CA1938C0D13040E6");

                entity.ToTable("TOSCST_GATEOUT_ACC_E");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

            modelBuilder.Entity<ToscstGateoutAccF>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__TOSCST_G__CA1938C07718541E");

                entity.ToTable("TOSCST_GATEOUT_ACC_F");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

            modelBuilder.Entity<ToscstGateoutAccP>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__TOSCST_G__CA1938C07E89EA4D");

                entity.ToTable("TOSCST_GATEOUT_ACC_P");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

            modelBuilder.Entity<ToscstVanChg>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__TOSCST_V__CA1938C0A28D9559");

                entity.ToTable("TOSCST_VAN_CHG");

                entity.Property(e => e.Seq)
                    .HasColumnName("SEQ");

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

            modelBuilder.Entity<ToscstWorkResult>(entity =>
            {
                entity.HasKey(e => e.Seq)
                    .HasName("PK__TOSCST_W__CA1938C0D71A2148");

                entity.ToTable("TOSCST_WORK_RESULT");

                entity.Property(e => e.Seq)
                    .ValueGeneratedNever()
                    .HasColumnName("SEQ");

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

            modelBuilder.Entity<ToscsvContainerDsDamage>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("TOSCSV_CONTAINER_DS_DAMAGE");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO");

                entity.Property(e => e.CorrectionContainerNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CORRECTION_CONTAINER_NO");

                entity.Property(e => e.CorrectionContainerType)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CORRECTION_CONTAINER_TYPE");

                entity.Property(e => e.CustomsSw)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CUSTOMS_SW");

                entity.Property(e => e.DsVoyageNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("DS_VOYAGE_NO");

                entity.Property(e => e.RankCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD");

                entity.Property(e => e.Seq)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SEQ");

                entity.Property(e => e.SideDamageCnt)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SIDE_DAMAGE_CNT");

                entity.Property(e => e.SideDamageInf)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SIDE_DAMAGE_INF");

                entity.Property(e => e.TopDamageCnt)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TOP_DAMAGE_CNT");

                entity.Property(e => e.TopDamageInf)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TOP_DAMAGE_INF");

                entity.Property(e => e.UpdateDt)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_ID");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID");
            });

            modelBuilder.Entity<ToscsvShiftReason>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("TOSCSV_SHIFT_REASON");

                entity.Property(e => e.ShiftReasonCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SHIFT_REASON_CD");

                entity.Property(e => e.ShiftReasonNm)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SHIFT_REASON_NM");

                entity.Property(e => e.UpdateDt)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.Entity<ToscsvStowageDatum>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("TOSCSV_STOWAGE_DATA");

                entity.Property(e => e.BlNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BL_NO");

                entity.Property(e => e.BnCnt)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BN_CNT");

                entity.Property(e => e.BnInfo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BN_INFO");

                entity.Property(e => e.BookingNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BOOKING_NO");

                entity.Property(e => e.CargotypeCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CARGOTYPE_CD");

                entity.Property(e => e.ContainerNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO");

                entity.Property(e => e.ContainerNoRemark)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINER_NO_REMARK");

                entity.Property(e => e.ContainersizeCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINERSIZE_CD");

                entity.Property(e => e.ContainertypeCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CONTAINERTYPE_CD");

                entity.Property(e => e.ConvertErrorInfo1)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CONVERT_ERROR_INFO1");

                entity.Property(e => e.ConvertErrorInfo2)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CONVERT_ERROR_INFO2");

                entity.Property(e => e.ConvertErrorInfo3)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CONVERT_ERROR_INFO3");

                entity.Property(e => e.CscPlateExist)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CSC_PLATE_EXIST");

                entity.Property(e => e.CustomsExist)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CUSTOMS_EXIST");

                entity.Property(e => e.Dest)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("DEST");

                entity.Property(e => e.DischargingVoyageNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("DISCHARGING_VOYAGE_NO");

                entity.Property(e => e.Errtext)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ERRTEXT");

                entity.Property(e => e.Eta)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ETA");

                entity.Property(e => e.ExportpermitNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("EXPORTPERMIT_NO");

                entity.Property(e => e.ExportpermitYmd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("EXPORTPERMIT_YMD");

                entity.Property(e => e.FinalPod)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FINAL_POD");

                entity.Property(e => e.FreightformCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHTFORM_CD");

                entity.Property(e => e.FreightkindCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHTKIND_CD");

                entity.Property(e => e.FreightstatusCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FREIGHTSTATUS_CD");

                entity.Property(e => e.FromLocation)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FROM_LOCATION");

                entity.Property(e => e.GrossWeight)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("GROSS_WEIGHT");

                entity.Property(e => e.HazardCnt)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("HAZARD_CNT");

                entity.Property(e => e.HazardInfo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("HAZARD_INFO");

                entity.Property(e => e.Height)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("HEIGHT");

                entity.Property(e => e.HoldDeckKind)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("HOLD_DECK_KIND");

                entity.Property(e => e.HostSeq)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("HOST_SEQ");

                entity.Property(e => e.IsoTypesizeCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ISO_TYPESIZE_CD");

                entity.Property(e => e.LoadDischargId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("LOAD_DISCHARG_ID");

                entity.Property(e => e.LoadingVoyageNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("LOADING_VOYAGE_NO");

                entity.Property(e => e.LocationId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("LOCATION_ID");

                entity.Property(e => e.Material)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("MATERIAL");

                entity.Property(e => e.Oh)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("OH");

                entity.Property(e => e.Ola)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("OLA");

                entity.Property(e => e.Olf)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("OLF");

                entity.Property(e => e.OrginalDataKind)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORGINAL_DATA_KIND");

                entity.Property(e => e.Orig)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORIG");

                entity.Property(e => e.OrigPol)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORIG_POL");

                entity.Property(e => e.OriginalContainersizeCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORIGINAL_CONTAINERSIZE_CD");

                entity.Property(e => e.OriginalContainertypeCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORIGINAL_CONTAINERTYPE_CD");

                entity.Property(e => e.OriginalHeight)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORIGINAL_HEIGHT");

                entity.Property(e => e.OriginalPod)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORIGINAL_POD");

                entity.Property(e => e.OriginalPol)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ORIGINAL_POL");

                entity.Property(e => e.Osh)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("OSH");

                entity.Property(e => e.Osp)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("OSP");

                entity.Property(e => e.Oss)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("OSS");

                entity.Property(e => e.Owl)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("OWL");

                entity.Property(e => e.Owr)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("OWR");

                entity.Property(e => e.Pod)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("POD");

                entity.Property(e => e.Podgroup)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PODGROUP");

                entity.Property(e => e.Pol)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("POL");

                entity.Property(e => e.Powersupply)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("POWERSUPPLY");

                entity.Property(e => e.RankCd)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("RANK_CD");

                entity.Property(e => e.Remark)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REMARK");

                entity.Property(e => e.Remark1)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REMARK1");

                entity.Property(e => e.Remark2)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REMARK2");

                entity.Property(e => e.RemarkCnt)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REMARK_CNT");

                entity.Property(e => e.SealNo1)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NO1");

                entity.Property(e => e.SealNo2)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SEAL_NO2");

                entity.Property(e => e.Seq)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SEQ");

                entity.Property(e => e.SequenceNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SEQUENCE_NO");

                entity.Property(e => e.SetReeferTemp)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("SET_REEFER_TEMP");

                entity.Property(e => e.Tag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TAG");

                entity.Property(e => e.ToLocation)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TO_LOCATION");

                entity.Property(e => e.TransPod)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANS_POD");

                entity.Property(e => e.TranshipVesselId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANSHIP_VESSEL_ID");

                entity.Property(e => e.TranshipVoyageNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANSHIP_VOYAGE_NO");

                entity.Property(e => e.TranshipmentClassify)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TRANSHIPMENT_CLASSIFY");

                entity.Property(e => e.UpdateDt)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("UPDATE_DT");

                entity.Property(e => e.Ventilation)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("VENTILATION");

                entity.Property(e => e.VentilatoryVolume)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("VENTILATORY_VOLUME");

                entity.Property(e => e.VesselId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("VESSEL_ID");

                entity.Property(e => e.VesselownerId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("VESSELOWNER_ID");

                entity.Property(e => e.VpCode)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("VP_CODE");
            });

            modelBuilder.Entity<ToscsvYardmap>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("TOSCSV_YARDMAP");

                entity.Property(e => e.Bay)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("BAY");

                entity.Property(e => e.BerthId)
                    .HasMaxLength(5)
                    .HasColumnName("BERTH_ID")
                    .IsFixedLength();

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

                entity.Property(e => e.RowNo)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("ROW_NO");

                entity.Property(e => e.StorageAttribute)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STORAGE_ATTRIBUTE");

                entity.Property(e => e.StoragestatusCd)
                    .HasColumnType("numeric(2, 0)")
                    .HasColumnName("STORAGESTATUS_CD");

                entity.Property(e => e.Tier)
                    .HasColumnType("numeric(1, 0)")
                    .HasColumnName("TIER");

                entity.Property(e => e.UpdateDt)
                    .HasColumnType("datetime")
                    .HasColumnName("UPDATE_DT");
            });

            modelBuilder.HasSequence("LINKDB_SEQ")
                .HasMin(1)
                .HasMax(999999999999999)
                .IsCyclic();

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
