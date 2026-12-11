using System;
using System.Collections.Generic;
using System.Linq;
using AutoRatMarker.Core;

namespace AutoRatMarker.Mod
{
    internal sealed class SectionTitles : IEquatable<SectionTitles>
    {
        private readonly Dictionary<Trait, string> traits;

        private SectionTitles(Dictionary<Trait, string> traits, string yellow, string weight)
        {
            this.traits = traits;
            Yellow = yellow;
            Weight = weight;
        }

        public string Yellow { get; }

        public string Weight { get; }

        public static SectionTitles English()
        {
            return new SectionTitles(TraitInfo.All.ToDictionary(info => info.Trait, info => info.EnglishName), "Yellow dot", "Weight check");
        }

        public static SectionTitles Localized()
        {
            return new SectionTitles(
                TraitInfo.All.ToDictionary(info => info.Trait, ModText.TraitName),
                ModText.Get("section_yellow"),
                ModText.Get("section_weight"));
        }

        public string For(Trait trait)
        {
            return traits[trait];
        }

        public bool Equals(SectionTitles other)
        {
            return other != null
                && Yellow == other.Yellow
                && Weight == other.Weight
                && TraitInfo.All.All(info => For(info.Trait) == other.For(info.Trait));
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as SectionTitles);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Yellow, Weight);
        }
    }
}
