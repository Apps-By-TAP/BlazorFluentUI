using Microsoft.AspNetCore.Components;
using System;

namespace AppsByTAP.BlazorFluentUI.Components.Toast
{
    /// <summary>What a ToastHost needs to show one toast.</summary>
    internal sealed class ToastRequest
    {
        public ToastRequest(ToastLevel? level, RenderFragment message, Type componentType, ToastParameters parameters, ToastSettings settings)
        {
            Level = level;
            Message = message;
            ComponentType = componentType;
            Parameters = parameters;
            Settings = settings ?? new ToastSettings();
        }

        public Guid Id { get; } = Guid.NewGuid();

        public ToastLevel? Level { get; }

        public RenderFragment Message { get; }

        public Type ComponentType { get; }

        public ToastParameters Parameters { get; }

        public ToastSettings Settings { get; }

        public bool IsCustom => ComponentType != null;
    }
}
