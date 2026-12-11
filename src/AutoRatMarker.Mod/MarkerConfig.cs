using System;
using System.Collections.Generic;
using AutoRatMarker.Core;
using UnityEngine;

namespace AutoRatMarker.Mod
{
    internal sealed class MarkerConfig
    {
        public const int MaxWeightThreshold = 2000;

        private readonly string modId;
        private readonly ModConfig config;
        private readonly Dictionary<string, ConfigEntry<bool>> switches = new Dictionary<string, ConfigEntry<bool>>();
        private readonly Dictionary<string, ConfigEntry<float>> thresholds = new Dictionary<string, ConfigEntry<float>>();
        private ConfigEntry<int> weightThreshold;
        private SectionTitles definedTitles;

        public MarkerConfig(string modId)
        {
            this.modId = modId;
            config = ModConfig.For(modId);
            Define(SectionTitles.English());
        }

        public void RefreshSectionTitles()
        {
            var localized = SectionTitles.Localized();
            if (localized.Equals(definedTitles))
            {
                return;
            }

            Define(localized);
        }

        public MarkerSettings ReadSettings()
        {
            var settings = MarkerSettings.CreateDefault();
            foreach (var info in TraitInfo.All)
            {
                var rule = settings.For(info.Trait);
                rule.RedEnabled = switches[SettingKeys.RedEnabled(info)].Value;
                rule.RedThreshold = ReadThreshold(info, thresholds[SettingKeys.RedThreshold(info)]);
                rule.GreenEnabled = switches[SettingKeys.GreenEnabled(info)].Value;
                rule.GreenThreshold = ReadThreshold(info, thresholds[SettingKeys.GreenThreshold(info)]);
            }

            settings.YellowWhenDiseased = switches[SettingKeys.YellowWhenDiseased].Value;
            settings.YellowWhenStarving = switches[SettingKeys.YellowWhenStarving].Value;
            settings.YellowWhenDead = switches[SettingKeys.YellowWhenDead].Value;
            settings.WeightCheckEnabled = switches[SettingKeys.WeightCheckEnabled].Value;
            settings.WeightThreshold = ReadWeightThreshold();
            return settings;
        }

        public void WriteSettings(MarkerSettings settings)
        {
            foreach (var info in TraitInfo.All)
            {
                var rule = settings.For(info.Trait);
                switches[SettingKeys.RedEnabled(info)].Set(rule.RedEnabled);
                thresholds[SettingKeys.RedThreshold(info)].Set(rule.RedThreshold);
                switches[SettingKeys.GreenEnabled(info)].Set(rule.GreenEnabled);
                thresholds[SettingKeys.GreenThreshold(info)].Set(rule.GreenThreshold);
            }

            switches[SettingKeys.YellowWhenDiseased].Set(settings.YellowWhenDiseased);
            switches[SettingKeys.YellowWhenStarving].Set(settings.YellowWhenStarving);
            switches[SettingKeys.YellowWhenDead].Set(settings.YellowWhenDead);
            switches[SettingKeys.WeightCheckEnabled].Set(settings.WeightCheckEnabled);
            weightThreshold.Set(settings.WeightThreshold);
        }

        private void Define(SectionTitles titles)
        {
            var defaults = MarkerSettings.CreateDefault();
            foreach (var info in TraitInfo.All)
            {
                DefineTrait(info, defaults.For(info.Trait), titles.For(info.Trait));
            }

            DefineSwitch(SettingKeys.YellowWhenDiseased, defaults.YellowWhenDiseased, titles.Yellow,
                () => ModText.GameMechanic("husbandry_status_diseased"), null);
            DefineSwitch(SettingKeys.YellowWhenStarving, defaults.YellowWhenStarving, titles.Yellow,
                () => ModText.GameMechanic("husbandry_status_starving"), () => ModText.Get("yellow_starving_tooltip"));
            DefineSwitch(SettingKeys.YellowWhenDead, defaults.YellowWhenDead, titles.Yellow,
                () => ModText.GameMechanic("husbandry_status_dead"), () => ModText.Get("yellow_dead_tooltip"));

            DefineSwitch(SettingKeys.WeightCheckEnabled, defaults.WeightCheckEnabled, titles.Weight,
                () => ModText.Get("weight_enabled"), null);
            weightThreshold = config.Define(SettingKeys.WeightThreshold, defaults.WeightThreshold, titles.Weight,
                () => ModText.Get("weight_threshold"), tooltip: () => ModText.Get("weight_threshold_tooltip", MaxWeightThreshold));
            definedTitles = titles;
        }

