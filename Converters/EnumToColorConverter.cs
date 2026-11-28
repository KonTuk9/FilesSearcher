using FilesSearcher.Helpers;
using FilesSearcher.Models;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using WinRT;

namespace FilesSearcher.Converters
{
    public class EnumToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is SearchOperationStatus status)
            {
                string key = status switch
                {
                    SearchOperationStatus.Cancelled => "SystemFillColorCautionBackgroundBrush",
                    SearchOperationStatus.Successed => "SystemFillColorSuccessBackgroundBrush",
                    SearchOperationStatus.Failed => "SystemFillColorCriticalBackgroundBrush",
                    _ => throw new NotImplementedException()
                };

                return App.Current.Resources[key];
            }
            else if (value is SearchMode mode)
            {
                string key = mode switch
                {
                    SearchMode.Multiple => "ControlAltFillColorSecondaryBrush",
                    SearchMode.Single => "ControlAltFillColorTertiaryBrush",
                    _ => throw new NotImplementedException()
                };

                return App.Current.Resources[key];
            }
            else if (value is MessageSeverity severity)
            {
                if (severity == MessageSeverity.Default)
                {
                    return new SolidColorBrush(ThemeHelper.GetForegroundColor());
                }
                string key = severity switch
                {
                    MessageSeverity.Error => "SystemFillColorCriticalBrush",
                    MessageSeverity.Success => "SystemFillColorSuccessBrush",
                    _ => throw new NotImplementedException()
                };

                return App.Current.Resources[key];
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
