using System.Windows;
using System.Windows.Controls;

namespace TkachevLaba2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            NavigateToLogin();
        }

        public void NavigateToLogin()
        {
            var loginWindow = new LoginWindow();
            loginWindow.OnLoginSuccess += OnLoginSuccess;
            MainFrame.Content = loginWindow;
        }

        private void OnLoginSuccess(string userType, int userId)
        {
            if (userType == "client")
            {
                MainFrame.Content = new ClientWindow(userId, this);
            }
            else if (userType == "manager")
            {
                MainFrame.Content = new ManagerWindow(this);
            }
        }
    }
}