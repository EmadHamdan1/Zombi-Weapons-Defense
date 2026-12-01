using System;
using UnityEngine;
using ZWD.Core.Events;
using ZWD.Core.GameFlow;

namespace ZWD.App.Debugging
{
    /// <summary>
    /// Temporary on-screen buttons to walk through the core loop before real UI exists.
    /// Added only in the Editor and in Development Builds.
    /// </summary>
    public sealed class GameFlowDebugOverlay : MonoBehaviour
    {
        private const float ReferenceWidth = 360f;

        private static readonly GameStateId[] States = (GameStateId[])Enum.GetValues(typeof(GameStateId));

        private IGameFlow _gameFlow;
        private IDisposable _subscription;

        public void Initialize(IGameFlow gameFlow, IEventBus eventBus)
        {
            _gameFlow = gameFlow;
            _subscription = eventBus.Subscribe<GameStateChangedEvent>(OnStateChanged);
        }

        private void OnDestroy() => _subscription?.Dispose();

        private static void OnStateChanged(GameStateChangedEvent message)
        {
            var previous = message.Previous.HasValue ? message.Previous.Value.ToString() : "(start)";
            Debug.Log($"[GameFlow] {previous} -> {message.Current}");
        }

        private void OnGUI()
        {
            if (_gameFlow == null || !_gameFlow.HasStarted) return;

            var scale = Screen.width / ReferenceWidth;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            GUILayout.BeginArea(new Rect(20f, 60f, ReferenceWidth - 40f, 400f));
            GUILayout.Label($"State: {_gameFlow.Current}");

            for (var i = 0; i < States.Length; i++)
            {
                if (!_gameFlow.CanChangeTo(States[i])) continue;

                if (GUILayout.Button($"Go to {States[i]}", GUILayout.Height(44f)))
                {
                    _gameFlow.ChangeState(States[i]);
                    // The available buttons just changed; stop drawing this IMGUI pass.
                    GUIUtility.ExitGUI();
                }
            }

            GUILayout.EndArea();
        }
    }
}
