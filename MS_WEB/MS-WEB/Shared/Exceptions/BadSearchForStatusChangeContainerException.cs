namespace MS_WEB.Shared.Exceptions
{
    public class BadSearchForStatusChangeContainerException : Exception
    {
        public BadSearchForStatusChangeContainerException() : base("コンテナ番号を入力、又は本船とVOYAGEを選択してください。")
        {
        }
    }
}
