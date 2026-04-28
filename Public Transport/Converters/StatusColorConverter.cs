using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace PublicTransport.Converters
{
    public class StatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return Brushes.Black;

            string status = value.ToString().ToLower().Trim();

            switch (status)
            {
                case "active":
                    return Brushes.Green;
                case "maintenance":
                    return Brushes.Blue;
                case "broken":
                    return Brushes.Red;
                default:
                    return Brushes.Black; 
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
