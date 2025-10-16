using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TkachevLaba2.Models;

namespace TkachevLaba2
{
    public partial class ClientWindow : UserControl
    {
        private readonly int _clientId;
        private readonly MainWindow _mainWindow;
        private readonly ServiceCenterContext _context;

        public ClientWindow(int clientId, MainWindow mainWindow)
        {
            InitializeComponent();
            _clientId = clientId;
            _mainWindow = mainWindow;
            _context = new ServiceCenterContext(); // Создаем контекст напрямую
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var techModels = _context.TechModels
                    .Include(t => t.TechTypeNavigation)
                    .ToList();
                TechModelComboBox.ItemsSource = techModels;

                var requests = _context.Requests
                    .Where(r => r.ClientId == _clientId)
                    .Include(r => r.HomeTechModelNavigation)
                    .Include(r => r.RequestStatusNavigation)
                    .OrderByDescending(r => r.StartDate)
                    .ToList();
                RequestsDataGrid.ItemsSource = requests;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SubmitRequestButton_Click(object sender, RoutedEventArgs e)
        {
            if (TechModelComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите модель техники", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(ProblemTextBox.Text))
            {
                MessageBox.Show("Введите описание проблемы", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var newRequest = new Request
                {
                    StartDate = DateOnly.FromDateTime(DateTime.Today),
                    HomeTechModel = ((TechModel)TechModelComboBox.SelectedItem).Id,
                    ProblemDescryption = ProblemTextBox.Text,
                    RequestStatus = 3,
                    ClientId = _clientId
                };

                _context.Requests.Add(newRequest);
                _context.SaveChanges();

                MessageBox.Show("Заявка успешно создана!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                ProblemTextBox.Text = "";
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания заявки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            _context?.Dispose(); // Освобождаем контекст
            _mainWindow.NavigateToLogin();
        }
    }
}