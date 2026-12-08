using MS_WEB.Data;

namespace MS_WEB.Pages.MS187
{
    public class ShippingLineGroupDataForGridView
    {
        public int Id { get; set; }
        public string MainShippingLineCode { get; set; } = null!;
        public string SubShippingLineCode { get; set; } = null!;

        public ShippingLineGroupDataForGridView() { }

        public ShippingLineGroupDataForGridView(MsmShippingLineGroup msmShippingLineGroup, List<MsmShippingLine> msmShippingLines)
        {
            Id = msmShippingLineGroup.Id;
            MainShippingLineCode = msmShippingLineGroup.MainShippingLineCode;
            SubShippingLineCode = msmShippingLineGroup.SubShippingLineCode;
        }

        public ShippingLineGroupDataForGridView Clone()
        {
            return new ShippingLineGroupDataForGridView
            {
                Id = this.Id,
                MainShippingLineCode = this.MainShippingLineCode,
                SubShippingLineCode = this.SubShippingLineCode
            };
        }

        public MsmShippingLineGroup ConvertToMsmShippingLineGroup()
        {
            return new MsmShippingLineGroup
            {
                Id = this.Id,
                MainShippingLineCode = this.MainShippingLineCode,
                SubShippingLineCode = this.SubShippingLineCode
            };
        }
    }
}