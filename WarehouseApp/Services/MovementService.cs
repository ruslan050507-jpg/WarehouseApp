using System;
using System.Data;
using System.Data.SqlClient;
using WarehouseApp.Data;

namespace WarehouseApp.Services
{
    public class MovementService
    {
        public DataTable GetMovements(DateTime? dateFrom, DateTime? dateTo, string operationType, string search)
        {
            const string sql = @"
SELECT
    N'Приёмка' AS [ТипОперации],
    p.[Дата] AS [Дата],
    p.[Номер] AS [НомерДокумента],
    t.[Наименование] AS [Товар],
    pp.[Количество] AS [Количество],
    u.[Логин] AS [Пользователь],
    ISNULL(s.[Название], N'') AS [Контрагент]
FROM [Приёмка] p
INNER JOIN [ПозицияПриёмки] pp ON pp.[КодПриёмки] = p.[Код]
INNER JOIN [Товар] t ON t.[Код] = pp.[КодТовара]
INNER JOIN [Пользователь] u ON u.[Код] = p.[КодПользователя]
LEFT JOIN [Поставщик] s ON s.[Код] = p.[КодПоставщика]
UNION ALL
SELECT
    N'Отгрузка' AS [ТипОперации],
    o.[Дата] AS [Дата],
    o.[Номер] AS [НомерДокумента],
    t.[Наименование] AS [Товар],
    -po.[Количество] AS [Количество],
    u.[Логин] AS [Пользователь],
    N'' AS [Контрагент]
FROM [Отгрузка] o
INNER JOIN [ПозицияОтгрузки] po ON po.[КодОтгрузки] = o.[Код]
INNER JOIN [Товар] t ON t.[Код] = po.[КодТовара]
INNER JOIN [Пользователь] u ON u.[Код] = o.[КодПользователя]";

            var result = new DataTable();
            using (var connection = Db.CreateConnection())
            using (var command = new SqlCommand(@"
SELECT [ТипОперации], [Дата], [НомерДокумента], [Товар], [Количество], [Пользователь], [Контрагент]
FROM (" + sql + @") AS movement
WHERE (@dateFrom IS NULL OR [Дата] >= @dateFrom)
  AND (@dateTo IS NULL OR [Дата] < DATEADD(DAY, 1, @dateTo))
  AND (@operationType = N'Все' OR [ТипОперации] = @operationType)
  AND (@search = N'' OR [Товар] LIKE N'%' + @search + N'%' OR [НомерДокумента] LIKE N'%' + @search + N'%' OR [Пользователь] LIKE N'%' + @search + N'%' OR [Контрагент] LIKE N'%' + @search + N'%')
ORDER BY [Дата] DESC, [НомерДокумента] DESC;", connection))
            {
                command.Parameters.Add("@dateFrom", SqlDbType.Date).Value = (object)dateFrom ?? DBNull.Value;
                command.Parameters.Add("@dateTo", SqlDbType.Date).Value = (object)dateTo ?? DBNull.Value;
                command.Parameters.Add("@operationType", SqlDbType.NVarChar, 20).Value = string.IsNullOrWhiteSpace(operationType) ? "Все" : operationType;
                command.Parameters.Add("@search", SqlDbType.NVarChar, 200).Value = (search ?? string.Empty).Trim();
                using (var adapter = new SqlDataAdapter(command))
                    adapter.Fill(result);
            }
            return result;
        }
    }
}
