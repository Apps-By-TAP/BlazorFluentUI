using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Common;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Dialog
{
    /// <summary>
    /// A modal window with a title, a short message, any content and a row of action buttons.
    /// </summary>
    public partial class Dialog : BaseComponentViewModel, IAsyncDisposable
    {
        [Inject] IJSRuntime JSRuntime { get; set; }

        [Parameter]
        public bool IsOpen { get; set; }

        [Parameter]
        public EventCallback<bool> IsOpenChanged { get; set; }

        [Parameter]
        public string Title { get; set; }

        /// <summary>A short message under the title. Screen readers read it with the title.</summary>
        [Parameter]
        public string SubText { get; set; }

        /// <summary>Content under the message.</summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>The action buttons, aligned to the right.</summary>
        [Parameter]
        public RenderFragment Footer { get; set; }

        /// <summary>When true, a click outside the dialog does not close it. Escape still does.</summary>
        [Parameter]
        public bool IsBlocking { get; set; }

        /// <summary>Uses role="alertdialog", for messages that need an answer before the user goes on.</summary>
        [Parameter]
        public bool IsAlert { get; set; }

        [Parameter]
        public bool ShowCloseButton { get; set; }

        [Parameter]
        public string CloseButtonAriaLabel { get; set; } = "Close";

        /// <summary>Accessible name used when the dialog has no Title.</summary>
        [Parameter]
        public string AriaLabel { get; set; } = "Dialog";

        [Parameter]
        public string MinWidth { get; set; } = "288px";

        [Parameter]
        public string MaxWidth { get; set; } = "340px";

        /// <summary>Invoked when the user closes the dialog with Escape, the close button, or a click outside.</summary>
        [Parameter]
        public EventCallback OnDismiss { get; set; }

        private readonly string _titleId = $"dialog-title-{Guid.NewGuid():N}";
        private readonly string _subTextId = $"dialog-subtext-{Guid.NewGuid():N}";
        private OverlayInterop _overlay;
        private ElementReference _surface;
        private bool _isOpen;
        private bool _lastIsOpen;
        private int _layer;

        private bool HasTitle => !string.IsNullOrEmpty(Title);

        protected override void OnInitialized()
        {
            _overlay = new OverlayInterop(JSRuntime);
        }

        protected override void OnParametersSet()
        {
            if (IsOpen != _lastIsOpen)
            {
                _lastIsOpen = IsOpen;
                SetOpen(IsOpen);
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (_isOpen && !_overlay.IsActive)
            {
                await _overlay.ActivateAsync(_surface, lockScroll: true, trapFocus: true);
            }
            else if (!_isOpen && _overlay.IsActive)
            {
                await _overlay.DeactivateAsync();
            }
        }

        private void SetOpen(bool open)
        {
            if (open == _isOpen)
            {
                return;
            }

            if (open)
            {
                _layer = LayerCounter.GetLayer();
                LayerCounter.GetLayer();
            }

            _isOpen = open;
        }

        private async Task DismissAsync()
        {
            if (!_isOpen)
            {
                return;
            }

            SetOpen(false);
            await IsOpenChanged.InvokeAsync(false);
            await OnDismiss.InvokeAsync();
        }

        private Task OnOverlayClickAsync() => IsBlocking ? Task.CompletedTask : DismissAsync();

        private Task OnKeyDownAsync(KeyboardEventArgs args) => args.Key == "Escape" ? DismissAsync() : Task.CompletedTask;

        public async ValueTask DisposeAsync()
        {
            if (_overlay != null)
            {
                await _overlay.DisposeAsync();
            }
        }
    }
}
