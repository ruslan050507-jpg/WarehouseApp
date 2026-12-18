using System;
using System.Data.SqlClient;
using WarehouseApp.Data;
using WarehouseApp.Models;

namespace WarehouseApp.Services
{
    public class DashboardService
    {
        public DashboardStatistics GetStatistics()
        {
            const string sql = @"
SELECT
    (SELECT COUNT(*) FROM [Товар]) AS [ВсегоТоваров],
    (SELECT ISNULL(SUM([Количество]), 0) FROM [Остаток]) AS [ВсегоЕдиниц],
    (SELECT ISNULL(SUM(CAST(t.[Цена] AS decimal(18,2)) * o.[Количество]), 0)
       FROM [Товар] t INNER JOIN [Остаток] o ON o.[КодТовара] = t.[Код]) AS [СтоимостьЗапасов],
    (SELECT COUNT(*) FROM [Товар] t
       LEFT JOIN [Остаток] o ON o.[КодТовара] = t.[Код]
       WHERE ISNULL(o.[Количество], 0) <= t.[МинимальныйОстаток]) AS [НизкиеОстатки],
    (SELECT COUNT(*) FROM [Приёмка]
       WHERE [Дата] >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
         AND [Дата] < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))) AS [ПриёмкиЗаМесяц],
    (SELECT COUNT(*) FROM [Отгрузка]
       WHERE [Дата] >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
         AND [Дата] < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))) AS [ОтгрузкиЗаМесяц];";

            using (var connection = Db.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return new DashboardStatistics();

                    return new DashboardStatistics
                    {
                        TotalProducts = Convert.ToInt32(reader["ВсегоТоваров"]),
                        TotalUnits = Convert.ToInt32(reader["ВсегоЕдиниц"]),
                        StockValue = Convert.ToDecimal(reader["СтоимостьЗапасов"]),
                        LowStockProducts = Convert.ToInt32(reader["НизкиеОстатки"]),
                        ReceiptsThisMonth = Convert.ToInt32(reader["ПриёмкиЗаМесяц"]),
                        ShipmentsThisMonth = Convert.ToInt32(reader["ОтгрузкиЗаМесяц"])
                    };
                }
            }
        }
    }
}
