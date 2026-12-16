using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using WPF_Football_Manager.BLL;
using WPF_Football_Manager.Models;

namespace WPF_Football_Manager.UI
{
    public partial class PlayersView : UserControl
    {
        private readonly PlayerService _playerService = new PlayerService();
        private readonly ClubService _clubService = new ClubService();
        private int _selectedPlayerId = -1;
        private bool _isInitializing = true;

        public PlayersView()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            _isInitializing = true;

            LoadClubsData();
            LoadPlayers();
            ClearInputs();

            cboFilterClub.SelectedIndex = 0;
            cboFilterPosition.SelectedIndex = 0;

            string positionLegend =
                "Позиции: " +
                "• GK — Вратар " +
                "• DF — Защитник " +
                "• MF — Полузащитник " +
                "• FW — Нападател";

            cboPosition.ToolTip = positionLegend;
            cboFilterPosition.ToolTip = positionLegend;

            _isInitializing = false;
        }

        private void LoadClubsData()
        {
            try
            {
                DataTable clubs = _clubService.GetAllClubs();

                cboClub.DisplayMemberPath = "name";
                cboClub.SelectedValuePath = "id";
                cboClub.ItemsSource = clubs.DefaultView;

                // Добавяме опция "Всички" в началото на филтърния списък
                DataTable filterClubs = clubs.Copy();
                DataRow allRow = filterClubs.NewRow();
                allRow["id"] = 0;
                allRow["name"] = "Всички";
                filterClubs.Rows.InsertAt(allRow, 0);

                cboFilterClub.DisplayMemberPath = "name";
                cboFilterClub.SelectedValuePath = "id";
                cboFilterClub.ItemsSource = filterClubs.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при зареждане на клубове: " + ex.Message, "Грешка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadPlayers()
        {
            try
            {
                DataTable players = _playerService.GetPlayers();
                AddLocalizedStatusColumn(players);
                dgvPlayers.ItemsSource = players.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при зареждане на играчи: " + ex.Message, "Грешка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Превежда системните статуси (Active/Injured/Suspended) в четлив български текст за таблицата.
        /// </summary>
        private static void AddLocalizedStatusColumn(DataTable dt)
        {
            if (!dt.Columns.Contains("status_bg"))
            {
                dt.Columns.Add("status_bg", typeof(string));
            }

            foreach (DataRow row in dt.Rows)
            {
                string rawStatus = row["status"]?.ToString() ?? string.Empty;
                row["status_bg"] = rawStatus switch
                {
                    "Active" or "Активен" => "Активен",
                    "Injured" or "Контузен" => "Контузен",
                    "Suspended" or "Наказан" => "Наказан",
                    _ => rawStatus
                };
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            Player player = MapInputsToModel();
            if (_playerService.SavePlayer(player, true, out string message))
            {
                MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadPlayers();
                ClearInputs();
            }
            else
            {
                MessageBox.Show(message, "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPlayerId == -1)
            {
                MessageBox.Show("Моля, изберете играч от таблицата!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ValidateInputs())
            {
                return;
            }

            Player player = MapInputsToModel();
            player.Id = _selectedPlayerId;

            if (_playerService.SavePlayer(player, false, out string message))
            {
                MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadPlayers();
                ClearInputs();
            }
            else
            {
                MessageBox.Show(message, "Грешка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPlayerId == -1)
            {
                MessageBox.Show("Моля, изберете играч за изтриване!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Сигурни ли сте, че искате да изтриете този играч?",
                "Потвърждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _playerService.DeletePlayer(_selectedPlayerId);
                LoadPlayers();
                ClearInputs();
            }
        }

        private void btnTransfer_Click(object sender, RoutedEventArgs e)
        {
            if (dgvPlayers.SelectedItem is not DataRowView dataRow)
            {
                MessageBox.Show("Моля, първо изберете играч от таблицата!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int playerId = Convert.ToInt32(dataRow["id"]);
            string playerName = dataRow["full_name"]?.ToString() ?? string.Empty;
            int? clubId = dataRow["club_id"] != DBNull.Value ? Convert.ToInt32(dataRow["club_id"]) : null;
            string clubName = dataRow["club_name"]?.ToString() ?? "Свободен агент";

            var transferWindow = new TransfersWindow(playerId, playerName, clubId, clubName)
            {
                Owner = Window.GetWindow(this)
            };
            transferWindow.ShowDialog();
            ApplyFilters();
        }

        private void dgvPlayers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgvPlayers.SelectedItem is not DataRowView dataRow)
            {
                return;
            }

            _selectedPlayerId = Convert.ToInt32(dataRow["id"]);
            string fullName = dataRow["full_name"]?.ToString() ?? string.Empty;

            string[] nameParts = fullName.Split(' ', 2);
            txtFirstName.Text = nameParts[0];
            txtLastName.Text = nameParts.Length > 1 ? nameParts[1] : string.Empty;

            SelectComboBoxItemByText(cboPosition, dataRow["position"]?.ToString());
            txtShirtNumber.Text = dataRow["shirt_number"]?.ToString() ?? "1";

            if (dataRow["birth_date"] != DBNull.Value)
            {
                dtpBirthDate.SelectedDate = Convert.ToDateTime(dataRow["birth_date"]);
            }

            string dbStatus = dataRow["status"]?.ToString() ?? string.Empty;
            string uiStatus = dbStatus switch
            {
                "Active" => "Активен",
                "Injured" => "Контузен",
                "Suspended" => "Наказан",
                _ => dbStatus
            };
            SelectComboBoxItemByText(cboStatus, uiStatus);

            if (dataRow["club_id"] != DBNull.Value)
            {
                cboClub.SelectedValue = Convert.ToInt32(dataRow["club_id"]);
            }
            else
            {
                cboClub.SelectedIndex = -1;
            }
        }

        private static void SelectComboBoxItemByText(ComboBox comboBox, string? text)
        {
            if (string.IsNullOrEmpty(text))
            {
                comboBox.SelectedIndex = -1;
                return;
            }

            foreach (object item in comboBox.Items)
            {
                if (item is ComboBoxItem cbi && cbi.Content?.ToString() == text)
                {
                    comboBox.SelectedItem = cbi;
                    return;
                }
            }

            comboBox.SelectedIndex = -1;
        }

        private static string GetSelectedComboBoxText(ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem cbi)
            {
                return cbi.Content?.ToString() ?? string.Empty;
            }

            return comboBox.SelectedItem?.ToString() ?? string.Empty;
        }

        private void ApplyFilters()
        {
            if (_isInitializing)
            {
                return;
            }

            int? clubId = (cboFilterClub.SelectedValue is int cid && cid > 0) ? cid : null;
            string position = GetSelectedComboBoxText(cboFilterPosition);
            if (string.IsNullOrEmpty(position))
            {
                position = "Всички";
            }

            DataTable filtered = _playerService.GetPlayers(clubId, position, txtSearchName.Text.Trim());
            AddLocalizedStatusColumn(filtered);
            dgvPlayers.ItemsSource = filtered.DefaultView;
        }

        private void txtSearchName_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();

        private void cboFilterClub_SelectedIndexChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void cboFilterPosition_SelectedIndexChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            _isInitializing = true;

            txtSearchName.Clear();
            if (cboFilterClub.Items.Count > 0)
            {
                cboFilterClub.SelectedIndex = 0;
            }
            cboFilterPosition.SelectedIndex = 0;

            _isInitializing = false;
            ApplyFilters();
        }

        private Player MapInputsToModel()
        {
            string uiStatus = GetSelectedComboBoxText(cboStatus);
            string dbStatus = uiStatus switch
            {
                "Контузен" => "Injured",
                "Наказан" => "Suspended",
                _ => "Active"
            };

            int.TryParse(txtShirtNumber.Text.Trim(), out int shirtNumber);

            return new Player
            {
                FullName = $"{txtFirstName.Text.Trim()} {txtLastName.Text.Trim()}",
                ClubId = cboClub.SelectedValue != null ? Convert.ToInt32(cboClub.SelectedValue) : 0,
                BirthDate = dtpBirthDate.SelectedDate ?? DateTime.Now,
                Position = GetSelectedComboBoxText(cboPosition),
                ShirtNumber = shirtNumber,
                Status = dbStatus
            };
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Моля, въведете име и фамилия на играча!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (cboPosition.SelectedIndex == -1 || cboClub.SelectedValue == null || cboStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Моля, попълнете всички задължителни полета!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(txtShirtNumber.Text.Trim(), out int num) || num < 1 || num > 99)
            {
                MessageBox.Show("Номерът на фланелката трябва да е между 1 и 99!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtShirtNumber.Text = "1";
            dtpBirthDate.SelectedDate = DateTime.Now;
            cboPosition.SelectedIndex = -1;
            cboClub.SelectedIndex = -1;
            cboStatus.SelectedIndex = 0;

            _selectedPlayerId = -1;
            dgvPlayers.SelectedItem = null;
        }

        private void btnClear_Click(object sender, RoutedEventArgs e) => ClearInputs();
    }
}
