using MS_WEB.Data;
using MS_WEB.Shared.Extensions;

namespace MS_WEB.Pages.MS184
{
    public class WorkingContainer
    {
        private MstPortschedule _mstPortschedule;
        private MstContainer? _mstContainer;
        private YotWorkResult? _yotWorkResult;
        private YotWorkResult? _yotWorkResultDs;
        private YotWorkResult? _yotWorkResultGo;
        private YotWorkResult? _yotWorkResultGi;
        private YotWorkResult? _yotWorkResultLd;
        private YotWorkResult? _yotWorkResultPi;
        private YotWorkResult? _yotWorkResultPo;
        private YotYard? _yotYard;
        private MstPermission _mstPermission;
        private MsmDetensionSetting? _msmDetensionSetting;
        private List<MsmHoliday>? _msmHolidays;
        private MsmVessel _vessel;

        public int OrderId => _yotWorkResult?.OrderId ?? 0;
        public int ContainerInfoId => _mstContainer?.ContainerInfoId ?? 0;
        public string? InventoryStatus => _mstContainer?.InventoryStatus ?? "";
        public string? InventoryStatusTo => _yotWorkResult?.InventoryStatusTo ?? "";
        public string? ContainerNo => _yotWorkResult?.ContainerNo ?? "";
        public string? ContainerSize => _yotWorkResult?.ContainerSize ?? "";
        public string? ContainerType => _yotWorkResult?.ContainerType ?? "";
        public string? ContainerHeight => _mstContainer?.ContainerHeight ?? "";
        public string? FreightformCode => _yotWorkResult?.FreightformCd ?? "";
        public string? ShippingCode => _yotWorkResult?.ShippingCd;
        public string? ReturnPlaceCode => _mstContainer?.ReturnPlaceCd;
        public string? RankCode => _yotWorkResult?.DamageSoundDiv;
        public string? VesselCode => _mstPortschedule?.VesselCd;
        public string? VesselNameJapanese => _vessel?.VesselNmJpn;
        public string? CallSign => _mstPortschedule?.CallSign;
        public string? ImpVoyageNo => !string.IsNullOrWhiteSpace(_yotWorkResult?.DsVoyageNo) ? _yotWorkResult?.DsVoyageNo : _mstPortschedule?.ImpVoyageNo;
        public string? ExpVoyageNo => !string.IsNullOrWhiteSpace(_yotWorkResult?.LdVoyageNo) ? _yotWorkResult?.LdVoyageNo : _mstPortschedule?.ExpVoyageNo;
        public DateTime? Etd => _mstPortschedule?.Etd;
        public DateTime? Eta => _mstPortschedule?.Eta;
        public string? YardBlockId => !string.IsNullOrWhiteSpace(_yotWorkResult?.LocationFrom) ? _yotWorkResult?.LocationFrom : _yotWorkResult?.LocationTo;
        public string? OperatorCode => _yotWorkResult?.OperatorCd ?? "";
        public string? BlNo => _yotWorkResult?.BlNo ?? "";
        public string? BookingNo => _yotWorkResult?.BookingNo ?? "";
        //public string? ReceiptPlaceCode => _mstBooking.ReceiptPlaceCode
        public string? ReceiptPlaceCode => _yotWorkResult?.TerminalCd;
        public DateTime? WorkEndDateDs => _yotWorkResultDs?.WorkEndDt;
        public DateTime? WorkEndDateGo => _yotWorkResultGo?.WorkEndDt;
        public DateTime? WorkEndDateGi => _yotWorkResultGi?.WorkEndDt;
        public DateTime? WorkEndDateLd => _yotWorkResultLd?.WorkEndDt;
        public DateTime? WorkEndDatePi => _yotWorkResultPi?.WorkEndDt;
        public DateTime? WorkEndDatePo => _yotWorkResultPo?.WorkEndDt;
        public DateTime? WorkEndDate => _yotWorkResult?.WorkEndDt;
        public string? DaysInCy
        {
            get
            {
                var cntDay = 0;
                DateTime startDay;
                DateTime endDay;

                if (_mstContainer?.Bls.Count > 0)
                {
                    if (_yotWorkResultDs?.WorkEndDt == null)
                    {
                        return "";
                    }
                    startDay = _yotWorkResultDs.WorkEndDt.Value;
                    if (_yotWorkResultGo?.WorkEndDt == null)
                    {
                        endDay = DateTime.Today;
                    }
                    else
                    {
                        endDay = _yotWorkResultGo.WorkEndDt.Value;
                    }
                }
                else
                {
                    if (_yotWorkResultGi?.WorkEndDt == null)
                    {
                        return "";
                    }
                    startDay = _yotWorkResultGi.WorkEndDt.Value;
                    if (_yotWorkResultLd?.WorkEndDt == null)
                    {
                        endDay = DateTime.Today;
                    }
                    else
                    {
                        endDay = _yotWorkResultLd.WorkEndDt.Value;
                    }
                }

                for (DateTime date = startDay.Date; date <= endDay.Date; date = date.AddDays(1))
                {
                    if (date.DayOfWeek == DayOfWeek.Sunday)
                    { //日曜は換算しない
                        continue;
                    }
                    //else if (date.DayOfWeek == DayOfWeek.Saturday)
                    //{
                    //    //土曜は換算する
                    //}
                    cntDay++;
                }
                return cntDay.ToString();
            }
        }
        public DateTime DetentionStartDate { get; private set; }
        public DateTime DetentionEndDate => _yotWorkResultGi?.WorkEndDt ?? DateTime.Today;
        public int DetentionPeriod { get; private set; }
        public string? DaysOfDetention
        {
            get
            {
                DetentionPeriod = 0;

                if (_msmDetensionSetting == null)
                    return "";

                if (_mstContainer?.Bls.Count == 0)
                    return "";

                if (_yotWorkResultGo?.WorkEndDt == null)
                    return "";

                DetentionStartDate = _yotWorkResultGo.WorkEndDt.Value;

                DateTime detentionStartDate = DetentionStartDate.Date;
                if (_msmDetensionSetting.FreetimeStartPointType == 1)
                {
                    //起算日は貨物搬出日翌日より
                    detentionStartDate = detentionStartDate.AddDays(1);
                }

                for (DateTime date = detentionStartDate; date <= DetentionEndDate.Date; date = date.AddDays(1))
                {
                    if (_msmDetensionSetting?.IsNotCountedIncludingSundays == true && date.DayOfWeek == DayOfWeek.Sunday)
                    { //日曜は換算しない
                        continue;
                    }
                    else if (_msmDetensionSetting?.IsNotCountedIncludingSaturdays == true && date.DayOfWeek == DayOfWeek.Saturday)
                    {
                        //土曜は換算しない
                        continue;
                    }
                    else if (_msmDetensionSetting?.IsNotCountedIncludingPublicHolidays == true && IsHoliday(date))
                    {
                        //祝日は換算しない
                        continue;
                    }
                    DetentionPeriod++;
                }

                var cntDay = DetentionPeriod;
                cntDay -= FreetimeDays;

                return cntDay < 1 ? "" : cntDay.ToString();
            }
        }

