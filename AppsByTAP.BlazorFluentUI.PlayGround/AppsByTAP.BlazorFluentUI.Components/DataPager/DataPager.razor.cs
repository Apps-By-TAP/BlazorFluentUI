// Adapted from Microsoft Fluent UI Blazor's FluentPaginator (MIT License,
// Copyright (c) Microsoft Corporation). See THIRD-PARTY-NOTICES.md.

#nullable enable

using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Common;
using AppsByTAP.BlazorFluentUI.Components.DataGrid;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.DataPager
{
    /// <summary>
    /// Page navigation for a <see cref="PaginationState"/>, as Silverlight's <c>DataPager</c>. Give it the same
    /// <see cref="PaginationState"/> as a <c>DataGrid</c>'s <c>PagingSource</c>. It renders nothing until the item count is known.
    /// </summary>
    public partial class DataPager : BaseComponentViewModel, IDisposable
    {
        private readonly EventCallbackSubscriber<PaginationState> _countChanged;
        private readonly EventCallbackSubscriber<PaginationState> _pageChanged;
        private List<int>? _pageSizeList;
        private IEnumerable<int>? _lastPageSizeOptions;

        /// <summary>Creates the pager.</summary>
        public DataPager()
        {
            _countChanged = new EventCallbackSubscriber<PaginationState>(EventCallback.Factory.Create<PaginationState>(this, () => StateHasChanged()));
            _pageChanged = new EventCallbackSubscriber<PaginationState>(EventCallback.Factory.Create<PaginationState>(this, () => StateHasChanged()));
        }

        /// <summary>The paging model shared with a grid.</summary>
        [Parameter, EditorRequired]
        public PaginationState Source { get; set; } = default!;

        /// <summary>Which buttons are shown.</summary>
        [Parameter]
        public PagerDisplayMode DisplayMode { get; set; } = PagerDisplayMode.FirstLastPreviousNextNumeric;

        /// <summary>The most numbered page buttons shown at once.</summary>
        [Parameter]
        public int NumericButtonCount { get; set; } = 5;

        /// <summary>Shows "…" on the outer numbered buttons when there are more pages beyond them, as in Silverlight.</summary>
        [Parameter]
        public bool AutoEllipsis { get; set; }

        /// <summary>Page sizes the user can pick from. Null or empty hides the page size picker.</summary>
        [Parameter]
        public IEnumerable<int>? PageSizeOptions { get; set; }

        /// <summary>Replaces the item summary, such as "1–10 of 42".</summary>
        [Parameter]
        public RenderFragment<PaginationState>? SummaryTemplate { get; set; }

        /// <summary>Format of the default summary: {0} first item, {1} last item, {2} item count.</summary>
        [Parameter]
        public string SummaryFormat { get; set; } = "{0}–{1} of {2}";

        /// <summary>Format of the "Page x of y" label: {0} page number, {1} page count.</summary>
        [Parameter]
        public string PageLabelFormat { get; set; } = "Page {0} of {1}";

        /// <summary>Label of the page size picker.</summary>
        [Parameter]
        public string PageSizeLabel { get; set; } = "Rows per page";

        /// <summary>Accessible name of the pager.</summary>
        [Parameter]
        public string AriaLabel { get; set; } = "Pagination";

        /// <summary>Accessible name of the first-page button.</summary>
        [Parameter]
        public string FirstPageAriaLabel { get; set; } = "First page";

        /// <summary>Accessible name of the previous-page button.</summary>
        [Parameter]
        public string PreviousPageAriaLabel { get; set; } = "Previous page";

        /// <summary>Accessible name of the next-page button.</summary>
        [Parameter]
        public string NextPageAriaLabel { get; set; } = "Next page";

        /// <summary>Accessible name of the last-page button.</summary>
        [Parameter]
        public string LastPageAriaLabel { get; set; } = "Last page";

        /// <summary>Accessible name of a numbered page button: {0} is the page number.</summary>
        [Parameter]
        public string PageAriaLabelFormat { get; set; } = "Page {0}";

        /// <summary>Raised after the user moves to another page, with the new zero-based page index.</summary>
        [Parameter]
        public EventCallback<int> PageIndexChanged { get; set; }

        private bool ShowFirstLast => DisplayMode is PagerDisplayMode.FirstLastNumeric or PagerDisplayMode.FirstLastPreviousNext or PagerDisplayMode.FirstLastPreviousNextNumeric;

        private bool ShowPreviousNext => DisplayMode is PagerDisplayMode.FirstLastPreviousNext or PagerDisplayMode.FirstLastPreviousNextNumeric or PagerDisplayMode.PreviousNext or PagerDisplayMode.PreviousNextNumeric;

        private bool ShowNumeric => DisplayMode is PagerDisplayMode.FirstLastNumeric or PagerDisplayMode.FirstLastPreviousNextNumeric or PagerDisplayMode.Numeric or PagerDisplayMode.PreviousNextNumeric;

        private List<int>? PageSizeList
        {
            get
            {
                if (!ReferenceEquals(_lastPageSizeOptions, PageSizeOptions))
                {
                    _lastPageSizeOptions = PageSizeOptions;
                    _pageSizeList = PageSizeOptions?.Distinct().OrderBy(size => size).ToList();
                }

                return _pageSizeList is { Count: > 0 } ? _pageSizeList : null;
            }
        }

        /// <inheritdoc />
        protected override void OnParametersSet()
        {
            if (Source is null)
            {
                throw new InvalidOperationException($"{nameof(DataPager)} requires a {nameof(Source)}.");
            }

            _countChanged.SubscribeOrMove(Source.ItemCountChangedSubscribable);
            _pageChanged.SubscribeOrMove(Source.CurrentPageItemsChanged);
        }

        private async Task GoToAsync(int pageIndex)
        {
            var before = Source.PageIndex;
            await Source.MoveToPageAsync(pageIndex);

            if (Source.PageIndex != before)
            {
                await PageIndexChanged.InvokeAsync(Source.PageIndex);
            }
        }

        private async Task OnPageSizeChangedAsync(int size)
        {
            if (size > 0 && size != Source.PageSize)
            {
                await Source.SetPageSizeAsync(size);
            }
        }

        private string Summary()
        {
            var count = Source.ItemCount ?? 0;
            var first = count == 0 ? 0 : (Source.PageIndex * Source.PageSize) + 1;
            var last = Math.Min(count, (Source.PageIndex + 1) * Source.PageSize);
            return string.Format(CultureInfo.CurrentCulture, SummaryFormat, first, last, count);
        }

        private string Format(string format, params object[] args) => string.Format(CultureInfo.CurrentCulture, format, args);

        /// <summary>Unsubscribes from the paging model.</summary>
        public void Dispose()
        {
            _countChanged.Dispose();
            _pageChanged.Dispose();
            GC.SuppressFinalize(this);
        }

        internal static (int First, int Last) PageWindow(int pageIndex, int pageCount, int buttonCount)
            => DataGridLogic.GetPageWindow(pageIndex, pageCount, buttonCount);
    }
}
