using AppsByTAP.BlazorFluentUI.Components.BaseComponent;
using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Expander
{
    public class ExpanderViewModel : BaseComponentViewModel, IDisposable
    {
        [Parameter]
        public RenderFragment Header { get; set; }
        [Parameter]
        public RenderFragment ChildContent { get; set; }
        private bool _isOpen;
        [Parameter]
        public bool IsOpen 
        {
            get => _isOpen;
            set
            {
                if(value == _isOpen) { return; }

                _isOpen = value;
                ChevronIsDown = value;
            }
        }


        [Parameter]
        public EventCallback<bool> IsOpenChanged { get; set; }

        /// <summary>The Accordion this Expander is in, if any. Supplied by the Accordion; not an attribute.</summary>
        [CascadingParameter]
        public Accordion.Accordion ParentAccordion { get; set; }

        protected bool ChevronIsDown { get; set; } = false;

        protected override void OnInitialized()
        {
            base.OnInitialized();
            ParentAccordion?.Register(this);
        }

        protected async Task Clicked()
        {
            if (ParentAccordion is not null)
            {
                await ParentAccordion.RequestToggleAsync(this);
                return;
            }

            IsOpen = !IsOpen;

            await Task.Delay(200);
            await IsOpenChanged.InvokeAsync(IsOpen);
        }

        /// <summary>Opens or closes this Expander on behalf of its Accordion and tells the parent through IsOpenChanged.</summary>
        internal async Task SetOpenFromAccordionAsync(bool open)
        {
            if (open == IsOpen)
            {
                return;
            }

            IsOpen = open;
            StateHasChanged();
            await IsOpenChanged.InvokeAsync(open);
        }

        public void Dispose()
        {
            ParentAccordion?.Unregister(this);
        }
    }
}
