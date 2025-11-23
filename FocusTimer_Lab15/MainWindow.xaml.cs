using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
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

namespace FocusTimer_Lab15
{
   
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer();
        private int _totalSeconds;
        private int _remainingSeconds;
        private bool _isRunning = false;
        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            ResetTimer();
        }
        private void InitializeTimer()
        {
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _remainingSeconds--;

            if (_remainingSeconds <= 0)
            {
                _timer.Stop();
                _isRunning = false;
                StartButton.Content = "Старт";
                TimerText.Text = "00:00";
                SystemSounds.Beep.Play();
                MessageBox.Show("Время вышло! Фокус-сессия завершена.", "Таймер",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                UpdateTimerDisplay();
            }
        }

        private void UpdateTimerDisplay()
        {
            int minutes = _remainingSeconds / 60;
            int seconds = _remainingSeconds % 60;
            TimerText.Text = $"{minutes:00}:{seconds:00}";
        }

        private void ResetTimer()
        {
            if (DurationComboBox.SelectedItem is ComboBoxItem selectedItem &&
                int.TryParse(selectedItem.Content.ToString(), out int minutes))
            {
                _totalSeconds = minutes * 60;
                _remainingSeconds = _totalSeconds;
                UpdateTimerDisplay();
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isRunning)
            {
                _timer.Start();
                _isRunning = true;
                StartButton.Content = "Пауза";
                DurationComboBox.IsEnabled = false;
            }
            else
            {
                _timer.Stop();
                _isRunning = false;
                StartButton.Content = "Продолжить";
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            _isRunning = false;
            StartButton.Content = "Старт";
            DurationComboBox.IsEnabled = true;
            ResetTimer();
        }

        private void DurationComboBox_SelectionChanged(object sender,
            System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (!_isRunning)
            {
                ResetTimer();
            }
        }
    }
}