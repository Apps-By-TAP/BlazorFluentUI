using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using AppsByTAP.BlazorFluentUI.Components.Expander;
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Accordion
{
    /// <summary>A group of Expanders where opening one closes the others, unless AllowMultipleOpen is set.</summary>
    public partial class Accordion : BaseComponentViewModel
    {
        /// <summary>The Expanders, in order. Their position sets their index.</summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>Index of the open Expander, or -1 when none is open. With AllowMultipleOpen, the one opened last.</summary>
        [Parameter]
        public int SelectedIndex { get; set; } = -1;

        [Parameter]
        public EventCallback<int> SelectedIndexChanged { get; set; }

        /// <summary>Lets several Expanders stay open at once.</summary>
        [Parameter]
        public bool AllowMultipleOpen { get; set; }

        /// <summary>When false, the last open Expander cannot be closed by clicking it.</summary>
        [Parameter]
        public bool AllowCollapseAll { get; set; } = true;

        private readonly List<ExpanderViewModel> _items = new();
        private int _appliedSelectedIndex = -1;
        private bool _initialized;

        protected override async Task OnParametersSetAsync()
        {
            if (_initialized && SelectedIndex != _appliedSelectedIndex)
            {
                _appliedSelectedIndex = SelectedIndex;
                await ApplyAsync(AccordionLogic.Select(OpenStates(), SelectedIndex, AllowMultipleOpen));
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                // The Expanders have registered by now: open the initial SelectedIndex.
                _initialized = true;
                _appliedSelectedIndex = SelectedIndex;

                if (SelectedIndex >= 0)
                {
                    await ApplyAsync(AccordionLogic.Select(OpenStates(), SelectedIndex, AllowMultipleOpen));
                }
            }
        }

        internal void Register(ExpanderViewModel item)
        {
            if (_items.Contains(item))
            {
                return;
            }

            _items.Add(item);

            // Open the initial SelectedIndex before the Expander first renders, so it does not flash closed.
            if (!_initialized && _items.Count - 1 == SelectedIndex)
            {
                _ = item.SetOpenFromAccordionAsync(true);
            }
        }

        internal void Unregister(ExpanderViewModel item) => _items.Remove(item);

        /// <summary>Called by an Expander inside this Accordion when its header is clicked.</summary>
        internal async Task RequestToggleAsync(ExpanderViewModel item)
        {
            var index = _items.IndexOf(item);

            if (index < 0)
            {
                return;
            }

            var open = AccordionLogic.Toggle(OpenStates(), index, AllowMultipleOpen, AllowCollapseAll);
            await ApplyAsync(open);

            var selected = AccordionLogic.SelectedIndex(open, index);

            if (selected != SelectedIndex)
            {
                SelectedIndex = selected;
                _appliedSelectedIndex = selected;
                await SelectedIndexChanged.InvokeAsync(selected);
            }
        }

        private bool[] OpenStates() => _items.Select(item => item.IsOpen).ToArray();

        private async Task ApplyAsync(bool[] open)
        {
            // Snapshot: an IsOpenChanged handler may re-render and add or remove items.
            var items = _items.ToArray();

            for (var i = 0; i < items.Length && i < open.Length; i++)
            {
                await items[i].SetOpenFromAccordionAsync(open[i]);
            }
        }
    }
}
