using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal class FileDataLinkageExceptions : Exception
    {
        string _message;
        public FileDataLinkageExceptions(string message) : base()
        {
            _message = message;
        }
        public override string Message
            => _message;
    }
}
