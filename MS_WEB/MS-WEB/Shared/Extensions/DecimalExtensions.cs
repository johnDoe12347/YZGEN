using System;

namespace MS_WEB.Shared.Extensions
{
    public static class DecimalExtensions
    {
        public static bool MatchesCargoWeightFormat(this decimal? cargoWeight)
        {
            if (!cargoWeight.HasValue)
                return true;

            var minCargoWeight = 0;

            if (cargoWeight < minCargoWeight)
                return false;

            var maxCargoWeight = 999999;

            if (cargoWeight > maxCargoWeight)
                return false;

            if ((int)cargoWeight != cargoWeight)
                return false;

            return true;
        }

        public static bool MatchesCargoWeight(this decimal? cargoWeight)
        {
            if (!cargoWeight.HasValue)
                return false;

            var minCargoWeight = 0M;
            if (cargoWeight < minCargoWeight)
                return false;

            var maxCargoWeight = 999999.999M;
            if (cargoWeight > maxCargoWeight)
                return false;

            return true;
        }

        public static bool MatchesVanWeightLength(this decimal? vanWeight)
        {
            if (!vanWeight.HasValue)
                return true;

            var divider = 0.001M;

            if (vanWeight % divider != 0)
                return false;

            var minWeight = 0.001M;

            if (vanWeight < minWeight)
                return false;

            var maxWeight = 999999.999M;

            if (vanWeight > maxWeight)
                return false;

            return true;
        }

        public static bool MatchesVanVolumeLength(this decimal? vanVolume)
        {
            if (!vanVolume.HasValue)
                return true;

            var divider = 0.001M;

            if (vanVolume % divider != 0)
                return false;

            var minVolume = 0.001M;

            if (vanVolume < minVolume)
                return false;

            var maxVolume = 999999.999M;

            if (vanVolume > maxVolume)
                return false;

            return true;
        }

        public static bool MatchesAclWeightLength(this decimal? vanWeight)
        {
            if (!vanWeight.HasValue)
                return true;

            var divider = 0.001M;

            if (vanWeight % divider != 0)
                return false;

            var minWeight = 0.001M;

            if (vanWeight < minWeight)
                return false;

            var maxWeight = 999999.999M;

            if (vanWeight > maxWeight)
                return false;

            return true;
        }

        public static bool MatchesAclVolumeLength(this decimal? vanVolume)
        {
            if (!vanVolume.HasValue)
                return true;

            var divider = 0.001M;

            if (vanVolume % divider != 0)
                return false;

            var minVolume = 0.001M;

            if (vanVolume < minVolume)
                return false;

            var maxVolume = 999999.999M;

            if (vanVolume > maxVolume)
                return false;

            return true;
        }

        public static bool MatchesGrossWeightFormat(this decimal? grossWeight)
        {
            if (!grossWeight.HasValue)
                return true;

            var minGrossWeight = 0m;
            var maxGrossWeight = 99999.999m;

            if (grossWeight < minGrossWeight || grossWeight > maxGrossWeight)
                return false;

            var parts = grossWeight.Value.ToString().Split('.');

            if (parts[0].Length > 5)
                return false;

            if (parts.Length > 1 && parts[1].Length > 3)
                return false;

            return true;
        }

        public static bool MatchesGrossWeightFormatForMS129Inspection(this decimal? grossWeight)
        {
            if (!grossWeight.HasValue)
                return false;

            var minGrossWeight = 1m;
            if (grossWeight < minGrossWeight)
                return false;

            var maxGrossWeight = 999999m;
            if (grossWeight > maxGrossWeight)
                return false;

            return true;
        }

        public static bool MatchesMeasurementFormat(this decimal? measurement)
        {
            if (!measurement.HasValue)
                return true;

            var minMeasurement = 0m;

            if (measurement < minMeasurement)
                return false;

            var maxMeasurement = 99999m;

            if (measurement > maxMeasurement)
                return false;

            return true;
        }

        public static bool MatchesMeasurement(this decimal? measurement)
        {
            if (!measurement.HasValue)
                return false;

            var minMeasurement = 0m;
            if (measurement < minMeasurement)
                return false;

            var maxMeasurement = 999999.999M;
            if (measurement > maxMeasurement)
                return false;

            return true;
        }

        public static bool MatchesRequiredMeasurementFormat(this decimal? measurement)
        {
            if (!measurement.HasValue)
                return false;

            return measurement.Value.IsWithinValidMeasurementRange();
        }

        public static bool MatchesOptionalMeasurementFormat(this decimal? measurement)
        {
            if (!measurement.HasValue)
                return true;

            return measurement.Value.IsWithinValidMeasurementRange();
        }

        public static bool IsWithinValidMeasurementRange(this decimal value)
        {
            var minValue = 1m;
            var maxValue = 99999m;
            return minValue <= value && value <= maxValue;
        }

        public static bool MatchesVesselLengthFormat(this decimal? length)
        {
            if (!length.HasValue)
                return false;

            var minVesselLength = 1;

            if (length < minVesselLength)
                return false;

            var maxVesselLength = 99999;

            if (length > maxVesselLength)
                return false;

            return true;
        }

        public static bool MatchesBowToBridgeFormat(this decimal? bowToBridge)
        {
            if (!bowToBridge.HasValue)
                return false;

            var minBowToBridge = 1;

            if (bowToBridge < minBowToBridge)
                return false;

            var maxBowToBridge = 999999999;

            if (bowToBridge > maxBowToBridge)
                return false;

            return true;
        }

        public static bool MatchesGrossWeightAndMeasurementFormat(this decimal? grossWeight)
        {
            if (!grossWeight.HasValue)
                return true;

            var minGrossWeight = 0.001m;
            var maxGrossWeight = 999999.999m;

            if (grossWeight < minGrossWeight || grossWeight > maxGrossWeight)
                return false;

            var parts = grossWeight.Value.ToString().Split('.');

            if (parts[0].Length > 6)
                return false;

            if (parts.Length > 1 && parts[1].Length > 3)
                return false;

            return true;
        }
    }
}
