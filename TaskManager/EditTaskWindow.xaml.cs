using System;
using System.Windows;

namespace TaskManager
{
    public partial class EditTaskWindow : Window
    {
        public TaskItem EditedTask { get; private set; }

        public EditTaskWindow(TaskItem task)
        {
            InitializeComponent();
            EditedTask = task;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            
            DeadlinePicker.DisplayDateStart = DateTime.Today;

            TitleBox.Text = EditedTask.Title;
            AssigneeBox.Text = EditedTask.Assignee;
            DeadlinePicker.SelectedDate = EditedTask.Deadline;
            StatusCombo.SelectedValue = EditedTask.Status;
            TitleBox.Focus();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                MessageBox.Show("Введите название задачи.");
                return;
            }

            EditedTask.Title = TitleBox.Text.Trim();
            EditedTask.Assignee = AssigneeBox.Text.Trim();
            EditedTask.Deadline = DeadlinePicker.SelectedDate;
            EditedTask.Status = StatusCombo.SelectedValue?.ToString() ?? "To-Do";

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