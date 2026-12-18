using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseApp.Data;
using WarehouseApp.Models;

namespace WarehouseApp.Services
{
    public class AuthService
    {
        public Пользователь Login(string login, string password)
        {
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(
                @"SELECT p.[Код], p.[Логин], p.[ХешПароля], p.[Соль], p.[КодРоли], r.[Название]
                  FROM [Пользователь] p
                  JOIN [Роль] r ON r.[Код] = p.[КодРоли]
                  WHERE p.[Логин] = @login", conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    var user = new Пользователь
                    {
                        Код = reader.GetInt32(0),
                        Логин = reader.GetString(1),
                        ХешПароля = reader.GetString(2),
                        Соль = reader.GetString(3),
                        КодРоли = reader.GetInt32(4),
                        НазваниеРоли = reader.GetString(5)
                    };
                    var hash = SecurityHelper.ComputeHash(user.Соль, password);
                    return hash == user.ХешПароля ? user : null;
                }
            }
        }
    }
}
