using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace AutoRatMarker.Core
{
    public static class MarkerSettingsCodec
    {
        public const int FormatVersion = 1;

        private const string VersionKey = "v";

        private const char PairSeparator = ';';

        private const char KeyValueSeparator = '=';

        public static string Encode(MarkerSettings settings)
        {
            var text = new StringBuilder();
            Append(text, VersionKey, FormatVersion.ToString(CultureInfo.InvariantCulture));
            foreach (var info in TraitInfo.All)
            {
                var rule = settings.For(info.Trait);
                Append(text, SettingKeys.RedEnabled(info), FormatBool(rule.RedEnabled));
                Append(text, SettingKeys.RedThreshold(info), FormatFloat(rule.RedThreshold));
                Append(text, SettingKeys.GreenEnabled(info), FormatBool(rule.GreenEnabled));
                Append(text, SettingKeys.GreenThreshold(info), FormatFloat(rule.GreenThreshold));
            }

            Append(text, SettingKeys.YellowWhenDiseased, FormatBool(settings.YellowWhenDiseased));
            Append(text, SettingKeys.YellowWhenStarving, FormatBool(settings.YellowWhenStarving));
            Append(text, SettingKeys.YellowWhenDead, FormatBool(settings.YellowWhenDead));
            Append(text, SettingKeys.WeightCheckEnabled, FormatBool(settings.WeightCheckEnabled));
            Append(text, SettingKeys.WeightThreshold, settings.WeightThreshold.ToString(CultureInfo.InvariantCulture));
            return text.ToString();
        }

        public static MarkerSettings Decode(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new SettingsFormatException("Settings text is empty");
            }

            var pairs = text.Split(PairSeparator);
            ReadVersion(pairs[0]);
            var settings = MarkerSettings.CreateDefault();
            var setters = SettersFor(settings);
            for (var index = 1; index < pairs.Length; index++)
            {
                if (pairs[index].Length == 0)
                {
                    continue;
                }

                var (key, value) = SplitPair(pairs[index]);
                if (setters.TryGetValue(key, out var setter))
                {
                    setter(value);
                }
            }

            return settings;
        }

        private static void ReadVersion(string pair)
        {
            var (key, value) = SplitPair(pair);
            if (key != VersionKey || !int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var version) || version < 1)
            {
                throw new SettingsFormatException("Settings text does not start with a format version");
            }

            if (version > FormatVersion)
            {
                throw new SettingsFormatException($"Settings format version {version} is newer than the supported version {FormatVersion}");
            }
        }

        private static Dictionary<string, Action<string>> SettersFor(MarkerSettings settings)
        {
            var setters = new Dictionary<string, Action<string>>
            {
                [SettingKeys.YellowWhenDiseased] = value => settings.YellowWhenDiseased = ParseBool(SettingKeys.YellowWhenDiseased, value),
                [SettingKeys.YellowWhenStarving] = value => settings.YellowWhenStarving = ParseBool(SettingKeys.YellowWhenStarving, value),
                [SettingKeys.YellowWhenDead] = value => settings.YellowWhenDead = ParseBool(SettingKeys.YellowWhenDead, value),
                [SettingKeys.WeightCheckEnabled] = value => settings.WeightCheckEnabled = ParseBool(SettingKeys.WeightCheckEnabled, value),
                [SettingKeys.WeightThreshold] = value => settings.WeightThreshold = ParseInt(SettingKeys.WeightThreshold, value)
            };
            foreach (var info in TraitInfo.All)
            {
                var rule = settings.For(info.Trait);
                var redEnabled = SettingKeys.RedEnabled(info);
                var redThreshold = SettingKeys.RedThreshold(info);
                var greenEnabled = SettingKeys.GreenEnabled(info);
                var greenThreshold = SettingKeys.GreenThreshold(info);
                setters[redEnabled] = value => rule.RedEnabled = ParseBool(redEnabled, value);
                setters[redThreshold] = value => rule.RedThreshold = ParseFloat(redThreshold, value);
                setters[greenEnabled] = value => rule.GreenEnabled = ParseBool(greenEnabled, value);
                setters[greenThreshold] = value => rule.GreenThreshold = ParseFloat(greenThreshold, value);
            }

            return setters;
        }

        private static (string Key, string Value) SplitPair(string pair)
        {
            var separator = pair.IndexOf(KeyValueSeparator);
            if (separator <= 0)
            {
                throw new SettingsFormatException($"'{pair}' is not a key=value pair");
            }

            return (pair.Substring(0, separator), pair.Substring(separator + 1));
        }

        private static void Append(StringBuilder text, string key, string value)
        {
            if (text.Length > 0)
            {
                text.Append(PairSeparator);
            }

            text.Append(key).Append(KeyValueSeparator).Append(value);
        }

        private static string FormatBool(bool value)
        {
            return value ? "1" : "0";
        }

        private static string FormatFloat(float value)
        {
            return value.ToString("R", CultureInfo.InvariantCulture);
        }

        private static bool ParseBool(string key, string value)
        {
            if (value == "1")
            {
                return true;
            }

            if (value == "0")
            {
                return false;
            }

            throw new SettingsFormatException($"'{key}' must be 0 or 1, not '{value}'");
        }

        private static float ParseFloat(string key, string value)
        {
            if (!float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) || float.IsNaN(number) || float.IsInfinity(number))
            {
                throw new SettingsFormatException($"'{key}' must be a number, not '{value}'");
            }

            return number;
        }

        private static int ParseInt(string key, string value)
        {
            if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
            {
                throw new SettingsFormatException($"'{key}' must be a whole number, not '{value}'");
            }

            return number;
        }
    }
}
