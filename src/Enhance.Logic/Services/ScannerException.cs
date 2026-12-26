using System;

namespace Enhance.Logic.Services
{
    /// <summary>
    /// A scanning problem with a message that is suitable for showing to the user
    /// </summary>
    public class ScannerException : Exception
    {
        public ScannerException(string message)
            : base(message)
        {
        }
    }
}
