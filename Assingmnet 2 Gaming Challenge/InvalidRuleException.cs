using System;
using System.Collections.Generic;
using System.Text;
/*
 * Name: Nevyle Chinda
 * Filename: InvalidRuleException.cs
 * Date: 2026-11-22
 * Description: Custom exception thrown by Rule and its subclasses when a rule fails validation
 *              (empty action, empty consequence, impossible timer, invalid severity rating).
 */

namespace Assingmnet_2_Gaming_Challenge
{
    internal class InvalidRuleException : Exception
    {
        string message;

        /// <summary>
        /// Creates a new InvalidRuleException.
        /// </summary>
        /// <param name="messageValue">The reason that the rule is invalid.</param>
        public InvalidRuleException(string messageValue) : base(messageValue)
        {
            message = "Invalid Rule: " + messageValue;
        }

        /// <summary>
        /// Returns the message from the InvalidRuleException.
        /// </summary>
        public override string Message => message;
    }
}
