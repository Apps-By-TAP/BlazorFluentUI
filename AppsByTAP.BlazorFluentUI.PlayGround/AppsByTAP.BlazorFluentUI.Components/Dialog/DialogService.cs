using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Dialog
{
    /// <summary>
    /// The default <see cref="IDialogService"/>. Register it as scoped so each Blazor Server circuit has its own:
    /// <c>builder.Services.AddScoped&lt;IDialogService, DialogService&gt;();</c>
    /// </summary>
    public sealed class DialogService : IDialogService
    {
        private readonly List<DialogRequest> _open = new();
        private int _hosts;

        public IReadOnlyList<DialogRequest> OpenDialogs => _open;

        public event Action DialogsChanged;

        public Task<bool> ShowAsync(DialogOptions options)
        {
            if (_hosts == 0)
            {
                throw new InvalidOperationException(
                    "No DialogHost is rendered. Add <DialogHost /> to the main layout before showing dialogs.");
            }

            var request = new DialogRequest(options);
            _open.Add(request);
            DialogsChanged?.Invoke();
            return request.Result;
        }

        public Task<bool> ConfirmAsync(string title, string message, string confirmText = "OK", string cancelText = "Cancel") =>
            ShowAsync(new DialogOptions
            {
                Title = title,
                Message = message,
                ConfirmText = confirmText,
                CancelText = cancelText
            });

        public Task AlertAsync(string title, string message, string okText = "OK") =>
            ShowAsync(new DialogOptions
            {
                Title = title,
                Message = message,
                ConfirmText = okText,
                CancelText = null,
                IsAlert = true
            });

        public void Close(DialogRequest request, bool result)
        {
            if (request == null || !_open.Remove(request))
            {
                return;
            }

            request.TryComplete(result);
            DialogsChanged?.Invoke();
        }

        internal void AttachHost() => _hosts++;

        /// <summary>When the last host goes away, open dialogs can no longer be answered, so they complete with false.</summary>
        internal void DetachHost()
        {
            if (_hosts == 0 || --_hosts > 0)
            {
                return;
            }

            var pending = _open.ToArray();
            _open.Clear();

            foreach (var request in pending)
            {
                request.TryComplete(false);
            }

            if (pending.Length > 0)
            {
                DialogsChanged?.Invoke();
            }
        }
    }
}
