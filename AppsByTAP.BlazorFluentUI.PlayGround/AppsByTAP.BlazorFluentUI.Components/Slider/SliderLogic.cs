using System;
using System.Collections.Generic;

namespace AppsByTAP.BlazorFluentUI.Components.Slider
{
    /// <summary>Value rules shared by Slider and its tests.</summary>
    internal static class SliderLogic
    {
        /// <summary>The largest number of tick marks drawn, so a tiny TickFrequency cannot flood the page.</summary>
        internal const int MaxTicks = 200;

        /// <summary>Returns min and max in order, so a reversed range does not break the math.</summary>
        internal static (double Min, double Max) Range(double min, double max) => min <= max ? (min, max) : (max, min);

        /// <summary>The distance between values the thumb can stop at; ticks win when IsSnapToTickEnabled is set.</summary>
        internal static double Step(SliderType type, double incrementAmount, bool snapToTick, double tickFrequency)
        {
            double step = snapToTick && tickFrequency > 0 ? tickFrequency : incrementAmount;

            if (step <= 0)
            {
                step = type == SliderType.Whole ? 1 : 0.1;
            }

            return type == SliderType.Whole ? Math.Max(1, Math.Round(step)) : step;
        }

        /// <summary>Clamps to the range, snaps to the nearest step from the minimum, and rounds.</summary>
        internal static double Normalize(double value, double min, double max, double step, SliderType type, int roundingPlaces)
        {
            (min, max) = Range(min, max);

            if (double.IsNaN(value))
            {
                value = min;
            }

            value = Math.Clamp(value, min, max);

            if (step > 0)
            {
                value = min + Math.Round((value - min) / step, MidpointRounding.AwayFromZero) * step;

                // The last step can land past the maximum when the range is not a multiple of the step.
                if (value > max)
                {
                    value -= step;
                }

                value = Math.Clamp(value, min, max);
            }

            int places = type == SliderType.Whole ? 0 : Math.Clamp(roundingPlaces, 0, 15);
            return Math.Round(value, places, MidpointRounding.AwayFromZero);
        }

        /// <summary>Keeps a range thumb from crossing the other one: it stops where the other thumb is.</summary>
        internal static (double Start, double End) MoveThumb(bool movingStart, double proposed, double start, double end)
        {
            if (start > end)
            {
                (start, end) = (end, start);
            }

            return movingStart ? (Math.Min(proposed, end), end) : (start, Math.Max(proposed, start));
        }

        /// <summary>Position of a value along the track, 0 to 100.</summary>
        internal static double Percent(double value, double min, double max)
        {
            (min, max) = Range(min, max);
            return max - min <= 0 ? 0 : Math.Clamp((value - min) / (max - min) * 100, 0, 100);
        }

        /// <summary>Tick values from the minimum to the maximum, both ends included.</summary>
        internal static IReadOnlyList<double> Ticks(double min, double max, double tickFrequency)
        {
            (min, max) = Range(min, max);
            var ticks = new List<double>();

            if (tickFrequency <= 0 || max - min <= 0 || (max - min) / tickFrequency > MaxTicks)
            {
                return ticks;
            }

            for (int i = 0; ; i++)
            {
                double tick = min + i * tickFrequency;

                // Allow for floating-point drift on the last tick.
                if (tick > max + tickFrequency * 1e-9)
                {
                    break;
                }

                ticks.Add(Math.Min(tick, max));
            }

            if (ticks[^1] < max)
            {
                ticks.Add(max);
            }

            return ticks;
        }
    }
}
