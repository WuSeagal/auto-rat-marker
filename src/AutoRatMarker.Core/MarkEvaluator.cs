using System;

namespace AutoRatMarker.Core
{
    public static class MarkEvaluator
    {
        public static MarkResult Evaluate(RatSnapshot rat, MarkerSettings settings)
        {
            var yellow = (settings.YellowWhenDiseased && rat.IsDiseased)
                || (settings.YellowWhenStarving && rat.IsStarving)
                || (settings.YellowWhenDead && rat.IsDead);
            var weightCheck = settings.WeightCheckEnabled
                && DisplayRounding.WholeGrams(rat.Weight) >= settings.WeightThreshold;
            if (rat.IsDead)
            {
                return new MarkResult(false, false, yellow, weightCheck);
            }

            var red = false;
            var green = false;
            foreach (var info in TraitInfo.All)
            {
                if (!rat.TryGetAlleles(info.Trait, out var alleles))
                {
                    continue;
                }

                var rule = settings.For(info.Trait);
                var first = DisplayRounding.GeneHundredths(alleles.First);
                var second = DisplayRounding.GeneHundredths(alleles.Second);
                var worst = info.HigherIsBetter ? Math.Min(first, second) : Math.Max(first, second);
                var best = info.HigherIsBetter ? Math.Max(first, second) : Math.Min(first, second);
                red |= rule.RedEnabled && IsWorse(info, worst, DisplayRounding.ThresholdHundredths(rule.RedThreshold));
                green |= rule.GreenEnabled && IsBetter(info, best, DisplayRounding.ThresholdHundredths(rule.GreenThreshold));
            }

            return new MarkResult(red, green, yellow, weightCheck);
        }

        private static bool IsWorse(TraitInfo info, long gene, long threshold)
        {
            return info.HigherIsBetter ? gene < threshold : gene > threshold;
        }

        private static bool IsBetter(TraitInfo info, long gene, long threshold)
        {
            return info.HigherIsBetter ? gene > threshold : gene < threshold;
        }
    }
}
