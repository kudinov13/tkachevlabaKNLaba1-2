using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TkachevLaba2.Models;

namespace TkachevLaba2
{
    public partial class LoginWindow : UserControl
    {
        public event Action<string, int> OnLoginSuccess;

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string userType = ((ComboBoxItem)UserTypeComboBox.SelectedItem)?.Content?.ToString();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ErrorTextBlock.Text = "Введите логин и пароль";
                return;
            }

            if (string.IsNullOrEmpty(userType))
            {
                ErrorTextBlock.Text = "Выберите тип пользователя";
                return;
            }

            try
            {
                using (var context = new ServiceCenterContext())
                {
                    if (userType == "Клиент")
                    {
                        var client = context.Clients.FirstOrDefault(c => c.Login == login && c.Password == password);
                        if (client != null)
                        {
                            OnLoginSuccess?.Invoke("client", client.Id);
                            ErrorTextBlock.Text = "";
                        }
                        else
                        {
                            ErrorTextBlock.Text = "Неверный логин или пароль для клиента";
                        }
                    }
                    else if (userType == "Менеджер")
                    {
                        var manager = context.Managers
                            .FirstOrDefault(m => m.Login == login &&
                                                m.Password != null &&
                                                m.Password == password);

                        if (manager != null)
                        {
                            OnLoginSuccess?.Invoke("manager", manager.Id);
                            ErrorTextBlock.Text = "";
                        }
                        else
                        {
                            ErrorTextBlock.Text = "Неверный логин или пароль для менеджера";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorTextBlock.Text = $"Ошибка подключения к базе данных: {ex.Message}";
            }
        }
    }
}