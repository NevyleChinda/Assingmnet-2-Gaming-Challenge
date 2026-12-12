using System;
using System.Collections.Generic;
using System.Text;
/*
 * Name: Nevyle Chinda 
 * Filename: Rule.cs
 * Date: 2026-12-11
 * Description: This file contains the Rules class, which is used to define the rules of the game. The Rules class is used to store the rules of the game.
 */

namespace Assingmnet_2_Gaming_Challenge
{
    /// <summary>
    /// A timed rule: if the Action happens before the time is up, the Consequence applies.
    /// </summary>
    internal abstract class Rule
    {

        // How many times to try for a rule that fits the severity limit before giving up
        private const int MaximumGenerationAttempts = 1000;

        /// <summary>
        /// Possible actions, loaded from Actions.json when the program starts.
        /// Each has a rating from 1 to 10 for how easy it is to trigger.
        /// </summary>
        public static List<RatedItem> PossibleActions { get; set; } = new List<RatedItem>();

        /// <summary>
        /// Possible consequences, loaded from Consequences.json when the program starts.
        /// Each has a rating from 1 to 10 for how impactful it is.
        /// </summary>
        public static List<RatedItem> PossibleConsequences { get; set; } = new List<RatedItem>();

        // Random number generator shared by all rule generation
        private static readonly Random RandomNumbers = new Random();

        // Variables
        private int timeRemaining;
        private string action;
        private string consequence;

        // Constructors

        /// <summary>
        /// The constructor for the Rules class
        /// </summary>
       
        public Rule(int timeRemaining, string action, string consequence)
        {
            if (!IsValid(timeRemaining, action, consequence, out string errorMessage))
            {
                throw new ArgumentException(errorMessage);
            }

            this.timeRemaining = timeRemaining;
            this.action = action.Trim();
            this.consequence = consequence.Trim();
            StartingTime = timeRemaining;
            IsDisabled = false;
            IsGenerated = false;
        }

        // The seconds this rule started with
        public int StartingTime { get; }
        // True when the rule is paused; a disabled rule does not count down
        public bool IsDisabled { get; set; }
        // True when the program created this rule randomly (so it gets replaced when it expires)
        public bool IsGenerated { get; set; }


        // Getters and Setters

        /// <summary>
        /// Seconds left on the timer.
        /// </summary>
        public int Time
        {
            get { return timeRemaining; }
            set 
            { if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Time cannot be negative.");
                }
            
                timeRemaining = value; }
        }

