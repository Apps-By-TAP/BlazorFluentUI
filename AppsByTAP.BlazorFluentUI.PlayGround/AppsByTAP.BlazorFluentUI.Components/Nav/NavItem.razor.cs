using System;
using System.Threading.Tasks;
using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Icon;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;

namespace AppsByTAP.BlazorFluentUI.Components.Nav
{
    /// <summary>A link in a Nav. It is highlighted, and its NavGroup expanded, when Href matches the current page.</summary>
    public partial class NavItem : BaseComponentViewModel, IDisposable
    {
        [Inject]
        private NavigationManager NavigationManager { get; set; }

        [CascadingParameter]
        private NavGroup Group { get; set; }

        [CascadingParameter(Name = "NavIsCollapsed")]
        private bool IsCollapsed { get; set; }

        /// <summary>Visible text; also the tooltip and accessible name when the Nav is collapsed.</summary>
        [Parameter]
        public string Text { get; set; }

        /// <summary>Address to go to; "" is the app root. When null the item renders as a button and only OnClick runs.</summary>
        [Parameter]
        public string Href { get; set; }

        [Parameter]
        public IconTypes Icon { get; set; } = IconTypes.None;

        /// <summary>Prefix (default) also highlights the item on pages below Href; All needs the exact page.</summary>
        [Parameter]
        public NavLinkMatch Match { get; set; } = NavLinkMatch.Prefix;

        [Parameter]
        public bool Disabled { get; set; }

        [Parameter]
        public EventCallback<MouseEventArgs> OnClick { get; set; }

        /// <summary>Content shown instead of Text when expanded; Text is still used for the tooltip.</summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        private bool _isActive;
        private bool _subscribed;

        private int Depth => Group == null ? 0 : Group.Depth + 1;

        private string IndentStyle => IsCollapsed || Depth == 0 ? "" : $"padding-left: {12 + Depth * 20}px;";

        protected override void OnInitialized()
        {
            NavigationManager.LocationChanged += OnLocationChanged;
            _subscribed = true;
        }

        protected override void OnParametersSet() => UpdateActive(NavigationManager.Uri);

        private void OnLocationChanged(object sender, LocationChangedEventArgs e)
        {
            if (UpdateActive(e.Location))
            {
                InvokeAsync(StateHasChanged);
            }
        }

        private bool UpdateActive(string uri)
        {
            bool active = !Disabled && Href != null
                && NavLogic.IsActive(uri, NavigationManager.ToAbsoluteUri(Href).AbsoluteUri, Match);

            if (active == _isActive)
            {
                return false;
            }

            _isActive = active;
            Group?.ReportActive(this, active);
            return true;
        }

        private Task OnClickAsync(MouseEventArgs e) => OnClick.InvokeAsync(e);

        public void Dispose()
        {
            if (_subscribed)
            {
                NavigationManager.LocationChanged -= OnLocationChanged;
            }

            Group?.ReportActive(this, false);
        }
    }
}
