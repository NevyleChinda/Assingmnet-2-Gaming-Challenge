using System;
using System.Collections.Generic;
using System.Text;
/*
 * Name: Nevyle Vhinda 
 * File: Rules.cs
 * Date: 2026-10-28
 * Description: This file contains the Rules class, which is used to define the rules of the game. The Rules class is used to store the rules of the game.
 */

namespace Assingmnet_2_Gaming_Challenge
{
    internal class Rule
    {
        // Variables
        private int timeRemaining;
        private string action;
        private string consequence;

        // Constructors

        /// <summary>
        /// The constructor for the Rules class
        /// </summary>
       
        public Rule(int time, string action, string consequence)
        {
            if (!IsValid(time, action, consequence, out string errorMessage))
            {
                throw new ArgumentException(errorMessage);
            }

            this.timeRemaining = time;
            this.action = action;
            this.consequence = consequence;
            StartingTime = time;
        }

        // The seconds this rule started with
        public int StartingTime { get; }


        // Getters and Setters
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

        public string Action
        {
            get { return action; }
            set 
            { 
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Action cannot be null or empty.");
                }

                action = value; }
        }

        public string Consequence
        {
            get { return consequence; }
            set 
            { 
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Consequence cannot be null or empty.");
                }
                consequence = value; }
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
        /// Returns a string representation of the Rules object
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"Time: {timeRemaining}, Action: {action}, Consequence: {consequence}";
        }
    }
}
