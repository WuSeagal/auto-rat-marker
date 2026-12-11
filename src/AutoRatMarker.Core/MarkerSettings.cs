using System;
using System.Collections.Generic;
using System.Linq;

namespace AutoRatMarker.Core
{
    public sealed class MarkerSettings : IEquatable<MarkerSettings>
    {
        private readonly Dictionary<Trait, TraitRule> traitRules = new Dictionary<Trait, TraitRule>();

        private MarkerSettings()
        {
        }

        public bool YellowWhenDiseased { get; set; }

        public bool YellowWhenStarving { get; set; }

        public bool YellowWhenDead { get; set; }

        public bool WeightCheckEnabled { get; set; }

        public int WeightThreshold { get; set; }

        public static MarkerSettings CreateDefault()
        {
            var settings = new MarkerSettings
            {
                YellowWhenDiseased = true,
                YellowWhenStarving = true,
                YellowWhenDead = false,
                WeightCheckEnabled = false,
                WeightThreshold = 400
            };
            foreach (var info in TraitInfo.All)
            {
                var lower = ScaledFromBase(info.BaseValue, 0.9m);
                var higher = ScaledFromBase(info.BaseValue, 1.1m);
                settings.traitRules[info.Trait] = new TraitRule
                {
                    RedThreshold = info.HigherIsBetter ? lower : higher,
                    GreenThreshold = info.HigherIsBetter ? higher : lower
                };
            }

            return settings;
        }

        private static float ScaledFromBase(float baseValue, decimal factor)
        {
            return (float)Math.Round((decimal)baseValue * factor, 2);
        }

        public TraitRule For(Trait trait)
        {
            return traitRules[trait];
        }

        public bool Equals(MarkerSettings other)
        {
            return other != null
                && YellowWhenDiseased == other.YellowWhenDiseased
                && YellowWhenStarving == other.YellowWhenStarving
                && YellowWhenDead == other.YellowWhenDead
                && WeightCheckEnabled == other.WeightCheckEnabled
                && WeightThreshold == other.WeightThreshold
                && TraitInfo.All.All(info => For(info.Trait).Equals(other.For(info.Trait)));
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as MarkerSettings);
        }

        public override int GetHashCode()
        {
            var hash = HashCode.Combine(YellowWhenDiseased, YellowWhenStarving, YellowWhenDead, WeightCheckEnabled, WeightThreshold);
            foreach (var info in TraitInfo.All)
            {
                hash = HashCode.Combine(hash, For(info.Trait));
            }

            return hash;
        }

        public override string ToString()
        {
            var traits = string.Join("; ", TraitInfo.All.Select(info => info.Key + ": " + For(info.Trait)));
            return $"{traits}; yellow {YellowWhenDiseased}/{YellowWhenStarving}/{YellowWhenDead}; weight {WeightCheckEnabled} {WeightThreshold}";
        }
    }
}
