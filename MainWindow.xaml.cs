using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows.Media;
using DailyPlanner.Models;
using DailyPlanner.ViewModels;

namespace DailyPlanner
{
    public partial class MainWindow : Window
    {
        private TaskItem? _draggedItem;
        private string? _sourceStatus;
        private Point _startPoint;

        public MainWindow()
        {
            InitializeComponent();

            var viewModel = new MainViewModel();
            DataContext = viewModel;

            // 订阅主题更改事件
            viewModel.ThemeChanged += OnThemeChanged;
        }

        // 处理主题更改事件
        private void OnThemeChanged(object sender, string themeUri)
        {
            // 保存主题设置
            App.SaveThemeSetting(themeUri);
        }

        // 当鼠标左键按下时开始拖拽
        private void ListView_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _startPoint = e.GetPosition(null);

            var listView = sender as ListView;
            if (listView != null)
            {
                var item = GetItemAtPoint<ListViewItem>(listView, e.GetPosition(listView));
                if (item != null)
                {
                    _draggedItem = item.Content as TaskItem;
                    if (_draggedItem != null)
                    {
                        // 记录拖拽开始时的状态
                        if (listView == TodoListView) _sourceStatus = "待办";
                        else if (listView == InProgressListView) _sourceStatus = "进行中";
                        else if (listView == CompletedListView) _sourceStatus = "已完成";
                    }
                }
            }
        }

        // 辅助方法：获取指定位置的项目
        private static T? GetItemAtPoint<T>(ItemsControl control, Point p) where T : FrameworkElement
        {
            var element = control.InputHitTest(p) as DependencyObject;
            while (element != null && !(element is T))
                element = VisualTreeHelper.GetParent(element);
            return element as T;
        }

        // 当拖拽进入ListView时
        private void ListView_DragEnter(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(TaskItem)))
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        // 当在ListView上拖动时
        private void ListView_DragOver(object sender, DragEventArgs e)
        {
            var listView = sender as ListView;
            if (listView != null)
            {
                // 添加视觉反馈
                listView.Tag = "DragOver";
            }
        }

        // 当拖动离开ListView时
        private void ListView_DragLeave(object sender, DragEventArgs e)
        {
            var listView = sender as ListView;
            if (listView != null)
            {
                // 移除视觉反馈
                listView.Tag = null;
            }
        }

        // 当在ListView上放下拖拽的项目时
        private void ListView_Drop(object sender, DragEventArgs e)
        {
            var listView = sender as ListView;
            if (listView != null && e.Data.GetDataPresent(typeof(TaskItem)))
            {
                var task = e.Data.GetData(typeof(TaskItem)) as TaskItem;
                if (task != null)
                {
                    // 确定目标状态
                    string targetStatus = "";
                    if (listView == TodoListView) targetStatus = "待办";
                    else if (listView == InProgressListView) targetStatus = "进行中";
                    else if (listView == CompletedListView) targetStatus = "已完成";

                    // 获取ViewModel并更新任务状态
                    var viewModel = DataContext as MainViewModel;
                    if (viewModel != null)
                    {
                        viewModel.UpdateTaskStatus(task, targetStatus);

                        // 更新状态栏消息
                        StatusText.Text = $"已将任务 '{task.Title}' 从 {_sourceStatus} 移动到 {targetStatus}";
                    }
                }

                // 移除视觉反馈
                listView.Tag = null;
            }
        }

        // 鼠标移动时检测是否开始拖拽
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (e.LeftButton == MouseButtonState.Pressed && _draggedItem != null)
            {
                Point currentPoint = e.GetPosition(null);
                Vector diff = _startPoint - currentPoint;

                if (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                    Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance)
                {
                    // 开始拖拽操作
                    DragDrop.DoDragDrop(this, _draggedItem, DragDropEffects.Move);
                    _draggedItem = null;
                }
            }
        }
    }
}