        public int FreetimeDays => _msmDetensionSetting?.NumberOfFreetimeDays ?? 0;

        public string BaseStatus
        {
            get
            {
                if (_mstContainer.FreightformCd == "E")
                {
                    return "E";
                }
                if (_mstContainer.ImpOrExp == 1)
                {
                    return "I";
                }
                else
                {
                    return "X";
                }
            }
        }

        public string ContainerOperator => _mstContainer?.ShippingCd ?? "";
        public string ContainerOperatorName => _mstContainer?.ShippingNmJpn ?? "";
        public string ContainerRemarks => _mstContainer?.Remarks ?? "";
        public bool IsReefer => _mstContainer?.IsReefer() ?? false;
        public bool IsDanger => _mstContainer?.DangerFlg == 1;
        public bool IsOverSize => _mstContainer?.OverSizeFlg == 1;
        public MstBooking? MstBooking { get; set; }
        public MstBl? MstBl { get; set; }

        public WorkingContainer(
            YotWorkResult yotWorkResult,
            MstPortschedule mstPortschedule,
            MstContainer? mstContainer,
            YotYard? yotYard,
            YotWorkResult? yotWorkResultDs,
            YotWorkResult? yotWorkResultGo,
            YotWorkResult? yotWorkResultGi,
            YotWorkResult? yotWorkResultLd,
            YotWorkResult? yotWorkResultPi,
            YotWorkResult? yotWorkResultPo,
            MstBooking mstBooking,
            MsmDetensionSetting? msmDetensionSetting,
            List<MsmHoliday> msmHolidays,
            MsmVessel vessel)
        {
            _yotWorkResult = yotWorkResult;
            _mstPortschedule = mstPortschedule;
            _mstContainer = mstContainer;
            _yotYard = yotYard;
            _yotWorkResultDs = yotWorkResultDs;
            _yotWorkResultGo = yotWorkResultGo;
            _yotWorkResultGi = yotWorkResultGi;
            _yotWorkResultLd = yotWorkResultLd;
            _yotWorkResultPi = yotWorkResultPi;
            _yotWorkResultPo = yotWorkResultPo;
            MstBooking = mstBooking;
            MstBl = _mstContainer?.Bls.FirstOrDefault() ?? new();
            _msmDetensionSetting = msmDetensionSetting;
            _msmHolidays = msmHolidays;
            _vessel = vessel;
        }

        private bool IsHoliday(DateTime day)
        {
            if (_msmHolidays == null) return false;
            return _msmHolidays.Any(x => day.Date.Equals(x.Date?.Date));
        }
    }
}
