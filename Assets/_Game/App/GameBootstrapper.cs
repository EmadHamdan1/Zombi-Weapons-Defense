using UnityEngine;
using VContainer.Unity;
using ZWD.Core.GameFlow;

namespace ZWD.App
{
    /// <summary>Applies runtime settings, starts the core loop and ticks it every frame.</summary>
    public sealed class GameBootstrapper : IStartable, ITickable
    {
        private const int TargetFrameRate = 60;

        private readonly GameFlowController _gameFlow;

        public GameBootstrapper(GameFlowController gameFlow)
        {
            _gameFlow = gameFlow;
        }

        public void Start()
        {
            Application.targetFrameRate = TargetFrameRate;
            _gameFlow.Start();
        }

        public void Tick()
        {
            if (_gameFlow.HasStarted) _gameFlow.Tick(Time.deltaTime);
        }
    }
}
