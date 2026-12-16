#nullable enable

using AppsByTAP.BlazorFluentUI.Components.Icon;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using System;
using System.Linq.Expressions;

namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>
    /// A read-only column that shows a bound <see cref="bool"/> as a check box, as WPF's <c>DataGridCheckBoxColumn</c>
    /// with <c>IsReadOnly</c>. It sorts by the value. Use a template column for an editable check box.
    /// </summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    public partial class DataGridCheckBoxColumn<TItem> : DataGridColumnBase<TItem>
    {
        private Expression<Func<TItem, bool>>? _lastBinding;
        private Func<TItem, bool>? _getter;
        private DataGridSort<TItem>? _sort;
        private string? _defaultHeader;

        /// <summary>The bound value: <c>Binding="x => x.IsActive"</c>.</summary>
        [Parameter, EditorRequired]
        public Expression<Func<TItem, bool>> Binding { get; set; } = default!;

        /// <inheritdoc />
        public override DataGridSort<TItem>? SortBy
        {
            get => _sort;
            set { }
        }

        /// <inheritdoc />
        protected internal override string? DefaultHeader => _defaultHeader;

        /// <inheritdoc />
        protected override void OnInitialized()
        {
            base.OnInitialized();

            if (HorizontalContentAlignment == HorizontalAlignment.Left)
            {
                HorizontalContentAlignment = HorizontalAlignment.Center;
            }
        }

        /// <inheritdoc />
        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            if (Binding is null)
            {
                throw new InvalidOperationException($"{nameof(DataGridCheckBoxColumn<TItem>)} requires a {nameof(Binding)}.");
            }

            if (!ReferenceEquals(_lastBinding, Binding))
            {
                _lastBinding = Binding;
                _getter = Binding.Compile();
                _sort = DataGridSort<TItem>.ByAscending(Binding);
                _defaultHeader = Binding.Body is MemberExpression member ? DataGridLogic.GetHeader(member.Member) : null;
            }
        }

        /// <inheritdoc />
        protected internal override void CellContent(RenderTreeBuilder builder, TItem item)
        {
            var value = _getter?.Invoke(item) ?? false;
            var strings = Context?.Grid.Strings ?? new DataGridStrings();

            builder.OpenElement(0, "span");
            builder.AddAttribute(1, "class", value ? "dg-checkbox dg-checked" : "dg-checkbox");
            builder.AddAttribute(2, "role", "checkbox");
            builder.AddAttribute(3, "aria-checked", value ? "true" : "false");
            builder.AddAttribute(4, "aria-readonly", "true");
            builder.AddAttribute(5, "aria-label", value ? strings.Yes : strings.No);

            if (value)
            {
                builder.OpenComponent<Icon.Icon>(6);
                builder.AddAttribute(7, nameof(Icon.Icon.IconType), IconTypes.CheckMark);
                builder.CloseComponent();
            }

            builder.CloseElement();
        }

        /// <inheritdoc />
        protected internal override string? GetCellText(TItem item)
        {
            var strings = Context?.Grid.Strings ?? new DataGridStrings();
            return (_getter?.Invoke(item) ?? false) ? strings.Yes : strings.No;
        }
    }
}
