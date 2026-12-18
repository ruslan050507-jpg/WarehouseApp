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

namespace WarehouseApp.Views
{
    /// <summary>
    /// Логика взаимодействия для StockView.xaml
    /// </summary>
    public partial class StockView : UserControl
    {
        public StockView()
        {
            InitializeComponent(); 
            LoadData();            
        }

        private void LoadData()
        {
            var list = new List<Остаток>();
            try
            {
                using (var conn = Db.CreateConnection())
                using (var cmd = new SqlCommand(
                    @"SELECT t.[Артикул], t.[Наименование], o.[Количество], t.[МинимальныйОстаток]
                      FROM [Товар] t 
                      JOIN [Остаток] o ON o.[КодТовара] = t.[Код]
                      ORDER BY t.[Наименование]", conn))
                {
                    conn.Open();
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new Остаток
                            {
                                Артикул = r.GetString(0),
                                Наименование = r.GetString(1),
                                Количество = r.GetInt32(2),
                                МинимальныйОстаток = r.GetInt32(3)
                            });
                        }
                    }
                }
                GridStock.ItemsSource = list;                
            }
            catch (Exception ex)
            {
                MessageBox.Show("ОШИБКА SQL: \n" + ex.Message, "Критическая ошибка");
            }
        }
    }
}
