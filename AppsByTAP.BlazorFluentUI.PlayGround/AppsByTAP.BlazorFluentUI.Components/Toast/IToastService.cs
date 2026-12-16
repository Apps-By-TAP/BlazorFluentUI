using Microsoft.AspNetCore.Components;
using System;

namespace AppsByTAP.BlazorFluentUI.Components.Toast
{
    /// <summary>
    /// Shows short notifications from code. A <see cref="ToastHost"/> must be rendered, usually in the main layout.
    /// Each method returns the toast's id, which <see cref="Close"/> takes.
    /// </summary>
    public interface IToastService
    {
        Guid ShowInfo(string message, Action<ToastSettings> configure = null);

        Guid ShowSuccess(string message, Action<ToastSettings> configure = null);

        Guid ShowWarning(string message, Action<ToastSettings> configure = null);

        Guid ShowError(string message, Action<ToastSettings> configure = null);

        Guid ShowToast(ToastLevel level, string message, Action<ToastSettings> configure = null);

        /// <summary>Shows a toast whose message is markup.</summary>
        Guid ShowToast(ToastLevel level, RenderFragment message, Action<ToastSettings> configure = null);

        /// <summary>Shows your own component as the toast body. It can take a cascading <see cref="ToastInstance"/> to close itself.</summary>
        Guid ShowToast<TComponent>(ToastParameters parameters = null, Action<ToastSettings> configure = null) where TComponent : IComponent;

        /// <summary>Closes a toast, or removes it from the queue.</summary>
        void Close(Guid id);

        /// <summary>Closes every toast and empties the queue.</summary>
        void ClearAll();

        /// <summary>Closes the toasts of one level, queued ones included.</summary>
        void ClearToasts(ToastLevel level);

        /// <summary>Closes the custom component toasts, queued ones included.</summary>
        void ClearCustomToasts();

        /// <summary>Removes waiting toasts without closing the ones on screen.</summary>
        void ClearQueue();
    }
}
