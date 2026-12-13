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
            if (!IsThisMod(mod))
            {
                return;
            }

            MarkerRuntime.Config.RefreshSectionTitles();
        }

        private static void Postfix(LoadedMod mod, CustomUIWindow __result)
        {
            if (!IsThisMod(mod))
            {
                return;
            }

            SettingsWindowEscape.Track(__result);
        }

        private static bool IsThisMod(LoadedMod mod)
        {
            return mod?.Manifest != null && mod.Manifest.ID == MarkerRuntime.ModId;
        }
    }

    [HarmonyPatch(typeof(StoreUIManager), nameof(StoreUIManager.ResolveEscape))]
    internal static class ResolveEscapePatch
    {
        private static bool Prefix(StoreUIManager __instance, ref bool __result, ref int ___lastEscapeResolvedFrame)
        {
            if (SettingsWindowEscape.LetGameResolve(__instance, ref ___lastEscapeResolvedFrame))
            {
                return true;
            }

            __result = true;
            return false;
        }
    }
}
