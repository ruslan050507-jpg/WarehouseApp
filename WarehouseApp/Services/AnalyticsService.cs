using System;
using System.Data;
using System.Data.SqlClient;
using WarehouseApp.Data;

namespace WarehouseApp.Services
{
    public class AnalyticsService
    {
        private DataTable Load(string sql, DateTime? from, DateTime? to)
        {
            var table = new DataTable();
            using (var connection = Db.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@dateFrom", SqlDbType.Date).Value = (object)from ?? DBNull.Value;
                command.Parameters.Add("@dateTo", SqlDbType.Date).Value = (object)to ?? DBNull.Value;
                using (var adapter = new SqlDataAdapter(command))
                    adapter.Fill(table);
            }
            return table;
        }

        public DataTable GetMonthlyMovement(DateTime? from, DateTime? to)
        {
            return Load(@"
SELECT CONVERT(char(7), [Дата], 120) AS [Месяц],
       SUM(CASE WHEN [Тип] = N'Приёмка' THEN [Количество] ELSE 0 END) AS [Поступило],
       SUM(CASE WHEN [Тип] = N'Отгрузка' THEN [Количество] ELSE 0 END) AS [Отгружено],
       SUM(CASE WHEN [Тип] = N'Приёмка' THEN [Количество] ELSE -[Количество] END) AS [Изменение]
FROM (
    SELECT p.[Дата], N'Приёмка' AS [Тип], pp.[Количество]
    FROM [Приёмка] p INNER JOIN [ПозицияПриёмки] pp ON pp.[КодПриёмки] = p.[Код]
    UNION ALL
    SELECT o.[Дата], N'Отгрузка' AS [Тип], po.[Количество]
    FROM [Отгрузка] o INNER JOIN [ПозицияОтгрузки] po ON po.[КодОтгрузки] = o.[Код]
) m
WHERE (@dateFrom IS NULL OR [Дата] >= @dateFrom)
  AND (@dateTo IS NULL OR [Дата] < DATEADD(DAY, 1, @dateTo))
GROUP BY CONVERT(char(7), [Дата], 120)
ORDER BY [Месяц] DESC;", from, to);
        }

        public DataTable GetStockByCategory()
        {
            var table = new DataTable();
            const string sql = @"
SELECT c.[Название] AS [Категория],
       COUNT(t.[Код]) AS [Позиций],
       SUM(ISNULL(o.[Количество], 0)) AS [Количество],
       CAST(SUM(ISNULL(o.[Количество], 0) * t.[Цена]) AS decimal(18,2)) AS [Стоимость]
FROM [Категория] c
LEFT JOIN [Товар] t ON t.[КодКатегории] = c.[Код]
LEFT JOIN [Остаток] o ON o.[КодТовара] = t.[Код]
GROUP BY c.[Код], c.[Название]
ORDER BY [Стоимость] DESC, c.[Название];";
            using (var connection = Db.CreateConnection())
            using (var adapter = new SqlDataAdapter(sql, connection))
                adapter.Fill(table);
            return table;
        }

        public DataTable GetTopShipped(DateTime? from, DateTime? to)
        {
            return Load(@"
SELECT TOP (10) t.[Наименование] AS [Товар],
       SUM(po.[Количество]) AS [Отгружено],
       t.[ЕдиницаИзмерения] AS [Ед. изм.]
FROM [Отгрузка] o
INNER JOIN [ПозицияОтгрузки] po ON po.[КодОтгрузки] = o.[Код]
INNER JOIN [Товар] t ON t.[Код] = po.[КодТовара]
WHERE (@dateFrom IS NULL OR o.[Дата] >= @dateFrom)
  AND (@dateTo IS NULL OR o.[Дата] < DATEADD(DAY, 1, @dateTo))
GROUP BY t.[Код], t.[Наименование], t.[ЕдиницаИзмерения]
ORDER BY SUM(po.[Количество]) DESC, t.[Наименование];", from, to);
        }
    }
}
