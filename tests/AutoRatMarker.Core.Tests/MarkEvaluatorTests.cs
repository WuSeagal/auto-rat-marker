using AutoRatMarker.Core;
using Xunit;

namespace AutoRatMarker.Core.Tests
{
    public class MarkEvaluatorTests
    {
        private static MarkerSettings AllOff()
        {
            var settings = MarkerSettings.CreateDefault();
            settings.YellowWhenDiseased = false;
            settings.YellowWhenStarving = false;
            settings.YellowWhenDead = false;
            settings.WeightCheckEnabled = false;
            return settings;
        }

        private static MarkResult Lit(bool red = false, bool green = false, bool yellow = false, bool weightCheck = false)
        {
            return new MarkResult(red, green, yellow, weightCheck);
        }

        private static void EnableRed(MarkerSettings settings, Trait trait, float threshold)
        {
            settings.For(trait).RedEnabled = true;
            settings.For(trait).RedThreshold = threshold;
        }

        private static void EnableGreen(MarkerSettings settings, Trait trait, float threshold)
        {
            settings.For(trait).GreenEnabled = true;
            settings.For(trait).GreenThreshold = threshold;
        }

        [Fact]
        public void Lights_red_and_green_when_one_gene_is_below_red_and_the_other_above_green()
        {
            var settings = AllOff();
            EnableRed(settings, Trait.Immunity, 27f);
            EnableGreen(settings, Trait.Immunity, 35f);
            var rat = new RatSnapshot().SetAlleles(Trait.Immunity, 24.6f, 37.2f);

            Assert.Equal(Lit(red: true, green: true), MarkEvaluator.Evaluate(rat, settings));
        }

        [Fact]
        public void A_gene_equal_to_the_red_threshold_does_not_light_red()
        {
            var settings = AllOff();
            EnableRed(settings, Trait.Immunity, 27f);
            var rat = new RatSnapshot().SetAlleles(Trait.Immunity, 27.00f, 30f);

            Assert.Equal(MarkResult.None, MarkEvaluator.Evaluate(rat, settings));
        }

        [Fact]
        public void A_gene_equal_to_the_green_threshold_does_not_light_green()
        {
            var settings = AllOff();
            EnableGreen(settings, Trait.Immunity, 35f);
            var rat = new RatSnapshot().SetAlleles(Trait.Immunity, 30f, 35f);

            Assert.Equal(MarkResult.None, MarkEvaluator.Evaluate(rat, settings));
        }

        [Fact]
        public void Nothing_lights_when_every_rule_is_off()
        {
            var rat = new RatSnapshot { Weight = 900f, IsDiseased = true, IsStarving = true }
                .SetAlleles(Trait.Immunity, 1f, 90f)
                .SetAlleles(Trait.HungerRate, 1f, 190f);

            Assert.Equal(MarkResult.None, MarkEvaluator.Evaluate(rat, AllOff()));
        }
        [Fact]
        public void Genes_are_rounded_to_two_decimals_like_the_game_shows_them_before_comparing()
        {
            var settings = AllOff();
            EnableRed(settings, Trait.Immunity, 27f);
            EnableGreen(settings, Trait.Immunity, 35f);
            var rat = new RatSnapshot().SetAlleles(Trait.Immunity, 26.996f, 35.004f);

            Assert.Equal(MarkResult.None, MarkEvaluator.Evaluate(rat, settings));
        }

        [Fact]
        public void A_gene_exactly_halfway_rounds_to_the_even_hundredth_like_the_game()
        {
            var settings = AllOff();
            EnableGreen(settings, Trait.Immunity, 26.12f);
            var rat = new RatSnapshot().SetAlleles(Trait.Immunity, 26.125f, 20f);

            Assert.Equal(MarkResult.None, MarkEvaluator.Evaluate(rat, settings));
        }
        [Fact]
        public void Hunger_rate_is_reversed_and_lights_red_and_green_for_a_mixed_pair()
        {
            var settings = AllOff();
            EnableRed(settings, Trait.HungerRate, 70f);
            EnableGreen(settings, Trait.HungerRate, 60f);
            var rat = new RatSnapshot().SetAlleles(Trait.HungerRate, 71.9f, 58.4f);

            Assert.Equal(Lit(red: true, green: true), MarkEvaluator.Evaluate(rat, settings));
        }

        [Fact]
        public void Hunger_rate_lights_red_when_either_gene_is_above_the_red_threshold()
        {
            var settings = AllOff();
            EnableRed(settings, Trait.HungerRate, 70f);
            var rat = new RatSnapshot().SetAlleles(Trait.HungerRate, 71.9f, 71.5f);

            Assert.Equal(Lit(red: true), MarkEvaluator.Evaluate(rat, settings));
        }

        [Fact]
        public void Hunger_rate_does_not_light_red_when_both_genes_are_at_or_below_the_red_threshold()
        {
            var settings = AllOff();
            EnableRed(settings, Trait.HungerRate, 70f);
            var rat = new RatSnapshot().SetAlleles(Trait.HungerRate, 65f, 69.99f);

            Assert.Equal(MarkResult.None, MarkEvaluator.Evaluate(rat, settings));
        }

