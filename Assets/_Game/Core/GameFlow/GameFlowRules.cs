namespace ZWD.Core.GameFlow
{
    /// <summary>Single source of truth for the core loop.</summary>
    public static class GameFlowRules
    {
        public static bool CanTransition(GameStateId from, GameStateId to)
        {
            switch (from)
            {
                case GameStateId.Preparation:
                    return to == GameStateId.Combat;
                case GameStateId.Combat:
                    return to == GameStateId.CardSelection || to == GameStateId.Result;
                case GameStateId.CardSelection:
                    return to == GameStateId.Preparation;
                case GameStateId.Result:
                    // Combat = revive (rewarded ad, added in the ads phase).
                    return to == GameStateId.Preparation || to == GameStateId.Combat;
                default:
                    return false;
            }
        }
    }
}
