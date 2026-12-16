using System.ComponentModel;

namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>
    /// A property path and a direction to sort by, with the same shape as WPF's <c>System.ComponentModel.SortDescription</c>
    /// (which is not available outside WPF). Used to build server-side queries from a grid's sort.
    /// </summary>
    public readonly struct SortDescription
    {
        /// <summary>Creates a sort description.</summary>
        public SortDescription(string propertyName, ListSortDirection direction)
        {
            PropertyName = propertyName;
            Direction = direction;
        }

        /// <summary>The property path, such as <c>"Address.City"</c>.</summary>
        public string PropertyName { get; }

        /// <summary>The sort direction.</summary>
        public ListSortDirection Direction { get; }

        /// <inheritdoc />
        public override string ToString() => $"{PropertyName} {(Direction == ListSortDirection.Ascending ? "asc" : "desc")}";
    }
}
