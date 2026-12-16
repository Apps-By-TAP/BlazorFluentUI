// Adapted from Microsoft Fluent UI Blazor's PropertyColumn (MIT License,
// Copyright (c) Microsoft Corporation). See THIRD-PARTY-NOTICES.md.

#nullable enable

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;

namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>
    /// A column that shows the text of a bound value, as WPF's <c>DataGridTextColumn</c>. The header defaults to the
    /// property's <c>[Display(Name)]</c> or name, and the column sorts by the bound value.
    /// </summary>
    /// <typeparam name="TItem">The type of data represented by each row.</typeparam>
    /// <typeparam name="TValue">The type of the bound value.</typeparam>
    public partial class DataGridTextColumn<TItem, TValue> : DataGridColumnBase<TItem>
    {
        private Expression<Func<TItem, TValue>>? _lastBinding;
        private string? _lastFormat;
        private IComparer<TValue>? _lastComparer;
        private Func<TItem, TValue>? _getter;
        private DataGridSort<TItem>? _sort;
        private string? _defaultHeader;

        /// <summary>The bound value, the Blazor form of WPF's <c>{Binding Path}</c>: <c>Binding="x => x.Name"</c>.</summary>
        [Parameter, EditorRequired]
        public Expression<Func<TItem, TValue>> Binding { get; set; } = default!;

        /// <summary>A format such as <c>"C2"</c>, <c>"d"</c> or <c>"{0:N0} kg"</c>, as WPF's <c>StringFormat</c>.</summary>
        [Parameter]
        public string? StringFormat { get; set; }

        /// <summary>Compares values when sorting.</summary>
        [Parameter]
        public IComparer<TValue>? Comparer { get; set; }

        /// <summary>The culture used to format values. Defaults to the current culture.</summary>
        [Parameter]
        public CultureInfo? Culture { get; set; }

        /// <inheritdoc />
        public override DataGridSort<TItem>? SortBy
        {
            get => _sort;
            set { }
        }

        /// <inheritdoc />
        protected internal override string? DefaultHeader => _defaultHeader;

        /// <inheritdoc />
        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            if (Binding is null)
            {
                throw new InvalidOperationException($"{nameof(DataGridTextColumn<TItem, TValue>)} requires a {nameof(Binding)}.");
            }

            if (!ReferenceEquals(_lastBinding, Binding) || !ReferenceEquals(_lastComparer, Comparer) || _lastFormat != StringFormat)
            {
                _lastBinding = Binding;
                _lastComparer = Comparer;
                _lastFormat = StringFormat;
                _getter = Binding.Compile();
                _sort = Comparer is null ? DataGridSort<TItem>.ByAscending(Binding) : DataGridSort<TItem>.ByAscending(Binding, Comparer);
                _defaultHeader = Binding.Body is MemberExpression member ? DataGridLogic.GetHeader(member.Member) : null;
            }
        }

        /// <inheritdoc />
        protected internal override void CellContent(RenderTreeBuilder builder, TItem item) => builder.AddContent(0, GetCellText(item));

        /// <inheritdoc />
        protected internal override string? GetCellText(TItem item)
            => _getter is null ? null : FormatValue(_getter(item), StringFormat, Culture ?? CultureInfo.CurrentCulture);

        /// <summary>Formats a value the way WPF's <c>StringFormat</c> does; enums use their <c>[Display(Name)]</c>.</summary>
        internal static string? FormatValue(object? value, string? format, IFormatProvider culture)
        {
            if (value is null)
            {
                return null;
            }

            if (!string.IsNullOrEmpty(format))
            {
                if (format!.Contains("{0", StringComparison.Ordinal))
                {
                    return string.Format(culture, format, value);
                }

                if (value is IFormattable formattable)
                {
                    return formattable.ToString(format, culture);
                }
            }

            if (value is Enum enumValue)
            {
                var member = enumValue.GetType().GetField(enumValue.ToString());
                return member?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? enumValue.ToString();
            }

            return value is IFormattable plain ? plain.ToString(null, culture) : value.ToString();
        }
    }
}
