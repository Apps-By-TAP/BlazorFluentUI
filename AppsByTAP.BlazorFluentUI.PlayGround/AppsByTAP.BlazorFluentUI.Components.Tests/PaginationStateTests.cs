using AppsByTAP.BlazorFluentUI.Components.DataPager;
using System.Threading.Tasks;
using Xunit;

namespace AppsByTAP.BlazorFluentUI.Components.Tests
{
    public class PaginationStateTests
    {
        [Fact]
        public void PageCount_IsUnknownUntilItemCountIsSet()
        {
            var state = new PaginationState();

            Assert.Null(state.PageCount);
            Assert.Null(state.LastPageIndex);
            Assert.False(state.CanMoveToNextPage);
        }

        [Theory]
        [InlineData(0, 10, 1)]
        [InlineData(10, 10, 1)]
        [InlineData(11, 10, 2)]
        [InlineData(95, 20, 5)]
        public void PageCount_RoundsUp(int items, int pageSize, int expected)
            => Assert.Equal(expected, PaginationState.GetPageCount(items, pageSize));

        [Fact]
        public async Task MoveToPage_ClampsAndRaisesEvent()
        {
            var state = new PaginationState { PageSize = 10 };
            await state.SetItemCountAsync(42);
            var raised = 0;
            state.PageIndexChanged += (_, _) => raised++;

            await state.MoveToPageAsync(99);
            Assert.Equal(4, state.PageIndex);

            await state.MoveToPreviousPageAsync();
            Assert.Equal(3, state.PageIndex);

            await state.MoveToFirstPageAsync();
            await state.MoveToPreviousPageAsync();
            Assert.Equal(0, state.PageIndex);
            Assert.Equal(3, raised);
            Assert.True(state.CanMoveToNextPage);
            Assert.False(state.CanMoveToPreviousPage);
        }

        [Fact]
        public async Task SetItemCount_MovesBackWhenTheCurrentPageDisappears()
        {
            var state = new PaginationState { PageSize = 10 };
            await state.SetItemCountAsync(100);
            await state.MoveToLastPageAsync();
            Assert.Equal(9, state.PageIndex);

            await state.SetItemCountAsync(25);

            Assert.Equal(2, state.PageIndex);
            Assert.Equal(3, state.PageCount);
        }

        [Fact]
        public async Task SetPageSize_KeepsTheFirstVisibleItemOnScreen()
        {
            var state = new PaginationState { PageSize = 10 };
            await state.SetItemCountAsync(100);
            await state.MoveToPageAsync(5); // items 50-59

            await state.SetPageSizeAsync(25);

            Assert.Equal(2, state.PageIndex); // items 50-74
            Assert.Equal(4, state.PageCount);
        }

        [Fact]
        public void PageSize_IsAtLeastOne()
        {
            var state = new PaginationState { PageSize = 0 };

            Assert.Equal(1, state.PageSize);
        }
    }
}
