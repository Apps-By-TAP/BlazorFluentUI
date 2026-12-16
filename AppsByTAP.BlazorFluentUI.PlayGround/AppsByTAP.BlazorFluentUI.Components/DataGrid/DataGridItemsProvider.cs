// Adapted from Microsoft Fluent UI Blazor's GridItemsProvider types (MIT License,
// Copyright (c) Microsoft Corporation). See THIRD-PARTY-NOTICES.md.

#nullable enable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>
    /// Supplies one page or one virtualized window of rows to a <c>DataGrid</c>, for data that lives on a server.
    /// </summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    /// <param name="request">Which rows are wanted and how they are sorted.</param>
    public delegate ValueTask<DataGridItemsProviderResult<TItem>> DataGridItemsProvider<TItem>(DataGridItemsProviderRequest<TItem> request);

    /// <summary>One sort level of a request: a column and its direction.</summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    public sealed class DataGridSortColumn<TItem>
    {
        internal DataGridSortColumn(DataGridColumnBase<TItem> column, ListSortDirection direction)
        {
            Column = column;
            Direction = direction;
        }

        /// <summary>The sorted column.</summary>
        public DataGridColumnBase<TItem> Column { get; }

        /// <summary>The sort direction.</summary>
        public ListSortDirection Direction { get; internal set; }

        internal bool Ascending => Direction == ListSortDirection.Ascending;
    }

    /// <summary>Describes the rows a <see cref="DataGridItemsProvider{TItem}"/> must return.</summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    public readonly struct DataGridItemsProviderRequest<TItem>
    {
        internal DataGridItemsProviderRequest(int startIndex, int? count, IReadOnlyList<DataGridSortColumn<TItem>> sortColumns, CancellationToken cancellationToken)
        {
            StartIndex = startIndex;
            Count = count;
            SortColumns = sortColumns;
            CancellationToken = cancellationToken;
        }

        /// <summary>Zero-based index of the first row wanted.</summary>
        public int StartIndex { get; }

        /// <summary>Maximum number of rows wanted, or <c>null</c> for all remaining rows.</summary>
        public int? Count { get; }

        /// <summary>The sort levels in priority order. Empty when the grid is not sorted.</summary>
        public IReadOnlyList<DataGridSortColumn<TItem>> SortColumns { get; }

        /// <summary>Cancelled when a newer request supersedes this one.</summary>
        public CancellationToken CancellationToken { get; }

        /// <summary>Applies the requested sort levels to <paramref name="source"/>.</summary>
        public IQueryable<TItem> ApplySorting(IQueryable<TItem> source)
        {
            IOrderedQueryable<TItem>? ordered = null;

            foreach (var level in SortColumns)
            {
                if (level.Column.EffectiveSortBy is not DataGridSort<TItem> sort)
                {
                    continue;
                }

                ordered = ordered is null ? sort.Apply(source, level.Ascending) : sort.ApplyThen(ordered, level.Ascending);
            }

            return ordered ?? source;
        }

        /// <summary>Applies the requested sorting, start index and count to <paramref name="source"/>.</summary>
        public IQueryable<TItem> ApplyTo(IQueryable<TItem> source)
        {
            var result = ApplySorting(source).Skip(StartIndex);
            return Count is int count ? result.Take(count) : result;
        }

        /// <summary>The requested sort as property paths and directions, for building a server query.</summary>
        public IReadOnlyList<SortDescription> GetSortDescriptions()
            => SortColumns
                .Where(level => level.Column.EffectiveSortBy is not null)
                .SelectMany(level => level.Column.EffectiveSortBy!.ToSortDescriptions(level.Ascending))
                .ToList();

        internal bool IsSameRequest(DataGridItemsProviderRequest<TItem> other)
        {
            if (StartIndex != other.StartIndex || Count != other.Count || SortColumns.Count != other.SortColumns.Count)
            {
                return false;
            }

            for (var i = 0; i < SortColumns.Count; i++)
            {
                if (!ReferenceEquals(SortColumns[i].Column, other.SortColumns[i].Column) || SortColumns[i].Direction != other.SortColumns[i].Direction)
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>The rows returned by a <see cref="DataGridItemsProvider{TItem}"/>.</summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    public readonly struct DataGridItemsProviderResult<TItem>
    {
        /// <summary>Creates a result.</summary>
        public DataGridItemsProviderResult(ICollection<TItem> items, int totalItemCount)
        {
            Items = items ?? Array.Empty<TItem>();
            TotalItemCount = totalItemCount;
        }

        /// <summary>The requested rows.</summary>
        public ICollection<TItem> Items { get; }

        /// <summary>Total rows in the source after filtering, across all pages; drives paging and the scrollbar.</summary>
        public int TotalItemCount { get; }
    }

    /// <summary>Helpers for creating <see cref="DataGridItemsProviderResult{TItem}"/> values with type inference.</summary>
    public static class DataGridItemsProviderResult
    {
        /// <summary>Creates a result from the requested rows and the total row count.</summary>
        public static DataGridItemsProviderResult<TItem> From<TItem>(ICollection<TItem> items, int totalItemCount) => new(items, totalItemCount);
    }
}
