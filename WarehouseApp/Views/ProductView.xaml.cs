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
using System.Data.SqlClient;
using WarehouseApp.Data;
using WarehouseApp.Models;


namespace WarehouseApp.Views
{
    /// <summary>
    /// Логика взаимодействия для ProductView.xaml
    /// </summary>
    public partial class ProductView : UserControl
    {
        public ProductView()
        {
            InitializeComponent();
            LoadProducts();
        }
        private void LoadProducts(string search = "")
        {
            var list = new List<Товар>();
            try
            {
                using (var conn = Db.CreateConnection())
                using (var cmd = new SqlCommand(
                    @"SELECT [Код], [Наименование], [Артикул], [Цена], [МинимальныйОстаток] 
                      FROM [Товар] 
                      WHERE [Наименование] LIKE @search OR [Артикул] LIKE @search
                      ORDER BY [Наименование]", conn))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + search + "%");
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new Товар
                            {
                                Код = r.GetInt32(0),
                                Наименование = r.GetString(1),
                                Артикул = r.GetString(2),
                                Цена = r.GetDecimal(3),
                                МинимальныйОстаток = r.GetInt32(4)
                            });
                        }
                    }
                }
                GridProducts.ItemsSource = list;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (TxtSearch != null) LoadProducts(TxtSearch.Text);
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = "";
            LoadProducts();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Здесь будет открываться окно добавления товара. Пока что добавь товар через SQL.");
        }
    }
}
