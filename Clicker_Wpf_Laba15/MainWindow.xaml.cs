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

namespace Clicker_Wpf_Laba15
{
  
    public partial class MainWindow : Window
    {
        private int _counter = 0;
        public MainWindow()
        {
            InitializeComponent();
            UpdateCounterText();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _counter++;
            CounterText.Text = $"Счётчик: {_counter}";
        }
        private void Button_Reset(object sender, RoutedEventArgs e)
        {
            _counter = 0;
            CounterText.Text = $"Счётчик: {_counter}";
        }
        private void UpdateCounterText()
        {
            CounterText.Text = $"Счётчик: {_counter}";
        }
    }
}