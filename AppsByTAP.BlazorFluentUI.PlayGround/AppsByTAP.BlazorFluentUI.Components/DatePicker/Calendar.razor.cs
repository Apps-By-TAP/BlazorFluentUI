using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace AppsByTAP.BlazorFluentUI.Components.DatePicker
{
    public partial class Calendar : BaseComponentViewModel, IAsyncDisposable
    {
        [Inject] IJSRuntime JSRuntime { get; set; }

        [Parameter]
        public DateTime? SelectedDate { get; set; }
        [Parameter]
        public EventCallback<DateTime?> SelectedDateChanged { get; set; }
        [Parameter]
        public DateTime? DisplayDate { get; set; }
        [Parameter]
        public EventCallback<DateTime?> DisplayDateChanged { get; set; }
        [Parameter]
        public DateTime? DisplayDateStart { get; set; }
        [Parameter]
        public DateTime? DisplayDateEnd { get; set; }
        [Parameter]
        public IEnumerable<CalendarDateRange> BlackoutDates { get; set; }
        [Parameter]
        public CalendarMode DisplayMode { get; set; } = CalendarMode.Month;
        [Parameter]
        public EventCallback<CalendarMode> DisplayModeChanged { get; set; }
        [Parameter]
        public DayOfWeek? FirstDayOfWeek { get; set; }
        [Parameter]
        public bool IsTodayHighlighted { get; set; } = true;
        [Parameter]
        public CultureInfo Culture { get; set; }
        [Parameter]
        public bool Disabled { get; set; }
        [Parameter]
        public EventCallback<DateTime> OnDateActivated { get; set; }

        private const string ImportPath = "./_content/AppsByTAP.BlazorFluentUI.Components/js/Calendar.js";
        private Task<IJSObjectReference> _module;
        private Task<IJSObjectReference> Module => _module ??= JSRuntime.InvokeAsync<IJSObjectReference>("import", ImportPath).AsTask();

        private readonly string _titleId = $"calendar-title-{Guid.NewGuid():N}";
        private ElementReference _root;
        private bool _focusRequested;

        // The day the keyboard is on. Its month (or year, or decade) is what the calendar shows.
        private DateTime _focusDate;
        private CalendarMode _mode;

        // The last values the parent passed in, so that a re-render does not undo the user's navigation.
        private bool _initialized;
        private DateTime? _lastSelectedDate;
        private DateTime? _lastDisplayDate;
        private CalendarMode _lastDisplayMode;

        private CultureInfo FormattingCulture => CalendarDateLogic.GetGregorianCulture(Culture);

        private IEnumerable<DayOfWeek> WeekDays
        {
            get
            {
                var first = (int)CalendarDateLogic.GetFirstDayOfWeek(FirstDayOfWeek, FormattingCulture);

                return Enumerable.Range(0, 7).Select(offset => (DayOfWeek)((first + offset) % 7));
            }
        }

        private string Title => _mode switch
        {
            CalendarMode.Month => _focusDate.ToString("Y", FormattingCulture),
            CalendarMode.Year => _focusDate.ToString("yyyy", FormattingCulture),
            _ => $"{Math.Max(1, CalendarDateLogic.GetDecadeStart(_focusDate.Year))} - {Math.Min(9999, CalendarDateLogic.GetDecadeStart(_focusDate.Year) + 9)}"
        };

        private string PeriodName => _mode switch
        {
            CalendarMode.Month => "month",
            CalendarMode.Year => "year",
            _ => "decade"
        };

        private string PreviousLabel => $"Previous {PeriodName}";

        private string NextLabel => $"Next {PeriodName}";

        protected override void OnParametersSet()
        {
            var selected = CalendarDateLogic.Normalize(SelectedDate);
            var display = CalendarDateLogic.Normalize(DisplayDate);

            if (!_initialized)
            {
                _initialized = true;
                _focusDate = display ?? selected ?? DateTime.Today;
                _mode = DisplayMode;
            }
            else
            {
                if (display.HasValue && display != _lastDisplayDate)
                {
                    _focusDate = display.Value;
                }
                else if (selected.HasValue && selected != _lastSelectedDate)
                {
                    _focusDate = selected.Value;
                }

                if (DisplayMode != _lastDisplayMode)
                {
                    _mode = DisplayMode;
                }
            }

            _lastSelectedDate = selected;
            _lastDisplayDate = display;
            _lastDisplayMode = DisplayMode;
            _focusDate = Clamp(_focusDate);
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var module = await Module;
                await module.InvokeVoidAsync("attach", _root);
            }

            if (_focusRequested)
            {
                _focusRequested = false;
                var module = await Module;
                await module.InvokeVoidAsync("focusActive", _root);
            }
        }

        private DateTime Clamp(DateTime date) => CalendarDateLogic.Clamp(date, DisplayDateStart, DisplayDateEnd);

        private async Task SetFocusDateAsync(DateTime date)
        {
            var previous = _focusDate;
            _focusDate = Clamp(date);

            if (previous.Year != _focusDate.Year || previous.Month != _focusDate.Month)
            {
                await DisplayDateChanged.InvokeAsync(_focusDate);
            }
        }

        private async Task SetModeAsync(CalendarMode mode)
        {
            if (_mode == mode)
            {
                return;
            }

            _mode = mode;
            await DisplayModeChanged.InvokeAsync(mode);
        }

        private Task ZoomOutFromHeaderAsync() =>
            _mode == CalendarMode.Decade ? Task.CompletedTask : SetModeAsync(_mode + 1);

        private async Task SelectDayAsync(DateTime day)
        {
            if (Disabled || !CalendarDateLogic.IsSelectable(day, DisplayDateStart, DisplayDateEnd, BlackoutDates))
            {
                return;
            }

            _focusRequested = true;
            var previous = _focusDate;
            _focusDate = day;

            if (CalendarDateLogic.Normalize(SelectedDate) != day)
            {
                SelectedDate = day;
                _lastSelectedDate = day;
                await SelectedDateChanged.InvokeAsync(day);
            }

            if (previous.Year != day.Year || previous.Month != day.Month)
            {
                await DisplayDateChanged.InvokeAsync(day);
            }

            await OnDateActivated.InvokeAsync(day);
        }

        private async Task SelectPeriodAsync(DateTime date, CalendarMode next)
        {
            _focusRequested = true;
            await SetFocusDateAsync(date);
            await SetModeAsync(next);
        }

        // Previous and next move by a month, a year or a decade.
        private DateTime AddPeriods(int count) => _mode switch
        {
            CalendarMode.Month => CalendarDateLogic.AddMonths(_focusDate, count),
            CalendarMode.Year => CalendarDateLogic.AddYears(_focusDate, count),
            _ => CalendarDateLogic.AddYears(_focusDate, count * 10)
        };

        private bool CanMove(int direction)
        {
            var (min, max) = CalendarDateLogic.GetRange(DisplayDateStart, DisplayDateEnd);
            var year = _focusDate.Year;
            var month = _focusDate.Month;
            var decade = CalendarDateLogic.GetDecadeStart(year);

            return _mode switch
            {
                CalendarMode.Month => direction < 0
                    ? new DateTime(year, month, 1) > min
                    : new DateTime(year, month, DateTime.DaysInMonth(year, month)) < max,
                CalendarMode.Year => direction < 0 ? year > min.Year : year < max.Year,
                _ => direction < 0 ? decade > min.Year : decade + 9 < max.Year
            };
        }

        private async Task MovePeriodAsync(int direction)
        {
            if (!Disabled && CanMove(direction))
            {
                await SetFocusDateAsync(AddPeriods(direction));
            }
        }

        private async Task OnGridKeyDownAsync(KeyboardEventArgs e)
        {
            if (Disabled || e.AltKey || e.MetaKey)
            {
                return;
            }

            if (e.CtrlKey)
            {
                await ZoomWithKeyboardAsync(e.Key);
                return;
            }

            var rowLength = _mode == CalendarMode.Month ? 7 : 4;
            DateTime? target = e.Key switch
            {
                "ArrowLeft" => Step(-1),
                "ArrowRight" => Step(1),
                "ArrowUp" => Step(-rowLength),
                "ArrowDown" => Step(rowLength),
                "Home" => PeriodStart(),
                "End" => PeriodEnd(),
                "PageUp" => Page(-1, e.ShiftKey),
                "PageDown" => Page(1, e.ShiftKey),
                _ => null
            };

            if (target.HasValue)
            {
                _focusRequested = true;
                await SetFocusDateAsync(target.Value);
            }
        }

        private async Task ZoomWithKeyboardAsync(string key)
        {
            if (key == "ArrowUp" && _mode != CalendarMode.Decade)
            {
                _focusRequested = true;
                await SetModeAsync(_mode + 1);
            }
            else if (key == "ArrowDown" && _mode != CalendarMode.Month)
            {
                _focusRequested = true;
                await SetModeAsync(_mode - 1);
            }
        }

        // Arrow keys move by one cell: a day, a month or a year.
        private DateTime Step(int count) => _mode switch
        {
            CalendarMode.Month => CalendarDateLogic.AddDays(_focusDate, count),
            CalendarMode.Year => CalendarDateLogic.AddMonths(_focusDate, count),
            _ => CalendarDateLogic.AddYears(_focusDate, count)
        };

        private DateTime PeriodStart() => _mode switch
        {
            CalendarMode.Month => new DateTime(_focusDate.Year, _focusDate.Month, 1),
            CalendarMode.Year => CalendarDateLogic.AddMonths(_focusDate, 1 - _focusDate.Month),
            _ => CalendarDateLogic.AddYears(_focusDate, CalendarDateLogic.GetDecadeStart(_focusDate.Year) - _focusDate.Year)
        };

        private DateTime PeriodEnd() => _mode switch
        {
            CalendarMode.Month => new DateTime(_focusDate.Year, _focusDate.Month, DateTime.DaysInMonth(_focusDate.Year, _focusDate.Month)),
            CalendarMode.Year => CalendarDateLogic.AddMonths(_focusDate, 12 - _focusDate.Month),
            _ => CalendarDateLogic.AddYears(_focusDate, CalendarDateLogic.GetDecadeStart(_focusDate.Year) + 9 - _focusDate.Year)
        };

        // Page keys move by one period. In the month view Shift makes that a year.
        private DateTime Page(int direction, bool shift) =>
            _mode == CalendarMode.Month && shift ? CalendarDateLogic.AddYears(_focusDate, direction) : AddPeriods(direction);

        private IEnumerable<CalendarCell[]> BuildRows()
        {
            var cells = _mode switch
            {
                CalendarMode.Month => BuildDayCells(),
                CalendarMode.Year => BuildMonthCells(),
                _ => BuildYearCells()
            };

            return cells.Chunk(_mode == CalendarMode.Month ? 7 : 4);
        }

        private IEnumerable<CalendarCell> BuildDayCells()
        {
            var culture = FormattingCulture;
            var firstDayOfWeek = CalendarDateLogic.GetFirstDayOfWeek(FirstDayOfWeek, culture);
            var selected = CalendarDateLogic.Normalize(SelectedDate);

            foreach (var value in CalendarDateLogic.GetMonthCells(_focusDate, firstDayOfWeek))
            {
                if (value is not DateTime day)
                {
                    yield return null;
                    continue;
                }

                var isToday = day == DateTime.Today;
                var isSelected = day == selected;
                var isBlackedOut = CalendarDateLogic.IsBlackedOut(day, BlackoutDates);
                var isUnavailable = isBlackedOut || !CalendarDateLogic.IsInRange(day, DisplayDateStart, DisplayDateEnd);

                yield return new CalendarCell
                {
                    Text = day.Day.ToString(culture),
                    Label = day.ToString("D", culture),
                    CssClass = CssClasses(
                        isSelected,
                        isToday,
                        isUnavailable,
                        day.Month != _focusDate.Month ? "calendar-adjacent" : null,
                        isBlackedOut ? "calendar-blackout" : null),
                    IsActive = day == _focusDate,
                    IsSelected = isSelected,
                    IsToday = isToday,
                    IsUnavailable = isUnavailable,
                    Activate = () => SelectDayAsync(day)
                };
            }
        }

        private IEnumerable<CalendarCell> BuildMonthCells()
        {
            var culture = FormattingCulture;
            var (min, max) = CalendarDateLogic.GetRange(DisplayDateStart, DisplayDateEnd);

            for (var month = 1; month <= 12; month++)
            {
                var year = _focusDate.Year;
                var first = new DateTime(year, month, 1);
                var last = new DateTime(year, month, DateTime.DaysInMonth(year, month));
                var target = CalendarDateLogic.AddMonths(_focusDate, month - _focusDate.Month);
                var isSelected = SelectedDate?.Year == year && SelectedDate?.Month == month;
                var isToday = IsTodayHighlighted && DateTime.Today.Year == year && DateTime.Today.Month == month;
                var isUnavailable = last < min || first > max;

                yield return new CalendarCell
                {
                    Text = culture.DateTimeFormat.GetAbbreviatedMonthName(month),
                    Label = first.ToString("Y", culture),
                    CssClass = CssClasses(isSelected, isToday, isUnavailable),
                    IsActive = month == _focusDate.Month,
                    IsSelected = isSelected,
                    IsUnavailable = isUnavailable,
                    Activate = () => isUnavailable || Disabled ? Task.CompletedTask : SelectPeriodAsync(target, CalendarMode.Month)
                };
            }
        }

        // The ten years of the decade with one year either side.
        private IEnumerable<CalendarCell> BuildYearCells()
        {
            var culture = FormattingCulture;
            var (min, max) = CalendarDateLogic.GetRange(DisplayDateStart, DisplayDateEnd);
            var decade = CalendarDateLogic.GetDecadeStart(_focusDate.Year);

            for (var year = decade - 1; year <= decade + 10; year++)
            {
                if (year < 1 || year > 9999)
                {
                    yield return null;
                    continue;
                }

                var target = CalendarDateLogic.AddYears(_focusDate, year - _focusDate.Year);
                var isSelected = SelectedDate?.Year == year;
                var isToday = IsTodayHighlighted && DateTime.Today.Year == year;
                var isUnavailable = year < min.Year || year > max.Year;
                var text = year.ToString(culture);

                yield return new CalendarCell
                {
                    Text = text,
                    Label = text,
                    CssClass = CssClasses(
                        isSelected,
                        isToday,
                        isUnavailable,
                        year < decade || year > decade + 9 ? "calendar-adjacent" : null),
                    IsActive = year == _focusDate.Year,
                    IsSelected = isSelected,
                    IsUnavailable = isUnavailable,
                    Activate = () => isUnavailable || Disabled ? Task.CompletedTask : SelectPeriodAsync(target, CalendarMode.Year)
                };
            }
        }

        private string CssClasses(bool isSelected, bool isToday, bool isUnavailable, params string[] extra)
        {
            var classes = new List<string> { "calendar-cell" };

            if (isSelected)
            {
                classes.Add("calendar-selected");
            }

            if (isToday && IsTodayHighlighted)
            {
                classes.Add("calendar-today");
            }

            if (isUnavailable)
            {
                classes.Add("calendar-unavailable");
            }

            classes.AddRange(extra.Where(name => name != null));

            return string.Join(" ", classes);
        }

        public async ValueTask DisposeAsync()
        {
            if (_module == null)
            {
                return;
            }

            try
            {
                var module = await _module;
                await module.DisposeAsync();
            }
            catch (Exception ex) when (ex is JSDisconnectedException or JSException or OperationCanceledException)
            {
                // The page or circuit is already gone.
            }
        }

        private sealed class CalendarCell
        {
            public string Text { get; init; }
            public string Label { get; init; }
            public string CssClass { get; init; }
            public bool IsActive { get; init; }
            public bool IsSelected { get; init; }
            public bool IsToday { get; init; }
            public bool IsUnavailable { get; init; }
            public Func<Task> Activate { get; init; }
        }
    }
}
