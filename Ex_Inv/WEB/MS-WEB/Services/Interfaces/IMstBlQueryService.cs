using MS_WEB.Data;
using MS_WEB.Pages.MS174;

namespace MS_WEB.Services.Interfaces
{
    public interface IMstBlQueryService
    {
        public ValueTask<List<MstBl>> FetchByOperatorCdAndPortScheduleIdAsync(string operatorCd, int portScheduleId);
        public ValueTask<List<MstBl>> FetchByOperatorCdAndPortScheduleIdsAsync(string operatorCd, List<int> portScheduleIds);
        public ValueTask<List<MstBl>> FetchByPortScheduleIdAndOperatorCdAsync(int portScheduleId, string operatorCd);
        public ValueTask<MstBl?> FetchByBlNoAndOperatorCdAsync(string blNo, string operatorCd);
        public ValueTask<MstBl?> FetchByBlIdAsync(int blId);
        public ValueTask<List<MstBl>> FetchByPortscheduleIdListAsync(List<int> portscheduleIdList);
        public ValueTask<List<BlShippingForView>> FetchByPortScheduleIdListAsync(List<string> portScheduleId);
        public ValueTask<bool> HasSameBlAsync(string blNo, string operatorCd);
        public ValueTask<bool> HasSameBlAsync(int blId, string operatorCd, DateTime? updateDt);
        public ValueTask<MstBl> FetchByBlIdAndOperatorCdAsync(int blId, string operatorCd);
        public ValueTask<List<MstBl>> FetchByBlIdListAsync(IEnumerable<string> blIdList);
        public ValueTask<bool> IsNewBlNoAlreadyExistAsync(string blNo, string operatorCd);
        public ValueTask<List<MstBl>> FetchByBlIdAndOperatorCdAndUpdateDtAsync(int blId, string operatorCd, DateTime? updateDt);
        public ValueTask<MstBl> FetchByBlIdAndOperatorAsync(int blId, string operatorCd);
        public ValueTask<List<MstBl>> FetchByBlIdOrPortScheduleAsync(int blId, int portSheduleId, string operatorCd);
        public ValueTask<bool> IsUsingSameVesselAsync(string vesselCd);
        public ValueTask<List<MstBl>> FetchMstBlListByBlNoAndOperatorCdAsync(string blNo, string operatorCd);
        public ValueTask<List<MstBl>> FetchByPortScheduleIdAsync(int portScheduleId);
        public ValueTask<List<MstBl>> FetchPortScheduleBlsWithTrackingAsync(int portScheduleId);
        public ValueTask<List<MstBl>> FetchPortScheduleBlsWithoutTrackingAsync(int portScheduleId);
        public ValueTask<List<MstBl>> FetchContainerBlsAsync(int conainerInfoId);
        public ValueTask<List<string>> FetchBlIdListByPortScheduleIdAndOperatorCdAsync(int portScheduleId, string operatorCd);
        public ValueTask<List<string>> FetchBlIdListBySecondVesselCdAndSecondVoyageNoAsync(string vesselCd, string voyageNo);
        public ValueTask<int> FetchBlIdByBlNoAndOperatorCdAsync(string blNo, string operatorCd);
        public ValueTask<List<MstBl>> FetchByOperatorCdAndBlNoAsync(string operatorCd, string blNo);
    }
}