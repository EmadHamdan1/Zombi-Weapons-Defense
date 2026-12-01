namespace ZWD.Core.GameFlow
{
    public readonly struct GameStateChangedEvent
    {
        public GameStateChangedEvent(GameStateId? previous, GameStateId current)
        {
            Previous = previous;
            Current = current;
        }

        /// <summary>Null when the game flow starts.</summary>
        public GameStateId? Previous { get; }

        public GameStateId Current { get; }
    }
}
