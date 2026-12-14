using MaterialDesignThemes.Wpf;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using WPF_Football_Manager.Themes;

namespace WPF_Football_Manager.UI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            NavigateToView(
                "Управление на отбори",
                "Добавяне, редакция и преглед на футболните клубове",
                new ClubsView());
        }

        private void Nav_Checked(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded)
            {
                return;
            }

            if (navClubs.IsChecked == true)
            {
                NavigateToView(
                    "Управление на отбори",
                    "Добавяне, редакция и преглед на футболните клубове",
                    new ClubsView());
            }
            else if (navPlayers.IsChecked == true)
            {
                NavigateToView(
                    "Играчи и трансфери",
                    "Филтриране, картотека и трансфери на футболисти",
                    new PlayersView());
            }
            else if (navLeagues.IsChecked == true)
            {
                NavigateToView(
                    "Лиги и мачове",
                    "Управление на първенства, участници и програма на срещите",
                    new LeaguesView());
            }
            else if (navStandings.IsChecked == true)
            {
                NavigateToView(
                    "Класиране",
                    "Временно класиране, точки и голова разлика по лиги",
                    new StandingsView());
            }
            else if (navTransfers.IsChecked == true)
            {
                NavigateToView(
                    "История на трансферите",
                    "Пълен архив на извършените трансфери и суми",
                    new TransfersHistoryView());
            }
            else if (navStatistics.IsChecked == true)
            {
                NavigateToView(
                    "Статистика на играчите",
                    "Голмайстори, дисциплина (картони) и извършени фаулове",
                    new PlayersStatisticsView());
            }
        }

        private void NavigateToView(string title, string subtitle, UserControl newView)
        {
            lblPageTitle.Text = title;
            lblPageSubtitle.Text = subtitle;
            MainContentHost.Content = newView;

            // Плавна анимация при смяна на екрана (220 ms)
            var duration = new Duration(TimeSpan.FromMilliseconds(220));
            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };

            var fadeAnim = new DoubleAnimation(0.0, 1.0, duration) { EasingFunction = ease };
            var slideAnim = new DoubleAnimation(20.0, 0.0, duration) { EasingFunction = ease };

            MainContentHost.BeginAnimation(OpacityProperty, fadeAnim);
            ContentSlideTransform.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, slideAnim);
        }

        private void btnToggleTheme_Click(object sender, RoutedEventArgs e)
        {
            bool switchToDark = !ThemeManager.IsDarkTheme;
            ThemeManager.ApplyTheme(switchToDark);

            if (switchToDark)
            {
                iconTheme.Kind = PackIconKind.WeatherSunny;
                txtThemeLabel.Text = "Светла тема";
            }
            else
            {
                iconTheme.Kind = PackIconKind.WeatherNight;
                txtThemeLabel.Text = "Тъмна тема";
            }

            if (MainContentHost.Content is PlayersStatisticsView statsView)
            {
                statsView.RedrawCharts();
            }
        }
    }
}