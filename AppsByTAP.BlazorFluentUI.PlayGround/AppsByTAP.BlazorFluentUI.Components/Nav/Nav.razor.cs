using System.Threading.Tasks;
using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using Microsoft.AspNetCore.Components;

namespace AppsByTAP.BlazorFluentUI.Components.Nav
{
    /// <summary>
    /// Side navigation: NavItem links and collapsible NavGroup sections that highlight the current page. IsCollapsed shrinks it to an
    /// icon-only rail.
    /// </summary>
    public partial class Nav : BaseComponentViewModel
    {
        /// <summary>Shows only icons; text moves to tooltips.</summary>
        [Parameter]
        public bool IsCollapsed { get; set; }
        [Parameter]
        public EventCallback<bool> IsCollapsedChanged { get; set; }

        [Parameter]
        public string Width { get; set; } = "250px";

        /// <summary>Width of the icon-only rail.</summary>
        [Parameter]
        public string CollapsedWidth { get; set; } = "48px";

        /// <summary>Shows a menu button at the top that collapses and expands the navigation.</summary>
        [Parameter]
        public bool ShowCollapseButton { get; set; }

        /// <summary>Accessible name and tooltip of the collapse button.</summary>
        [Parameter]
        public string CollapseButtonAriaLabel { get; set; } = "Navigation menu";

        /// <summary>Accessible name of the navigation landmark.</summary>
        [Parameter]
        public string AriaLabel { get; set; } = "Main";

        /// <summary>NavItem and NavGroup children.</summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        private bool _collapsed;
        private bool _lastIsCollapsed;

        internal bool Collapsed => _collapsed;

        protected override void OnInitialized()
        {
            _collapsed = IsCollapsed;
            _lastIsCollapsed = IsCollapsed;
        }

        protected override void OnParametersSet()
        {
            // Apply a passed value only when it changes, so a one-way IsCollapsed does not undo the user's toggle.
            if (IsCollapsed != _lastIsCollapsed)
            {
                _lastIsCollapsed = IsCollapsed;
                _collapsed = IsCollapsed;
            }
        }

        private Task ToggleCollapsedAsync() => SetCollapsedAsync(!_collapsed);

        internal async Task SetCollapsedAsync(bool collapsed)
        {
            if (_collapsed == collapsed)
            {
                return;
            }

            _collapsed = collapsed;
            IsCollapsed = collapsed;
            _lastIsCollapsed = collapsed;
            StateHasChanged();
            await IsCollapsedChanged.InvokeAsync(collapsed);
        }
    }
}
