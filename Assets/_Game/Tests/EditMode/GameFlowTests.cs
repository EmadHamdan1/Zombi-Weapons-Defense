using System;
using System.Collections.Generic;
using NUnit.Framework;
using ZWD.Core.Events;
using ZWD.Core.GameFlow;
using ZWD.Core.GameFlow.States;

namespace ZWD.Tests
{
    public sealed class GameFlowTests
    {
        private EventBus _bus;
        private GameFlowController _flow;
        private List<GameStateId> _history;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus(exception => Assert.Fail(exception.ToString()));
            _history = new List<GameStateId>();
            _bus.Subscribe<GameStateChangedEvent>(message => _history.Add(message.Current));
            _flow = new GameFlowController(AllStates(), _bus);
        }

        private static IGameState[] AllStates() => new IGameState[]
        {
            new PreparationState(), new CombatState(), new CardSelectionState(), new ResultState()
        };

        [Test]
        public void Start_EntersPreparation()
        {
            _flow.Start();

            Assert.AreEqual(GameStateId.Preparation, _flow.Current);
            CollectionAssert.AreEqual(new[] { GameStateId.Preparation }, _history);
        }

        [Test]
        public void WinningRound_LoopsBackToPreparation()
        {
            _flow.Start();
            _flow.ChangeState(GameStateId.Combat);
            _flow.ChangeState(GameStateId.CardSelection);
            _flow.ChangeState(GameStateId.Preparation);

            Assert.AreEqual(GameStateId.Preparation, _flow.Current);
        }

        [Test]
        public void Defeat_AllowsRevive()
        {
            _flow.Start();
            _flow.ChangeState(GameStateId.Combat);
            _flow.ChangeState(GameStateId.Result);

            Assert.IsTrue(_flow.CanChangeTo(GameStateId.Combat));
        }

        [Test]
        public void IllegalTransition_Throws_AndKeepsState()
        {
            _flow.Start();

            Assert.Throws<InvalidOperationException>(() => _flow.ChangeState(GameStateId.CardSelection));
            Assert.AreEqual(GameStateId.Preparation, _flow.Current);

            // The machine must still work after a rejected request.
            _flow.ChangeState(GameStateId.Combat);
            Assert.AreEqual(GameStateId.Combat, _flow.Current);
        }

        [Test]
        public void ChangeRequestedByListener_RunsAfterCurrentChange()
        {
            _bus.Subscribe<GameStateChangedEvent>(message =>
            {
                if (message.Current == GameStateId.Combat) _flow.ChangeState(GameStateId.Result);
            });
            var lateListener = new List<GameStateId>();
            _bus.Subscribe<GameStateChangedEvent>(message => lateListener.Add(message.Current));

            _flow.Start();
            _flow.ChangeState(GameStateId.Combat);

            CollectionAssert.AreEqual(
                new[] { GameStateId.Preparation, GameStateId.Combat, GameStateId.Result }, lateListener);
        }

        [Test]
        public void ChangeBeforeStart_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => _flow.ChangeState(GameStateId.Combat));
        }

        [Test]
        public void MissingState_FailsAtConstruction()
        {
            Assert.Throws<InvalidOperationException>(
                () => new GameFlowController(new IGameState[] { new PreparationState() }, _bus));
        }
    }
}
