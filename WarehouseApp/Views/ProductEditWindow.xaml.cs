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
using System.Windows.Shapes;
using WarehouseApp.Data;

namespace WarehouseApp.Views
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        public ProductEditWindow()
        {
            InitializeComponent();
        }
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text) || string.IsNullOrWhiteSpace(TxtArticle.Text))
            {
                MessageBox.Show("Заполните наименование и артикул!");
                return;
            }

            try
            {
                decimal price = decimal.Parse(TxtPrice.Text.Replace('.', ','));

                using (var conn = Db.CreateConnection())
                using (var cmd = new SqlCommand(
                    @"INSERT INTO [Товар] ([Наименование], [Артикул], [КодКатегории], [ЕдиницаИзмерения], [Цена], [МинимальныйОстаток])
                      VALUES (@name, @art, 1, 'шт', @price, 0);
                      INSERT INTO [Остаток] ([КодТовара], [Количество]) 
                      VALUES (SCOPE_IDENTITY(), 0);", conn))
                {
                    cmd.Parameters.AddWithValue("@name", TxtName.Text);
                    cmd.Parameters.AddWithValue("@art", TxtArticle.Text);
                    cmd.Parameters.AddWithValue("@price", price);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                DialogResult = true; // Это закроет окно и сообщит ProductView, что данные добавлены
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }
    }
}
