namespace WarehouseApp.Models
{
    public class DashboardStatistics
    {
        public int TotalProducts { get; set; }
        public int TotalUnits { get; set; }
        public decimal StockValue { get; set; }
        public int LowStockProducts { get; set; }
        public int ReceiptsThisMonth { get; set; }
        public int ShipmentsThisMonth { get; set; }
    }
}
