using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TaskManager
{
    public class TaskItem : INotifyPropertyChanged
    {
        private string _title;
        private string _assignee;
        private System.DateTime? _deadline;

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }
        private string _status = "To-Do";
        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }
        public string Assignee
        {
            get => _assignee;
            set { _assignee = value; OnPropertyChanged(); }
        }

        public System.DateTime? Deadline
        {
            get => _deadline;
            set { _deadline = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}