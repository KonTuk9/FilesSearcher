using Microsoft.UI.Xaml.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace FilesSearcher.Converters
{
    public class EmptyStringToDisplayConverter : IValueConverter
    {
        private const string c_none = "None";

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is string str)
            {
                return string.IsNullOrWhiteSpace(str) ? c_none : str;
            }
            else
            {
                return value == null ? c_none : value;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
