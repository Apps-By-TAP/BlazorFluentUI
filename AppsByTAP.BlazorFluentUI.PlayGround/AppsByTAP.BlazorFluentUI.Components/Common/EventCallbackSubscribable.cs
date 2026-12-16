// Adapted from ASP.NET Core QuickGrid and Microsoft Fluent UI Blazor (MIT License,
// Copyright (c) Microsoft Corporation). See THIRD-PARTY-NOTICES.md.

#nullable enable

using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AppsByTAP.BlazorFluentUI.Components.Common
{
    /// <summary>
    /// A list of EventCallbacks that components can subscribe to. Unlike a plain event, invoking the callbacks
    /// re-renders each subscriber and surfaces exceptions through the normal Blazor rendering pipeline.
    /// </summary>
    internal sealed class EventCallbackSubscribable<T>
    {
        private readonly Dictionary<EventCallbackSubscriber<T>, EventCallback<T>> _callbacks = new();

        public Task InvokeCallbacksAsync(T eventArg)
        {
            return _callbacks.Count switch
            {
                0 => Task.CompletedTask,
                1 => _callbacks.Values.Single().InvokeAsync(eventArg),
                _ => Task.WhenAll(_callbacks.Values.Select(callback => callback.InvokeAsync(eventArg))),
            };
        }

        internal void Subscribe(EventCallbackSubscriber<T> owner, EventCallback<T> callback) => _callbacks.Add(owner, callback);

        internal void Unsubscribe(EventCallbackSubscriber<T> owner) => _callbacks.Remove(owner);
    }

    /// <summary>
    /// Represents a subscriber that may be subscribed to an <see cref="EventCallbackSubscribable{T}"/>
    /// and can move its subscription to a different one.
    /// </summary>
    internal sealed class EventCallbackSubscriber<T> : System.IDisposable
    {
        private readonly EventCallback<T> _handler;
        private EventCallbackSubscribable<T>? _existingSubscription;

        public EventCallbackSubscriber(EventCallback<T> handler)
        {
            _handler = handler;
        }

        public void SubscribeOrMove(EventCallbackSubscribable<T>? subscribable)
        {
            if (subscribable != _existingSubscription)
            {
                _existingSubscription?.Unsubscribe(this);
                subscribable?.Subscribe(this, _handler);
                _existingSubscription = subscribable;
            }
        }

        public void Dispose() => _existingSubscription?.Unsubscribe(this);
    }
}
