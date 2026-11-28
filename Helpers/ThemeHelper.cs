using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.Text;
using Windows.UI;

namespace FilesSearcher.Helpers
{
    public static class ThemeHelper
    {
        private static ElementTheme _theme;

        public static void ChangeTheme(ElementTheme theme)
        {
            _theme = theme;
            if (App.Window.Content is FrameworkElement element)
            {
                element.RequestedTheme = theme;
            }
            App.Window.AppWindow.TitleBar.ButtonForegroundColor = GetForegroundColor();
        }

        public static Color GetForegroundColor()
        {
            return _theme == ElementTheme.Light ? Color.FromArgb(0xFF, 0, 0, 0) : Color.FromArgb(0xFF, 0xFF, 0xFF, 0xFF);
        }
    }
}
