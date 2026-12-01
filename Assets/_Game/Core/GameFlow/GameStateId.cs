namespace ZWD.Core.GameFlow
{
    public enum GameStateId
    {
        /// <summary>The player merges and places weapons.</summary>
        Preparation,

        /// <summary>A zombie wave is attacking.</summary>
        Combat,

        /// <summary>The player picks one of three upgrade cards after winning a round.</summary>
        CardSelection,

        /// <summary>Defeat screen. The player may revive or return to preparation.</summary>
        Result
    }
}
