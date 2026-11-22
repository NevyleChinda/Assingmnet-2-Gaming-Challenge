using System;
using System.Collections.Generic;
using System.Text;

/*
 * Name: Nevyle Chinda
 * Filename: StandardRule.cs
 * Date: 2026-11-22
 * Description: A basic rule that behaves exactly like the rule from Assignment 2.
 */

namespace Assingmnet_2_Gaming_Challenge
{
    /// <summary>
    /// The plain rule type: an action, a consequence and a timer.
    /// </summary>
    internal class StandardRule : Rule
    {
        /// <summary>
        /// The constructor for the StandardRule class.
        /// </summary>
        public StandardRule(int time, string action, string consequence)
           : base(time, action, consequence)
        {
        }

        /// <summary>
        /// Builds a new standard rule with random wording. Standard rules have no severity,
        /// so the severity limit does not matter.
        /// </summary>
        public override Rule Reroll(bool allowHighSeverity)
        {
            Rule newRule = GenerateRandomStandardRule(StartingTime);
            CopyStateTo(newRule);
            return newRule;
        }

        /// <summary>
        /// Marks the text as a standard rule.
        /// </summary>
        public override string GetDisplayText()
        {
            return "[Standard] " + base.GetDisplayText();
        }

    }
}
