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
using System.Windows.Shapes;
using WarehouseApp.Services;

namespace WarehouseApp.Views
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow() { InitializeComponent(); }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var auth = new AuthService();
            var user = auth.Login(TxtLogin.Text.Trim(), TxtPassword.Password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль.");
                return;
            }
            var main = new MainWindow(user);
            main.Show();
            Close();
        }
    }
}
