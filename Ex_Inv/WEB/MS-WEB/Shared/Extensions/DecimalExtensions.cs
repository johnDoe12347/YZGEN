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

            var minGrossWeight = 1m;
            if (grossWeight < minGrossWeight)
                return false;

            var maxGrossWeight = 999999m;
            if (grossWeight > maxGrossWeight)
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
    }
}
