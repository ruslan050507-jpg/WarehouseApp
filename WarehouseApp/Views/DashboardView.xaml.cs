using System;
using System.Windows;
using System.Windows.Controls;
using WarehouseApp.Services;

namespace WarehouseApp.Views
{
    public partial class DashboardView : UserControl
    {
        private readonly DashboardService _service = new DashboardService();

        public DashboardView()
        {
            InitializeComponent();
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                var statistics = _service.GetStatistics();
                TxtProducts.Text = statistics.TotalProducts.ToString("N0");
                TxtUnits.Text = statistics.TotalUnits.ToString("N0");
                TxtValue.Text = statistics.StockValue.ToString("N2") + " ₽";
                TxtLowStock.Text = statistics.LowStockProducts.ToString("N0");
                TxtReceipts.Text = statistics.ReceiptsThisMonth.ToString("N0");
                TxtShipments.Text = statistics.ShipmentsThisMonth.ToString("N0");
                TxtUpdated.Text = "Обновлено: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить статистику склада.\n" + ex.Message,
                    "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadStatistics();
        }
    }
}
