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
using Microsoft.Win32;
using System.Windows.Automation;
using System.Windows.Automation.Peers;

/*
 * Name: Nevyle Chinda
 * Filename: MainWindow.xaml.cs
 * Date: 2026-12-17
 * Description: This file contains the code-behind for the MainWindow.xaml file. It manages the
 *              List of active rules, the one-second timer, the active/completed counter, saving
 *              and loading, and catches InvalidRuleException so problems are reported to the user
 *              gracefully. It also announces changes (expired rules, pause, reroll, saving) to
 *              screen readers and lets the user hear the time left on each rule on request.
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
        /// Total seconds the timers have run.
        /// </summary>
        private int totalSecondsPlayed;

        /// <summary>
        /// The number of completed rules the player is aiming for.
        /// </summary>
        private int goalRuleCount = 10;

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

            StartNewGame();

            countdownTimer.Interval = TimeSpan.FromSeconds(1);
            countdownTimer.Tick += CountdownTimer_Tick;
            countdownTimer.Start();
        }

        /// <summary>
        /// Creates the three starting rules and resets the statistics.
        /// </summary>
        private void StartNewGame()
        {
            activeRules.Clear();

            foreach (int seconds in StartingSeconds)
            {
                activeRules.Add(CreateReplacementRule(seconds, null));
            }

            completedRuleCount = 0;
            totalSecondsPlayed = 0;
            RefreshDisplay();
        }

        /// <summary>
        /// Runs every second: subtracts one second from every rule and replaces any that reach zero.
        /// </summary>
        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            totalSecondsPlayed++;

            for (int index = 0; index < activeRules.Count; index++)
            {
                // When the time reaches 0, count the rule as completed and add a new one of the same length
                if (activeRules[index].CountDown())
                {
                    completedRuleCount++;
                    Rule newRule = CreateReplacementRule(activeRules[index].StartingTime, activeRules[index]);
                    activeRules[index] = newRule;

                    // Tell screen reader users what just happened
                    Announce($"Rule {index + 1} finished. New rule {index + 1}: {newRule.Action}, {newRule.Consequence}. " +
                             $"Completed rules: {completedRuleCount}.");
                }
            }

            RefreshDisplay();
        }

        /// <summary>
        /// Pauses or resumes the timers and updates the button text.
        /// </summary>
        private void SetPaused(bool paused)
        {
            isPaused = paused;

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
        /// Collects everything that needs to be saved into one object.
        /// </summary>
        private GameData BuildGameData()
        {
            return new GameData
            {
                Rules = activeRules.Select(rule => rule.ToData()).ToList(),
                CompletedRuleCount = completedRuleCount,
                TotalSecondsPlayed = totalSecondsPlayed,
                GoalRuleCount = goalRuleCount,
                IsPaused = isPaused
            };
        }

        /// <summary>
        /// Replaces the current game with loaded data. Everything is checked before anything
        /// changes, so a bad file cannot leave the game half-loaded.
        /// </summary>
        private void ApplyGameData(GameData data)
        {
            List<Rule> loadedRules = data.Rules.Select(Rule.FromData).ToList();

            if (loadedRules.Count != ruleTextBlocks.Count)
            {
                throw new InvalidDataException($"The save file must contain exactly {ruleTextBlocks.Count} rules.");
            }

            if (data.GoalRuleCount < 1 || data.CompletedRuleCount < 0 || data.TotalSecondsPlayed < 0)
            {
                throw new InvalidDataException("The save file contains invalid statistics.");
            }

            activeRules.Clear();
            activeRules.AddRange(loadedRules);
            completedRuleCount = data.CompletedRuleCount;
            totalSecondsPlayed = data.TotalSecondsPlayed;
            goalRuleCount = data.GoalRuleCount;
            SetPaused(data.IsPaused);
            RefreshDisplay();
        }

        /// <summary>
        /// Lets the player choose a file and saves their progress to it.
        /// </summary>
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Taken now, so the file matches the moment the player clicked Save
            GameData snapshot = BuildGameData();

            SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Save Gaming Challenge Progress",
                Filter = "Challenge save files (*.json)|*.json",
                DefaultExt = ".json",
                FileName = "ChallengeSave"
            };

            if (dialog.ShowDialog() != true)
            {
                Announce("Save cancelled.");
                return;
            }

            try
            {
                dataManager.SaveGame(dialog.FileName, snapshot);
                Announce($"Progress saved to {dialog.FileName}");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show($"Your progress could not be saved.\n\n{ex.Message}",
                                "Gaming Challenge", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Lets the player choose a saved file and loads it.
        /// </summary>
        private void Load_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Load Gaming Challenge Progress",
                Filter = "Challenge save files (*.json)|*.json",
                CheckFileExists = true
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            try
            {
                ApplyGameData(dataManager.LoadGame(dialog.FileName));
                Announce($"Progress loaded from {dialog.FileName}");
            }
            catch (Exception ex) when (ex is IOException || ex is JsonException ||
                                       ex is InvalidDataException || ex is ArgumentException ||
                                       ex is InvalidRuleException)
            {
                MessageBox.Show($"That file could not be loaded.\n\n{ex.Message}",
                                "Gaming Challenge", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Asks for confirmation, then starts a fresh game.
        /// </summary>
        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult answer = MessageBox.Show(
                "Start a new game? Your current progress will be lost.",
                "New Game", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (answer == MessageBoxResult.Yes)
            {
                StartNewGame();
                Announce("New game started.");
            }
        }

        /// <summary>
        /// Opens the statistics and goals window and keeps the goal if the player confirms it.
        /// </summary>
        private void Statistics_Click(object sender, RoutedEventArgs e)
        {
            StatsWindow statsWindow = new StatsWindow(BuildGameData());
            statsWindow.Owner = this;

            if (statsWindow.ShowDialog() == true)
            {
                goalRuleCount = statsWindow.GoalRuleCount;
                Announce($"Goal set to {goalRuleCount} completed rules.");
            }
        }

        /// <summary>
        /// Closes the program.
        /// </summary>
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Pauses all timers, or resumes them if they are already paused.
        /// </summary>
        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            SetPaused(!isPaused);
            Announce(isPaused ? "Timers paused." : "Timers resumed.");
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

                Announce("All three rules were rerolled.");
            }
            catch (InvalidRuleException ex)
            {
                Announce($"Failed to reroll one or more rules. {ex.Message}");
            }

            RefreshDisplay();
        }

        /// <summary>
        /// Announces the time left on every rule, so a screen reader user can hear the countdowns on request.
        /// </summary>
        private void ReadTimesButton_Click(object sender, RoutedEventArgs e)
        {
            List<string> parts = new List<string>();

            for (int index = 0; index < activeRules.Count; index++)
            {
                parts.Add($"Rule {index + 1}: {SpokenTime(activeRules[index].Time)} left.");
            }

            Announce(string.Join(" ", parts));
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
                Rule rule = activeRules[index];
                ruleTextBlocks[index].Text = rule.ToString();

                // Stable spoken name, plus a tooltip that gives the time left in words
                AutomationProperties.SetName(ruleTextBlocks[index], BuildSpokenRuleText(index, rule));
                ruleTextBlocks[index].ToolTip = $"{SpokenTime(rule.Time)} left";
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

        /// <summary>
        /// Shows a message in the status bar and makes screen readers announce it.
        /// </summary>
        private void Announce(string message)
        {
            StatusTextBlock.Text = message;
            AutomationPeer? peer = UIElementAutomationPeer.CreatePeerForElement(StatusTextBlock);
            peer?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        }

        /// <summary>
        /// Turns a number of seconds into words, for example "4 minutes 14 seconds".
        /// </summary>
        private static string SpokenTime(int totalSeconds)
        {
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            return $"{minutes} {(minutes == 1 ? "minute" : "minutes")} " +
                   $"{seconds} {(seconds == 1 ? "second" : "seconds")}";
        }

        /// <summary>
        /// The name a screen reader speaks for a rule. It leaves out the countdown, so the name
        /// does not change every second and cause constant speech.
        /// </summary>
        private static string BuildSpokenRuleText(int index, Rule rule)
        {
            string severity = rule is SeverityRule severityRule
                ? $", severity {severityRule.SeverityLevel}" : string.Empty;
            return $"Rule {index + 1}, {rule.StartingTime / 60} minute rule{severity}: {rule.Action}, {rule.Consequence}";
        }
    }
}
