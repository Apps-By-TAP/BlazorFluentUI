// Adapted from Microsoft Fluent UI Blazor's SelectColumn (MIT License,
// Copyright (c) Microsoft Corporation). See THIRD-PARTY-NOTICES.md.

#nullable enable

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>
    /// A column of check boxes that select rows, with a select-all box in the header in <c>Extended</c> mode.
    /// It uses the grid's selection, so <c>SelectedItem</c> and <c>SelectedItems</c> stay in step. Clicking a box toggles
    /// its row without clearing the others in <c>Extended</c> mode.
    /// </summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    public partial class DataGridSelectColumn<TItem> : DataGridColumnBase<TItem>
    {
        /// <summary>Creates the column with a narrow default width.</summary>
        public DataGridSelectColumn()
        {
            Width = "48px";
            MinWidth = "48px";
            HorizontalContentAlignment = HorizontalAlignment.Center;
            CanUserResize = false;
        }

        /// <inheritdoc />
        protected internal override bool IsInteractive => true;

        /// <inheritdoc />
        protected internal override void HeaderContent(RenderTreeBuilder builder)
        {
            var grid = Context?.Grid;

            if (grid is null || grid.SelectionMode != DataGridSelectionMode.Extended)
            {
                builder.OpenElement(0, "span");
                builder.AddAttribute(1, "class", "dg-visually-hidden");
                builder.AddContent(2, Header ?? grid?.Strings.SelectRow);
                builder.CloseElement();
                return;
            }

            var state = grid.AllRowsSelectedState();
            RenderBox(builder, 10, state, grid.Strings.SelectAll, EventCallback.Factory.Create<MouseEventArgs>(this, grid.ToggleSelectAllAsync));
        }

        /// <inheritdoc />
        protected internal override void CellContent(RenderTreeBuilder builder, TItem item)
        {
            var grid = Context?.Grid;

            if (grid is null || grid.SelectionMode == DataGridSelectionMode.None)
            {
                return;
            }

            RenderBox(builder, 20, grid.IsItemSelected(item), grid.Strings.SelectRow,
                EventCallback.Factory.Create<MouseEventArgs>(this, () => grid.ToggleItemSelectionAsync(item)));
        }

        private static void RenderBox(RenderTreeBuilder builder, int sequence, bool? isChecked, string label, EventCallback<MouseEventArgs> onClick)
        {
            builder.OpenElement(sequence, "span");
            builder.AddAttribute(sequence + 1, "class", isChecked switch
            {
                true => "dg-checkbox dg-checked dg-selectable",
                null => "dg-checkbox dg-indeterminate dg-selectable",
                _ => "dg-checkbox dg-selectable",
            });
            builder.AddAttribute(sequence + 2, "role", "checkbox");
            builder.AddAttribute(sequence + 3, "aria-checked", isChecked switch { true => "true", null => "mixed", _ => "false" });
            builder.AddAttribute(sequence + 4, "aria-label", label);
            builder.AddAttribute(sequence + 5, "onclick", onClick);
            builder.AddEventStopPropagationAttribute(sequence + 6, "onclick", true);

            if (isChecked == true)
            {
                builder.OpenComponent<Icon.Icon>(sequence + 7);
                builder.AddAttribute(sequence + 8, nameof(Icon.Icon.IconType), Icon.IconTypes.CheckMark);
                builder.CloseComponent();
            }

            builder.CloseElement();
        }
    }
}
