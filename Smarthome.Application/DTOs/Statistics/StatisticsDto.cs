namespace Smarthome.Application.DTOs.Statistics
{
    public class DashboardStatisticsDto
    {
        public OverviewStatsDto Overview { get; set; } = new OverviewStatsDto();
        public SalesStatsDto Sales { get; set; } = new SalesStatsDto();
        public ProductStatsDto Products { get; set; } = new ProductStatsDto();
        public UserStatsDto Users { get; set; } = new UserStatsDto();
        public InventoryStatsDto Inventory { get; set; } = new InventoryStatsDto();
        public InstallationStatsDto Installation { get; set; } = new InstallationStatsDto();
        public WarrantyStatsDto Warranty { get; set; } = new WarrantyStatsDto();
        public PromotionStatsDto Promotions { get; set; } = new PromotionStatsDto();
        public ChartDataDto Charts { get; set; } = new ChartDataDto();
    }

    public class OverviewStatsDto
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalProducts { get; set; }
        public int TotalUsers { get; set; }
        public int TotalCategories { get; set; }
        public int TotalBrands { get; set; }
        public int TodayOrders { get; set; }
        public decimal TodayRevenue { get; set; }
        public int PendingOrders { get; set; }
        public int LowStockProducts { get; set; }
    }

    public class SalesStatsDto
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageOrderValue { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public int ReturnedOrders { get; set; }
        public int PendingOrders { get; set; }
        public int ProcessingOrders { get; set; }
        public int ShippingOrders { get; set; }
        public int DeliveredOrders { get; set; }
        public Dictionary<string, int> OrdersByStatus { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, decimal> RevenueByMonth { get; set; } = new Dictionary<string, decimal>();
        public Dictionary<string, int> OrdersByMonth { get; set; } = new Dictionary<string, int>();
        public List<TopProductDto> TopSellingProducts { get; set; } = new List<TopProductDto>();
        public List<PaymentMethodStatDto> PaymentMethods { get; set; } = new List<PaymentMethodStatDto>();
    }

    public class ProductStatsDto
    {
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public int InactiveProducts { get; set; }
        public int OutOfStockProducts { get; set; }
        public int LowStockProducts { get; set; }
        public int TotalCategories { get; set; }
        public int TotalBrands { get; set; }
        public Dictionary<string, int> ProductsByCategory { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> ProductsByBrand { get; set; } = new Dictionary<string, int>();
        public List<TopProductDto> MostViewedProducts { get; set; } = new List<TopProductDto>();
        public List<TopProductDto> TopRatedProducts { get; set; } = new List<TopProductDto>();
        public int TotalReviews { get; set; }
        public double AverageRating { get; set; }
    }

    public class UserStatsDto
    {
        public int TotalUsers { get; set; }
        public int NewUsersThisMonth { get; set; }
        public int NewUsersToday { get; set; }
        public int ActiveUsers { get; set; }
        public Dictionary<string, int> UsersByMonth { get; set; } = new Dictionary<string, int>();
        public List<TopCustomerDto> TopCustomers { get; set; } = new List<TopCustomerDto>();
    }

    public class InventoryStatsDto
    {
        public int TotalWarehouses { get; set; }
        public int TotalSuppliers { get; set; }
        public int TotalStockEntries { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }
        public Dictionary<string, int> StockByWarehouse { get; set; } = new Dictionary<string, int>();
        public List<RecentStockEntryDto> RecentStockEntries { get; set; } = new List<RecentStockEntryDto>();
    }

    public class InstallationStatsDto
    {
        public int TotalTechnicians { get; set; }
        public int ActiveTechnicians { get; set; }
        public int TotalBookings { get; set; }
        public int PendingBookings { get; set; }
        public int CompletedBookings { get; set; }
        public int CancelledBookings { get; set; }
        public decimal TotalInstallationRevenue { get; set; }
        public double AverageTechnicianRating { get; set; }
        public int TotalReviews { get; set; }
        public Dictionary<string, int> BookingsByStatus { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> BookingsByMonth { get; set; } = new Dictionary<string, int>();
        public List<TopTechnicianDto> TopTechnicians { get; set; } = new List<TopTechnicianDto>();
    }

    public class WarrantyStatsDto
    {
        public int TotalWarranties { get; set; }
        public int ActiveWarranties { get; set; }
        public int ExpiredWarranties { get; set; }
        public int TotalClaims { get; set; }
        public int PendingClaims { get; set; }
        public int ApprovedClaims { get; set; }
        public int RejectedClaims { get; set; }
        public int CompletedClaims { get; set; }
        public Dictionary<string, int> ClaimsByStatus { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> WarrantiesByMonth { get; set; } = new Dictionary<string, int>();
    }

    public class PromotionStatsDto
    {
        public int TotalBanners { get; set; }
        public int ActiveBanners { get; set; }
        public int TotalCoupons { get; set; }
        public int ActiveCoupons { get; set; }
        public int TotalPromotions { get; set; }
        public int ActivePromotions { get; set; }
        public int UsedCouponsCount { get; set; }
        public decimal TotalDiscountAmount { get; set; }
    }

    public class ChartDataDto
    {
        public List<ChartDataPointDto> RevenueChart { get; set; } = new List<ChartDataPointDto>();
        public List<ChartDataPointDto> OrdersChart { get; set; } = new List<ChartDataPointDto>();
        public List<ChartDataPointDto> UsersChart { get; set; } = new List<ChartDataPointDto>();
        public List<PieChartDataDto> OrderStatusChart { get; set; } = new List<PieChartDataDto>();
        public List<PieChartDataDto> CategoryDistribution { get; set; } = new List<PieChartDataDto>();
        public List<PieChartDataDto> PaymentMethodChart { get; set; } = new List<PieChartDataDto>();
    }

    public class ChartDataPointDto
    {
        public string Label { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public int Count { get; set; }
    }

    public class PieChartDataDto
    {
        public string Label { get; set; } = string.Empty;
        public int Value { get; set; }
        public string Color { get; set; } = string.Empty;
    }

    public class TopProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int Quantity { get; set; }
        public decimal Revenue { get; set; }
        public int SoldCount { get; set; }
        public double? Rating { get; set; }
        public int ReviewCount { get; set; }
    }

    public class PaymentMethodStatDto
    {
        public string Method { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal Revenue { get; set; }
        public double Percentage { get; set; }
    }

    public class TopCustomerDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Avatar { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalSpent { get; set; }
        public DateTime LastOrderDate { get; set; }
    }

    public class RecentStockEntryDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public string WarehouseName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public DateTime EntryDate { get; set; }
    }

    public class TopTechnicianDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public decimal Rating { get; set; }
        public int CompletedJobs { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
