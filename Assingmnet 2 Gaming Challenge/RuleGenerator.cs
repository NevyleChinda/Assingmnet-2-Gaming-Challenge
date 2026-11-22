using System;
using System.Collections.Generic;
using System.Text;

/*
 * Name: Nevyle Chinda
 * Filename: RuleGenerator.cs
 * Date: 2026-10-29
 * Description: Holds the large lists of possible actions and consequences and builds
 *              randomized Rule objects from them. 
 */

namespace Assingmnet_2_Gaming_Challenge
{
    /// <summary>
    /// Creates random rules by combining a random action with a random consequence.
    /// </summary>
    
    internal class RuleGenerator
    {
        // Lists of possible actions and consequences
        private List<string> actions;
        private List<string> consequences;
        // Random number generator
        private Random random;
        /// <summary>
        /// Constructor for the RuleGenerator class.
        /// </summary>
        public RuleGenerator()
        {
            // Initialize the lists of actions and consequences
            actions = new List<string>
            {
            "If you touch fire",
            "If you go indoors",
            "If you take damage",
            "If you open a treasure chest",
            "If you cook a meal",
            "If you ride a horse",
            "If you swim in water",
            "If you defeat an enemy",
            "If you pick up a weapon",
            "If you use the paraglider",
            "If you talk to a villager",
            "If you equip a shield",
            "If you spot a Guardian",
            "If you eat an apple",
            "If you break a weapon",
            "If you find a Korok seed",
            "If you sprint",
            "If you stand in the rain",
            "If you climb a cliff",
            "If you enter a shrine"
            };

            consequences = new List<string>
            {
            "you must discard three shields",
            "you must play with oven mitts on your hands for the rest of this timer",
            "you must do five jumping jacks",
            "you must unequip all of your armour",
            "you must only walk for the rest of this timer",
            "you must drop your strongest weapon",
            "you must close one eye for the rest of this timer",
            "you must take a sip of water",
            "you must use your non-dominant hand on the controller for the rest of this timer",
            "you must speak only in whispers for the rest of this timer",
            "you must eat all of your cooked food",
            "you must mute the game for the rest of this timer",
            "you must hum a tune for the rest of this timer",
            "you must stand up while you play for the rest of this timer",
            "you must stop and stretch for ten seconds",
            "you must name every enemy you see out loud",
            "you must not use the map for the rest of this timer",
            "you must only attack with bare hands for the rest of this timer"
            };

            // Initialize the random number generator
            random = new Random();
        }
        /// <summary>
        /// Generates a random rule by combining a random action with a random consequence.
        /// </summary>
        /// <returns>A new Rule object.</returns>
        public Rule GenerateRandomRule(int timeInSeconds)
        {
            // Select a random action and consequence from the lists
            string action = actions[random.Next(actions.Count)];
            string consequence = consequences[random.Next(consequences.Count)];
            // Create and return a new Rule object
            return new Rule(timeInSeconds, action, consequence);
        }

        /// <summary>
        /// Gives an existing rule a new random action and consequence. The timeRemaining is unchanged.
        /// </summary>
        
        public void RerollRule(Rule rule)
        {
            rule.Action = actions[random.Next(actions.Count)];
            rule.Consequence = consequences[random.Next(consequences.Count)];
        }

    }
}
