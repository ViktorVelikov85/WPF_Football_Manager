using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WPF_Football_Manager.BLL;
using WPF_Football_Manager.Models;

namespace WPF_Football_Manager.UI
{
    public partial class LeaguesView : UserControl
    {
        private readonly LeaguesService _leagueService = new LeaguesService();
        private int _selectedLeagueId = -1;

        public LeaguesView()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadLeagues();
        }

        private void LoadLeagues()
        {
            try
            {
                DataTable leagues = _leagueService.GetLeagues();
                dgvLeagues.ItemsSource = leagues.DefaultView;

                if (leagues.Rows.Count > 0)
                {
                    dgvLeagues.SelectedIndex = 0;
                }
                else
                {
                    ClearInputs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при зареждане на лиги: " + ex.Message, "Грешка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dgvLeagues_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgvLeagues.SelectedItem is not DataRowView dataRow)
            {
                return;
            }

            _selectedLeagueId = Convert.ToInt32(dataRow["id"]);
            txtName.Text = dataRow["name"]?.ToString() ?? string.Empty;
            txtSeason.Text = dataRow["season"]?.ToString() ?? string.Empty;

            RefreshParticipants();
            RefreshSchedule();
        }

        private void btnAddLeague_Click(object sender, RoutedEventArgs e)
        {
            var league = new League
            {
                Name = txtName.Text.Trim(),
                Season = txtSeason.Text.Trim()
            };

            if (_leagueService.SaveLeague(league, true, out string message))
            {
                MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadLeagues();
            }
            else
            {
                MessageBox.Show(message, "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnUpdateLeague_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedLeagueId == -1)
            {
                return;
            }

            var league = new League
            {
                Id = _selectedLeagueId,
                Name = txtName.Text.Trim(),
                Season = txtSeason.Text.Trim()
            };

            if (_leagueService.SaveLeague(league, false, out string message))
            {
                MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadLeagues();
            }
            else
            {
                MessageBox.Show(message, "Грешка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDeleteLeague_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedLeagueId == -1)
            {
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Изтриване на лигата и всички мачове към нея?",
                "Внимание",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _leagueService.DeleteLeague(_selectedLeagueId);
                _selectedLeagueId = -1;
                LoadLeagues();
            }
        }

        private void RefreshParticipants()
        {
            if (_selectedLeagueId == -1)
            {
                return;
            }

            dgvParticipants.ItemsSource = _leagueService.GetParticipants(_selectedLeagueId).DefaultView;

            DataTable available = _leagueService.GetAvailableClubs(_selectedLeagueId);
            cboAvailableClubs.ItemsSource = available.DefaultView;
            cboAvailableClubs.DisplayMemberPath = "name";
            cboAvailableClubs.SelectedValuePath = "id";
        }

        private void btnAddClub_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedLeagueId == -1 || cboAvailableClubs.SelectedValue == null)
            {
                return;
            }

            int clubId = Convert.ToInt32(cboAvailableClubs.SelectedValue);
            _leagueService.AddClubToLeague(_selectedLeagueId, clubId);
            RefreshParticipants();
        }

        private void btnRemoveClub_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedLeagueId == -1 || dgvParticipants.SelectedItem is not DataRowView partRow)
            {
                return;
            }

            int clubId = Convert.ToInt32(partRow["id"]);
            _leagueService.RemoveClubFromLeague(_selectedLeagueId, clubId);
            RefreshParticipants();
        }

        private void RefreshSchedule()
        {
            if (_selectedLeagueId == -1)
            {
                return;
            }

            dgvSchedule.ItemsSource = _leagueService.GetSchedule(_selectedLeagueId).DefaultView;
        }

        private void btnGenerateSchedule_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedLeagueId == -1)
            {
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Генериране на нова програма (всяка събота)? Текущата програма ще бъде презаписана!",
                "Потвърждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            if (_leagueService.GenerateFullSchedule(_selectedLeagueId, out string message))
            {
                MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                RefreshSchedule();
            }
            else
            {
                MessageBox.Show(message, "Грешка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dgvSchedule_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgvSchedule.SelectedItem != null)
            {
                OpenMatchManagement();
            }
        }

        private void btnManageMatch_Click(object sender, RoutedEventArgs e) => OpenMatchManagement();

        private void OpenMatchManagement()
        {
            if (dgvSchedule.SelectedItem is not DataRowView matchRow)
            {
                MessageBox.Show("Моля, първо изберете мач от програмата!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int matchId = Convert.ToInt32(matchRow["id"]);
            int homeTeamId = Convert.ToInt32(matchRow["home_team_id"]);
            int awayTeamId = Convert.ToInt32(matchRow["away_team_id"]);
            string homeTeamName = matchRow["home_team"]?.ToString() ?? string.Empty;
            string awayTeamName = matchRow["away_team"]?.ToString() ?? string.Empty;

            DateTime matchDate = matchRow["match_date"] != DBNull.Value
                ? Convert.ToDateTime(matchRow["match_date"])
                : DateTime.Today;

            var matchWindow = new MatchManagementWindow(
                matchId,
                homeTeamId,
                awayTeamId,
                homeTeamName,
                awayTeamName,
                matchDate)
            {
                Owner = Window.GetWindow(this)
            };

            matchWindow.ShowDialog();
            RefreshSchedule();
        }

        private void ClearInputs()
        {
            _selectedLeagueId = -1;
            txtName.Clear();
            txtSeason.Clear();
            dgvParticipants.ItemsSource = null;
            dgvSchedule.ItemsSource = null;
            dgvLeagues.SelectedItem = null;
            txtName.Focus();
        }

        private void btnClear_Click(object sender, RoutedEventArgs e) => ClearInputs();
    }
}
