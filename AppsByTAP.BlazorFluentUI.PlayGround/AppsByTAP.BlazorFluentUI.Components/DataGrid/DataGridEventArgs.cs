#nullable enable

using Microsoft.AspNetCore.Components.Web;
using System.Collections.Generic;
using System.ComponentModel;

namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>Data for <c>DataGrid.Sorting</c>, raised before a column's sort changes, as in WPF.</summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    public sealed class DataGridSortingEventArgs<TItem>
    {
        internal DataGridSortingEventArgs(DataGridColumnBase<TItem> column, ListSortDirection? newDirection, bool isAddingLevel)
        {
            Column = column;
            NewDirection = newDirection;
            IsAddingLevel = isAddingLevel;
        }

        /// <summary>The column being sorted.</summary>
        public DataGridColumnBase<TItem> Column { get; }

        /// <summary>The direction the column will get, or <c>null</c> when its sort is being removed.</summary>
        public ListSortDirection? NewDirection { get; }

        /// <summary>True when the column is being added to an existing sort (Shift+click) rather than replacing it.</summary>
        public bool IsAddingLevel { get; }

        /// <summary>Set to true to cancel the grid's own sorting, for example after sorting the data yourself.</summary>
        public bool Handled { get; set; }
    }

    /// <summary>Data for <c>DataGrid.SelectionChanged</c>, as in WPF's <c>SelectionChangedEventArgs</c>.</summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    public sealed class DataGridSelectionChangedEventArgs<TItem>
    {
        internal DataGridSelectionChangedEventArgs(IReadOnlyList<TItem> addedItems, IReadOnlyList<TItem> removedItems)
        {
            AddedItems = addedItems;
            RemovedItems = removedItems;
        }

        /// <summary>Rows that became selected.</summary>
        public IReadOnlyList<TItem> AddedItems { get; }

        /// <summary>Rows that stopped being selected.</summary>
        public IReadOnlyList<TItem> RemovedItems { get; }
    }

    /// <summary>Data for row click events.</summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    public sealed class DataGridRowClickEventArgs<TItem>
    {
        internal DataGridRowClickEventArgs(TItem item, int rowIndex, MouseEventArgs mouseEventArgs)
        {
            Item = item;
            RowIndex = rowIndex;
            MouseEventArgs = mouseEventArgs;
        }

        /// <summary>The row's item.</summary>
        public TItem Item { get; }

        /// <summary>Zero-based index of the row in the whole (sorted) source, not just the current page.</summary>
        public int RowIndex { get; }

        /// <summary>The browser's mouse event, with modifier keys.</summary>
        public MouseEventArgs MouseEventArgs { get; }
    }

    /// <summary>Data for <c>DataGrid.CellClick</c>.</summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    public sealed class DataGridCellClickEventArgs<TItem>
    {
        internal DataGridCellClickEventArgs(TItem item, DataGridColumnBase<TItem> column, MouseEventArgs mouseEventArgs)
        {
            Item = item;
            Column = column;
            MouseEventArgs = mouseEventArgs;
        }

        /// <summary>The row's item.</summary>
        public TItem Item { get; }

        /// <summary>The clicked cell's column.</summary>
        public DataGridColumnBase<TItem> Column { get; }

        /// <summary>The browser's mouse event, with modifier keys.</summary>
        public MouseEventArgs MouseEventArgs { get; }
    }

    /// <summary>Data for <c>DataGrid.ColumnReordered</c>, as in WPF's <c>DataGridColumnEventArgs</c>.</summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    public sealed class DataGridColumnEventArgs<TItem>
    {
        internal DataGridColumnEventArgs(DataGridColumnBase<TItem> column, int displayIndex)
        {
            Column = column;
            DisplayIndex = displayIndex;
        }

        /// <summary>The column that moved.</summary>
        public DataGridColumnBase<TItem> Column { get; }

        /// <summary>The column's new zero-based position among all columns.</summary>
        public int DisplayIndex { get; }
    }
}
