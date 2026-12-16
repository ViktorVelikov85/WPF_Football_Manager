using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using WPF_Football_Manager.BLL;
using WPF_Football_Manager.Models;

namespace WPF_Football_Manager.UI
{
    public partial class ClubsView : UserControl
    {
        private readonly ClubService _service = new ClubService();
        private int _selectedId = -1;

        public ClubsView()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadClubs();
            ClearInputs();
        }

        private void LoadClubs()
        {
            try
            {
                DataTable clubs = _service.GetAllClubs();
                dgvClubs.ItemsSource = clubs.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при зареждане на клубове: " + ex.Message, "Грешка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Моля, въведете име на отбор!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Club club = MapInputsToModel();
            if (_service.SaveClub(club, true, out string message))
            {
                FinishOperation(message);
            }
            else
            {
                MessageBox.Show(message, "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedId == -1)
            {
                MessageBox.Show("Моля, изберете клуб от списъка!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Club club = MapInputsToModel();
            club.Id = _selectedId;

            if (_service.SaveClub(club, false, out string message))
            {
                FinishOperation(message);
            }
            else
            {
                MessageBox.Show(message, "Грешка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedId == -1)
            {
                MessageBox.Show("Моля, изберете клуб от таблицата за изтриване!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string clubName = dgvClubs.SelectedItem is DataRowView selectedRow
                ? selectedRow["name"]?.ToString() ?? "този отбор"
                : "този отбор";

            string confirmMessage =
                $"Сигурни ли сте, че искате да изтриете отбор '{clubName}'? " +
                "Действието ще изтрие още: " +
                "• Всички мачове с участието на отбора " +
                "• Всички футболисти, картотекирани в клуба " +
                "• Статистиката за голове, картони и фалове от тези срещи";

            MessageBoxResult result = MessageBox.Show(
                confirmMessage,
                "Потвърждение за изтриване",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                _service.DeleteClub(_selectedId);
                FinishOperation("Клубът и всички свързани с него данни бяха изтрити успешно!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при изтриване: " + ex.Message, "Грешка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dgvClubs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgvClubs.SelectedItem is not DataRowView dataRow)
            {
                return;
            }

            _selectedId = Convert.ToInt32(dataRow["id"]);
            txtName.Text = dataRow["name"]?.ToString() ?? string.Empty;
            txtCity.Text = dataRow["city"]?.ToString() ?? string.Empty;
            txtStadium.Text = dataRow["stadium"]?.ToString() ?? string.Empty;
            txtCreatedIn.Text = dataRow["founded_year"]?.ToString() ?? string.Empty;
        }

        private Club MapInputsToModel()
        {
            return new Club
            {
                Name = txtName.Text.Trim(),
                City = txtCity.Text.Trim(),
                Stadium = txtStadium.Text.Trim(),
                FoundedYear = txtCreatedIn.Text.Trim()
            };
        }

        private void FinishOperation(string message)
        {
            MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadClubs();
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtCity.Clear();
            txtStadium.Clear();
            txtCreatedIn.Clear();

            _selectedId = -1;
            dgvClubs.SelectedItem = null;
            txtName.Focus();
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearInputs();
        }
    }
}
