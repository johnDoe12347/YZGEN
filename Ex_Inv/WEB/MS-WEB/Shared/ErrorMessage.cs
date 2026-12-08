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
        public static readonly string _portScheduleSelectionRequired = "[本船]を選択してください。もしくは[Booking No.]を入力してください。";

        public static readonly string _blSelectionRequired = "B/Lを選択してください。";

        public static readonly string _containerSelectionRequired = "コンテナを選択してください。";

        public static readonly string _containerSelectionMultipleRequired = "コンテナを複数選択してください。";

        public static readonly string _notEditableMultipleData = "同時に複数編集することはできません。";

        public static readonly string _notEditableMultipleDataForBlSplit = "同時に複数BLを分割することはできません。";

        public static readonly string _multipleContainerSelectionRequired = "複数コンテナのB/Lを選択してください。";

        //入力関連
        public static readonly string _blNoInputRequired = "[B/L No.]を入力してください。";
    }
}
