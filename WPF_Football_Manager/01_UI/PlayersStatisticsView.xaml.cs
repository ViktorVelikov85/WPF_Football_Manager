using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using WPF_Football_Manager.BLL;

namespace WPF_Football_Manager.UI
{
    public partial class PlayersStatisticsView : UserControl
    {
        private readonly PlayerService _playerService = new PlayerService();
        private DataTable? _dtTopScorers;
        private DataTable? _dtTopCards;
        private DataTable? _dtTopFouls;

        public PlayersStatisticsView()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e) => LoadData();

        private void ChartCanvas_SizeChanged(object sender, SizeChangedEventArgs e) => RedrawCharts();

        public void RedrawCharts()
        {
            DrawTopScorersChart();
            DrawCardsChart();
            DrawFoulsChart();
        }

        private static Brush GetThemeBrush(string resourceKey, Color fallback)
        {
            return Application.Current.Resources[resourceKey] is Brush brush
                ? brush
                : new SolidColorBrush(fallback);
        }

        private void LoadData()
        {
            try
            {
                _dtTopScorers = _playerService.GetTop3Scorers();
                _dtTopCards = _playerService.GetTopPlayersByCards();
                _dtTopFouls = _playerService.GetTop3ByFouls();
                RedrawCharts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при зареждане на статистиката: " + ex.Message, "Грешка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Изчертава минималистична стълбовидна диаграма (подиум 2-1-3) за топ 3 голмайстори.
        /// </summary>
        private void DrawTopScorersChart()
        {
            canvasPodium.Children.Clear();

            double width = canvasPodium.ActualWidth;
            double height = canvasPodium.ActualHeight;
            if (width < 120 || height < 180)
            {
                return;
            }

            Brush textPrimary = GetThemeBrush("TextPrimaryBrush", Color.FromRgb(15, 23, 42));
            Brush textSecondary = GetThemeBrush("TextSecondaryBrush", Color.FromRgb(100, 116, 139));
            Brush axisBrush = GetThemeBrush("ChartLineBrush", Color.FromRgb(226, 232, 240));
            Brush goldBrush = GetThemeBrush("ChartGoldBrush", Color.FromRgb(217, 119, 6));
            Brush silverBrush = GetThemeBrush("ChartSilverBrush", Color.FromRgb(100, 116, 139));
            Brush bronzeBrush = GetThemeBrush("ChartBronzeBrush", Color.FromRgb(180, 83, 9));

            int rowsCount = _dtTopScorers?.Rows.Count ?? 0;
            if (rowsCount == 0)
            {
                AddText(canvasPodium, "Няма отбелязани голове.", 4, 12, width - 8, 13, FontWeights.Normal, textSecondary, TextAlignment.Left);
                return;
            }

            double baseline = height - 58.0;
            double maxBarHeight = Math.Max(60.0, height - 115.0);
            double slotWidth = width / 3.0;
            double barWidth = Math.Min(54.0, slotWidth * 0.56);

            // Хоризонтална базова линия
            canvasPodium.Children.Add(new Line
            {
                X1 = 4,
                Y1 = baseline,
                X2 = width - 4,
                Y2 = baseline,
                Stroke = axisBrush,
                StrokeThickness = 1
            });

            int leaderGoals = Math.Max(1, Convert.ToInt32(_dtTopScorers!.Rows[0]["goals_count"]));

            // Подредба подиум: 2-ро място вляво, 1-во в средата, 3-то вдясно
            int[] rankOrder = { 1, 0, 2 };
            Brush[] rankBrushes = { silverBrush, goldBrush, bronzeBrush };

            for (int slot = 0; slot < 3; slot++)
            {
                int dataIndex = rankOrder[slot];
                if (dataIndex >= rowsCount)
                {
                    continue;
                }

                DataRow row = _dtTopScorers.Rows[dataIndex];
                int goals = Convert.ToInt32(row["goals_count"]);
                string playerName = row["full_name"]?.ToString() ?? string.Empty;
                string clubName = row["club_name"]?.ToString() ?? string.Empty;

                double barHeight = Math.Max(24.0, (double)goals / leaderGoals * maxBarHeight);
                double slotX = slot * slotWidth;
                double barX = slotX + (slotWidth - barWidth) / 2.0;
                double barY = baseline - barHeight;

                var bar = new Border
                {
                    Width = barWidth,
                    Height = barHeight,
                    Background = rankBrushes[slot],
                    CornerRadius = new CornerRadius(6, 6, 0, 0)
                };
                Canvas.SetLeft(bar, barX);
                Canvas.SetTop(bar, barY);
                canvasPodium.Children.Add(bar);

                // Брой голове над стълба
                AddText(
                    canvasPodium,
                    $"{goals}",
                    slotX,
                    barY - 24,
                    slotWidth,
                    15,
                    FontWeights.Bold,
                    dataIndex == 0 ? goldBrush : textPrimary,
                    TextAlignment.Center);

                // Име и клуб под базовата линия
                AddText(canvasPodium, playerName, slotX + 2, baseline + 8, slotWidth - 4, 13, FontWeights.SemiBold, textPrimary, TextAlignment.Center);
                AddText(canvasPodium, clubName, slotX + 2, baseline + 27, slotWidth - 4, 11.5, FontWeights.Normal, textSecondary, TextAlignment.Center);
            }
        }

        /// <summary>
        /// Изчертава хоризонтални ленти за жълти и червени картони на водещите 5 играчи.
        /// </summary>
        private void DrawCardsChart()
        {
            canvasMostCards.Children.Clear();

            double width = canvasMostCards.ActualWidth;
            double height = canvasMostCards.ActualHeight;
            if (width < 150 || height < 150)
            {
                return;
            }

            Brush textPrimary = GetThemeBrush("TextPrimaryBrush", Color.FromRgb(15, 23, 42));
            Brush textSecondary = GetThemeBrush("TextSecondaryBrush", Color.FromRgb(100, 116, 139));
            Brush sepBrush = GetThemeBrush("ChartLineBrush", Color.FromRgb(226, 232, 240));
            Brush redBrush = GetThemeBrush("ChartRedCardBrush", Color.FromRgb(220, 38, 38));
            Brush yellowBrush = GetThemeBrush("ChartYellowCardBrush", Color.FromRgb(234, 179, 8));

            if (_dtTopCards == null || _dtTopCards.Rows.Count == 0)
            {
                AddText(canvasMostCards, "Няма регистрирани картони.", 4, 12, width - 8, 13, FontWeights.Normal, textSecondary, TextAlignment.Left);
                return;
            }

            int maxRows = Math.Min(5, _dtTopCards.Rows.Count);
            double rowGap = Math.Max(64.0, (height - 12.0) / 5.0);
            double nameColWidth = Math.Min(175.0, width * 0.42);
            double barStartX = nameColWidth + 12.0;
            double barAreaWidth = Math.Max(40.0, width - barStartX - 36.0);

            int maxCards = 1;
            for (int i = 0; i < maxRows; i++)
            {
                int yellow = Convert.ToInt32(_dtTopCards.Rows[i]["yellow_cards"]);
                int red = Convert.ToInt32(_dtTopCards.Rows[i]["red_cards"]);
                maxCards = Math.Max(maxCards, Math.Max(yellow, red));
            }

            for (int i = 0; i < maxRows; i++)
            {
                DataRow row = _dtTopCards.Rows[i];
                string fullName = row["full_name"]?.ToString() ?? string.Empty;
                string clubName = row["club_name"]?.ToString() ?? string.Empty;
                int yellow = Convert.ToInt32(row["yellow_cards"]);
                int red = Convert.ToInt32(row["red_cards"]);

                double rowY = 8.0 + (i * rowGap);

                AddText(canvasMostCards, fullName, 2, rowY + 2, nameColWidth, 13.5, FontWeights.SemiBold, textPrimary, TextAlignment.Left);
                AddText(canvasMostCards, clubName, 2, rowY + 21, nameColWidth, 12, FontWeights.Normal, textSecondary, TextAlignment.Left);

                // Червени картони (горна лента)
                double redWidth = red > 0 ? Math.Max(10.0, (double)red / maxCards * barAreaWidth) : 0;
                if (redWidth > 0)
                {
                    var redBar = new Border
                    {
                        Width = redWidth,
                        Height = 14,
                        Background = redBrush,
                        CornerRadius = new CornerRadius(4)
                    };
                    Canvas.SetLeft(redBar, barStartX);
                    Canvas.SetTop(redBar, rowY + 3);
                    canvasMostCards.Children.Add(redBar);
                }
                AddText(canvasMostCards, red.ToString(), barStartX + redWidth + 6, rowY + 1, 28, 12.5, FontWeights.SemiBold, textSecondary, TextAlignment.Left);

                // Жълти картони (долна лента)
                double yellowWidth = yellow > 0 ? Math.Max(10.0, (double)yellow / maxCards * barAreaWidth) : 0;
                if (yellowWidth > 0)
                {
                    var yellowBar = new Border
                    {
                        Width = yellowWidth,
                        Height = 14,
                        Background = yellowBrush,
                        CornerRadius = new CornerRadius(4)
                    };
                    Canvas.SetLeft(yellowBar, barStartX);
                    Canvas.SetTop(yellowBar, rowY + 22);
                    canvasMostCards.Children.Add(yellowBar);
                }
                AddText(canvasMostCards, yellow.ToString(), barStartX + yellowWidth + 6, rowY + 20, 28, 12.5, FontWeights.SemiBold, textSecondary, TextAlignment.Left);

                if (i < maxRows - 1)
                {
                    double sepY = rowY + rowGap - 8.0;
                    canvasMostCards.Children.Add(new Line
                    {
                        X1 = 2,
                        Y1 = sepY,
                        X2 = width - 4,
                        Y2 = sepY,
                        Stroke = sepBrush,
                        StrokeThickness = 1
                    });
                }
            }
        }

        /// <summary>
        /// Изчертава вертикални стълбове за топ 3 играчи по брой извършени фалове.
        /// </summary>
        private void DrawFoulsChart()
        {
            canvasMostFouls.Children.Clear();

            double width = canvasMostFouls.ActualWidth;
            double height = canvasMostFouls.ActualHeight;
            if (width < 120 || height < 180)
            {
                return;
            }

            Brush textPrimary = GetThemeBrush("TextPrimaryBrush", Color.FromRgb(15, 23, 42));
            Brush textSecondary = GetThemeBrush("TextSecondaryBrush", Color.FromRgb(100, 116, 139));
            Brush axisBrush = GetThemeBrush("ChartLineBrush", Color.FromRgb(226, 232, 240));
            Brush barBrush = GetThemeBrush("ChartFoulBrush", Color.FromRgb(2, 132, 199));

            if (_dtTopFouls == null || _dtTopFouls.Rows.Count == 0)
            {
                AddText(canvasMostFouls, "Няма регистрирани фалове.", 4, 12, width - 8, 13, FontWeights.Normal, textSecondary, TextAlignment.Left);
                return;
            }

            int rowsCount = _dtTopFouls.Rows.Count;
            int maxFouls = Math.Max(1, Convert.ToInt32(_dtTopFouls.Rows[0]["fouls_count"]));

            double baseline = height - 58.0;
            double maxBarHeight = Math.Max(60.0, height - 115.0);
            double slotWidth = width / 3.0;
            double barWidth = Math.Min(48.0, slotWidth * 0.50);

            canvasMostFouls.Children.Add(new Line
            {
                X1 = 4,
                Y1 = baseline,
                X2 = width - 4,
                Y2 = baseline,
                Stroke = axisBrush,
                StrokeThickness = 1
            });

            for (int i = 0; i < rowsCount; i++)
            {
                DataRow row = _dtTopFouls.Rows[i];
                string fullName = row["full_name"]?.ToString() ?? string.Empty;
                string clubName = row["club_name"]?.ToString() ?? string.Empty;
                int fouls = Convert.ToInt32(row["fouls_count"]);

                double barHeight = Math.Max(22.0, (double)fouls / maxFouls * maxBarHeight);
                double slotX = i * slotWidth;
                double barX = slotX + (slotWidth - barWidth) / 2.0;
                double barY = baseline - barHeight;

                var bar = new Border
                {
                    Width = barWidth,
                    Height = barHeight,
                    Background = barBrush,
                    Opacity = i == 0 ? 1.0 : (i == 1 ? 0.78 : 0.60),
                    CornerRadius = new CornerRadius(6, 6, 0, 0)
                };
                Canvas.SetLeft(bar, barX);
                Canvas.SetTop(bar, barY);
                canvasMostFouls.Children.Add(bar);

                AddText(canvasMostFouls, fouls.ToString(), slotX, barY - 24, slotWidth, 15, FontWeights.Bold, i == 0 ? barBrush : textPrimary, TextAlignment.Center);
                AddText(canvasMostFouls, fullName, slotX + 2, baseline + 8, slotWidth - 4, 13, FontWeights.SemiBold, textPrimary, TextAlignment.Center);
                AddText(canvasMostFouls, clubName, slotX + 2, baseline + 27, slotWidth - 4, 11.5, FontWeights.Normal, textSecondary, TextAlignment.Center);
            }
        }

        private static void AddText(
            Canvas canvas,
            string text,
            double left,
            double top,
            double width,
            double fontSize,
            FontWeight fontWeight,
            Brush foreground,
            TextAlignment alignment)
        {
            var tb = new TextBlock
            {
                Text = text,
                Width = width,
                TextAlignment = alignment,
                TextTrimming = TextTrimming.CharacterEllipsis,
                FontSize = fontSize,
                FontWeight = fontWeight,
                Foreground = foreground
            };

            Canvas.SetLeft(tb, left);
            Canvas.SetTop(tb, top);
            canvas.Children.Add(tb);
        }
    }
}
