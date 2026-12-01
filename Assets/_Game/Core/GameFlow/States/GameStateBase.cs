namespace ZWD.Core.GameFlow.States
{
    public abstract class GameStateBase : IGameState
    {
        public abstract GameStateId Id { get; }
        public virtual void Enter() { }
        public virtual void Tick(float deltaTime) { }
        public virtual void Exit() { }
    }
}
