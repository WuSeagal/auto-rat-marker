using AutoRatMarker.Core;
using Xunit;

namespace AutoRatMarker.Core.Tests
{
    public class MarkerSettingsTests
    {
        [Theory]
        [InlineData(Trait.GrowthRate, 0.9f, 1.1f)]
        [InlineData(Trait.Fertility, 45f, 55f)]
        [InlineData(Trait.LitterSize, 2.7f, 3.3f)]
        [InlineData(Trait.Immunity, 27f, 33f)]
        [InlineData(Trait.MaxHealth, 90f, 110f)]
        [InlineData(Trait.Longevity, 0.9f, 1.1f)]
        [InlineData(Trait.HungerRate, 71.5f, 58.5f)]
        public void Default_thresholds_sit_ten_percent_on_the_bad_and_good_side_of_the_base_value(Trait trait, float red, float green)
        {
            var rule = MarkerSettings.CreateDefault().For(trait);

            Assert.False(rule.RedEnabled);
            Assert.False(rule.GreenEnabled);
            Assert.Equal(red, rule.RedThreshold);
            Assert.Equal(green, rule.GreenThreshold);
        }

        [Fact]
        public void Default_yellow_dot_watches_disease_and_starving_but_not_death_and_weight_check_is_off_at_400_grams()
        {
            var settings = MarkerSettings.CreateDefault();

            Assert.True(settings.YellowWhenDiseased);
            Assert.True(settings.YellowWhenStarving);
            Assert.False(settings.YellowWhenDead);
            Assert.False(settings.WeightCheckEnabled);
            Assert.Equal(400, settings.WeightThreshold);
        }
    }
}
