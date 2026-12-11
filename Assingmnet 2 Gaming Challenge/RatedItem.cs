/*
 * Name: Nevyle Chinda
 * Filename: RatedItem.cs
 * Date: 2026-12-11
 * Description: A piece of rule wording (an action or a consequence) with its rating from 1 to 10.
 */

namespace Assingmnet_2_Gaming_Challenge
{
    /// <summary>
    /// An action or consequence text together with its rating.
    /// </summary>
    internal class RatedItem
    {
        /// <summary>
        /// The wording shown to the player.
        /// </summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// For actions, how easy it is to trigger; for consequences, how impactful it is (1-10).
        /// </summary>
        public int Rating { get; set; }
    }
}