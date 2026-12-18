using System;
using System.Windows;
using System.Windows.Controls;
using WarehouseApp.Services;

namespace WarehouseApp.Views
{
    public partial class AnalyticsView : UserControl
    {
        private readonly AnalyticsService _service = new AnalyticsService();

        public AnalyticsView()
        {
            InitializeComponent();
            LoadReports();
        }

        private void LoadReports()
        {
            try
            {
                GridMonthly.ItemsSource = _service.GetMonthlyMovement(DateFrom.SelectedDate, DateTo.SelectedDate).DefaultView;
                GridCategories.ItemsSource = _service.GetStockByCategory().DefaultView;
                GridTop.ItemsSource = _service.GetTopShipped(DateFrom.SelectedDate, DateTo.SelectedDate).DefaultView;
                TxtStatus.Text = "Отчёты обновлены: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сформировать аналитику.\n" + ex.Message,
                    "Ошибка отчётов", MessageBoxButton.OK, MessageBoxImage.Error);
                TxtStatus.Text = "Ошибка загрузки отчётов.";
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            if (DateFrom.SelectedDate.HasValue && DateTo.SelectedDate.HasValue &&
                DateFrom.SelectedDate.Value.Date > DateTo.SelectedDate.Value.Date)
            {
                MessageBox.Show("Начальная дата не может быть позже конечной даты.",
                    "Проверка периода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            LoadReports();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            DateFrom.SelectedDate = null;
            DateTo.SelectedDate = null;
            LoadReports();
        }
    }
}
