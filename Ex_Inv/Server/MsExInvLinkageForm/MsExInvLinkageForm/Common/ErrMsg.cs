using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal class ErrMsg
    {
        //public enum enmErrNo
        //{
        //    enmSysemException = -1,
        //    enmSuccess = 0,
        //    enmNotExistCallSign,
        //    enmNotExistScac,
        //    enmNotExistIsoCode,
        //    enmNotExistPortSchedule,
        //    enmailRegistPortScheduleVesEdiImpVoy,
        //    enmFailRegistBlVesEdiImpVoy,
        //    enmFailRegistContainerMaster
        //}

        public const string SysemException = "システムエラーが発生しました(不明なエラー)";
        public const string NotExistCallSign = "コールサイン[{0}]の本船が登録されていません";
        public const string NotExistScac = "SCAC(NACCSコード)[{0}]の船社が登録されていません";
        public const string NotExistIsoCode = "ISOコード[{0}]の変換コード設定が定義されていません";
        public const string NotExistPortScheduleVoy = "本船[{0}]輸入航海次数[{1}]の入港予定が登録されていません";
        public const string NotExistPortScheduleDsVoy = "本船[{0}]揚VOY[{1}]の入港予定が登録されていません";
        public const string NotExistPortScheduleLdVoy = "本船[{0}]積VOY[{1}]の入港予定が登録されていません";
        public const string NotExistBooking = "Booking番号[{0}]の情報が登録されていません";
        public const string NotExistContainerInfo = "コンテナ[{0}]の情報が登録されていません";
        public const string NotExistContainerInfoId = "コンテナ[{0}]のID取得に失敗しました";
        public const string NotExistWorkScheduleId = "コンテナ[{0}]の作業予定ID取得に失敗しました";
        public const string FailRegistPortScheduleVesEdiImpVoy = "本船[{0}]船社別EDI輸入航海次数[{1}]の入港予定登録に失敗しました";
        public const string FailRegistBlVesEdiImpVoy = "B/L No.[{0}]の登録に失敗しました(本船[{1}]船社別EDI輸入航海次数[{2}])";
        public const string FailRegistContainerMaster = "コンテナNo.[{0}]のマスタ登録に失敗しました)";
        public const string FailNaccsTherminalMismatch = "ターミナルコードが不一致です。(フォルダ指定[{0}]ヘッダー情報[{1}])";
        public const string NotRegistFile = "一件もデータを読み込めませんでした。ファイルフォーマットが不正の可能性があります";
        public const string NotSetInventryStatus = "コンテナ[{0}]のインベントリステータスが設定できませんでした";
        public const string NotExistBl = "B/L No.[{0}]が登録されていません";
        public const string NotExistBlId = "コンテナNo.[{0}]に対するB/L情報が登録されていません";
        public const string NotExistBookingId = "コンテナNo.[{0}]に対するBooking情報が登録されていません";
        public const string NotClassifiedImportExportContainerNo = "コンテナ「{0}」の輸出入区分が不明です";
        public const string NotExistContainerNoNull = "Booking番号[{0}]のサイズ[{1}]タイプ[{2}]には空いている枠が無いためコンテナNo.[{3}]の作業実績取り込みに失敗しました";
        public const string FailDeleteOneOrLessContainerRecord = "作業実績が一件以下のコンテナは実績削除できません。";
        public const string NotDeleteContainerRecord = "コンテナNo.[{0}]の最新作業では無いので作業削除に失敗しました。";
        public const string NotExitWorkResultRecord = "データが見つかりません。(作業予定)。";
        public const string InvalidInventoryStatus = "インベントリステータスが不正です。";
        public const string NotExistPortScheduleEdiVoy = "本船[{0}]輸入航海次数[{1}]の入港予定が登録されていません";


        public const string ErrNo_SysemException = "-1";
        public const string ErrNo_NotExistCallSign = "1";
        public const string ErrNo_NotExistScac = "2";
        public const string ErrNo_NotExistIsoCode = "3";
        public const string ErrNo_NotExistPortScheduleVoy = "4";
        public const string ErrNo_NotExistPortScheduleDsVoy = "5";
        public const string ErrNo_NotExistPortScheduleLdVoy = "6";
        public const string ErrNo_NotExistBooking = "7";
        public const string ErrNo_NotExistContainerInfo = "8";
        public const string ErrNo_NotExistContainerInfoId = "9";
        public const string ErrNo_NotExistWorkScheduleId = "10";
        public const string ErrNo_FailRegistPortScheduleVesEdiImpVoy = "11";
        public const string ErrNo_FailRegistBlVesEdiImpVoy = "12";
        public const string ErrNo_FailRegistContainerMaster = "13";
        public const string ErrNo_FailNaccsTherminalMismatch = "14";
        public const string ErrNo_NotRegistFile = "15";
        public const string ErrNo_NotSetInventryStatus = "16";
        public const string ErrNo_NotExitBl = "17";
        public const string ErrNo_NotExitBlId = "18";
        public const string ErrNo_NotExistBookingId = "19";
        public const string ErrNo_NotClassifiedImportExportContainerNo = "20";
        public const string ErrNo_NotExistContainerNoNull = "21";
        public const string ErrNo_FailDeleteOneOrLessContainerRecord = "22";
        public const string ErrNo_NotDeleteContainerRecord = "23";
        public const string ErrNo_NotExitWorkResultRecord = "24";
        public const string ErrNo_InvalidInventoryStatus = "25";
        public const string ErrNo_NotExistPortScheduleEdiVoy = "26";
    }
}