        [Fact]
        public void Hunger_rate_lights_green_when_either_gene_is_below_the_green_threshold()
        {
            var settings = AllOff();
            EnableGreen(settings, Trait.HungerRate, 60f);
            var rat = new RatSnapshot().SetAlleles(Trait.HungerRate, 58.4f, 59f);

            Assert.Equal(Lit(green: true), MarkEvaluator.Evaluate(rat, settings));
        }

        [Fact]
        public void Any_enabled_trait_that_triggers_lights_the_dot()
        {
            var settings = AllOff();
            EnableRed(settings, Trait.Immunity, 27f);
            EnableRed(settings, Trait.MaxHealth, 90f);
            var rat = new RatSnapshot()
                .SetAlleles(Trait.Immunity, 30f, 31f)
                .SetAlleles(Trait.MaxHealth, 85f, 110f);

            Assert.Equal(Lit(red: true), MarkEvaluator.Evaluate(rat, settings));
        }
        [Fact]
        public void A_diseased_rat_lights_yellow_when_the_diseased_switch_is_on()
        {
            var settings = AllOff();
            settings.YellowWhenDiseased = true;
            var rat = new RatSnapshot { IsDiseased = true };

            Assert.Equal(Lit(yellow: true), MarkEvaluator.Evaluate(rat, settings));
        }

        [Fact]
        public void A_diseased_rat_does_not_light_yellow_when_the_diseased_switch_is_off()
        {
            var rat = new RatSnapshot { IsDiseased = true };

            Assert.Equal(MarkResult.None, MarkEvaluator.Evaluate(rat, AllOff()));
        }

        [Fact]
        public void A_starving_rat_lights_yellow_when_the_starving_switch_is_on()
        {
            var settings = AllOff();
            settings.YellowWhenStarving = true;
            var rat = new RatSnapshot { IsStarving = true };

            Assert.Equal(Lit(yellow: true), MarkEvaluator.Evaluate(rat, settings));
        }

        [Fact]
        public void A_dead_rat_never_lights_red_or_green()
        {
            var settings = AllOff();
            EnableRed(settings, Trait.Immunity, 27f);
            var rat = new RatSnapshot { IsDead = true }.SetAlleles(Trait.Immunity, 20f, 20f);

            Assert.Equal(MarkResult.None, MarkEvaluator.Evaluate(rat, settings));
        }

        [Fact]
        public void A_dead_rat_lights_only_yellow_when_the_dead_switch_is_on()
        {
            var settings = AllOff();
            EnableRed(settings, Trait.Immunity, 27f);
            settings.YellowWhenDead = true;
            var rat = new RatSnapshot { IsDead = true }.SetAlleles(Trait.Immunity, 20f, 20f);

            Assert.Equal(Lit(yellow: true), MarkEvaluator.Evaluate(rat, settings));
        }
        private static MarkerSettings WeightCheckAt(int grams)
        {
            var settings = AllOff();
            settings.WeightCheckEnabled = true;
            settings.WeightThreshold = grams;
            return settings;
        }

        [Fact]
        public void A_rat_exactly_at_the_weight_threshold_gets_the_check()
        {
            var rat = new RatSnapshot { Weight = 400f };

            Assert.Equal(Lit(weightCheck: true), MarkEvaluator.Evaluate(rat, WeightCheckAt(400)));
        }

        [Fact]
        public void A_rat_shown_as_399_grams_does_not_get_the_check()
        {
            var rat = new RatSnapshot { Weight = 399.4f };

            Assert.Equal(MarkResult.None, MarkEvaluator.Evaluate(rat, WeightCheckAt(400)));
        }

        [Fact]
        public void A_rat_shown_as_400_grams_gets_the_check()
        {
            var rat = new RatSnapshot { Weight = 399.6f };

            Assert.Equal(Lit(weightCheck: true), MarkEvaluator.Evaluate(rat, WeightCheckAt(400)));
        }

        [Fact]
        public void A_weight_exactly_halfway_rounds_to_the_even_gram_like_the_tooltip()
        {
            var rat = new RatSnapshot { Weight = 400.5f };

            Assert.Equal(MarkResult.None, MarkEvaluator.Evaluate(rat, WeightCheckAt(401)));
        }

        [Fact]
        public void No_check_when_the_weight_switch_is_off()
        {
            var rat = new RatSnapshot { Weight = 900f };

            Assert.Equal(MarkResult.None, MarkEvaluator.Evaluate(rat, AllOff()));
        }

        [Fact]
        public void A_dead_rat_still_gets_the_weight_check()
        {
            var rat = new RatSnapshot { Weight = 450f, IsDead = true };

            Assert.Equal(Lit(weightCheck: true), MarkEvaluator.Evaluate(rat, WeightCheckAt(400)));
        }
    }
}
