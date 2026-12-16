// Adapted from Microsoft Fluent UI Blazor's PaginationState (MIT License,
// Copyright (c) Microsoft Corporation). See THIRD-PARTY-NOTICES.md.

#nullable enable

using AppsByTAP.BlazorFluentUI.Components.Common;
using System;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.DataPager
{
    /// <summary>
    /// The shared paging model of a <c>DataGrid</c> and a <see cref="DataPager"/>. Create one instance, pass it to the grid's
    /// <c>PagingSource</c> and to the pager's <c>Source</c>, and both stay in step. Names follow Silverlight's
    /// <c>PagedCollectionView</c>: <see cref="PageSize"/>, <see cref="PageIndex"/>, <see cref="ItemCount"/>, <see cref="PageCount"/>.
    /// </summary>
    public class PaginationState
    {
        private int _pageSize = 10;

        /// <summary>Number of items on each page. Must be at least 1. Change it with <see cref="SetPageSizeAsync"/> after the first render.</summary>
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = Math.Max(1, value);
        }

        /// <summary>The zero-based index of the current page.</summary>
        public int PageIndex { get; private set; }

        /// <summary>Total number of items across all pages, or <c>null</c> until the grid has loaded data.</summary>
        public int? ItemCount { get; private set; }

        /// <summary>Number of pages, or <c>null</c> until <see cref="ItemCount"/> is known. An empty source has one (empty) page.</summary>
        public int? PageCount => ItemCount is int count ? GetPageCount(count, PageSize) : null;

        /// <summary>The zero-based index of the last page, or <c>null</c> until <see cref="ItemCount"/> is known.</summary>
        public int? LastPageIndex => PageCount - 1;

        /// <summary>True when there is a page before the current one.</summary>
        public bool CanMoveToPreviousPage => PageIndex > 0;

        /// <summary>True when there is a page after the current one.</summary>
        public bool CanMoveToNextPage => LastPageIndex is int last && PageIndex < last;

        /// <summary>Raised after <see cref="PageIndex"/> or <see cref="PageSize"/> changes.</summary>
        public event EventHandler? PageIndexChanged;

        /// <summary>Raised after <see cref="ItemCount"/> changes.</summary>
        public event EventHandler? ItemCountChanged;

        /// <summary>Notifies the linked grid that it must load another page.</summary>
        internal EventCallbackSubscribable<PaginationState> CurrentPageItemsChanged { get; } = new();

        /// <summary>Notifies linked pagers that the item count changed.</summary>
        internal EventCallbackSubscribable<PaginationState> ItemCountChangedSubscribable { get; } = new();

        /// <summary>Moves to the first page.</summary>
        public Task MoveToFirstPageAsync() => MoveToPageAsync(0);

        /// <summary>Moves to the previous page, if there is one.</summary>
        public Task MoveToPreviousPageAsync() => MoveToPageAsync(PageIndex - 1);

        /// <summary>Moves to the next page, if there is one.</summary>
        public Task MoveToNextPageAsync() => MoveToPageAsync(PageIndex + 1);

        /// <summary>Moves to the last page. Does nothing until <see cref="ItemCount"/> is known.</summary>
        public Task MoveToLastPageAsync() => LastPageIndex is int last ? MoveToPageAsync(last) : Task.CompletedTask;

        /// <summary>Moves to the page at <paramref name="pageIndex"/>, clamped to the valid range.</summary>
        public Task MoveToPageAsync(int pageIndex)
        {
            var target = ClampPageIndex(pageIndex, LastPageIndex);

            if (target == PageIndex)
            {
                return Task.CompletedTask;
            }

            PageIndex = target;
            PageIndexChanged?.Invoke(this, EventArgs.Empty);
            return CurrentPageItemsChanged.InvokeCallbacksAsync(this);
        }

        /// <summary>Changes <see cref="PageSize"/>, keeps the first visible item on screen, and reloads the grid.</summary>
        public async Task SetPageSizeAsync(int pageSize)
        {
            pageSize = Math.Max(1, pageSize);

            if (pageSize == PageSize)
            {
                return;
            }

            var firstItemIndex = PageIndex * PageSize;
            PageSize = pageSize;
            PageIndex = ClampPageIndex(firstItemIndex / pageSize, LastPageIndex);
            PageIndexChanged?.Invoke(this, EventArgs.Empty);

            await CurrentPageItemsChanged.InvokeCallbacksAsync(this);
            await ItemCountChangedSubscribable.InvokeCallbacksAsync(this);
        }

        /// <summary>
        /// Sets <see cref="ItemCount"/>. The grid calls this after every load; call it yourself only when you page data
        /// without a grid. Moves back to the last page when the current one no longer exists.
        /// </summary>
        public async Task SetItemCountAsync(int itemCount)
        {
            itemCount = Math.Max(0, itemCount);

            if (itemCount == ItemCount)
            {
                return;
            }

            ItemCount = itemCount;

            if (PageIndex > LastPageIndex)
            {
                await MoveToPageAsync(LastPageIndex ?? 0);
            }

            ItemCountChanged?.Invoke(this, EventArgs.Empty);
            await ItemCountChangedSubscribable.InvokeCallbacksAsync(this);
        }

        /// <summary>Number of pages for <paramref name="itemCount"/> items; an empty source still has one page.</summary>
        internal static int GetPageCount(int itemCount, int pageSize)
            => Math.Max(1, (int)Math.Ceiling(itemCount / (double)Math.Max(1, pageSize)));

        internal static int ClampPageIndex(int pageIndex, int? lastPageIndex)
        {
            var index = Math.Max(0, pageIndex);
            return lastPageIndex is int last ? Math.Min(index, Math.Max(0, last)) : index;
        }
    }
}
