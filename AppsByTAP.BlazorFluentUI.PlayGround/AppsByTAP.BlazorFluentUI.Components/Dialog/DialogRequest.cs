using System;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Dialog
{
    /// <summary>
    /// One dialog shown through <see cref="IDialogService"/>. <see cref="DialogHost"/> renders it; the caller awaits <see cref="Result"/>.
    /// </summary>
    public sealed class DialogRequest
    {
        private readonly TaskCompletionSource<bool> _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);

        internal DialogRequest(DialogOptions options)
        {
            Options = options ?? throw new ArgumentNullException(nameof(options));
        }

        public DialogOptions Options { get; }

        /// <summary>True when the user chose the confirm button; false for cancel, Escape, or a click outside.</summary>
        public Task<bool> Result => _completion.Task;

        public bool IsCompleted => _completion.Task.IsCompleted;

        internal bool TryComplete(bool result) => _completion.TrySetResult(result);
    }
}
