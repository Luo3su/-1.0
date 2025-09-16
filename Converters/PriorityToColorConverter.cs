using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace DailyPlanner.Converters
{
    public class PriorityToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string priority)
            {
                return priority switch
                {
                    "高" => Brushes.Red,
                    "中" => Brushes.Orange,
                    "低" => Brushes.Green,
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