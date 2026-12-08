using MS_WEB.Data;
using System.Diagnostics.CodeAnalysis;

namespace MS_WEB.Shared
{
    public record InventoryStatus
    {
        public string Code { get; }
        // 輸入
        public static InventoryStatus ImportSchedule => new("IMRV");
        public static InventoryStatus ImportFullDischarge => new("IFDS");
        public static InventoryStatus ImportEmptyDischarge => new("IEDS");
        public static InventoryStatus ImportFullOffDockDischarge => new("IFFD");
        public static InventoryStatus ImportEmptyOffDockDischarge => new("IEFD");
        public static InventoryStatus ImportFullOffDockGateIn => new("IFFI");
        public static InventoryStatus ImportEmptyOffDockGateIn => new("IEFI");
        public static InventoryStatus ImportFullGateOut => new("IFGO");
        public static InventoryStatus ImportEmptyGateOut => new("IEGO");
        public static InventoryStatus ImportFullGateOutEndOfManage => new("IFGE");
        public static InventoryStatus ImportEmptyGateOutEndOfManage => new("IEGE");
        public static InventoryStatus ImportFullLoading => new("IFLD");
        public static InventoryStatus ImportEmptyLoading => new("IELD");
        public static InventoryStatus ImportFullLoadingEndOfManage => new("IFLE");
        public static InventoryStatus ImportEmptyLoadingEndOfManage => new("IELE");
        public static InventoryStatus ImportFullGateIn => new("IFGI");
        public static InventoryStatus ImportEmptyGateIn => new("IEGI");
        // 空バン
        public static InventoryStatus VanSchedule => new("VPRV");
        public static InventoryStatus VanPositioningGateIn => new("VPGI");
        public static InventoryStatus VanPositioningDischargeing => new("VPDS");
        public static InventoryStatus VanPositioningGateOut => new("VPGO");
        public static InventoryStatus VanPositioningLoading => new("VPLD");
        public static InventoryStatus VanPositioningGateOutEndOfManage => new("VPGE");
        public static InventoryStatus VanPositioningLoadingEndOfManage => new("VPLE");
        public static InventoryStatus VanpoolStockContainer => new("VPST");
        public static InventoryStatus ExportEmptyContainer => new("EEVP");
        public static InventoryStatus VanpoolStockContainerStatusChange => new("VPSC");
        // 輸出
        public static InventoryStatus ExportSchedule => new("EXRV");
        public static InventoryStatus ExportFullGateOut => new("EFGO");
        public static InventoryStatus ExportEmptyGateOut => new("EEGO");
        public static InventoryStatus ExportFullGateIn => new("EFGI");
        public static InventoryStatus ExportEmptyGateIn => new("EEGI");
        public static InventoryStatus ExportFullOffdockDischarge => new("EFFD");
        public static InventoryStatus ExportEmptyOffdockDischarge => new("EEFD");
        public static InventoryStatus ExportFullOffdockGateIn => new("EFFI");
        public static InventoryStatus ExportEmptyOffdockGateIn => new("EEFI");
        public static InventoryStatus ExportFullLoadingEndOfManage => new("EFLE");
        public static InventoryStatus ExportEmptyLoadingEndOfManage => new("EELE");
        public static InventoryStatus ExportFullOffDockLoading => new("EFFL");
        public static InventoryStatus ExportEmptyOffDockLoading => new("EEFL");
        public static InventoryStatus ExportFullOffDockLoadingEndOfManage => new("EFFE");
        public static InventoryStatus ExportEmptyOffDockLoadingEndOfManage => new("EEFE");
        //public static InventoryStatus ExportFullOffDockGateOut => new("EFGO");// EFFO ?
        //public static InventoryStatus ExportEmptyOffDockGateOut => new("EEGO");// EEFO ?
        public static InventoryStatus ExportFullGateOutEndOfManage => new("EFGE");
        public static InventoryStatus ExportEmptyGateOutEndOfManage => new("EEGE");

        private InventoryStatus(string code)
        {
            Code = code;
        }

