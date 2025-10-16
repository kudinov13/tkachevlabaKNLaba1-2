using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TkachevLaba2.Models;

namespace TkachevLaba2
{
    public partial class ManagerWindow : UserControl
    {
        private readonly MainWindow _mainWindow;

        public ManagerWindow(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;

            // Проверяем, что контролы инициализированы
            CheckControlsInitialization();
            LoadData();
        }

        private void CheckControlsInitialization()
        {
            if (RequestsDataGrid == null)
            {
                MessageBox.Show("Ошибка: DataGrid не инициализирован", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (StatusFilterComboBox == null)
            {
                MessageBox.Show("Ошибка: ComboBox не инициализирован", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }

        private void LoadData()
        {
            try
            {
                if (RequestsDataGrid == null)
                {
                    MessageBox.Show("DataGrid не доступен", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                using (var context = new ServiceCenterContext())
                {
                    var requests = context.Requests
                        .Include(r => r.Client)
                        .Include(r => r.HomeTechModelNavigation)
                            .ThenInclude(t => t.TechTypeNavigation)
                        .Include(r => r.RequestStatusNavigation)
                        .OrderByDescending(r => r.StartDate)
                        .ToList();

                    RequestsDataGrid.ItemsSource = requests;

                    // Проверяем данные
                    if (requests != null && requests.Any())
                    {
                        MessageBox.Show($"Успешно загружено {requests.Count} заявок", "Информация",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Заявки не найдены", "Информация",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}\n\nДетали: {ex.InnerException?.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void StatusFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StatusFilterComboBox?.SelectedItem == null) return;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            try
            {
                if (RequestsDataGrid == null) return;

                using (var context = new ServiceCenterContext())
                {
                    var allRequests = context.Requests
                        .Include(r => r.Client)
                        .Include(r => r.HomeTechModelNavigation)
                            .ThenInclude(t => t.TechTypeNavigation)
                        .Include(r => r.RequestStatusNavigation)
                        .AsQueryable();

                    var selectedItem = StatusFilterComboBox?.SelectedItem as ComboBoxItem;
                    if (selectedItem == null) return;

                    var selectedStatus = selectedItem.Content?.ToString();
                    if (string.IsNullOrEmpty(selectedStatus)) return;

                    if (selectedStatus != "Все статусы")
                    {
                        allRequests = allRequests.Where(r => r.RequestStatusNavigation != null &&
                                                           r.RequestStatusNavigation.Value == selectedStatus);
                    }

                    var filteredRequests = allRequests.OrderByDescending(r => r.StartDate).ToList();
                    RequestsDataGrid.ItemsSource = filteredRequests;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ChangeStatusButton_Click(object sender, RoutedEventArgs e)
        {
            if (RequestsDataGrid?.SelectedItem == null)
            {
                MessageBox.Show("Выберите заявку для изменения статуса", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (RequestsDataGrid.SelectedItem is Request selectedRequest)
            {
                var statusWindow = new StatusChangeWindow(selectedRequest);
                if (statusWindow.ShowDialog() == true)
                {
                    try
                    {
                        using (var context = new ServiceCenterContext())
                        {
                            var request = context.Requests.Find(selectedRequest.RequestId);
                            if (request != null)
                            {
                                request.RequestStatus = statusWindow.SelectedStatusId;
                                if (statusWindow.SelectedStatusId == 2) // Готова к выдаче
                                {
                                    request.CompletionDate = DateOnly.FromDateTime(DateTime.Today);
                                }
                                context.SaveChanges();
                                LoadData();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка изменения статуса: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void AssignMasterButton_Click(object sender, RoutedEventArgs e)
        {
            if (RequestsDataGrid?.SelectedItem == null)
            {
                MessageBox.Show("Выберите заявку для назначения мастера", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (RequestsDataGrid.SelectedItem is Request selectedRequest)
            {
                var assignWindow = new AssignMasterWindow(selectedRequest);
                if (assignWindow.ShowDialog() == true)
                {
                    try
                    {
                        using (var context = new ServiceCenterContext())
                        {
                            var work = new Work
                            {
                                Message = $"Заявка назначена мастеру: {assignWindow.SelectedMasterName}",
                                MasterId = assignWindow.SelectedMasterId,
                                RequestId = selectedRequest.RequestId
                            };

                            context.Works.Add(work);
                            context.SaveChanges();

                            MessageBox.Show("Мастер успешно назначен!", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка назначения мастера: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.NavigateToLogin();
        }
    }
}