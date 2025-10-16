using System.Linq;
using System.Windows;
using TkachevLaba2.Models;

namespace TkachevLaba2
{
    public partial class AssignMasterWindow : Window
    {
        public int SelectedMasterId { get; private set; }
        public string SelectedMasterName { get; private set; }

        public AssignMasterWindow(Request request)
        {
            InitializeComponent();
            LoadMasters();
        }

        private void LoadMasters()
        {
            try
            {
                using (var context = new ServiceCenterContext())
                {
                    var masters = context.Masters
                        .OrderBy(m => m.Fio)
                        .ToList();

                    MasterComboBox.ItemsSource = masters;

                    if (MasterComboBox.Items.Count > 0)
                        MasterComboBox.SelectedIndex = 0;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списка мастеров: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AssignButton_Click(object sender, RoutedEventArgs e)
        {
            if (MasterComboBox.SelectedItem is Master master)
            {
                SelectedMasterId = master.Id;
                SelectedMasterName = master.Fio;
                DialogResult = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите мастера из списка",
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