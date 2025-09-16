using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using DailyPlanner.Models;
using DailyPlanner.Utilities;
using Microsoft.EntityFrameworkCore;

namespace DailyPlanner.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly TaskDbContext _dbContext;
        private string _searchText = "";
        private string _selectedStatusFilter = "全部";
        private string _selectedCategoryFilter = "全部";
        private string _selectedPriorityFilter = "全部";

        public ObservableCollection<TaskItem> AllTasks { get; set; } = new ObservableCollection<TaskItem>();
        public ObservableCollection<TaskItem> TodoTasks { get; set; } = new ObservableCollection<TaskItem>();
        public ObservableCollection<TaskItem> InProgressTasks { get; set; } = new ObservableCollection<TaskItem>();
        public ObservableCollection<TaskItem> CompletedTasks { get; set; } = new ObservableCollection<TaskItem>();

        public List<string> StatusFilters { get; } = new List<string> { "全部", "待办", "进行中", "已完成" };
        public List<string> CategoryFilters { get; } = new List<string> { "全部", "工作", "个人", "购物", "健康", "学习" };
        public List<string> PriorityFilters { get; } = new List<string> { "全部", "高", "中", "低" };

        public ICommand AddTaskCommand { get; }
        public ICommand EditTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }
        public ICommand ToggleThemeCommand { get; }

        // 添加主题更改事件
        public event EventHandler<string>? ThemeChanged;

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainViewModel()
        {
            _dbContext = new TaskDbContext();
            _dbContext.Database.EnsureCreated();
            LoadTasks();

            AddTaskCommand = new RelayCommand(AddTask);
            EditTaskCommand = new RelayCommand(EditTask);
            DeleteTaskCommand = new RelayCommand(DeleteTask);
            ToggleThemeCommand = new RelayCommand(ToggleTheme);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                FilterTasks();
                OnPropertyChanged(nameof(SearchText));
            }
        }

        public string SelectedStatusFilter
        {
            get => _selectedStatusFilter;
            set
            {
                _selectedStatusFilter = value;
                FilterTasks();
                OnPropertyChanged(nameof(SelectedStatusFilter));
            }
        }

        public string SelectedCategoryFilter
        {
            get => _selectedCategoryFilter;
            set
            {
                _selectedCategoryFilter = value;
                FilterTasks();
                OnPropertyChanged(nameof(SelectedCategoryFilter));
            }
        }

        public string SelectedPriorityFilter
        {
            get => _selectedPriorityFilter;
            set
            {
                _selectedPriorityFilter = value;
                FilterTasks();
                OnPropertyChanged(nameof(SelectedPriorityFilter));
            }
        }

        private void LoadTasks()
        {
            var tasks = _dbContext.Tasks.ToList();
            AllTasks = new ObservableCollection<TaskItem>(tasks);

            TodoTasks = new ObservableCollection<TaskItem>(tasks.Where(t => t.Status == "待办"));
            InProgressTasks = new ObservableCollection<TaskItem>(tasks.Where(t => t.Status == "进行中"));
            CompletedTasks = new ObservableCollection<TaskItem>(tasks.Where(t => t.Status == "已完成"));

            OnPropertyChanged(nameof(AllTasks));
            OnPropertyChanged(nameof(TodoTasks));
            OnPropertyChanged(nameof(InProgressTasks));
            OnPropertyChanged(nameof(CompletedTasks));
        }

        private void FilterTasks()
        {
            var filtered = _dbContext.Tasks.AsEnumerable();

            if (!string.IsNullOrEmpty(SearchText))
            {
                filtered = filtered.Where(t =>
                    t.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    (t.Description != null && t.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));
            }

            if (SelectedStatusFilter != "全部")
            {
                filtered = filtered.Where(t => t.Status == SelectedStatusFilter);
            }

            if (SelectedCategoryFilter != "全部")
            {
                filtered = filtered.Where(t => t.Category == SelectedCategoryFilter);
            }

            if (SelectedPriorityFilter != "全部")
            {
                filtered = filtered.Where(t => t.Priority == SelectedPriorityFilter);
            }

            AllTasks = new ObservableCollection<TaskItem>(filtered);
            OnPropertyChanged(nameof(AllTasks));
        }

        private void AddTask(object? obj)
        {
            var dialog = new TaskEditDialog();
            if (dialog.ShowDialog() == true)
            {
                var newTask = dialog.Task;
                newTask.CreatedAt = DateTime.Now;

                _dbContext.Tasks.Add(newTask);
                _dbContext.SaveChanges();

                LoadTasks();
                MessageBox.Show("任务已添加", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void EditTask(object? obj)
        {
            if (obj is TaskItem task)
            {
                // 创建任务的副本以避免直接修改原始对象
                var taskCopy = new TaskItem
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    Priority = task.Priority,
                    Category = task.Category,
                    DueDate = task.DueDate,
                    Status = task.Status,
                    CreatedAt = task.CreatedAt,
                    CompletedAt = task.CompletedAt
                };

                var dialog = new TaskEditDialog(taskCopy);
                if (dialog.ShowDialog() == true)
                {
                    // 更新原始任务的属性
                    task.Title = taskCopy.Title;
                    task.Description = taskCopy.Description;
                    task.Priority = taskCopy.Priority;
                    task.Category = taskCopy.Category;
                    task.DueDate = taskCopy.DueDate;
                    task.Status = taskCopy.Status;

                    // 如果任务被标记为已完成，设置完成时间
                    if (task.Status == "已完成" && task.CompletedAt == null)
                    {
                        task.CompletedAt = DateTime.Now;
                    }
                    // 如果任务从已完成改为其他状态，清除完成时间
                    else if (task.Status != "已完成" && task.CompletedAt != null)
                    {
                        task.CompletedAt = null;
                    }

                    _dbContext.Tasks.Update(task);
                    _dbContext.SaveChanges();

                    LoadTasks();
                    MessageBox.Show("任务已更新", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void DeleteTask(object? obj)
        {
            if (obj is TaskItem task)
            {
                var result = MessageBox.Show($"确定要删除任务 '{task.Title}' 吗?", "确认删除",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _dbContext.Tasks.Remove(task);
                    _dbContext.SaveChanges();

                    LoadTasks();
                    MessageBox.Show("任务已删除", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        public void UpdateTaskStatus(TaskItem task, string targetStatus)
        {
            // 如果任务状态没有改变，直接返回
            if (task.Status == targetStatus) return;

            // 更新任务状态
            task.Status = targetStatus;

            // 如果任务被标记为已完成，设置完成时间
            if (targetStatus == "已完成" && task.CompletedAt == null)
            {
                task.CompletedAt = DateTime.Now;
            }
            // 如果任务从已完成改为其他状态，清除完成时间
            else if (targetStatus != "已完成" && task.CompletedAt != null)
            {
                task.CompletedAt = null;
            }

            // 更新数据库
            _dbContext.Tasks.Update(task);
            _dbContext.SaveChanges();

            // 重新加载任务列表
            LoadTasks();
        }

        private void ToggleTheme(object? obj)
        {
            var currentTheme = Application.Current.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source != null &&
                                   (d.Source.OriginalString.Contains("LightTheme") ||
                                    d.Source.OriginalString.Contains("DarkTheme")));

            if (currentTheme != null)
            {
                Application.Current.Resources.MergedDictionaries.Remove(currentTheme);
            }

            Uri newThemeUri;
            if (currentTheme == null || currentTheme.Source.OriginalString.Contains("LightTheme"))
            {
                newThemeUri = new Uri("Themes/DarkTheme.xaml", UriKind.Relative);
            }
            else
            {
                newThemeUri = new Uri("Themes/LightTheme.xaml", UriKind.Relative);
            }

            var newTheme = new ResourceDictionary { Source = newThemeUri };
            Application.Current.Resources.MergedDictionaries.Add(newTheme);

            // 触发主题更改事件
            ThemeChanged?.Invoke(this, newThemeUri.ToString());
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}