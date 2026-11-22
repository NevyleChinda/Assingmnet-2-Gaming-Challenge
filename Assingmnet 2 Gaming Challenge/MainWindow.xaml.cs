using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

/*
 * Name: Nevyle Chinda
 * Filename: MainWindow.xaml.cs
 * Date: 2026-10-31
 * Description: This file contains the code-behind for the MainWindow.xaml file. It is responsible for handling user interactions and updating the UI.
 */
namespace Assingmnet_2_Gaming_Challenge
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Starting durations, in seconds, of the three rules: 5, 10 and 15 minutes.
        /// </summary>
        private static readonly int[] StartingSeconds = { 5 * 60, 10 * 60, 15 * 60 };

        /// <summary>
        /// Builds and rerolls the random rules.
        /// </summary>
        private readonly RuleGenerator ruleGenerator = new RuleGenerator();

        /// <summary>
        /// The rules currently in effect.
        /// </summary>
        private readonly List<Rule> activeRules = new List<Rule>();

        /// <summary>
        /// The three on-screen text areas, in the same order as activeRules.
        /// </summary>
        private readonly List<TextBlock> ruleTextBlocks = new List<TextBlock>();

        /// <summary>
        /// Fires once per second to update every rule's timer.
        /// </summary>
        private readonly DispatcherTimer countdownTimer = new DispatcherTimer();

        /// <summary>
        /// True while the timers are paused.
        /// </summary>
        private bool isPaused;

        /// <summary>
        /// Creates the starting rules and starts the one-second timer.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            // Match each TextBlock on the screen to the rule it will show.
            ruleTextBlocks.Add(Rule1TextBlock);
            ruleTextBlocks.Add(Rule2TextBlock);
            ruleTextBlocks.Add(Rule3TextBlock);

            // Make one rule for each starting duration (5, 10 and 15 minutes).
            foreach (int seconds in StartingSeconds)
            {
                activeRules.Add(ruleGenerator.GenerateRandomRule(seconds));
            }

            RefreshDisplay();

            countdownTimer.Interval = TimeSpan.FromSeconds(1);
            countdownTimer.Tick += CountdownTimer_Tick;
            countdownTimer.Start();

        }

        /// <summary>
        /// Runs every second: subtracts one second from every rule and replaces any that reach zero.
        /// </summary>
        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            for (int index = 0; index < activeRules.Count; index++)
            {
                // Update this rule's timer by one second
                activeRules[index].Time = activeRules[index].Time - 1;

                // When the Time becomes 0, remove the rule and add a new one of the same length
                if (activeRules[index].Time == 0)
                {
                    activeRules[index] = ruleGenerator.GenerateRandomRule(activeRules[index].StartingTime);
                }
            }

            RefreshDisplay();
        }

        /// <summary>
        /// Pauses all timers, or resumes them if they are already paused.
        /// </summary>
        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            isPaused = !isPaused;

            if (isPaused)
            {
                countdownTimer.Stop();
                PauseButton.Content = "Un_pause";
                StatusTextBlock.Text = "All timers are paused.";
            }
            else
            {
                countdownTimer.Start();
                PauseButton.Content = "Pause";
                StatusTextBlock.Text = "Timers are running again.";
            }
        }

        /// <summary>
        /// Gives every active rule a new random action and consequence (timers are unchanged).
        /// </summary>
        private void RerollButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (Rule rule in activeRules)
            {
                ruleGenerator.RerollRule(rule);
            }

            RefreshDisplay();

            StatusTextBlock.Text = "All rules have been rerolled.";
        }

        /// <summary>
        /// Shows each rule's current timeRemaining and wording in its TextBlock.
        /// </summary>
        private void RefreshDisplay()
        {
            for (int index = 0; index < activeRules.Count; index++)
            {
                ruleTextBlocks[index].Text = $"{activeRules[index].TimeText}    {activeRules[index]}";
            }
        }
    }
}
    