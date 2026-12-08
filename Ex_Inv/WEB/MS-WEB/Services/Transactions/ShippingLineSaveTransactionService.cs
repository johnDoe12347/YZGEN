using Microsoft.EntityFrameworkCore;
using MS_WEB.Data;
using MS_WEB.Services.Interfaces;

namespace MS_WEB.Services.Transactions
{
    public class ShippingLineSaveTransactionService : IShippingLineSaveTransactionService
    {
        private readonly IDbContextFactory<MSWeb01Context> _factory;
        private MSWeb01Context _context;
        private readonly IMsmDetensionSettingQueryService _msmDetensionSettingQueryService;

        public ShippingLineSaveTransactionService(IDbContextFactory<MSWeb01Context> factory, IMsmDetensionSettingQueryService msmDetensionSettingQueryService)
        {
            _factory = factory;
            _msmDetensionSettingQueryService = msmDetensionSettingQueryService;
        }

        public async ValueTask ExecuteAsync(MsmShippingLine shippingLine, List<MsmDetensionSetting> detensionSettings)
        {
            _context = await _factory.CreateDbContextAsync();

            var result = await TryGetShippingLineAsync(shippingLine);
            if (result.sameDataExists)
                await UpdateAsync(result.currentShippingLine, shippingLine, detensionSettings);
            else
                await CreateAsync(shippingLine, detensionSettings);
        }

        private async ValueTask<(bool sameDataExists, MsmShippingLine? currentShippingLine)> TryGetShippingLineAsync(MsmShippingLine shippingLine)
        {
            var targetShippingLine = await _context.MsmShippingLines.FindAsync(shippingLine.ShippingCd);
            return (targetShippingLine is not null, targetShippingLine);
        }

        private async ValueTask CreateAsync(MsmShippingLine shippingLine, List<MsmDetensionSetting> detensionSettings)
        {
            CreateShippingLine(shippingLine);
            CreateDetensionSettings(detensionSettings, shippingLine);
            await _context.SaveChangesAsync();
        }

        private void CreateShippingLine(MsmShippingLine shippingLine)
        {
            shippingLine.DeleteFlg = 0;
            shippingLine.CreateDt = DateTime.Now;
            shippingLine.UpdateDt = DateTime.Now;
            shippingLine.LastUpdatedByCd = shippingLine.LastUpdatedByCd;
            _context.Entry(shippingLine).State = EntityState.Added;
        }

        private void CreateDetensionSettings(List<MsmDetensionSetting> detensionSettings, MsmShippingLine shippingLine)
        {
            foreach (var detensionSetting in detensionSettings)
            {
                var isExists = true;
                var registItem = _context.MsmDetensionSettings
                    .Where(x => x.ShippingCd == shippingLine.ShippingCd
                        && x.ContainerSize == detensionSetting.ContainerSize
                        && x.ContainerType == detensionSetting.ContainerType)
                    .FirstOrDefault();
                if (registItem == null)
                {
                    isExists = false;
                    registItem = new MsmDetensionSetting();
                    registItem.ContainerSize = detensionSetting.ContainerSize;
                    registItem.ContainerType = detensionSetting.ContainerType;
                }

                detensionSetting.ShippingCd = shippingLine.ShippingCd;
                registItem.ShippingCd = shippingLine.ShippingCd;
                registItem.FreetimeStartPointType = detensionSetting.FreetimeStartPointType;
                registItem.NumberOfFreetimeDays = detensionSetting.NumberOfFreetimeDays;
                registItem.IsCountedIncludingPublicHolidays = detensionSetting.IsCountedIncludingPublicHolidays;
                registItem.IsCountedIncludingSaturdays = detensionSetting.IsCountedIncludingSaturdays;
                registItem.IsCountedIncludingSundays = detensionSetting.IsCountedIncludingSundays;
                var publicHolidaySettingDefault = true;
                registItem.IsOverridingSaturdaysAsPublicHolidays = publicHolidaySettingDefault;
                registItem.IsOverridingSundaysAsPublicHolidays = publicHolidaySettingDefault;
                registItem.DeleteFlg = 0;
                registItem.CreateDt = DateTime.Now;
                registItem.UpdateDt = DateTime.Now;
                registItem.LastUpdatedByCd = shippingLine.LastUpdatedByCd;

                if (isExists)
                {
                    _context.Entry(registItem).State = EntityState.Modified;
                }
                else
                {
                    _context.Entry(registItem).State = EntityState.Added;
                }
            }
        }

