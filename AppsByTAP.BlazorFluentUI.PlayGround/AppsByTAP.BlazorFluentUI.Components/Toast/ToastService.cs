using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;

namespace AppsByTAP.BlazorFluentUI.Components.Toast
{
    /// <summary>
    /// The default <see cref="IToastService"/>. Register it as scoped so each Blazor Server circuit has its own toasts:
    /// <c>builder.Services.AddScoped&lt;IToastService, ToastService&gt;();</c>
    /// Toasts shown before a ToastHost is rendered wait and appear when one is.
    /// </summary>
    public sealed class ToastService : IToastService
    {
        private const int MaxBuffered = 50;
        private readonly object _gate = new();
        private readonly List<ToastRequest> _buffer = new();
        private Action<ToastRequest> _show;

        internal event Action<Guid> CloseRequested;

        /// <summary>Raised with the level to clear (null for custom toasts), or for everything when <c>all</c> is true.</summary>
        internal event Action<ToastLevel?, bool> ClearRequested;

        internal event Action QueueClearRequested;

        public Guid ShowInfo(string message, Action<ToastSettings> configure = null) => ShowToast(ToastLevel.Info, message, configure);

        public Guid ShowSuccess(string message, Action<ToastSettings> configure = null) => ShowToast(ToastLevel.Success, message, configure);

        public Guid ShowWarning(string message, Action<ToastSettings> configure = null) => ShowToast(ToastLevel.Warning, message, configure);

        public Guid ShowError(string message, Action<ToastSettings> configure = null) => ShowToast(ToastLevel.Error, message, configure);

        public Guid ShowToast(ToastLevel level, string message, Action<ToastSettings> configure = null) =>
            ShowToast(level, builder => builder.AddContent(0, message), configure);

        public Guid ShowToast(ToastLevel level, RenderFragment message, Action<ToastSettings> configure = null) =>
            Enqueue(new ToastRequest(level, message, null, null, Configure(configure)));

        public Guid ShowToast<TComponent>(ToastParameters parameters = null, Action<ToastSettings> configure = null) where TComponent : IComponent =>
            Enqueue(new ToastRequest(null, null, typeof(TComponent), parameters ?? new ToastParameters(), Configure(configure)));

        public void Close(Guid id)
        {
            lock (_gate) { _buffer.RemoveAll(request => request.Id == id); }
            CloseRequested?.Invoke(id);
        }

        public void ClearAll()
        {
            lock (_gate) { _buffer.Clear(); }
            ClearRequested?.Invoke(null, true);
        }

        public void ClearToasts(ToastLevel level)
        {
            lock (_gate) { _buffer.RemoveAll(request => request.Level == level); }
            ClearRequested?.Invoke(level, false);
        }

        public void ClearCustomToasts()
        {
            lock (_gate) { _buffer.RemoveAll(request => request.IsCustom); }
            ClearRequested?.Invoke(null, false);
        }

        public void ClearQueue()
        {
            lock (_gate) { _buffer.Clear(); }
            QueueClearRequested?.Invoke();
        }

        /// <summary>Connects a host. Only the first host receives toasts; toasts shown before it appear now.</summary>
        internal bool AttachHost(Action<ToastRequest> show)
        {
            ToastRequest[] waiting;

            lock (_gate)
            {
                if (_show != null)
                {
                    return false;
                }

                _show = show;
                waiting = _buffer.ToArray();
                _buffer.Clear();
            }

            foreach (var request in waiting)
            {
                show(request);
            }

            return true;
        }

        internal void DetachHost(Action<ToastRequest> show)
        {
            lock (_gate)
            {
                if (_show == show)
                {
                    _show = null;
                }
            }
        }

        internal IReadOnlyList<Guid> BufferedIds
        {
            get
            {
                lock (_gate)
                {
                    return _buffer.ConvertAll(request => request.Id);
                }
            }
        }

        private static ToastSettings Configure(Action<ToastSettings> configure)
        {
            var settings = new ToastSettings();
            configure?.Invoke(settings);
            return settings;
        }

        private Guid Enqueue(ToastRequest request)
        {
            Action<ToastRequest> show;

            lock (_gate)
            {
                show = _show;

                if (show == null)
                {
                    if (_buffer.Count >= MaxBuffered)
                    {
                        _buffer.RemoveAt(0);
                    }

                    _buffer.Add(request);
                }
            }

            show?.Invoke(request);
            return request.Id;
        }
    }
}
