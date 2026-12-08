using Humanizer.Localisation;
using MS_WEB.Shared.DefaultValues;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace MS_WEB.Shared.Extensions
{
    public static class StringExtensions
    {
        public static bool IsAlphanumeric(this string str)
        {
            if (!Regex.IsMatch(str, @"^[A-Za-z0-9!#%&'()*+,-./:;<=>?\""@]+$"))
                return false;

            return true;
        }

        public static bool IsAlphanumericSpace(this string str)
        {
            if (!Regex.IsMatch(str, @"^[A-Za-z0-9!#%&'()*+,-./:;<=>?\""@ ]+$"))
                return false;

            return true;
        }

        public static bool MatchesVoyageNoFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 11;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesRemarksFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            var maxLength = 100;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesCarrierJpFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            var maxLength = 50;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesTransportationDestinationFormat(this string? str)
        {
            if (str == null)
                return true;

            var maxLength = 50;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesLastUpdatedByCdFormat(this string? str)
        {
            if (str == null)
                return false;

            var maxLength = 16;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        private static bool IsAlphanumericExceptSmallLetter(this string str)
        {
            if (!Regex.IsMatch(str, @"^[A-Z-0-9!#%&'()*+,-./:;<=>?\""@]+$"))
                return false;

            return true;
        }

        public static bool MatchesContainerNoFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            var maxLength = 14;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesCheckDigitFormat(this string? str)
        {
            var containerNo = new Iso6346ContainerCode(str);
            var checkDigit = CheckDigitCalculator.Calculate(containerNo);

            if (containerNo.CheckDigit != checkDigit.ToString())
                return false;

            return true;
        }

        public static bool MatchesBlNoFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 35;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesBookingNoFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 35;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesShipperNmFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            var maxLength = 50;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesShipperAddrFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            var maxLength = 175;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesConsigneeNmFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            var maxLength = 50;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesConsigneeAddrFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            var maxLength = 175;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesNotifyPartyAddrFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            var maxLength = 175;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesForwarderNmFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            var maxLength = 50;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesForwarderAddressFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            var maxLength = 100;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesNotifyPartyNmFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            var maxLength = 50;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesHsCdFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!IsAlphanumericExceptSmallLetter(str))
                return false;

            var maxLength = 10;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesCommodityNameEngFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            if (!IsAlphanumeric(str))
                return false;

            var maxLength = 100;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesMarkNoFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 10;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static string AddUnitTemp(this string? temp, int? reeferTemp)
        {
            if (!string.IsNullOrWhiteSpace(temp))
                temp = decimal.Parse(temp).ToString() + ".0";

            var unit = "";

            if (reeferTemp.HasValue)
                unit = reeferTemp.Equals(0) ? "℃" : "F";

            return temp + unit;
        }

        public static bool MatchesCommonAlphanumericFormat(this string? str, int maxLength, bool required = false)
        {
            if (required)
            {
                if (string.IsNullOrWhiteSpace(str))
                    return false;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(str))
                    return true;
            }

            if (!str.IsAlphanumeric())
                return false;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesCommonAlphanumericSpaceFormat(this string? str, int maxLength, bool required = false)
        {
            if (required)
            {
                if (string.IsNullOrWhiteSpace(str))
                    return false;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(str))
                    return true;
            }

            if (!str.IsAlphanumericSpace())
                return false;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesPermissionDoIdFormat(this string str)
        {

            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            var maxLength = 10;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesSealFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            var maxLength = 15;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesResealFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            var maxLength = 15;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesVesselCdFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            return true;
        }

        public static bool MatchesVesselNmEngFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumericSpace())
                return false;

            var maxLength = 50;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesVesselRnEngFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 20;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesCallSignFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 9;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesNationalityFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 20;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesVesselNmJpnFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            var maxLength = 50;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesGateRemarksFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            var maxLength = 80;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesMovementFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            var maxLength = 30;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesIcoltPermissionNoFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            var maxLength = 8;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesOltCombinedPermissionNoFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            var maxLength = 8;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesImoNoFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            return true;
        }

        public static bool MatchesAmountOfVentilationFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            var maxLength = 15;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesDamageSplitCdFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            var maxLength = 2;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchBlNoCdFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            var maxLength = 35;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchBlNoFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            var maxLength = 35;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesForwardingNoFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 35;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesSamplePermitNoFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            var maxLength = 8;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesShippingCdFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 5;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesShippingNmEngFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumericSpace())
                return false;

            var maxLength = 50;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesShippingNaccsCdFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 8;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesAdminAddressFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            var maxLength = 200;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesNmOfRepresentativeFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            var maxLength = 50;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesParentCompanyFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            var maxLength = 50;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesPortCdFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            var maxLength = 5;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesPortNmFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumericSpace())
                return false;

            var maxLength = 15;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesUnLocodeFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 5;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesCommonDivFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            var maxLength = 8;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesCommonCdFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            var maxLength = 8;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesDamagePartsContentsCdFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            return true;
        }

        public static bool MatchesDamagePartsContentsNmEngFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumericSpace())
                return false;

            var maxLength = 30;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesDamagePartsContentsNmJpnFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            var maxLength = 30;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesUnCdFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 4;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesImdgCdFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 3;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesImdgNmFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            var maxLength = 100;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesUnNmFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            var maxLength = 20;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesRouteCdFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            var maxLength = 10;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesRoutesNmFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            var maxLength = 20;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesOperatorCdFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 5;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesOperatorNmEngFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 50;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesOperatorNmJpnFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            var maxLength = 50;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesOperatorRnEngFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 20;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesHandOverSealFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return true;

            if (!str.IsAlphanumericExceptSmallLetter())
                return false;

            var maxLength = 15;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesContainerGroupListNoFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 20;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesDischargeListNoFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 11;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesLoadingListNoFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 11;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesColorCodeFormat([NotNullWhen(true)] this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            return Regex.IsMatch(str, @"^#[0-9A-Fa-f]{6}$|^#[0-9A-Fa-f]{3}$");
        }

        public static string OrDefaultTextColor(this string? textColor)
        {
            return textColor.MatchesColorCodeFormat() ? textColor : DefaultColor.TextColor;
        }

        public static string OrDefaultBackColor(this string? backColor)
        {
            return backColor.MatchesColorCodeFormat() ? backColor : DefaultColor.BackColor;
        }

        public static bool MatchesTerminalCdFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            var maxLength = 5;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesNotificationTypeFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            var maxLength = 10;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesSendingAddressFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            var maxLength = 256;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesSendingMessageFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            var maxLength = 256;
            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesCostCodeFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            var maxLength = 8;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesDescriptionFormat(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            var maxLength = 64;

            if (str.Length > maxLength)
                return false;

            return true;
        }

        public static bool MatchesDefaultReturnPlaceCdFormat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            if (!str.IsAlphanumeric())
                return false;

            var maxLength = 5;

            if (str.Length > maxLength)
                return false;

            return true;
        }
    }
}
