using AutoRatMarker.Core;

namespace AutoRatMarker.Mod
{
    internal static class MarkerRuntime
    {
        public static string ModId { get; set; }

        public static ModManifest Manifest { get; set; }

        public static MarkerConfig Config { get; set; }

        public static MarkerSettings Current { get; set; } = MarkerSettings.CreateDefault();

        public static bool IsActive { get; set; }
    }
}
