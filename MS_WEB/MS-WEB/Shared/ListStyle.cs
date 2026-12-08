namespace MS_WEB.Shared
{
    public static class ListStyle
    {
        public static class Row
        {
            public static readonly string Selected = "background-color: #DCFFDC;";
            public static readonly string NotExitBookingContainerSelected = "background-color: #90EE90;";
        }

        public static class Column
        {
            public static readonly string Small = "width: 200px; max-width: 200px;";
            public static readonly string Medium = "width: 250px; max-width: 250px;";
            public static readonly string Large = "width: 400px; max-width: 400px;";
            public static readonly string SmallAuto = "width: 200px; max-width: auto;";
            public static readonly string MediumAuto = "width: 250px; max-width: auto;";
            public static readonly string LargeAuto = "width: 400px; max-width: auto;";
            public static readonly string Minimum = "padding: 6px;";
            public static readonly string Wide = "width: 530px; padding: 6px;";
            public static readonly string ExSmall = "width: 125px; max-width: 125px; padding: 6px;";
            public static readonly string ExSmallAuto = "width: 130px; max-width: 130px; padding: 6px;";
            public static readonly string ExLargeAuto = "width: 345px; max-width: auto;";
            public static readonly string SmallColumn = "width: 157px; max-width: 157px;";
            public static readonly string SmallColumnAuto = "width: 157px; max-width: auto;";
            public static readonly string MediumColumn = "width: 195px; max-width: 195px;";
            public static readonly string MediumColumnAuto = "width: 195px; max-width: auto;";
            public static readonly string LargeColumn = "width: 205px; max-width: 205px;";
            public static readonly string LargeColumnAuto = "width: 205px; max-width: auto;";
        }

        public static class Cell
        {
            public static readonly string CheckBox = "width: fit-content; margin: auto;";
            public static readonly string TextCenter = "text-align: center;";
            public static readonly string TextLeft = "text-align: left;";
            public static readonly string TextRight = "text-align: right;";
            public static readonly string TextNoWrap = "white-space: nowrap; overflow: auto; scrollbar-width: none;";
            public static readonly string PaddingRight = "padding-right: 25px;";
        }

        public static class Button
        {
            public static readonly string ActiveBtn = "color: #fff; background-color: #1b6ec2; border-color: #1861ac;";
            public static readonly string InctiveBtn = "color: #fff; background-color: #E9ECEF; border-color: #6c757d;";
        }

    }
}
