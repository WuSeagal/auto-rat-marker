using HarmonyLib;

namespace AutoRatMarker.Mod
{
    [HarmonyPatch(typeof(GameItemElement), "UpdateMarkOverlay")]
    internal static class UpdateMarkOverlayPatch
    {
        private static void Postfix(GameItemElement __instance, bool ___markHiddenWithBackground, bool ___fakePinOverlayVisible)
        {
            RatOverlay.OnMarkOverlayUpdated(__instance, ___markHiddenWithBackground, ___fakePinOverlayVisible);
        }
    }

    [HarmonyPatch(typeof(EscapeUIManager), nameof(EscapeUIManager.OpenEscapeMenu))]
    internal static class OpenEscapeMenuPatch
    {
        private static void Postfix(EscapeUIManager __instance)
        {
            EscapeMenuButton.OnEscapeMenuOpened(__instance);
        }
    }

    [HarmonyPatch(typeof(ModConfigWindow), nameof(ModConfigWindow.Open))]
    internal static class ModConfigWindowOpenPatch
    {
        private static void Prefix(LoadedMod mod)
        {
            if (mod?.Manifest == null || mod.Manifest.ID != MarkerRuntime.ModId)
            {
                return;
            }

            MarkerRuntime.Config.RefreshSectionTitles();
        }
    }
}
