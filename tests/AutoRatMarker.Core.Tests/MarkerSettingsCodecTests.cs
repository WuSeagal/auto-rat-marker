using AutoRatMarker.Core;
using Xunit;

namespace AutoRatMarker.Core.Tests
{
    public class MarkerSettingsCodecTests
    {
        private static MarkerSettings Customized()
        {
            var settings = MarkerSettings.CreateDefault();
            var hunger = settings.For(Trait.HungerRate);
            hunger.RedEnabled = true;
            hunger.RedThreshold = 70f;
            hunger.GreenEnabled = true;
            hunger.GreenThreshold = 60.25f;
            settings.For(Trait.Immunity).RedEnabled = true;
            settings.For(Trait.Immunity).RedThreshold = 27.5f;
            settings.For(Trait.GrowthRate).GreenEnabled = true;
            settings.For(Trait.GrowthRate).GreenThreshold = 1.15f;
            settings.YellowWhenDiseased = false;
            settings.YellowWhenDead = true;
            settings.WeightCheckEnabled = true;
            settings.WeightThreshold = 512;
            return settings;
        }

        [Fact]
        public void Customized_settings_survive_a_round_trip_unchanged()
        {
            var original = Customized();

            var decoded = MarkerSettingsCodec.Decode(MarkerSettingsCodec.Encode(original));

            Assert.NotEqual(MarkerSettings.CreateDefault(), original);
            Assert.Equal(original, decoded);
        }

        [Fact]
        public void Default_settings_survive_a_round_trip_unchanged()
        {
            var decoded = MarkerSettingsCodec.Decode(MarkerSettingsCodec.Encode(MarkerSettings.CreateDefault()));

            Assert.Equal(MarkerSettings.CreateDefault(), decoded);
        }

        [Fact]
        public void Text_from_a_newer_format_version_is_rejected()
        {
            Assert.Throws<SettingsFormatException>(() => MarkerSettingsCodec.Decode("v=2;weight=1"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("not settings at all")]
        [InlineData("weight=1")]
        [InlineData("v=1;weight=maybe")]
        [InlineData("v=1;immunity.red.at=lots")]
        public void Text_that_is_not_in_the_settings_format_is_rejected(string text)
        {
            Assert.Throws<SettingsFormatException>(() => MarkerSettingsCodec.Decode(text));
        }

        [Fact]
        public void Keys_missing_from_the_text_keep_their_default_and_unknown_keys_are_ignored()
        {
            var decoded = MarkerSettingsCodec.Decode("v=1;weight=1;sparkle=on");

            var expected = MarkerSettings.CreateDefault();
            expected.WeightCheckEnabled = true;
            Assert.Equal(expected, decoded);
        }
    }
}
