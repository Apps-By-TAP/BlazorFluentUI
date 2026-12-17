using AppsByTAP.BlazorFluentUI.Components.Layout;
using Xunit;

namespace AppsByTAP.BlazorFluentUI.Components.Tests
{
    public class GridLogicTests
    {
        [Fact]
        public void NothingSetSpansAllColumnsEverywhere()
        {
            Assert.Equal(new[] { 12, 12, 12, 12, 12, 12 }, GridLogic.ResolveSpans(null, null, null, null, null, null));
        }

        [Fact]
        public void UnsetBreakpointsInheritTheNextSmallerOne()
        {
            Assert.Equal(new[] { 12, 6, 6, 4, 4, 4 }, GridLogic.ResolveSpans(null, 6, null, 4, null, null));
        }

        [Fact]
        public void SpansAreClampedAndZeroHides()
        {
            Assert.Equal(new[] { 0, 12, 1, 1, 1, 1 }, GridLogic.ResolveSpans(-3, 40, 1, null, null, null));
        }

        [Fact]
        public void ClassesNameEachBreakpoint()
        {
            Assert.Equal("grid-item-xs-12 grid-item-sm-6 grid-item-md-6 grid-item-lg-3 grid-item-xl-3 grid-item-xxl-3",
                GridLogic.CssClasses(GridLogic.ResolveSpans(null, 6, null, 3, null, null)));
        }
    }
}
