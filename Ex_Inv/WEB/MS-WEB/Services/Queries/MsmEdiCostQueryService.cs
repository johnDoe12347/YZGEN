using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Pages.MS193;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Queries
{
    public class MsmEdiCostQueryService : IMsmEdiCostQueryService
    {
        private readonly MSWeb01Context _context;

        public MsmEdiCostQueryService(MSWeb01Context context)
        {
            _context = context;
        }

        public async ValueTask<List<MsmEdicost>> FetchAllAsync()
        {
            return await _context.MsmEdicosts
                .AsNoTracking()
                .Where(x => x.DeleteFlg == 0)
                .ToListAsync();
        }

        public async ValueTask<List<MsmEdicost>> FetchByDocumentKind(int documentKind)
        {
            return await _context.MsmEdicosts
                .AsNoTracking()
                .Where(ediCost =>
                    ediCost.DeleteFlg == 0
                    && ediCost.DocumentKind == documentKind)
                .OrderBy(ediCost => ediCost.Description)
                .ToListAsync();
        }

        public async ValueTask<bool> HasSameEdiCostAsync(EDICostDataForGridView ediCostData)
        {
            return await _context.MsmEdicosts
                .AsNoTracking()
                .AnyAsync(ediCost =>
                    ediCost.DeleteFlg == 0
                    && ediCost.DocumentKind == ediCostData.DocumentKind
                    && ediCost.ContainerSize == ediCostData.ContainerSize
                    && ediCost.ContainerType == ediCostData.ContainerType
                    && ediCost.FreightformCd == ediCostData.FreightFormCd
                    && ediCost.IsReefer == ediCostData.IsReefer
                    && ediCost.InventoryStatus == ediCostData.InventoryStatus
                    && ediCost.Delivery == ediCostData.Delivery
                    && ediCost.Yard == ediCostData.Yard
                    && ediCost.Destination == ediCostData.Destination);
        }
    }
}
