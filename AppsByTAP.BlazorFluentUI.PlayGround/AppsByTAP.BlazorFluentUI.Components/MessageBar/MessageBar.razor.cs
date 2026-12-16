using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Common;
using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.MessageBar
{
    /// <summary>
    /// A banner that shows an information, success, warning, or error message, with optional actions and a dismiss button.
    /// </summary>
    public partial class MessageBar : BaseComponentViewModel
    {
        /// <summary>The message.</summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        [Parameter]
        public MessageBarType MessageBarType { get; set; } = MessageBarType.Info;

        /// <summary>Buttons or links shown with the message: at the right on one line, below the text otherwise.</summary>
        [Parameter]
        public RenderFragment Actions { get; set; }

        /// <summary>When true (the default) long text wraps and actions sit below it; when false the bar keeps to one line.</summary>
        [Parameter]
        public bool IsMultiline { get; set; } = true;

        /// <summary>On a one-line bar, cuts the text off with an ellipsis and adds a button that expands it.</summary>
        [Parameter]
        public bool Truncated { get; set; }

        /// <summary>Whether the bar is shown. Dismissing it sets this to false.</summary>
        [Parameter]
        public bool IsOpen { get; set; } = true;

        [Parameter]
        public EventCallback<bool> IsOpenChanged { get; set; }

        /// <summary>Shows a close button.</summary>
        [Parameter]
        public bool CanDismiss { get; set; }

        /// <summary>Invoked when the user dismisses the bar.</summary>
        [Parameter]
        public EventCallback OnDismiss { get; set; }

        [Parameter]
        public string DismissButtonAriaLabel { get; set; } = "Close";

        private readonly string _textId = $"message-bar-{Guid.NewGuid():N}";
        private bool _expanded;

        private bool IsSingleLine => !IsMultiline;

        private string TypeClass => TypeCssClass(MessageBarType);

        private string Role => RoleFor(MessageBarType);

        private string Glyph => MessageBarType switch
        {
            MessageBarType.Error => StatusIcons.Error,
            MessageBarType.Blocked => StatusIcons.Blocked,
            MessageBarType.Warning or MessageBarType.SevereWarning => StatusIcons.Warning,
            MessageBarType.Success => StatusIcons.Success,
            _ => StatusIcons.Info
        };

        private string AriaLive => IsUrgent(MessageBarType) ? "assertive" : "polite";

        internal static bool IsUrgent(MessageBarType type) =>
            type is MessageBarType.Error or MessageBarType.Blocked or MessageBarType.SevereWarning;

        internal static string RoleFor(MessageBarType type) => IsUrgent(type) ? "alert" : "status";

        internal static string TypeCssClass(MessageBarType type) => type switch
        {
            MessageBarType.Error => "error",
            MessageBarType.Blocked => "blocked",
            MessageBarType.SevereWarning => "severe-warning",
            MessageBarType.Success => "success",
            MessageBarType.Warning => "warning",
            _ => "info"
        };

        private void ToggleExpanded() => _expanded = !_expanded;

        private async Task DismissAsync()
        {
            IsOpen = false;
            await IsOpenChanged.InvokeAsync(false);
            await OnDismiss.InvokeAsync();
        }
    }
}
