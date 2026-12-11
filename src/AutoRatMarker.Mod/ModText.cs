using System.Globalization;
using AutoRatMarker.Core;
using UnityEngine;

namespace AutoRatMarker.Mod
{
    internal static class ModText
    {
        private const float CaptionBlend = 0.35f;

        public static string Get(string key, params object[] args)
        {
            return ModHelper.GetLocalized(MarkerRuntime.ModId, key, args);
        }

        public static string GameMechanic(string key)
        {
            var text = LocHelper.GetLocalizedMechanic(key);
            return LocGenderHelper.Resolve(text, LocGenderHelper.LocGender.Neutral).Trim().TrimEnd(':', '：').Trim();
        }

        public static string TraitName(TraitInfo trait)
        {
            return GameMechanic(TraitNameKey(trait.Trait));
        }

        public static string Dot(RenderHandler.ColorPalette color, string nameKey)
        {
            var caption = Color.Lerp(RenderHandler.GetColorFromPalette(color), MachineryStyle.BODY_TEXT, CaptionBlend);
            return "<color=#" + ColorUtility.ToHtmlStringRGB(caption) + ">" + Get(nameKey) + "</color>";
        }

        public static string Number(float value)
        {
            return value.ToString("0.##", CultureInfo.InvariantCulture);
        }

        private static string TraitNameKey(Trait trait)
        {
            switch (trait)
            {
                case Trait.GrowthRate:
                    return "husbandry_stat_growth_rate";
                case Trait.HungerRate:
                    return "husbandry_stat_hunger_rate";
                case Trait.Fertility:
                    return "husbandry_tooltip_fertility";
                case Trait.LitterSize:
                    return "husbandry_stat_litter_size";
                case Trait.Immunity:
                    return "husbandry_stat_immunity";
                case Trait.MaxHealth:
                    return "husbandry_stat_max_health";
                case Trait.Longevity:
                    return "husbandry_stat_longevity";
                default:
                    throw new System.ArgumentOutOfRangeException(nameof(trait), trait, "No game text for this trait");
            }
        }
    }
}
