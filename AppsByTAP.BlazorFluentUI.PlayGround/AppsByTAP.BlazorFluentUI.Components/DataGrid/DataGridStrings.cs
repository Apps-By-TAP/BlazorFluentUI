namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>
    /// The text a <c>DataGrid</c> shows or announces. Pass an instance to <c>DataGrid.Strings</c> to translate it;
    /// <c>{0}</c> is replaced by the column header where a format is used.
    /// </summary>
    public class DataGridStrings
    {
        /// <summary>Shown when there are no rows.</summary>
        public string EmptyText { get; set; } = "No data to show.";

        /// <summary>Shown next to the spinner while data loads.</summary>
        public string LoadingText { get; set; } = "Loading…";

        /// <summary>Shown when loading failed and there is no <c>ErrorContent</c>.</summary>
        public string ErrorText { get; set; } = "The data could not be loaded.";

        /// <summary>Accessible name of a header's options button.</summary>
        public string ColumnOptionsFormat { get; set; } = "{0} column options";

        /// <summary>Header menu item.</summary>
        public string SortAscending { get; set; } = "Sort ascending";

        /// <summary>Header menu item.</summary>
        public string SortDescending { get; set; } = "Sort descending";

        /// <summary>Header menu item that adds the column to the current sort.</summary>
        public string AddToSort { get; set; } = "Add to sort";

        /// <summary>Header menu item.</summary>
        public string RemoveSort { get; set; } = "Remove sort";

        /// <summary>Header menu item that clears the sort of every column.</summary>
        public string ClearSort { get; set; } = "Clear all sorting";

        /// <summary>Header menu item that opens <c>ColumnOptions</c>.</summary>
        public string Filter { get; set; } = "Filter…";

        /// <summary>Header menu item.</summary>
        public string WidenColumn { get; set; } = "Widen column";

        /// <summary>Header menu item.</summary>
        public string NarrowColumn { get; set; } = "Narrow column";

        /// <summary>Header menu item.</summary>
        public string ResetColumnWidths { get; set; } = "Reset column widths";

        /// <summary>Header menu item.</summary>
        public string MoveColumnLeft { get; set; } = "Move left";

        /// <summary>Header menu item.</summary>
        public string MoveColumnRight { get; set; } = "Move right";

        /// <summary>Header menu item.</summary>
        public string MoveColumnToStart { get; set; } = "Move to start";

        /// <summary>Header menu item.</summary>
        public string MoveColumnToEnd { get; set; } = "Move to end";

        /// <summary>Accessible name of the row-details expand button.</summary>
        public string ToggleRowDetails { get; set; } = "Show details";

        /// <summary>Accessible name of a hierarchy expand button.</summary>
        public string ToggleChildRows { get; set; } = "Show child rows";

        /// <summary>Accessible name of the select-all checkbox.</summary>
        public string SelectAll { get; set; } = "Select all rows";

        /// <summary>Accessible name of a row's selection checkbox.</summary>
        public string SelectRow { get; set; } = "Select row";

        /// <summary>Announced after sorting; {0} is the header, {1} the direction text.</summary>
        public string SortedAnnouncementFormat { get; set; } = "Sorted by {0}, {1}";

        /// <summary>Direction text used in announcements.</summary>
        public string Ascending { get; set; } = "ascending";

        /// <summary>Direction text used in announcements.</summary>
        public string Descending { get; set; } = "descending";

        /// <summary>Announced when sorting is cleared.</summary>
        public string SortClearedAnnouncement { get; set; } = "Sorting removed";

        /// <summary>Read-only checkbox cell text for true.</summary>
        public string Yes { get; set; } = "Yes";

        /// <summary>Read-only checkbox cell text for false.</summary>
        public string No { get; set; } = "No";
    }
}
