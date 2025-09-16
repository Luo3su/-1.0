using System;
using System.ComponentModel;

namespace DailyPlanner.Models
{
    public class TaskItem : INotifyPropertyChanged, IDataErrorInfo
    {
        private int _id;
        private string _title = "";
        private string _description = "";
        private string _priority = "中";
        private string _category = "工作";
        private DateTime? _dueDate;
        private string _status = "待办";
        private DateTime _createdAt = DateTime.Now;
        private DateTime? _completedAt;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(nameof(Id)); }
        }

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(nameof(Title)); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(nameof(Description)); }
        }

        public string Priority
        {
            get => _priority;
            set { _priority = value; OnPropertyChanged(nameof(Priority)); }
        }

        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(nameof(Category)); }
        }

        public DateTime? DueDate
        {
            get => _dueDate;
            set { _dueDate = value; OnPropertyChanged(nameof(DueDate)); }
        }

        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(nameof(Status)); }
        }

        public DateTime CreatedAt
        {
            get => _createdAt;
            set { _createdAt = value; OnPropertyChanged(nameof(CreatedAt)); }
        }

        public DateTime? CompletedAt
        {
            get => _completedAt;
            set { _completedAt = value; OnPropertyChanged(nameof(CompletedAt)); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // IDataErrorInfo 实现
        public string Error => "";

        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(Title))
                {
                    if (string.IsNullOrWhiteSpace(Title))
                    {
                        return "标题不能为空";
                    }
                    if (Title.Length > 100)
                    {
                        return "标题不能超过100个字符";
                    }
                }
                return "";
            }
        }
    }
}