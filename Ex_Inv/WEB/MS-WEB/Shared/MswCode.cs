namespace MS_WEB.Shared
{
    public static class MswCode
    {
        public static class DamageClearDiv
        {
            public static string GetName(int? div)
            {
                if (!div.HasValue) return "";

                if (div == 0) return "なし";
                if (div == 1) return "水洗い";
                if (div == 2) return "科学洗浄";
                if (div == 3) return "温水洗浄";
                if (div == 4) return "清掃";
                if (div == 5) return "洗浄不要";

                return "";
            }
        }

        public static class DamageRepairDiv
        {
            public static string GetName(int? div)
            {
                if (!div.HasValue) return "";

                if (div == 0) return "なし";
                if (div == 1) return "小修理";
                if (div == 2) return "大修理";
                if (div == 3) return "仮修理";
                if (div == 4) return "修理不要";

                return "";
            }
        }

        public static class DamageRepairCostDiv
        {
            public static string GetName(int? div)
            {
                if (!div.HasValue) return "";

                if (div == 0) return "なし";
                if (div == 1) return "荷主負担";
                if (div == 2) return "船社負担";
                if (div == 3) return "港運業者負担";

                return "";
            }
        }

        public static class NaccsType
        {
            public static readonly int CYO = 1;
            public static readonly int CYA = 2;
            public static readonly int IMI = 3;
        }
    }
}
