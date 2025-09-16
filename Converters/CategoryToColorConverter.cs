using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace DailyPlanner.Converters
{
    public class CategoryToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string category)
            {
                return category switch
                {
                    "工作" => new SolidColorBrush(Color.FromRgb(0x4A, 0x90, 0xE2)),
                    "个人" => new SolidColorBrush(Color.FromRgb(0x7E, 0xD3, 0x21)),
                    "购物" => new SolidColorBrush(Color.FromRgb(0xBD, 0x10, 0xE0)),
                    "健康" => new SolidColorBrush(Color.FromRgb(0xD0, 0x02, 0x1B)),
                    "学习" => new SolidColorBrush(Color.FromRgb(0x90, 0x13, 0xFE)),
                    _ => Brushes.Black
                };
            }
            return Brushes.Black;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}