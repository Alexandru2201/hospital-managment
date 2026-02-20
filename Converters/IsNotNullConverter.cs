using System.Globalization;

namespace hospital_managment.Converters
{
    /// <summary>Returns true when the value is not null and not an empty string.</summary>
    public class IsNotNullConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is string s ? !string.IsNullOrEmpty(s) : value is not null;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
