using System;
using System.Collections.Generic;
using System.Text;
/*
 * Name: Nevyle Vhinda 
 * File: Rules.cs
 * Date: 2026-11-22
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

        // Lists of possible actions and consequences. Each has a rating from 1 to 10:
        // for actions, how easy it is to trigger; for consequences, how impactful it is.
        private static readonly List<(string Text, int Rating)> PossibleActions =
            new List<(string Text, int Rating)>
            {
                ("If you touch fire", 7),
                ("If you go indoors", 6),
                ("If you take damage", 8),
                ("If you open a treasure chest", 4),
                ("If you cook a meal", 3),
                ("If you ride a horse", 5),
                ("If you swim in water", 5),
                ("If you defeat an enemy", 7),
                ("If you pick up a weapon", 6),
                ("If you use the paraglider", 4),
                ("If you talk to a villager", 5),
                ("If you equip a shield", 4),
                ("If you spot a Guardian", 3),
                ("If you eat an apple", 3),
                ("If you break a weapon", 6),
                ("If you find a Korok seed", 2),
                ("If you sprint", 8),
                ("If you stand in the rain", 4),
                ("If you climb a cliff", 6),
                ("If you enter a shrine", 3)
            };

        private static readonly List<(string Text, int Rating)> PossibleConsequences =
           new List<(string Text, int Rating)>
           {
                ("you must discard three shields", 8),
                ("you must play with oven mitts on your hands for the rest of this timer", 7),
                ("you must do five jumping jacks", 4),
                ("you must unequip all of your armour", 6),
                ("you must only walk for the rest of this timer", 5),
                ("you must drop your strongest weapon", 8),
                ("you must close one eye for the rest of this timer", 5),
                ("you must take a sip of water", 1),
                ("you must use your non-dominant hand on the controller for the rest of this timer", 7),
                ("you must speak only in whispers for the rest of this timer", 3),
                ("you must eat all of your cooked food", 6),
                ("you must mute the game for the rest of this timer", 3),
                ("you must hum a tune for the rest of this timer", 2),
                ("you must stand up while you play for the rest of this timer", 3),
                ("you must stop and stretch for ten seconds", 2),
                ("you must name every enemy you see out loud", 4),
                ("you must not use the map for the rest of this timer", 4),
                ("you must only attack with bare hands for the rest of this timer", 9)
           };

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
            for (int attempt = 0; attempt < MaximumGenerationAttempts; attempt++)
            {
                // Select a random action and consequence from the lists
                (string Text, int Rating) randomAction =
                    PossibleActions[RandomNumbers.Next(PossibleActions.Count)];
                (string Text, int Rating) randomConsequence =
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
    }
}
