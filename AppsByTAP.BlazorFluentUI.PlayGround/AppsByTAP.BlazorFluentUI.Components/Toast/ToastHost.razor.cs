using AppsByTAP.BlazorFluentUI.Components.Common;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Toast
{
    /// <summary>
    /// Shows the toasts raised through <see cref="IToastService"/>. Render one, usually in the main layout.
    /// Its parameters are the defaults; <see cref="ToastSettings"/> can override most of them per toast.
    /// </summary>
    public partial class ToastHost : ComponentBase, IDisposable
    {
        private static readonly ToastPosition[] AllPositions = (ToastPosition[])Enum.GetValues(typeof(ToastPosition));

        [Inject] IToastService ToastService { get; set; }

        [Inject] NavigationManager NavigationManager { get; set; }

        /// <summary>Where toasts stack unless a toast sets its own position.</summary>
        [Parameter]
        public ToastPosition Position { get; set; } = ToastPosition.TopRight;

        /// <summary>Seconds before a toast closes.</summary>
        [Parameter]
        public int Timeout { get; set; } = 5;

        /// <summary>When true, toasts stay until they are closed.</summary>
        [Parameter]
        public bool DisableTimeout { get; set; }

        /// <summary>Most toasts on screen at once. Later toasts wait in a queue until one closes.</summary>
        [Parameter]
        public int MaxToastCount { get; set; } = 5;

        /// <summary>Closes every toast, and empties the queue, when the user moves to another page.</summary>
        [Parameter]
        public bool RemoveToastsOnNavigation { get; set; }

        /// <summary>Shows a bar that shrinks until the toast closes.</summary>
        [Parameter]
        public bool ShowProgressBar { get; set; }

        [Parameter]
        public bool ShowCloseButton { get; set; } = true;

        /// <summary>Replaces the close button's X icon.</summary>
        [Parameter]
        public RenderFragment CloseButtonContent { get; set; }

        [Parameter]
        public string CloseButtonAriaLabel { get; set; } = "Close";

        /// <summary>Stops the countdown while the pointer is over a toast or focus is inside it.</summary>
        [Parameter]
        public bool PauseProgressOnHover { get; set; }

        /// <summary>Seconds a toast stays after the pointer leaves it, with PauseProgressOnHover. 0 resumes the remaining time.</summary>
        [Parameter]
        public int ExtendedTimeout { get; set; }

        /// <summary>Shows newly added toasts first in their stack.</summary>
        [Parameter]
        public bool NewestOnTop { get; set; } = true;

        [Parameter]
        public bool ShowIcon { get; set; } = true;

        [Parameter]
        public RenderFragment InfoIcon { get; set; }

        [Parameter]
        public RenderFragment SuccessIcon { get; set; }

        [Parameter]
        public RenderFragment WarningIcon { get; set; }

        [Parameter]
        public RenderFragment ErrorIcon { get; set; }

        /// <summary>CSS classes added to every info toast.</summary>
        [Parameter]
        public string InfoClass { get; set; }

        [Parameter]
        public string SuccessClass { get; set; }

        [Parameter]
        public string WarningClass { get; set; }

        [Parameter]
        public string ErrorClass { get; set; }

        /// <summary>CSS classes added to every custom component toast.</summary>
        [Parameter]
        public string CustomClass { get; set; }

        /// <summary>CSS width of the toast stacks.</summary>
        [Parameter]
        public string Width { get; set; } = "360px";

        /// <summary>Accessible name of the toast stacks.</summary>
        [Parameter]
        public string AriaLabel { get; set; } = "Notifications";

        private readonly List<ToastState> _visible = new();
        private readonly List<ToastRequest> _queue = new();
        private ToastService _service;
        private Action<ToastRequest> _showHandler;
        private bool _attached;
        private bool _disposed;

        protected override void OnInitialized()
        {
            _service = ToastService as ToastService
                ?? throw new InvalidOperationException("ToastHost needs the library's ToastService registered as IToastService.");

            _showHandler = request => _ = InvokeAsync(() => Show(request));
            _service.CloseRequested += OnCloseRequested;
            _service.ClearRequested += OnClearRequested;
            _service.QueueClearRequested += OnQueueClearRequested;
            NavigationManager.LocationChanged += OnLocationChanged;
            _attached = _service.AttachHost(_showHandler);
        }

        private IEnumerable<ToastState> ToastsAt(ToastPosition position)
        {
            var toasts = _visible.Where(toast => toast.Position == position);
            return NewestOnTop ? toasts.Reverse() : toasts;
        }

        internal static string PositionClass(ToastPosition position) => position switch
        {
            ToastPosition.TopLeft => "top-left",
            ToastPosition.TopCenter => "top-center",
            ToastPosition.BottomLeft => "bottom-left",
            ToastPosition.BottomCenter => "bottom-center",
            ToastPosition.BottomRight => "bottom-right",
            _ => "top-right"
        };

        internal static string LevelClass(ToastLevel? level) => level switch
        {
            ToastLevel.Success => "success",
            ToastLevel.Warning => "warning",
            ToastLevel.Error => "error",
            ToastLevel.Info => "info",
            _ => "custom"
        };

        private void Show(ToastRequest request)
        {
            if (_disposed)
            {
                return;
            }

            if (_visible.Count >= Math.Max(1, MaxToastCount))
            {
                _queue.Add(request);
                return;
            }

            var state = new ToastState(request, Resolve(request), Close);
            _visible.Add(state);
            StartTimer(state, state.TimeoutMs);
            StateHasChanged();
        }

        private ResolvedSettings Resolve(ToastRequest request)
        {
            var settings = request.Settings;
            var level = request.Level;

            return new ResolvedSettings
            {
                TimeoutMs = Math.Max(0, settings.Timeout ?? Timeout) * 1000,
                DisableTimeout = settings.DisableTimeout ?? DisableTimeout,
                ShowProgressBar = settings.ShowProgressBar ?? ShowProgressBar,
                ShowCloseButton = settings.ShowCloseButton ?? ShowCloseButton,
                PauseOnHover = settings.PauseProgressOnHover ?? PauseProgressOnHover,
                ExtendedTimeoutMs = Math.Max(0, settings.ExtendedTimeout ?? ExtendedTimeout) * 1000,
                ShowIcon = !request.IsCustom && (settings.ShowIcon ?? ShowIcon),
                Icon = settings.Icon ?? LevelIcon(level),
                Classes = string.Join(" ", new[] { LevelExtraClass(level), settings.AdditionalClasses }.Where(c => !string.IsNullOrWhiteSpace(c))),
                Position = settings.Position ?? Position
            };
        }

        private RenderFragment LevelIcon(ToastLevel? level) => level switch
        {
            ToastLevel.Success => SuccessIcon ?? StatusIcons.Render(StatusIcons.Success),
            ToastLevel.Warning => WarningIcon ?? StatusIcons.Render(StatusIcons.Warning),
            ToastLevel.Error => ErrorIcon ?? StatusIcons.Render(StatusIcons.Error),
            ToastLevel.Info => InfoIcon ?? StatusIcons.Render(StatusIcons.Info),
            _ => null
        };

        private string LevelExtraClass(ToastLevel? level) => level switch
        {
            ToastLevel.Success => SuccessClass,
            ToastLevel.Warning => WarningClass,
            ToastLevel.Error => ErrorClass,
            ToastLevel.Info => InfoClass,
            _ => CustomClass
        };

        private void StartTimer(ToastState state, int milliseconds)
        {
            state.CancelTimer();

            if (!state.HasTimeout)
            {
                return;
            }

            state.RemainingMs = milliseconds;
            state.Clock.Restart();
            var timer = state.Timer = new CancellationTokenSource();
            _ = WaitThenCloseAsync(state, milliseconds, timer.Token);
        }

        private async Task WaitThenCloseAsync(ToastState state, int milliseconds, CancellationToken token)
        {
            try
            {
                await Task.Delay(milliseconds, token);
            }
            catch (TaskCanceledException)
            {
                return;
            }

            await InvokeAsync(() => Close(state.Request.Id));
        }

        private Task PauseAsync(ToastState state)
        {
            if (!state.PauseOnHover || !state.HasTimeout || state.Paused)
            {
                return Task.CompletedTask;
            }

            state.CancelTimer();
            state.RemainingMs = Math.Max(0, state.RemainingMs - (int)state.Clock.ElapsedMilliseconds);
            state.Paused = true;
            return Task.CompletedTask;
        }

        private Task ResumeAsync(ToastState state)
        {
            if (!state.Paused || !_visible.Contains(state))
            {
                return Task.CompletedTask;
            }

            state.Paused = false;

            if (state.ExtendedTimeoutMs > 0)
            {
                // Start a fresh countdown, and restart the progress bar to match it.
                state.ProgressDurationMs = state.ExtendedTimeoutMs;
                state.ProgressRun++;
                StartTimer(state, state.ExtendedTimeoutMs);
            }
            else
            {
                StartTimer(state, Math.Max(1, state.RemainingMs));
            }

            return Task.CompletedTask;
        }

        private async Task OnBodyClickAsync(ToastState state)
        {
            var onClick = state.Request.Settings.OnClick;

            if (onClick == null)
            {
                return;
            }

            Close(state.Request.Id);
            await onClick();
        }

        private Task OnBodyKeyDownAsync(KeyboardEventArgs args, ToastState state) =>
            state.IsKeyboardClickable && args.Key == "Enter" ? OnBodyClickAsync(state) : Task.CompletedTask;

        private void Close(Guid id)
        {
            var state = _visible.FirstOrDefault(toast => toast.Request.Id == id);

            if (state != null)
            {
                Remove(state);
            }
            else
            {
                _queue.RemoveAll(request => request.Id == id);
            }

            ShowWaiting();
            StateHasChanged();
        }

        private void Remove(ToastState state)
        {
            state.CancelTimer();
            _visible.Remove(state);
        }

        private void ShowWaiting()
        {
            while (_queue.Count > 0 && _visible.Count < Math.Max(1, MaxToastCount))
            {
                var next = _queue[0];
                _queue.RemoveAt(0);
                var state = new ToastState(next, Resolve(next), Close);
                _visible.Add(state);
                StartTimer(state, state.TimeoutMs);
            }
        }

        private void Clear(Func<ToastLevel?, bool, bool> matches)
        {
            foreach (var state in _visible.Where(toast => matches(toast.Request.Level, toast.Request.IsCustom)).ToList())
            {
                Remove(state);
            }

            _queue.RemoveAll(request => matches(request.Level, request.IsCustom));
            ShowWaiting();
            StateHasChanged();
        }

        private void OnCloseRequested(Guid id) => _ = InvokeAsync(() => Close(id));

        private void OnClearRequested(ToastLevel? level, bool all) => _ = InvokeAsync(() =>
            Clear((toastLevel, isCustom) => all || (level == null ? isCustom : toastLevel == level)));

        private void OnQueueClearRequested() => _ = InvokeAsync(() => _queue.Clear());

        private void OnLocationChanged(object sender, LocationChangedEventArgs args)
        {
            if (RemoveToastsOnNavigation)
            {
                _ = InvokeAsync(() =>
                {
                    _queue.Clear();
                    Clear((_, _) => true);
                });
            }
        }

        public void Dispose()
        {
            _disposed = true;
            _service.CloseRequested -= OnCloseRequested;
            _service.ClearRequested -= OnClearRequested;
            _service.QueueClearRequested -= OnQueueClearRequested;
            NavigationManager.LocationChanged -= OnLocationChanged;

            if (_attached)
            {
                _service.DetachHost(_showHandler);
            }

            foreach (var state in _visible)
            {
                state.CancelTimer();
            }
        }

        private sealed class ResolvedSettings
        {
            public int TimeoutMs { get; init; }
            public bool DisableTimeout { get; init; }
            public bool ShowProgressBar { get; init; }
            public bool ShowCloseButton { get; init; }
            public bool PauseOnHover { get; init; }
            public int ExtendedTimeoutMs { get; init; }
            public bool ShowIcon { get; init; }
            public RenderFragment Icon { get; init; }
            public string Classes { get; init; }
            public ToastPosition Position { get; init; }
        }

        private sealed class ToastState
        {
            public ToastState(ToastRequest request, ResolvedSettings settings, Action<Guid> close)
            {
                Request = request;
                TimeoutMs = settings.TimeoutMs;
                HasTimeout = !settings.DisableTimeout && settings.TimeoutMs > 0;
                ShowProgressBar = settings.ShowProgressBar;
                ShowCloseButton = settings.ShowCloseButton;
                PauseOnHover = settings.PauseOnHover;
                ExtendedTimeoutMs = settings.ExtendedTimeoutMs;
                ShowIcon = settings.ShowIcon && settings.Icon != null;
                Icon = settings.Icon;
                Classes = settings.Classes;
                Position = settings.Position;
                ProgressDurationMs = settings.TimeoutMs;
                Instance = new ToastInstance(request.Id, request.Level, close);
                Parameters = request.Parameters?.ToDictionary();
            }

            public ToastRequest Request { get; }
            public ToastInstance Instance { get; }
            public IDictionary<string, object> Parameters { get; }
            public int TimeoutMs { get; }
            public bool HasTimeout { get; }
            public bool ShowProgressBar { get; }
            public bool ShowCloseButton { get; }
            public bool PauseOnHover { get; }
            public int ExtendedTimeoutMs { get; }
            public bool ShowIcon { get; }
            public RenderFragment Icon { get; }
            public string Classes { get; }
            public ToastPosition Position { get; }
            public bool IsClickable => Request.Settings.OnClick != null;
            public bool IsKeyboardClickable => IsClickable && !Request.IsCustom;
            public Stopwatch Clock { get; } = new();
            public CancellationTokenSource Timer { get; set; }
            public int RemainingMs { get; set; }
            public bool Paused { get; set; }
            public int ProgressDurationMs { get; set; }
            public int ProgressRun { get; set; }

            public void CancelTimer()
            {
                Timer?.Cancel();
                Timer?.Dispose();
                Timer = null;
            }
        }
    }
}
