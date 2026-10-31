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
    internal class Rules
    {
        // Variables
        private int time;
        private string action;
        private string consequence;

        // Constructors

        /// <summary>
        /// The constructor for the Rules class
        /// </summary>
       
        public Rules(int time, string action, string consequence)
        {
            this.time = time;
            this.action = action;
            this.consequence = consequence;
            
        }

        // Getters and Setters
        public int Time
        {
            get { return time; }
            set 
            { if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Time cannot be negative.");
                }
            
                time = value; }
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
        /// Returns a string representation of the Rules object
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"Time: {time}, Action: {action}, Consequence: {consequence}";
        }
    }
}
