using System;
using System.Windows;
using DailyPlanner.Models;

namespace DailyPlanner
{
    public partial class TaskEditDialog : Window
    {
        public TaskItem Task { get; set; }

        public TaskEditDialog(TaskItem task = null)
        {
            InitializeComponent();

            if (task != null)
            {
                // 编辑现有任务
                Task = task;
                Title = "编辑任务";
            }
            else
            {
                // 创建新任务
                Task = new TaskItem
                {
                    Status = "待办",
                    Priority = "中",
                    Category = "工作",
                    CreatedAt = DateTime.Now
                };
                Title = "添加任务";
            }

            DataContext = Task;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Task.Title))
            {
                MessageBox.Show("请输入任务标题", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                TitleTextBox.Focus();
                return;
            }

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