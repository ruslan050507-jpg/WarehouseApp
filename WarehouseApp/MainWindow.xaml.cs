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
using WarehouseApp.Models;
using WarehouseApp.Views;

namespace WarehouseApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Пользователь _user;

        public MainWindow(Пользователь user)
        {
            InitializeComponent();
            _user = user;
            TxtUserInfo.Text = $"Вы: {user.Логин} ({user.НазваниеРоли})";

            if (user.НазваниеРоли != "Администратор" && user.НазваниеРоли != "Кладовщик")
                BtnShipment.Visibility = Visibility.Collapsed;

            ContentArea.Content = new DashboardView();
            if (user.НазваниеРоли != "Администратор")
            {
                BtnProducts.Visibility = Visibility.Collapsed; // Скрываем кнопку от кладовщика
            }
        }

        private void BtnDashboard_Click(object sender, RoutedEventArgs e) => ContentArea.Content = new DashboardView();
        private void BtnStock_Click(object sender, RoutedEventArgs e) => ContentArea.Content = new StockView();
        private void BtnMovement_Click(object sender, RoutedEventArgs e) => ContentArea.Content = new MovementView();
        private void BtnAnalytics_Click(object sender, RoutedEventArgs e) => ContentArea.Content = new AnalyticsView();
        private void BtnShipment_Click(object sender, RoutedEventArgs e) => ContentArea.Content = new ShipmentView(_user);
        private void BtnProducts_Click(object sender, RoutedEventArgs e)
        {
            ContentArea.Content = new ProductView();
        }
    }
}
