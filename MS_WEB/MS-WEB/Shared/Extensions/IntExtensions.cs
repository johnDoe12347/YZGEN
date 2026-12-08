namespace MS_WEB.Shared.Extensions
{
    public static class IntExtensions
    {
        public static bool MatchesBitFormat(this int? bit)
        {
            if (!bit.HasValue)
                return true;

            var minBit = 1;

            if (bit < minBit)
                return false;

            var maxBit = 99;

            if (bit > maxBit)
                return false;

            return true;
        }

        public static bool MatchesOverTopFormat(this int? overTop)
        {
            if (!overTop.HasValue)
                return true;

            var minOverTop = 0;

            if (overTop < minOverTop)
                return false;

            var maxOverTop = 9999;

            if (overTop > maxOverTop)
                return false;

            return true;
        }


        public static bool MatchesOverWideLeftFormat(this int? overWideLeft)
        {
            if (!overWideLeft.HasValue)
                return true;

            var minOverWideLeft = 0;

            if (overWideLeft < minOverWideLeft)
                return false;

            var maxOverWideLeft = 9999;

            if (overWideLeft > maxOverWideLeft)
                return false;

            return true;
        }

        public static bool MatchesOverWideRightFormat(this int? overWideRight)
        {
            if (!overWideRight.HasValue)
                return true;

            var minOverWideRight = 0;

            if (overWideRight < minOverWideRight)
                return false;

            var maxOverWideRight = 9999;

            if (overWideRight > maxOverWideRight)
                return false;

            return true;
        }

        public static bool MatchesTonnageFormat(this int? tonnage)
        {
            if (!tonnage.HasValue)
                return true;

            var minTonnage = 1;

            if (tonnage < minTonnage)
                return false;

            var maxTonnage = 999999;

            if (tonnage > maxTonnage)
                return false;

            return true;
        }

        public static bool MatchesOverLengthFrontFormat(this int? overLengthFront)
        {
            if (!overLengthFront.HasValue)
                return true;

            var minOverLengthFront = 0;

            if (overLengthFront < minOverLengthFront)
                return false;

            var maxOverLengthFront = 9999;

            if (overLengthFront > maxOverLengthFront)
                return false;

            return true;
        }

        public static bool MatchesOverLengthAfterFormat(this int? overLengthAfter)
        {
            if (!overLengthAfter.HasValue)
                return true;

            var minOverLengthAfter = 0;

            if (overLengthAfter < minOverLengthAfter)
                return false;

            var maxOverLengthAfter = 9999;

            if (overLengthAfter > maxOverLengthAfter)
                return false;

            return true;
        }

        public static bool MatchesVanNumberLength(this int? vanNumber)
        {
            if (!vanNumber.HasValue)
                return true;

            var minVanNumber = 0;

            if (vanNumber < minVanNumber)
                return false;

            var maxVanNumber = 999999999;

            if (vanNumber > maxVanNumber)
                return false;

            return true;
        }

        public static bool MatchesAclNumberLength(this int? vanNumber)
        {
            if (!vanNumber.HasValue)
                return true;

            var minVanNumber = 0;

            if (vanNumber < minVanNumber)
                return false;

            var maxVanNumber = 999999999;

            if (vanNumber > maxVanNumber)
                return false;

            return true;
        }

        public static bool MatchesGrossWeightFormat(this int? grossWeight)
        {
            if (!grossWeight.HasValue)
                return true;

            int minGrossWeight = 1;

            if (grossWeight < minGrossWeight)
                return false;

            int maxGrossWeight = 99999;

            if (grossWeight > maxGrossWeight)
                return false;

            return true;
        }

        public static bool MatchesNumberOfFreetimeDaysFormat(this int? days)
        {
            if (!days.HasValue)
                return false;

            var minNumberOfDays = 0;

            if (days < minNumberOfDays)
                return false;

            var maxNumberOfDays = 999;

            if (days > maxNumberOfDays)
                return false;

            return true;
        }

        public static bool MatchesReeferTempFormat(this string? reeferTemp)
        {
            if (string.IsNullOrWhiteSpace(reeferTemp))
                return true;

            if (!(double.TryParse(reeferTemp, out double d) && !Double.IsNaN(d) && !Double.IsInfinity(d)))
                return false;

            double reeferTempAfterConvert = double.Parse(reeferTemp);

            double minReeferTemp = -99.9;

            if (reeferTempAfterConvert < minReeferTemp)
                return false;

            double maxReeferTemp = 99.9;

            if (reeferTempAfterConvert > maxReeferTemp)
                return false;

            return true;
        }

        public static bool MatchesCurrentReeferTempFormat(this string? reeferTemp)
        {
            if (string.IsNullOrWhiteSpace(reeferTemp))
                return true;

            if (!(double.TryParse(reeferTemp, out double d) && !Double.IsNaN(d) && !Double.IsInfinity(d)))
                return false;

            double reeferTempAfterConvert = double.Parse(reeferTemp);

            double minReeferTemp = -99.9;

            if (reeferTempAfterConvert < minReeferTemp)
                return false;

            double maxReeferTemp = 99.9;

            if (reeferTempAfterConvert > maxReeferTemp)
                return false;

            return true;
        }

        public static bool MatchesTireWeightFormat(this int? tireWeight)
        {
            if (!tireWeight.HasValue)
                return true;

            int minGrossWeight = 1;

            if (tireWeight < minGrossWeight)
                return false;

            int maxGrossWeight = 99999;

            if (tireWeight > maxGrossWeight)
                return false;

            return true;
        }

        public static bool MatchesRequiredCargoWeightFormat(this int? cargoWeight)
        {
            if (!cargoWeight.HasValue)
                return false;

            return cargoWeight.Value.IsWithinValidCargoWeightRange();
        }

        public static bool MatchesOptionalCargoWeightFormat(this int? cargoWeight)
        {
            if (!cargoWeight.HasValue)
                return true;

            return cargoWeight.Value.IsWithinValidCargoWeightRange();
        }

        public static bool IsWithinValidCargoWeightRange(this int value)
        {
            var minValue = 1;
            var maxValue = 999999;
            return minValue <= value && value <= maxValue;
        }

        public static bool IsWithinValidMeasurementRange(this int value)
        {
            var minValue = 1;
            var maxValue = 99999;
            return minValue <= value && value <= maxValue;
        }

        public static bool MatchesRequiredQuantityFormat(this int? quantity)
        {
            if (!quantity.HasValue)
                return false;

            return quantity.Value.IsWithinValidQuantityRange();
        }

        public static bool MatchesOptionalQuantityFormat(this int? quantity)
        {
            if (!quantity.HasValue)
                return true;

            return quantity.Value.IsWithinValidQuantityRange();
        }

        public static bool IsWithinValidQuantityRange(this int value)
        {
            var minValue = 0;
            var maxValue = 999999999;
            return minValue <= value && value <= maxValue;
        }

        public static bool MatchesScheduleCountFormat(this int? scheduleCount)
        {
            if (!scheduleCount.HasValue)
                return false;

            var minQuantity = 0;

            if (scheduleCount < minQuantity)
                return false;

            var maxQuantity = 99;

            if (scheduleCount > maxQuantity)
                return false;

            return true;
        }

        public static bool MatchesMaxGrossWeightFormat(this int? grossWeight)
        {
            if (!grossWeight.HasValue)
                return false;

            int minGrossWeight = 1;

            if (grossWeight < minGrossWeight)
                return false;

            int maxGrossWeight = 99999;

            if (grossWeight > maxGrossWeight)
                return false;

            return true;
        }

        public static bool MatchesMaxTireWeightFormat(this int? tireWeight)
        {
            if (!tireWeight.HasValue)
                return false;

            int minGrossWeight = 1;

            if (tireWeight < minGrossWeight)
                return false;

            int maxGrossWeight = 99999;

            if (tireWeight > maxGrossWeight)
                return false;

            return true;
        }

        public static bool MatchesPriceFormat(this int? price)
        {
            if (!price.HasValue)
                return false;

            int minPrice = 1;

            if (price < minPrice)
                return false;

            int maxGrossWeight = 999999;

            if (price > maxGrossWeight)
                return false;

            return true;
        }

        public static bool MatchApplicableLimitCountFormat(this int value)
        {
            if (value == 0)
                return false;

            return true;
        }

        public static bool MatchDaysFormat(this int value)
        {
            if (value == 0)
                return false;

            return true;
        }

        public static bool MatchApplicableLimitDaysFormat(this int value)
        {
            if (value == 0)
                return false;

            return true;
        }

        public static bool MatchCalculationPointTypeFormat(this int value)
        {
            if (value == 0)
                return false;

            return true;
        }

        public static bool MatchUnitPriceFormat(this int value)
        {
            if (value == 0)
                return false;

            return true;
        }

        public static bool MatchesVentOpenRateFormat(this int? VentOpenRate)
        {
            if (!VentOpenRate.HasValue)
                return true;

            double minVentOpenRate = 0;
            double maxVentOpenRate = 100;

            double ventOpenRateValue = VentOpenRate.Value;

            return ventOpenRateValue >= minVentOpenRate && ventOpenRateValue <= maxVentOpenRate;
        }

        public static bool MatchesMinMaxBitFormat(this int? bit, int min, int max)
        {
            if (!bit.HasValue)
                return true;

            if (bit < min)
                return false;

            if (bit > max)
                return false;

            return true;
        }

    }
}
