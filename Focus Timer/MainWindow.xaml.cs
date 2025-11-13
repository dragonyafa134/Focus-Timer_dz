using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace FocusTimer
{
    public partial class MainWindow : Window
    {
        //брала некотырые штуки из статей 
        private DispatcherTimer timer; //позволяет создавать таймер 
        private TimeSpan t2; //интервал времени 

        public MainWindow()
        {
            InitializeComponent();
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            ResetTimer();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (t2.TotalSeconds > 0)
            {
                timer.Start();
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            ResetTimer();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            t2 = t2.Add(TimeSpan.FromSeconds(-1));
            TimerText.Text = t2.ToString("00:00");

            if (t2.TotalSeconds <= 0)
            {
                timer.Stop();
                MessageBox.Show("Время вышло!");
                ResetTimer();
            }
        }

        private void ResetTimer()
        {
            string selectedDuration = ((ComboBoxItem)Combo.SelectedItem).Tag.ToString();
            t2 = TimeSpan.FromMinutes(int.Parse(selectedDuration));
            TimerText.Text = t2.ToString("00:00");
        }
    }
}
