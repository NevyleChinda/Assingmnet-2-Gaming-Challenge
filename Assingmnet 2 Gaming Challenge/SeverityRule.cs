using System;
using System.Collections.Generic;
using System.Text;

/*
 * Name: Nevyle Chinda
 * Filename: SeverityRule.cs
 * Date: 2026-11-22
 * Description: A rule with a SeverityLevel (1-10) worked out from how easy the action is to
 *              trigger and how impactful the consequence is. Used to limit very harsh rules.
 */

namespace Assingmnet_2_Gaming_Challenge
{
    /// <summary>
    /// A rule that is rated for how severe it is.
    /// </summary>
    internal class SeverityRule : Rule
    {
        /// <summary>
        /// The lowest allowed rating.
        /// </summary>
        public const int MinimumRating = 1;

        /// <summary>
        /// The highest allowed rating.
        /// </summary>
        public const int MaximumRating = 10;

        /// <summary>
        /// Severity levels above this number are considered "high severity".
        /// </summary>
        public const int HighSeverityThreshold = 7;

        // Variables
        private int triggerEase;
        private int consequenceImpact;
    }
}
