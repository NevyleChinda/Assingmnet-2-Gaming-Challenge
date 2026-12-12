/*
 * Name: Nevyle Chinda
 * Filename: GameData.cs
 * Date: 2026-12-11
 * Description: Everything that is saved when the player saves their progress.
 */

namespace Assingmnet_2_Gaming_Challenge
{
    /// <summary>
    /// The complete saved state of a game.
    /// </summary>
    internal class GameData
    {
        public List<RuleData> Rules { get; set; } = new List<RuleData>();
        public int CompletedRuleCount { get; set; }
        public int TotalSecondsPlayed { get; set; }

        /// <summary>
        /// The number of completed rules the player is aiming for.
        /// </summary>
        public int GoalRuleCount { get; set; } = 10;

        public bool IsPaused { get; set; }
    }
}