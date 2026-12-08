using System;
using System.Collections.Generic;

namespace MS_WEB.Pages.MS015
{
    public class BookingCountReportForSpecialContainer
    {
        public string SPL { get; set; }
        public string ContainerNo { get; set; }
        public string? DangerImdg1 { get; set; }
        public string? DangerImdg2 { get; set; }
        public string? DangerImdg3 { get; set; }
        public string? DangerImdg4 { get; set; }
        public string? DangerImdg5 { get; set; }
        public string? DangerUn1 { get; set; }
        public string? DangerUn2 { get; set; }
        public string? DangerUn3 { get; set; }
        public string? DangerUn4 { get; set; }
        public string? DangerUn5 { get; set; }

        public BookingCountReportForSpecialContainer() { }

        public BookingCountReportForSpecialContainer(BookingContainerListItem container)
        {
            ContainerNo = container.ContainerNo;

            if (container.IsDangerous.GetValueOrDefault())
            {
                SetDangerousGoodsInfo(container);
            }
            else
            {
                SetSpecialContainerType(container);
            }
        }

        private void SetDangerousGoodsInfo(BookingContainerListItem container)
        {
            SPL = "DG";
            var ImdgUnList = FindDangerImdgAndDangerUn(container);

            for (int i = 0; i < ImdgUnList.Count && i < 5; i++)
            {
                var (imdg, un) = ImdgUnList[i];
                switch (i)
                {
                    case 0:
                        DangerImdg1 = string.IsNullOrEmpty(imdg) ? string.Empty : $"IMDG:{imdg}";
                        DangerUn1 = string.IsNullOrEmpty(un) ? string.Empty : $"UN:{un}";
                        break;
                    case 1:
                        DangerImdg2 = string.IsNullOrEmpty(imdg) ? string.Empty : $"IMDG:{imdg}";
                        DangerUn2 = string.IsNullOrEmpty(un) ? string.Empty : $"UN:{un}";
                        break;
                    case 2:
                        DangerImdg3 = string.IsNullOrEmpty(imdg) ? string.Empty : $"IMDG:{imdg}";
                        DangerUn3 = string.IsNullOrEmpty(un) ? string.Empty : $"UN:{un}";
                        break;
                    case 3:
                        DangerImdg4 = string.IsNullOrEmpty(imdg) ? string.Empty : $"IMDG:{imdg}";
                        DangerUn4 = string.IsNullOrEmpty(un) ? string.Empty : $"UN:{un}";
                        break;
                    case 4:
                        DangerImdg5 = string.IsNullOrEmpty(imdg) ? string.Empty : $"IMDG:{imdg}";
                        DangerUn5 = string.IsNullOrEmpty(un) ? string.Empty : $"UN:{un}";
                        break;
                }
            }
        }

        private void SetSpecialContainerType(BookingContainerListItem container)
        {
            switch (container.ContainerType)
            {
                case "RF":
                case "RQ" when container.AsDryFlg.GetValueOrDefault() == 0:
                    SPL = "REF";
                    DangerImdg1 = container.SetReeferTempUnit;
                    break;
                case "TK":
                case "TH":
                    SPL = "TK";
                    DangerImdg1 = container.ContainerHeight;
                    break;
                default:
                    if (container.OverSizeFlg.GetValueOrDefault() == 1)
                    {
                        SPL = "OOG";
                        DangerImdg1 = string.Empty;
                    }
                    break;
            }
        }

        private List<KeyValuePair<string, string?>> FindDangerImdgAndDangerUn(BookingContainerListItem container)
        {
            var ImDgList = new List<KeyValuePair<string, string?>>();

            if (!string.IsNullOrEmpty(container.DangerImdg1) || !string.IsNullOrEmpty(container.DangerUn1))
                ImDgList.Add(new KeyValuePair<string, string?>(container.DangerImdg1, container.DangerUn1));
            if (!string.IsNullOrEmpty(container.DangerImdg2) || !string.IsNullOrEmpty(container.DangerUn2))
                ImDgList.Add(new KeyValuePair<string, string?>(container.DangerImdg2, container.DangerUn2));
            if (!string.IsNullOrEmpty(container.DangerImdg3) || !string.IsNullOrEmpty(container.DangerUn3))
                ImDgList.Add(new KeyValuePair<string, string?>(container.DangerImdg3, container.DangerUn3));
            if (!string.IsNullOrEmpty(container.DangerImdg4) || !string.IsNullOrEmpty(container.DangerUn4))
                ImDgList.Add(new KeyValuePair<string, string?>(container.DangerImdg4, container.DangerUn4));
            if (!string.IsNullOrEmpty(container.DangerImdg5) || !string.IsNullOrEmpty(container.DangerUn5))
                ImDgList.Add(new KeyValuePair<string, string?>(container.DangerImdg5, container.DangerUn5));

            return ImDgList;
        }
    }
}
