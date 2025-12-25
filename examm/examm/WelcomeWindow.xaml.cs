using System.Windows;

namespace examm
{
    public partial class WelcomeWindow : Window
    {
        public string WelcomeMessage { get; set; }

        public WelcomeWindow(string userName)
        {
            InitializeComponent();
            WelcomeMessage = $"Добро пожаловать, {userName}.";
            this.DataContext = this;
        }
    }
}