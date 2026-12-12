/*
 * Name: Nevyle Chinda
 * Filename: RuleData.cs
 * Date: 2026-12-11
 * Description: A  copy of a rule's information, shaped so it can be saved to and loaded from JSON.
 */

namespace Assingmnet_2_Gaming_Challenge
{
    /// <summary>
    /// The saved form of a Rule. Rule itself cannot be saved directly because it is abstract
    /// and validates its values in its constructor.
    /// </summary>
    internal class RuleData
    {
        /// <summary>
        /// Either "Standard" or "Severity".
        /// </summary>
        public string RuleType { get; set; } = "Standard";

        public int StartingTime { get; set; }
        public int TimeRemaining { get; set; }
        public string Action { get; set; } = string.Empty;
        public string Consequence { get; set; } = string.Empty;
        public bool IsDisabled { get; set; }
        public bool IsGenerated { get; set; }

        /// <summary>
        /// Only used by Severity rules.
        /// </summary>
        public int TriggerEase { get; set; }

        /// <summary>
        /// Only used by Severity rules.
        /// </summary>
        public int ConsequenceImpact { get; set; }
    }
}