        public static List<InventoryStatus> Items()
        {
            return new List<InventoryStatus>
            {
                ImportSchedule,
                ImportFullDischarge,
                ImportEmptyDischarge,
                ImportFullOffDockDischarge,
                ImportEmptyOffDockDischarge,
                ImportFullOffDockGateIn,
                ImportEmptyOffDockGateIn,
                ImportFullGateOut,
                ImportEmptyGateOut,
                ImportFullGateOutEndOfManage,
                ImportEmptyGateOutEndOfManage,
                ImportFullLoading,
                ImportEmptyLoading,
                ImportFullLoadingEndOfManage,
                ImportEmptyLoadingEndOfManage,
                ImportFullGateIn,
                ImportEmptyGateIn,

                VanSchedule,
                VanPositioningGateIn,
                VanPositioningDischargeing,
                VanPositioningGateOut,
                VanPositioningLoading,
                VanPositioningGateOutEndOfManage,
                VanPositioningLoadingEndOfManage,
                VanpoolStockContainer,
                ExportEmptyContainer,
                VanpoolStockContainerStatusChange,

                ExportSchedule,
                ExportFullGateOut,
                ExportEmptyGateOut,
                ExportFullGateIn,
                ExportEmptyGateIn,
                ExportFullLoadingEndOfManage,
                ExportEmptyLoadingEndOfManage,
                ExportFullOffDockLoading,
                ExportEmptyOffDockLoading,
                ExportFullOffDockLoadingEndOfManage,
                ExportEmptyOffDockLoadingEndOfManage,
                ExportFullGateOutEndOfManage,
                ExportEmptyGateOutEndOfManage,
                ExportFullOffdockDischarge,
                ExportEmptyOffdockDischarge,
                ExportFullOffdockGateIn,
                ExportEmptyOffdockGateIn,
            };
        }

        public static List<InventoryStatus> OutOfManages()
        {
            return new List<InventoryStatus>
            {
                ImportSchedule,
                ImportFullGateOutEndOfManage,
                ImportEmptyGateOutEndOfManage,
                ImportFullLoadingEndOfManage,
                ImportEmptyLoadingEndOfManage,
                ImportEmptyGateIn,
                VanSchedule,
                VanPositioningGateOutEndOfManage,
                VanPositioningLoadingEndOfManage,
                ExportSchedule,
                ExportFullLoadingEndOfManage,
                ExportEmptyLoadingEndOfManage,
                ExportFullOffDockLoadingEndOfManage,
                ExportEmptyOffDockLoadingEndOfManage,
                ExportFullGateOutEndOfManage,
                ExportEmptyGateOutEndOfManage,
            };
        }

