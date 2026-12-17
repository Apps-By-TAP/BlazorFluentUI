using System;
using System.Collections.Generic;
using System.Linq;

namespace AppsByTAP.BlazorFluentUI.Components.DropDown
{
    /// <summary>Matching and keyboard rules for the editable DropDown, shared with its tests.</summary>
    internal static class DropDownFilterLogic
    {
        internal static bool Matches(string itemText, string filter, DropDownFilterMode mode)
        {
            if (mode == DropDownFilterMode.None || string.IsNullOrWhiteSpace(filter))
            {
                return true;
            }

            itemText ??= string.Empty;
            filter = filter.Trim();

            return mode == DropDownFilterMode.StartsWith
                ? itemText.StartsWith(filter, StringComparison.CurrentCultureIgnoreCase)
                : itemText.Contains(filter, StringComparison.CurrentCultureIgnoreCase);
        }

        /// <summary>
        /// The entries to list. Headers are kept only while nothing is typed, because a header with its items filtered away means nothing.
        /// </summary>
        internal static List<DropDownItem<T>> Filter<T>(IEnumerable<DropDownItem<T>> items, Func<T, string> text, string filter, DropDownFilterMode mode)
        {
            bool filtering = mode != DropDownFilterMode.None && !string.IsNullOrWhiteSpace(filter);

            return (items ?? Enumerable.Empty<DropDownItem<T>>())
                .Where(item => item.Type == DropDownItemType.Header
                    ? !filtering
                    : Matches(text(item.Item), filter, mode))
                .ToList();
        }

        /// <summary>The first selectable entry whose text starts with <paramref name="typed"/>, for FilterMode None; -1 when none does.</summary>
        internal static int FirstStartingWith<T>(IReadOnlyList<DropDownItem<T>> entries, Func<T, string> text, string typed)
        {
            if (string.IsNullOrWhiteSpace(typed))
            {
                return -1;
            }

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Type == DropDownItemType.Item
                    && (text(entries[i].Item) ?? string.Empty).StartsWith(typed.Trim(), StringComparison.CurrentCultureIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Moves the highlight by <paramref name="delta"/>, skipping headers and stopping at either end.</summary>
        internal static int MoveHighlight<T>(IReadOnlyList<DropDownItem<T>> entries, int current, int delta)
        {
            int index = current;

            if (current < 0)
            {
                index = delta > 0 ? -1 : entries.Count;
            }

            for (int next = index + delta; next >= 0 && next < entries.Count; next += delta)
            {
                if (entries[next].Type == DropDownItemType.Item)
                {
                    return next;
                }
            }

            return current;
        }

        /// <summary>The item whose text equals <paramref name="text"/>, ignoring case, so typing an item's name selects it.</summary>
        internal static bool TryFindExact<T>(IEnumerable<DropDownItem<T>> items, Func<T, string> text, string typed, out T found)
        {
            found = default;

            if (string.IsNullOrWhiteSpace(typed) || items == null)
            {
                return false;
            }

            foreach (var item in items)
            {
                if (item.Type == DropDownItemType.Item
                    && string.Equals((text(item.Item) ?? string.Empty).Trim(), typed.Trim(), StringComparison.CurrentCultureIgnoreCase))
                {
                    found = item.Item;
                    return true;
                }
            }

            return false;
        }

        /// <summary>Splits text typed into a tag box at commas: the finished parts and what is still being typed.</summary>
        internal static (List<string> Complete, string Remainder) SplitAtCommas(string text)
        {
            var complete = new List<string>();

            if (string.IsNullOrEmpty(text) || !text.Contains(','))
            {
                return (complete, text ?? string.Empty);
            }

            string[] parts = text.Split(',');

            for (int i = 0; i < parts.Length - 1; i++)
            {
                if (!string.IsNullOrWhiteSpace(parts[i]))
                {
                    complete.Add(parts[i].Trim());
                }
            }

            return (complete, parts[^1].TrimStart());
        }
    }
}
