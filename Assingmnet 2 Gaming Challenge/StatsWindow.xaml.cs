/*
 * Name: Nevyle Chinda
 * Filename: StatsWindow.xaml.cs
 * Date: 2026-12-12
 * Description: Code-behind for the statistics window. Shows a snapshot of the game statistics
 *              and validates the goal the player enters.
 */

using System.Windows;

namespace Assingmnet_2_Gaming_Challenge
{
    /// <summary>
    /// Interaction logic for StatsWindow.xaml
    /// </summary>
    public partial class StatsWindow : Window
    {
        /// <summary>
        /// The goal chosen by the player (the original goal if they cancel).
        /// </summary>
        public int GoalRuleCount { get; private set; }

        /// <summary>
        /// Shows the statistics from a snapshot of the game.
        /// </summary>
        internal StatsWindow(GameData data)
        {
            InitializeComponent();

            TimePlayedTextBlock.Text = TimeSpan.FromSeconds(data.TotalSecondsPlayed).ToString(@"hh\:mm\:ss");
            CompletedTextBlock.Text = data.CompletedRuleCount.ToString();
            ActiveTextBlock.Text = data.Rules.Count.ToString();
            GoalTextBox.Text = data.GoalRuleCount.ToString();
            GoalRuleCount = data.GoalRuleCount;

            GoalProgressBar.Maximum = data.GoalRuleCount;
            GoalProgressBar.Value = Math.Min(data.CompletedRuleCount, data.GoalRuleCount);
        }

        /// <summary>
        /// Checks the goal is a whole number of at least 1, then closes the window.
        /// </summary>
        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(GoalTextBox.Text, out int goal) || goal < 1)
            {
                MessageBox.Show("Please enter a whole number of 1 or more for your goal.",
                                "Statistics and Goals", MessageBoxButton.OK, MessageBoxImage.Warning);
                GoalTextBox.Focus();
                return;
            }

            GoalRuleCount = goal;
            DialogResult = true;
        }
    }
}