        public static List<InventoryStatus> NextStatusList(string code)
        {
            var nextStatusList = new List<InventoryStatus>();
            if (code == ImportSchedule.Code)
            { //輸入予定
                nextStatusList.Add(ImportFullDischarge);
                nextStatusList.Add(ImportEmptyDischarge);
                nextStatusList.Add(ImportFullOffDockDischarge);
                nextStatusList.Add(ImportEmptyOffDockDischarge);
                nextStatusList.Add(ImportFullOffDockGateIn);
                nextStatusList.Add(ImportEmptyOffDockGateIn);
                nextStatusList.Add(ImportFullGateIn);
                nextStatusList.Add(ImportEmptyGateIn);
            }
            else if (
                code == ImportFullDischarge.Code ||
                code == ImportFullOffDockDischarge.Code ||
                code == ImportFullOffDockGateIn.Code ||
                code == ImportFullGateIn.Code
                )
            { //輸入搬入系(実入り) → 輸入搬出系（例外として輸出切り替え）
                nextStatusList.Add(ImportFullGateOut);
                nextStatusList.Add(ImportFullGateOutEndOfManage);
                nextStatusList.Add(ImportFullLoading);
                nextStatusList.Add(ImportFullLoadingEndOfManage);
                nextStatusList.Add(ExportFullGateIn);
                nextStatusList.Add(ExportFullOffdockDischarge);
                nextStatusList.Add(ExportFullOffdockGateIn);
            }
            else if (
                code == ImportEmptyDischarge.Code ||
                code == ImportEmptyOffDockDischarge.Code ||
                code == ImportEmptyOffDockGateIn.Code ||
                code == ImportEmptyGateIn.Code
                )
            { //輸入搬入系(空) → 輸入搬出系（例外として在庫切り替え、輸出へ切り替える場合は一度在庫を経由する）
                nextStatusList.Add(ImportEmptyGateOut);
                nextStatusList.Add(ImportEmptyGateOutEndOfManage);
                nextStatusList.Add(ImportEmptyLoading);
                nextStatusList.Add(ImportEmptyLoadingEndOfManage);
                nextStatusList.Add(VanpoolStockContainer);
            }
            else if (
                code == ImportFullGateOut.Code ||
                code == ImportEmptyGateOut.Code ||
                code == ImportFullLoading.Code ||
                code == ImportEmptyLoading.Code
                )
            { //輸入搬出系(管理継続) → 空バン返却または輸入搬入系
                nextStatusList.Add(ImportFullGateIn);
                nextStatusList.Add(ImportEmptyGateIn);
                nextStatusList.Add(ImportFullGateOutEndOfManage);
            }
            else if (
                code == VanSchedule.Code
                )
            { //空バン予定 → 空バン搬入
                nextStatusList.Add(VanPositioningGateIn);
                nextStatusList.Add(VanPositioningDischargeing);
            }
            else if (
                code == VanPositioningGateIn.Code ||
                code == VanPositioningDischargeing.Code
                )
            { //空バン搬入系 → 通常在庫、または空搬出
                nextStatusList.Add(VanPositioningGateOut);
                nextStatusList.Add(VanPositioningLoading);
                nextStatusList.Add(VanPositioningGateOutEndOfManage);
                nextStatusList.Add(VanPositioningLoadingEndOfManage);
                nextStatusList.Add(VanpoolStockContainer);
            }
            else if (
                code == VanPositioningGateOut.Code ||
                code == VanPositioningLoading.Code
                )
            { //通常空バン（ピックアップ系は含まない）搬出系(管理継続) → 空バン搬入
                nextStatusList.Add(VanPositioningGateIn);
                nextStatusList.Add(VanPositioningDischargeing);
                nextStatusList.Add(VanpoolStockContainer);
            }
            else if (
                code == VanpoolStockContainer.Code ||
                code == ExportEmptyContainer.Code ||
                code == VanpoolStockContainerStatusChange.Code
                )
            { //在庫ステータス変更
                nextStatusList.Add(VanpoolStockContainer);
                nextStatusList.Add(ExportEmptyContainer);
                nextStatusList.Add(VanpoolStockContainerStatusChange);
                //自身は除外
                nextStatusList.RemoveAll(x => x.Code == code);
            }
            else if (
                code == ExportSchedule.Code
                )
            { //輸出予定
                nextStatusList.Add(ExportFullGateIn);
                nextStatusList.Add(ExportEmptyGateIn);
                nextStatusList.Add(ExportFullOffdockDischarge);
                nextStatusList.Add(ExportEmptyOffdockDischarge);
                nextStatusList.Add(ExportFullOffdockGateIn);
                nextStatusList.Add(ExportEmptyOffdockGateIn);
            }
            else if (
                code == ExportFullGateIn.Code ||
                code == ExportFullOffdockDischarge.Code ||
                code == ExportFullOffdockGateIn.Code
                )
            { //輸出搬入系(実入り) → 輸出搬出
                nextStatusList.Add(ExportFullGateOut);
                nextStatusList.Add(ExportFullLoadingEndOfManage);
                nextStatusList.Add(ExportFullOffDockLoading);
                nextStatusList.Add(ExportFullOffDockLoadingEndOfManage);
                nextStatusList.Add(ExportFullGateOutEndOfManage);
            }
            else if (
                code == ExportEmptyGateIn.Code ||
                code == ExportEmptyOffdockDischarge.Code ||
                code == ExportEmptyOffdockGateIn.Code
                )
            { //輸出搬入系(空) → 輸出搬出（または通常在庫にキャンセル）
                nextStatusList.Add(ExportEmptyGateOut);
                nextStatusList.Add(ExportEmptyLoadingEndOfManage);
                nextStatusList.Add(ExportEmptyOffDockLoading);
                nextStatusList.Add(ExportEmptyOffDockLoadingEndOfManage);
                nextStatusList.Add(ExportEmptyGateOutEndOfManage);

                nextStatusList.Add(VanpoolStockContainer);
            }
            else if (
                code == ExportFullGateOut.Code ||
                code == ExportFullOffDockLoading.Code
                )
            { //輸出搬出系(実入り) → 輸出搬入
                nextStatusList.Add(ExportFullGateIn);
            }
            else if (
                code == ExportEmptyGateOut.Code ||
                code == ExportEmptyOffDockLoading.Code
                )
            { //輸出搬出系(空) → 輸出搬入(空のまま、又はバンニング後)
                nextStatusList.Add(ExportFullGateIn);
                nextStatusList.Add(ExportEmptyGateIn);
            }
            else if (
                code == ImportFullGateOutEndOfManage.Code ||
                code == ImportEmptyGateOutEndOfManage.Code ||
                code == ImportFullLoadingEndOfManage.Code ||
                code == ImportEmptyLoadingEndOfManage.Code ||
                code == VanPositioningGateOutEndOfManage.Code ||
                code == VanPositioningLoadingEndOfManage.Code ||
                code == ExportFullLoadingEndOfManage.Code ||
                code == ExportEmptyLoadingEndOfManage.Code ||
                code == ExportFullOffDockLoadingEndOfManage.Code ||
                code == ExportEmptyOffDockLoadingEndOfManage.Code ||
                code == ExportFullGateOutEndOfManage.Code ||
                code == ExportEmptyGateOutEndOfManage.Code
                )
            { //管理切れ
                //何もなし
                nextStatusList.Add(ExportFullGateIn);
            }

            return nextStatusList;
        }

