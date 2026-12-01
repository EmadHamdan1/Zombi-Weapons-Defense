using ZWD.Core.StateMachines;

namespace ZWD.Core.GameFlow
{
    public interface IGameState : IState
    {
        GameStateId Id { get; }
    }
}
