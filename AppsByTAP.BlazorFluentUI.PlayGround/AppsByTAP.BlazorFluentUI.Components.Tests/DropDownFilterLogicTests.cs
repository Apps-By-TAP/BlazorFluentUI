using System.Collections.Generic;
using System.Linq;
using AppsByTAP.BlazorFluentUI.Components.DropDown;
using Xunit;

namespace AppsByTAP.BlazorFluentUI.Components.Tests
{
    public class DropDownFilterLogicTests
    {
        private static List<DropDownItem<string>> Entries(params string[] texts) =>
            texts.Select(t => t.StartsWith("#")
                ? new DropDownItem<string>(t.Substring(1), DropDownItemType.Header)
                : new DropDownItem<string>(t, DropDownItemType.Item)).ToList();

        private static string Text(string s) => s;

        [Theory]
        [InlineData("United States", "states", DropDownFilterMode.Contains, true)]
        [InlineData("United States", "states", DropDownFilterMode.StartsWith, false)]
        [InlineData("United States", "UNI", DropDownFilterMode.StartsWith, true)]
        [InlineData("United States", "xyz", DropDownFilterMode.None, true)]
        [InlineData("United States", "  ", DropDownFilterMode.Contains, true)]
        public void MatchesByMode(string item, string filter, DropDownFilterMode mode, bool expected)
        {
            Assert.Equal(expected, DropDownFilterLogic.Matches(item, filter, mode));
        }

        [Fact]
        public void HeadersShowOnlyWhileNothingIsTyped()
        {
            var entries = Entries("#Fruit", "Apple", "Apricot", "#Veg", "Asparagus", "Beet");
            Assert.Equal(6, DropDownFilterLogic.Filter(entries, Text, "", DropDownFilterMode.Contains).Count);
            Assert.Equal(new[] { "Apple", "Apricot" }, DropDownFilterLogic.Filter(entries, Text, "ap", DropDownFilterMode.StartsWith).Select(e => e.Item));
        }

        [Fact]
        public void HighlightSkipsHeadersAndStopsAtTheEnds()
        {
            var entries = Entries("#A", "One", "#B", "Two");
            Assert.Equal(1, DropDownFilterLogic.MoveHighlight(entries, -1, 1));
            Assert.Equal(3, DropDownFilterLogic.MoveHighlight(entries, 1, 1));
            Assert.Equal(3, DropDownFilterLogic.MoveHighlight(entries, 3, 1));
            Assert.Equal(1, DropDownFilterLogic.MoveHighlight(entries, 3, -1));
            Assert.Equal(1, DropDownFilterLogic.MoveHighlight(entries, 1, -1));
            Assert.Equal(3, DropDownFilterLogic.MoveHighlight(entries, -1, -1));
        }

        [Fact]
        public void FindsAnItemByItsExactTextIgnoringCase()
        {
            var entries = Entries("#Header", "Medium", "Large");
            Assert.True(DropDownFilterLogic.TryFindExact(entries, Text, " medium ", out string found));
            Assert.Equal("Medium", found);
            Assert.False(DropDownFilterLogic.TryFindExact(entries, Text, "Header", out _));
            Assert.False(DropDownFilterLogic.TryFindExact(entries, Text, "Med", out _));
        }

        [Fact]
        public void TypeAheadFindsTheFirstItemStartingWithTheText()
        {
            var entries = Entries("Small", "Medium", "Large");
            Assert.Equal(2, DropDownFilterLogic.FirstStartingWith(entries, Text, "la"));
            Assert.Equal(-1, DropDownFilterLogic.FirstStartingWith(entries, Text, "x"));
        }

        [Fact]
        public void CommasSplitFinishedTagsFromTheOneBeingTyped()
        {
            var (complete, remainder) = DropDownFilterLogic.SplitAtCommas("red, green,, blu");
            Assert.Equal(new[] { "red", "green" }, complete);
            Assert.Equal("blu", remainder);

            (complete, remainder) = DropDownFilterLogic.SplitAtCommas("plain");
            Assert.Empty(complete);
            Assert.Equal("plain", remainder);
        }
    }
}
