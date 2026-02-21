using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace OutreachTracker.Converters
{
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value?.ToString() switch
            {
                "Untouched"   => new SolidColorBrush(Color.FromRgb(156, 163, 175)), // gray-400
                "Rapouring"   => new SolidColorBrush(Color.FromRgb(96,  165, 250)), // blue-400
                "Sent DM"     => new SolidColorBrush(Color.FromRgb(129, 140, 248)), // indigo-400
                "Replied (+)" => new SolidColorBrush(Color.FromRgb(52,  211, 153)), // emerald-400
                "Replied (-)" => new SolidColorBrush(Color.FromRgb(251, 146,  60)), // orange-400
                "Ghosted"     => new SolidColorBrush(Color.FromRgb(248,  113, 113)), // red-400
                _             => new SolidColorBrush(Color.FromRgb(209, 213, 219))
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
