using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MsmPortCommandService : IMsmPortCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MsmPortCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MsmPort port)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetPortAsync(port);
            if (result.sameDataExists)
                await UpdateAsync(result.currentPort, port);
            else
                await CreateAsync(port);
        }

        private async ValueTask CreateAsync(MsmPort port)
        {
            port.DeleteFlg = 0;
            port.CreateDt = DateTime.Now;
            port.LastUpdatedByCd = port.LastUpdatedByCd;

            _context.Entry(port).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }

        private async ValueTask UpdateAsync(MsmPort currentPort, MsmPort editedPort)
        {
            currentPort.PortCd = editedPort.PortCd;
            currentPort.PortNm = editedPort.PortNm;
            currentPort.UnLocode = editedPort.UnLocode;
            currentPort.BackColor = editedPort.BackColor;
            currentPort.TextColor = editedPort.TextColor;
            currentPort.PortOfCallFlg = editedPort.PortOfCallFlg;
            currentPort.DeleteFlg = editedPort.DeleteFlg;
            currentPort.LastUpdatedByCd = editedPort.LastUpdatedByCd;
            currentPort.UpdateDt = DateTime.Now;

            _context.Entry(currentPort).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmPort? currentPort)> TryGetPortAsync(MsmPort port)
        {
            var targetPort = await _context.MsmPorts.FindAsync(port.PortCd);
            return (targetPort is not null, targetPort);
        }

        public async ValueTask DeleteAsync(List<MsmPort> portList)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var port in portList)
            {
                await DeleteAsync(port);
            }
        }

        private async ValueTask DeleteAsync(MsmPort port)
        {
            var result = await TryGetPortAsync(port);
            if (result.sameDataExists)
            {
                result.currentPort.DeleteFlg = 1;
                result.currentPort.UpdateDt = DateTime.Now;
                result.currentPort.LastUpdatedByCd = port.LastUpdatedByCd;

                _context.Entry(result.currentPort).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
        }
    }
}
