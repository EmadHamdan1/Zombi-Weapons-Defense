using System;

namespace ZWD.Core.Events
{
    /// <summary>
    /// Type-safe publish/subscribe channel that keeps game systems decoupled.
    /// Events are structs. Main-thread use only.
    /// </summary>
    public interface IEventBus
    {
        /// <summary>Dispose the returned token to unsubscribe.</summary>
        IDisposable Subscribe<TEvent>(Action<TEvent> handler) where TEvent : struct;

        void Publish<TEvent>(TEvent message) where TEvent : struct;
    }
}