        public static List<string> OutOfManageCodeList()
        {
            var codeList = Items().FindAll(x => IsOutOfManage(x)).ConvertAll(x => x.Code).ToList();

            return codeList;
        }

        public static List<string> ManageCodeList()
        {
            var codeList = Items().FindAll(x => IsManage(x.Code)).ConvertAll(x => x.Code).ToList();

            return codeList;
        }

        public static List<string> ImportInYardCodeList()
        {
            var codeList = Items().FindAll(x => IsImportInYard(x.Code)).ConvertAll(x => x.Code).ToList();

            return codeList;
        }

        public static List<string> ExportInYardCodeList()
        {
            var codeList = Items().FindAll(x => IsExportInYard(x.Code)).ConvertAll(x => x.Code).ToList();

            return codeList;
        }

        public static List<string> EmptyInYardCodeList()
        {
            var codeList = Items().FindAll(x => IsEmptyInYard(x.Code)).ConvertAll(x => x.Code).ToList();

            return codeList;
        }

        public static InventoryStatus Parse(string code)
        {
            return Items().Single(inventoryStatus => inventoryStatus.Code == code);
        }

        public static bool TryParse(string code, [NotNullWhen(true)] out InventoryStatus? inventoryStatus)
        {
            inventoryStatus = null;
            try
            {
                inventoryStatus = Parse(code);
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }

        public static bool IsOutOfManage(InventoryStatus inventoryStatus)
        {
            return OutOfManages().Contains(inventoryStatus);
        }

        public static bool IsOutOfManage(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            return IsOutOfManage(inventoryStatus);
        }

        public static bool IsManage(string code)
        {
            return !IsOutOfManage(code);
        }

        public static bool IsImport(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ImportSchedule) ||
                (inventoryStatus == InventoryStatus.ImportFullDischarge) ||
                (inventoryStatus == InventoryStatus.ImportEmptyDischarge) ||
                (inventoryStatus == InventoryStatus.ImportFullOffDockDischarge) ||
                (inventoryStatus == InventoryStatus.ImportEmptyOffDockDischarge) ||
                (inventoryStatus == InventoryStatus.ImportFullOffDockGateIn) ||
                (inventoryStatus == InventoryStatus.ImportEmptyOffDockGateIn) ||
                (inventoryStatus == InventoryStatus.ImportFullGateOut) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateOut) ||
                (inventoryStatus == InventoryStatus.ImportFullGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportFullLoading) ||
                (inventoryStatus == InventoryStatus.ImportEmptyLoading) ||
                (inventoryStatus == InventoryStatus.ImportFullLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportEmptyLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportFullGateIn) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateIn)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsExport(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ExportEmptyContainer) ||
                (inventoryStatus == InventoryStatus.ExportSchedule) ||
                (inventoryStatus == InventoryStatus.ExportFullGateOut) ||
                (inventoryStatus == InventoryStatus.ExportEmptyGateOut) ||
                (inventoryStatus == InventoryStatus.ExportFullGateIn) ||
                (inventoryStatus == InventoryStatus.ExportEmptyGateIn) ||
                (inventoryStatus == InventoryStatus.ExportFullOffdockDischarge) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffdockDischarge) ||
                (inventoryStatus == InventoryStatus.ExportFullOffdockGateIn) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffdockGateIn) ||
                (inventoryStatus == InventoryStatus.ExportFullLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportEmptyLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportFullOffDockLoading) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffDockLoading) ||
                (inventoryStatus == InventoryStatus.ExportFullOffDockLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffDockLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportFullGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportEmptyGateOutEndOfManage)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsVanpool(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.VanSchedule) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateIn) ||
                (inventoryStatus == InventoryStatus.VanPositioningDischargeing) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateOut) ||
                (inventoryStatus == InventoryStatus.VanPositioningLoading) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.VanPositioningLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.VanpoolStockContainer) ||
                (inventoryStatus == InventoryStatus.ExportEmptyContainer) ||
                (inventoryStatus == InventoryStatus.VanpoolStockContainerStatusChange)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsEmptyInYard(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.VanpoolStockContainer) ||
                (inventoryStatus == InventoryStatus.ExportEmptyContainer) ||
                (inventoryStatus == InventoryStatus.VanpoolStockContainerStatusChange)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsEmpty(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.VanSchedule) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateIn) ||
                (inventoryStatus == InventoryStatus.VanPositioningDischargeing) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateOut) ||
                (inventoryStatus == InventoryStatus.VanPositioningLoading) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.VanPositioningLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.VanpoolStockContainer) ||
                (inventoryStatus == InventoryStatus.ExportEmptyContainer) ||
                (inventoryStatus == InventoryStatus.VanpoolStockContainerStatusChange)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsImportFullInYard(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ImportFullDischarge) ||
                (inventoryStatus == InventoryStatus.ImportFullOffDockDischarge) ||
                (inventoryStatus == InventoryStatus.ImportFullOffDockGateIn) ||
                (inventoryStatus == InventoryStatus.ImportFullGateIn)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsImportFullInShipperHand(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ImportFullGateOut) ||
                (inventoryStatus == InventoryStatus.ImportFullGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportFullLoading) ||
                (inventoryStatus == InventoryStatus.ImportFullLoadingEndOfManage)
                )
            { //管理切れは問わず、荷主の元に向けて搬出済みコンテナ
                return true;
            }
            return false;
        }

        public static bool IsImportEmptyInYard(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ImportEmptyDischarge) ||
                (inventoryStatus == InventoryStatus.ImportEmptyOffDockDischarge) ||
                (inventoryStatus == InventoryStatus.ImportEmptyOffDockGateIn) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateIn)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsImportInYard(string code)
        {
            return IsImportFullInYard(code) || IsImportEmptyInYard(code);
        }

        public static bool IsExportFullInYard(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ExportFullGateIn) ||
                (inventoryStatus == InventoryStatus.ExportFullOffdockDischarge) ||
                (inventoryStatus == InventoryStatus.ExportFullOffdockGateIn)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsExportPickInYard(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ExportEmptyContainer)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsExportEmptyInYard(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ExportEmptyGateIn) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffdockDischarge) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffdockGateIn)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsExportInYard(string code)
        {
            return IsExportFullInYard(code) || IsExportEmptyInYard(code);
        }

        public static bool IsVesselDischargeWork(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ImportFullDischarge) ||
                (inventoryStatus == InventoryStatus.ImportEmptyDischarge) ||
                (inventoryStatus == InventoryStatus.ImportFullOffDockDischarge) ||
                (inventoryStatus == InventoryStatus.ImportEmptyOffDockDischarge) ||
                (inventoryStatus == InventoryStatus.VanPositioningDischargeing) ||
                (inventoryStatus == InventoryStatus.ExportFullOffdockDischarge) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffdockDischarge)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsVesselLoadingWork(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ImportFullLoading) ||
                (inventoryStatus == InventoryStatus.ImportEmptyLoading) ||
                (inventoryStatus == InventoryStatus.ImportFullLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportEmptyLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.VanPositioningLoading) ||
                (inventoryStatus == InventoryStatus.VanPositioningLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportFullLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportEmptyLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportFullOffDockLoading) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffDockLoading) ||
                (inventoryStatus == InventoryStatus.ExportFullOffDockLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffDockLoadingEndOfManage)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsVesselWork(string code)
        {
            return IsVesselDischargeWork(code) || IsVesselLoadingWork(code);
        }

        public static bool IsGateInWork(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ImportFullOffDockGateIn) ||
                (inventoryStatus == InventoryStatus.ImportEmptyOffDockGateIn) ||
                (inventoryStatus == InventoryStatus.ImportFullGateIn) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateIn) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateIn) ||
                (inventoryStatus == InventoryStatus.ExportFullGateIn) ||
                (inventoryStatus == InventoryStatus.ExportEmptyGateIn) ||
                (inventoryStatus == InventoryStatus.ExportFullOffdockGateIn) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffdockGateIn)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsGateOutWork(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ImportFullGateOut) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateOut) ||
                (inventoryStatus == InventoryStatus.ImportFullGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateOut) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportFullGateOut) ||
                (inventoryStatus == InventoryStatus.ExportEmptyGateOut) ||
                (inventoryStatus == InventoryStatus.ExportFullGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportEmptyGateOutEndOfManage)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsGateWork(string code)
        {
            return IsGateInWork(code) || IsGateOutWork(code);
        }

        public static bool IsInYard(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ImportFullDischarge) ||
                (inventoryStatus == InventoryStatus.ImportEmptyDischarge) ||
                (inventoryStatus == InventoryStatus.ImportFullOffDockDischarge) ||
                (inventoryStatus == InventoryStatus.ImportEmptyOffDockDischarge) ||
                (inventoryStatus == InventoryStatus.ImportFullOffDockGateIn) ||
                (inventoryStatus == InventoryStatus.ImportEmptyOffDockGateIn) ||
                (inventoryStatus == InventoryStatus.ImportFullGateIn) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateIn) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateIn) ||
                (inventoryStatus == InventoryStatus.VanPositioningDischargeing) ||
                (inventoryStatus == InventoryStatus.ExportFullGateIn) ||
                (inventoryStatus == InventoryStatus.ExportEmptyGateIn) ||
                (inventoryStatus == InventoryStatus.ExportFullOffdockDischarge) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffdockDischarge) ||
                (inventoryStatus == InventoryStatus.ExportFullOffdockGateIn) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffdockGateIn)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsOutYard(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ImportFullGateOut) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateOut) ||
                (inventoryStatus == InventoryStatus.ImportFullGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportFullLoading) ||
                (inventoryStatus == InventoryStatus.ImportEmptyLoading) ||
                (inventoryStatus == InventoryStatus.ImportFullLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportEmptyLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateOut) ||
                (inventoryStatus == InventoryStatus.VanPositioningLoading) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.VanPositioningLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportFullGateOut) ||
                (inventoryStatus == InventoryStatus.ExportFullLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportEmptyLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportFullOffDockLoading) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffDockLoading) ||
                (inventoryStatus == InventoryStatus.ExportFullOffDockLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffDockLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportFullGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportEmptyGateOutEndOfManage)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsFull(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ImportFullDischarge) ||
                (inventoryStatus == InventoryStatus.ImportFullOffDockDischarge) ||
                (inventoryStatus == InventoryStatus.ImportFullOffDockGateIn) ||
                (inventoryStatus == InventoryStatus.ImportFullGateOut) ||
                (inventoryStatus == InventoryStatus.ImportFullGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportFullLoading) ||
                (inventoryStatus == InventoryStatus.ImportFullLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportFullGateIn) ||
                (inventoryStatus == InventoryStatus.ExportFullGateOut) ||
                (inventoryStatus == InventoryStatus.ExportFullGateIn) ||
                (inventoryStatus == InventoryStatus.ExportFullOffdockDischarge) ||
                (inventoryStatus == InventoryStatus.ExportFullOffdockGateIn) ||
                (inventoryStatus == InventoryStatus.ExportFullLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportFullOffDockLoading) ||
                (inventoryStatus == InventoryStatus.ExportFullOffDockLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportFullGateOutEndOfManage)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsEmptyWork(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ImportEmptyDischarge) ||
                (inventoryStatus == InventoryStatus.ImportEmptyOffDockDischarge) ||
                (inventoryStatus == InventoryStatus.ImportEmptyOffDockGateIn) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateOut) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportEmptyLoading) ||
                (inventoryStatus == InventoryStatus.ImportEmptyLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateIn) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateIn) ||
                (inventoryStatus == InventoryStatus.VanSchedule) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateIn) ||
                (inventoryStatus == InventoryStatus.VanPositioningDischargeing) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateOut) ||
                (inventoryStatus == InventoryStatus.VanPositioningLoading) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.VanPositioningLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.VanpoolStockContainer) ||
                (inventoryStatus == InventoryStatus.ExportEmptyContainer) ||
                (inventoryStatus == InventoryStatus.VanpoolStockContainerStatusChange) ||
                (inventoryStatus == InventoryStatus.ExportEmptyGateOut) ||
                (inventoryStatus == InventoryStatus.ExportEmptyGateIn) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffdockDischarge) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffdockGateIn) ||
                (inventoryStatus == InventoryStatus.ExportEmptyLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffDockLoading) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffDockLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportEmptyGateOutEndOfManage)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsOndock(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ImportFullDischarge) ||
                (inventoryStatus == InventoryStatus.ImportEmptyDischarge) ||
                (inventoryStatus == InventoryStatus.ImportFullGateOut) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateOut) ||
                (inventoryStatus == InventoryStatus.ImportFullGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportFullLoading) ||
                (inventoryStatus == InventoryStatus.ImportEmptyLoading) ||
                (inventoryStatus == InventoryStatus.ImportFullLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportEmptyLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportFullGateOut) ||
                (inventoryStatus == InventoryStatus.ExportEmptyGateOut) ||
                (inventoryStatus == InventoryStatus.ExportFullGateIn) ||
                (inventoryStatus == InventoryStatus.ExportEmptyGateIn) ||
                (inventoryStatus == InventoryStatus.ExportFullLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportEmptyLoadingEndOfManage)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsOffdock(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ImportFullOffDockGateIn) ||
                (inventoryStatus == InventoryStatus.ImportEmptyOffDockGateIn) ||
                (inventoryStatus == InventoryStatus.ExportFullOffdockGateIn) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffdockGateIn) ||
                (inventoryStatus == InventoryStatus.ExportFullGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportEmptyGateOutEndOfManage)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsInnerShip(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                return false;
            }
            if (
                (inventoryStatus == InventoryStatus.ImportFullOffDockDischarge) ||
                (inventoryStatus == InventoryStatus.ImportEmptyOffDockDischarge) ||
                (inventoryStatus == InventoryStatus.ImportFullLoading) ||
                (inventoryStatus == InventoryStatus.ImportEmptyLoading) ||
                (inventoryStatus == InventoryStatus.ImportFullLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportEmptyLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportFullOffdockDischarge) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffdockDischarge) ||
                (inventoryStatus == InventoryStatus.ExportFullOffDockLoading) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffDockLoading) ||
                (inventoryStatus == InventoryStatus.ExportFullOffDockLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportEmptyOffDockLoadingEndOfManage)
                )
            {
                return true;
            }
            return false;
        }

        public static string GetStatusGateOutToOutOfManage(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                //不明なコード
                return code;
            }

            //ヤード在庫のインベントリ―ステータスをゲートアウトにより管理切れにする

            if (IsExportPickInYard(code))
            { //空ピック予定
                return InventoryStatus.ExportEmptyGateOutEndOfManage.Code;
            }
            else if (IsEmptyInYard(code))
            { //空
                return InventoryStatus.VanPositioningGateOutEndOfManage.Code;
            }
            else if (IsImportFullInYard(code))
            { //輸入(実入り)
                return InventoryStatus.ImportFullGateOutEndOfManage.Code;
            }
            else if (IsImportEmptyInYard(code))
            { //輸入(空)
                return InventoryStatus.ImportEmptyGateOutEndOfManage.Code;
            }
            else if (IsExportFullInYard(code))
            { //輸出(実入り)
                return InventoryStatus.ExportFullGateOutEndOfManage.Code;
            }
            else if (IsExportEmptyInYard(code))
            { //輸出(空)
                return InventoryStatus.ExportEmptyGateOutEndOfManage.Code;
            }

            //不適切なコードなのでそのまま返す
            return code;
        }

        public static string GetStatusGateOutToManage(string code)
        {
            InventoryStatus inventoryStatus;
            if (!InventoryStatus.TryParse(code, out inventoryStatus))
            {
                //不明なコード
                return code;
            }

            //ヤード在庫のインベントリ―ステータスを管理内の場所へゲートアウトする

            if (IsExportPickInYard(code))
            { //空ピック予定
                return InventoryStatus.ExportEmptyGateOut.Code;
            }
            else if (IsEmptyInYard(code))
            { //空
                return InventoryStatus.VanPositioningGateOut.Code;
            }
            else if (IsImportFullInYard(code))
            { //輸入(実入り)
                return InventoryStatus.ImportFullGateOut.Code;
            }
            else if (IsImportEmptyInYard(code))
            { //輸入(空)
                return InventoryStatus.ImportEmptyGateOut.Code;
            }
            else if (IsExportFullInYard(code))
            { //輸出(実入り)
                return InventoryStatus.ExportFullGateOut.Code;
            }
            else if (IsExportEmptyInYard(code))
            { //輸出(空)
                return InventoryStatus.ExportEmptyGateOut.Code;
            }

            //不適切なコードなのでそのまま返す
            return code;
        }

        public static string GetStatusGateOut(string code, bool isManage)
        {
            return isManage ? GetStatusGateOutToManage(code) : GetStatusGateOutToOutOfManage(code);
        }

        public static string GetStatusGateOutForCustom(MstContainer mstContainer)
        {
            var code = mstContainer.InventoryStatus;

            //ヤード在庫のインベントリ―ステータスを税関搬出のステータスにする
            // ステータス無しの状態を避けるため実入りチェック等は行わない
            if (mstContainer.Bls.Count > 0)
            {
                return ImportFullGateOut.Code;
            }
            else
            {
                return ExportFullGateOut.Code;
            }
        }

        public static string GetStatusGateInWorkEnd(string operationCd, string fullEmpty)
        {
            //搬入系かチェック
            if (!operationCd.Substring(1, 1).Equals("I") && !operationCd.Equals("DS"))
            {
                return "";
            }

            if (operationCd.Equals("DS"))
            {
                return fullEmpty == "E" ? InventoryStatus.ImportEmptyDischarge.Code : InventoryStatus.ImportFullDischarge.Code;
            }
            else if (operationCd.Equals("II"))
            {
                return fullEmpty == "E" ? InventoryStatus.ImportEmptyOffDockGateIn.Code : InventoryStatus.ImportFullOffDockGateIn.Code;
            }
            else if (operationCd.Equals("EI"))
            {
                return fullEmpty == "E" ? InventoryStatus.ExportEmptyGateIn.Code : InventoryStatus.ExportFullGateIn.Code;
            }
            else if (operationCd.Equals("CI"))
            {
                return fullEmpty == "E" ? InventoryStatus.ImportEmptyGateIn.Code : InventoryStatus.ImportFullGateIn.Code;
            }
            else if (operationCd.Equals("VI"))
            {
                return InventoryStatus.ImportEmptyGateIn.Code;
            }
            else if (operationCd.Equals("PI"))
            {
                return InventoryStatus.VanPositioningGateIn.Code;
            }


            return "";
        }

        public static string GetOperationCode(string code)
        {
            if (IsVesselDischargeWork(code))
            {
                return "DS";
            }
            else if (IsVesselLoadingWork(code))
            {
                return "LD";
            }
            else if (IsGateInWork(code))
            {
                if (IsImport(code))
                {
                    return "II";
                }
                else if (IsExport(code))
                {
                    return "EI";
                }
                else if (IsEmpty(code))
                {
                    return "VI";
                }
            }
            else if (IsGateOutWork(code))
            {
                if (IsImport(code))
                {
                    return "IO";
                }
                else if (IsExport(code))
                {
                    return "EO";
                }
                else if (IsEmpty(code))
                {
                    return "VO";
                }
            }
            return "";
        }

        public static bool IsImportFull(string code)
        {
            InventoryStatus inventoryStatus;

            if (!InventoryStatus.TryParse(code, out inventoryStatus))
                return false;

            if (
                (inventoryStatus == InventoryStatus.ImportSchedule) ||
                (inventoryStatus == InventoryStatus.ImportFullDischarge) ||
                (inventoryStatus == InventoryStatus.ImportFullGateOut) ||
                (inventoryStatus == InventoryStatus.ImportFullGateOutEndOfManage)
                )
                return true;

            return false;
        }
    }
}
