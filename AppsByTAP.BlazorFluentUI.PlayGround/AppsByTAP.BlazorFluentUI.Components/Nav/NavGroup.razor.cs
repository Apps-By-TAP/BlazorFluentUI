using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Icon;
using Microsoft.AspNetCore.Components;

namespace AppsByTAP.BlazorFluentUI.Components.Nav
{
    /// <summary>A collapsible section of a Nav. It opens by itself when it contains the current page. Groups can be nested.</summary>
    public partial class NavGroup : BaseComponentViewModel, IDisposable
    {
        [CascadingParameter]
        private Nav Nav { get; set; }

        [CascadingParameter]
        private NavGroup Parent { get; set; }

        [CascadingParameter(Name = "NavIsCollapsed")]
        private bool IsCollapsed { get; set; }

        [Parameter]
        public string Text { get; set; }

        [Parameter]
        public IconTypes Icon { get; set; } = IconTypes.None;

        [Parameter]
        public bool IsExpanded { get; set; }
        [Parameter]
        public EventCallback<bool> IsExpandedChanged { get; set; }

        [Parameter]
        public bool Disabled { get; set; }

        /// <summary>NavItem and NavGroup children.</summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        private readonly string _listId = $"side-nav-group-{Guid.NewGuid():N}";
        private readonly HashSet<object> _activeChildren = new();
        private bool _expanded;
        private bool _lastIsExpanded;

        internal int Depth => Parent == null ? 0 : Parent.Depth + 1;

        private bool ContainsActive => _activeChildren.Count > 0;

        private string IndentStyle => IsCollapsed || Depth == 0 ? "" : $"padding-left: {12 + Depth * 20}px;";

        protected override void OnInitialized()
        {
            _expanded = IsExpanded;
            _lastIsExpanded = IsExpanded;
        }

        protected override void OnParametersSet()
        {
            if (IsExpanded != _lastIsExpanded)
            {
                _lastIsExpanded = IsExpanded;
                _expanded = IsExpanded;
            }
        }

        private async Task ToggleAsync()
        {
            // In the icon rail a group has nowhere to open, so it widens the Nav first.
            if (IsCollapsed && Nav != null)
            {
                await Nav.SetCollapsedAsync(false);
                await SetExpandedAsync(true);
                return;
            }

            await SetExpandedAsync(!_expanded);
        }

        private async Task SetExpandedAsync(bool expanded)
        {
            if (_expanded == expanded)
            {
                return;
            }

            _expanded = expanded;
            IsExpanded = expanded;
            _lastIsExpanded = expanded;
            StateHasChanged();
            await IsExpandedChanged.InvokeAsync(expanded);
        }

        /// <summary>Called by children when they start or stop pointing at the current page.</summary>
        internal void ReportActive(object child, bool active)
        {
            bool before = ContainsActive;

            if (active)
            {
                _activeChildren.Add(child);
            }
            else
            {
                _activeChildren.Remove(child);
            }

            if (before == ContainsActive)
            {
                return;
            }

            Parent?.ReportActive(this, ContainsActive);

            // Children report while this group renders, so apply the change afterwards.
            _ = InvokeAsync(async () =>
            {
                if (ContainsActive && !_expanded)
                {
                    await SetExpandedAsync(true);
                }
                else
                {
                    StateHasChanged();
                }
            });
        }

        public void Dispose() => Parent?.ReportActive(this, false);
    }
}
