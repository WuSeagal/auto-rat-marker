using System;

namespace AutoRatMarker.Core
{
    public sealed class SettingsFormatException : Exception
    {
        public SettingsFormatException(string message)
            : base(message)
        {
        }
    }
}
