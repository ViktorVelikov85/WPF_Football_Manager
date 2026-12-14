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

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void ChartCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            RedrawCharts();
        }

        public void RedrawCharts()
        {
            DrawPodium();
            DrawMostCards();
            DrawMostFouls();
        }

        private Brush GetThemeBrush(string resourceKey, Color fallback)
        {
            if (Application.Current.Resources[resourceKey] is Brush brush)
            {
                return brush;
            }

            return new SolidColorBrush(fallback);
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
                MessageBox.Show(
                    "Грешка при зареждане на статистиката: " + ex.Message,
                    "Грешка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // 1. ПОДИУМ ЗА ГОЛОВЕ
        private void DrawPodium()
        {
            canvasPodium.Children.Clear();

            double totalWidth = canvasPodium.ActualWidth;
            double totalHeight = canvasPodium.ActualHeight;
            if (totalWidth < 120 || totalHeight < 180)
            {
                return;
            }

            Brush textDark = GetThemeBrush("TextPrimaryBrush", Color.FromRgb(43, 48, 58));
            Brush textMuted = GetThemeBrush("TextSecondaryBrush", Color.FromRgb(140, 148, 160));
            Brush lineBrush = GetThemeBrush("ChartLineBrush", Color.FromRgb(220, 224, 230));

            double columnWidth = Math.Max(40.0, (totalWidth / 3.0) - 16.0);
            double maxBarHeight = Math.Max(60.0, totalHeight - 145.0);
            double baseline = totalHeight - 66.0;

            double x2 = 8.0;
            double x1 = columnWidth + 24.0;
            double x3 = (columnWidth * 2.0) + 40.0;

            Line baseLine = new Line
            {
                X1 = 4,
                Y1 = baseline,
                X2 = totalWidth - 4,
                Y2 = baseline,
                Stroke = lineBrush,
                StrokeThickness = 2
            };
            canvasPodium.Children.Add(baseLine);

            int rowsCount = _dtTopScorers != null ? _dtTopScorers.Rows.Count : 0;
            int leaderGoals = 1;

            if (rowsCount > 0 && _dtTopScorers!.Rows[0]["goals_count"] != DBNull.Value)
            {
                leaderGoals = Convert.ToInt32(_dtTopScorers.Rows[0]["goals_count"]);
                if (leaderGoals <= 0)
                {
                    leaderGoals = 1;
                }
            }

            // --- 1-во Място (Приглушено златно) ---
            double h1 = maxBarHeight;
            LinearGradientBrush goldBrush = new LinearGradientBrush(
                Color.FromRgb(236, 198, 92),
                Color.FromRgb(204, 152, 42),
                90.0);

            Border bar1 = new Border
            {
                Width = columnWidth,
                Height = h1,
                Background = goldBrush,
                CornerRadius = new CornerRadius(12, 12, 0, 0)
            };
            Canvas.SetLeft(bar1, x1);
            Canvas.SetTop(bar1, baseline - h1);
            canvasPodium.Children.Add(bar1);

            if (rowsCount > 0)
            {
                DataRow r1 = _dtTopScorers!.Rows[0];

                double crownWidth = 24;
                double crownHeight = 16;
                double crownX = x1 + (columnWidth / 2.0) - (crownWidth / 2.0);
                double crownY = baseline - h1 - 52;

                Polygon crown = new Polygon
                {
                    Fill = new SolidColorBrush(Color.FromRgb(212, 162, 48)),
                    Points = new PointCollection
                    {
                        new Point(crownX, crownY + crownHeight),
                        new Point(crownX, crownY),
                        new Point(crownX + 6, crownY + 8),
                        new Point(crownX + 12, crownY),
                        new Point(crownX + 18, crownY + 8),
                        new Point(crownX + crownWidth, crownY),
                        new Point(crownX + crownWidth, crownY + crownHeight)
                    }
                };
                canvasPodium.Children.Add(crown);

                AddCenteredText(
                    canvasPodium,
                    $"{r1["goals_count"]} гола",
                    x1,
                    baseline - h1 - 30,
                    columnWidth,
                    17,
                    FontWeights.Bold,
                    FontStyles.Normal,
                    new SolidColorBrush(Color.FromRgb(196, 136, 28)));

                AddCenteredText(
                    canvasPodium,
                    r1["full_name"]?.ToString() ?? "",
                    x1,
                    baseline + 8,
                    columnWidth,
                    15,
                    FontWeights.Bold,
                    FontStyles.Normal,
                    textDark);

                AddCenteredText(
                    canvasPodium,
                    r1["club_name"]?.ToString() ?? "",
                    x1,
                    baseline + 30,
                    columnWidth,
                    13,
                    FontWeights.Normal,
                    FontStyles.Italic,
                    textMuted);
            }

            // --- 2-ро Място (Приглушено сребърно) ---
            double h2 = rowsCount > 1
                ? (double)Convert.ToInt32(_dtTopScorers!.Rows[1]["goals_count"]) / leaderGoals * (maxBarHeight * 0.8)
                : maxBarHeight * 0.75;

            if (h2 < 30)
            {
                h2 = 30;
            }

            LinearGradientBrush silverBrush = new LinearGradientBrush(
                Color.FromRgb(203, 213, 225),
                Color.FromRgb(148, 163, 184),
                90.0);

            Border bar2 = new Border
            {
                Width = columnWidth,
                Height = h2,
                Background = silverBrush,
                CornerRadius = new CornerRadius(12, 12, 0, 0)
            };
            Canvas.SetLeft(bar2, x2);
            Canvas.SetTop(bar2, baseline - h2);
            canvasPodium.Children.Add(bar2);

            if (rowsCount > 1)
            {
                DataRow r2 = _dtTopScorers!.Rows[1];

                AddCenteredText(
                    canvasPodium,
                    $"{r2["goals_count"]} гола",
                    x2,
                    baseline - h2 - 28,
                    columnWidth,
                    16,
                    FontWeights.Bold,
                    FontStyles.Normal,
                    textMuted);

                AddCenteredText(
                    canvasPodium,
                    r2["full_name"]?.ToString() ?? "",
                    x2,
                    baseline + 8,
                    columnWidth,
                    14.5,
                    FontWeights.Bold,
                    FontStyles.Normal,
                    textDark);

                AddCenteredText(
                    canvasPodium,
                    r2["club_name"]?.ToString() ?? "",
                    x2,
                    baseline + 30,
                    columnWidth,
                    13,
                    FontWeights.Normal,
                    FontStyles.Italic,
                    textMuted);
            }

            // --- 3-то Място (Приглушено бронзово) ---
            double h3 = rowsCount > 2
                ? (double)Convert.ToInt32(_dtTopScorers!.Rows[2]["goals_count"]) / leaderGoals * (maxBarHeight * 0.6)
                : maxBarHeight * 0.5;

            if (h3 < 20)
            {
                h3 = 20;
            }

            LinearGradientBrush bronzeBrush = new LinearGradientBrush(
                Color.FromRgb(219, 172, 134),
                Color.FromRgb(179, 114, 72),
                90.0);

            Border bar3 = new Border
            {
                Width = columnWidth,
                Height = h3,
                Background = bronzeBrush,
                CornerRadius = new CornerRadius(12, 12, 0, 0)
            };
            Canvas.SetLeft(bar3, x3);
            Canvas.SetTop(bar3, baseline - h3);
            canvasPodium.Children.Add(bar3);

            if (rowsCount > 2)
            {
                DataRow r3 = _dtTopScorers!.Rows[2];

                AddCenteredText(
                    canvasPodium,
                    $"{r3["goals_count"]} гола",
                    x3,
                    baseline - h3 - 28,
                    columnWidth,
                    16,
                    FontWeights.Bold,
                    FontStyles.Normal,
                    new SolidColorBrush(Color.FromRgb(179, 114, 72)));

                AddCenteredText(
                    canvasPodium,
                    r3["full_name"]?.ToString() ?? "",
                    x3,
                    baseline + 8,
                    columnWidth,
                    14.5,
                    FontWeights.Bold,
                    FontStyles.Normal,
                    textDark);

                AddCenteredText(
                    canvasPodium,
                    r3["club_name"]?.ToString() ?? "",
                    x3,
                    baseline + 30,
                    columnWidth,
                    13,
                    FontWeights.Normal,
                    FontStyles.Italic,
                    textMuted);
            }
        }

        // 2. ХОРИЗОНТАЛНИ ЛЕНТИ ЗА КАРТОНИ
        private void DrawMostCards()
        {
            canvasMostCards.Children.Clear();

            double totalWidth = canvasMostCards.ActualWidth;
            double totalHeight = canvasMostCards.ActualHeight;
            if (totalWidth < 150 || totalHeight < 150)
            {
                return;
            }

            Brush textDark = GetThemeBrush("TextPrimaryBrush", Color.FromRgb(43, 48, 58));
            Brush textMuted = GetThemeBrush("TextSecondaryBrush", Color.FromRgb(140, 148, 160));
            Brush sepBrush = GetThemeBrush("ChartSeparatorBrush", Color.FromRgb(240, 242, 245));

            if (_dtTopCards == null || _dtTopCards.Rows.Count == 0)
            {
                AddLeftText(
                    canvasMostCards,
                    "Няма налични данни за картони.",
                    12,
                    12,
                    16,
                    FontWeights.Normal,
                    FontStyles.Italic,
                    textMuted);
                return;
            }

            int maxRows = Math.Min(5, _dtTopCards.Rows.Count);
            double startY = 12;
            double rowGap = Math.Max(72.0, (totalHeight - 20.0) / 5.0);
            double barHeight = 21;
            double barGap = 5;

            double nameX = 8;
            double nameColWidth = Math.Min(185.0, totalWidth * 0.42);
            double barStartX = nameX + nameColWidth + 10;
            double barAreaWidth = Math.Max(40.0, totalWidth - barStartX - 48);

            int maxCount = 1;
            for (int i = 0; i < maxRows; i++)
            {
                int y = Convert.ToInt32(_dtTopCards.Rows[i]["yellow_cards"]);
                int r = Convert.ToInt32(_dtTopCards.Rows[i]["red_cards"]);
                if (y > maxCount)
                {
                    maxCount = y;
                }

                if (r > maxCount)
                {
                    maxCount = r;
                }
            }

            for (int i = 0; i < maxRows; i++)
            {
                DataRow row = _dtTopCards.Rows[i];
                string fullName = row["full_name"]?.ToString() ?? "";
                string clubName = row["club_name"]?.ToString() ?? "";
                int yellow = Convert.ToInt32(row["yellow_cards"]);
                int red = Convert.ToInt32(row["red_cards"]);

                double playerY = startY + (i * rowGap);

                double nameFontSize = i == 0 ? 15 : 14;
                double numberFontSize = i == 0 ? 17 : 16;
                Brush nameColor = i == 0
                    ? new SolidColorBrush(Color.FromRgb(196, 77, 77))
                    : textDark;

                AddClippedLeftText(
                    canvasMostCards,
                    fullName,
                    nameX,
                    playerY + 2,
                    nameColWidth,
                    nameFontSize,
                    FontWeights.Bold,
                    FontStyles.Normal,
                    nameColor);

                AddClippedLeftText(
                    canvasMostCards,
                    clubName,
                    nameX,
                    playerY + 24,
                    nameColWidth,
                    13,
                    FontWeights.Normal,
                    FontStyles.Italic,
                    textMuted);

                // Червен картон (приглушен нюанс)
                double redBarW = red > 0
                    ? Math.Max(16, (double)red / maxCount * barAreaWidth)
                    : 0;
                double redY = playerY;

                if (redBarW > 0)
                {
                    LinearGradientBrush redBrush = new LinearGradientBrush(
                        Color.FromRgb(219, 108, 108),
                        Color.FromRgb(184, 74, 74),
                        0.0);

                    Border redBar = new Border
                    {
                        Width = redBarW,
                        Height = barHeight,
                        Background = redBrush,
                        CornerRadius = new CornerRadius(8)
                    };
                    Canvas.SetLeft(redBar, barStartX);
                    Canvas.SetTop(redBar, redY);
                    canvasMostCards.Children.Add(redBar);
                }

                AddLeftText(
                    canvasMostCards,
                    red.ToString(),
                    barStartX + redBarW + 8,
                    redY - 1,
                    numberFontSize,
                    FontWeights.Bold,
                    FontStyles.Normal,
                    new SolidColorBrush(Color.FromRgb(196, 77, 77)));

                // Жълт картон (приглушен нюанс)
                double yellowBarW = yellow > 0
                    ? Math.Max(16, (double)yellow / maxCount * barAreaWidth)
                    : 0;
                double yellowY = playerY + barHeight + barGap;

                if (yellowBarW > 0)
                {
                    LinearGradientBrush yellowBrush = new LinearGradientBrush(
                        Color.FromRgb(235, 198, 88),
                        Color.FromRgb(204, 156, 44),
                        0.0);

                    Border yellowBar = new Border
                    {
                        Width = yellowBarW,
                        Height = barHeight,
                        Background = yellowBrush,
                        CornerRadius = new CornerRadius(8)
                    };
                    Canvas.SetLeft(yellowBar, barStartX);
                    Canvas.SetTop(yellowBar, yellowY);
                    canvasMostCards.Children.Add(yellowBar);
                }

                AddLeftText(
                    canvasMostCards,
                    yellow.ToString(),
                    barStartX + yellowBarW + 8,
                    yellowY - 1,
                    numberFontSize,
                    FontWeights.Bold,
                    FontStyles.Normal,
                    new SolidColorBrush(Color.FromRgb(196, 150, 40)));

                // Разделителна линия
                double lineY = yellowY + barHeight + 10;
                Line sep = new Line
                {
                    X1 = nameX,
                    Y1 = lineY,
                    X2 = totalWidth - 8,
                    Y2 = lineY,
                    Stroke = sepBrush,
                    StrokeThickness = 1
                };
                canvasMostCards.Children.Add(sep);
            }
        }

        // 3. СТЪЛБОВЕ ЗА ФАЛОВЕ
        private void DrawMostFouls()
        {
            canvasMostFouls.Children.Clear();

            double totalWidth = canvasMostFouls.ActualWidth;
            double totalHeight = canvasMostFouls.ActualHeight;
            if (totalWidth < 120 || totalHeight < 180)
            {
                return;
            }

            Brush textDark = GetThemeBrush("TextPrimaryBrush", Color.FromRgb(43, 48, 58));
            Brush textMuted = GetThemeBrush("TextSecondaryBrush", Color.FromRgb(140, 148, 160));
            Brush lineBrush = GetThemeBrush("ChartLineBrush", Color.FromRgb(220, 224, 230));

            if (_dtTopFouls == null || _dtTopFouls.Rows.Count == 0)
            {
                AddLeftText(
                    canvasMostFouls,
                    "Няма налични данни за фалове.",
                    12,
                    12,
                    16,
                    FontWeights.Normal,
                    FontStyles.Italic,
                    textMuted);
                return;
            }

            int rowsCount = _dtTopFouls.Rows.Count;
            int maxFouls = 1;
            if (rowsCount > 0 && _dtTopFouls.Rows[0]["fouls_count"] != DBNull.Value)
            {
                maxFouls = Convert.ToInt32(_dtTopFouls.Rows[0]["fouls_count"]);
                if (maxFouls <= 0)
                {
                    maxFouls = 1;
                }
            }

            double baseline = totalHeight - 66.0;
            double maxBarHeight = Math.Max(60.0, totalHeight - 145.0);
            double columnWidth = totalWidth / 3.0;
            double barWidth = Math.Min(48.0, columnWidth * 0.45);

            Line baseLine = new Line
            {
                X1 = 4,
                Y1 = baseline,
                X2 = totalWidth - 4,
                Y2 = baseline,
                Stroke = lineBrush,
                StrokeThickness = 2
            };
            canvasMostFouls.Children.Add(baseLine);

            for (int i = 0; i < rowsCount; i++)
            {
                DataRow row = _dtTopFouls.Rows[i];
                string fullName = row["full_name"]?.ToString() ?? "";
                string clubName = row["club_name"]?.ToString() ?? "";
                int fouls = Convert.ToInt32(row["fouls_count"]);

                double barHeight = (double)fouls / maxFouls * maxBarHeight;
                if (barHeight < 25)
                {
                    barHeight = 25;
                }

                double colX = i * columnWidth;
                double barX = colX + (columnWidth - barWidth) / 2.0;
                double barY = baseline - barHeight;

                LinearGradientBrush blueBrush = new LinearGradientBrush(
                    Color.FromRgb(102, 148, 198),
                    Color.FromRgb(61, 106, 158),
                    90.0);

                Border bar = new Border
                {
                    Width = barWidth,
                    Height = barHeight,
                    Background = blueBrush,
                    CornerRadius = new CornerRadius(12, 12, 0, 0)
                };
                Canvas.SetLeft(bar, barX);
                Canvas.SetTop(bar, barY);
                canvasMostFouls.Children.Add(bar);

                double nameFontSize = i == 0 ? 15 : 14.5;
                double countFontSize = i == 0 ? 18 : 16;

                Brush countColor = i == 0
                    ? new SolidColorBrush(Color.FromRgb(75, 125, 184))
                    : textMuted;

                Brush nameColor = i == 0
                    ? new SolidColorBrush(Color.FromRgb(75, 125, 184))
                    : textDark;

                if (i == 0)
                {
                    double triSize = 11;
                    double triX = colX + (columnWidth / 2.0) - 30;
                    double triY = barY - 22;

                    Polygon triangle = new Polygon
                    {
                        Fill = new SolidColorBrush(Color.FromRgb(204, 152, 42)),
                        Points = new PointCollection
                        {
                            new Point(triX + (triSize / 2.0), triY),
                            new Point(triX, triY + triSize),
                            new Point(triX + triSize, triY + triSize)
                        }
                    };
                    canvasMostFouls.Children.Add(triangle);
                }

                AddCenteredText(
                    canvasMostFouls,
                    fouls.ToString(),
                    colX,
                    barY - 28,
                    columnWidth,
                    countFontSize,
                    FontWeights.Bold,
                    FontStyles.Normal,
                    countColor);

                AddCenteredText(
                    canvasMostFouls,
                    fullName,
                    colX,
                    baseline + 8,
                    columnWidth,
                    nameFontSize,
                    FontWeights.Bold,
                    FontStyles.Normal,
                    nameColor);

                AddCenteredText(
                    canvasMostFouls,
                    clubName,
                    colX,
                    baseline + 30,
                    columnWidth,
                    13,
                    FontWeights.Normal,
                    FontStyles.Italic,
                    textMuted);
            }
        }

        private void AddCenteredText(
            Canvas canvas,
            string text,
            double left,
            double top,
            double width,
            double fontSize,
            FontWeight fontWeight,
            FontStyle fontStyle,
            Brush foreground)
        {
            TextBlock tb = new TextBlock
            {
                Text = text,
                Width = width,
                TextAlignment = TextAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis,
                FontSize = fontSize,
                FontWeight = fontWeight,
                FontStyle = fontStyle,
                Foreground = foreground
            };

            Canvas.SetLeft(tb, left);
            Canvas.SetTop(tb, top);
            canvas.Children.Add(tb);
        }

        private void AddClippedLeftText(
            Canvas canvas,
            string text,
            double left,
            double top,
            double maxWidth,
            double fontSize,
            FontWeight fontWeight,
            FontStyle fontStyle,
            Brush foreground)
        {
            TextBlock tb = new TextBlock
            {
                Text = text,
                MaxWidth = maxWidth,
                TextTrimming = TextTrimming.CharacterEllipsis,
                FontSize = fontSize,
                FontWeight = fontWeight,
                FontStyle = fontStyle,
                Foreground = foreground
            };

            Canvas.SetLeft(tb, left);
            Canvas.SetTop(tb, top);
            canvas.Children.Add(tb);
        }

        private void AddLeftText(
            Canvas canvas,
            string text,
            double left,
            double top,
            double fontSize,
            FontWeight fontWeight,
            FontStyle fontStyle,
            Brush foreground)
        {
            TextBlock tb = new TextBlock
            {
                Text = text,
                FontSize = fontSize,
                FontWeight = fontWeight,
                FontStyle = fontStyle,
                Foreground = foreground
            };

            Canvas.SetLeft(tb, left);
            Canvas.SetTop(tb, top);
            canvas.Children.Add(tb);
        }
    }
}
