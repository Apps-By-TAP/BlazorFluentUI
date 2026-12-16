using AppsByTAP.BlazorFluentUI.Components.Breadcrumb;
using AppsByTAP.BlazorFluentUI.Components.ContextualMenu;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using CommandBarComponent = AppsByTAP.BlazorFluentUI.Components.CommandBar.CommandBar;
using ProgressBarComponent = AppsByTAP.BlazorFluentUI.Components.ProgressBar.ProgressBar;

namespace AppsByTAP.BlazorFluentUI.Components.Tests
{
    public class OverflowAndProgressTests
    {
        private static ContextualMenuItem Item(string text) => new() { Text = text };
        private static ContextualMenuItem Divider() => new() { ItemType = ContextualMenuItemType.Divider };

        [Fact]
        public void CommandBar_MovesItemsFromTheEnd_AndDropsEdgeDividers()
        {
            var items = new List<ContextualMenuItem> { Item("A"), Item("B"), Divider(), Item("C"), Item("D") };
            var fixedOverflow = new List<ContextualMenuItem> { Item("X") };

            var (visible, overflow) = CommandBarComponent.Split(items, 3, fixedOverflow);

            Assert.Equal(new[] { "A", "B" }, visible.Select(i => i.Text));
            Assert.Equal(new[] { "C", "D", null, "X" }, overflow.Select(i => i.Text));
            Assert.Equal(ContextualMenuItemType.Divider, overflow[2].ItemType);
        }

        [Fact]
        public void CommandBar_AllFit_NoOverflow()
        {
            var items = new List<ContextualMenuItem> { Item("A"), Item("B") };

            var (visible, overflow) = CommandBarComponent.Split(items, 5, null);

            Assert.Equal(2, visible.Count);
            Assert.Empty(overflow);
        }

        [Theory]
        [InlineData(6, 6, 1, new int[0])]
        [InlineData(6, 3, 1, new[] { 1, 2, 3 })]
        [InlineData(6, 3, 0, new[] { 0, 1, 2 })]
        [InlineData(6, 1, 0, new[] { 0, 1, 2, 3, 4 })]
        [InlineData(6, 2, 5, new[] { 1, 2, 3, 4 })]
        [InlineData(1, 0, 0, new int[0])]
        public void Breadcrumb_CollapsesTheMiddle(int count, int visible, int overflowIndex, int[] expected)
        {
            Assert.Equal(expected, Breadcrumb.Breadcrumb.CollapsedIndexes(count, visible, overflowIndex));
        }

        [Theory]
        [InlineData(5, 0, 10, 50)]
        [InlineData(-3, 0, 100, 0)]
        [InlineData(150, 0, 100, 100)]
        [InlineData(15, 10, 20, 50)]
        [InlineData(1, 0, 3, 33.3)]
        [InlineData(5, 10, 10, 0)]
        [InlineData(double.NaN, 0, 100, 0)]
        public void ProgressBar_PercentIsClampedAndRounded(double value, double min, double max, double expected)
        {
            Assert.Equal(expected, ProgressBarComponent.PercentOf(value, min, max));
        }
    }
}
