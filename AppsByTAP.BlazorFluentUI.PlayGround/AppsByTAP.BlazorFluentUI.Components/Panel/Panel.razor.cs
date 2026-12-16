using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Common;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Panel
{
    /// <summary>
    /// A sheet that slides in from the right or left edge of the window, with a header, a scrolling body and an optional footer.
    /// </summary>
    public partial class Panel : BaseComponentViewModel, IAsyncDisposable
    {
        [Inject] IJSRuntime JSRuntime { get; set; }

        [Parameter]
        public bool IsOpen { get; set; }

        [Parameter]
        public EventCallback<bool> IsOpenChanged { get; set; }

        /// <summary>Header text. Ignored when <see cref="Header"/> is set.</summary>
        [Parameter]
        public string HeaderText { get; set; }

        /// <summary>Header markup. Takes precedence over <see cref="HeaderText"/>.</summary>
        [Parameter]
        public RenderFragment Header { get; set; }

        /// <summary>The panel body. It scrolls when it is taller than the window.</summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>Content pinned to the bottom of the panel, usually the action buttons.</summary>
        [Parameter]
        public RenderFragment Footer { get; set; }

        [Parameter]
        public PanelSize PanelSize { get; set; } = PanelSize.Small;

        /// <summary>CSS width used when <see cref="PanelSize"/> is Custom.</summary>
        [Parameter]
        public string Width { get; set; } = "340px";

        [Parameter]
        public PanelPosition Position { get; set; } = PanelPosition.Right;

        /// <summary>Dims the page, blocks it, locks its scrolling and keeps Tab inside the panel.</summary>
        [Parameter]
        public bool IsBlocking { get; set; } = true;

        /// <summary>Closes the panel when the user clicks outside it.</summary>
        [Parameter]
        public bool CanLightDismiss { get; set; } = true;

        [Parameter]
        public bool ShowCloseButton { get; set; } = true;

        [Parameter]
        public string CloseButtonAriaLabel { get; set; } = "Close";

        /// <summary>Accessible name used when the panel has no header.</summary>
        [Parameter]
        public string AriaLabel { get; set; } = "Panel";

        /// <summary>Invoked when the user closes the panel with the close button, Escape, or a click outside.</summary>
        [Parameter]
        public EventCallback OnDismiss { get; set; }

        private readonly string _headerId = $"panel-header-{Guid.NewGuid():N}";
        private OverlayInterop _overlay;
        private ElementReference _surface;
        private bool _isOpen;
        private bool _lastIsOpen;
        private int _layer;

        private bool HasOverlay => IsBlocking || CanLightDismiss;

        private bool HasHeader => Header is not null || !string.IsNullOrEmpty(HeaderText);

        private string EffectiveWidth => PanelSize switch
        {
            PanelSize.Medium => "644px",
            PanelSize.Large => "940px",
            PanelSize.ExtraLarge => "1366px",
            PanelSize.Custom => Width,
            _ => "340px"
        };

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
                await _overlay.ActivateAsync(_surface, lockScroll: IsBlocking, trapFocus: IsBlocking);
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

        private Task OnOverlayClickAsync() => CanLightDismiss ? DismissAsync() : Task.CompletedTask;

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
