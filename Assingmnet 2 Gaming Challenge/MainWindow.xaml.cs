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
        private readonly RuleGenerator  ruleGenerator = new RuleGenerator();

        /// <summary>
        /// The rules currently in effect.
        /// </summary>
        private readonly List<Rules> activeRules = new List<Rules>();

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


        public MainWindow()
        {
            InitializeComponent();
        }
    }
}