using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using Microsoft.AspNetCore.Components;

namespace AppsByTAP.BlazorFluentUI.Components.Badge
{
    /// <summary>A small round icon showing a person's availability.</summary>
    public partial class PresenceBadge : BaseComponentViewModel
    {
        [Parameter]
        public PresenceStatus Status { get; set; } = PresenceStatus.Available;

        /// <summary>Draws the status as a ring, the way Fluent marks someone who is also out of office.</summary>
        [Parameter]
        public bool IsOutOfOffice { get; set; }

        /// <summary>Tiny and ExtraSmall draw the color only, without the status glyph.</summary>
        [Parameter]
        public BadgeSize Size { get; set; } = BadgeSize.Medium;

        /// <summary>Accessible name. Defaults to the status, for example "Busy" or "Away, out of office".</summary>
        [Parameter]
        public string AriaLabel { get; set; }

        // Offline, OutOfOffice and Unknown are always rings; the others become rings when also out of office.
        private bool IsHollow => IsOutOfOffice
            || Status is PresenceStatus.Offline or PresenceStatus.OutOfOffice or PresenceStatus.Unknown;

        /// <summary>The default accessible name for a status.</summary>
        public static string LabelFor(PresenceStatus status, bool isOutOfOffice = false)
        {
            string label = status switch
            {
                PresenceStatus.Available => "Available",
                PresenceStatus.Away => "Away",
                PresenceStatus.Busy => "Busy",
                PresenceStatus.DoNotDisturb => "Do not disturb",
                PresenceStatus.Offline => "Offline",
                PresenceStatus.OutOfOffice => "Out of office",
                _ => "Status unknown"
            };

            return isOutOfOffice && status != PresenceStatus.OutOfOffice ? label + ", out of office" : label;
        }

        internal static string StatusClass(PresenceStatus status) => status switch
        {
            PresenceStatus.Available => "presence-available",
            PresenceStatus.Away => "presence-away",
            PresenceStatus.Busy => "presence-busy",
            PresenceStatus.DoNotDisturb => "presence-dnd",
            PresenceStatus.Offline => "presence-offline",
            PresenceStatus.OutOfOffice => "presence-oof",
            _ => "presence-unknown"
        };
    }
}
