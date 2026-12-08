using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MsExInvLinkage
{
    //[Table("MSM_COMMON_CHANGES")]
    internal class MsmCommonChange : DbTableBase
    {
        //[Key]
        //[Column("COMMON_DIV")]
        //[StringLength(8)]
        public string CommonDiv { get; set; }
        //[Key]
        //[Column("COMMON_CD")]
        //[StringLength(8)]
        public string CommonCd { get; set; }
        //[Column("VALUE1")]
        //[StringLength(50)]
        public string Value1 { get; set; }
        //[Column("VALUE2")]
        //[StringLength(50)]
        public string Value2 { get; set; }
        //[Column("VALUE3")]
        //[StringLength(50)]
        public string Value3 { get; set; }
        //[Column("VALUE4")]
        //[StringLength(50)]
        public string Value4 { get; set; }
        //[Column("VALUE5")]
        //[StringLength(50)]
        public string Value5 { get; set; }
        //[Column("DELETE_FLG")]
        public int? DeleteFlg { get; set; }
        //[Column("LAST_UPDATED_BY_CD")]
        //[StringLength(256)]
        public string LastUpdatedByCd { get; set; }
        //[Column("CREATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? CreateDt { get; set; }
        //[Column("UPDATE_DT", TypeName = "timestamp without time zone")]
        public DateTime? UpdateDt { get; set; }
    }


    internal static class MsmCommonChangeListExtension
    {
        public static string GetIsoCd(this List<MsmCommonChange> lst, string szCd, string tpCd, string hiCd)
        {
            //Value4（逆変換指定フラグ）が立っているものを優先
            var ret = lst.FindAll(c => c.Value1 == szCd && c.Value2 == tpCd && c.Value3 == hiCd && c.Value4 == "1").FirstOrDefault()?.CommonCd;
            if (ret == null)
                ret = lst.FindAll(c => c.Value1 == szCd && c.Value2 == tpCd && c.Value3 == hiCd).FirstOrDefault()?.CommonCd ?? "";
            return ret;
        }

        public static string GetChangePortCd(this List<MsmCommonChange> lst, string portCd)
        {
            return lst.FindAll(c => c.Value2 == portCd).FirstOrDefault()?.CommonCd ?? portCd;
        }
    }
}
