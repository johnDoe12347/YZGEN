using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MsmContainerCommandService : IMsmContainerCommandService
    {
        private readonly IDbContextFactory<AomiMsContext> _factory;
        private AomiMsContext _context;

        public MsmContainerCommandService(IDbContextFactory<AomiMsContext> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MsmContainer container)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetContainerAsync(container);
            if (result.sameDataExists)
                await UpdateAsync(result.currentContainer, container);
            else
                await CreateAsync(container);
        }

        private async ValueTask CreateAsync(MsmContainer container)
        {
            container.LastUpdatedByCd = container.LastUpdatedByCd;
            container.DeleteFlg = 0;
            container.CreateDt = DateTime.Now;
            container.UpdateDt = DateTime.Now;

            _context.Entry(container).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MsmContainer currentContainer, MsmContainer editedContainer)
        {
            currentContainer.LastUpdatedByCd = editedContainer.LastUpdatedByCd;
            currentContainer.ContainerNo = editedContainer.ContainerNo;
            currentContainer.ContainerSizeCd = editedContainer.ContainerSizeCd;
            currentContainer.ContainerTypeCd = editedContainer.ContainerTypeCd;
            currentContainer.ContainerHeightCd = editedContainer.ContainerHeightCd;
            currentContainer.TareWeight = editedContainer.TareWeight;
            currentContainer.MaxGrossWeight = editedContainer.MaxGrossWeight;
            currentContainer.ContainerOwnershipCd = editedContainer.ContainerOwnershipCd;
            currentContainer.ContainerApplicableTreatyCd = editedContainer.ContainerApplicableTreatyCd;
            currentContainer.VanningForm = editedContainer.VanningForm;
            currentContainer.ContainerProductionDate = editedContainer.ContainerProductionDate;
            currentContainer.ShippingCd = editedContainer.ShippingCd;
            currentContainer.MarukanFlg = editedContainer.MarukanFlg;
            currentContainer.TankFrameFlg = editedContainer.TankFrameFlg;
            currentContainer.IsSoc = editedContainer.IsSoc;
            currentContainer.DeleteFlg = 0;
            currentContainer.UpdateDt = DateTime.Now;

            _context.Entry(currentContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmContainer? currentContainer)> TryGetContainerAsync(MsmContainer container)
        {
            var targetContainer = await _context.MsmContainers.FindAsync(container.ContainerNo);
            return (targetContainer is not null, targetContainer);
        }

        public async ValueTask MS179SaveAsync(MsmContainer msmContainer)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetContainerAsync(msmContainer);

            if (result.sameDataExists)
                await MS179UpdateAsync(result.currentContainer, msmContainer);
        }

        private async ValueTask MS179UpdateAsync(MsmContainer currentContainer, MsmContainer msmContainer)
        {
            currentContainer.ContainerSizeCd = msmContainer.ContainerSizeCd;
            currentContainer.ContainerTypeCd = msmContainer.ContainerTypeCd;
            currentContainer.ContainerHeightCd = msmContainer.ContainerHeightCd;
            currentContainer.TareWeight = msmContainer.TareWeight;
            currentContainer.MaxGrossWeight = msmContainer.MaxGrossWeight;
            currentContainer.ContainerOwnershipCd = msmContainer.ContainerOwnershipCd;
            currentContainer.ContainerApplicableTreatyCd = msmContainer.ContainerApplicableTreatyCd;
            currentContainer.VanningForm = msmContainer.VanningForm;
            currentContainer.ContainerProductionDate = msmContainer.ContainerProductionDate;
            currentContainer.ShippingCd = msmContainer.ShippingCd;
            currentContainer.MarukanFlg = msmContainer.MarukanFlg;
            currentContainer.LastUpdatedByCd = msmContainer.LastUpdatedByCd;
            currentContainer.UpdateDt = DateTime.Now;

            _context.Entry(currentContainer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async ValueTask DeleteAsync(List<MsmContainer> containerList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var container in containerList)
            {
                await DeleteAsync(container);
            }
        }

        private async ValueTask DeleteAsync(MsmContainer container)
        {
            var result = await TryGetContainerAsync(container);

            if (result.sameDataExists)
            {
                result.currentContainer.DeleteFlg = 1;
                result.currentContainer.UpdateDt = DateTime.Now;
                result.currentContainer.LastUpdatedByCd = container.LastUpdatedByCd;

                _context.Entry(result.currentContainer).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
        }
    }
}
