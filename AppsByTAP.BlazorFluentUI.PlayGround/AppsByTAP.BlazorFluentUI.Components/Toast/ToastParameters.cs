using System.Collections;
using System.Collections.Generic;

namespace AppsByTAP.BlazorFluentUI.Components.Toast
{
    /// <summary>
    /// Parameters for a custom toast component shown with <see cref="IToastService.ShowToast{TComponent}"/>.
    /// </summary>
    public sealed class ToastParameters : IEnumerable<KeyValuePair<string, object>>
    {
        private readonly Dictionary<string, object> _values = new();

        /// <summary>Adds or replaces a parameter. Returns this object so calls can be chained.</summary>
        public ToastParameters Add(string name, object value)
        {
            _values[name] = value;
            return this;
        }

        public object this[string name]
        {
            get => _values[name];
            set => _values[name] = value;
        }

        public int Count => _values.Count;

        internal IDictionary<string, object> ToDictionary() => new Dictionary<string, object>(_values);

        public IEnumerator<KeyValuePair<string, object>> GetEnumerator() => _values.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
