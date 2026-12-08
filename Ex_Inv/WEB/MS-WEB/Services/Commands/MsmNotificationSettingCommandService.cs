using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Commands
{
    public class MsmNotificationSettingCommandService : IMsmNotificationSettingCommandService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;

        public MsmNotificationSettingCommandService(IDbContextFactory<MSWeb01Context> factory)
        {
            _factory = factory;
        }

        public async ValueTask SaveAsync(MsmNotificationSetting msmNotificationSetting, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetNotificationSettingAsync(msmNotificationSetting);
            if (result.sameDataExists)
                await UpdateAsync(result.currentMsmNotificationSetting, msmNotificationSetting, userName);
            else
                await CreateAsync(msmNotificationSetting, userName);
        }

        private async ValueTask CreateAsync(MsmNotificationSetting notificationSetting, string userName)
        {
            notificationSetting.DeleteFlg = 0;
            notificationSetting.CreateDt = DateTime.Now;
            notificationSetting.UpdateDt = DateTime.Now;
            notificationSetting.LastUpdatedByCd = userName;

            _context.Entry(notificationSetting).State = EntityState.Added;
            await _context.SaveChangesAsync();
        }


        private async ValueTask UpdateAsync(MsmNotificationSetting currentMsmNotificationSetting, MsmNotificationSetting editedMsmNotificationSetting, string userName)
        {
            currentMsmNotificationSetting.SendingMessage = editedMsmNotificationSetting.SendingMessage;
            currentMsmNotificationSetting.UpdateDt = DateTime.Now;
            currentMsmNotificationSetting.LastUpdatedByCd = userName;

            _context.Entry(currentMsmNotificationSetting).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        private async ValueTask<(bool sameDataExists, MsmNotificationSetting? currentMsmNotificationSetting)> TryGetNotificationSettingAsync(MsmNotificationSetting msmNotificationSetting)
        {
            var targetNotificationSetting = await _context.MsmNotificationSettings.FindAsync(msmNotificationSetting.Id);
            return (targetNotificationSetting is not null, targetNotificationSetting);
        }

        public async ValueTask DeleteAsync(List<MsmNotificationSetting> notificationSettingList, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            foreach (var msmNotificationSetting in notificationSettingList)
                await DeleteAsync(msmNotificationSetting, userName);
        }

        public async ValueTask DeleteAsync(MsmNotificationSetting notificationSetting, string userName)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetNotificationSettingAsync(notificationSetting);
            if (!result.sameDataExists)
                return;
            result.currentMsmNotificationSetting.LastUpdatedByCd = userName;
            result.currentMsmNotificationSetting.DeleteFlg = 1;
            result.currentMsmNotificationSetting.UpdateDt = DateTime.Now;

            _context.Entry(result.currentMsmNotificationSetting).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}