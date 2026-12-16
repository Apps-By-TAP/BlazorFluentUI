namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>How rows can be selected, as in WPF's <c>DataGrid.SelectionMode</c>.</summary>
    public enum DataGridSelectionMode
    {
        /// <summary>Rows cannot be selected.</summary>
        None,
        /// <summary>One row at a time.</summary>
        Single,
        /// <summary>Several rows: Ctrl+click toggles a row, Shift+click selects a range, Ctrl+A selects all.</summary>
        Extended,
    }

    /// <summary>Which grid lines are drawn, as in WPF's <c>DataGrid.GridLinesVisibility</c>.</summary>
    public enum DataGridGridLinesVisibility
    {
        /// <summary>Lines between rows and between columns.</summary>
        All,
        /// <summary>Lines between rows only.</summary>
        Horizontal,
        /// <summary>Lines between columns only.</summary>
        Vertical,
        /// <summary>No grid lines.</summary>
        None,
    }

    /// <summary>Which headers are shown, as in WPF's <c>DataGrid.HeadersVisibility</c>. Row headers are not supported.</summary>
    public enum DataGridHeadersVisibility
    {
        /// <summary>The column header row is shown.</summary>
        Column,
        /// <summary>No header row.</summary>
        None,
    }

    /// <summary>When row details are shown, as in WPF's <c>DataGrid.RowDetailsVisibilityMode</c>, plus a toggle-button mode.</summary>
    public enum DataGridRowDetailsVisibilityMode
    {
        /// <summary>Row details are never shown.</summary>
        Collapsed,
        /// <summary>Row details are shown for every row.</summary>
        Visible,
        /// <summary>Row details are shown for selected rows.</summary>
        VisibleWhenSelected,
        /// <summary>Each row gets an expand button in its first column that shows and hides its details.</summary>
        VisibleWhenToggled,
    }

    /// <summary>Whether cell text wraps, as in WPF's <c>TextWrapping</c>.</summary>
    public enum TextWrapping
    {
        /// <summary>Text stays on one line and is cut off with an ellipsis.</summary>
        NoWrap,
        /// <summary>Text wraps onto as many lines as it needs.</summary>
        Wrap,
    }

    /// <summary>Horizontal alignment of a column's header and cells, as in WPF's <c>HorizontalAlignment</c>.</summary>
    public enum HorizontalAlignment
    {
        /// <summary>Aligned to the start (left in left-to-right layouts).</summary>
        Left,
        /// <summary>Centered.</summary>
        Center,
        /// <summary>Aligned to the end (right in left-to-right layouts).</summary>
        Right,
        /// <summary>Fills the cell; text is aligned to the start.</summary>
        Stretch,
    }
}
