using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Common;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Card
{
    /// <summary>A surface that groups related content: an optional image, then header, body and footer areas.</summary>
    public partial class Card : BaseComponentViewModel
    {
        [Parameter]
        public RenderFragment Header { get; set; }

        /// <summary>The body area.</summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        [Parameter]
        public RenderFragment Footer { get; set; }

        /// <summary>Preview area: above the content in a vertical card, to its left in a horizontal one.</summary>
        [Parameter]
        public RenderFragment Image { get; set; }

        [Parameter]
        public GroupDirection Orientation { get; set; } = GroupDirection.Vertical;

        [Parameter]
        public CardAppearance Appearance { get; set; } = CardAppearance.Filled;

        /// <summary>CSS width of the card. By default it fills its container.</summary>
        [Parameter]
        public string Width { get; set; }

        /// <summary>Makes the card clickable and focusable. Enter and Space click it too.</summary>
        [Parameter]
        public EventCallback<MouseEventArgs> OnClick { get; set; }

        /// <summary>Clicking toggles <see cref="IsSelected"/> and shows a check in the corner.</summary>
        [Parameter]
        public bool IsSelectable { get; set; }

        [Parameter]
        public bool IsSelected { get; set; }

        [Parameter]
        public EventCallback<bool> IsSelectedChanged { get; set; }

        [Parameter]
        public bool Disabled { get; set; }

        /// <summary>Accessible name for a clickable or selectable card. Without it, all of the card's text is read.</summary>
        [Parameter]
        public string AriaLabel { get; set; }

        // True only while the card itself, not an element inside it, has focus. focus and blur do not bubble.
        private bool _selfFocused;

        private bool IsHorizontal => Orientation == GroupDirection.Horizontal;

        private bool IsInteractive => IsSelectable || OnClick.HasDelegate;

        private string Role => IsInteractive ? "button" : (string.IsNullOrEmpty(AriaLabel) ? null : "group");

        private string RootStyle => (string.IsNullOrEmpty(Width) ? "" : $"width: {Width}; ") + Style;

        private async Task OnClickAsync(MouseEventArgs args)
        {
            if (Disabled || !IsInteractive)
            {
                return;
            }

            if (IsSelectable)
            {
                IsSelected = !IsSelected;
                await IsSelectedChanged.InvokeAsync(IsSelected);
            }

            await OnClick.InvokeAsync(args);
        }

        private async Task OnKeyDownAsync(KeyboardEventArgs args)
        {
            // Keys pressed in a button or input inside the card bubble here too; only keys on the card itself act.
            if (!_selfFocused || !IsInteractive || Disabled || (args.Key != "Enter" && args.Key != " "))
            {
                return;
            }

            await OnClickAsync(new MouseEventArgs());
        }
    }
}
