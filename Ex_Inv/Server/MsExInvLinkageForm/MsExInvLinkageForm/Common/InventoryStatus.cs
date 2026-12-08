using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    public static class InventoryStatus
    {
        // 輸入
        public static string ImportSchedule = "IMRV";
        public static string ImportFullDischarge = "IFDS";
        public static string ImportEmptyDischarge = "IEDS";
        public static string ImportFullOffDockDischarge = "IFFD";
        public static string ImportEmptyOffDockDischarge = "IEFD";
        public static string ImportFullOffDockGateIn = "IFFI";
        public static string ImportEmptyOffDockGateIn = "IEFI";
        public static string ImportFullGateOut = "IFGO";
        public static string ImportEmptyGateOut = "IEGO";
        public static string ImportFullGateOutEndOfManage = "IFGE";
        public static string ImportEmptyGateOutEndOfManage = "IEGE";
        public static string ImportFullLoading = "IFLD";
        public static string ImportEmptyLoading = "IELD";
        public static string ImportFullLoadingEndOfManage = "IFLE";
        public static string ImportEmptyLoadingEndOfManage = "IELE";
        public static string ImportFullGateIn = "IFGI";
        public static string ImportEmptyGateIn = "IEGI";
        // 空バン
        public static string VanSchedule = "VPRV";
        public static string VanPositioningGateIn = "VPGI";
        public static string VanPositioningDischargeing = "VPDS";
        public static string VanPositioningGateOut = "VPGO";
        public static string VanPositioningLoading = "VPLD";
        public static string VanPositioningGateOutEndOfManage = "VPGE";
        public static string VanPositioningLoadingEndOfManage = "VPLE";
        public static string VanpoolStockContainer = "VPST";
        public static string ExportEmptyContainer = "EEVP";
        public static string VanpoolStockContainerStatusChange = "VPSC";
        // 輸出
        public static string ExportSchedule = "EXRV";
        public static string ExportFullGateOut = "EFGO";
        public static string ExportEmptyGateOut = "EEGO";
        public static string ExportFullGateIn = "EFGI";
        public static string ExportEmptyGateIn = "EEGI";
        public static string ExportFullLoadingEndOfManage = "EFLE";
        public static string ExportEmptyLoadingEndOfManage = "EELE";
        public static string ExportFullOffDockLoading = "EFFL";
        public static string ExportEmptyOffDockLoading = "EEFL";
        public static string ExportFullOffDockLoadingEndOfManage = "EFFE";
        public static string ExportEmptyOffDockLoadingEndOfManage = "EEFE";
        //public static InventoryStatus ExportFullOffDockGateOut="EFGO");// EFFO ?
        //public static InventoryStatus ExportEmptyOffDockGateOut="EEGO");// EEFO ?
        public static string ExportFullGateOutEndOfManage = "EFGE";
        public static string ExportEmptyGateOutEndOfManage = "EEGE";

        public static List<string> Items()
        {
            return new List<string>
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
                //ExportFullOffDockGateOut,
                //ExportEmptyOffDockGateOut,
                ExportFullGateOutEndOfManage,
                ExportEmptyGateOutEndOfManage,
            };
        }

        public static List<string> NextStatusList(string code)
        {
            var nextStatusList = new List<string>();
            if (code == ImportSchedule)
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
                code == ImportFullDischarge ||
                code == ImportFullOffDockDischarge ||
                code == ImportFullOffDockGateIn ||
                code == ImportFullGateIn
                )
            { //輸入搬入系(実入り) → 輸入搬出系（例外として輸出切り替え）
                nextStatusList.Add(ImportFullGateOut);
                nextStatusList.Add(ImportFullGateOutEndOfManage);
                nextStatusList.Add(ImportFullLoading);
                nextStatusList.Add(ImportFullLoadingEndOfManage);
                nextStatusList.Add(ExportFullGateIn);
            }
            else if (
                code == ImportEmptyDischarge ||
                code == ImportEmptyOffDockDischarge ||
                code == ImportEmptyOffDockGateIn ||
                code == ImportEmptyGateIn
                )
            { //輸入搬入系(空) → 輸入搬出系（例外として在庫切り替え、輸出へ切り替える場合は一度在庫を経由する）
                nextStatusList.Add(ImportEmptyGateOut);
                nextStatusList.Add(ImportEmptyGateOutEndOfManage);
                nextStatusList.Add(ImportEmptyLoading);
                nextStatusList.Add(ImportEmptyLoadingEndOfManage);
                nextStatusList.Add(VanpoolStockContainer);
            }
            else if (
                code == ImportFullGateOut ||
                code == ImportEmptyGateOut ||
                code == ImportFullLoading ||
                code == ImportEmptyLoading
                )
            { //輸入搬出系(管理継続) → 空バン返却または輸入搬入系
                nextStatusList.Add(ImportFullGateIn);
                nextStatusList.Add(ImportEmptyGateIn);
            }
            else if (
                code == VanSchedule
                )
            { //空バン予定 → 空バン搬入
                nextStatusList.Add(VanPositioningGateIn);
                nextStatusList.Add(VanPositioningDischargeing);
            }
            else if (
                code == VanPositioningGateIn ||
                code == VanPositioningDischargeing
                )
            { //空バン搬入系 → 通常在庫、または空搬出
                nextStatusList.Add(VanPositioningGateOut);
                nextStatusList.Add(VanPositioningLoading);
                nextStatusList.Add(VanPositioningGateOutEndOfManage);
                nextStatusList.Add(VanPositioningLoadingEndOfManage);
                nextStatusList.Add(VanpoolStockContainer);
            }
            else if (
                code == VanPositioningGateOut ||
                code == VanPositioningLoading
                )
            { //通常空バン（ピックアップ系は含まない）搬出系(管理継続) → 空バン搬入
                nextStatusList.Add(VanPositioningGateIn);
                nextStatusList.Add(VanPositioningDischargeing);
                nextStatusList.Add(VanpoolStockContainer);
            }
            else if (
                code == VanpoolStockContainer ||
                code == ExportEmptyContainer ||
                code == VanpoolStockContainerStatusChange
                )
            { //在庫ステータス変更
                nextStatusList.Add(VanpoolStockContainer);
                nextStatusList.Add(ExportEmptyContainer);
                nextStatusList.Add(VanpoolStockContainerStatusChange);
                //自身は除外
                nextStatusList.RemoveAll(x => x == code);
            }
            else if (
                code == ExportSchedule
                )
            { //輸出予定
                nextStatusList.Add(ExportFullGateIn);
                nextStatusList.Add(ExportEmptyGateIn);
            }
            else if (
                code == ExportFullGateIn
                )
            { //輸出搬入系(実入り) → 輸出搬出
                nextStatusList.Add(ExportFullGateOut);
                nextStatusList.Add(ExportFullLoadingEndOfManage);
                nextStatusList.Add(ExportFullOffDockLoading);
                nextStatusList.Add(ExportFullOffDockLoadingEndOfManage);
                nextStatusList.Add(ExportFullGateOutEndOfManage);
            }
            else if (
                code == ExportEmptyGateIn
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
                code == ExportFullGateOut ||
                code == ExportFullOffDockLoading
                )
            { //輸出搬出系(実入り) → 輸出搬入
                nextStatusList.Add(ExportFullGateIn);
            }
            else if (
                code == ExportEmptyGateOut ||
                code == ExportEmptyOffDockLoading
                )
            { //輸出搬出系(空) → 輸出搬入(空のまま、又はバンニング後)
                nextStatusList.Add(ExportFullGateIn);
                nextStatusList.Add(ExportEmptyGateIn);
            }
            else if (
                code == ImportFullGateOutEndOfManage ||
                code == ImportEmptyGateOutEndOfManage ||
                code == ImportFullLoadingEndOfManage ||
                code == ImportEmptyLoadingEndOfManage ||
                code == VanPositioningGateOutEndOfManage ||
                code == VanPositioningLoadingEndOfManage ||
                code == ExportFullLoadingEndOfManage ||
                code == ExportEmptyLoadingEndOfManage ||
                code == ExportFullOffDockLoadingEndOfManage ||
                code == ExportEmptyOffDockLoadingEndOfManage ||
                code == ExportFullGateOutEndOfManage ||
                code == ExportEmptyGateOutEndOfManage
                )
            { //管理切れ
              //何もなし
            }

            return nextStatusList;
        }

        public static List<string> OutOfManageCodeList()
        {
            var codeList = Items().FindAll(x => IsOutOfManage(x)).ConvertAll(x => x).ToList();

            return codeList;
        }

        public static List<string> ManageCodeList()
        {
            var codeList = Items().FindAll(x => IsManage(x)).ConvertAll(x => x).ToList();

            return codeList;
        }

        public static List<string> ImportInYardCodeList()
        {
            var codeList = Items().FindAll(x => IsImportInYard(x)).ConvertAll(x => x).ToList();

            return codeList;
        }

        public static List<string> ExportInYardCodeList()
        {
            var codeList = Items().FindAll(x => IsExportInYard(x)).ConvertAll(x => x).ToList();

            return codeList;
        }

        public static List<string> EmptyInYardCodeList()
        {
            var codeList = Items().FindAll(x => IsEmptyInYard(x)).ConvertAll(x => x).ToList();

            return codeList;
        }

        public static bool IsOutOfManage(string inventoryStatus)
        {
            if (
                (inventoryStatus == InventoryStatus.ImportSchedule) ||
                (inventoryStatus == InventoryStatus.ImportFullGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportFullLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportEmptyLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ImportEmptyGateIn) ||
                (inventoryStatus == InventoryStatus.VanSchedule) ||
                (inventoryStatus == InventoryStatus.VanPositioningGateOutEndOfManage) ||
                (inventoryStatus == InventoryStatus.VanPositioningLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportSchedule) ||
                (inventoryStatus == InventoryStatus.ExportFullLoadingEndOfManage) ||
                (inventoryStatus == InventoryStatus.ExportEmptyLoadingEndOfManage) ||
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

        public static bool Contains(string code)
        {
            return Items().Contains(code);
        }

        public static bool IsManage(string code)
        {
            return !IsOutOfManage(code);
        }

        public static bool IsImport(string code)
        {
            if (!InventoryStatus.Contains(code))
            {
                return false;
            }
            if (
                (code == InventoryStatus.ImportSchedule) ||
                (code == InventoryStatus.ImportFullDischarge) ||
                (code == InventoryStatus.ImportEmptyDischarge) ||
                (code == InventoryStatus.ImportFullOffDockDischarge) ||
                (code == InventoryStatus.ImportEmptyOffDockDischarge) ||
                (code == InventoryStatus.ImportFullOffDockGateIn) ||
                (code == InventoryStatus.ImportEmptyOffDockGateIn) ||
                (code == InventoryStatus.ImportFullGateOut) ||
                (code == InventoryStatus.ImportEmptyGateOut) ||
                (code == InventoryStatus.ImportFullGateOutEndOfManage) ||
                (code == InventoryStatus.ImportEmptyGateOutEndOfManage) ||
                (code == InventoryStatus.ImportFullLoading) ||
                (code == InventoryStatus.ImportEmptyLoading) ||
                (code == InventoryStatus.ImportFullLoadingEndOfManage) ||
                (code == InventoryStatus.ImportEmptyLoadingEndOfManage) ||
                (code == InventoryStatus.ImportFullGateIn) ||
                (code == InventoryStatus.ImportEmptyGateIn)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsExport(string code)
        {
            if (!InventoryStatus.Contains(code))
            {
                return false;
            }
            if (
                (code == InventoryStatus.ExportEmptyContainer) ||
                (code == InventoryStatus.ExportSchedule) ||
                (code == InventoryStatus.ExportFullGateOut) ||
                (code == InventoryStatus.ExportEmptyGateOut) ||
                (code == InventoryStatus.ExportFullGateIn) ||
                (code == InventoryStatus.ExportEmptyGateIn) ||
                (code == InventoryStatus.ExportFullLoadingEndOfManage) ||
                (code == InventoryStatus.ExportEmptyLoadingEndOfManage) ||
                (code == InventoryStatus.ExportFullOffDockLoading) ||
                (code == InventoryStatus.ExportEmptyOffDockLoading) ||
                (code == InventoryStatus.ExportFullOffDockLoadingEndOfManage) ||
                (code == InventoryStatus.ExportEmptyOffDockLoadingEndOfManage) ||
                (code == InventoryStatus.ExportFullGateOutEndOfManage) ||
                (code == InventoryStatus.ExportEmptyGateOutEndOfManage)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsEmptyInYard(string code)
        {
            if (!InventoryStatus.Contains(code))
            {
                return false;
            }
            if (
                (code == InventoryStatus.VanpoolStockContainer) ||
                (code == InventoryStatus.ExportEmptyContainer) ||
                (code == InventoryStatus.VanpoolStockContainerStatusChange)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsEmpty(string code)
        {
            if (!InventoryStatus.Contains(code))
            {
                return false;
            }
            if (
                (code == InventoryStatus.VanSchedule) ||
                (code == InventoryStatus.VanPositioningGateIn) ||
                (code == InventoryStatus.VanPositioningDischargeing) ||
                (code == InventoryStatus.VanPositioningGateOut) ||
                (code == InventoryStatus.VanPositioningLoading) ||
                (code == InventoryStatus.VanPositioningGateOutEndOfManage) ||
                (code == InventoryStatus.VanPositioningLoadingEndOfManage) ||
                (code == InventoryStatus.VanpoolStockContainer) ||
                (code == InventoryStatus.ExportEmptyContainer) ||
                (code == InventoryStatus.VanpoolStockContainerStatusChange)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsImportFullInYard(string code)
        {
            if (!InventoryStatus.Contains(code))
            {
                return false;
            }
            if (
                (code == InventoryStatus.ImportFullDischarge) ||
                (code == InventoryStatus.ImportFullOffDockDischarge) ||
                (code == InventoryStatus.ImportFullOffDockGateIn) ||
                (code == InventoryStatus.ImportFullGateIn)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsImportFullInShipperHand(string code)
        {
            if (!InventoryStatus.Contains(code))
            {
                return false;
            }
            if (
                (code == InventoryStatus.ImportFullGateOut) ||
                (code == InventoryStatus.ImportFullGateOutEndOfManage) ||
                (code == InventoryStatus.ImportFullLoading) ||
                (code == InventoryStatus.ImportFullLoadingEndOfManage)
                )
            { //管理切れは問わず、荷主の元に向けて搬出済みコンテナ
                return true;
            }
            return false;
        }

        public static bool IsImportEmptyInYard(string code)
        {
            if (!InventoryStatus.Contains(code))
            {
                return false;
            }
            if (
                (code == InventoryStatus.ImportEmptyDischarge) ||
                (code == InventoryStatus.ImportEmptyOffDockDischarge) ||
                (code == InventoryStatus.ImportEmptyOffDockGateIn) ||
                (code == InventoryStatus.ImportEmptyGateIn)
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
            if (!InventoryStatus.Contains(code))
            {
                return false;
            }
            if (
                (code == InventoryStatus.ExportFullGateIn)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsExportPickInYard(string code)
        {
            if (!InventoryStatus.Contains(code))
            {
                return false;
            }
            if (
                (code == InventoryStatus.ExportEmptyContainer)
                )
            {
                return true;
            }
            return false;
        }

        public static bool IsExportEmptyInYard(string code)
        {
            if (!InventoryStatus.Contains(code))
            {
                return false;
            }
            if (
                (code == InventoryStatus.ExportEmptyGateIn)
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

        public static string GetStatusGateOutToOutOfManage(string code)
        {
            if (!InventoryStatus.Contains(code))
            {
                //不明なコード
                return code;
            }

            //ヤード在庫のインベントリ―ステータスをゲートアウトにより管理切れにする

            if (IsExportPickInYard(code))
            { //空ピック予定
                return InventoryStatus.ExportEmptyGateOutEndOfManage;
            }
            else if (IsEmptyInYard(code))
            { //空
                return InventoryStatus.VanPositioningGateOutEndOfManage;
            }
            else if (IsImportFullInYard(code))
            { //輸入(実入り)
                return InventoryStatus.ImportFullGateOutEndOfManage;
            }
            else if (IsImportEmptyInYard(code))
            { //輸入(空)
                return InventoryStatus.ImportEmptyGateOutEndOfManage;
            }
            else if (IsExportFullInYard(code))
            { //輸出(実入り)
                return InventoryStatus.ExportFullGateOutEndOfManage;
            }
            else if (IsExportEmptyInYard(code))
            { //輸出(空)
                return InventoryStatus.ExportEmptyGateOutEndOfManage;
            }

            //不適切なコードなのでそのまま返す
            return code;
        }

        public static string GetStatusGateOutToManage(string code)
        {
            if (!InventoryStatus.Contains(code))
            {
                //不明なコード
                return code;
            }

            //ヤード在庫のインベントリ―ステータスを管理内の場所へゲートアウトする

            if (IsExportPickInYard(code))
            { //空ピック予定
                return InventoryStatus.ExportEmptyGateOut;
            }
            else if (IsEmptyInYard(code))
            { //空
                return InventoryStatus.VanPositioningGateOut;
            }
            else if (IsImportFullInYard(code))
            { //輸入(実入り)
                return InventoryStatus.ImportFullGateOut;
            }
            else if (IsImportEmptyInYard(code))
            { //輸入(空)
                return InventoryStatus.ImportEmptyGateOut;
            }
            else if (IsExportFullInYard(code))
            { //輸出(実入り)
                return InventoryStatus.ExportFullGateOut;
            }
            else if (IsExportEmptyInYard(code))
            { //輸出(空)
                return InventoryStatus.ExportEmptyGateOut;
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
            if (mstContainer.BlId > 0)
            {
                return ImportFullGateOut;
            }
            else
            {
                return ExportFullGateOut;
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
                return fullEmpty == "E" ? InventoryStatus.ImportEmptyDischarge : InventoryStatus.ImportFullDischarge;
            }
            else if (operationCd.Equals("II"))
            {
                return fullEmpty == "E" ? InventoryStatus.ImportEmptyOffDockGateIn : InventoryStatus.ImportFullOffDockGateIn;
            }
            else if (operationCd.Equals("EI"))
            {
                return fullEmpty == "E" ? InventoryStatus.ExportEmptyGateIn : InventoryStatus.ExportFullGateIn;
            }
            else if (operationCd.Equals("CI"))
            {
                return fullEmpty == "E" ? InventoryStatus.ImportEmptyGateIn : InventoryStatus.ImportFullGateIn;
            }
            else if (operationCd.Equals("VI"))
            {
                return InventoryStatus.ImportEmptyGateIn;
            }
            else if (operationCd.Equals("PI"))
            {
                return InventoryStatus.VanPositioningGateIn;
            }


            return "";
        }

        public static string GetStatusGateOutWorkEnd(string operationCd, string fullEmpty)
        {
            //搬入系かチェック
            if (!operationCd.Substring(1, 1).Equals("O") && !operationCd.Equals("LD"))
            {
                return "";
            }

            if (operationCd.Equals("LD"))
            {
                return fullEmpty == "E" ? InventoryStatus.ExportEmptyLoadingEndOfManage : InventoryStatus.ExportFullLoadingEndOfManage;
            }
            else if (operationCd.Equals("IO"))
            {
                return fullEmpty == "E" ? InventoryStatus.ImportEmptyGateOutEndOfManage : InventoryStatus.ImportFullGateOutEndOfManage;
            }
            else if (operationCd.Equals("EO"))
            {
                return fullEmpty == "E" ? InventoryStatus.ExportEmptyGateOutEndOfManage : InventoryStatus.ExportFullGateOutEndOfManage;
            }
            else if (operationCd.Equals("CO"))
            {
                return fullEmpty == "E" ? InventoryStatus.ImportEmptyGateOut : InventoryStatus.ImportFullGateOut;
            }
            else if (operationCd.Equals("VO"))
            {
                return InventoryStatus.ExportEmptyGateOut;
            }
            else if (operationCd.Equals("PO"))
            {
                return InventoryStatus.VanPositioningGateOut;
            }

            return "";
        }

        public static bool TryParse(string code, out string inventoryStatus)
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

        public static string Parse(string code)
        {
            return Items().SingleOrDefault(inventoryStatus => inventoryStatus == code);
        }
    }
}
