using AppsByTAP.BlazorFluentUI.Components.Accordion;
using AppsByTAP.BlazorFluentUI.Components.Skeleton;
using Xunit;

namespace AppsByTAP.BlazorFluentUI.Components.Tests
{
    public class AccordionLogicTests
    {
        [Fact]
        public void OpeningOneClosesTheOthersInSingleMode()
        {
            var result = AccordionLogic.Toggle(new[] { true, false, false }, 2, allowMultipleOpen: false, allowCollapseAll: true);
            Assert.Equal(new[] { false, false, true }, result);
        }

        [Fact]
        public void OpeningOneKeepsTheOthersInMultipleMode()
        {
            var result = AccordionLogic.Toggle(new[] { true, false, false }, 2, allowMultipleOpen: true, allowCollapseAll: true);
            Assert.Equal(new[] { true, false, true }, result);
        }

        [Fact]
        public void ClickingTheOpenItemClosesIt()
        {
            var result = AccordionLogic.Toggle(new[] { false, true }, 1, allowMultipleOpen: false, allowCollapseAll: true);
            Assert.Equal(new[] { false, false }, result);
        }

        [Fact]
        public void TheLastOpenItemStaysOpenWhenCollapseAllIsOff()
        {
            var result = AccordionLogic.Toggle(new[] { false, true }, 1, allowMultipleOpen: false, allowCollapseAll: false);
            Assert.Equal(new[] { false, true }, result);
        }

        [Fact]
        public void WithCollapseAllOffAnItemStillClosesWhileAnotherIsOpen()
        {
            var result = AccordionLogic.Toggle(new[] { true, true }, 0, allowMultipleOpen: true, allowCollapseAll: false);
            Assert.Equal(new[] { false, true }, result);
        }

        [Fact]
        public void AnIndexOutOfRangeChangesNothing()
        {
            var result = AccordionLogic.Toggle(new[] { true, false }, 5, allowMultipleOpen: false, allowCollapseAll: true);
            Assert.Equal(new[] { true, false }, result);
        }

        [Fact]
        public void SelectOpensOnlyThatItemInSingleMode()
        {
            Assert.Equal(new[] { false, true, false }, AccordionLogic.Select(new[] { true, false, true }, 1, allowMultipleOpen: false));
        }

        [Fact]
        public void SelectMinusOneClosesAllInSingleModeAndNothingInMultipleMode()
        {
            Assert.Equal(new[] { false, false }, AccordionLogic.Select(new[] { true, false }, -1, allowMultipleOpen: false));
            Assert.Equal(new[] { true, false }, AccordionLogic.Select(new[] { true, false }, -1, allowMultipleOpen: true));
        }

        [Theory]
        [InlineData(new[] { false, true, true }, 2, 2)]
        [InlineData(new[] { false, true, false }, 2, 1)]
        [InlineData(new[] { false, false }, 0, -1)]
        public void SelectedIndexPrefersTheItemJustOpened(bool[] open, int lastToggled, int expected)
        {
            Assert.Equal(expected, AccordionLogic.SelectedIndex(open, lastToggled));
        }

        [Theory]
        [InlineData(0, 1, "100%")]
        [InlineData(0, 3, "100%")]
        [InlineData(2, 3, "60%")]
        public void SkeletonShortensOnlyTheLastOfSeveralLines(int index, int lines, string expected)
        {
            Assert.Equal(expected, Skeleton.Skeleton.LineWidth(index, lines));
        }
    }
}
