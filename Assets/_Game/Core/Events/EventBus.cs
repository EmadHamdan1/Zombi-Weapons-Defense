using System;
using System.Collections.Generic;

namespace ZWD.Core.Events
{
    /// <summary>
    /// Handler arrays are copy-on-write: publishing does not allocate, and handlers may
    /// safely subscribe or unsubscribe while an event is being dispatched.
    /// Changes take effect from the next publish.
    /// </summary>
    public sealed class EventBus : IEventBus
    {
        private readonly Dictionary<Type, Delegate[]> _handlers = new Dictionary<Type, Delegate[]>();
        private readonly Action<Exception> _onHandlerError;

        /// <param name="onHandlerError">Receives exceptions thrown by handlers, so one failing handler does not block the others.</param>
        public EventBus(Action<Exception> onHandlerError)
        {
            _onHandlerError = onHandlerError ?? throw new ArgumentNullException(nameof(onHandlerError));
        }

        public IDisposable Subscribe<TEvent>(Action<TEvent> handler) where TEvent : struct
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));

            var key = typeof(TEvent);
            _handlers.TryGetValue(key, out var current);
            var length = current?.Length ?? 0;
            var next = new Delegate[length + 1];
            if (length > 0) Array.Copy(current, next, length);
            next[length] = handler;
            _handlers[key] = next;

            return new Subscription(this, key, handler);
        }

        public void Publish<TEvent>(TEvent message) where TEvent : struct
        {
            if (!_handlers.TryGetValue(typeof(TEvent), out var snapshot)) return;

            for (var i = 0; i < snapshot.Length; i++)
            {
                try
                {
                    ((Action<TEvent>)snapshot[i]).Invoke(message);
                }
                catch (Exception exception)
                {
                    _onHandlerError(exception);
                }
            }
        }

        private void Unsubscribe(Type key, Delegate handler)
        {
            if (!_handlers.TryGetValue(key, out var current)) return;

            var index = Array.IndexOf(current, handler);
            if (index < 0) return;

            if (current.Length == 1)
            {
                _handlers.Remove(key);
                return;
            }

            var next = new Delegate[current.Length - 1];
            Array.Copy(current, 0, next, 0, index);
            Array.Copy(current, index + 1, next, index, current.Length - index - 1);
            _handlers[key] = next;
        }

        private sealed class Subscription : IDisposable
        {
            private EventBus _bus;
            private readonly Type _key;
            private readonly Delegate _handler;

            public Subscription(EventBus bus, Type key, Delegate handler)
            {
                _bus = bus;
                _key = key;
                _handler = handler;
            }

            public void Dispose()
            {
                _bus?.Unsubscribe(_key, _handler);
                _bus = null;
            }
        }
    }
}
