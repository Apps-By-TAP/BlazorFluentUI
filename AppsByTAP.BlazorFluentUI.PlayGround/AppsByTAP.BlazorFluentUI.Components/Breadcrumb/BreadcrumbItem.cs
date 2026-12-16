using System;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Breadcrumb
{
    /// <summary>
    /// One step of a <see cref="Breadcrumb"/> path.
    /// </summary>
    public class BreadcrumbItem
    {
        /// <summary>Optional identifier for your own use.</summary>
        public string Key { get; set; }

        public string Text { get; set; }

        /// <summary>Renders the step as a link.</summary>
        public string Href { get; set; }

        /// <summary>Runs when the step is chosen, before the breadcrumb's OnItemClick.</summary>
        public Func<BreadcrumbItem, Task> OnClick { get; set; }

        /// <summary>Any value you want to carry with the step.</summary>
        public object Data { get; set; }
    }
}
