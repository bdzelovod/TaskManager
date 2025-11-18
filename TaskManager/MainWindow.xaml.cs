using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace TaskManager
{
    public partial class MainWindow : Window
    {
        private DateTime _lastClickTime = DateTime.MinValue;
        private TaskItem _lastClickedTask = null;

        public MainWindow()
        {
            InitializeComponent();
        }

        // === СОРТИРОВКА ЗАДАЧ ПО ДЕДЛАЙНУ ===
        private void SortTasks(System.Collections.ObjectModel.ObservableCollection<TaskItem> tasks)
        {
            var sorted = tasks.OrderBy(t => t.Deadline ?? DateTime.MaxValue).ToList();
            tasks.Clear();
            foreach (var task in sorted)
                tasks.Add(task);
        }

        // === ДОБАВЛЕНИЕ ЗАДАЧИ ===
        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            var win = new AddTaskWindow();
            if (win.ShowDialog() == true)
            {
                var vm = DataContext as MainViewModel;
                vm.ToDoTasks.Add(new TaskItem
                {
                    Title = win.TaskTitle,
                    Assignee = win.Assignee,
                    Deadline = win.Deadline
                });
                SortTasks(vm.ToDoTasks);
            }
        }

        // === УДАЛЕНИЕ ЗАДАЧИ (через кнопку ✕) ===
        private void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            var task = button?.DataContext as TaskItem;
            var vm = DataContext as MainViewModel;

            if (task == null || vm == null) return;

            if (MessageBox.Show($"Удалить задачу «{task.Title}»?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                if (vm.ToDoTasks.Contains(task))
                    vm.ToDoTasks.Remove(task);
                else if (vm.InProgressTasks.Contains(task))
                    vm.InProgressTasks.Remove(task);
                else if (vm.DoneTasks.Contains(task))
                    vm.DoneTasks.Remove(task);
            }
        }

        // === ОБРАБОТКА КЛИКА НА ЗАДАЧУ (и перетаскивание, и редактирование) ===
        private void TaskCard_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Получаем Grid и задачу
            var grid = sender as System.Windows.Controls.Grid;
            var task = grid?.DataContext as TaskItem;
            if (task == null) return;

            var now = DateTime.Now;
            var timeSinceLastClick = (now - _lastClickTime).TotalMilliseconds;

            // Если двойной клик (менее 500 мс и та же задача)
            if (timeSinceLastClick < 500 && _lastClickedTask == task)
            {
                // Сброс
                _lastClickTime = DateTime.MinValue;
                _lastClickedTask = null;

                // Редактирование
                var editWindow = new EditTaskWindow(task);
                if (editWindow.ShowDialog() == true)
                {
                    var vm = DataContext as MainViewModel;
                    bool wasInToDo = vm.ToDoTasks.Contains(task);
                    bool wasInProgress = vm.InProgressTasks.Contains(task);
                    bool wasInDone = vm.DoneTasks.Contains(task);

                    if (wasInToDo) vm.ToDoTasks.Remove(task);
                    if (wasInProgress) vm.InProgressTasks.Remove(task);
                    if (wasInDone) vm.DoneTasks.Remove(task);

                    switch (task.Status)
                    {
                        case "To-Do":
                            vm.ToDoTasks.Add(task);
                            SortTasks(vm.ToDoTasks);
                            break;
                        case "In Progress":
                            vm.InProgressTasks.Add(task);
                            SortTasks(vm.InProgressTasks);
                            break;
                        case "Done":
                            vm.DoneTasks.Add(task);
                            SortTasks(vm.DoneTasks);
                            break;
                    }
                }
            }
            else
            {
                
                _lastClickTime = now;
                _lastClickedTask = task;

                
                var timer = new System.Windows.Threading.DispatcherTimer();
                timer.Interval = TimeSpan.FromMilliseconds(300);
                timer.Tick += (s, ev) =>
                {
                    timer.Stop();
                    
                    if ((DateTime.Now - _lastClickTime).TotalMilliseconds >= 300)
                    {
                        System.Windows.DragDrop.DoDragDrop(grid, task, System.Windows.DragDropEffects.Move);
                    }
                };
                timer.Start();
            }
        }

      
        private void Column_DragOver(object sender, System.Windows.DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(TaskItem)))
            {
                e.Effects = System.Windows.DragDropEffects.Move;
                e.Handled = true;
            }
        }

        private void Column_Drop(object sender, System.Windows.DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(TaskItem))) return;

            var task = e.Data.GetData(typeof(TaskItem)) as TaskItem;
            var viewModel = DataContext as MainViewModel;
            if (task == null || viewModel == null) return;

            if (viewModel.ToDoTasks.Contains(task))
                viewModel.ToDoTasks.Remove(task);
            else if (viewModel.InProgressTasks.Contains(task))
                viewModel.InProgressTasks.Remove(task);
            else if (viewModel.DoneTasks.Contains(task))
                viewModel.DoneTasks.Remove(task);

            var targetBorder = sender as System.Windows.Controls.Border;
            int targetColumn = Grid.GetColumn(targetBorder);

            switch (targetColumn)
            {
                case 0:
                    viewModel.ToDoTasks.Add(task);
                    SortTasks(viewModel.ToDoTasks);
                    break;
                case 1:
                    viewModel.InProgressTasks.Add(task);
                    SortTasks(viewModel.InProgressTasks);
                    break;
                case 2:
                    viewModel.DoneTasks.Add(task);
                    SortTasks(viewModel.DoneTasks);
                    break;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            (DataContext as MainViewModel)?.SaveTasks();
            base.OnClosed(e);
        }
    }
}