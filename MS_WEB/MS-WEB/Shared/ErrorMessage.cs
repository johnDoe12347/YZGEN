namespace MS_WEB.Shared
{
    public class ErrorMessage
    {
        public static readonly string _unexpectedException = "予期せぬ障害が発生しました。";

        //検索関連
        public static readonly string _searchPortScheduleNotFound = "検索条件と一致する本船がありませんでした。";

        public static readonly string _searchBlNotFound = "検索条件と一致するB/Lがありませんでした。";

        public static readonly string _searchBookingNotFound = "検索条件と一致するBookingがありませんでした。";

        public static readonly string _searchPermissionNotFound = "検索条件と一致する許可情報がありませんでした。";

        public static readonly string _searchContainerNotFound = "検索条件と一致するコンテナがありませんでした。";

        public static readonly string _searchContainerInfoHistNotFound = "検索条件と一致するコンテナの履歴情報がありませんでした。";


        //選択関連
        public static readonly string _portScheduleSelectionRequired = "[本船]を選択してください。";

        public static readonly string _blSelectionRequired = "B/Lを選択してください。";

        public static readonly string _containerSelectionRequired = "コンテナを選択してください。";

        public static readonly string _containerSelection30MaximunRequiredCount = "選択できるコンテナ数（最大30本）を超えています。";

        public static readonly string _containerSelection100MaximunRequiredCount = "選択できるコンテナ数（最大100本）を超えています。";

        public static readonly string _containerSelectionMultipleRequired = "コンテナを複数選択してください。";

        public static readonly string _notEditableMultipleData = "同時に複数編集することはできません。";

        public static readonly string _notEditableMultipleDataForBlSplit = "同時に複数BLを分割することはできません。";

        public static readonly string _multipleContainerSelectionRequired = "複数コンテナのB/Lを選択してください。";

        public static readonly string _singleContainerSelectionRequired = "選択できる[コンテナ]は 1 本です。";

        public static readonly string _singlePortScheduleSelectionRequired = "選択できる[本船] は 1 隻です。";

        public static readonly string _blSelectionOverMaximunRequiredCount = "選択できる船社数（最大20船社）を超えています。";

        public static readonly string _shippingCompanySelectionRequired = "船社を選択してください。";

        public static readonly string _vesselCdAndImpVoyageNoSelectionRequired = "[本船]と[輸入VOY]を選択してください。";

        public static readonly string _singleBlSelectionRequired = "選択できる[B/L]は 1 件です。";

        //入力関連
        public static readonly string _blNoInputRequired = "[B/L No.]を入力してください。";
        public static readonly string _containerNoInputRequired = "[コンテナ NO.]を入力してください。";
        public static readonly string _listNoInputRequired = "[List NO.]を入力してください。";
        public static readonly string _listNoProcessModeRequired = "実行したい処理  [ 検索 、登録 と 解除 ] を選択してください。";

        public static readonly string _bookingNoInputRequired = "[BOOKING NO.]を入力してください。";
        public static readonly string _deliveryNoInputRequired = "[引渡番号]を確認して下さい。";
        public static readonly string _placardNoInputRequired = "[プラカード番号]が入力されていません。";
    }
}
