using System.Text.RegularExpressions;

namespace MS_WEB.Shared
{
    /// <summary>
    /// ISO6346に基づいた海上コンテナの管理コード。一般的にはコンテナ番号と呼ばれる。
    /// </summary>
    public record Iso6346ContainerCode
    {
        private string _value = null!;
        public string Value
        {
            get => _value;
            init
            {
                if (!_format.IsMatch(value))
                    throw new ArgumentException("Invalid container code format.", nameof(value));
                _value = value;
            }
        }

        internal static int Length => 11;
        private static readonly Regex _format = new("^[A-Z]{4}[0-9]{7}$");
        internal string Prefix => OwnerCode + CategoryIdentifier;
        internal string Suffix => SerialNumber + CheckDigit;
        /// <summary>
        /// 所有者を表すコード
        /// </summary>
        internal string OwnerCode => Value[0..3];
        /// <summary>
        /// コンテナのカテゴリー区分を表す。コンテナのタイプコードとは異なる。ほとんどの場合はUになる
        /// </summary>
        internal string CategoryIdentifier => Value[3..4];
        /// <summary>
        /// 所有者によってつけられた独自の番号
        /// </summary>
        internal string SerialNumber => Value[4..^1];
        /// <summary>
        /// チェックディジットと呼ばれるエラー検知用の値
        /// </summary>
        internal string CheckDigit => Value[^1..^0];
        public override string ToString() => Value;

        public static Iso6346ContainerCode Default => new Iso6346ContainerCode("ZZZX0000000");

        public Iso6346ContainerCode(string value)
        {
            Value = value;
        }
    }
    
}
