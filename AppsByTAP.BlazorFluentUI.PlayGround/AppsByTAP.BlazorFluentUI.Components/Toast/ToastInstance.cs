using System;

namespace AppsByTAP.BlazorFluentUI.Components.Toast
{
    /// <summary>
    /// One toast, as a custom toast component receives it:
    /// <c>[CascadingParameter] public ToastInstance Toast { get; set; }</c>.
    /// </summary>
    public sealed class ToastInstance
    {
        private readonly Action<Guid> _close;

        internal ToastInstance(Guid id, ToastLevel? level, Action<Guid> close)
        {
            Id = id;
            Level = level;
            _close = close;
        }

        public Guid Id { get; }

        /// <summary>The level, or null for a custom component toast.</summary>
        public ToastLevel? Level { get; }

        public void Close() => _close(Id);
    }
}
