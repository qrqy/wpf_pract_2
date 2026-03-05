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

namespace pract2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void NumberClick(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            string current = CurrentText.Text;
            if (current.Length<=15)
            {
                if (current == "0")
                {
                    CurrentText.Text = button.Content.ToString();
                }
                else
                {
                    CurrentText.Text = current + button.Content.ToString();
                }
            }
            else
            {
                MessageBox.Show("Число слишком велико(");
            }
            
        }

        private void ActionClick(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            string current = CurrentText.Text;
            string history = HistoryText.Text;
            if (current!="0")
            {
                HistoryText.Text = current + ' ' + button.Content.ToString();
                CurrentText.Text = "0";
            }
            else
            {
                if (history != "")
                {
                    string[] strings = history.Split();
                    HistoryText.Text = strings[0] + ' ' + button.Content.ToString();
                }
            }
        }

        private void ClearClick(object sender, RoutedEventArgs e)
        {
            CurrentText.Text = "0";
            HistoryText.Text = "";
        }
    }
}