        /// <summary>
        /// What triggers the rule.
        /// </summary>
        public string Action
        {
            get { return action; }
            set 
            { 
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Action cannot be null or empty.");
                }
                

                action = value.Trim(); }
        }

        /// <summary>
        /// What happens when the rule is triggered.
        /// </summary>
        public string Consequence
        {
            get { return consequence; }
            set 
            { 
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Consequence cannot be null or empty.");
                }
                consequence = value.Trim(); }
        }

        /// <summary>
        /// The remaining timeRemaining formatted as mm:ss, 
        /// </summary>
        public string TimeText
        {
            get { return $"{timeRemaining / 60:00}:{timeRemaining % 60:00}"; }
        }

        // Methods

        /// <summary>
        /// Removes one second from the timer 
        /// </summary>
        /// <returns>True if the timeRemaining has reached zero (the rule has expired); otherwise false.</returns>
        public bool CountDown()
        {
            if (timeRemaining > 0)
            {
                timeRemaining--;
            }

            return timeRemaining == 0;
        }

        /// <summary>
        /// Builds a replacement for this rule with a new random action and consequence.
        /// Each rule type decides how its replacement is made.
        /// </summary>
        public abstract Rule Reroll(bool allowHighSeverity);

        /// <summary>
        /// Builds the wording of the rule. Subclasses add their own details in front.
        /// </summary>
        public virtual string GetDisplayText()
        {
            string pausedNote = IsDisabled ? "[PAUSED] " : string.Empty;
            return $"{pausedNote}{action}, {consequence}";
        }

        /// <summary>
        /// Copies the remaining time and paused state  onto a replacement rule.
        /// </summary>
        protected void CopyStateTo(Rule newRule)
        {
            newRule.timeRemaining = timeRemaining;
            newRule.IsDisabled = IsDisabled;
            newRule.IsGenerated = IsGenerated;
        }

        /// <summary>
        /// Generates a random rule by combining a random action with a random consequence.
        /// </summary>
        public static Rule GenerateRandomRule(int timeInSeconds, bool allowHighSeverity)
        {
            if (PossibleActions.Count == 0 || PossibleConsequences.Count == 0)
            {
                throw new InvalidRuleException("No actions or consequences have been loaded.");
            }

            for (int attempt = 0; attempt < MaximumGenerationAttempts; attempt++)
            {
                // Select a random action and consequence from the lists
                RatedItem randomAction =
                    PossibleActions[RandomNumbers.Next(PossibleActions.Count)];
                RatedItem randomConsequence =
                    PossibleConsequences[RandomNumbers.Next(PossibleConsequences.Count)];

                // Create a new rule, which validates itself
                SeverityRule candidate = new SeverityRule(
                    timeInSeconds,
                    randomAction.Text,
                    randomConsequence.Text,
                    randomAction.Rating,
                    randomConsequence.Rating);

                if (allowHighSeverity || !candidate.IsHighSeverity)
                {
                    candidate.IsGenerated = true;
                    return candidate;
                }
            }

            throw new InvalidRuleException("Could not generate a rule that fits the severity limit.");
        }

        /// <summary>
        /// Generates a random standard rule (no severity rating).
        /// </summary>
        public static Rule GenerateRandomStandardRule(int timeInSeconds)
        {
            return new StandardRule(
                timeInSeconds,
                PossibleActions[RandomNumbers.Next(PossibleActions.Count)].Text,
                PossibleConsequences[RandomNumbers.Next(PossibleConsequences.Count)].Text);
        }

        /// <summary>
        /// Validates the values needed to create a rule.
        /// </summary>

        public static bool IsValid(int time, string action, string consequence, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (time <= 0)
            {
                errorMessage = "A rule's timeRemaining must be greater than zero.";
                return false;
            }

            if (!IsTextValid(action))
            {
                errorMessage = "A rule's action cannot be blank.";
                return false;
            }

            if (!IsTextValid(consequence))
            {
                errorMessage = "A rule's consequence cannot be blank.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Checks that text is not null, empty or only whitespace.
        /// </summary>
        public static bool IsTextValid(string text)
        {
            return !string.IsNullOrWhiteSpace(text);
        }
        /// <summary>
        /// Returns the line shown in the rule list: the time followed by the rule text.
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"{TimeText}    {GetDisplayText()}";
        }

        /// <summary>
        /// Copies this rule into a plain object that can be saved.
        /// </summary>
        public RuleData ToData()
        {
            RuleData data = new RuleData
            {
                RuleType = this is SeverityRule ? "Severity" : "Standard",
                StartingTime = StartingTime,
                TimeRemaining = timeRemaining,
                Action = action,
                Consequence = consequence,
                IsDisabled = IsDisabled,
                IsGenerated = IsGenerated
            };

            if (this is SeverityRule severityRule)
            {
                data.TriggerEase = severityRule.TriggerEase;
                data.ConsequenceImpact = severityRule.ConsequenceImpact;
            }

            return data;
        }

        /// <summary>
        /// Rebuilds a rule from saved data. Invalid data makes the constructors throw,
        /// so a damaged save file cannot create an invalid rule.
        /// </summary>
        public static Rule FromData(RuleData data)
        {
            Rule rule;

            if (data.RuleType == "Severity")
            {
                rule = new SeverityRule(data.StartingTime, data.Action, data.Consequence,
                                        data.TriggerEase, data.ConsequenceImpact);
            }
            else
            {
                rule = new StandardRule(data.StartingTime, data.Action, data.Consequence);
            }

            // The constructor set the time to the starting time, so restore what was left
            rule.Time = data.TimeRemaining;
            rule.IsDisabled = data.IsDisabled;
            rule.IsGenerated = data.IsGenerated;
            return rule;
        }
    }
}
