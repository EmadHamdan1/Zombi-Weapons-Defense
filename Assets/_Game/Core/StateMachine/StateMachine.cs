using System;
using System.Collections.Generic;

namespace ZWD.Core.StateMachines
{
    /// <summary>
    /// Generic finite state machine. A change requested from inside Enter, Exit or the
    /// <see cref="Changed"/> event is queued and runs after the current change finishes,
    /// so listeners always observe transitions in order.
    /// </summary>
    public sealed class StateMachine<TId> where TId : struct
    {
        private readonly Dictionary<TId, IState> _states = new Dictionary<TId, IState>();
        private readonly Queue<TId> _pending = new Queue<TId>();
        private readonly Func<TId, TId, bool> _canTransition;
        private IState _current;
        private bool _isTransitioning;

        /// <param name="canTransition">Optional rule (from, to). Every transition is allowed when null.</param>
        public StateMachine(Func<TId, TId, bool> canTransition = null)
        {
            _canTransition = canTransition;
        }

        /// <summary>Raised after the new state has been entered: (previous, current). Previous is null on start.</summary>
        public event Action<TId?, TId> Changed;

        public bool HasStarted => _current != null;

        public TId CurrentId { get; private set; }

        public void Register(TId id, IState state)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            if (_states.ContainsKey(id)) throw new InvalidOperationException($"State '{id}' is already registered.");
            _states.Add(id, state);
        }

        public bool IsRegistered(TId id) => _states.ContainsKey(id);

        public bool CanChangeTo(TId id)
        {
            if (!IsRegistered(id)) return false;
            return !HasStarted || _canTransition == null || _canTransition(CurrentId, id);
        }

        public void ChangeState(TId id)
        {
            _pending.Enqueue(id);
            if (_isTransitioning) return;

            _isTransitioning = true;
            try
            {
                while (_pending.Count > 0) Apply(_pending.Dequeue());
            }
            finally
            {
                _pending.Clear();
                _isTransitioning = false;
            }
        }

        public void Tick(float deltaTime) => _current?.Tick(deltaTime);

        private void Apply(TId id)
        {
            if (!_states.TryGetValue(id, out var next))
                throw new InvalidOperationException($"State '{id}' is not registered.");

            TId? previous = null;
            if (_current != null)
            {
                if (!CanChangeTo(id))
                    throw new InvalidOperationException($"Transition '{CurrentId}' -> '{id}' is not allowed.");

                previous = CurrentId;
                _current.Exit();
            }

            _current = next;
            CurrentId = id;
            next.Enter();
            Changed?.Invoke(previous, id);
        }
    }
}
