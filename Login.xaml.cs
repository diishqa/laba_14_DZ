using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace laba_14_DZ
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : UserControl
    {
        public Login()
        {
            InitializeComponent();
        }
        private void OnLoginBtnClicked(Object sender,  RoutedEventArgs e)
        {
            string username = UsernameBox.Text;
            string password = PasswordBox.Password;
            if (username == "student" && password == "pass123")
            {
                MessageBox.Show($"Добро пожаловать, {username}!");
            }
            else
            {
                MessageBox.Show("Неверные данные!");
            }
        }
        private void OnPasswordChanged(object sender, RoutedEventArgs e)
        {
            LoginButton.IsEnabled =
                !string.IsNullOrEmpty(PasswordBox.Password) &&
                !string.IsNullOrEmpty(UsernameBox.Text);
        }
    }
}
