using AutoRatMarker.Core;

namespace AutoRatMarker.Mod
{
    internal static class RatReader
    {
        public const string AnimalItemTag = "ANIMAL_ITEM_TAG";

        private const string WeightTag = "ANIMAL_WEIGHT_TAG";
        private const string DiseasedTag = "ANIMAL_DISEASED_TAG";
        private const string StarvingTag = "ANIMAL_IS_STARVING_TAG";
        private const string DeadTag = "ANIMAL_IS_DEAD_TAG";
        private const string AlleleASuffix = "_ALLELE_A";
        private const string AlleleBSuffix = "_ALLELE_B";

        public static bool TryRead(GameItem item, out RatSnapshot rat)
        {
            rat = null;
            if (!item.IsTag(AnimalItemTag) || HusbandryHelper.GetSpecies(item) == null)
            {
                return false;
            }

            rat = new RatSnapshot
            {
                Weight = item.GetTagReadonly(WeightTag).GetFloat(),
                IsDiseased = item.IsTag(DiseasedTag),
                IsStarving = item.IsTag(StarvingTag),
                IsDead = item.IsTag(DeadTag)
            };
            foreach (var info in TraitInfo.All)
            {
                var alleleA = info.GameTagId + AlleleASuffix;
                if (!item.IsTag(alleleA))
                {
                    continue;
                }

                rat.SetAlleles(info.Trait,
                    item.GetTagReadonly(alleleA).GetFloat(),
                    item.GetTagReadonly(info.GameTagId + AlleleBSuffix).GetFloat());
            }

            return true;
        }
    }
}