        private void UpdateDetensionSettings(List<MsmDetensionSetting> detensionSettings, MsmShippingLine shippingLine)
        {
            foreach (var detensionSetting in detensionSettings)
            {
                var registItem = _context.MsmDetensionSettings
                    .Where(x => x.ShippingCd == shippingLine.ShippingCd
                        && x.ContainerSize == detensionSetting.ContainerSize
                        && x.ContainerType == detensionSetting.ContainerType)
                    .FirstOrDefault();
                if (registItem == null)
                {
                    continue;
                }

                registItem.ShippingCd = shippingLine.ShippingCd;
                registItem.FreetimeStartPointType = detensionSetting.FreetimeStartPointType;
                registItem.NumberOfFreetimeDays = detensionSetting.NumberOfFreetimeDays;
                registItem.IsCountedIncludingPublicHolidays = detensionSetting.IsCountedIncludingPublicHolidays;
                registItem.IsCountedIncludingSaturdays = detensionSetting.IsCountedIncludingSaturdays;
                registItem.IsCountedIncludingSundays = detensionSetting.IsCountedIncludingSundays;
                var publicHolidaySettingDefault = true;
                registItem.IsOverridingSaturdaysAsPublicHolidays = publicHolidaySettingDefault;
                registItem.IsOverridingSundaysAsPublicHolidays = publicHolidaySettingDefault;
                registItem.DeleteFlg = 0;
                registItem.CreateDt = DateTime.Now;
                registItem.UpdateDt = DateTime.Now;
                registItem.LastUpdatedByCd = shippingLine.LastUpdatedByCd;

                _context.Entry(registItem).State = EntityState.Modified;
            }
        }

        private async ValueTask UpdateAsync(MsmShippingLine currentShippingLine, MsmShippingLine editedShippingLine, List<MsmDetensionSetting> editedDetensionSettings)
        {
            UpdateShippingLine(currentShippingLine, editedShippingLine);
            await UpdateDetensionSettingsAsync(editedDetensionSettings, editedShippingLine);
            await _context.SaveChangesAsync();
        }

        private void UpdateShippingLine(MsmShippingLine currentShippingLine, MsmShippingLine editedShippingLine)
        {
            currentShippingLine.ShippingNmEng = editedShippingLine.ShippingNmEng;
            currentShippingLine.ShippingNmJpn = editedShippingLine.ShippingNmJpn;
            currentShippingLine.NaccsCd = editedShippingLine.NaccsCd;
            currentShippingLine.BackColor = editedShippingLine.BackColor;
            currentShippingLine.TextColor = editedShippingLine.TextColor;
            currentShippingLine.AdminAddress = editedShippingLine.AdminAddress;
            currentShippingLine.NmOfRepresentative = editedShippingLine.NmOfRepresentative;
            currentShippingLine.IsRequiredOutputEdiWithoutScacCode = editedShippingLine.IsRequiredOutputEdiWithoutScacCode;
            currentShippingLine.IsRequiredAutoCodecoSending = editedShippingLine.IsRequiredAutoCodecoSending;
            currentShippingLine.AutoCodecoSendingInterval = editedShippingLine.AutoCodecoSendingInterval;
            currentShippingLine.IsRequiredAutoCoarriSending = editedShippingLine.IsRequiredAutoCoarriSending;
            currentShippingLine.AutoCoarriSendingInterval = editedShippingLine.AutoCoarriSendingInterval;
            currentShippingLine.DefaultReturnPlaceCd = editedShippingLine.DefaultReturnPlaceCd;
            currentShippingLine.UpdateDt = DateTime.Now;
            currentShippingLine.LastUpdatedByCd = editedShippingLine.LastUpdatedByCd;
            currentShippingLine.DeleteFlg = 0;
            _context.Entry(currentShippingLine).State = EntityState.Modified;
        }

        private async ValueTask UpdateDetensionSettingsAsync(List<MsmDetensionSetting> editedDetensionSettings, MsmShippingLine editedShippingLine)
        {
            //既存データ（削除フラグ無視）
            var existsList = await _context.MsmDetensionSettings
                .Where(x => x.ShippingCd == editedShippingLine.ShippingCd)
                .ToListAsync();

            // 新規登録
            var detensionSettingsToCreate = new List<MsmDetensionSetting>();
            //更新対象
            var detensionSettingsToUpdate = new List<MsmDetensionSetting>();
            foreach (var item in editedDetensionSettings)
            {
                item.ShippingCd = editedShippingLine.ShippingCd;
                if (existsList.Any(x => x.ContainerSize == item.ContainerSize
                && x.ContainerType == item.ContainerType))
                {
                    detensionSettingsToUpdate.Add(item);
                }
                else
                {
                    detensionSettingsToCreate.Add(item);
                }
            }

            // 削除対象
            var detensionSettingsToDelete = existsList.Except(editedDetensionSettings).ToList();

            if (detensionSettingsToCreate.Any())
                CreateDetensionSettings(detensionSettingsToCreate, editedShippingLine);

            if (detensionSettingsToUpdate.Any())
                UpdateDetensionSettings(detensionSettingsToUpdate, editedShippingLine);

            if (detensionSettingsToDelete.Any())
                DeleteDetensionSettings(detensionSettingsToDelete);
        }

        private void DeleteDetensionSettings(List<MsmDetensionSetting> detensionSettings)
        {
            foreach (var detensionSetting in detensionSettings)
            {
                detensionSetting.DeleteFlg = 1;
                detensionSetting.UpdateDt = DateTime.Now;
                _context.Entry(detensionSetting).State = EntityState.Modified;
            }
        }
    }
}