        private void DefineTrait(TraitInfo info, TraitRule defaults, string section)
        {
            var redRule = info.HigherIsBetter ? "rule_any_below" : "rule_any_above";
            var greenRule = info.HigherIsBetter ? "rule_any_above" : "rule_any_below";
            DefineSwitch(SettingKeys.RedEnabled(info), defaults.RedEnabled, section,
                () => ModText.Get(redRule, RedDot()), null);
            DefineThreshold(info, SettingKeys.RedThreshold(info), defaults.RedThreshold, section, RedDot);
            DefineSwitch(SettingKeys.GreenEnabled(info), defaults.GreenEnabled, section,
                () => ModText.Get(greenRule, GreenDot()), null);
            DefineThreshold(info, SettingKeys.GreenThreshold(info), defaults.GreenThreshold, section, GreenDot);
        }

        private void DefineSwitch(string key, bool defaultValue, string section, Func<string> label, Func<string> tooltip)
        {
            switches[key] = config.Define(key, defaultValue, section, label, tooltip);
        }

        private void DefineThreshold(TraitInfo info, string key, float defaultValue, string section, Func<string> dot)
        {
            thresholds[key] = config.Define(key, defaultValue, section,
                () => ModText.Get("threshold", dot()),
                tooltip: () => ModText.Get("threshold_tooltip", ModText.Number(info.BaseValue), ModText.Number(info.MaxThreshold)));
        }

        private static string RedDot()
        {
            return ModText.Dot(RenderHandler.ColorPalette.Red, "dot_red");
        }

        private static string GreenDot()
        {
            return ModText.Dot(RenderHandler.ColorPalette.Green, "dot_green");
        }

        private float ReadThreshold(TraitInfo info, ConfigEntry<float> entry)
        {
            var value = entry.Value;
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                Debug.LogWarning($"[{MarkerRuntime.ModId}] '{entry.Key}' is not a number, using {entry.Default}");
                Correct(entry, entry.Default);
                return entry.Default;
            }

            var clamped = Mathf.Clamp(value, 0f, info.MaxThreshold);
            if (!clamped.Equals(value))
            {
                Debug.LogWarning($"[{MarkerRuntime.ModId}] '{entry.Key}' = {value} is outside 0 to {info.MaxThreshold}, using {clamped}");
                Correct(entry, clamped);
            }

            return clamped;
        }

        private void Correct<T>(ConfigEntry<T> entry, T value)
        {
            entry.Set(value);
            var field = CustomUIManager.Instance?.GetElement(ModConfigWindow.WINDOW_ID_PREFIX + modId, entry.Key);
            if (field == null || !field.IsAlive)
            {
                return;
            }

            field.SetString(entry.Serialize());
        }

        private int ReadWeightThreshold()
        {
            var value = weightThreshold.Value;
            var clamped = Mathf.Clamp(value, 0, MaxWeightThreshold);
            if (clamped != value)
            {
                Debug.LogWarning($"[{MarkerRuntime.ModId}] '{weightThreshold.Key}' = {value} is outside 0 to {MaxWeightThreshold}, using {clamped}");
                Correct(weightThreshold, clamped);
            }

            return clamped;
        }
    }
}
