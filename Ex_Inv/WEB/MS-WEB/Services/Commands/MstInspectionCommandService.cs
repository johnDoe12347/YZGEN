using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MstInspectionCommandService : IMstInspectionCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MstInspectionCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask DeleteAsync(List<MstInspection> mstInspectionList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var mstInspection in mstInspectionList)
            {
                await DeleteAsync(mstInspection);
            }
        }

        private async ValueTask DeleteAsync(MstInspection inspection)
        {
            var result = await TryGetInspectionAsync(inspection);

            if (result.sameDataExists)
            {
                result.currentInspection.DeleteFlg = 1;
                result.currentInspection.UpdateDt = DateTime.Now;

                _context.Entry(result.currentInspection).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
        }

        private async ValueTask<(bool sameDataExists, MstInspection? currentInspection)> TryGetInspectionAsync(MstInspection inspection)
        {
            var targetInspection = await _context.MstInspections.FindAsync(inspection.InspectionId);
            return (targetInspection is not null, targetInspection);
        }
    }
}
