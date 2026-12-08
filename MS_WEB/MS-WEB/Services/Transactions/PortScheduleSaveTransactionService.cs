using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class PortScheduleSaveTransactionService : IPortScheduleSaveTransactionService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public PortScheduleSaveTransactionService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MstPortschedule portSchedule, List<MstPortScheduleGantoryCrane> portScheduleGantoryCraneList)
        {
            _context = await _factory.CreateDbContextAsync();
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var portScheduleId = 0;

                await SavePortScheduleAsync(portSchedule);
                await DeleteAsync(portSchedule.PortScheduleId);
                await SavePortSchdeuleGantryCraneAsync(portScheduleGantoryCraneList, portSchedule.PortScheduleId);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async ValueTask SavePortScheduleAsync(MstPortschedule portSchedule)
        {
            var result = await TryGetPortScheduleAsync(portSchedule);
            if (result.sameDataExists)
                await UpdateAsync(result.currentPortSchedule, portSchedule);
            else
                await CreateAsync(portSchedule);
        }

        private async ValueTask CreateAsync(MstPortschedule portSchedule)
        {
            portSchedule.DeleteFlg = 0;
            portSchedule.LastUpdatedByCd = portSchedule.LastUpdatedByCd;
            portSchedule.CreateDt = DateTime.Now;
            portSchedule.NaccsProcessFlg = 0;

            _context.Entry(portSchedule).State = EntityState.Added;
            await _context.SaveChangesAsync();

            var portScheculeId = portSchedule.PortScheduleId;

            await UpdateMasterCooperationPortScheduleId(portScheculeId);
        }

        private async ValueTask UpdateMasterCooperationPortScheduleId(int portScheculeId)
        {
            var portSchecule = await _context.MstPortschedules.FindAsync(portScheculeId);

            portSchecule.MasterCooperationPortScheduleId = portScheculeId;

            _context.Entry(portSchecule).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MstPortschedule currentPortSchedule, MstPortschedule editedPortSchedule)
        {
            currentPortSchedule.VesselCd = editedPortSchedule.VesselCd;
            currentPortSchedule.CallSign = editedPortSchedule.CallSign;
            currentPortSchedule.ShippingCd = editedPortSchedule.ShippingCd;
            currentPortSchedule.ImpVoyageNo = editedPortSchedule.ImpVoyageNo;
            currentPortSchedule.TextColorImp = editedPortSchedule.TextColorImp;
            currentPortSchedule.BackColorImp = editedPortSchedule.BackColorImp;
            currentPortSchedule.ExpVoyageNo = editedPortSchedule.ExpVoyageNo;
            currentPortSchedule.TextColorExp = editedPortSchedule.TextColorExp;
            currentPortSchedule.BackColorExp = editedPortSchedule.BackColorExp;
            currentPortSchedule.PortOfCallCd = editedPortSchedule.PortOfCallCd;
            currentPortSchedule.RoutesCd = editedPortSchedule.RoutesCd;
            currentPortSchedule.PriorPortCd = editedPortSchedule.PriorPortCd;
            currentPortSchedule.NextPortCd = editedPortSchedule.NextPortCd;
            currentPortSchedule.InnerFlg = editedPortSchedule.InnerFlg;
            currentPortSchedule.IsOffDock = editedPortSchedule.IsOffDock;
            currentPortSchedule.YardBlockId = editedPortSchedule.YardBlockId;
            currentPortSchedule.BerthCd = editedPortSchedule.BerthCd;
            currentPortSchedule.EstimatedTimeOfClearance = editedPortSchedule.EstimatedTimeOfClearance;
            currentPortSchedule.Eta = editedPortSchedule.Eta;
            currentPortSchedule.SignalDateTime = editedPortSchedule.SignalDateTime;
            currentPortSchedule.BerthingDirection = editedPortSchedule.BerthingDirection;
            currentPortSchedule.Etb = editedPortSchedule.Etb;
            currentPortSchedule.CyOpenDate = editedPortSchedule.CyOpenDate;
            currentPortSchedule.Atb = editedPortSchedule.Atb;
            currentPortSchedule.ReeferCyOpenDate = editedPortSchedule.ReeferCyOpenDate;
            currentPortSchedule.WorkStartDt = editedPortSchedule.WorkStartDt;
            currentPortSchedule.HazardCyOpenDate = editedPortSchedule.HazardCyOpenDate;
            currentPortSchedule.WorkEndDt = editedPortSchedule.WorkEndDt;
            currentPortSchedule.CyCutDate = editedPortSchedule.CyCutDate;
            currentPortSchedule.Etd = editedPortSchedule.Etd;
            currentPortSchedule.StartBit = editedPortSchedule.StartBit;
            currentPortSchedule.EndBit = editedPortSchedule.EndBit;
            currentPortSchedule.EstimatedTimeOfUnberthing = editedPortSchedule.EstimatedTimeOfUnberthing;
            currentPortSchedule.BridgeBitMovingDirectionBit = editedPortSchedule.BridgeBitMovingDirectionBit;
            currentPortSchedule.BridgeBitMovingDistance = editedPortSchedule.BridgeBitMovingDistance;
            currentPortSchedule.BridgeBitMovingDistanceUnit = editedPortSchedule.BridgeBitMovingDistanceUnit;
            currentPortSchedule.ActualTimeOfUnberthing = editedPortSchedule.ActualTimeOfUnberthing;
            currentPortSchedule.ActualTimeOfClearance = editedPortSchedule.ActualTimeOfClearance;
            currentPortSchedule.WorkFinishDate = editedPortSchedule.WorkFinishDate;
            currentPortSchedule.PodBranchNo = editedPortSchedule.PodBranchNo;
            currentPortSchedule.PodBranchNm = editedPortSchedule.PodBranchNm;
            currentPortSchedule.Remarks = editedPortSchedule.Remarks;
            currentPortSchedule.UpdateDt = DateTime.Now;
            currentPortSchedule.LastUpdatedByCd = editedPortSchedule.LastUpdatedByCd;
            currentPortSchedule.NaccsProcessFlg = 0;
            currentPortSchedule.BitNo = editedPortSchedule.BitNo;
            currentPortSchedule.Gc1 = editedPortSchedule.Gc1;
            currentPortSchedule.Gc2 = editedPortSchedule.Gc2;
            currentPortSchedule.Gc3 = editedPortSchedule.Gc3;
            currentPortSchedule.OperatorImpVoyageNo = editedPortSchedule.OperatorImpVoyageNo;
            currentPortSchedule.OperatorExpVoyageNo = editedPortSchedule.OperatorExpVoyageNo;
            currentPortSchedule.IsCanceled = editedPortSchedule.IsCanceled;
            currentPortSchedule.IsFixed = editedPortSchedule.IsFixed;
            currentPortSchedule.GateIsFixed = editedPortSchedule.GateIsFixed;
            currentPortSchedule.FixedGateTime = editedPortSchedule.FixedGateTime;
            currentPortSchedule.NormalGateId = editedPortSchedule.NormalGateId;
            currentPortSchedule.ReeferGateId = editedPortSchedule.ReeferGateId;
            currentPortSchedule.OriginalVoyNo = editedPortSchedule.OriginalVoyNo;

            _context.Entry(currentPortSchedule).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MstPortschedule? currentPortSchedule)> TryGetPortScheduleAsync(MstPortschedule portSchedule)
        {
            var targetPortSchedule = await _context.MstPortschedules.FindAsync(portSchedule.PortScheduleId);
            return (targetPortSchedule is not null, targetPortSchedule);
        }

        private async ValueTask SavePortSchdeuleGantryCraneAsync(List<MstPortScheduleGantoryCrane> portScheduleGantoryCraneList, int portScheduleId)
        {
            foreach (var gantryCrane in portScheduleGantoryCraneList)
            {
                var resultGantryCrane = await TryGetPortScheduleGantryCraneAsync(portScheduleId, gantryCrane.MsmGantryCraneId);

                if (resultGantryCrane == null)
                    await SaveGantryCraneAsync(gantryCrane, portScheduleId);
                else
                    await UpdateGantryCraneAsync(gantryCrane, resultGantryCrane);
            }

            await _context.SaveChangesAsync();
        }

        private async ValueTask<MstPortScheduleGantoryCrane?> TryGetPortScheduleGantryCraneAsync(int portScheduleId, int gantryCraneId)
        {
            return await _context.MstPortScheduleGantoryCranes
                .FirstOrDefaultAsync(g =>
                    g.MstPortscheduleId == portScheduleId
                    && g.MsmGantryCraneId == gantryCraneId);
        }

        private async ValueTask SaveGantryCraneAsync(MstPortScheduleGantoryCrane gantryCrane, int portScheduleId)
        {
            gantryCrane.MstPortscheduleId = portScheduleId;
            _context.Entry(gantryCrane).State = EntityState.Added;
        }

        private async ValueTask UpdateGantryCraneAsync(MstPortScheduleGantoryCrane gantryCrane, MstPortScheduleGantoryCrane resultGantryCrane)
        {
            resultGantryCrane.DepartureCraneBit = gantryCrane.DepartureCraneBit;
            resultGantryCrane.WorkStartDateTime = gantryCrane.WorkStartDateTime;
            resultGantryCrane.WorkEndDateTime = gantryCrane.WorkEndDateTime;

            _context.Entry(resultGantryCrane).State = EntityState.Modified;
        }

        public async ValueTask DeleteAsync(int portScheduleId)
        {
            var entities = await _context.MstPortScheduleGantoryCranes
                .Where(x => x.MstPortscheduleId == portScheduleId)
                .ToListAsync();

            if (entities.Any())
            {
                _context.MstPortScheduleGantoryCranes.RemoveRange(entities);
                await _context.SaveChangesAsync();
            }
        }
    }
}
