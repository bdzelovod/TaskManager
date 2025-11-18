using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;

namespace TaskManager
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private const string DATA_FILE = "tasks.json";

        public ObservableCollection<TaskItem> ToDoTasks { get; } = new ObservableCollection<TaskItem>();
        public ObservableCollection<TaskItem> InProgressTasks { get; } = new ObservableCollection<TaskItem>();
        public ObservableCollection<TaskItem> DoneTasks { get; } = new ObservableCollection<TaskItem>();

        public MainViewModel()
        {
            LoadTasks();
        }

        public void SaveTasks()
        {
            try
            {
                var data = new
                {
                    ToDo = new System.Collections.Generic.List<TaskItem>(ToDoTasks),
                    InProgress = new System.Collections.Generic.List<TaskItem>(InProgressTasks),
                    Done = new System.Collections.Generic.List<TaskItem>(DoneTasks)
                };
                File.WriteAllText(DATA_FILE, JsonConvert.SerializeObject(data, Formatting.Indented));
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void LoadTasks()
        {
            ToDoTasks.Clear();
            InProgressTasks.Clear();
            DoneTasks.Clear();

            if (!File.Exists(DATA_FILE))
            {
                LoadDemoData();
                return;
            }

            try
            {
                var data = JsonConvert.DeserializeObject<dynamic>(File.ReadAllText(DATA_FILE));
                if (data.ToDo != null) foreach (var t in data.ToDo) ToDoTasks.Add(CreateTask(t));
                if (data.InProgress != null) foreach (var t in data.InProgress) InProgressTasks.Add(CreateTask(t));
                if (data.Done != null) foreach (var t in data.Done) DoneTasks.Add(CreateTask(t));
            }
            catch
            {
                LoadDemoData();
            }
        }

        private TaskItem CreateTask(dynamic t)
        {
            return new TaskItem
            {
                Title = t.Title ?? "",
                Assignee = t.Assignee ?? "",
                Deadline = t.Deadline == null ? (System.DateTime?)null : System.DateTime.Parse(t.Deadline.ToString())
            };
        }

        private void LoadDemoData()
        {
            ToDoTasks.Add(new TaskItem { Title = "Подготовить отчёт", Assignee = "Анна", Deadline = System.DateTime.Today.AddDays(2) });
            InProgressTasks.Add(new TaskItem { Title = "Разработка модуля", Assignee = "Петр", Deadline = System.DateTime.Today.AddDays(3) });
            DoneTasks.Add(new TaskItem { Title = "Провести встречу", Assignee = "Мария", Deadline = System.DateTime.Today.AddDays(-1) });
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}