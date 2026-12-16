using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Dialog
{
    /// <summary>
    /// Shows confirm and alert dialogs from code. A <see cref="DialogHost"/> must be rendered, usually in the main layout.
    /// </summary>
    public interface IDialogService
    {
        /// <summary>Dialogs that are open, oldest first. The newest is on top.</summary>
        IReadOnlyList<DialogRequest> OpenDialogs { get; }

        /// <summary>Raised when a dialog opens or closes.</summary>
        event Action DialogsChanged;

        /// <summary>Shows a dialog and completes with true for the confirm button, false otherwise.</summary>
        Task<bool> ShowAsync(DialogOptions options);

        /// <summary>Shows a dialog with confirm and cancel buttons.</summary>
        Task<bool> ConfirmAsync(string title, string message, string confirmText = "OK", string cancelText = "Cancel");

        /// <summary>Shows a dialog with one button and completes when it closes.</summary>
        Task AlertAsync(string title, string message, string okText = "OK");

        /// <summary>Closes an open dialog and completes its result.</summary>
        void Close(DialogRequest request, bool result);
    }
}
