using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseApp.Data;

namespace WarehouseApp.Services
{
    public class DocumentService
    {
        public void CreateShipment(string number, int userId, List<Tuple<int, int>> items)
        {
            using (var conn = Db.CreateConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var item in items)
                        {
                            using (var checkCmd = new SqlCommand(
                                "SELECT [Количество] FROM [Остаток] WHERE [КодТовара] = @id", conn, tx))
                            {
                                checkCmd.Parameters.AddWithValue("@id", item.Item1);
                                var res = checkCmd.ExecuteScalar();
                                var available = res == null ? 0 : Convert.ToInt32(res);
                                if (available < item.Item2)
                                    throw new InvalidOperationException($"Недостаточно товара (Код: {item.Item1}): доступно {available}, запрошено {item.Item2}.");
                            }
                        }
                        int shipmentId;
                        using (var cmd = new SqlCommand(
                            @"INSERT INTO [Отгрузка] ([Номер], [КодПользователя], [Дата])
                              VALUES (@num, @user, GETDATE()); SELECT SCOPE_IDENTITY();", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@num", number);
                            cmd.Parameters.AddWithValue("@user", userId);
                            shipmentId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        foreach (var item in items)
                        {
                            using (var cmd = new SqlCommand(
                                @"INSERT INTO [ПозицияОтгрузки] ([КодОтгрузки], [КодТовара], [Количество])
                                  VALUES (@sid, @pid, @qty)", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@sid", shipmentId);
                                cmd.Parameters.AddWithValue("@pid", item.Item1);
                                cmd.Parameters.AddWithValue("@qty", item.Item2);
                                cmd.ExecuteNonQuery();
                            }
                            using (var updateCmd = new SqlCommand(
                                @"UPDATE [Остаток] SET [Количество] = [Количество] - @qty
                                  WHERE [КодТовара] = @id AND [Количество] >= @qty", conn, tx))
                            {
                                updateCmd.Parameters.AddWithValue("@id", item.Item1);
                                updateCmd.Parameters.AddWithValue("@qty", item.Item2);
                                if (updateCmd.ExecuteNonQuery() == 0)
                                    throw new InvalidOperationException("Ошибка списания остатка.");
                            }
                        }
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
