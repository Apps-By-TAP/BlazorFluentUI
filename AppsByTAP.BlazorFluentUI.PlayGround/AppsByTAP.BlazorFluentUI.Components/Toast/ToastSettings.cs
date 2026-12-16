using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Toast
{
    /// <summary>
    /// Settings for one toast. Every value left null uses the matching ToastHost parameter.
    /// Pass them as the configure callback of an IToastService method: <c>settings =&gt; settings.Timeout = 10</c>.
    /// </summary>
    public sealed class ToastSettings
    {
        /// <summary>Bold text above the message.</summary>
        public string Title { get; set; }

        /// <summary>Seconds before the toast closes.</summary>
        public int? Timeout { get; set; }

        /// <summary>When true the toast stays until it is closed.</summary>
        public bool? DisableTimeout { get; set; }

        /// <summary>Shows a bar that shrinks until the toast closes.</summary>
        public bool? ShowProgressBar { get; set; }

        public bool? ShowCloseButton { get; set; }

        /// <summary>Stops the countdown while the pointer is over the toast or focus is inside it.</summary>
        public bool? PauseProgressOnHover { get; set; }

        /// <summary>Seconds the toast stays after the pointer leaves it, when PauseProgressOnHover is on. 0 resumes the remaining time.</summary>
        public int? ExtendedTimeout { get; set; }

        public bool? ShowIcon { get; set; }

        /// <summary>Replaces the level's icon.</summary>
        public RenderFragment Icon { get; set; }

        /// <summary>CSS classes added to this toast.</summary>
        public string AdditionalClasses { get; set; }

        /// <summary>Stacks this toast at another position than the host's.</summary>
        public ToastPosition? Position { get; set; }

        /// <summary>Runs when the toast body is clicked. The toast then closes.</summary>
        public Func<Task> OnClick { get; set; }
    }
}
