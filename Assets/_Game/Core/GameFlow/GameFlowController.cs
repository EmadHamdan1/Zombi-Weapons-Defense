using System;
using System.Collections.Generic;
using ZWD.Core.Events;
using ZWD.Core.StateMachines;

namespace ZWD.Core.GameFlow
{
    /// <summary>Drives the core loop and announces every change on the event bus.</summary>
    public sealed class GameFlowController : IGameFlow
    {
        private const GameStateId InitialState = GameStateId.Preparation;

        private readonly StateMachine<GameStateId> _machine =
            new StateMachine<GameStateId>(GameFlowRules.CanTransition);

        public GameFlowController(IReadOnlyList<IGameState> states, IEventBus eventBus)
        {
            if (states == null) throw new ArgumentNullException(nameof(states));
            if (eventBus == null) throw new ArgumentNullException(nameof(eventBus));

            for (var i = 0; i < states.Count; i++) _machine.Register(states[i].Id, states[i]);

            // Fail at startup, not in the middle of a run, if a state was not registered.
            foreach (GameStateId id in Enum.GetValues(typeof(GameStateId)))
            {
                if (!_machine.IsRegistered(id))
                    throw new InvalidOperationException($"No IGameState is registered for '{id}'.");
            }

            _machine.Changed += (previous, current) =>
                eventBus.Publish(new GameStateChangedEvent(previous, current));
        }

        public bool HasStarted => _machine.HasStarted;

        public GameStateId Current => _machine.CurrentId;

        public bool CanChangeTo(GameStateId next) => HasStarted && _machine.CanChangeTo(next);

        public void Start()
        {
            if (HasStarted) throw new InvalidOperationException("The game flow has already started.");
            _machine.ChangeState(InitialState);
        }

        public void ChangeState(GameStateId next)
        {
            if (!HasStarted) throw new InvalidOperationException("The game flow has not started yet.");
            _machine.ChangeState(next);
        }

        public void Tick(float deltaTime) => _machine.Tick(deltaTime);
    }
}
