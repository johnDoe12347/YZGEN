namespace MS_WEB.Shared.Extensions
{
    public static class IntIEnumerableExtensions
    {
        public static List<string> ConvertToContainerSizes(this IEnumerable<int> selectedContainerSizes)
        {
            var sizes = new List<string>();

            if (selectedContainerSizes.Contains(20)) sizes.Add("20");
            if (selectedContainerSizes.Contains(40)) sizes.Add("40");

            return sizes;
        }

        public static List<string> ConvertToContainerTypes(this IEnumerable<int> selectedContainerTypes)
        {
            var types = new List<string>();

            if (selectedContainerTypes.Contains(1)) types.Add("D");
            if (selectedContainerTypes.Contains(2)) types.Add("O");
            if (selectedContainerTypes.Contains(3)) types.Add("F");
            if (selectedContainerTypes.Contains(4)) types.Add("R");
            if (selectedContainerTypes.Contains(5)) types.Add("T");

            return types;
        }

        public static (int Min, int Max) GetMinMax(this IEnumerable<int> collection)
        {
            int min = int.MaxValue;
            int max = int.MinValue;

            foreach (var item in collection.ToArray())
            {
                if (item < min)
                    min = item;

                if (item > max)
                    max = item;
            }

            return (min, max);
        }

        public static (int Min, int Max) GetMinMax(this IEnumerable<int?> collection)
        {
            int min = int.MaxValue;
            int max = int.MinValue;

            foreach (var item in collection.ToArray())
            {
                if (!item.HasValue)
                    continue;

                if (item < min)
                    min = item.Value;

                if (item > max)
                    max = item.Value;
            }

            return (min, max);
        }
    }
}
