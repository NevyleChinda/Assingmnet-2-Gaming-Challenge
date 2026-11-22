using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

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

        /// <summary>
        /// The constructor for the SeverityRule class.
        /// </summary>
        public SeverityRule(int time, string action, string consequence, int triggerEase, int consequenceImpact)
           : base(time, action, consequence)
        {
            TriggerEase = triggerEase;
            ConsequenceImpact = consequenceImpact;
        }

        /// <summary>
        /// How easy the action is to trigger, from 1 (hard) to 10 (easy).
        /// </summary>
        public int TriggerEase
        {
            get { return triggerEase; }
            set
            {
                ValidateRating(value, "Trigger ease");
                triggerEase = value;
            }
        }

        /// <summary>
        /// How impactful the consequence is, from 1 (mild) to 10 (brutal).
        /// </summary>
        public int ConsequenceImpact
        {
            get { return consequenceImpact; }
            set
            {
                ValidateRating(value, "Consequence impact");
                consequenceImpact = value;
            }
        }

        /// <summary>
        /// The overall severity (1-10): the average of the ease and the impact, rounded up.
        /// An easy-to-trigger action with a painful consequence is the most severe.
        /// </summary>
        public int SeverityLevel
        {
            get
            {
                return (int)Math.Round((triggerEase + consequenceImpact) / 2.0, MidpointRounding.AwayFromZero);
            }
        }

        /// <summary>
        /// True when the severity is above the high severity threshold.
        /// </summary>
        public bool IsHighSeverity
        {
            get { return SeverityLevel > HighSeverityThreshold; }
        }

        /// <summary>
        /// Builds a new severity rule with a random action and consequence that fits the limit.
        /// </summary>
        public override Rule Reroll(bool allowHighSeverity)
        {
            Rule newRule = GenerateRandomRule(StartingTime, allowHighSeverity);
            CopyStateTo(newRule);
            return newRule;
        }

        /// <summary>
        /// Adds the severity level to the text.
        /// </summary>
        public override string GetDisplayText()
        {
            return $"[Severity {SeverityLevel}] " + base.GetDisplayText();
        }

        /// <summary>
        /// Checks that a rating is between the minimum and maximum.
        /// </summary>
        private static void ValidateRating(int value, string name)
        {
            if (value < MinimumRating || value > MaximumRating)
            {
                throw new InvalidRuleException(
                    $"{name} must be between {MinimumRating} and {MaximumRating}.");
            }
        }
    }
}
