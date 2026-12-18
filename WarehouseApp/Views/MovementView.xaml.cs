using System;
using System.Windows;
using System.Windows.Controls;
using WarehouseApp.Services;

namespace WarehouseApp.Views
{
    public partial class MovementView : UserControl
    {
        private readonly MovementService _service = new MovementService();

        public MovementView()
        {
            InitializeComponent();
            LoadMovements();
        }

        private void LoadMovements()
        {
            try
            {
                var selected = CmbType.SelectedItem as ComboBoxItem;
                string type = selected == null ? "Все" : selected.Content.ToString();
                var data = _service.GetMovements(DateFrom.SelectedDate, DateTo.SelectedDate, type, TxtSearch.Text);
                GridMovements.ItemsSource = data.DefaultView;
                TxtStatus.Text = "Найдено записей: " + data.Rows.Count.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить историю движения товаров.\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                TxtStatus.Text = "Ошибка загрузки данных.";
            }
        }

        private void BtnApply_Click(object sender, RoutedEventArgs e)
        {
            if (DateFrom.SelectedDate.HasValue && DateTo.SelectedDate.HasValue && DateFrom.SelectedDate > DateTo.SelectedDate)
            {
                MessageBox.Show("Начальная дата не может быть позже конечной.", "Проверка периода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            LoadMovements();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            DateFrom.SelectedDate = null;
            DateTo.SelectedDate = null;
            CmbType.SelectedIndex = 0;
            TxtSearch.Clear();
            LoadMovements();
        }
    }
}
