using AutoRatMarker.Core;
using UnityEngine;

namespace AutoRatMarker.Mod
{
    internal static class SaveSettings
    {
        private const string DataKey = "settings";

        public static bool IsRunLoaded => StoreUIManager.Instance != null;

        public static bool HasStored => ModHelper.HasModData(MarkerRuntime.ModId, DataKey);

        public static void Store(MarkerSettings settings)
        {
            ModHelper.SetModData(MarkerRuntime.ModId, DataKey, MarkerSettingsCodec.Encode(settings));
        }

        public static bool TryLoad(out MarkerSettings settings)
        {
            settings = null;
            var text = ModHelper.GetModData(MarkerRuntime.ModId, DataKey);
            if (text == null)
            {
                return false;
            }

            try
            {
                settings = MarkerSettingsCodec.Decode(text);
                return true;
            }
            catch (SettingsFormatException exception)
            {
                Debug.LogWarning($"[{MarkerRuntime.ModId}] The settings stored in this save cannot be read ({exception.Message}); keeping the last used settings");
                return false;
            }
        }
    }
}
