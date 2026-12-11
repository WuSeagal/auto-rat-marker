using System.Collections.Generic;

namespace AutoRatMarker.Core
{
    public sealed class TraitInfo
    {
        public static readonly IReadOnlyList<TraitInfo> All = new[]
        {
            new TraitInfo(Trait.GrowthRate, "growth_rate", "ANIMAL_GROWTH_RATE_TAG", "Growth Rate", 1f, higherIsBetter: true),
            new TraitInfo(Trait.HungerRate, "hunger_rate", "ANIMAL_HUNGER_RATE_TAG", "Hunger Rate", 65f, higherIsBetter: false),
            new TraitInfo(Trait.Fertility, "fertility", "ANIMAL_FERTILITY_TAG", "Fertility", 50f, higherIsBetter: true),
            new TraitInfo(Trait.LitterSize, "litter_size", "ANIMAL_LITTER_SIZE_TAG", "Expected Litter Size", 3f, higherIsBetter: true),
            new TraitInfo(Trait.Immunity, "immunity", "ANIMAL_IMMUNITY_TAG", "Immunity", 30f, higherIsBetter: true),
            new TraitInfo(Trait.MaxHealth, "max_health", "ANIMAL_MAX_HEALTH_TAG", "Max Health", 100f, higherIsBetter: true),
            new TraitInfo(Trait.Longevity, "longevity", "ANIMAL_LONGEVITY_TAG", "Longevity", 1f, higherIsBetter: true)
        };

        private TraitInfo(Trait trait, string key, string gameTagId, string englishName, float baseValue, bool higherIsBetter)
        {
            Trait = trait;
            Key = key;
            GameTagId = gameTagId;
            EnglishName = englishName;
            BaseValue = baseValue;
            HigherIsBetter = higherIsBetter;
        }

        public Trait Trait { get; }

        public string Key { get; }

        public string GameTagId { get; }

        public string EnglishName { get; }

        public float BaseValue { get; }

        public bool HigherIsBetter { get; }

        public float MaxThreshold => BaseValue * 3f;
    }
}
