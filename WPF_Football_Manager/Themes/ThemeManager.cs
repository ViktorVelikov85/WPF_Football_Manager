using MaterialDesignThemes.Wpf;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace WPF_Football_Manager.Themes
{
    public static class ThemeManager
    {
        public static bool IsDarkTheme { get; private set; }

        /// <summary>
        /// Превключва цветовата палитра на приложението и синхронизира MaterialDesign темата.
        /// </summary>
        public static void ApplyTheme(bool isDark)
        {
            IsDarkTheme = isDark;

            var mergedDictionaries = Application.Current.Resources.MergedDictionaries;
            var existingPalette = mergedDictionaries.FirstOrDefault(d =>
                d.Source != null &&
                (d.Source.OriginalString.Contains("LightPalette.xaml") ||
                 d.Source.OriginalString.Contains("DarkPalette.xaml")));

            string paletteUri = isDark
                ? "Themes/DarkPalette.xaml"
                : "Themes/LightPalette.xaml";

            var newPalette = new ResourceDictionary
            {
                Source = new Uri(paletteUri, UriKind.Relative)
            };

            if (existingPalette != null)
            {
                int index = mergedDictionaries.IndexOf(existingPalette);
                mergedDictionaries[index] = newPalette;
            }
            else
            {
                mergedDictionaries.Add(newPalette);
            }

            // Синхронизиране на вградените контроли от MaterialDesign с избрания режим
            var paletteHelper = new PaletteHelper();
            Theme mdTheme = paletteHelper.GetTheme();
            mdTheme.SetBaseTheme(isDark ? BaseTheme.Dark : BaseTheme.Light);

            if (newPalette["AccentPrimaryColor"] is Color primaryColor)
            {
                mdTheme.SetPrimaryColor(primaryColor);
            }

            if (newPalette["AccentSecondaryColor"] is Color secondaryColor)
            {
                mdTheme.SetSecondaryColor(secondaryColor);
            }

            paletteHelper.SetTheme(mdTheme);
        }
    }
}
