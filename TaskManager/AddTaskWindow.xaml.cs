using System;
using System.Windows;
using System.Windows.Media;

namespace TaskManager
{
    public partial class AddTaskWindow : Window
    {

        public static string LastAssignee { get; private set; } = "— не назначен —";

        public string TaskTitle { get; private set; }
        public string Assignee { get; private set; }
        public DateTime? Deadline { get; private set; }

        public AddTaskWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
           
            DeadlinePicker.DisplayDateStart = DateTime.Today;

          
            AssigneeBox.Text = LastAssignee == "— не назначен —" ? "" : LastAssignee;

         
            TitleBox.Focus();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
          
            TitleBox.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A3C7E7"));

            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                TitleBox.BorderBrush = Brushes.Red;
                MessageBox.Show("Пожалуйста, введите название задачи.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                TitleBox.Focus();
                return;
            }

            
            if (DeadlinePicker.SelectedDate.HasValue && DeadlinePicker.SelectedDate.Value < DateTime.Today)
            {
                MessageBox.Show("Дедлайн не может быть в прошлом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            TaskTitle = TitleBox.Text.Trim();
            Assignee = string.IsNullOrWhiteSpace(AssigneeBox.Text) ? "— не назначен —" : AssigneeBox.Text.Trim();
            Deadline = DeadlinePicker.SelectedDate;

            
            LastAssignee = Assignee;

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}