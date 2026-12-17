using System.Collections.Generic;

namespace AppsByTAP.BlazorFluentUI.Components.Accordion
{
    /// <summary>The open/closed rules of an Accordion, kept apart from rendering so they can be tested.</summary>
    internal static class AccordionLogic
    {
        /// <summary>
        /// The open state of every item after the user clicks item <paramref name="index"/>.
        /// In single mode opening an item closes the others. With <paramref name="allowCollapseAll"/> false,
        /// clicking the only open item leaves it open.
        /// </summary>
        public static bool[] Toggle(IReadOnlyList<bool> open, int index, bool allowMultipleOpen, bool allowCollapseAll)
        {
            var result = new bool[open.Count];

            for (var i = 0; i < open.Count; i++)
            {
                result[i] = open[i];
            }

            if (index < 0 || index >= open.Count)
            {
                return result;
            }

            if (open[index])
            {
                if (!allowCollapseAll && CountOpen(open) == 1)
                {
                    return result;
                }

                result[index] = false;
                return result;
            }

            if (!allowMultipleOpen)
            {
                for (var i = 0; i < result.Length; i++)
                {
                    result[i] = false;
                }
            }

            result[index] = true;
            return result;
        }

        /// <summary>
        /// The open state after SelectedIndex is set from outside: that item opens and, in single mode,
        /// the others close. -1 closes all in single mode and changes nothing in multiple mode.
        /// </summary>
        public static bool[] Select(IReadOnlyList<bool> open, int selectedIndex, bool allowMultipleOpen)
        {
            var result = new bool[open.Count];

            for (var i = 0; i < open.Count; i++)
            {
                result[i] = allowMultipleOpen ? open[i] : false;
            }

            if (selectedIndex >= 0 && selectedIndex < open.Count)
            {
                result[selectedIndex] = true;
            }

            return result;
        }

        /// <summary>
        /// The SelectedIndex to report: the item just opened, otherwise the first open item, otherwise -1.
        /// </summary>
        public static int SelectedIndex(IReadOnlyList<bool> open, int lastToggled)
        {
            if (lastToggled >= 0 && lastToggled < open.Count && open[lastToggled])
            {
                return lastToggled;
            }

            for (var i = 0; i < open.Count; i++)
            {
                if (open[i])
                {
                    return i;
                }
            }

            return -1;
        }

        private static int CountOpen(IReadOnlyList<bool> open)
        {
            var count = 0;

            foreach (var value in open)
            {
                if (value)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
