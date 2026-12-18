using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
using WarehouseApp.Data;
using WarehouseApp.Models;
using WarehouseApp.Services;

namespace WarehouseApp.Views
{
    /// <summary>
    /// Логика взаимодействия для ShipmentView.xaml
    /// </summary>
    public partial class ShipmentView : UserControl
    {
        private readonly Пользователь _user;
        // Теперь используем наш новый класс
        private readonly List<ПозицияДляОтображения> _items = new List<ПозицияДляОтображения>();

        public ShipmentView(Пользователь user)
        {
            InitializeComponent();
            _user = user;
            LoadComboBox();
            GenerateNewNumber();
        }

        private void LoadComboBox()
        {
            try
            {
                using (var conn = Db.CreateConnection())
                using (var cmd = new SqlCommand("SELECT [Код], [Наименование] FROM [Товар] ORDER BY [Наименование]", conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        var list = new List<dynamic>();
                        while (r.Read())
                        {
                            list.Add(new { Код = r.GetInt32(0), Наименование = r.GetString(1) });
                        }
                        CmbProduct.ItemsSource = list;
                        if (list.Count > 0) CmbProduct.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnAddItem_Click(object sender, RoutedEventArgs e)
        {
            if (CmbProduct.SelectedValue == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            if (!int.TryParse(TxtQuantity.Text, out var qty) || qty <= 0)
            {
                MessageBox.Show("Введите корректное количество.");
                return;
            }

            int productId = (int)CmbProduct.SelectedValue;

            // Получаем имя из выбранного элемента ComboBox
            dynamic selectedItem = CmbProduct.SelectedItem;
            string productName = selectedItem.Наименование;

            // Добавляем в список
            _items.Add(new ПозицияДляОтображения
            {
                КодТовара = productId,
                Наименование = productName,
                Количество = qty
            });

            // Обновляем таблицу
            GridItems.ItemsSource = null;
            GridItems.ItemsSource = _items;
            TxtQuantity.Text = ""; // Очищаем поле ввода
        }

        private void BtnPost_Click(object sender, RoutedEventArgs e)
        {
            if (_items.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну позицию.");
                return;
            }

            try
            {
                // Конвертируем наш красивый список в Tuple, который ждет DocumentService
                var tuples = new List<Tuple<int, int>>();
                foreach (var item in _items)
                {
                    tuples.Add(new Tuple<int, int>(item.КодТовара, item.Количество));
                }

                var svc = new DocumentService();
                svc.CreateShipment(TxtNumber.Text.Trim(), _user.Код, tuples);

                MessageBox.Show("Успешно проведено!", "Успех");

                _items.Clear();
                GridItems.ItemsSource = null;
                GenerateNewNumber();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }
        private void GenerateNewNumber()
        {
            try
            {
                using (var conn = Db.CreateConnection())
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM [Отгрузка]", conn))
                {
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    // Будет генерировать номера вида ОТ-1, ОТ-2, ОТ-3 и т.д.
                    TxtNumber.Text = "ОТ-" + (count + 1).ToString();
                }
            }
            catch
            {
                TxtNumber.Text = "ОТ-" + DateTime.Now.Ticks; // Запасной вариант, если БД недоступна
            }
        }
    }
}
