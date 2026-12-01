using UnityEngine;
using VContainer;
using VContainer.Unity;
using ZWD.App.Debugging;
using ZWD.Core.Events;
using ZWD.Core.GameFlow;
using ZWD.Core.GameFlow.States;

namespace ZWD.App
{
    /// <summary>Composition root: the only place that decides which implementation each system gets.</summary>
    public sealed class GameLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance<IEventBus>(new EventBus(Debug.LogException));

            RegisterGameFlow(builder);
            builder.RegisterEntryPoint<GameBootstrapper>();

            if (Debug.isDebugBuild) RegisterDebugTools(builder);
        }

        private static void RegisterGameFlow(IContainerBuilder builder)
        {
            builder.Register<PreparationState>(Lifetime.Singleton).As<IGameState>();
            builder.Register<CombatState>(Lifetime.Singleton).As<IGameState>();
            builder.Register<CardSelectionState>(Lifetime.Singleton).As<IGameState>();
            builder.Register<ResultState>(Lifetime.Singleton).As<IGameState>();

            builder.Register<GameFlowController>(Lifetime.Singleton).AsSelf().As<IGameFlow>();
        }

        private void RegisterDebugTools(IContainerBuilder builder)
        {
            builder.RegisterBuildCallback(container =>
            {
                var overlay = gameObject.AddComponent<GameFlowDebugOverlay>();
                overlay.Initialize(container.Resolve<IGameFlow>(), container.Resolve<IEventBus>());
            });
        }
    }
}
