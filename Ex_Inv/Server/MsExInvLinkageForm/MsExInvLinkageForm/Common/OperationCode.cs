using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    public static class OperationCode
    {
        public static readonly string _discharge = "DS";
        public static readonly string _shiftDischarge = "SD";
        public static readonly string _loading = "LD";
        public static readonly string _restowage = "SL";
        public static readonly string _exportIn = "EI";
        public static readonly string _importIn = "II";
        public static readonly string _vanIn = "VI";
        public static readonly string _customIn = "CI";
        public static readonly string _positionIn = "PI";
        public static readonly string _exportOut = "EO";
        public static readonly string _importOut = "IO";
        public static readonly string _vanOut = "VO";
        public static readonly string _customOut = "CO";
        public static readonly string _positionOut = "PO";


        public static IReadOnlyList<string> VesselInCodes => new List<string>()
        {
            _discharge,
            _shiftDischarge
        };

        public static IReadOnlyList<string> VesselOutCodes => new List<string>()
        {
            _loading,
            _restowage
        };

        public static IReadOnlyList<string> GateInCodes => new List<string>()
        {
            _exportIn,
            _importIn,
            _vanIn,
            _customIn,
            _positionIn
        };

        public static IReadOnlyList<string> GateOutCodes => new List<string>()
        {
            _exportOut,
            _importOut,
            _vanOut,
            _customOut,
            _positionOut
        };

        public static IReadOnlyList<string> VanCodes => new List<string>()
        {
            _vanIn,
            _vanOut
        };

        public static bool IsVesselWork(string opeCd)
        {
            return VesselInCodes.Contains(opeCd) || VesselOutCodes.Contains(opeCd);
        }

        public static bool IsGateWork(string opeCd)
        {
            return GateInCodes.Contains(opeCd) || GateOutCodes.Contains(opeCd);
        }

        public static bool IsInWork(string opeCd)
        {
            return GateInCodes.Contains(opeCd) || VesselInCodes.Contains(opeCd);
        }

        public static bool IsOutWork(string opeCd)
        {
            return GateOutCodes.Contains(opeCd) || VesselOutCodes.Contains(opeCd);
        }
    }
}
