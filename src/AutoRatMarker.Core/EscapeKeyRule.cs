namespace AutoRatMarker.Core
{
    public enum EscapeKeyResponse
    {
        LeaveToGame,
        KeepSettingsWindowOpen,
        CloseSettingsWindow,
    }

    public static class EscapeKeyRule
    {
        public static EscapeKeyResponse Decide(bool settingsWindowOpen, bool escapeMenuOpen, bool typing)
        {
            if (!settingsWindowOpen || escapeMenuOpen)
            {
                return EscapeKeyResponse.LeaveToGame;
            }

            if (typing)
            {
                return EscapeKeyResponse.KeepSettingsWindowOpen;
            }

            return EscapeKeyResponse.CloseSettingsWindow;
        }
    }
}
