using AutoRatMarker.Core;
using Xunit;

namespace AutoRatMarker.Core.Tests
{
    public class EscapeKeyRuleTests
    {
        [Theory]
        [InlineData(false, false)]
        [InlineData(true, false)]
        [InlineData(false, true)]
        [InlineData(true, true)]
        public void Escape_is_left_to_the_game_when_the_settings_window_is_not_open(bool escapeMenuOpen, bool typing)
        {
            var response = EscapeKeyRule.Decide(settingsWindowOpen: false, escapeMenuOpen: escapeMenuOpen, typing: typing);

            Assert.Equal(EscapeKeyResponse.LeaveToGame, response);
        }

        [Fact]
        public void Escape_closes_the_open_settings_window_when_nothing_is_on_top_and_no_field_is_being_typed_in()
        {
            var response = EscapeKeyRule.Decide(settingsWindowOpen: true, escapeMenuOpen: false, typing: false);

            Assert.Equal(EscapeKeyResponse.CloseSettingsWindow, response);
        }

        [Fact]
        public void Escape_while_typing_in_a_settings_field_keeps_the_window_open()
        {
            var response = EscapeKeyRule.Decide(settingsWindowOpen: true, escapeMenuOpen: false, typing: true);

            Assert.Equal(EscapeKeyResponse.KeepSettingsWindowOpen, response);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Escape_is_left_to_the_game_when_its_escape_menu_is_on_top_of_the_settings_window(bool typing)
        {
            var response = EscapeKeyRule.Decide(settingsWindowOpen: true, escapeMenuOpen: true, typing: typing);

            Assert.Equal(EscapeKeyResponse.LeaveToGame, response);
        }
    }
}
