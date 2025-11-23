using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

namespace Game_WPF_Lab15
{
    public partial class MainWindow : Window
    {
        private const int TotalPairs = 10;
        List<string> _animalEmoji = new List<string>() {
            "🐶", "🐶",
            "🐱", "🐱",
            "🐭", "🐭",
            "🐹", "🐹",
            "🐰", "🐰",
            "🦊", "🦊",
            "🐻", "🐻",
            "🐼", "🐼",
            "🐨", "🐨",
            "🐯", "🐯"
            };
        DispatcherTimer _timer = new DispatcherTimer();
        int _tenthsOfSecondsElapsed;
        int _matchesFound;
        private Random _random = new Random();
        TextBlock _lastTextBlockClicked;
        bool _findingMatch = false;

        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            SetUpGame();

        }
        private void InitializeTimer()
        {
            _timer.Interval = TimeSpan.FromSeconds(.1);
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _tenthsOfSecondsElapsed++;
            timeTextBlock.Text = $"{_tenthsOfSecondsElapsed / 10F:0.0}s";
            if (_matchesFound == TotalPairs)
            {
                _timer.Stop();
                timeTextBlock.Text += " - Play again?";
            }
        }

        private void SetUpGame()
        {

            foreach (TextBlock textBlock in mainGrid.Children.OfType<TextBlock>())
            {
                if (textBlock.Name != "timeTextBlock")
                {
                    textBlock.Visibility = Visibility.Visible;
                    int index = _random.Next(_animalEmoji.Count);
                    string nextEmoji = _animalEmoji[index];
                    textBlock.Text = nextEmoji;
                    _animalEmoji.RemoveAt(index);
                }
            }
            _timer.Start();
            _tenthsOfSecondsElapsed = 0;
            _matchesFound = 0;
        }

        private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            TextBlock textBlock = sender as TextBlock;
            if (_findingMatch == false)
            {
                textBlock.Visibility = Visibility.Hidden;
                _lastTextBlockClicked = textBlock;
                _findingMatch = true;
            }
            else if (textBlock.Text == _lastTextBlockClicked.Text)
            {
                textBlock.Visibility = Visibility.Hidden;
                _matchesFound++;
                _findingMatch = false;
            }
            else
            {
                _lastTextBlockClicked.Visibility = Visibility.Visible;
                _findingMatch = false;
            }
        }



        private void TimeTextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (_matchesFound == TotalPairs)
            {
                SetUpGame();
            }
        }
    }
}
