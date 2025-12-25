using System.Windows;
using System.Windows.Controls;

namespace examm
{
    public partial class MainWindow : Window
    {
        private int loginAttempts = 3;
        private DatabaseHelper dbHelper;

        public MainWindow()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            UpdateAttemptsLabel();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            // Проверка на админа (логин: admin, пароль: 111)
            if (login == "admin" && password == "111")
            {
                ShowAdminWindow();
                return;
            }

            // Проверка пользователя из базы данных
            User user = dbHelper.GetUserByLogin(login, password);

            if (user != null)
            {
                ShowWelcomeWindow(user.name);
            }
            else
            {
                loginAttempts--;
                UpdateAttemptsLabel();

                MessageBox.Show("Неверный логин или пароль.",
                    "Ошибка авторизации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                if (loginAttempts <= 0)
                {
                    btnLogin.IsEnabled = false;
                    MessageBox.Show("Превышено количество попыток входа. Кнопка входа заблокирована.",
                        "Доступ заблокирован",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }

        private void UpdateAttemptsLabel()
        {
            lblAttempts.Text = $"Попыток осталось: {loginAttempts}";
        }

        private void ShowWelcomeWindow(string userName)
        {
            WelcomeWindow welcomeWindow = new WelcomeWindow(userName);
            welcomeWindow.Show();
            this.Close();
        }

        private void ShowAdminWindow()
        {
            AdminWindow adminWindow = new AdminWindow();
            adminWindow.Show();
            this.Close();
        }
    }
}