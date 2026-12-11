using System.IO;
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
using System.Text.Json;

/*
 * Name: Nevyle Chinda
 * Filename: MainWindow.xaml.cs
 * Date: 2026-11-22
 * Description: This file contains the code-behind for the MainWindow.xaml file. It manages the
 *              List of active rules, the one-second timer, the active/completed counter, and
 *              catches InvalidRuleException so problems are reported to the user gracefully.
 */
namespace Assingmnet_2_Gaming_Challenge
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Handles all reading and writing of files.
        /// </summary>
        private readonly DataManager dataManager = new DataManager();

        /// <summary>
        /// Starting durations, in seconds, of the three rules: 5, 10 and 15 minutes.
        /// </summary>
        private static readonly int[] StartingSeconds = { 5 * 60, 10 * 60, 15 * 60 };

        /// <summary>
        /// The most high severity rules that may be active at the same time.
        /// </summary>
        private const int MaximumHighSeverityRules = 1;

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
        /// How many rules have run out of time so far.
        /// </summary>
        private int completedRuleCount;

        /// <summary>
        /// Creates the starting rules and starts the one-second timer.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            if (!LoadRuleWording())
            {
                Application.Current.Shutdown();
                return;
            }

            // Match each TextBlock on the screen to the rule it will show.
            ruleTextBlocks.Add(Rule1TextBlock);
            ruleTextBlocks.Add(Rule2TextBlock);
            ruleTextBlocks.Add(Rule3TextBlock);

            // Make one rule for each starting duration (5, 10 and 15 minutes).
            foreach (int seconds in StartingSeconds)
            {
                activeRules.Add(CreateReplacementRule(seconds, null));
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
                // When the time reaches 0, count the rule as completed and add a new one of the same length
                if (activeRules[index].CountDown())
                {
                    completedRuleCount++;
                    activeRules[index] = CreateReplacementRule(activeRules[index].StartingTime, activeRules[index]);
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
                
            }
            else
            {
                countdownTimer.Start();
                PauseButton.Content = "_Pause";
                
            }
        }

        /// <summary>
        /// Gives every active rule a new random action and consequence (timers are unchanged).
        /// </summary>
        private void RerollButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                for (int index = 0; index < activeRules.Count; index++)
                {
                    Rule oldRule = activeRules[index];
                    bool allowHigh = CountHighSeverityRules(oldRule) < MaximumHighSeverityRules;
                    activeRules[index] = oldRule.Reroll(allowHigh);
                }

                
            }
            catch (InvalidRuleException ex)
            {
                StatusTextBlock.Text = ex.Message;
            }

            RefreshDisplay();
        }

        /// <summary>
        /// Makes a random rule, only allowing high severity if there is room for one.
        /// If a rule cannot be made, a standard rule is used so the screen is never left empty.
        /// </summary>
        
        private Rule CreateReplacementRule(int seconds, Rule ruleToIgnore)
        {
            try
            {
                bool allowHigh = CountHighSeverityRules(ruleToIgnore) < MaximumHighSeverityRules;
                return Rule.GenerateRandomRule(seconds, allowHigh);
            }
            catch (InvalidRuleException ex)
            {
                StatusTextBlock.Text = ex.Message;
                return Rule.GenerateRandomStandardRule(seconds);
            }
        }

        /// <summary>
        /// Counts the active high severity rules.
        /// </summary>
        
        private int CountHighSeverityRules(Rule ruleToIgnore)
        {
            return activeRules.Count(rule => rule != ruleToIgnore
                                             && rule is SeverityRule severityRule
                                             && severityRule.IsHighSeverity);
        }

        /// <summary>
        /// Shows each rule's current time and wording, and the active/completed counter.
        /// </summary>
        private void RefreshDisplay()
        {
            for (int index = 0; index < activeRules.Count; index++)
            {
                ruleTextBlocks[index].Text = activeRules[index].ToString();
            }

            CounterTextBlock.Text = $"Active rules: {activeRules.Count}    Completed rules: {completedRuleCount}";
        }

        /// <summary>
        /// Loads the actions and consequences from their JSON files.
        /// </summary>
        /// <returns>True if both lists loaded; otherwise false.</returns>
        private bool LoadRuleWording()
        {
            try
            {
                Rule.PossibleActions = dataManager.LoadRatedItems("Actions.json");
                Rule.PossibleConsequences = dataManager.LoadRatedItems("Consequences.json");
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is JsonException || ex is InvalidDataException)
            {
                MessageBox.Show($"The rule wording files could not be loaded.\n\n{ex.Message}",
                                "Gaming Challenge", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }
}