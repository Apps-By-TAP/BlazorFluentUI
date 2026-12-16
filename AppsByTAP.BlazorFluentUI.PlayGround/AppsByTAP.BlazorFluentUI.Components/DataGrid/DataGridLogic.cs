#nullable enable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace AppsByTAP.BlazorFluentUI.Components.DataGrid
{
    /// <summary>A rendered row: the item, its absolute index in the sorted source, and its place in a hierarchy.</summary>
    internal readonly struct DataGridRowInfo<TItem>
    {
        public DataGridRowInfo(TItem item, int index, int depth = 0, bool hasChildren = false, bool isExpanded = false)
        {
            Item = item;
            Index = index;
            Depth = depth;
            HasChildren = hasChildren;
            IsExpanded = isExpanded;
        }

        public TItem Item { get; }
        public int Index { get; }
        public int Depth { get; }
        public bool HasChildren { get; }
        public bool IsExpanded { get; }
    }

    /// <summary>Pure selection, hierarchy and column logic, kept free of rendering so it can be unit tested.</summary>
    internal static class DataGridLogic
    {
        /// <summary>
        /// Applies a click to the selection, following WPF: in Extended mode Ctrl toggles a row, Shift selects the range
        /// from the anchor row, Ctrl+Shift adds that range, and a plain click selects only the clicked row. In Single mode
        /// Ctrl+click on the selected row clears the selection.
        /// </summary>
        /// <returns>The new selection and the new anchor index.</returns>
        public static (List<TItem> Selection, int? Anchor) ApplyClick<TItem>(
            IReadOnlyList<TItem> current,
            IReadOnlyList<DataGridRowInfo<TItem>> rows,
            DataGridRowInfo<TItem> clicked,
            int? anchorIndex,
            bool ctrl,
            bool shift,
            DataGridSelectionMode mode,
            IEqualityComparer<TItem> comparer)
        {
            switch (mode)
            {
                case DataGridSelectionMode.None:
                    return (current.ToList(), anchorIndex);

                case DataGridSelectionMode.Single:
                    if (ctrl && current.Contains(clicked.Item, comparer))
                    {
                        return (new List<TItem>(), clicked.Index);
                    }

                    return (new List<TItem> { clicked.Item }, clicked.Index);
            }

            if (shift && anchorIndex is int anchor)
            {
                var low = Math.Min(anchor, clicked.Index);
                var high = Math.Max(anchor, clicked.Index);
                var range = rows.Where(row => row.Index >= low && row.Index <= high).Select(row => row.Item).ToList();

                if (ctrl)
                {
                    var union = current.ToList();
                    union.AddRange(range.Where(item => !union.Contains(item, comparer)));
                    return (union, anchor);
                }

                return (range, anchor);
            }

            if (ctrl)
            {
                var toggled = current.ToList();
                var existing = toggled.FindIndex(item => comparer.Equals(item, clicked.Item));

                if (existing >= 0)
                {
                    toggled.RemoveAt(existing);
                }
                else
                {
                    toggled.Add(clicked.Item);
                }

                return (toggled, clicked.Index);
            }

            return (new List<TItem> { clicked.Item }, clicked.Index);
        }

        /// <summary>
        /// Flattens a hierarchy into display rows: each level is sorted on its own, children follow their parent, and
        /// children of collapsed rows are left out.
        /// </summary>
        public static List<DataGridRowInfo<TItem>> FlattenHierarchy<TItem>(
            IEnumerable<TItem> roots,
            Func<TItem, IEnumerable<TItem>?> getChildren,
            Func<TItem, bool> isExpanded,
            Func<IEnumerable<TItem>, IEnumerable<TItem>> sortLevel)
        {
            var result = new List<DataGridRowInfo<TItem>>();
            AddLevel(roots, 0);
            return result;

            void AddLevel(IEnumerable<TItem> items, int depth)
            {
                foreach (var item in sortLevel(items))
                {
                    var children = getChildren(item)?.ToList();
                    var hasChildren = children is { Count: > 0 };
                    var expanded = hasChildren && isExpanded(item);
                    result.Add(new DataGridRowInfo<TItem>(item, result.Count, depth, hasChildren, expanded));

                    if (expanded)
                    {
                        AddLevel(children!, depth + 1);
                    }
                }
            }
        }

        /// <summary>
        /// Orders columns: those with a <c>DisplayIndex</c> go to that position, the rest keep declaration order.
        /// </summary>
        public static List<T> OrderByDisplayIndex<T>(IReadOnlyList<T> columns, Func<T, int?> displayIndex)
        {
            var result = columns.Where(column => displayIndex(column) is null).ToList();

            foreach (var column in columns.Where(column => displayIndex(column) is not null).OrderBy(column => displayIndex(column)))
            {
                result.Insert(Math.Clamp(displayIndex(column)!.Value, 0, result.Count), column);
            }

            return result;
        }

        /// <summary>
        /// Moves <paramref name="source"/> next to <paramref name="target"/> in <paramref name="order"/>; frozen positions
        /// at either end (<paramref name="frozenStart"/>, <paramref name="frozenEnd"/>) never change.
        /// </summary>
        /// <returns>True when the order changed.</returns>
        public static bool MoveColumn<T>(List<T> order, T source, int targetIndex, int frozenStart, int frozenEnd) where T : class
        {
            var from = order.IndexOf(source);
            var firstMovable = Math.Clamp(frozenStart, 0, order.Count);
            var lastMovable = order.Count - 1 - Math.Clamp(frozenEnd, 0, order.Count);

            if (from < firstMovable || from > lastMovable)
            {
                return false;
            }

            targetIndex = Math.Clamp(targetIndex, firstMovable, lastMovable);

            if (targetIndex == from)
            {
                return false;
            }

            order.RemoveAt(from);
            order.Insert(targetIndex, source);
            return true;
        }

        /// <summary>The public, readable, simple-typed properties of <paramref name="type"/> that get auto-generated columns.</summary>
        public static List<PropertyInfo> GetAutoGeneratedProperties(Type type)
            => type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(property => property.CanRead && property.GetIndexParameters().Length == 0 && IsSimpleType(property.PropertyType))
                .Where(property => property.GetCustomAttribute<BrowsableAttribute>()?.Browsable != false)
                .Where(property => property.GetCustomAttribute<DisplayAttribute>()?.GetAutoGenerateField() != false)
                .OrderBy(property => property.GetCustomAttribute<DisplayAttribute>()?.GetOrder() ?? 10000)
                .ToList();

        /// <summary>The header for a property: <c>[Display(Name)]</c>, then <c>[DisplayName]</c>, then the property name.</summary>
        public static string GetHeader(MemberInfo member)
            => member.GetCustomAttribute<DisplayAttribute>()?.GetName()
               ?? member.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName
               ?? member.Name;

        internal static bool IsSimpleType(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;
            return type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal) || type == typeof(DateTime)
                   || type == typeof(DateTimeOffset) || type == typeof(TimeSpan) || type == typeof(Guid) || type == typeof(DateOnly)
                   || type == typeof(TimeOnly);
        }

        /// <summary>The page buttons to show: a window of <paramref name="buttonCount"/> pages around the current one.</summary>
        public static (int First, int Last) GetPageWindow(int pageIndex, int pageCount, int buttonCount)
        {
            buttonCount = Math.Max(1, buttonCount);

            if (pageCount <= buttonCount)
            {
                return (0, Math.Max(0, pageCount - 1));
            }

            var first = Math.Max(0, pageIndex - (buttonCount / 2));
            var last = first + buttonCount - 1;

            if (last >= pageCount)
            {
                last = pageCount - 1;
                first = last - buttonCount + 1;
            }

            return (first, last);
        }
    }

    /// <summary>Compares items by the grid's <c>ItemKey</c>.</summary>
    internal sealed class ItemKeyComparer<TItem> : IEqualityComparer<TItem>
    {
        private readonly Func<TItem, object?> _key;

        public ItemKeyComparer(Func<TItem, object?> key)
        {
            _key = key;
        }

        public bool Equals(TItem? x, TItem? y)
        {
            if (x is null || y is null)
            {
                return x is null && y is null;
            }

            return Equals(_key(x), _key(y));
        }

        public int GetHashCode(TItem obj) => obj is null ? 0 : _key(obj)?.GetHashCode() ?? 0;
    }
}
