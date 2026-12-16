using AppsByTAP.BlazorFluentUI.Components.Common;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AppsByTAP.BlazorFluentUI.Components.ChoiceGroup
{
    public partial class ChoiceGroup<T> : ComponentBase
    {
        [Parameter]
        public string Label { get; set; }
        [Parameter]
        public RenderFragment ChildContent { get; set; }
        [Parameter]
        public EventCallback<T> SelectionChanged { get; set; }

        private T _selectedItem;
        [Parameter]
        public T SelectedItem 
        {
            get => _selectedItem;
            set
            {
                // Only a real change is reported. Reporting the same value again made the parent re-render,
                // pass the value back, and loop forever while no matching Choice had registered yet.
                var changed = !EqualityComparer<T>.Default.Equals(_selectedItem, value);
                _selectedItem = value;

                var choice = _choises.FirstOrDefault(x => EqualityComparer<T>.Default.Equals(x.Value, value));

                if (!ReferenceEquals(choice, SelectedChoice))
                {
                    SelectedChoice = choice;
                    SelectionChanged_ChildUpdate?.Invoke();
                }

                if (changed)
                {
                    SelectedItemChanged.InvokeAsync(value);
                }
            }
        }
        [Parameter]
        public EventCallback<T> SelectedItemChanged { get; set; }
        [Parameter]
        public GroupDirection GroupDirection { get; set; } = GroupDirection.Vertical;
        [Parameter]
        public bool Disabled { get; set; }

        public event Action SelectionChanged_ChildUpdate;

        private Choice<T> _selectedChoise;
        public Choice<T> SelectedChoice
        {
            get => _selectedChoise;
            set
            {
                if(_selectedChoise == value) { return; }

                _selectedChoise = value;
            }
        }

        private List<Choice<T>> _choises = new List<Choice<T>>();

        protected override void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                if (SelectedItem is not null)
                {
                    ChildSelected(_choises.FirstOrDefault(x => EqualityComparer<T>.Default.Equals(x.Value, SelectedItem)));
                }
            }
        }

        public void Register(Choice<T> child)
        {
            if(!_choises.Contains(child))
            {
                _choises.Add(child);

                // A Choice that registers after SelectedItem was set still has to show as selected.
                if (SelectedChoice is null && _selectedItem is not null && EqualityComparer<T>.Default.Equals(child.Value, _selectedItem))
                {
                    SelectedChoice = child;
                }
            }
        }

        public async void ChildSelected(Choice<T> selectedChild)
        {
            if(selectedChild is not null)
            {
                SelectedItem = selectedChild.Value;
                await SelectionChanged.InvokeAsync(selectedChild.Value);
            }
        }
    }
}
