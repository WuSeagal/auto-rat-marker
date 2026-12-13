using System;
using AutoRatMarker.Core;
using UnityEngine;

namespace AutoRatMarker.Mod
{
    internal static class SettingsWindowEscape
    {
        private static CustomUIWindow openWindow;

        public static void Track(CustomUIWindow window)
        {
            openWindow = window;
        }

        public static bool LetGameResolve(StoreUIManager store, ref int lastEscapeResolvedFrame)
        {
            try
            {
                return Resolve(store, ref lastEscapeResolvedFrame);
            }
            catch (Exception exception)
            {
                FailureLog.Once("Closing the settings window with Esc failed", exception);
                return true;
            }
        }

        private static bool Resolve(StoreUIManager store, ref int lastEscapeResolvedFrame)
        {
            if (!MarkerRuntime.IsActive || lastEscapeResolvedFrame == Time.frameCount)
            {
                return true;
            }

            var response = EscapeKeyRule.Decide(
                settingsWindowOpen: IsOpen(openWindow),
                escapeMenuOpen: store.escapeUIManager.menuPanel.activeSelf,
                typing: StoreUIManager.IsTextFieldFocused());
            if (response == EscapeKeyResponse.LeaveToGame)
            {
                return true;
            }

            lastEscapeResolvedFrame = Time.frameCount;
            if (response == EscapeKeyResponse.CloseSettingsWindow)
            {
                openWindow.Close();
                openWindow = null;
            }

            return false;
        }

        private static bool IsOpen(CustomUIWindow window)
        {
            return window != null && window.IsAlive && window.IsVisible;
        }
    }
}
