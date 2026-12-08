using MS_WEB.Data;
using MS_WEB.Pages.MS173;
﻿using MS_WEB.Pages.MS174;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstNaccsCommandService
    {
        public ValueTask UpdateAsync(List<NaccsEdiDataForGridView> editedNaccsList);
        public ValueTask DeleteAsync(List<NaccsEdiDataForGridView> editedNaccsList);
        public ValueTask SaveAsync(BlShippingForView blShipping);
        public ValueTask CreateAsync(List<MstNacc> naccsList);

    }
}
