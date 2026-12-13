using UnityEngine;

namespace AutoRatMarker.Mod
{
    public sealed class AutoRatMarkerMod : IMod
    {
        public void Init(ModManifest manifest)
        {
            MarkerRuntime.ModId = manifest.ID;
            MarkerRuntime.Manifest = manifest;
            MarkerRuntime.Config = new MarkerConfig(manifest.ID);
            MarkerRuntime.Current = MarkerRuntime.Config.ReadSettings();
            Debug.Log($"[{manifest.ID}] {manifest.Name} {manifest.ModVersion} ready");
        }

        public void OnEnable()
        {
            ModHook.OnModConfigApplied += OnModConfigApplied;
            ModHook.OnGameLoadedEarly += OnGameLoadedEarly;
            ModHook.OnNewGameStarted += OnNewGameStarted;
            ModHook.OnWakingUpLate += RatOverlay.RefreshAll;
            ModHook.OnShutterOpenedLate += RatOverlay.RefreshAll;
            ModHook.OnShutterClosedLate += RatOverlay.RefreshAll;
            ModHook.OnReturningStoreLate += RatOverlay.RefreshAll;
            ModHook.OnCreateTooltipLate += OnCreateTooltipLate;
            MarkerRuntime.IsActive = true;
            RatOverlay.RefreshAll();
        }

        public void OnDisable()
        {
            ModHook.OnModConfigApplied -= OnModConfigApplied;
            ModHook.OnGameLoadedEarly -= OnGameLoadedEarly;
            ModHook.OnNewGameStarted -= OnNewGameStarted;
            ModHook.OnWakingUpLate -= RatOverlay.RefreshAll;
            ModHook.OnShutterOpenedLate -= RatOverlay.RefreshAll;
            ModHook.OnShutterClosedLate -= RatOverlay.RefreshAll;
            ModHook.OnReturningStoreLate -= RatOverlay.RefreshAll;
            ModHook.OnCreateTooltipLate -= OnCreateTooltipLate;
            MarkerRuntime.IsActive = false;
            RatOverlay.HideAll();
        }

        private static void OnModConfigApplied(string modId)
        {
            if (modId != MarkerRuntime.ModId)
            {
                return;
            }

            MarkerRuntime.Current = MarkerRuntime.Config.ReadSettings();
            if (SaveSettings.IsRunLoaded)
            {
                SaveSettings.Store(MarkerRuntime.Current);
            }

            RatOverlay.RefreshAll();
        }

        private static void OnGameLoadedEarly()
        {
            if (!SaveSettings.HasStored)
            {
                SaveSettings.Store(MarkerRuntime.Current);
            }
            else if (SaveSettings.TryLoad(out var saved))
            {
                MarkerRuntime.Config.WriteSettings(saved);
                MarkerRuntime.Current = MarkerRuntime.Config.ReadSettings();
            }

            RatOverlay.RefreshAll();
        }

        private static void OnNewGameStarted(string scenarioId)
        {
            SaveSettings.Store(MarkerRuntime.Current);
        }

        private static void OnCreateTooltipLate(RichTextBuilder builder, GameItem item)
        {
            RatOverlay.Refresh(item as GameItemElement);
        }
    }
}
