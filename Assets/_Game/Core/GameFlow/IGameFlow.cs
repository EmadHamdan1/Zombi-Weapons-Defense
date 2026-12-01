namespace ZWD.Core.GameFlow
{
    public interface IGameFlow
    {
        bool HasStarted { get; }
        GameStateId Current { get; }
        bool CanChangeTo(GameStateId next);

        /// <exception cref="System.InvalidOperationException">The core loop does not allow this transition.</exception>
        void ChangeState(GameStateId next);
    }
}
