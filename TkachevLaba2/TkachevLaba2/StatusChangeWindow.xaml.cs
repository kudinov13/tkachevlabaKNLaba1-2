using System.Linq;
using System.Windows;
using TkachevLaba2.Models;

namespace TkachevLaba2
{
    public partial class StatusChangeWindow : Window
    {
        public int SelectedStatusId { get; private set; }

        public StatusChangeWindow(Request request)
        {
            InitializeComponent();
            LoadStatuses();
        }

        private void LoadStatuses()
        {
            try
            {
                using (var context = new ServiceCenterContext())
                {
                    var statuses = context.RequestStatuses
                        .OrderBy(s => s.Id)
                        .ToList();

                    StatusComboBox.ItemsSource = statuses;

                    if (StatusComboBox.Items.Count > 0)
                        StatusComboBox.SelectedIndex = 0;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статусов: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (StatusComboBox.SelectedItem is RequestStatus status)
            {
                SelectedStatusId = status.Id;
                DialogResult = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите статус из списка",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }
    }
}